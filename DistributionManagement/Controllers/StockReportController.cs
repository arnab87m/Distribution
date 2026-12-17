using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DistributionManagement.Models;
using System.Data;
using System.Globalization;
using System.Transactions;
using Rotativa;
using System.Text;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace DistributionManagement.Controllers
{
    public class StockReportController : Controller
    {
        private const string ReportDateFormat = "dd/MM/yyyy";
        private static readonly CultureInfo ReportCulture = CultureInfo.CreateSpecificCulture("es-AR");

        private static bool TryParseReportDate(string value, out DateTime date)
        {
            return DateTime.TryParseExact(value, ReportDateFormat, ReportCulture, DateTimeStyles.None, out date);
        }

        private static decimal SumNullable(IEnumerable<decimal?> values)
        {
            return values.Where(value => value.HasValue).Sum(value => value.Value);
        }

        #region MILK STOCK
        public ActionResult MilkStockReport()
        {
            return View();
        }

        public ActionResult MilkStockReportDetail(string dateFrom, string dateTo)
        {
            DateTime dateFromValue;
            DateTime dateToValue;
            if (!TryParseReportDate(dateFrom, out dateFromValue) || !TryParseReportDate(dateTo, out dateToValue))
            {
                return new HttpStatusCodeResult(400, "The report dates are invalid.");
            }

            int fYear = Convert.ToInt32(Session["fid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            var stockOpening = GetMilkOpening(dateFrom, fYear, areaId);
            var purchases = GetMilkPurchase(dateFrom, dateTo, fYear, areaId);
            var sales = GetMilkSales(dateFrom, dateTo, fYear, areaId);

            var stockMilk = stockOpening.Concat(purchases).Concat(sales)
                .GroupBy(stock => new { stock.MilkId, stock.MilkName })
                .Select(group =>
                {
                    decimal opening = SumNullable(group.Select(stock => stock.OpeningStock));
                    decimal purchase = SumNullable(group.Select(stock => stock.Purchase));
                    decimal sale = SumNullable(group.Select(stock => stock.Sales));
                    return new StockReportMilk
                    {
                        MilkId = group.Key.MilkId,
                        MilkName = group.Key.MilkName,
                        OpeningStock = opening,
                        Purchase = purchase,
                        Sales = sale,
                        ClosingStock = opening + purchase - sale
                    };
                }).ToList();

            return PartialView(new StockReportModelView { listStockMilk = stockMilk });
        }

        #endregion

        #region PRODUCT STOCK
        public ActionResult ProductStockReport(string Msg, string Err, string date)
        {
            if (Msg != null)
            {
                ViewBag.Message = Msg;
            }
            else
            {
                ViewBag.Error = Err;
            }
            return View();
        }
        public ActionResult ProductStockReportDetail(string dateFrom, string dateTo)
        {
            DateTime dateFromValue;
            DateTime dateToValue;
            if (!TryParseReportDate(dateFrom, out dateFromValue) || !TryParseReportDate(dateTo, out dateToValue))
            {
                return new HttpStatusCodeResult(400, "The report dates are invalid.");
            }

            int fYear = Convert.ToInt32(Session["fid"]);
            int areaId = Convert.ToInt32(Session["areaid"]);
            List<StockReportProduct> stockDetails = GetProductStockDetails(dateFrom, dateTo, fYear, areaId);

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var products = db.Product_MSTR
                    .AsNoTracking()
                    .Where(product => product.AreaId == areaId)
                    .Select(product => new
                    {
                        product.Id,
                        ProductName = product.BasicProduct_MSTR.ProductName,
                        product.PackSize,
                        UnitDescription = product.PackUnit_MSTR.Description,
                        product.DsrPosition
                    })
                    .ToDictionary(product => product.Id);

                var final = stockDetails.Select(stock =>
                {
                    var product = products.ContainsKey(stock.ProductId) ? products[stock.ProductId] : null;
                    return new StockReportProduct
                    {
                        ProductId = stock.ProductId,
                        ProductName = product == null ? null : product.ProductName,
                        PackSize = product == null ? 0 : product.PackSize,
                        UnitDesciption = product == null ? null : product.UnitDescription,
                        OpeningStock = stock.OpeningStock,
                        Purchase = stock.Purchase,
                        Sales = stock.Sales,
                        DsrNo = product == null ? (long?)null : product.DsrPosition,
                        ClosingStock = stock.ClosingStock
                    };
                }).OrderBy(stock => stock.DsrNo).ToList();

                var model = new StockReportModelView
                {
                    DateFrom = dateFrom,
                    DateTo = dateTo,
                    listStockReportProduct = final
                };
                return PartialView(model);
            }
        }

        [HttpPost]
        public ActionResult SubmitProductStock(StockReportModelView model)
        {
            var validationErrors = new StringBuilder();
            foreach (var entry in ModelState)
            {
                foreach (var error in entry.Value.Errors)
                {
                    validationErrors.AppendLine(entry.Key + ": " +
                        (string.IsNullOrEmpty(error.ErrorMessage) ? error.Exception == null ? "Invalid value." : error.Exception.Message : error.ErrorMessage));
                }
            }

            var invalidReason = model == null ? "The submitted model was null."
                : model.listStockReportProduct == null ? "The product stock list was null."
                : model.listStockReportProduct.Count == 0 ? "The product stock list was empty."
                : model.listStockReportProduct.Any(item => item == null) ? "The product stock list contained an empty item."
                : model.listStockReportProduct.Select(item => item.ProductId).Distinct().Count() != model.listStockReportProduct.Count
                    ? "The product stock list contained duplicate product IDs."
                    : null;

            if (invalidReason != null || validationErrors.Length > 0)
            {
                if (HttpContext.IsDebuggingEnabled)
                {
                    throw new InvalidOperationException("Product stock submission validation failed. " +
                        (invalidReason ?? string.Empty) + Environment.NewLine + validationErrors);
                }

                return RedirectToAction("ProductStockReport", new { Err = "Product Stock Creation Failed...." });
            }

            try
            {
                using (sinhamarketingEntities db = new sinhamarketingEntities())
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        var culture = "es-AR";
                        string dateFormat = "dd/MM/yyyy";
                        var DateFrom = DateTime.ParseExact(model.DateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                        var DateTo = DateTime.ParseExact(model.DateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

                        var areaId = Convert.ToInt32(Session["areaid"]);

                        var trace = db.ProductStockTraces.FirstOrDefault(r => r.DateFrom == DateFrom && r.DateTo == DateTo && r.AreaId == areaId);
                        if (trace != null)
                        {
                            trace.ModifiedBy = Convert.ToInt32(Session["userid"]);
                            trace.ModifiedOn = DateTime.Now;

                            var existingDetails = db.ProductStockTraceDetails.Where(r => r.TraceId == trace.Id).ToList();
                            var detailsByProductId = existingDetails
                                .Where(detail => detail.ProductId.HasValue)
                                .GroupBy(detail => detail.ProductId.Value)
                                .ToDictionary(group => group.Key, group => group.First());
                            var submittedProductIds = new HashSet<long>();

                            foreach (var item in model.listStockReportProduct)
                            {
                                submittedProductIds.Add(item.ProductId);
                                ProductStockTraceDetail detail;
                                if (detailsByProductId.TryGetValue(item.ProductId, out detail))
                                {
                                    if (detail.OpeningQuantity != item.OpeningStock)
                                    {
                                        detail.OpeningQuantity = item.OpeningStock;
                                    }
                                    if (detail.PurchaseQuantity != item.Purchase)
                                    {
                                        detail.PurchaseQuantity = item.Purchase;
                                    }
                                    if (detail.SalesQuantity != item.Sales)
                                    {
                                        detail.SalesQuantity = item.Sales;
                                    }
                                    if (detail.ClosingQuantity != item.ClosingStock)
                                    {
                                        detail.ClosingQuantity = item.ClosingStock;
                                    }
                                }
                                else
                                {
                                    detail = new ProductStockTraceDetail
                                    {
                                        TraceId = trace.Id,
                                        ProductId = item.ProductId,
                                        OpeningQuantity = item.OpeningStock,
                                        PurchaseQuantity = item.Purchase,
                                        SalesQuantity = item.Sales,
                                        ClosingQuantity = item.ClosingStock
                                    };
                                    db.ProductStockTraceDetails.Add(detail);
                                }
                            }

                            foreach (var detail in existingDetails.Where(detail =>
                                !detail.ProductId.HasValue || !submittedProductIds.Contains(detail.ProductId.Value)))
                            {
                                db.ProductStockTraceDetails.Remove(detail);
                            }
                        }
                        else
                        {
                            trace = new ProductStockTrace();
                            trace.DateFrom = DateFrom;
                            trace.DateTo = DateTo;
                            trace.AreaId = areaId;
                            trace.CreatedBy = Convert.ToInt32(Session["userid"]);
                            trace.CreatedOn = DateTime.Now;
                            db.ProductStockTraces.Add(trace);
                            db.SaveChanges();

                            foreach (var item in model.listStockReportProduct)
                            {
                                ProductStockTraceDetail detail = new ProductStockTraceDetail();
                                detail.TraceId = trace.Id;
                                detail.ProductId = item.ProductId;
                                detail.OpeningQuantity = item.OpeningStock;
                                detail.PurchaseQuantity = item.Purchase;
                                detail.SalesQuantity = item.Sales;
                                detail.ClosingQuantity = item.ClosingStock;
                                db.ProductStockTraceDetails.Add(detail);
                            }
                        }


                        db.SaveChanges();
                        scope.Complete();
                        return RedirectToAction("ProductStockReport", new { Msg = "Product Stock Creation Successful...." });
                    }
                }
            }
            catch (Exception)
            {
                if (HttpContext.IsDebuggingEnabled)
                {
                    throw;
                }

                return RedirectToAction("ProductStockReport", new { Err = "Product Stock Creation Failed...." });
            }
        }

        [HttpPost]
        public ActionResult ExportProductStock(StockReportModelView model)
        {
            if (model == null || model.listStockReportProduct == null || model.listStockReportProduct.Count == 0
                || model.listStockReportProduct.Any(item => item == null)
                || model.listStockReportProduct.Select(item => item.ProductId).Distinct().Count() != model.listStockReportProduct.Count)
            {
                return new HttpStatusCodeResult(400, "The product stock report is invalid.");
            }

            var culture = CultureInfo.CreateSpecificCulture("es-AR");
            DateTime dateFrom;
            DateTime dateTo;
            if (!DateTime.TryParseExact(model.DateFrom, "dd/MM/yyyy", culture, DateTimeStyles.None, out dateFrom)
                || !DateTime.TryParseExact(model.DateTo, "dd/MM/yyyy", culture, DateTimeStyles.None, out dateTo))
            {
                return new HttpStatusCodeResult(400, "The report dates are invalid.");
            }

            var areaId = Convert.ToInt32(Session["areaid"]);
            var productIds = model.listStockReportProduct.Select(item => item.ProductId).ToList();
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var products = db.Product_MSTR
                    .Where(product => product.AreaId == areaId && productIds.Contains(product.Id))
                    .Select(product => new
                    {
                        product.Id,
                        ProductName = product.BasicProduct_MSTR.ProductName,
                        product.PackSize,
                        UnitDescription = product.PackUnit_MSTR.Description
                    })
                    .ToDictionary(product => product.Id);

                var workbook = new HSSFWorkbook();
                var sheet = workbook.CreateSheet("Product Stock Report");
                var header = sheet.CreateRow(0);
                header.CreateCell(0).SetCellValue("Product");
                header.CreateCell(1).SetCellValue("Opening Stock");
                header.CreateCell(2).SetCellValue("Purchase Stock");
                header.CreateCell(3).SetCellValue("Sales Stock");
                header.CreateCell(4).SetCellValue("Closing Stock");

                for (var index = 0; index < model.listStockReportProduct.Count; index++)
                {
                    var item = model.listStockReportProduct[index];
                    var row = sheet.CreateRow(index + 1);
                    var productLabel = string.Empty;
                    if (products.ContainsKey(item.ProductId))
                    {
                        var product = products[item.ProductId];
                        productLabel = product.ProductName + " " + product.PackSize + " " + product.UnitDescription;
                    }
                    row.CreateCell(0).SetCellValue(productLabel);
                    SetNumericCellValue(row, 1, item.OpeningStock);
                    SetNumericCellValue(row, 2, item.Purchase);
                    SetNumericCellValue(row, 3, item.Sales);
                    SetNumericCellValue(row, 4, item.ClosingStock);
                }

                for (var column = 0; column < 5; column++)
                {
                    sheet.AutoSizeColumn(column);
                }

                using (var output = new MemoryStream())
                {
                    workbook.Write(output);
                    return File(output.ToArray(), "application/vnd.ms-excel",
                        "ProductStockReport_" + dateFrom.ToString("yyyyMMdd") + "_" + dateTo.ToString("yyyyMMdd") + ".xls");
                }
            }
        }

        private static void SetNumericCellValue(IRow row, int column, decimal? value)
        {
            if (value.HasValue)
            {
                row.CreateCell(column).SetCellValue((double)value.Value);
            }
        }

        #endregion

        #region MILK AND PRODUCT
        public ActionResult MilkProductStockReport()
        {
            return View();
        }

        public ActionResult MilkProductStockReportDetail(string dateFrom, string dateTo)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                int fYear = Convert.ToInt32(Session["fid"]);
                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
                int areaId = Convert.ToInt32(Session["areaid"]);
                StockReportModelView model = new StockReportModelView();


                List<StockReportProduct> getProductStockOpening = GetProductOpening(dateFrom, fYear, areaId);

                List<StockReportProduct> getProPur = GetProPurchase(dateFrom, dateTo, fYear, areaId);

                List<StockReportProduct> getProSal = GetProSales(dateFrom, dateTo, fYear, areaId);

                //  List<StockReportProduct> getCloStock = GetClosiongStock(areaId);

                List<StockReportProduct> concatList = getProductStockOpening.Concat(getProPur)
                  .Concat(getProSal).ToList();

                //=================================ICE CREAM STOCK=================================
                //List<StockReportIceCream> getIceCreamStockOpening = GetIceCreamOpening(dateFrom, fYear, areaId);

                //List<StockReportIceCream> getIceCreamPur = GetIceCreamPurchase(dateFrom, dateTo, fYear, areaId);

                //List<StockReportIceCream> getIceCreamSal = GetIceCreamSales(dateFrom, dateTo, fYear, areaId);

                //List<StockReportIceCream> concatListIceCream = getIceCreamStockOpening.Concat(getIceCreamPur)
                //  .Concat(getIceCreamSal).ToList();



                List<StockReportMilk> getMilStockOpening = GetMilkOpening(dateFrom, fYear, areaId);

                List<StockReportMilk> getMilkPur = GetMilkPurchase(dateFrom, dateTo, fYear, areaId);

                List<StockReportMilk> getMilkSal = GetMilkSales(dateFrom, dateTo, fYear, areaId);

                List<StockReportMilk> concatListMilk = getMilStockOpening.Concat(getMilkPur).Concat(getMilkSal).ToList();

                var final = concatList.GroupBy(g => new { g.ProductId }).Select(s => new StockReportProduct
                {
                    ProductId = s.Key.ProductId,
                    ProductName = s.Select(o => o.ProductName).FirstOrDefault(),
                    PackSize = s.Select(o => o.PackSize).FirstOrDefault(),
                    UnitDesciption = s.Select(o => o.UnitDesciption).FirstOrDefault(),
                    OpeningStock = s.Sum(q => q.OpeningStock) ?? 0,
                    Purchase = s.Sum(q => q.Purchase) ?? 0,
                    Sales = s.Sum(q => q.Sales) ?? 0,
                    //ClosingStock = s.Sum(q => q.ClosingStock)
                    ClosingStock = (s.Sum(q => q.OpeningStock) + s.Sum(q => q.Purchase)) - s.Sum(q => q.Sales) ?? 0
                }).ToList();

                //var finalIceCream = concatListIceCream.GroupBy(g => new { g.ProductId }).Select(s => new StockReportIceCream
                //{
                //    ProductId = s.Key.ProductId,
                //    ProductName = s.Select(o => o.ProductName).FirstOrDefault(),
                //    PackSize = s.Select(o => o.PackSize).FirstOrDefault(),
                //    UnitDesciption = s.Select(o => o.UnitDesciption).FirstOrDefault(),
                //    OpeningStock = s.Sum(q => q.OpeningStock) ?? 0,
                //    Purchase = s.Sum(q => q.Purchase) ?? 0,
                //    Sales = s.Sum(q => q.Sales) ?? 0,
                //    //ClosingStock = s.Sum(q => q.ClosingStock)
                //    ClosingStock = (s.Sum(q => q.OpeningStock) + s.Sum(q => q.Purchase)) - s.Sum(q => q.Sales) ?? 0
                //}).ToList();

                var finalMilk = concatListMilk.GroupBy(g => new { g.MilkId, g.MilkName }).Select(s => new StockReportMilk
                {
                    MilkId = s.Key.MilkId,
                    MilkName = s.Key.MilkName,
                    OpeningStock = s.Sum(q => q.OpeningStock) ?? 0,
                    Purchase = s.Sum(q => q.Purchase) ?? 0,
                    Sales = s.Sum(q => q.Sales) ?? 0,
                    ClosingStock = (s.Sum(q => q.OpeningStock) + s.Sum(q => q.Purchase)) - s.Sum(q => q.Sales) ?? 0
                }).ToList();

                // model.listStockReportIceCream = finalIceCream;
                model.listStockReportProduct = final;
                model.listStockMilk = finalMilk;
                return PartialView(model);
            }
        }
        #endregion

        //=========================================PRODUCT STOCK CODE=====================
        private List<StockReportProduct> GetProductStockDetails(string dateFrom, string dateTo, int fYear, int areaId)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var savedTrace = db.ProductStockTraces
                    .Where(trace => trace.AreaId == areaId && trace.DateFrom == DateFrom && trace.DateTo == DateTo)
                    .OrderByDescending(trace => trace.Id)
                    .FirstOrDefault();

                if (savedTrace != null)
                {
                    return db.ProductStockTraceDetails
                        .Where(detail => detail.TraceId == savedTrace.Id && detail.ProductId.HasValue)
                        .ToList()
                        .Select(detail => new StockReportProduct
                        {
                            ProductId = detail.ProductId.Value,
                            OpeningStock = detail.OpeningQuantity ?? 0,
                            Purchase = detail.PurchaseQuantity ?? 0,
                            Sales = detail.SalesQuantity ?? 0,
                            ClosingStock = detail.ClosingQuantity ?? 0
                        }).ToList();
                }

                var priorTrace = db.ProductStockTraces
                    .Where(trace => trace.AreaId == areaId && trace.DateTo.HasValue && trace.DateTo < DateFrom)
                    .OrderByDescending(trace => trace.DateTo)
                    .ThenByDescending(trace => trace.Id)
                    .FirstOrDefault();

                List<StockReportProduct> openingStock;
                if (priorTrace != null)
                {
                    openingStock = db.ProductStockTraceDetails
                        .Where(detail => detail.TraceId == priorTrace.Id && detail.ProductId.HasValue)
                        .ToList()
                        .Select(detail => new StockReportProduct
                        {
                            ProductId = detail.ProductId.Value,
                            OpeningStock = detail.ClosingQuantity ?? 0
                        }).ToList();
                }
                else
                {
                    openingStock = GetProductOpening(dateFrom, fYear, areaId);
                }

                var purchases = GetProPurchase(dateFrom, dateTo, fYear, areaId);
                var sales = GetProSales(dateFrom, dateTo, fYear, areaId);

                return openingStock.Concat(purchases).Concat(sales)
                    .GroupBy(stock => stock.ProductId)
                    .Select(group =>
                    {
                        var opening = group.Sum(stock => stock.OpeningStock) ?? 0;
                        var purchase = group.Sum(stock => stock.Purchase) ?? 0;
                        var sale = group.Sum(stock => stock.Sales) ?? 0;
                        return new StockReportProduct
                        {
                            ProductId = group.Key,
                            OpeningStock = opening,
                            Purchase = purchase,
                            Sales = sale,
                            ClosingStock = opening + purchase - sale
                        };
                    }).ToList();
            }
        }

        private List<StockReportProduct> GetProductOpening(string dateFrom, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getOpening = db.ProductOpeningStocks.AsNoTracking().Where(row =>
                  row.AreaId == areaId
                  // && row.FYearId == fYear
                  ).GroupBy(g => g.ProductId).Select(s => new StockReportProduct
                  {
                      ActualOpStock = s.Sum(q => q.OpeningStock) == null ? 0 : s.Sum(q => q.OpeningStock),
                      ProductId = s.Key,
                      //ProductName = s.Select(g => g.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                      //PackSize = s.Select(g => g.Product_MSTR.PackSize).FirstOrDefault(),
                      //UnitDesciption = s.Select(g => g.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                      //DsrNo = s.Select(g => g.Product_MSTR.DsrPosition).FirstOrDefault(),

                  }).ToList();


                var getProPurchaseOp = db.ProductPurchaseDetails.AsNoTracking().Where(row =>
                    row.ProductPurchase.AreaId == areaId
                    // && row.ProductPurchase.FyId == fYear
                    && (row.ProductPurchase.DateTime < DateFrom)).GroupBy(g => g.ProductId).Select(s => new StockReportProduct
                    {
                        PurQuan = s.Sum(q => q.Demand),
                        ProductId = s.Key,
                        //ProductName = s.Select(g => g.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                        //PackSize = s.Select(g => g.Product_MSTR.PackSize).FirstOrDefault(),
                        //UnitDesciption = s.Select(g => g.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                        //DsrNo = s.Select(g => g.Product_MSTR.DsrPosition).FirstOrDefault(),
                    }).ToList();

                //var getProSaleOp = db.ProductDemandDetails.Include("ProductDemand").Where(row =>
                //        row.ProductDemand.AreaId == areaId
                //      //  && row.ProductDemand.FyId == fYear
                //        && (row.ProductDemand.DateTime < DateFrom)).GroupBy(g => g.ProductId).Select(s => new StockReportProduct
                //        {
                //            SaleQuan = s.Sum(q => q.Demand),
                //            ProductId = s.Key,
                //            ProductName = s.Select(g => g.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                //            PackSize = s.Select(g => g.Product_MSTR.PackSize).FirstOrDefault(),
                //            UnitDesciption = s.Select(g => g.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault()??"",
                //            DsrNo = s.Select(g => g.Product_MSTR.DsrPosition).FirstOrDefault(),
                //        }).ToList();

                var proDemDet = db.ProductDemandDetails.AsNoTracking().Where(t => t.ProductDemand.AreaId == areaId && t.ProductDemand.DateTime < DateFrom);

                var getProSaleOp = proDemDet.GroupBy(g => g.ProductId).Select(s => new StockReportProduct
                {
                    SaleQuan = s.Sum(q => q.Demand),
                    ProductId = s.Key,
                    //ProductName = s.Select(g => g.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                    //PackSize = s.Select(g => g.Product_MSTR.PackSize).FirstOrDefault(),
                    //UnitDesciption = s.Select(g => g.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault()??"",
                    //DsrNo = s.Select(g => g.Product_MSTR.DsrPosition).FirstOrDefault(),
                }).ToList();

                var finalClosing = getProPurchaseOp.Concat(getProSaleOp).Concat(getOpening).ToList();

                var final = finalClosing.GroupBy(g => new { g.ProductId, g.ProductName, g.PackSize, g.UnitDesciption }).Select(s => new StockReportProduct
                {
                    ProductId = s.Key.ProductId,
                    //ProductName = s.Key.ProductName,
                    //PackSize = s.Key.PackSize,
                    //UnitDesciption = s.Key.UnitDesciption,
                    OpeningStock = (s.Sum(p => p.ActualOpStock) + s.Sum(p => p.PurQuan)) - s.Sum(p => p.SaleQuan) ?? 0,
                    //DsrNo = s.Select(g => g.DsrNo).FirstOrDefault(),
                }).ToList();

                return final;
            }

        }
        private List<StockReportProduct> GetProPurchase(string dateFrom, string dateTo, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPur = db.ProductPurchaseDetails.AsNoTracking().Where(row =>
                                                  row.ProductPurchase.AreaId == areaId
                                               // && row.ProductPurchase.FyId == fYear
                                               && (row.ProductPurchase.DateTime >= DateFrom)
                                               && (row.ProductPurchase.DateTime <= DateTo)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new StockReportProduct
                                    {
                                        ProductId = q.Key,
                                        //ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                        //PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                        //UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                        Purchase = q.Sum(s => s.Demand),
                                        //DsrNo = q.Select(g => g.Product_MSTR.DsrPosition).FirstOrDefault(),
                                    }).ToList();
                return getProPur;
            }

        }

        private List<StockReportProduct> GetProSales(string dateFrom, string dateTo, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPur = db.ProductDemandDetails.AsNoTracking().Where(row =>
                                                  row.ProductDemand.AreaId == areaId
                                               //  && row.ProductDemand.FyId == fYear
                                               && (row.ProductDemand.DateTime >= DateFrom)
                                               && (row.ProductDemand.DateTime <= DateTo)
                                               ).GroupBy(g => g.ProductId)
                                .Select(q =>
                                    new StockReportProduct
                                    {
                                        ProductId = q.Key,
                                        //ProductName = q.Select(s => s.Product_MSTR.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                        //PackSize = q.Select(s => s.Product_MSTR.PackSize).FirstOrDefault(),
                                        //UnitDesciption = q.Select(s => s.Product_MSTR.PackUnit_MSTR.Description).FirstOrDefault(),
                                        Sales = q.Sum(s => s.Demand),
                                        //DsrNo = q.Select(g => g.Product_MSTR.DsrPosition).FirstOrDefault(),
                                    }).ToList();
                return getProPur;
            }

        }

        private List<StockReportProduct> GetClosiongStock(int area)
        {

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var product = db.Product_MSTR.Where(r => r.AreaId == area).ToList();
                var getcloSto = product.GroupBy(g => g.Id)
                                .Select(q =>
                                    new StockReportProduct
                                    {
                                        ProductId = q.Key,
                                        ProductName = q.Select(s => s.BasicProduct_MSTR.ProductName).FirstOrDefault(),
                                        PackSize = q.Select(s => s.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.PackUnit_MSTR.Description).FirstOrDefault(),
                                        ClosingStock = q.Sum(s => s.OpeningStock) == null ? 0 : q.Sum(s => s.OpeningStock),
                                        DsrNo = q.Select(g => g.DsrPosition).FirstOrDefault(),
                                    }).OrderBy(o => o.DsrNo).ToList();
                return getcloSto;
            }

        }

        //=============================================NEW CODE FOR ICE CREAM====================

        private List<StockReportIceCream> GetIceCreamOpening(string dateFrom, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getOpening = db.IceCreamOpeningStocks.Where(row =>
                  row.AreaId == areaId
                  // && row.FYearId == fYear
                  ).GroupBy(g => g.IceCreamId).Select(s => new StockReportIceCream
                  {
                      ActualOpStock = s.Sum(q => q.OpeningStock) == null ? 0 : s.Sum(q => q.OpeningStock),
                      ProductId = s.Key,
                      ProductName = s.Select(g => g.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                      PackSize = s.Select(g => g.IceCreamProduct.PackSize).FirstOrDefault(),
                      UnitDesciption = s.Select(g => g.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                      DsrNo = s.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),

                  }).ToList();


                var getProPurchaseOp = db.IceCreamPurchaseDetails.Include("IceCreamPurchase").Where(row =>
                    row.IceCreamPurchase.AreaId == areaId
                    // && row.ProductPurchase.FyId == fYear
                    && (row.IceCreamPurchase.DateTime < DateFrom)).GroupBy(g => g.IceProductId).Select(s => new StockReportIceCream
                    {
                        PurQuan = s.Sum(q => q.Demand),
                        ProductId = s.Key,
                        ProductName = s.Select(g => g.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                        PackSize = s.Select(g => g.IceCreamProduct.PackSize).FirstOrDefault(),
                        UnitDesciption = s.Select(g => g.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                        DsrNo = s.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),
                    }).ToList();

                var getProSaleOp = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(row =>
                        row.IceCreamDemand.AreaId == areaId
                        //  && row.ProductDemand.FyId == fYear
                        && (row.IceCreamDemand.DateTime < DateFrom)).GroupBy(g => g.IceProductId).Select(s => new StockReportIceCream
                        {
                            SaleQuan = s.Sum(q => q.Demand),
                            ProductId = s.Key,
                            ProductName = s.Select(g => g.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                            PackSize = s.Select(g => g.IceCreamProduct.PackSize).FirstOrDefault(),
                            UnitDesciption = s.Select(g => g.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                            DsrNo = s.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),
                        }).ToList();

                var finalClosing = getProPurchaseOp.Concat(getProSaleOp).Concat(getOpening).ToList();

                var final = finalClosing.GroupBy(g => new { g.ProductId, g.ProductName, g.PackSize, g.UnitDesciption }).Select(s => new StockReportIceCream
                {
                    ProductId = s.Key.ProductId,
                    ProductName = s.Key.ProductName,
                    PackSize = s.Key.PackSize,
                    UnitDesciption = s.Key.UnitDesciption,
                    OpeningStock = (s.Sum(p => p.ActualOpStock) + s.Sum(p => p.PurQuan)) - s.Sum(p => p.SaleQuan) ?? 0,
                    DsrNo = s.Select(g => g.DsrNo).FirstOrDefault(),
                }).OrderBy(r => r.DsrNo).ToList();

                return final;
            }

        }
        private List<StockReportIceCream> GetIceCreamPurchase(string dateFrom, string dateTo, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPur = db.IceCreamPurchaseDetails.Include("IceCreamPurchase").Where(row =>
                                                  row.IceCreamPurchase.AreaId == areaId
                                               // && row.ProductPurchase.FyId == fYear
                                               && (row.IceCreamPurchase.DateTime >= DateFrom)
                                               && (row.IceCreamPurchase.DateTime <= DateTo)
                                               ).GroupBy(g => g.IceProductId)
                                .Select(q =>
                                    new StockReportIceCream
                                    {
                                        ProductId = q.Key,
                                        ProductName = q.Select(s => s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                                        PackSize = q.Select(s => s.IceCreamProduct.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                                        Purchase = q.Sum(s => s.Demand),
                                        DsrNo = q.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),
                                    }).OrderBy(o => o.DsrNo).ToList();
                return getProPur;
            }

        }

        private List<StockReportIceCream> GetIceCreamSales(string dateFrom, string dateTo, int fYear, int areaId)
        {

            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getProPur = db.IceCreamDemandDetails.Include("IceCreamDemand").Where(row =>
                                                  row.IceCreamDemand.AreaId == areaId
                                               //  && row.ProductDemand.FyId == fYear
                                               && (row.IceCreamDemand.DateTime >= DateFrom)
                                               && (row.IceCreamDemand.DateTime <= DateTo)
                                               ).GroupBy(g => g.IceProductId)
                                .Select(q =>
                                    new StockReportIceCream
                                    {
                                        ProductId = q.Key,
                                        ProductName = q.Select(s => s.IceCreamProduct.IceCreamType_MSTR.Icecream_Type).FirstOrDefault(),
                                        PackSize = q.Select(s => s.IceCreamProduct.PackSize).FirstOrDefault(),
                                        UnitDesciption = q.Select(s => s.IceCreamProduct.PackUnit_MSTR.Description).FirstOrDefault(),
                                        Sales = q.Sum(s => s.Demand),
                                        DsrNo = q.Select(g => g.IceCreamProduct.DsrPosition).FirstOrDefault(),
                                    }).OrderBy(o => o.DsrNo).ToList();
                return getProPur;
            }

        }



        //==========================================================================

        private List<StockReportMilk> GetMilkOpening(string dateFrom, int fYear, int areaId)
        {
            DateTime dateFromValue;
            if (!TryParseReportDate(dateFrom, out dateFromValue))
            {
                throw new ArgumentException("The opening-stock date is invalid.", "dateFrom");
            }

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var milkNames = db.MilkType_MSTR
                    .AsNoTracking()
                    .Where(milk => milk.AreaId == areaId)
                    .ToDictionary(milk => milk.Id, milk => milk.MilkType);

                var getMilkPurchaseOp = db.MilkPurchaseDetails.AsNoTracking().Where(row =>
                    row.MilkPurchase.AreaId == areaId
                    //&& row.MilkPurchase.FyId == fYear
                    && row.MilkPurchase.DateTime < dateFromValue).GroupBy(g => g.MilkTypeId).Select(s => new StockReportMilk
                    {
                        MilkId = s.Key,
                        PurQuan = s.Sum(g => g.Quantity)
                    }).ToList();

                var getMilkSaleOp = db.MilkDemandDetails.AsNoTracking().Where(row =>
                        row.MilkDemand.AreaId == areaId
                        // && row.MilkDemand.FyId == fYear
                        && row.MilkDemand.DateTime < dateFromValue).GroupBy(g => g.MilkTypeId).Select(s => new StockReportMilk
                        {
                            SaleQuan = s.Sum(q => q.MorningDemand) + s.Sum(q => q.EveningDemand),
                            MilkId = s.Key
                        }).ToList();

                var finalClosing = getMilkPurchaseOp.Concat(getMilkSaleOp).ToList();

                var final = finalClosing.GroupBy(stock => stock.MilkId).Select(group =>
                {
                    string milkName;
                    milkNames.TryGetValue(group.Key ?? 0, out milkName);
                    decimal purchase = SumNullable(group.Select(stock => stock.PurQuan));
                    decimal sale = SumNullable(group.Select(stock => stock.SaleQuan));
                    return new StockReportMilk
                    {
                        MilkId = group.Key,
                        MilkName = milkName,
                        OpeningStock = purchase - sale
                    };
                }).ToList();

                return final;
            }

        }
        private List<StockReportMilk> GetMilkPurchase(string dateFrom, string dateTo, int fYear, int areaId)
        {
            DateTime dateFromValue;
            DateTime dateToValue;
            if (!TryParseReportDate(dateFrom, out dateFromValue) || !TryParseReportDate(dateTo, out dateToValue))
            {
                throw new ArgumentException("The report date range is invalid.");
            }

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                var getMilkPur = db.MilkPurchaseDetails.AsNoTracking().Where(row =>
                                                  row.MilkPurchase.AreaId == areaId
                                               // && row.MilkPurchase.FyId == fYear
                                               && row.MilkPurchase.DateTime >= dateFromValue
                                               && row.MilkPurchase.DateTime <= dateToValue
                                               ).GroupBy(g => g.MilkTypeId)
                                .Select(q =>
                                    new StockReportMilk
                                    {
                                        MilkId = q.Key,
                                        MilkName = q.Select(g => g.MilkType_MSTR.MilkType).FirstOrDefault(),
                                        Purchase = q.Sum(s => s.Quantity)
                                    }).ToList();
                return getMilkPur;
            }

        }

        private List<StockReportMilk> GetMilkSales(string dateFrom, string dateTo, int fYear, int areaId)
        {
            DateTime dateFromValue;
            DateTime dateToValue;
            if (!TryParseReportDate(dateFrom, out dateFromValue) || !TryParseReportDate(dateTo, out dateToValue))
            {
                throw new ArgumentException("The report date range is invalid.");
            }

            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {
                return db.MilkDemandDetails
                    .AsNoTracking()
                    .Where(detail => detail.MilkDemand.AreaId == areaId
                        && detail.MilkDemand.DateTime >= dateFromValue
                        && detail.MilkDemand.DateTime <= dateToValue)
                    .GroupBy(detail => new
                    {
                        detail.MilkTypeId,
                        detail.MilkType_MSTR.MilkType
                    })
                    .Select(group => new StockReportMilk
                    {
                        MilkId = group.Key.MilkTypeId,
                        MilkName = group.Key.MilkType,
                        Sales = group.Sum(detail => detail.MorningDemand) + group.Sum(detail => detail.EveningDemand)
                    })
                    .ToList();
            }

        }


        public ActionResult Stock_PDFLink(string dateFrom, string dateTo)
        {
            var culture = "es-AR";
            string dateFormat = "dd/MM/yyyy";
            var DateFrom = DateTime.ParseExact(dateFrom, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            var DateTo = DateTime.ParseExact(dateTo, dateFormat, CultureInfo.CreateSpecificCulture(culture));
            long areaId = Convert.ToInt32(Session["areaid"]);
            int fYear = Convert.ToInt32(Session["fid"]);
            try
            {
                return new ActionAsPdf("Stock_PDF", new { DateFrom = DateFrom, DateTo = DateTo, finYear = fYear, area = areaId }) { FileName = "stock.pdf" };
            }
            catch
            {
                return RedirectToAction("MilkProductStockReport");
            }
        }

        [HttpGet]
        public ActionResult Stock_PDF(DateTime DateFrom, DateTime DateTo, int finYear, int area)
        {
            using (sinhamarketingEntities db = new sinhamarketingEntities())
            {

                var culture = "es-AR";
                string dateFormat = "dd/MM/yyyy";
                ViewBag.dateFrom = DateFrom.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.dateTo = DateTo.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                ViewBag.Area = db.OperationArea_MSTR.Where(r => r.Id == area).Select(s => s.AreaName).FirstOrDefault();
                var dateFrom = DateFrom.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                var dateTo = DateTo.ToString(dateFormat, CultureInfo.CreateSpecificCulture(culture));
                StockReportModelView model = new StockReportModelView();


                List<StockReportProduct> getProductStockOpening = GetProductOpening(dateFrom, finYear, area);

                List<StockReportProduct> getProPur = GetProPurchase(dateFrom, dateTo, finYear, area);

                List<StockReportProduct> getProSal = GetProSales(dateFrom, dateTo, finYear, area);

                List<StockReportProduct> getCloStock = GetClosiongStock(area);

                List<StockReportProduct> concatList = getProductStockOpening.Concat(getProPur)
                  .Concat(getProSal).Concat(getCloStock).ToList();

                List<StockReportMilk> getMilStockOpening = GetMilkOpening(dateFrom, finYear, area);

                List<StockReportMilk> getMilkPur = GetMilkPurchase(dateFrom, dateTo, finYear, area);

                List<StockReportMilk> getMilkSal = GetMilkSales(dateFrom, dateTo, finYear, area);

                List<StockReportMilk> concatListMilk = getMilStockOpening.Concat(getMilkPur).Concat(getMilkSal).ToList();

                var final = concatList.GroupBy(g => new { g.ProductId, g.ProductName, g.PackSize, g.UnitDesciption }).Select(s => new StockReportProduct
                {
                    ProductId = s.Key.ProductId,
                    ProductName = s.Key.ProductName,
                    PackSize = s.Key.PackSize,
                    UnitDesciption = s.Key.UnitDesciption,
                    OpeningStock = s.Sum(q => q.OpeningStock) ?? 0,
                    Purchase = s.Sum(q => q.Purchase) ?? 0,
                    Sales = s.Sum(q => q.Sales) ?? 0,
                    ClosingStock = s.Sum(q => q.ClosingStock)
                }).ToList();

                var finalMilk = concatListMilk.GroupBy(g => new { g.MilkId, g.MilkName }).Select(s => new StockReportMilk
                {
                    MilkId = s.Key.MilkId,
                    MilkName = s.Key.MilkName,
                    OpeningStock = s.Sum(q => q.OpeningStock) ?? 0,
                    Purchase = s.Sum(q => q.Purchase) ?? 0,
                    Sales = s.Sum(q => q.Sales) ?? 0,
                    ClosingStock = (s.Sum(q => q.OpeningStock) + s.Sum(q => q.Purchase)) - s.Sum(q => q.Sales) ?? 0
                }).ToList();

                model.listStockReportProduct = final;
                model.listStockMilk = finalMilk;
                return PartialView(model);
            }

        }
    }
}

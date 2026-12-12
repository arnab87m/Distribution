select top 1000 * from MilkDemand
select top 1000 * from MilkDemandDetail
select top 1000 * from Retailer_MSTR


select top 1000 D.MilkDemandId,D.MilkTypeId,D.MorningDemand,D.EveningDemand,D.Rate,
((D.MorningDemand + D.EveningDemand) * D.Rate)Total  from MilkDemand M
left outer join MilkDemandDetail D on M.Id=D.MilkDemandId

-- 2 record missmatch
select top 1000 D.MilkDemandId,M.Areaid,
sum(((D.MorningDemand + D.EveningDemand) * D.Rate))Total  from MilkDemand M
left outer join MilkDemandDetail D on M.Id=D.MilkDemandId group by D.MilkDemandId,M.Areaid
order by M.Areaid

-- Only match record
select top 1000 D.MilkDemandId,M.Areaid,
sum(((D.MorningDemand + D.EveningDemand) * D.Rate))Total  from MilkDemand M
right outer join MilkDemandDetail D on M.Id=D.MilkDemandId group by D.MilkDemandId,M.Areaid
order by M.Areaid

-- Differane 
select M.Id,S.RetailerCode,M.Date,M.Areaid,M.TotalDemand ,a.Total from MilkDemand M
left outer join Retailer_MSTR S on M.RetailerId=S.Id
left outer join 
(select D.MilkDemandId,M.Areaid,
sum(((D.MorningDemand + D.EveningDemand) * D.Rate))Total  from MilkDemand M
right outer join MilkDemandDetail D on M.Id=D.MilkDemandId group by D.MilkDemandId,M.Areaid)a
on M.ID=a.MilkDemandId where M.TotalDemand <> a.Total order by S.RetailerCode 


-- Example Id	TotalDemand	Total
	--	23877	2915.80	3580.0000
	--  23737	5445.70	6442.0000
	--  33017	1595.00	2296.8000

select * from MilkDemand where id in(23877,23737,33017)
select * from MilkDemandDetail where MilkDemandId in(23877,23737,33017)



select D.MilkDemandId,M.Areaid,
sum(((D.MorningDemand + D.EveningDemand) * D.Rate))Total  from MilkDemand M
left outer join MilkDemandDetail D on M.Id=D.MilkDemandId group by D.MilkDemandId,M.Areaid
having D.MilkDemandId is null
order by M.Areaid


select top 1000 * from MilkDemand where id not in(select MilkDemandId from MilkDemandDetail)
select top 1000 * from MilkDemandDetail where MilkDemandId=176


--------------------------------------------------------------------------------------
select Top 1000 * from ProductDemand
select Top 1000 * from ProductDemandDetails


select S.RetailerCode,PD.Date,PD.AreaId,PD.TotalDemand, a.amount , PD.Vat Vat1, a.Vat from ProductDemand PD
left outer join Retailer_MSTR S on PD.RetailerId=S.Id
left outer join
(select P.ID,round(sum(D.Rate * isnull(D.Demand,0)),2) amount,round(sum(D.Rate * isnull(D.Demand,0) * D.VatPercentage/100),2)Vat from ProductDemand P
left outer join ProductDemandDetails D on P.Id=D.ProductDemandId  group by P.ID)a
on PD.ID=a.Id where ((PD.TotalDemand - a.amount > .1) or (a.amount - PD.TotalDemand > .1))
 or ((PD.Vat - a.Vat > .1) or (a.Vat - PD.Vat > .1))
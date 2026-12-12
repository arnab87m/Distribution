using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using System.Net;

namespace DistributionManagement.Models
{
    public class General
    {
        public void sendSMSLogin(String mobileNo, String Body)
        {
            try
            {
                String trimMobNo = mobileNo.Trim();
             

                string encodedBody = HttpUtility.UrlEncode(Body.Trim());

                byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(encodedBody);



                string url1 = "http://login.smstel.in/submitsms.jsp?user=sinham&key=d95f50e5dbXX&mobile=+91" + trimMobNo + "&message=" + encodedBody + "&senderid=RSINHA&accusage=1&entityid=1101687530000033145&tempid=1107161750267152532";


                //                HttpWebRequest myReq =
                //                    // (HttpWebRequest)WebRequest.Create("http://ubaid.tk/sms/sms.aspx?uid=" + uid + "&pwd=" + password +
                //                    //"&msg=" + message + "&phone=" + no + "&provider=way2sms");
                //(HttpWebRequest)WebRequest.Create(url1);
                //                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                //                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                //                string responseString = respStreamReader.ReadToEnd();
                //                respStreamReader.Close();
                //                myResp.Close();

                String response = String.Empty;

                System.Net.WebClient cl = new System.Net.WebClient();
                response = cl.DownloadString(url1);



            }
            catch (Exception ex)
            {

            }
        }

        public void sendSMSDemand(String mobileNo, String Body)
        {
            try
            {
                String trimMobNo = mobileNo.Trim();


                string encodedBody = HttpUtility.UrlEncode(Body.Trim());

                byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(encodedBody);



               // string url1 = "http://login.smstel.in/submitsms.jsp?user=sinham&key=d95f50e5dbXX&mobile=+91" + trimMobNo + "&message=" + encodedBody + "&senderid=RSINHA&accusage=1&entityid=1101687530000033145&tempid=1107165156565853304";

                //                HttpWebRequest myReq =
                //                    // (HttpWebRequest)WebRequest.Create("http://ubaid.tk/sms/sms.aspx?uid=" + uid + "&pwd=" + password +
                //                    //"&msg=" + message + "&phone=" + no + "&provider=way2sms");
                //(HttpWebRequest)WebRequest.Create(url1);
                //                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                //                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                //                string responseString = respStreamReader.ReadToEnd();
                //                respStreamReader.Close();
                //                myResp.Close();

                String response = String.Empty;

                System.Net.WebClient cl = new System.Net.WebClient();
                //response = cl.DownloadString(url1);
            }
            catch (Exception ex)
            {
            }
        }

  

        public void sendSMSEdit(String mobileNo, String Body)
        {
            try
            {
                String trimMobNo = mobileNo.Trim();


                string encodedBody = HttpUtility.UrlEncode(Body.Trim());

                byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(encodedBody);



                string url1 = "http://login.smstel.in/submitsms.jsp?user=sinham&key=d95f50e5dbXX&mobile=+91" + trimMobNo + "&message=" + encodedBody + "&senderid=RSINHA&accusage=1&entityid=1101687530000033145&tempid=1107165156606023252";

                //                HttpWebRequest myReq =
                //                    // (HttpWebRequest)WebRequest.Create("http://ubaid.tk/sms/sms.aspx?uid=" + uid + "&pwd=" + password +
                //                    //"&msg=" + message + "&phone=" + no + "&provider=way2sms");
                //(HttpWebRequest)WebRequest.Create(url1);
                //                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                //                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                //                string responseString = respStreamReader.ReadToEnd();
                //                respStreamReader.Close();
                //                myResp.Close();

                String response = String.Empty;

                System.Net.WebClient cl = new System.Net.WebClient();
                //response = cl.DownloadString(url1);
            }
            catch (Exception ex)
            {
            }
        }

        public void sendSMSDeposit(String mobileNo, String Body)
        {
            try
            {
                String trimMobNo = mobileNo.Trim();


                string encodedBody = HttpUtility.UrlEncode(Body.Trim());

                byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(encodedBody);



               string url1 = "http://login.smstel.in/submitsms.jsp?user=sinham&key=d95f50e5dbXX&mobile=+91" + trimMobNo + "&message=" + encodedBody + "&senderid=RSINHA&accusage=1&entityid=1101687530000033145&tempid=1107165156620241741";

                //                HttpWebRequest myReq =
                //                    // (HttpWebRequest)WebRequest.Create("http://ubaid.tk/sms/sms.aspx?uid=" + uid + "&pwd=" + password +
                //                    //"&msg=" + message + "&phone=" + no + "&provider=way2sms");
                //(HttpWebRequest)WebRequest.Create(url1);
                //                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                //                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                //                string responseString = respStreamReader.ReadToEnd();
                //                respStreamReader.Close();
                //                myResp.Close();

                String response = String.Empty;

                System.Net.WebClient cl = new System.Net.WebClient();
                //response = cl.DownloadString(url1);
            }
            catch (Exception ex)
            {
            }
        }
    }

    public class SendNotification
    {
        public long? RetailerId { get; set; }
        public string Message { get; set; }
    }
}
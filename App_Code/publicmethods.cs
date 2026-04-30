using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

/// <summary>
/// Summary description for publicmethods
/// </summary>
public class publicmethods
{
	public publicmethods()
	{
		//
		// TODO: Add constructor logic here
		//

	}
    
       

    public float getliverate()
    {
        float Rate = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT TOP 1 CKR=([CurrentCoinRate]) FROM [dbo].[tbl_CurrentCoinRate]");
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = 2500;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                Rate = float.Parse(dtb.Rows[0]["CKR"].ToString());
            }
            else
            {
                Rate = 0;
            }
        }
        catch (Exception)
        {
            Rate = 0;
        }
        return Rate;
    }
    public float GetRate(string coincode)
    {
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)(0xc0 | 0x300 | 0xc00);
        float Rate = 0;
        try
        {
            //"Bearer aZyAs0ynGvmOSNyyAOkJauiV";
            //string AccessToken = "aZyAs0ynGvmOSNyyAOkJauiV";
            string link = "";
            link = "https://api.livecoinwatch.com/coins/single";

            var myUri = new Uri(link);
            var myWebRequest = WebRequest.Create(myUri);
            var myHttpWebRequest = (HttpWebRequest)myWebRequest;
            //myHttpWebRequest.PreAuthenticate = true;
            //var authHeader = "OAuth  oauth_consumer_key=awj0LXYx6yeiphfnx1p01iXKY9u1l7QP5nfgJz4T";

            myHttpWebRequest.ContentType = "application/json; charset=utf-8";
            myHttpWebRequest.Method = "POST";
            myHttpWebRequest.Accept = "application/json";

            myHttpWebRequest.Headers.Add("X-API-Key", "62f85deb-5a35-43ab-a4c1-5f267a5c4f39");
            //myHttpWebRequest.Headers.Add("Accept", "appication/json");


            order_Request rt = new order_Request();
            rt.currency = "USD";
            rt.code = coincode;
            rt.meta = true;

            //{"order_id":129319,"payment_detail":"","payment_txn_id":"1234567890","confirmed_by":"1"}
            using (var streamWriter = new StreamWriter(myHttpWebRequest.GetRequestStream()))
            {
                string json = new JavaScriptSerializer().Serialize(rt);
                streamWriter.Write(json);
            }

            Root myDeserializedObjList = new Root();
            using (WebResponse response = myHttpWebRequest.GetResponse())
            {
                //Console.WriteLine("Won't get here");
                var responseStream = response.GetResponseStream();
                if (responseStream != null)
                {
                    var myStreamReader = new StreamReader(responseStream, Encoding.UTF8);
                    var responseString = myStreamReader.ReadToEnd();
                    myDeserializedObjList = JsonConvert.DeserializeObject<Root>(responseString);
                    Rate = myDeserializedObjList.rate;
                }
            }

        }
        catch (Exception ex)
        {
            Rate = 0;
            //MessageBox.Show("Some Error occured.. Please Try After Some Time " + ex.Message.ToString());
        }
        return Rate;
    }

    public class order_Request
    {
        public string currency { get; set; }
        public string code { get; set; }
        public bool meta { get; set; }
    }
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Delta
    {
        public double hour { get; set; }
        public double day { get; set; }
        public double week { get; set; }
        public double month { get; set; }
        public double quarter { get; set; }
        public double year { get; set; }
    }

    public class Links
    {
        public string website { get; set; }
        public string whitepaper { get; set; }
        public string twitter { get; set; }
        public string reddit { get; set; }
        public string telegram { get; set; }
        public string discord { get; set; }
        public string medium { get; set; }
        public string instagram { get; set; }
    }

    public class Root
    {
        public string name { get; set; }
        public Int64 rank { get; set; }
        public Int64 age { get; set; }
        public string color { get; set; }
        public string png32 { get; set; }
        public string png64 { get; set; }
        public string webp32 { get; set; }
        public string webp64 { get; set; }
        public Int64 exchanges { get; set; }
        public Int64 markets { get; set; }
        public Int64 pairs { get; set; }
        public List<string> categories { get; set; }
        public double allTimeHighUSD { get; set; }
        public long circulatingSupply { get; set; }
        public long totalSupply { get; set; }
        public object maxSupply { get; set; }
        public Links links { get; set; }
        public float rate { get; set; }
        public Int64 volume { get; set; }
        public long cap { get; set; }
        public Int64 liquidity { get; set; }
        public Delta delta { get; set; }
    }


}
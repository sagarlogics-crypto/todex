using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Text;
using System.Web.Services;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using System.Configuration;

/// <summary>
/// Summary description for trx_Account
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class trx_Account : System.Web.Services.WebService
{
    int maxtry = 1;
    string RAddress = "";
    string privatekey = "";
    DataUtility objDUT = new DataUtility();
    Utility objUT = new Utility();
    public trx_Account()
    {
        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }
    //[WebMethod]
    [WebMethod(enableSession: true)]
    public Result_wallet checkBalance(RegisterRequest objRegisterRequest)
    {
        Result_wallet obj = new Result_wallet();
        try
        {
            double coins = Convert.ToDouble(objRegisterRequest.CrypToAmt);
            double wallet = DAL_GSTGlobal.SelectMembersEarnedWallet(objRegisterRequest.UID);
            if (wallet >= coins)
            {
                obj.amount = wallet;
                obj.status = "true";
            }
            else
            {
                obj.status = "false";
                obj.amount = wallet;
            }
            return obj;
        }
        catch (Exception)
        {
            obj.status = "false";
            obj.amount = 0.00;
            return obj;
        }
    }

    [WebMethod(enableSession: true)]
    public Result_wallet_p checkBalancec(RegisterRequest objRegisterRequest)
    {
        Result_wallet_p obj = new Result_wallet_p();
        try
        {
            double coins = Convert.ToDouble(objRegisterRequest.CrypToAmt);
            double wallet = DAL_GSTGlobal.SelectMembersWallet(objRegisterRequest.UID);
            if (wallet >= coins)
            {
                obj.amount = wallet;
                obj.status = "true";
                obj.mes = ConfigurationManager.AppSettings["vk"].ToString();
            }
            else
            {
                obj.status = "false";
                obj.amount = wallet;
                obj.mes = "";
            }
            return obj;
        }
        catch (Exception)
        {
            obj.status = "false";
            obj.amount = 0.00;
            obj.mes = "";
            return obj;
        }
    }
    [WebMethod(enableSession: true)]
    public Result_wallet_p checkBalancee(RegisterRequest objRegisterRequest)
    {
        Result_wallet_p obj = new Result_wallet_p();
        try
        {
            double coins = Convert.ToDouble(objRegisterRequest.CrypToAmt);
            double wallet = DAL_GSTGlobal.SelectMembersEarnedWallet(objRegisterRequest.UID);
            if (wallet >= coins)
            {
                obj.amount = wallet;
                obj.status = "true";
                obj.mes = "0x55f6f2a011d92d0204ad4bda532da2da3fcb32dc8e81befad03fcab8714732da";// ConfigurationManager.AppSettings["vk"].ToString();
            }
            else
            {
                obj.status = "false";
                obj.amount = wallet;
                obj.mes = "";
            }
            return obj;
        }
        catch (Exception)
        {
            obj.status = "false";
            obj.amount = 0.00;
            obj.mes = "";
            return obj;
        }
    }

    [WebMethod(enableSession: true)]
    public Result_wallet_p checkBalanceR(RegisterRequest objRegisterRequest)
    {
        Result_wallet_p obj = new Result_wallet_p();
        try
        {
            double coins = Convert.ToDouble(objRegisterRequest.CrypToAmt);
            double wallet = DAL_GSTGlobal.SelectMembersRePurchaseWallet(objRegisterRequest.UID);
            if (wallet >= coins)
            {
                obj.amount = wallet;
                obj.status = "true";
                obj.mes = "0x55f6f2a011d92d0204ad4bda532da2da3fcb32dc8e81befad03fcab8714732da";// ConfigurationManager.AppSettings["vk"].ToString();
            }
            else
            {
                obj.status = "false";
                obj.amount = wallet;
                obj.mes = "";
            }
            return obj;
        }
        catch (Exception)
        {
            obj.status = "false";
            obj.amount = 0.00;
            obj.mes = "";
            return obj;
        }
    }

    public class Result_wallet
    {
        public string status { get; set; }
        public double amount { get; set; }
    }
    public class Result_wallet_p
    {
        public string status { get; set; }
        public double amount { get; set; }
        public string mes { get; set; }
    }   

    //[WebMethod]
    [WebMethod(enableSession: true)]
    public Result SellTokenc(RegisterRequest objRegisterRequest)
    {
        Result obj = new Result();
        try
        {
            objRegisterRequest.txn = objRegisterRequest.txn.Trim();
            objRegisterRequest.RAddress = objRegisterRequest.RAddress.Trim();
            if (Utility.checkSqlInjection(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (String.IsNullOrEmpty(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.amountusd))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.UID))
            {
                obj.status = "failed";
                return obj;
            }

            SqlCommand cmd = new SqlCommand("Insert_CryptoWalletRequests");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@RequestFor", "WITHDRAW");
            cmd.Parameters.AddWithValue("@BalnceAtTime", 0.00);//Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestAmount", Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestBy", objRegisterRequest.UID);
            cmd.Parameters.AddWithValue("@RequestAddress", objRegisterRequest.RAddress);

            cmd.Parameters.AddWithValue("@LivePrice_Per_Dollar", Convert.ToDecimal(1));
            cmd.Parameters.AddWithValue("@TotalCoins", Convert.ToDouble(objRegisterRequest.CrypToAmt));
            cmd.Parameters.AddWithValue("@Coin_Name", objRegisterRequest.name);
            cmd.Parameters.AddWithValue("@Remarks", objRegisterRequest.txn);
            cmd.Parameters.AddWithValue("@PaymentMode", "");
            cmd.Parameters.AddWithValue("@ForWallet", "CASH");
            cmd.Parameters.AddWithValue("@PaymentRemarks", objRegisterRequest.RecAddress);
            cmd.Parameters.AddWithValue("@PaymentRefNo", objRegisterRequest.txn);
            int y = Dataacces.Dataconnect.ExecuteQuery(cmd);

            if (y == 0)
            {
                obj.status = "failed";
                obj.message = "Deposit amount not in a correct slab format";
                return obj;
            }
            else
            {

                obj.status = "success";
                obj.message = y.ToString();
                return obj;
            }
        }
        catch (Exception ex)
        {
            obj.status = "failed";
            obj.message = ex.ToString();
            return obj;
        }
    }


    //[WebMethod]
    [WebMethod(enableSession: true)]
    public Result SellTokene(RegisterRequest objRegisterRequest)
    {
        Result obj = new Result();
        try
        {
            objRegisterRequest.txn = objRegisterRequest.txn.Trim();
            objRegisterRequest.RAddress = objRegisterRequest.RAddress.Trim();
            if (Utility.checkSqlInjection(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (String.IsNullOrEmpty(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.amountusd))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.UID))
            {
                obj.status = "failed";
                return obj;
            }

            SqlCommand cmd = new SqlCommand("Insert_CryptoWalletRequests");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@RequestFor", "WITHDRAW");
            cmd.Parameters.AddWithValue("@BalnceAtTime", 0.00);//Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestAmount", Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestBy", objRegisterRequest.UID);
            cmd.Parameters.AddWithValue("@RequestAddress", objRegisterRequest.RAddress);

            cmd.Parameters.AddWithValue("@LivePrice_Per_Dollar", Convert.ToDecimal(1));
            cmd.Parameters.AddWithValue("@TotalCoins", Convert.ToDouble(objRegisterRequest.CrypToAmt));
            cmd.Parameters.AddWithValue("@Coin_Name", objRegisterRequest.name);
            cmd.Parameters.AddWithValue("@Remarks", objRegisterRequest.txn);
            cmd.Parameters.AddWithValue("@PaymentMode", "");
            cmd.Parameters.AddWithValue("@ForWallet", "EARNING");
            cmd.Parameters.AddWithValue("@PaymentRemarks", objRegisterRequest.RecAddress);
            cmd.Parameters.AddWithValue("@PaymentRefNo", objRegisterRequest.txn);
            int y = Dataacces.Dataconnect.ExecuteQuery(cmd);

            if (y == 0)
            {
                obj.status = "failed";
                obj.message = "Deposit amount not in a correct slab format";
                return obj;
            }
            else
            {

                obj.status = "success";
                obj.message = y.ToString();
                return obj;
            }
        }
        catch (Exception ex)
        {
            obj.status = "failed";
            obj.message = ex.ToString();
            return obj;
        }
    }
    //[WebMethod]
    [WebMethod(enableSession: true)]
    public Result SellTokenR(RegisterRequest objRegisterRequest)
    {
        Result obj = new Result();
        try
        {
            objRegisterRequest.txn = objRegisterRequest.txn.Trim();
            objRegisterRequest.RAddress = objRegisterRequest.RAddress.Trim();
            if (Utility.checkSqlInjection(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (String.IsNullOrEmpty(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.amountusd))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.UID))
            {
                obj.status = "failed";
                return obj;
            }

            SqlCommand cmd = new SqlCommand("Insert_CryptoWalletRequests");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@RequestFor", "WITHDRAW");
            cmd.Parameters.AddWithValue("@BalnceAtTime", 0.00);//Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestAmount", Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestBy", objRegisterRequest.UID);
            cmd.Parameters.AddWithValue("@RequestAddress", objRegisterRequest.RAddress);

            cmd.Parameters.AddWithValue("@LivePrice_Per_Dollar", Convert.ToDecimal(1));
            cmd.Parameters.AddWithValue("@TotalCoins", Convert.ToDouble(objRegisterRequest.CrypToAmt));
            cmd.Parameters.AddWithValue("@Coin_Name", objRegisterRequest.name);
            cmd.Parameters.AddWithValue("@Remarks", objRegisterRequest.txn);
            cmd.Parameters.AddWithValue("@PaymentMode", "");
            cmd.Parameters.AddWithValue("@ForWallet", "REP");
            cmd.Parameters.AddWithValue("@PaymentRemarks", objRegisterRequest.RecAddress);
            cmd.Parameters.AddWithValue("@PaymentRefNo", objRegisterRequest.txn);
            int y = Dataacces.Dataconnect.ExecuteQuery(cmd);

            if (y == 0)
            {
                obj.status = "failed";
                obj.message = "Deposit amount not in a correct slab format";
                return obj;
            }
            else
            {

                obj.status = "success";
                obj.message = y.ToString();
                return obj;
            }
        }
        catch (Exception ex)
        {
            obj.status = "failed";
            obj.message = ex.ToString();
            return obj;
        }
    }
    [WebMethod(enableSession: true)]
    public Result SellTokenZero(RegisterRequest objRegisterRequest)
    {
        Result obj = new Result();
        try
        {
            objRegisterRequest.txn = objRegisterRequest.txn.Trim();
            objRegisterRequest.RAddress = objRegisterRequest.RAddress.Trim();
            if (Utility.checkSqlInjection(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (String.IsNullOrEmpty(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.amountusd))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.UID))
            {
                obj.status = "failed";
                return obj;
            }

            SqlCommand cmd = new SqlCommand("Insert_CryptoWalletRequests");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@RequestFor", "WITHDRAW");
            cmd.Parameters.AddWithValue("@BalnceAtTime", 0.00);//Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestAmount", Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestBy", objRegisterRequest.UID);
            cmd.Parameters.AddWithValue("@RequestAddress", objRegisterRequest.RAddress);

            cmd.Parameters.AddWithValue("@LivePrice_Per_Dollar", Convert.ToDecimal(1));
            cmd.Parameters.AddWithValue("@TotalCoins", Convert.ToDouble(objRegisterRequest.CrypToAmt));
            cmd.Parameters.AddWithValue("@Coin_Name", objRegisterRequest.name);
            cmd.Parameters.AddWithValue("@Remarks", objRegisterRequest.txn);
            cmd.Parameters.AddWithValue("@PaymentMode", "");
            cmd.Parameters.AddWithValue("@ForWallet", "ZERO");
            cmd.Parameters.AddWithValue("@PaymentRemarks", objRegisterRequest.RecAddress);
            cmd.Parameters.AddWithValue("@PaymentRefNo", objRegisterRequest.txn);
            int y = Dataacces.Dataconnect.ExecuteQuery(cmd);

            if (y == 0)
            {
                obj.status = "failed";
                obj.message = "Deposit amount not in a correct slab format";
                return obj;
            }
            else
            {

                obj.status = "success";
                obj.message = y.ToString();
                return obj;
            }
        }
        catch (Exception ex)
        {
            obj.status = "failed";
            obj.message = ex.ToString();
            return obj;
        }
    }
    //[WebMethod]
    [WebMethod(enableSession: true)]
    public Result BuyToken(RegisterRequest objRegisterRequest)
    {
        Result obj = new Result();
        try
        {
            //objRegisterRequest.txn = objRegisterRequest.txn.Trim();
            //objRegisterRequest.RAddress = objRegisterRequest.RAddress.Trim();
            //if (Utility.checkSqlInjection(objRegisterRequest.txn))
            //{
            //    obj.status = "failed";
            //    return obj;
            //}
            //if (String.IsNullOrEmpty(objRegisterRequest.txn))
            //{
            //    obj.status = "failed";
            //    return obj;
            //}
            //if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            //{
            //    obj.status = "failed";
            //    return obj;
            //}
            //if (Utility.checkSqlInjection(objRegisterRequest.amountusd))
            //{
            //    obj.status = "failed";
            //    return obj;
            //}
            //if (Utility.checkSqlInjection(objRegisterRequest.UID))
            //{
            //    obj.status = "failed";
            //    return obj;
            //}

            if (objRegisterRequest == null)
            {
                obj.status = "failed";
                obj.message = "Empty request";
                return obj;
            }

            // Basic trimming (null-safe)
            objRegisterRequest.txn = (objRegisterRequest.txn ?? "").Trim();
            objRegisterRequest.RAddress = (objRegisterRequest.RAddress ?? "").Trim();
            objRegisterRequest.UID = (objRegisterRequest.UID ?? "").Trim();
            objRegisterRequest.name = (objRegisterRequest.name ?? "USDT").Trim();

            // 1) Input validation (do not rely on client, but still sanity-check)
            if (string.IsNullOrEmpty(objRegisterRequest.txn))
            {
                obj.status = "failed";
                obj.message = "Transaction hash required";
                return obj;
            }

            if (Utility.checkSqlInjection(objRegisterRequest.txn) ||
                Utility.checkSqlInjection(objRegisterRequest.RAddress) ||
                Utility.checkSqlInjection(objRegisterRequest.UID))
            {
                obj.status = "failed";
                obj.message = "Invalid input";
                return obj;
            }

            // 2) Server-side: expected receiver address (DO NOT take from client)
            // TODO: Replace with your actual config/DB method.
            // Example: read from web.config or a table.
            string expectedReceiverAddressFromDb = GetExpectedUsdtReceiverAddress(); // <-- implement below
            if (string.IsNullOrEmpty(expectedReceiverAddressFromDb))
            {
                obj.status = "failed";
                obj.message = "Receiver wallet not configured on server";
                return obj;
            }

            // 3) Anti-replay: reject if txHash already used
            if (IsTxHashAlreadyUsed(objRegisterRequest.txn))
            {
                obj.status = "failed";
                obj.message = "This transaction hash is already used";
                return obj;
            }

            //// 4) Verify on-chain (receipt logs) - supports swap/router/transferFrom
            //var verifier = new UsdtReceiptVerifier("https://bsc-dataseed.binance.org");

            //// expectedMinAmount should come from invoice/slab/business rules
            //// For now: 10 USDT minimum (replace with your slab logic / invoice amount)
            //decimal expectedMinAmount = 10.0m;

            //UsdtVerifyResult res = await verifier.VerifyUsdtReceivedAsync(
            //    objRegisterRequest.txn,
            //    expectedReceiverAddressFromDb,
            //    expectedMinAmount
            //);

            //if (res == null || !res.IsOk)
            //{
            //    obj.status = "failed";
            //    obj.message = (res == null) ? "Verification failed" : res.Message;
            //    return obj;
            //}

            //// 5) IMPORTANT: Use server-verified amount (ignore client amountusd/CrypToAmt)
            //double verifiedAmountUsd = Convert.ToDouble(res.ReceivedAmount);

            decodehash dec = new decodehash();
            List<return_DecodedTxResult> rest = new List<return_DecodedTxResult>();
            rest = dec.decodetrxHash(objRegisterRequest.txn);

            if (rest == null || !rest[0].status)
            {
                obj.status = "failed";
                obj.message = (rest == null) ? "Verification failed" : rest[0].message;
                return obj;
            }

            // 5) IMPORTANT: Use server-verified amount (ignore client amountusd/CrypToAmt)
            double verifiedAmountUsd = Convert.ToDouble(rest[0].Amount);
            string receiver = rest[0].to.ToString();
            string CTR = System.Configuration.ConfigurationManager.AppSettings["CTR"];
            if (!string.Equals(CTR, rest[0].contract, StringComparison.OrdinalIgnoreCase))
            {
                obj.status = "failed";
                obj.message = (rest == null) ? "Verification failed" : "Invalid Contract Address";
                return obj;
            }

            if (!string.Equals(expectedReceiverAddressFromDb, rest[0].to, StringComparison.OrdinalIgnoreCase))
            {
                obj.status = "failed";
                obj.message = (rest == null) ? "Verification failed" : "Invalid Deposit Address";
                return obj;
            }
            SqlCommand cmd = new SqlCommand("Insert_CryptoWalletRequests");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@RequestFor", "ADDITION");
            cmd.Parameters.AddWithValue("@BalnceAtTime", 0.00);//Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestAmount", Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestBy", objRegisterRequest.UID);
            cmd.Parameters.AddWithValue("@RequestAddress", objRegisterRequest.RAddress);

            cmd.Parameters.AddWithValue("@LivePrice_Per_Dollar", "1");//Convert.ToDecimal(GetRate()));
            cmd.Parameters.AddWithValue("@TotalCoins", Convert.ToDouble(objRegisterRequest.CrypToAmt));
            cmd.Parameters.AddWithValue("@Coin_Name", objRegisterRequest.name);
            cmd.Parameters.AddWithValue("@Remarks", objRegisterRequest.txn);
            cmd.Parameters.AddWithValue("@PaymentMode", "");
            cmd.Parameters.AddWithValue("@ForWallet", "CASH");
            cmd.Parameters.AddWithValue("@PaymentRemarks", objRegisterRequest.RecAddress);
            cmd.Parameters.AddWithValue("@PaymentRefNo", objRegisterRequest.txn);
            int y = Dataacces.Dataconnect.ExecuteQuery(cmd);
           
            if (y == 0)
            {
                obj.status = "failed";
                obj.message = "Deposit amount not in a correct slab format";
                return obj;
            }
            else
            {
              
                obj.status = "success";
                obj.message = y.ToString();
                return obj;
            }
        }
        catch (Exception ex)
        {
            obj.status = "failed";
            obj.message = ex.ToString();
            return obj;
        }
    }
    // ------------------ Helpers you must implement ------------------

    private string GetExpectedUsdtReceiverAddress()
    {
        // Option A: read from web.config appSettings
        // return System.Configuration.ConfigurationManager.AppSettings["USDT_RECEIVER"];

        // Option B: hardcode (not recommended)
        // return "0xYourReceiverAddress";

        // Option C: fetch from DB table (recommended)
        // Return your master deposit address
        return System.Configuration.ConfigurationManager.AppSettings["USDT_RECEIVER"];
    }

    private bool IsTxHashAlreadyUsed(string txHash)
    {
        // ✅ Recommended: enforce UNIQUE constraint in DB on PaymentRefNo / txHash.
        // If you can’t, do a lookup here.

        // Example stub: always false
        // Replace with:
        // SELECT COUNT(1) FROM Tbl_CryptoWalletRequests WHERE PaymentRefNo=@txHash
        return false;
    }

    private void MarkTxHashUsed(string txHash)
    {
        // Optional if DB uniqueness already prevents duplicates
        // Example: insert into a TxUsed table
    }

    public float GetRate()
    {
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

            myHttpWebRequest.Headers.Add("X-API-Key", "5b1b468a-be54-4866-93ae-8bcb57e29dae");
            //myHttpWebRequest.Headers.Add("Accept", "appication/json");


            order_Request rt = new order_Request();
            rt.currency = "USD";
            rt.code = "TRX";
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
        catch (Exception)
        {
            Rate = 0;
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
        public int rank { get; set; }
        public int age { get; set; }
        public string color { get; set; }
        public string png32 { get; set; }
        public string png64 { get; set; }
        public string webp32 { get; set; }
        public string webp64 { get; set; }
        public int exchanges { get; set; }
        public int markets { get; set; }
        public int pairs { get; set; }
        public List<string> categories { get; set; }
        public double allTimeHighUSD { get; set; }
        public long circulatingSupply { get; set; }
        public long totalSupply { get; set; }
        public object maxSupply { get; set; }
        public Links links { get; set; }
        public float rate { get; set; }
        public int volume { get; set; }
        public long cap { get; set; }
        public int liquidity { get; set; }
        public Delta delta { get; set; }
    }

    [WebMethod]
    public Token GetTokenRate()
    { 
        DataTable dt = objDUT.GetDataTable("select *from settings where sid=14");

        Token tkn = new Token();
        tkn.UsdRate = Convert.ToDouble(dt.Rows[0][4].ToString());
        
        return tkn;
    }
    [WebMethod(enableSession: true)]
    public Result PurchasedWalletDeposit(RegisterRequest objRegisterRequest)
    {
        Result obj = new Result();
        try
        {
            objRegisterRequest.txn = objRegisterRequest.txn.Trim();
            objRegisterRequest.RAddress = objRegisterRequest.RAddress.Trim();
            if (Utility.checkSqlInjection(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (String.IsNullOrEmpty(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.amountusd))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.UID))
            {
                obj.status = "failed";
                return obj;
            }

            //SqlParameter[] arrParam = new SqlParameter[8];
            //arrParam[0] = new SqlParameter("@regno", SqlDbType.Decimal);
            //arrParam[0].Value = objRegisterRequest.UID;
            //arrParam[1] = new SqlParameter("@rkprice", SqlDbType.VarChar);
            //arrParam[1].Value = objRegisterRequest.amountusd;
            //arrParam[2] = new SqlParameter("@account", SqlDbType.VarChar);
            //arrParam[2].Value = objRegisterRequest.RAddress;

            //arrParam[3] = new SqlParameter("@txthash", SqlDbType.VarChar);
            //arrParam[3].Value = objRegisterRequest.txn;

            //arrParam[4] = new SqlParameter("@intResult", SqlDbType.Int);
            //arrParam[4].Direction = ParameterDirection.Output;
            //arrParam[5] = new SqlParameter("@coin", SqlDbType.VarChar);
            //arrParam[5].Value = objRegisterRequest.amountlist;
            //arrParam[6] = new SqlParameter("@LivePrice", SqlDbType.VarChar);
            //arrParam[6].Value = objRegisterRequest.LivePrice;
            //arrParam[7] = new SqlParameter("@ForMonth", SqlDbType.VarChar);
            //arrParam[7].Value = objRegisterRequest.CrypToAmt;

            ////************ Save Details in Database
            //int intResult = objDUT.ExecuteSqlSP(arrParam, "SP_WRCDeposit_Purchased");

            SqlCommand cmd = new SqlCommand("Insert_CryptoWalletRequests");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@RequestFor", "ADDITION");
            cmd.Parameters.AddWithValue("@BalnceAtTime", 0.00);
            cmd.Parameters.AddWithValue("@RequestAmount", Convert.ToDouble(objRegisterRequest.amountusd));
            cmd.Parameters.AddWithValue("@RequestBy", objRegisterRequest.UID);
            cmd.Parameters.AddWithValue("@RequestAddress", objRegisterRequest.RAddress);

            cmd.Parameters.AddWithValue("@LivePrice_Per_Dollar", Convert.ToDecimal(objRegisterRequest.LivePrice));
            cmd.Parameters.AddWithValue("@Coin_Name", objRegisterRequest.amountlist);
            cmd.Parameters.AddWithValue("@Remarks", "");
            cmd.Parameters.AddWithValue("@PaymentMode", "");
            cmd.Parameters.AddWithValue("@ForWallet", "CASH");
            cmd.Parameters.AddWithValue("@PaymentRemarks", objRegisterRequest.txn);
            cmd.Parameters.AddWithValue("@PaymentRefNo", objRegisterRequest.txn);
            int y = Dataacces.Dataconnect.ExecuteQuery(cmd);
            if (y == 0)
            {
                obj.status = "failed";
                obj.message = "Enter coin amount in correct format";
                return obj;
            }
            else
            { 
                obj.status = "success";
                obj.message = y.ToString();
                return obj;
            }
        }
        catch (Exception ex)
        {
            obj.status = "failed";
            obj.message = ex.ToString();
            return obj;
        }
    }


    [WebMethod(enableSession: true)]
    public Result registernew(RegisterRequest objRegisterRequest)
    {
        Result obj = new Result();
        try
        {
            if (Utility.checkSqlInjection(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (String.IsNullOrEmpty(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.RAddress))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.amountusd))
            {
                obj.status = "failed";
                return obj;
            }

            SqlCommand cmd = new SqlCommand("GST_UserRegistration");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserName", "");
            cmd.Parameters.AddWithValue("@UserEmailId", objRegisterRequest.RAddress.Trim());
            cmd.Parameters.AddWithValue("@UserCode", "");
            cmd.Parameters.AddWithValue("@UserSponsor_Code", objRegisterRequest.referrer.Trim());
            cmd.Parameters.AddWithValue("@Upliner_Code", objRegisterRequest.referrer.Trim());
            cmd.Parameters.AddWithValue("@UserPassword", "");

            cmd.Parameters.AddWithValue("@UserMobileNo", "");
            cmd.Parameters.AddWithValue("@USerPanNo", "");

            cmd.Parameters.AddWithValue("@BankBranch", "");// txtBankBranch.Text.Trim());
            cmd.Parameters.AddWithValue("@NameInBank", "");// txtNameInBank.Text.Trim());
            cmd.Parameters.AddWithValue("@AccountNo", "");// txtBankAccount.Text.Trim());
            cmd.Parameters.AddWithValue("@IfscCode", "");// txtBankIFSC.Text.Trim());

            cmd.Parameters.AddWithValue("@BitCoinAccntDetail", objRegisterRequest.txn.Trim());
            cmd.Parameters.AddWithValue("@PayTmAccount", "");// txtPayTm.Text.Trim());
            cmd.Parameters.AddWithValue("@AlternateNo", "");
            cmd.Parameters.AddWithValue("@GroupName", "");//lblSelectedSide.Text);
            cmd.Parameters.AddWithValue("@Amount", objRegisterRequest.amountusd.Trim());
            cmd.Parameters.AddWithValue("@TopupBy", objRegisterRequest.referrer.Trim());//Session["UserCode"].ToString());//lblSelectedSide.Text);

            DataTable dtResult = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtResult = DC.RetrieveRecordsdt(dtResult, cmd);
            if (dtResult.Rows.Count > 0)
            {
                if (dtResult.Columns.Count > 3)
                {
                    obj.status = "success";
                    obj.message = "Registered successfully.";
                    return obj;
                }
                else
                {
                    obj.status = "failed";
                    obj.message = dtResult.Rows[0]["MSG"].ToString();
                    return obj;
                }
            }
            else
            {
                obj.status = "failed";
                obj.message = "Enter coin amount in correct format";
                return obj;
            }
        }
        catch (Exception ex)
        {
            obj.status = "failed";
            obj.message = ex.ToString();
            return obj;
        }
    }


    [WebMethod(enableSession: true)]
    public Result activate(RegisterRequest objRegisterRequest)
    {
        Result obj = new Result();
        try
        {
            if (Utility.checkSqlInjection(objRegisterRequest.txn))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.UID))
            {
                obj.status = "failed";
                return obj;
            }
            if (String.IsNullOrEmpty(objRegisterRequest.amountusd))
            {
                obj.status = "failed";
                return obj;
            }
            if (String.IsNullOrEmpty(objRegisterRequest.referrer))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.productid))
            {
                obj.status = "failed";
                return obj;
            }
            if (Utility.checkSqlInjection(objRegisterRequest.productname))
            {
                obj.status = "failed";
                return obj;
            }

            SqlCommand cmd = new SqlCommand("ActivationPowerQAuto");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserCode", objRegisterRequest.UID.Trim());
            cmd.Parameters.AddWithValue("@Amount", objRegisterRequest.amountusd.Trim());
            cmd.Parameters.AddWithValue("@TopupBy", objRegisterRequest.referrer.Trim());
            cmd.Parameters.AddWithValue("@FromWallet", "CASH");

            cmd.Parameters.AddWithValue("@ProductId", objRegisterRequest.productid);
            cmd.Parameters.AddWithValue("@ProductName", objRegisterRequest.productname);
            cmd.Parameters.AddWithValue("@Hash", objRegisterRequest.txn);

            int y=Dataacces.Dataconnect.ExecuteQuery(cmd);
            if (y > 0)
            {
                    obj.status = "success";
                    obj.message = "Activated successfully.";
                    return obj;
            }
            else
            {
                obj.status = "failed";
                obj.message = "Something went wrong. try again later";
                return obj;
            }
        }
        catch (Exception ex)
        {
            obj.status = "failed";
            obj.message = ex.ToString();
            return obj;
        }
    }
}
public class Token
{
    public double UsdRate { get; set; }
    public double BnbRate { get; set; }
}
public class RegisterRequest
{
    public string SID { get; set; }
    public string UID { get; set; }
    public string RAddress { get; set; }
    public string txn { get; set; }
    public string address { get; set; }
    public string amountlist { get; set; }
    public string amountusd { get; set; }
    public string LivePrice { get; set; }
    public string CrypToAmt { get; set; }
    public string kid { get; set; }
    public string name { get; set; }
    public string mobile { get; set; }
    public string email { get; set; }
    public string password { get; set; }
    public string RecAddress { get; set; }

    public string id { get; set; }
    public string firstname { get; set; }
    public string lastname { get; set; }
    public string affiliate_level { get; set; }
    public string is_affiliate { get; set; }
    public string created_at { get; set; }
    public string referrer { get; set; }
    public string referrer_id { get; set; }
    public string productid { get; set; }
    public string productname { get; set; }

}
public class PaymentRequest
{
    public string address { get; set; }
    public string SponsorId { get; set; }
    public string Amount { get; set; }
    public string status { get; set; }
    public string message { get; set; }
}



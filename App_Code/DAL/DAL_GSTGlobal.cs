using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Net;
using System.Reflection;
using System.IO;
using System.Text;
using Newtonsoft.Json;

/// <summary>
/// Summary description for DAL_Login
/// </summary>
public class DAL_GSTGlobal
{
    public DAL_GSTGlobal()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public DataTable ToDataTable<T>(List<T> items)
    {
        DataTable dataTable = new DataTable(typeof(T).Name);
        //Get all the properties by using reflection   
        PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (PropertyInfo prop in Props)
        {
            //Setting column names as Property names  
            dataTable.Columns.Add(prop.Name);
        }
        foreach (T item in items)
        {
            var values = new object[Props.Length];
            for (int i = 0; i < Props.Length; i++)
            {

                values[i] = Props[i].GetValue(item, null);
            }
            dataTable.Rows.Add(values);
        }

        return dataTable;
    }

    public static DataTable SelectProductPackagesForDll()
    {
        try
        {
            SqlCommand cmd = new SqlCommand("GST_select_Epin_package");
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtb = dt.RetrieveRecordsdt(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }

    }
    //public static List<T> Deserialize<T>(this string SerializedJSONString)
    //{
    //    var stuff = JsonConvert.DeserializeObject<List<T>>(SerializedJSONString);
    //    return stuff;
    //}
    public static DataTable SelectProductDetailByProduct(BE_GSTGlobal Property)
    {
        try
        {
            String Command = "";
            Command = "SELECT [ProductId],[PlanId],[ProductName],[ProductPrice],[ProductPeriod],[ProductIncomePer],[ProductServiceCharge],[ProductMonthlyPayout] ";
            Command += " FROM [dbo].[GST_Products] WHERE [ProductId]=" + Property.ProductId;
            SqlCommand cmd = new SqlCommand(Command);
            cmd.CommandType = CommandType.Text;
            DataTable dtnew = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtnew = dt.RetrieveRecordsdt(dtnew, cmd);
            return dtnew;
        }
        catch (Exception ex) { throw ex; }

    }
    public static DataTable SelectProductDetail()
    {
        try
        {
            String Command = "";
            Command = "SELECT [ProductId],[PlanId],[ProductName],[ProductPrice],[ProductPeriod],[ProductIncomePer],[ProductServiceCharge],[ProductMonthlyPayout] ";
            Command += " FROM [dbo].[GST_Products]";
            SqlCommand cmd = new SqlCommand(Command);
            cmd.CommandType = CommandType.Text;
            DataTable dtnew = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtnew = dt.RetrieveRecordsdt(dtnew, cmd);
            return dtnew;
        }
        catch (Exception ex) { throw ex; }

    }
    public static DataTable ValidateUser(BE_GSTGlobal Prop)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("GST_ValidateSponsorCode");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserSponsorCode", Prop.UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    Cls_sp cls = new Cls_sp();
    public void Relationddl( ref DropDownList ddlRelation)
    {

        DataTable dtrelation = new DataTable();
        dtrelation = cls.select_relation();
        ddlRelation.DataSource = dtrelation;

        ddlRelation.DataTextField = "Relation";
        ddlRelation.DataValueField = "Relation";

        ddlRelation.DataBind();
        ddlRelation.AppendDataBoundItems = true;
        ddlRelation.SelectedIndex = 0;

    }

    public static DataSet SelectMemberDetails(BE_GSTGlobal Prop)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("GST_MemberDetails");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", Prop.UserCode);
            DataSet dts = new DataSet();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dts = DC.RetrieveRecords(dts, cmd);
            return dts;
        }
        catch (Exception ex) { throw ex; }
    }
    public static DataTable SelectMembersList(BE_GSTGlobal Prop)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.VW_GSTSelectMembersList " + Prop.Condition);
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public static DataSet SelectMembersTree(string UserCode)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("[GST_MyDownlineTree]");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataSet dtb = new DataSet();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecords(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public static DataTable SelectMyDownlinesAll(string UserCode, string Type)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("GST_MyDownlineAll");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dts = new DataTable();
            DataTable dtResult = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dts = DC.RetrieveRecordsdt(dts, cmd);

            if (Type != "")
            {
                if (dts.Select("Geneology='" + Type + "'").Count() > 0)
                {
                    dtResult = dts.Select("Geneology='" + Type + "'").CopyToDataTable();
                }
                else
                {
                    dtResult = null;
                }
            }
            else
            {
                dtResult = dts;
            }

            return dtResult;
        }
        catch (Exception ex) { throw ex; }
    }
    public static void SelectMonth(ref DropDownList ddlMonth)
    {
        SqlCommand cmd = new SqlCommand("SELECT [MonthName],[MonthValue],[MonthStartValue],[MonthEndValue]  FROM [dbo].[MonthName] ORDER BY MonthValue");
        cmd.CommandType = CommandType.Text;
        //cmd.Connection = objcon;
        cmd.CommandTimeout = 2500;
        DataTable dts = new DataTable();
        Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
        dts = DC.RetrieveRecordsdt(dts, cmd);
        ddlMonth.DataSource = dts;
        ddlMonth.DataValueField = "MonthValue";
        ddlMonth.DataTextField = "MonthName";
        ddlMonth.DataBind();
        ddlMonth.Items.Insert(0, "SELECT MONTH");
    }
    public static double SelectMembersWallet(string UserCode)
    {
        double WalletAmount = 0.00;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([WalletAmount],0.00) AS WalletAmount FROM [dbo].[MemberWallet] WHERE [WalletOwner]=@UserCode");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                WalletAmount = Convert.ToDouble(dtb.Rows[0][0].ToString());
            }
            return WalletAmount;
        }
        catch (Exception ex) { throw ex; }
    }
    public static double SelectMembersEarnedWallet(string UserCode)
    {
        double WalletAmount = 0.00;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([EarnedWalletAmount],0.00) AS WalletAmount FROM [dbo].[MemberWallet] WHERE [WalletOwner]=@UserCode");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                WalletAmount = Convert.ToDouble(dtb.Rows[0][0].ToString());
            }
            return WalletAmount;
        }
        catch (Exception ex) { throw ex; }
    }
    public static double SelectMembersNonWorkingWallet(string UserCode)
    {
        double WalletAmount = 0.00;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([NonWorkingWallet],0.00) AS WalletAmount FROM [dbo].[MemberWallet] WHERE [WalletOwner]=@UserCode");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                WalletAmount = Convert.ToDouble(dtb.Rows[0][0].ToString());
            }
            return WalletAmount;
        }
        catch (Exception ex) { throw ex; }
    }
    public static double SelectMembersRePurchaseWallet(string UserCode)
    {
        double WalletAmount = 0.00;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([RePurchaseWalletAmount],0.00) AS WalletAmount FROM [dbo].[MemberWallet] WHERE [WalletOwner]=@UserCode");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                WalletAmount = Convert.ToDouble(dtb.Rows[0][0].ToString());
            }
            return WalletAmount;
        }
        catch (Exception ex) { throw ex; }
    }
    public static double SelectMembersRechargeWallet(string UserCode)
    {
        double WalletAmount = 0.00;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([RechargeWallet],0.00) AS WalletAmount FROM [dbo].[MemberWallet] WHERE [WalletOwner]=@UserCode");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                WalletAmount = Convert.ToDouble(dtb.Rows[0][0].ToString());
            }
            return WalletAmount;
        }
        catch (Exception ex) { throw ex; }
    }
    public static double SelectMembersUpgradeWallet(string UserCode)
    {
        double WalletAmount = 0.00;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([UpgradeWallet],0.00) AS WalletAmount FROM [dbo].[MemberWallet] WHERE [WalletOwner]=@UserCode");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                WalletAmount = Convert.ToDouble(dtb.Rows[0][0].ToString());
            }
            return WalletAmount;
        }
        catch (Exception ex) { throw ex; }
    }
    public static DataTable SelectMembersWalletHistory(string FromDate, string ToDate, string UserCode, string TrType)
    {

        try
        {
            SqlCommand cmd = new SqlCommand("SelectWalletHistory");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@ToDate", ToDate);
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            cmd.Parameters.AddWithValue("@TransactionType", TrType);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }

    public static string SelectMembersMPIN(string UserCode)
    {
        string MPIN = "";
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([MPIN],'') AS MPIN FROM [dbo].[GST_Tbl_UserRegistration] WHERE [UserCode]=@UserCode");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                MPIN = Convert.ToString(dtb.Rows[0][0].ToString());
            }
            return MPIN;
        }
        catch (Exception ex) { throw ex; }
    }
    public static DataTable SelectMembersComplainHistory(string FromDate, string ToDate, string UserCode, string TrType)
    {

        try
        {
            SqlCommand cmd = new SqlCommand("SelectComplainHistory");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@ToDate", ToDate);
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            cmd.Parameters.AddWithValue("@ComplainType", TrType);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public static DataSet SelectMembersComplainHistoryBYId(int ComplainId)
    {

        try
        {
            SqlCommand cmd = new SqlCommand("SelectComplainHistoryById");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@ComplainId", ComplainId);
            DataSet dtb = new DataSet();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecords(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public static bool SendingMessages(string MobileNo, string msg, string SenderId)
    {
        bool result = false;
        if (MobileNo.Length == 10)
        {
            string link = "http://sms.preceptpay.com/api/sendhttp.php?authkey=6055AqTWhu8U5bb6698d&mobiles=" + MobileNo + "&message=" + msg + "&sender=" + SenderId + "&route=4";
            
            HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(link);
            HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
            System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
            string responseString = respStreamReader.ReadToEnd();
            respStreamReader.Close();
            if (myResp.StatusCode.ToString() == "OK")
            {
                result = true;
            }
            else
            {
                result = false;
            }
        }
        return result;
    }
    public static DataTable SelectItemDetail(int ItemId)
    {
        try
        {
            //String Command = "";
            //Command = "SELECT [ItemId],[ItemCode],[ItemName],[ItemRate],[ItemDiscount],DiscountedPrice=([ItemRate]-Isnull([ItemDiscount],0)) ";
            //Command += ",0 AS TaxRate,0 As TaxAmount FROM [dbo].[ItemList] WHERE ItemId=@ItemId";
            SqlCommand cmd = new SqlCommand("SelectItemById");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ItemId", ItemId);
            DataTable dtnew = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtnew = dt.RetrieveRecordsdt(dtnew, cmd);
            return dtnew;
        }
        catch (Exception ex) { throw ex; }

    }
    public static DataTable SelectItemDetail(int ItemId,string Color, string Size,string Unit,string Seller,double Qnty)
    {
        try
        {
            //String Command = "";
            //Command = "SELECT [ItemId],[ItemCode],[ItemName],[ItemRate],[ItemDiscount],DiscountedPrice=([ItemRate]-Isnull([ItemDiscount],0)) ";
            //Command += ",0 AS TaxRate,0 As TaxAmount FROM [dbo].[ItemList] WHERE ItemId=@ItemId";
            SqlCommand cmd = new SqlCommand("SelectItemDetailById");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ItemId", ItemId);
            cmd.Parameters.AddWithValue("@Color", Color);
            cmd.Parameters.AddWithValue("@Size", Size);
            cmd.Parameters.AddWithValue("@Unit", Unit);
            cmd.Parameters.AddWithValue("@Seller", Seller);
            cmd.Parameters.AddWithValue("@Qnty", Qnty);
            DataTable dtnew = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtnew = dt.RetrieveRecordsdt(dtnew, cmd);
            return dtnew;
        }
        catch (Exception ex) { throw ex; }

    }
    public void SelectProductDetailByPlan(ref DropDownList ddlProduct, int PlanId)
    {

        SqlCommand cmd = new SqlCommand("SELECT [ProductId],[PlanId],[ProductName]  FROM [dbo].[GST_Products] WHERE PlanId=@PlanId");
        cmd.CommandType = CommandType.Text;
        cmd.Parameters.AddWithValue("@PlanId", PlanId);
        cmd.CommandTimeout = 2500;
        DataTable dtbPlan = new DataTable();
        Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
        dtbPlan = DC.RetrieveRecordsdt(dtbPlan, cmd);
        ddlProduct.DataSource = dtbPlan;

        ddlProduct.DataTextField = "ProductName";
        ddlProduct.DataValueField = "ProductId";

        ddlProduct.DataBind();
        ddlProduct.Items.Insert(0, "Select Product");
    }

    public void SelectPlanDetailddl(ref DropDownList ddlPlan)
    {

        SqlCommand cmd = new SqlCommand("SelectPlanDetail");
        cmd.CommandType = CommandType.StoredProcedure;
        //cmd.Connection = objcon;
        cmd.CommandTimeout = 2500;
        DataTable dtbPlan = new DataTable();
        Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
        dtbPlan = DC.RetrieveRecordsdt(dtbPlan, cmd);
        ddlPlan.DataSource = dtbPlan;

        ddlPlan.DataTextField = "PlanName";
        ddlPlan.DataValueField = "PlanTypeId";

        ddlPlan.DataBind();
        ddlPlan.Items.Insert(0, "Select Plan");
    }


    public void SelectProvidersbyType(ref DropDownList ddlProvider, string service)
    {

        SqlCommand cmd = new SqlCommand("SELECT [RefId],[provider_id],[provider_name],[provider_code],[service],[provider_image],[status],[CompanyProfit],[UserProfit] FROM [dbo].[ProvidersDetail] WHERE [service]=@service");
        cmd.CommandType = CommandType.Text;
        cmd.Parameters.AddWithValue("@service", service);
        cmd.CommandTimeout = 2500;
        DataTable dtbPlan = new DataTable();
        Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
        dtbPlan = DC.RetrieveRecordsdt(dtbPlan, cmd);
        ddlProvider.DataSource = dtbPlan;

        ddlProvider.DataTextField = "provider_name";
        ddlProvider.DataValueField = "provider_id";

        ddlProvider.DataBind();
        ddlProvider.Items.Insert(0, "Select Operator / Provider");
    }
    public bool ValidateWallet(string Wallet, string Walletof, double Amount)
    {
        bool valid = false;

        if (Wallet == "CASH")
        {
            if (DAL_GSTGlobal.SelectMembersWallet(Walletof) >= Amount)
            {
                valid = true;
            }
        }
        else if (Wallet == "EARNING")
        {
            if (DAL_GSTGlobal.SelectMembersEarnedWallet(Walletof) >= Amount)
            {
                valid = true;
            }
        }
        else if (Wallet == "REPURCHASE")
        {
            if (DAL_GSTGlobal.SelectMembersRePurchaseWallet(Walletof) >= Amount)
            {
                valid = true;
            }
        }
        else if (Wallet == "RECHARGE")
        {
            if (DAL_GSTGlobal.SelectMembersRePurchaseWallet(Walletof) >= Amount)
            {
                valid = true;
            }
        }
        else if (Wallet == "UPGRADE")
        {
            if (DAL_GSTGlobal.SelectMembersUpgradeWallet(Walletof) >= Amount)
            {
                valid = true;
            }
        }
        else
        {
            valid = false;
        }

        return valid;
    }

    public bool RechargeTransaction()
    {
        bool valid = false;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([StopRecharge],0) AS StopRecharge FROM [dbo].[tblTransactionStop]");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                valid = Convert.ToBoolean(dtb.Rows[0][0].ToString());
            }
            return valid;
        }
        catch (Exception ex) { throw ex; }
    }

    public static bool CheckUserActive(string user)
    {
        bool valid = false;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT [Ploginid] FROM [dbo].[tbl_Pentausers01] WHERE [Ploginid]=@Ploginid");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Ploginid", user);
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                valid = true;
            }
            return valid;
        }
        catch (Exception ex) { throw ex; }
    }

    public static bool CheckUserActive180(string user)
    {
        bool valid = false;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT [Ploginid] FROM [dbo].[tbl_Pentausers01] WHERE [Ploginid]=@Ploginid AND UPH IS NOT NULL");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Ploginid", user);
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                valid = true;
            }
            return valid;
        }
        catch (Exception ex) { throw ex; }
    }
    public bool IMPSTransaction()
    {
        bool valid = false;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([StopIMPS],0) AS StopIMPS FROM [dbo].[tblTransactionStop]");
            cmd.CommandType = CommandType.Text;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                valid = Convert.ToBoolean(dtb.Rows[0][0].ToString());
            }
            return valid;
        }
        catch (Exception ex) { throw ex; }
    }

    public void fillddlState(ref DropDownList ddlState)
    {

        SqlCommand cmd = new SqlCommand("SELECT [StateName] FROM [dbo].[DistrictTable] GROUP BY StateName");
        cmd.CommandType = CommandType.Text;
        cmd.CommandTimeout = 2500;
        DataTable dtbPlan = new DataTable();
        Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
        dtbPlan = DC.RetrieveRecordsdt(dtbPlan, cmd);
        ddlState.DataSource = dtbPlan;

        ddlState.DataTextField = "StateName";
        ddlState.DataValueField = "StateName";

        ddlState.DataBind();
        ddlState.Items.Insert(0, "Select State");
    }

    public void SelectItemCategoryddl(ref DropDownList ddlPlan)
    {

        SqlCommand cmd = new SqlCommand("SelectItemcategory");
        cmd.CommandType = CommandType.StoredProcedure;
        //cmd.Connection = objcon;
        cmd.CommandTimeout = 2500;
        DataTable dtbPlan = new DataTable();
        Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
        dtbPlan = DC.RetrieveRecordsdt(dtbPlan, cmd);
        ddlPlan.DataSource = dtbPlan;

        ddlPlan.DataTextField = "CategoryName";
        ddlPlan.DataValueField = "CategoryId";

        ddlPlan.DataBind();
    }

    public void updatePayment(string ordercode, bool P, bool C, bool F, string remarks)
    {
        SqlCommand cmnd = new SqlCommand("UpdatePaymentStatus");
        cmnd.CommandType = CommandType.StoredProcedure;
        cmnd.Parameters.AddWithValue("@OrderCode", ordercode);
        cmnd.Parameters.AddWithValue("@IsPaid", P);
        cmnd.Parameters.AddWithValue("@IsPaymentCancelled", C);
        cmnd.Parameters.AddWithValue("@IsPaymentFailed", F);
        cmnd.Parameters.AddWithValue("@PaymentRemarks", remarks);
        int y = Dataacces.Dataconnect.ExecuteQuery(cmnd);
    }

    public static DataSet SelectColorSize()
    {
        try
        {
            SqlCommand cmd = new SqlCommand("SelectColorSize");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            DataSet dtb = new DataSet();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecords(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }


    public bool ValidateTransaction(string User, string wallet)
    {
        bool valid = true;
        try
        {
            SqlCommand cmd = new SqlCommand("ValidateUsersTransaction");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", User);
            cmd.Parameters.AddWithValue("@Wallet", wallet);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);
            if (dtb.Rows.Count > 0)
            {
                if (dtb.Rows[0][0].ToString() != "")
                {
                    valid = Convert.ToBoolean(dtb.Rows[0][0].ToString());
                }
            }
            return valid;
        }
        catch (Exception ex) { throw ex; }
    }
}
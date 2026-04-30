using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Reflection;

/// <summary>
/// Summary description for DAL_Login
/// </summary>
public class DAL_Recharge
{
    public DAL_Recharge()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable InsertRechargeTransaction(string MobileNumber, double RechargeAmount, int ProviderId, string UserCode, string PayId, string OperatorRefno, string RechargeStatus, string TrxStatus, string FromWallet, string message, string ClientId, string TrxType, string ForUser)
    {

        try
        {
            SqlCommand cmd = new SqlCommand("InsertRechargeTransaction");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@MobileNumber", MobileNumber);
            cmd.Parameters.AddWithValue("@RechargeAmount", RechargeAmount);
            cmd.Parameters.AddWithValue("@ProviderId", ProviderId);
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            cmd.Parameters.AddWithValue("@PayId",PayId);
            cmd.Parameters.AddWithValue("@OperatorRefno",OperatorRefno);
            cmd.Parameters.AddWithValue("@RechargeStatus",RechargeStatus);
            cmd.Parameters.AddWithValue("@TrxStatus", TrxStatus);
            cmd.Parameters.AddWithValue("@FromWallet", FromWallet);
            cmd.Parameters.AddWithValue("@ApiMessage", message);
            cmd.Parameters.AddWithValue("@ClientId", ClientId);
            cmd.Parameters.AddWithValue("@TrxType", TrxType);
            cmd.Parameters.AddWithValue("@ForUser", ForUser);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public DataTable SelectRechargeTransaction(string MobileNumber,string UserCode,string Services)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("SelectRechargeTransaction");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@MobileNumber", MobileNumber);
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            cmd.Parameters.AddWithValue("@Services", Services);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }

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
        else if (Wallet == "RECHARGE")
        {
            if (DAL_GSTGlobal.SelectMembersRePurchaseWallet(Walletof) >= Amount)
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

    public void SelectProvidersbyType(ref DropDownList ddlProvider, string service)
    {

        SqlCommand cmd = new SqlCommand("SelectProvidersDetail");
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Service", service);
        cmd.Parameters.AddWithValue("@status", "1");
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
    public bool IMPSTransaction()
    {
        bool valid = true;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT ISNULL([StopIMPS],0) AS StopIMPS FROM [dbo].[tblTransactionStop]  WHERE CONVERT(TIME,DATEADD(MINUTE,+330,GETUTCDATE()),108) BETWEEN CONVERT(TIME,[IMPSStart],108) AND CONVERT(TIME,[IMPSEnd],108)");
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
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;

/// <summary>
/// Summary description for DAL_Login
/// </summary>
public class DAL_IMPS
{
    public DAL_IMPS()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable InsertIMPSSender(string SenderId, string MobileNumber, string FirstName, string LastName, string ApiMessage, string SenderStatus, bool OTP, string UserCode, string Pincode, string A1, string A2)
    {

        try
        {
            SqlCommand cmd = new SqlCommand("InsertIMPSSender");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@SenderId", SenderId);
            cmd.Parameters.AddWithValue("@MobileNo", MobileNumber);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@ApiMessage", ApiMessage);
            cmd.Parameters.AddWithValue("@SenderStatus",SenderStatus);
            cmd.Parameters.AddWithValue("@OTP",OTP);
            cmd.Parameters.AddWithValue("@AddedBy", UserCode);
            cmd.Parameters.AddWithValue("@PinCode", Pincode);
            cmd.Parameters.AddWithValue("@AddressLine1", A1);
            cmd.Parameters.AddWithValue("@AddressLine2", A2);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public DataTable SelectSender(string UserCode)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("selectSender");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }

    }
    public DataTable SelectSenderById(string SenderId)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("SelectSenderById");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@SenderId", SenderId);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }

    }
    public DataTable InsertBeneficieries(string Beneficiaryid, string SenderId, string MobileNumber, string NameInBank, string AccountNumber, string IFSCCode, string BankName, string BankCode, string ApiMessage, string SenderStatus, bool OTP, string UserCode)
    {

        try
        {
            SqlCommand cmd = new SqlCommand("InsertBeneficieries");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@BeneficiaryId", Beneficiaryid);
            cmd.Parameters.AddWithValue("@SenderId", SenderId);
            cmd.Parameters.AddWithValue("@MobileNo", MobileNumber);
            cmd.Parameters.AddWithValue("@NameInBank", NameInBank);
            cmd.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            cmd.Parameters.AddWithValue("@IFSCCode", IFSCCode);
            cmd.Parameters.AddWithValue("@BankName", BankName);
            cmd.Parameters.AddWithValue("@BankCode", BankCode);
            cmd.Parameters.AddWithValue("@ApiMessage", ApiMessage);
            cmd.Parameters.AddWithValue("@BenStatus", SenderStatus);
            cmd.Parameters.AddWithValue("@OTP", OTP);
            cmd.Parameters.AddWithValue("@AddedBy", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }

    public DataTable SelectBeneficiaryList(string UserCode, bool Verified)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("SelectBeneficiaryList");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            cmd.Parameters.AddWithValue("@Verified", Verified);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }

    }

    public DataTable InsertBankTransactions(BE_IMPS prop)
    {

        try
        {
            SqlCommand cmd = new SqlCommand("InsertBankTransactions");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;@BeneficiaryId,@SenderId,@MobileNo,@NameInBank,@AccountNumber,@BankName,@ChannelType,@Amount,@Client_Id,@PayId,
//@OrderId,@TransactionId,@UTR,@ApiMessage,@TrStatus,@TransactionBy,DATEADD(MINUTE,330,GETDATE()),@TRXTransactionOn
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@BeneficiaryId", prop.beneficiaryid);
            cmd.Parameters.AddWithValue("@SenderId", prop.senderid);
            cmd.Parameters.AddWithValue("@MobileNo", prop.Mobile_number);
            cmd.Parameters.AddWithValue("@NameInBank", prop.name);
            cmd.Parameters.AddWithValue("@AccountNumber", prop.Accountnumber);
            cmd.Parameters.AddWithValue("@BankName", prop.BankName);
            cmd.Parameters.AddWithValue("@ChannelType", prop.ChannelType);
            cmd.Parameters.AddWithValue("@Amount", prop.amount);
            cmd.Parameters.AddWithValue("@Client_Id", prop.clientid);
            cmd.Parameters.AddWithValue("@PayId", prop.payid);
            cmd.Parameters.AddWithValue("@OrderId", prop.orderid);
            cmd.Parameters.AddWithValue("@TransactionId", prop.txnid);
            cmd.Parameters.AddWithValue("@UTR", prop.utr);

            cmd.Parameters.AddWithValue("@ApiMessage", prop.message);
            cmd.Parameters.AddWithValue("@TrStatus", prop.status);
            cmd.Parameters.AddWithValue("@TransactionBy", prop.AddedBy);
            cmd.Parameters.AddWithValue("@TRXTransactionOn", prop.transaction_date);
            cmd.Parameters.AddWithValue("@FromWallet", prop.fromWallet);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }

    public static DataTable SelectBankTransactions(string FromDate, string ToDate, string UserCode)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("SelectBankTransactions");
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Connection = objcon;
            cmd.CommandTimeout = 2500;
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@ToDate", ToDate);
            cmd.Parameters.AddWithValue("@UserCode", UserCode);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect DC = new Dataacces.Dataconnect();
            dtb = DC.RetrieveRecordsdt(dtb, cmd);

            return dtb;
        }
        catch (Exception ex) { throw ex; }

    }
}
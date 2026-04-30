using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for DAL_Login
/// </summary>
public class DAL_Login
{
	public DAL_Login()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public static DataSet ValidateLogin(BE_Login proplogin)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("Sp_ValidateLogin");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Login_Id", proplogin.LoginId);
            cmd.Parameters.AddWithValue("@Password",proplogin.UserPassword);
            cmd.Parameters.AddWithValue("@CompanyId", proplogin.CompanyId);
            DataSet dtb = new DataSet();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtb = dt.RetrieveRecords(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }

    }
}
//***************************************************
//  Creator Name    : Dipak Sinha    
//  Creation Date   : 17/10/2007
//  Reason          : To create all BL generic methods.
//  Updated By      :
//  Update Date     : 26/10/2007
//***************************************************

using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
/// <summary>
/// This class work as a Model,
/// all BL driven generic methods to be placed here.
/// </summary>
public class Utility
{
    public Utility()
    {
        //
        // TODO: Add constructor logic here
        //
    } 
    public static bool checkSqlInjection(string str)
    {
        var regexItem = new Regex("^[a-zA-Z0-9.@ ]*$");
        if (!regexItem.IsMatch(str))
        {
            return true;
        }
        return false;
    }
    public static bool checkSqlInjectionPass(string str)
    {
        var regexItem = new Regex("^[a-zA-Z0-9@#$. ]*$");
        if (!regexItem.IsMatch(str))
        {
            return true;
        }
        return false;
    }
    public static bool checkSqlInjectionMail(string str)
    {
        var regexItem = new Regex("^[a-zA-Z0-9@._]*$");
        if (!regexItem.IsMatch(str))
        {
            return true;
        }
        return false;
    }
    public string ShowMsg(MsgType msg)
    {
        switch (msg)
        {
            case MsgType.DELETE :
                return ConfigurationManager.AppSettings["DeleteMsg"].ToString();
                break;
            case MsgType.INSERT:
                return ConfigurationManager.AppSettings["InsertMsg"].ToString();
                break;
            case MsgType.ERROR:
                return ConfigurationManager.AppSettings["ErrorMsg"].ToString();
                break;
            case MsgType.ISEXIST :
                return ConfigurationManager.AppSettings["ExistMsg"].ToString();
                break;
            case MsgType.UPDATE :
                return ConfigurationManager.AppSettings["UpdateMsg"].ToString();
                break;
            case MsgType.UNDEFINE :
                return ConfigurationManager.AppSettings["UndefineMsg"].ToString();
                break;
            case MsgType.LOGINPASSWORD :
                return ConfigurationManager.AppSettings["LoginMsg"].ToString();
            case MsgType.PARENTNOT :
                return ConfigurationManager.AppSettings["ParentMsg"].ToString();
            case MsgType.PARENTFULL :
                return ConfigurationManager.AppSettings["ParentFullMsg"].ToString();
            case MsgType.PARENTNOTINTREE :
                return ConfigurationManager.AppSettings["ParetnTreeMsg"].ToString();
            case MsgType.Sponsor :
                return ConfigurationManager.AppSettings["SponsorMsg"].ToString();
            case MsgType.ASSOCIATE :
                return ConfigurationManager.AppSettings["AssociateMsg"].ToString();
            case MsgType.SPONSOREXIST :
                return ConfigurationManager.AppSettings["SponsorEMsg"].ToString();
            case MsgType.BOARD :
                return ConfigurationManager.AppSettings["BoardMsg"].ToString();
            case MsgType.STATENOT :
                return ConfigurationManager.AppSettings["StateMsg"].ToString();
            case MsgType.LOGINALREADY:
                return ConfigurationManager.AppSettings["LoginAlreadyMsg"].ToString();
            case MsgType.ACSTATEMENT:
                return ConfigurationManager.AppSettings["ACStatementMsg"].ToString();
            case MsgType.SPONSORLIST:
                return ConfigurationManager.AppSettings["SponsorList"].ToString();
            case MsgType.DOWNLINE:
                return ConfigurationManager.AppSettings["DownlineList"].ToString();
            case MsgType.CHILDLIST:
                return ConfigurationManager.AppSettings["ChildList"].ToString();
            default :
                return "Error !!";
                break;
        }
    } 
    public bool IsNumeric(string strValue)
    {
        string strValidChars = "0123456789";
        bool Flag = true;
        for (int i = 0; i < strValue.Length && Flag == true; i++)
        {
            char s = Convert.ToChar(strValue.Substring(i, 1));
            if (strValidChars.IndexOf(s) == -1)
            {
                Flag = false;
            }
        }
        return Flag; 
    } 
    public long GetRegistrationNo(string strValue)
    {
        long lngRegNos = 0;
        DataUtility objDUT = new DataUtility();
        string strLoginId = strValue.Trim();
        string strSqlRegno = " select regno from Member_master with (nolock) where (emailid = @strLoginId or loginid = @strLoginId or walletid=@strLoginId) ";
        SqlParameter[] arrParams = new SqlParameter[1];
        arrParams[0] = new SqlParameter("@strLoginId", SqlDbType.VarChar, 50);
        arrParams[0].Value = strLoginId;
        SqlDataReader dReader = objDUT.GetDataReader(arrParams, strSqlRegno);
        while (dReader.Read())
        {
            lngRegNos = Convert.ToInt64(dReader["Regno"]);
        }
        return lngRegNos; 
    }
    public long GetSponsor(string strValue)
    {
        long lngRegNos = 0;
        DataUtility objDUT = new DataUtility();
        string strLoginId = strValue.Trim();
        string strSqlRegno = " select regno from Member_master with (nolock) where (Emailid=@strLoginId) ";
        SqlParameter[] arrParams = new SqlParameter[1];
        arrParams[0] = new SqlParameter("@strLoginId", SqlDbType.VarChar, 50);
        arrParams[0].Value = strLoginId;
        SqlDataReader dReader = objDUT.GetDataReader(arrParams, strSqlRegno);
        while (dReader.Read())
        {
            lngRegNos = Convert.ToInt64(dReader["Regno"]);
        }
        return lngRegNos;
    }
    //public string messagebox(string msg)
    //{
    //    MessageBox.Show(msg);
    //    System.Windows.
    //}

    //public long GetRegistrationNo(string strValue)
    //{
    //    long lngRegNo = 0;
    //    long lngRegNos = 0;
    //    bool Flag = IsNumeric(strValue);
    //    // Create Datautility object.
    //    DataUtility objDUT = new DataUtility();
    //    if (Flag)
    //    {

    //        string lngRandomid = Convert.ToString(strValue.Trim());
    //        string strSql = " select regno from Member_master where Active=1 and memcode = @lngRandomid ";
    //        SqlParameter[] arrParam = new SqlParameter[1];
    //        arrParam[0] = new SqlParameter("@lngRandomid", SqlDbType.VarChar, 50); // change to bigint
    //        arrParam[0].Value = lngRandomid;
    //        SqlDataReader dReader = objDUT.GetDataReader(arrParam, strSql);
    //        while (dReader.Read())
    //        {
    //            lngRegNo = Convert.ToInt64(dReader["Regno"]);
    //        }
    //        return lngRegNo;
    //    }
    //    else
    //    {
    //        string strLoginId = strValue.Trim();
    //        string strSqlRegno = " select regno from Member_master where Active=1 and loginid = @strLoginId ";
    //        SqlParameter[] arrParams = new SqlParameter[1];
    //        arrParams[0] = new SqlParameter("@strLoginId", SqlDbType.VarChar, 50);
    //        arrParams[0].Value = strLoginId;
    //        //arrParams[1] = new SqlParameter("@zoneCode", SqlDbType.VarChar, 50); // change to bigint
    //        //arrParams[1].Value = zone;
    //        SqlDataReader dReader = objDUT.GetDataReader(arrParams, strSqlRegno);
    //        while (dReader.Read())
    //        {
    //            lngRegNos = Convert.ToInt64(dReader["Regno"]);
    //        }
    //        return lngRegNos;
    //    }
    //}
    /// <summary>
    /// This method is used to get registration number.
    /// Pass loginid or User Name and Branch Code as argument.
    /// This return regno if Distributor  exist in that branch
    /// Creation Date : 23/10/2007.
    /// Updation Date : 10/11/2010.
    /// </summary>
    /// <param name="strValue">string</param>
    /// <param name="branch">string</param>
    /// <returns>long, Registration Number</returns>
    public long GetRegNoBranch(string strValue, string branch)
    {
        long lngRegNo = 0;
        long lngRegNos = 0;
        bool Flag = IsNumeric(strValue);
        // Create Datautility object.
        DataUtility objDUT = new DataUtility();
        if (Flag)
        {
            //long lngrandomid= Convert.ToInt64(strValue.Trim());
            string strSql = " select regno from Member_master where Active=1 and customerid = @lngrandomid and BranchCode=@branchCode";
            SqlParameter[] arrParam = new SqlParameter[2];
            arrParam[0] = new SqlParameter("@lngrandomid", SqlDbType.VarChar, 50); // change to bigint
            arrParam[0].Value = strValue;
            arrParam[1] = new SqlParameter("@branchCode", SqlDbType.VarChar, 50); // change to bigint
            arrParam[1].Value = branch;
            SqlDataReader dReader = objDUT.GetDataReader(arrParam, strSql);
            while (dReader.Read())
            {
                lngRegNo = Convert.ToInt64(dReader["Regno"]);
            }
            return lngRegNo;
        }
        else
        {
            string strLoginId = strValue.Trim();
            string strSqlRegno = " select regno from Member_master where Active=1 and customerid = @strLoginId and BranchCode=@branchCode";
            SqlParameter[] arrParams = new SqlParameter[2];
            arrParams[0] = new SqlParameter("@strLoginId", SqlDbType.VarChar, 50);
            arrParams[0].Value = strLoginId;
            arrParams[1] = new SqlParameter("@branchCode", SqlDbType.VarChar, 50); // change to bigint
            arrParams[1].Value = branch;
            SqlDataReader dReader = objDUT.GetDataReader(arrParams, strSqlRegno);
            while (dReader.Read())
            {
                lngRegNos = Convert.ToInt64(dReader["Regno"]);
            }
            return lngRegNos;
        }
            }
    //This method is used to get registration number.
   //  Pass Only User Name as argument.
    public long GetRegNo(string strValue)
    {
        long lngRegNos = 0;
        bool Flag = IsNumeric(strValue);
        // Create Datautility object.
        DataUtility objDUT = new DataUtility();
            string strLoginId = strValue.Trim();
            string strSqlRegno = " select regno from Member_master where Active=1 and loginid = @strLoginId";
            SqlParameter[] arrParams = new SqlParameter[1];
            arrParams[0] = new SqlParameter("@strLoginId", SqlDbType.VarChar, 50);
            arrParams[0].Value = strLoginId;
            SqlDataReader dReader = objDUT.GetDataReader(arrParams, strSqlRegno);
            while (dReader.Read())
            {
                lngRegNos = Convert.ToInt64(dReader["Regno"]);
            }
            return lngRegNos;
    }

    /// <summary>
    /// This method is used to get User Name of that registration number or Distributor  Code.
    /// Creation Date : 23/10/2007.
    /// </summary>
    /// <param name="lngRegNo">long, Registration Number or Distributor  Code</param>
    /// <returns>string, User Name</returns>
    public string GetLoginId(long lngRegNo)
    {
        string strLoginId=String.Empty;
        // Create Datautility object.
        DataUtility objDUT = new DataUtility();
        string strSql = " select loginid from Member_master with (nolock) where regno =@lngRegNo";
        SqlParameter[] arrParam = new SqlParameter[1];
        arrParam[0] = new SqlParameter("@lngRegNo", SqlDbType.Int, 8); // replace with bigint
        arrParam[0].Value = lngRegNo;
        SqlDataReader dReader = objDUT.GetDataReader(arrParam, strSql);
        while (dReader.Read())
        {
            strLoginId = dReader["loginid"].ToString();
        }
        return strLoginId;
        dReader.Close();
    }
    /// <summary>
    /// This method is used to get Multiple User Name According to multiple Registration Number.
    /// Creation Date : 23/10/2007.
    /// </summary>
    /// <param name="strRegNo">string, Multiple Registration Number </param>
    /// <returns>string, Multiple User Name</returns>
    public string GetLoginId(string strRegNo)
    {
        string strLoginId = String.Empty;
        // Create Datautility object.
        DataUtility objDUT = new DataUtility();
        string strSql = " select loginid from Member_master with (nolock) where regno in ("+strRegNo+")"; // =@lngRegNo or loginid=@lngRegNo";
       // SqlParameter[] arrParam = new SqlParameter[1];
        //arrParam[0] = new SqlParameter("@strRegNo", SqlDbType.VarChar);
        //arrParam[0].Value = strRegNo;
        SqlDataReader dReader = objDUT.GetDataReader(strSql);
        while (dReader.Read())
        {
            strLoginId = strLoginId + dReader["loginid"].ToString();
            strLoginId = strLoginId + ",";
        }
        return strLoginId;
    }

    /// <summary>
    /// This method is used to get Distributor  Code of that registration number or loginid.
    /// Creation Date : 23/10/2007.
    /// </summary>
    /// <param name="strValue">string, Registraion Number or loginid</param>
    /// <returns>long, MemberCode</returns>
    public long GetMemberCode(string strValue)
    {
        long lngrandomid = 0;
        long lngrandomids = 0;
        bool Flag = IsNumeric(strValue);
        // Create Datautility object.
        DataUtility objDUT = new DataUtility();
        if (Flag)
        {
            long lngRegNo = Convert.ToInt64(strValue.Trim());
            string strSql = " select loginid from Member_master  with (nolock) where regno = @lngRegNo";
            SqlParameter[] arrParam = new SqlParameter[1];
            arrParam[0] = new SqlParameter("@lngRegNo", SqlDbType.Int, 4); // replace with bigint
            arrParam[0].Value = lngRegNo;
            SqlDataReader dReader = objDUT.GetDataReader(arrParam, strSql);
            while (dReader.Read())
            {
                lngrandomid = Convert.ToInt64(dReader["loginid"]);
            }
            return lngrandomid;
        }
        else
        {
            string strLoginId = strValue.Trim();
            string strSqlloginid = " select loginid from Member_master  with (nolock) where loginid = @strLoginId";
            SqlParameter[] arrParams = new SqlParameter[1];
            arrParams[0] = new SqlParameter("@strLoginId", SqlDbType.VarChar, 50);
            arrParams[0].Value = strLoginId;
            SqlDataReader dReader = objDUT.GetDataReader(arrParams, strSqlloginid);
            while (dReader.Read())
            {
                lngrandomids = Convert.ToInt64(dReader["loginid"]);
            }
            return lngrandomids;
        }
    }
}
    

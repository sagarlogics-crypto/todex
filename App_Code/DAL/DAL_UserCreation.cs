using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
/// <summary>
/// Summary description for DAL_UserCreation
/// </summary>
public class DAL_UserCreation
{
	public DAL_UserCreation()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public static DataSet ShowMenus()
    {
        try
        {
            SqlCommand cmd = new SqlCommand("SelectMenu");
            cmd.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            ds = dt.RetrieveRecords(ds, cmd);
            return ds;
        }
        catch (Exception ex) { throw ex; }

    }
    public static DataTable ShowCompany()
    {
        try
        {
            SqlCommand cmd = new SqlCommand("Sp_SelectCompanyName");
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtb = dt.RetrieveRecordsdt(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }

    }
    public static DataTable ShowUserCategory()
    {
        try
        {
            SqlCommand cmd = new SqlCommand("Sp_UserCategory");
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtb = dt.RetrieveRecordsdt(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }

    }
    public static int instmenuprivilege(BE_UserCreation prprty)
    {
        SqlCommand cmd = new SqlCommand("Insert_Role_Previlege");
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Menu_Id", prprty.Menu_id);
        cmd.Parameters.AddWithValue("@CanEdit", prprty.CanEdit);
        cmd.Parameters.AddWithValue("@CanDelete", prprty.CanDel);
        cmd.Parameters.AddWithValue("@CanAdd", prprty.CanAdd);
        cmd.Parameters.AddWithValue("@CanApprove", prprty.CanApprove);
        cmd.Parameters.AddWithValue("@User_Category_Id", prprty.UserCategory_Id);
        int x = Dataacces.Dataconnect.ExecuteQuery(cmd);
        return x;
    }
    public static int InsertUserCategory(BE_UserCreation prprty)
    {
        SqlCommand cmd = new SqlCommand("Sp_InsertUserCategory");
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@User_Category_Name", prprty.UserCategory);
        cmd.Parameters.AddWithValue("@User_Category_Description", prprty.UserCategoryDesc);
        int x = Dataacces.Dataconnect.ExecuteQuery(cmd);
        return x;
    }
    public static int InsertUserLoginDetail(BE_UserCreation prprty)
    {
        SqlCommand cmd = new SqlCommand("Sp_InsertUserLoginDetail");
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Company_Id", prprty.CompanyId);
        cmd.Parameters.AddWithValue("@Emp_Code", prprty.EmpCode);
        cmd.Parameters.AddWithValue("@Login_Id", prprty.LoginId);
        cmd.Parameters.AddWithValue("@UserPassword", prprty.Password);
        cmd.Parameters.AddWithValue("@User_Category_Id", prprty.UserCategoryId);
        cmd.Parameters.AddWithValue("@UserDepartmentId", prprty.UserDepartmentId);
        int x = Dataacces.Dataconnect.ExecuteQuery(cmd);
        return x;
    }
    public static DataTable ShowUserDetails(BE_UserCreation prprty)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("Select Row_number()over(Order by LoginRef_Id) as sno,* from VW_SelectUserDetails where Company_Id=" + prprty.CompanyId);
            cmd.CommandType = CommandType.Text;
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtb = dt.RetrieveRecordsdt(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public static DataTable ShowUserDetailsForPasswordChange(BE_UserCreation prprty)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("SelectUserDetailsForPswChange");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@User_Id", prprty.UserCategoryId);
            cmd.Parameters.AddWithValue("@CompanyId", prprty.CompanyId);
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtb = dt.RetrieveRecordsdt(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public static int InstmenuDetails(BE_UserCreation prprty)
    {
        SqlCommand cmd = new SqlCommand("InsertMenuDetails");
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Parent_Id", prprty.Parent_Id);
        cmd.Parameters.AddWithValue("@Menu_Name", prprty.Menu_Name);
        cmd.Parameters.AddWithValue("@Page_Link", prprty.Page_Link);
        cmd.Parameters.AddWithValue("@Sequence_No", prprty.Sequence_No);
        cmd.Parameters.AddWithValue("@ImageUrl", prprty.ImageUrl);
        cmd.Parameters.AddWithValue("@HoverImageUrl", prprty.HoverImageUrl);
        int x = Dataacces.Dataconnect.ExecuteQuery(cmd);
        return x;
    }
    public static DataTable UpdateUserLoginDetail(BE_UserCreation prprty)
    {
        SqlCommand cmd = new SqlCommand("UpdateLoginDetails");
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Company_Id", prprty.CompanyId);
        cmd.Parameters.AddWithValue("@Login_Id", prprty.LoginId);
        cmd.Parameters.AddWithValue("@UserPassword", prprty.Password);
        cmd.Parameters.AddWithValue("@User_Category_Id", prprty.UserCategoryId);
        DataTable dtb = new DataTable();
        Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
        dtb = dt.RetrieveRecordsdt(dtb, cmd);
        return dtb;
    }
    public static DataSet ShowMenusDetails()
    {
        try
        {
            SqlCommand cmd = new SqlCommand("ShowMenuDetails");
            cmd.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            ds = dt.RetrieveRecords(ds, cmd);
            return ds;
        }
        catch (Exception ex) { throw ex; }

    }

    public static DataTable FillDDlmenuid()
    {
        try
        {
            SqlCommand cmd = new SqlCommand("FillDDLMenuName");
            cmd.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            DataTable dtb = new DataTable();
            Dataacces.Dataconnect dt = new Dataacces.Dataconnect();
            dtb = dt.RetrieveRecordsdt(dtb, cmd);
            return dtb;
        }
        catch (Exception ex) { throw ex; }
    }
    public static int UpdateManuDetails(BE_UserCreation prprty)
    {
        SqlCommand cmd = new SqlCommand("UpdateMenuDetails");
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Menu_id", prprty.Menu_id);
        cmd.Parameters.AddWithValue("@Parent_Id", prprty.Parent_Id);
        cmd.Parameters.AddWithValue("@Menu_Name", prprty.Menu_Name);
        cmd.Parameters.AddWithValue("@Page_Link", prprty.Page_Link);
        cmd.Parameters.AddWithValue("@Sequence_No", prprty.Sequence_No);
        cmd.Parameters.AddWithValue("@ImageUrl", prprty.ImageUrl);
        cmd.Parameters.AddWithValue("@HoverImageUrl", prprty.HoverImageUrl);
        int x = Dataacces.Dataconnect.ExecuteQuery(cmd);
        return x;
    }
    public static int DeleteMenuDetails(BE_UserCreation prpty_menu)
    {
        SqlCommand cmd = new SqlCommand("DeleteMenuDetails");
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Menu_id ", prpty_menu.Menu_id);
        int x = Dataacces.Dataconnect.ExecuteQuery(cmd);
        return x;
    }
}

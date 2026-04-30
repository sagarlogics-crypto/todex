using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Configuration;
using System.Data.Sql;
using System.Collections;

/// <summary>
/// Summary description for Cls_sp
/// </summary>
public class Cls_sp
{
    SqlConnection con = new SqlConnection(Dataacces.Dataconnect.connstring);//ConfigurationManager.ConnectionStrings["ConnectionString"].ToString());
   // SqlConnection con = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Glorious;Data Source=AYANK-PC\\MSSQLSERVERN");

   // SqlConnection con = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=V_Database;Data Source=SUBHAS-PC\\SQLEXPRESS");
  //  SqlConnection con = new SqlConnection("Server=local;Database=V_Database;User ID=sa;Password=123;");

    

    

        SqlCommand cmd;
        SqlDataAdapter dap;
        SqlDataAdapter adp;
        DataTable dt;
        //Dim sb As New StringBuilder()
        SqlCommand cmd1;

	public Cls_sp()
	{
       
	}

    public bool check_sponsor(string loginId)
    {
        try
        {
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("check_sponsor", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@loginid", loginId);

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {

                return false;
            }



        }
        catch (Exception ex)
        {
            return false;
            //message(ex.ToString());
        }


    }


    public string generate_epin()
    {
        try
        {
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction

            cmd = new SqlCommand("generate_epin", con);
            cmd.CommandType = CommandType.StoredProcedure;
            adp = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adp.Fill(dt);

            //trans.Commit()



            //MessageBox.Show("Data Updated Successfully")


        }
        catch (Exception ex)
        {
            //Finally
            //    cmd.Parameters.Clear()
            //    con.Close()
        }

        finally
        {
            con.Close();


        }

        return dt.Rows[0][0].ToString();




    }

    public DataTable insert_epin(DataTable dt, string str, Boolean vChecked, string vreq, string vDate)
    {

        DataTable dt1 = new DataTable();
       
        SqlTransaction trans = default(SqlTransaction);
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }

        trans = con.BeginTransaction();
        try
        {
            
            cmd = new SqlCommand("insert_epin", con);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Transaction = trans;


           
            cmd.Parameters.AddWithValue("@epin", dt);
            cmd.Parameters["@epin"].SqlDbType = SqlDbType.Structured;
            cmd.Parameters["@epin"].TypeName = "dbo.create_epin";
            cmd.Parameters.AddWithValue("@adduser", str);
            cmd.Parameters.AddWithValue("@unknown", vChecked);
            cmd.Parameters.AddWithValue("@ReqNo", vreq);
            cmd.Parameters.AddWithValue("@CreateDate", vDate);
           


            //cmd.ExecuteNonQuery();



            adp = new SqlDataAdapter(cmd);
          
            adp.Fill(dt1);
          

            cmd.Parameters.Clear();

            trans.Commit();
            con.Close();

            return dt1;
        

        }
        catch (Exception ex)
        {
            trans.Rollback();
            return dt1;
            //message(ex.Message)
        }
        finally
        {
            cmd.Parameters.Clear();
            con.Close();
        }
    }


    public bool select_fresh_epin(ArrayList arr)
    {
        try
        {
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_fresh_epin", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", arr[0].ToString());
            cmd.Parameters.AddWithValue("@todt", arr[1].ToString());

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            if (dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {

                return false;
            }



        }
        catch (Exception ex)
        {
            return false;
            //message(ex.ToString());
        }


    }

    public DataTable check_sponsor_details(string str)
    {
        //try
        //{
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("check_sponsor_details", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@loginid", str);


            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;



        //}
        //catch (Exception ex)
        //{

        //    //message(ex.ToString());
        //}
        //finally
        //{
           

        //}


    }


    public DataTable check_epin(string str)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("check_epin", con);
        cmd.Parameters.AddWithValue("@epin", str);
        cmd.CommandType = CommandType.StoredProcedure;
       


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;



        //}
        //catch (Exception ex)
        //{

        //    //message(ex.ToString());
        //}
        //finally
        //{


        //}


    }

    public DataTable select_plan()
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_plan", con);
        cmd.CommandType = CommandType.StoredProcedure;
      


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;



        //}
        //catch (Exception ex)
        //{

        //    //message(ex.ToString());
        //}
        //finally
        //{


        //}


    }

    public DataTable select_product()
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("check_product", con);
        cmd.CommandType = CommandType.StoredProcedure;



        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;



        //}
        //catch (Exception ex)
        //{

        //    //message(ex.ToString());
        //}
        //finally
        //{


        //}


    }


    public ArrayList Insert_Member_Details(ArrayList mem_dtl, DataTable dt)
    {
        ArrayList vSuccessful = new ArrayList();
        vSuccessful.Add(0);

        SqlTransaction trans = default(SqlTransaction);

        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        trans = con.BeginTransaction("MyTransaction");


        try
        {


            cmd = new SqlCommand("Insert_Member_Details", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = trans;

           
            cmd.Parameters.AddWithValue("@loginid", (mem_dtl[0].ToString()));
            cmd.Parameters.AddWithValue("@usertype", mem_dtl[1].ToString());
            cmd.Parameters.AddWithValue("@email", mem_dtl[2].ToString());
            cmd.Parameters.AddWithValue("@password", mem_dtl[3].ToString());
            cmd.Parameters.AddWithValue("@sponsorid", mem_dtl[4].ToString());
            cmd.Parameters.AddWithValue("@epin", mem_dtl[5].ToString());
            cmd.Parameters.AddWithValue("@leftid", mem_dtl[6].ToString());
            cmd.Parameters.AddWithValue("@rightid", mem_dtl[7].ToString());
            cmd.Parameters.AddWithValue("@memidentity", mem_dtl[8].ToString());
            cmd.Parameters.AddWithValue("@fname", mem_dtl[9].ToString());

            cmd.Parameters.AddWithValue("@packagetype", mem_dtl[10].ToString());
            cmd.Parameters.AddWithValue("@pack1", mem_dtl[11].ToString());
            cmd.Parameters.AddWithValue("@pack_change", mem_dtl[12].ToString());
            cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(mem_dtl[13].ToString()));
            cmd.Parameters.AddWithValue("@payment_mode", mem_dtl[14].ToString());
            cmd.Parameters.AddWithValue("@ddno", mem_dtl[15].ToString());
            if (string.IsNullOrEmpty(mem_dtl[16].ToString()))
            {
                cmd.Parameters.AddWithValue("@dddate", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@dddate", mem_dtl[16].ToString());
            }
            //cmd.Parameters.AddWithValue("@djdate", mem_dtl(21).ToString())
            cmd.Parameters.AddWithValue("@djtime", Convert.ToInt32(mem_dtl[17].ToString()));
            cmd.Parameters.AddWithValue("@bankname", mem_dtl[18].ToString());
            cmd.Parameters.AddWithValue("@branchname", mem_dtl[19].ToString());


            cmd.Parameters.AddWithValue("@dob", mem_dtl[20].ToString());
            cmd.Parameters.AddWithValue("@sex", mem_dtl[21].ToString());
            cmd.Parameters.AddWithValue("@maritalstatus", mem_dtl[22].ToString());
            cmd.Parameters.AddWithValue("@fathername", mem_dtl[23].ToString());
            //cmd.Parameters.AddWithValue("@mothername", mem_dtl(27).ToString())
            cmd.Parameters.AddWithValue("@panno", mem_dtl[24].ToString());
            cmd.Parameters.AddWithValue("@occupation", mem_dtl[25].ToString());
            cmd.Parameters.AddWithValue("@paddress", mem_dtl[26].ToString());
            // cmd.Parameters.AddWithValue("@areaaddr", mem_dtl(31).ToString())
            cmd.Parameters.AddWithValue("@district", mem_dtl[27].ToString());
            cmd.Parameters.AddWithValue("@pincode", mem_dtl[28].ToString());
            cmd.Parameters.AddWithValue("@state", mem_dtl[29].ToString());


            cmd.Parameters.AddWithValue("@country", mem_dtl[30].ToString());
            cmd.Parameters.AddWithValue("@phone", mem_dtl[31].ToString());
            cmd.Parameters.AddWithValue("@nominee", mem_dtl[32].ToString());
            cmd.Parameters.AddWithValue("@nrelation", mem_dtl[33].ToString());
            cmd.Parameters.AddWithValue("@bankacno", mem_dtl[34].ToString());
            cmd.Parameters.AddWithValue("@ubanknamena", mem_dtl[35].ToString());
            cmd.Parameters.AddWithValue("@bankifscno", mem_dtl[36].ToString());
            cmd.Parameters.AddWithValue("@banktype", mem_dtl[37].ToString());
            cmd.Parameters.AddWithValue("@moneyreceiptno", mem_dtl[38].ToString());
            cmd.Parameters.AddWithValue("@updatedate", mem_dtl[39].ToString());


            cmd.Parameters.AddWithValue("@adduser", mem_dtl[40].ToString());
            cmd.Parameters.AddWithValue("@edituser", mem_dtl[41].ToString());
            cmd.Parameters.AddWithValue("@mname", mem_dtl[42].ToString());
            cmd.Parameters.AddWithValue("@lname", mem_dtl[43].ToString());
            cmd.Parameters.AddWithValue("@djdate", mem_dtl[44].ToString());
    
            cmd.Parameters.AddWithValue("@ddbank", mem_dtl[45].ToString());
            cmd.Parameters.AddWithValue("@city", mem_dtl[46].ToString());
            cmd.Parameters.AddWithValue("@position", mem_dtl[47].ToString());
           // cmd.Parameters.AddWithValue("@introcode", mem_dtl[48].ToString());
            cmd.Parameters.AddWithValue("@isleft", Convert.ToInt32(mem_dtl[48].ToString()));
            cmd.Parameters.AddWithValue("@isright", Convert.ToInt32(mem_dtl[49].ToString()));
            cmd.Parameters.AddWithValue("@loginno1", mem_dtl[50].ToString());
            cmd.Parameters.AddWithValue("@join_fees", Convert.ToDecimal(mem_dtl[51].ToString()));
            cmd.Parameters.AddWithValue("@tot_join_fees", Convert.ToDecimal(mem_dtl[52].ToString()));
            cmd.Parameters.AddWithValue("@plan", mem_dtl[53].ToString());
            cmd.Parameters.AddWithValue("@status",Convert.ToInt32( mem_dtl[54].ToString()));
            cmd.Parameters.AddWithValue("@purchase", dt);
            cmd.Parameters["@purchase"].SqlDbType = SqlDbType.Structured;
            cmd.Parameters["@purchase"].TypeName = "dbo.mem_purchase2";

            cmd.Parameters.AddWithValue("@resMemberCode", "").Direction = ParameterDirection.Output;
            cmd.Parameters["@resMemberCode"].Size = 100;
            cmd.Parameters.AddWithValue("@resPass", "").Direction = ParameterDirection.Output;
            cmd.Parameters["@resPass"].Size = 100;

            cmd.Parameters.AddWithValue("@isProductDel", Convert.ToInt32(mem_dtl[55].ToString()));

            cmd.Parameters.AddWithValue("@FormIntroducer", mem_dtl[56].ToString());

            cmd.ExecuteNonQuery();

            vSuccessful[0] = 1;
            vSuccessful.Add(cmd.Parameters["@resMemberCode"].Value);
            vSuccessful.Add(cmd.Parameters["@resPass"].Value);


            cmd.Parameters.Clear();

           
            trans.Commit();


            return vSuccessful;
        }
        catch (Exception ex)
        {

            vSuccessful.Add(ex.Message);
                     

            
            trans.Rollback();

            return vSuccessful;
        }
        finally
        {
            con.Close();
        }

    }


    public DataTable select_product_price(string str)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_product_price", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@prcode", str);
        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;



        //}
        //catch (Exception ex)
        //{

        //    //message(ex.ToString());
        //}
        //finally
        //{


        //}


    }


    public DataTable select_member(ArrayList arr)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_member", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@frmDt", arr[0].ToString());
        cmd.Parameters.Add("@toDt", arr[1].ToString());
        cmd.Parameters.Add("@usercode", arr[2].ToString());
        cmd.Parameters.Add("@mname", arr[3].ToString());
        

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;


    }

    public DataTable select_challenger_list(ArrayList arr)
    {
        //try
        //{select_challenger_list
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_challenger_list", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@frmDt", arr[0].ToString());
        cmd.Parameters.Add("@toDt", arr[1].ToString());
        cmd.Parameters.Add("@usercode", arr[2].ToString());
        cmd.Parameters.Add("@mname", arr[3].ToString());
        cmd.Parameters.Add("@dtflag", Convert.ToInt32(arr[4].ToString()));
        cmd.Parameters.Add("@ucflag", Convert.ToInt32(arr[5].ToString()));
        cmd.Parameters.Add("@nameflag", Convert.ToInt32(arr[6].ToString()));

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;


    }

    public DataTable select_platinum_list(ArrayList arr)
    {
        //try
        //{select_challenger_list
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_platinum_list", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@frmDt", arr[0].ToString());
        cmd.Parameters.Add("@toDt", arr[1].ToString());
        cmd.Parameters.Add("@usercode", arr[2].ToString());
        cmd.Parameters.Add("@mname", arr[3].ToString());
        cmd.Parameters.Add("@dtflag", Convert.ToInt32(arr[4].ToString()));
        cmd.Parameters.Add("@ucflag", Convert.ToInt32(arr[5].ToString()));
        cmd.Parameters.Add("@nameflag", Convert.ToInt32(arr[6].ToString()));

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;


    }

    public DataTable select_coral_list(ArrayList arr)
    {
        //try
        //{select_challenger_list
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_coral_list", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.Add("@frmDt", arr[0].ToString());
        cmd.Parameters.Add("@toDt", arr[1].ToString());
        cmd.Parameters.Add("@usercode", arr[2].ToString());
        cmd.Parameters.Add("@mname", arr[3].ToString());
        cmd.Parameters.Add("@dtflag", Convert.ToInt32(arr[4].ToString()));
        cmd.Parameters.Add("@ucflag", Convert.ToInt32(arr[5].ToString()));
        cmd.Parameters.Add("@nameflag", Convert.ToInt32(arr[6].ToString()));

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;


    }


    public DataTable calculate_pair(string str1, string str2)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("calculate_pair", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);
        //cmd.Parameters.AddWithValue("@chaincode", str3);
        //cmd.Parameters.AddWithValue("@chaincode", str4);

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }


    public DataTable select_distinct_pair(DataTable dt1,string str1, string str2)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_distinct_pair1", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@dt", dt1);
        cmd.Parameters["@dt"].SqlDbType = SqlDbType.Structured;
        cmd.Parameters["@dt"].TypeName = "dbo.member_chain";
        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }

    public DataTable select_plan_details(int i)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_plan_details", con);
        cmd.CommandType = CommandType.StoredProcedure;
       
        cmd.Parameters.AddWithValue("@level", i);


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }



    public DataTable check_user(string str1,string str2)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("check_user", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@username", str1);
        cmd.Parameters.AddWithValue("@password", str2);


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }



    public DataTable select_member_for_upgrade(string str1,string str2)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("selct_member_for_upgrade", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }


    public DataTable calculate_member_promotion(string str1, string str2,string str3)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
       // cmd = new SqlCommand("calculate_member_promotion", con);
        cmd = new SqlCommand("calculate_member_promotion1", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);
        cmd.Parameters.AddWithValue("@mcode", str3);

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }


    public DataTable view_paid_payment(string str1,string str2)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("view_paid_payment", con);
        //cmd = new SqlCommand("select_paid_payments", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }

    public DataTable generate_mcodeno()
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        //cmd = new SqlCommand("generate_mcodeno", con);
        cmd = new SqlCommand("generate_mcodeno1", con);
        cmd.CommandType = CommandType.StoredProcedure;

       

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }


    public bool update_member_pts(DataTable dt1, string str1, string str2)
    {
        SqlTransaction trans = default(SqlTransaction);

        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        trans = con.BeginTransaction("MyTransaction");


        try
        {


            cmd = new SqlCommand("update_member_pts", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = trans;
            cmd.Parameters.AddWithValue("@dt", dt1);
            cmd.Parameters["@dt"].SqlDbType = SqlDbType.Structured;
            cmd.Parameters["@dt"].TypeName = "dbo.member_chain";
            cmd.Parameters.AddWithValue("@date", str1);
            cmd.Parameters.AddWithValue("@chaincode", str2);


            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();



            trans.Commit();


            return true;
        }
        catch (Exception ex)
        {
            //message(ex.ToString());
            trans.Rollback();

            return false;
        }
        finally
        {
            con.Close();
        }

    }


    public DataTable select_mem_for_payment(string str1,string str2)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_mem_for_payment", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }

    public DataTable select_withdrawn_payments(string str1, string str2)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        //cmd = new SqlCommand("view_paid_payment", con);
        cmd = new SqlCommand("select_withdrawn_payments", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }


    public DataTable select_member_income(string str1, string str2)
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        //cmd = new SqlCommand("view_paid_payment", con);
        cmd = new SqlCommand("select_member_income", con);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }


    public bool insert_plan(ArrayList arr)
    {

        SqlTransaction trans = default(SqlTransaction);
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }

        trans = con.BeginTransaction();
        try
        {

            cmd = new SqlCommand("insert_plan", con);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Transaction = trans;


            //Dim STR As String = inv(0).ToString()
            cmd.Parameters.AddWithValue("@planname", arr[0].ToString());
            cmd.Parameters.AddWithValue("@level", Convert.ToInt32(arr[1].ToString()));
            cmd.Parameters.AddWithValue("@sp_income", Convert.ToInt32(arr[2].ToString()));
            cmd.Parameters.AddWithValue("@capping", Convert.ToInt32(arr[3].ToString()));
            cmd.Parameters.AddWithValue("@adduser", arr[4].ToString());
         

            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();

            trans.Commit();

            return true;
            //message("Data added Successfully")

        }
        catch (Exception ex)
        {
            trans.Rollback();
            return false;
            //message(ex.Message)
        }
        finally
        {
            cmd.Parameters.Clear();
            con.Close();
        }
    }


    public DataTable select_all_plan()
    {
        //try
        //{
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        //cmd = new SqlCommand("view_paid_payment", con);
        cmd = new SqlCommand("select_all_plan", con);
        cmd.CommandType = CommandType.StoredProcedure;

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();

        return dt;

    }



    public bool insert_payment(ArrayList arr)
    {

        SqlTransaction trans = default(SqlTransaction);
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }

        trans = con.BeginTransaction();
        try
        {

            cmd = new SqlCommand("insert_payment", con);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Transaction = trans;


            //Dim STR As String = inv(0).ToString()
            cmd.Parameters.AddWithValue("@mcode", arr[0].ToString());
            cmd.Parameters.AddWithValue("@amt", Convert.ToInt32(arr[1].ToString()));
            //cmd.Parameters.AddWithValue("@associate", arr[2].ToString());
            //cmd.Parameters.AddWithValue("@pairno",Convert.ToInt32( arr[3].ToString()));
             cmd.Parameters.AddWithValue("@paydate",(DateTime.Parse(arr[2].ToString(),System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
            cmd.Parameters.AddWithValue("@paymode", arr[3].ToString());
            cmd.Parameters.AddWithValue("@netamt", Convert.ToInt32(arr[4].ToString()));
              cmd.Parameters.AddWithValue("@tds", Convert.ToDecimal(arr[5].ToString()));
              cmd.Parameters.AddWithValue("@deduction", Convert.ToDecimal(arr[6].ToString()));
              cmd.Parameters.AddWithValue("@level", Convert.ToInt32(arr[7].ToString()));


              cmd.Parameters.AddWithValue("@pairdate", (DateTime.Parse(arr[8].ToString(),System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
              cmd.Parameters.AddWithValue("@bank",arr[9].ToString());
              cmd.Parameters.AddWithValue("@branch", arr[10].ToString());
              cmd.Parameters.AddWithValue("@ddno", arr[11].ToString());
              if (arr[12] == "")
              {
                  cmd.Parameters.AddWithValue("@dddate", DBNull.Value);


              }
              else
              {
                  cmd.Parameters.AddWithValue("@dddate", (DateTime.Parse(arr[12].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
              }
            cmd.Parameters.AddWithValue("@adduser", arr[13].ToString());
            cmd.Parameters.AddWithValue("@payno", arr[14].ToString());


            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();

            trans.Commit();

            return true;
            //message("Data added Successfully")

        }
        catch (Exception ex)
        {
            trans.Rollback();
            return false;
            //message(ex.Message)
        }
        finally
        {
            cmd.Parameters.Clear();
            con.Close();
        }
    }


    public bool insert_bonus(ArrayList arr)
    {

        SqlTransaction trans = default(SqlTransaction);
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }

        trans = con.BeginTransaction();
        try
        {

            cmd = new SqlCommand("insert_bonus", con);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Transaction = trans;


            //Dim STR As String = inv(0).ToString()
            cmd.Parameters.AddWithValue("@mcode", arr[0].ToString());
            cmd.Parameters.AddWithValue("@bonus", Convert.ToInt32(arr[1].ToString()));          
            cmd.Parameters.AddWithValue("@netamt", Convert.ToInt32(arr[2].ToString()));
            cmd.Parameters.AddWithValue("@frmdt", (DateTime.Parse(arr[3].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
            cmd.Parameters.AddWithValue("@todt", (DateTime.Parse(arr[4].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
            cmd.Parameters.AddWithValue("@pmode", arr[5].ToString());
            cmd.Parameters.AddWithValue("@paydate", (DateTime.Parse(arr[6].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
            cmd.Parameters.AddWithValue("@tds", Convert.ToDecimal(arr[7].ToString()));
            cmd.Parameters.AddWithValue("@ded", Convert.ToDecimal(arr[8].ToString()));
            cmd.Parameters.AddWithValue("@level", Convert.ToInt32(arr[9].ToString()));



            cmd.Parameters.AddWithValue("@bankname", arr[10].ToString());
          
            cmd.Parameters.AddWithValue("@ddno", arr[11].ToString());
            if (arr[12] == "")
            {
                cmd.Parameters.AddWithValue("@dddate", DBNull.Value);


            }
            else
            {
                cmd.Parameters.AddWithValue("@dddate", (DateTime.Parse(arr[12].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
            }
            cmd.Parameters.AddWithValue("@adduser", arr[13].ToString());

            cmd.Parameters.AddWithValue("@br", arr[14].ToString());

            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();

            trans.Commit();

            return true;
            //message("Data added Successfully")

        }
        catch (Exception ex)
        {
            trans.Rollback();
            return false;
            //message(ex.Message)
        }
        finally
        {
            cmd.Parameters.Clear();
            con.Close();
        }
    }


    public bool update_payment_status(int id,string str)
    {

        SqlTransaction trans = default(SqlTransaction);
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }

        trans = con.BeginTransaction();
        try
        {

            cmd = new SqlCommand("update_payment_status", con);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Transaction = trans;


            //Dim STR As String = inv(0).ToString()
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@edituser", str);
            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();

            trans.Commit();

            return true;
            //message("Data added Successfully")

        }
        catch (Exception ex)
        {
            trans.Rollback();
            return false;
            //message(ex.Message)
        }
        finally
        {
            cmd.Parameters.Clear();
            con.Close();
        }
    }


    public DataTable select_fresh_epin11(string str1, string str2, string str3, string str4)
    {
       
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("view_fresh_epin", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", str1);
            cmd.Parameters.AddWithValue("@todt",str2);
            cmd.Parameters.AddWithValue("@Mcode", str3);
            cmd.Parameters.AddWithValue("@Pcode", str4);

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
		return dt;
            

    }


    public DataTable Member_view_epin(string str1, string str2, string str3, string str4,int vType )
    {

        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("Member_view_epin", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);
        cmd.Parameters.AddWithValue("@Mcode", str3);
        cmd.Parameters.AddWithValue("@Pcode", str4);
        cmd.Parameters.AddWithValue("@Type", vType);

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();
        return dt;


    }


    public DataTable select_Used_epin11(string str1, string str2, string str3, string str4)
    {

        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("view_Used_epin", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);
        cmd.Parameters.AddWithValue("@Mcode", str3);
        cmd.Parameters.AddWithValue("@Pcode", str4);

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();
        return dt;


    }


    //public DataTable calculate_member_promotion(string str1, string str2,string str3)
    //{

    //    if (con.State != ConnectionState.Open)
    //    {
    //        con.Open();
    //    }
    //    cmd = new SqlCommand("calculate_member_promotion", con);
    //    cmd.CommandType = CommandType.StoredProcedure;
    //    cmd.Parameters.AddWithValue("@frmdt", str1);
    //    cmd.Parameters.AddWithValue("@todt", str2);
    //    cmd.Parameters.AddWithValue("@mcode", str3);
    //    adp = new SqlDataAdapter(cmd);
    //    DataTable dt = new DataTable();
    //    adp.Fill(dt);
    //    con.Close();
    //    return dt;


    //}



    public DataTable select_used_epin(string str1, string str2)
    {

        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("view_used_epin", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@frmdt", str1);
        cmd.Parameters.AddWithValue("@todt", str2);

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();
        return dt;


    }



    public DataTable select_password(string str1)
    {

        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_password", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@epin", str1);


        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();
        return dt;


    }



    public DataTable check_position(string str1, string str2)
    {

        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("check_position", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@sponsor", str1);
        cmd.Parameters.AddWithValue("@position", str2);

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();
        return dt;

    }


    public DataTable select_all_product_details1()
    {

        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }
        cmd = new SqlCommand("select_all_product_details1", con);
        cmd.CommandType = CommandType.StoredProcedure;

        adp = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        adp.Fill(dt);
        con.Close();
        return dt;

    }


    public bool insert_product(ArrayList arr)
    {
       
        SqlTransaction trans = default(SqlTransaction);
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }

        trans = con.BeginTransaction();
        try
        {
            
            cmd = new SqlCommand("insert_product", con);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Transaction = trans;


            //Dim STR As String = inv(0).ToString()
            cmd.Parameters.AddWithValue("@product", arr[0].ToString());
            if (arr[2].ToString()=="")

		{
            cmd.Parameters.AddWithValue("@netpr",DBNull.Value);
           
		}
		else
		{
		cmd.Parameters.Add("@netpr",Convert.ToDecimal(arr[2].ToString()));
		}


		 if (arr[1].ToString()=="")

		{
            cmd.Parameters.AddWithValue("mrp",DBNull.Value);
           
		}
		else
		{
            cmd.Parameters.Add("@mrp", Convert.ToDecimal(arr[1].ToString()));
		}


         cmd.Parameters.Add("@Category", arr[3].ToString());
         cmd.Parameters.Add("@Bv", arr[4].ToString());

            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();

            trans.Commit();

            return true;
            //message("Data added Successfully")

        }
        catch (Exception ex)
        {
            trans.Rollback();
            return false;
            //message(ex.Message)
        }
        finally
        {
            cmd.Parameters.Clear();
            con.Close();
        }
    }



    public bool delete_product(int i)
    {

        SqlTransaction trans = default(SqlTransaction);
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }

        trans = con.BeginTransaction();
        try
        {

            cmd = new SqlCommand("delete_product", con);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Transaction = trans;


            //Dim STR As String = inv(0).ToString()
            cmd.Parameters.AddWithValue("@id", i);


            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();

            trans.Commit();

            return true;
            //message("Data added Successfully")

        }
        catch (Exception ex)
        {
            trans.Rollback();
            return false;
            //message(ex.Message)
        }
        finally
        {
            cmd.Parameters.Clear();
            con.Close();
        }
    }

    public bool update_product(ArrayList arr)
    {
       
        SqlTransaction trans = default(SqlTransaction);
        if (con.State != ConnectionState.Open)
        {
            con.Open();
        }

        trans = con.BeginTransaction();
        try
        {
            
            cmd = new SqlCommand("update_product", con);
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Transaction = trans;


            //Dim STR As String = inv(0).ToString()
            cmd.Parameters.AddWithValue("@product", arr[0].ToString());
            if (arr[2].ToString()=="")

		{
            cmd.Parameters.AddWithValue("@netpr",DBNull.Value);
           
		}
		else
		{
            cmd.Parameters.Add("@netpr", Convert.ToDecimal(arr[2].ToString()));
		}


		 if (arr[1].ToString()=="")

		{
            cmd.Parameters.AddWithValue("mrp",DBNull.Value);
           
		}
		else
		{
            cmd.Parameters.Add("@mrp", Convert.ToDecimal(arr[1].ToString()));
		}
		cmd.Parameters.Add("@prcode",arr[3].ToString());
        cmd.Parameters.Add("@Category", arr[4].ToString());
        cmd.Parameters.Add("@BV", arr[5].ToString());

            cmd.ExecuteNonQuery();

            cmd.Parameters.Clear();

            trans.Commit();

            return true;
            //message("Data added Successfully")

        }
        catch (Exception ex)
        {
            trans.Rollback();
            return false;
            //message(ex.Message)
        }
        finally
        {
            cmd.Parameters.Clear();
            con.Close();
        }

    }


        public string check_member_promotion(int i)
    {
       
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("check_member_promotion", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@level", i);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
		return dt.Rows[0][0].ToString();
 
}


        public bool update_member_plan(string str1,int i)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("update_member_plan", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                //Dim STR As String = inv(0).ToString()
                cmd.Parameters.AddWithValue("@mcode", str1);
               


               
                cmd.Parameters.Add("@level", i);

                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }

        }


        public DataTable calculate_pair_new(string str1,string str2,string str3)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            //cmd = new SqlCommand("calculate_pair_new", con);
            //cmd = new SqlCommand("calculate_pair_new2", con);
            //cmd = new SqlCommand("calculate_pair_new3", con);
            cmd = new SqlCommand("calculate_pair_new5", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@frmdt", str1);
            cmd.Parameters.Add("@todt", str2);
            cmd.Parameters.Add("@mcode", str3);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;

        }


        public DataTable calculate_pair_daily_inc(string str1, string str2, string str3)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            //cmd = new SqlCommand("calculate_pair_new", con);
            //cmd = new SqlCommand("calculate_pair_new2", con);
            //cmd = new SqlCommand("calculate_pair_new3", con);
            cmd = new SqlCommand("calculate_pair_daily_inc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@frmdt", str1);
            cmd.Parameters.Add("@todt", str2);
            cmd.Parameters.Add("@mcode", str3);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;

        }


        public int select_maxpayno(string str1,int i)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_maxpayno", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@mcode", str1);
            cmd.Parameters.AddWithValue("@inc_level", i);

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return Convert.ToInt32(dt.Rows[0][0].ToString());


        }


        public DataTable select_all_member_income(string str1, string str2,string str3)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_all_member_income", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", str1);
            cmd.Parameters.AddWithValue("@todt", str2);
            cmd.Parameters.AddWithValue("@mcode", str3);

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }


        public DataTable calculate_member_bonus(string str1,string str2,string str3)
        {
            //try
            //{
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("calculate_member_bonus", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", str1);
            cmd.Parameters.AddWithValue("@todt", str2);
            cmd.Parameters.AddWithValue("@mcode", str3);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;



            //}
            //catch (Exception ex)
            //{

            //    //message(ex.ToString());
            //}
            //finally
            //{


            //}


        }


        public bool calculate_promotion_time(string str1,string str2,string str3,int i)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                //cmd = new SqlCommand("calculate_promotion_time", con);
                cmd = new SqlCommand("calculate_promotion_time1", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


              
                cmd.Parameters.AddWithValue("@frmdt", str1);
                            
                cmd.Parameters.AddWithValue("@todt", str2);
                cmd.Parameters.AddWithValue("@mcode", str3);
                cmd.Parameters.AddWithValue("@mlevel", i);



                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }

        public DataTable calcAllAssociates(string str)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction

            cmd = new SqlCommand("calcAllAssociates", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@loginid", str);
            adp = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            //trans.Commit()

            return dt;

            //MessageBox.Show("Data Updated Successfully")




        }





        public DataTable calBelowlevelLeftAssociate(string str1, string str2)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction

            cmd = new SqlCommand("calBelowlevelLeftAssociate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@loginid", str1);
            cmd.Parameters.AddWithValue("@mcode", str2);
            adp = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            //trans.Commit()

            return dt;

            //MessageBox.Show("Data Updated Successfully")   

        }


        public DataTable calBelowlevelRightAssociate(string str1, string str2)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction

            cmd = new SqlCommand("calBelowlevelRightAssociate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@loginid", str1);
            cmd.Parameters.AddWithValue("@mcode", str2);
            adp = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            //trans.Commit()

            return dt;

            //MessageBox.Show("Data Updated Successfully")


        }


        public DataTable check_member_details(string str1, string str2)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction

            //cmd = new SqlCommand("check_member_details", con);
            cmd = new SqlCommand("check_member_details", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", str1);
            cmd.Parameters.AddWithValue("@password", str2);
            adp = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            //trans.Commit()

            return dt;

            //MessageBox.Show("Data Updated Successfully")   

        }

        public DataTable calculate_chainmembers(string str)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction

            cmd = new SqlCommand("calculate_chainmembers", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@loginid", str);
          
            adp = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            //trans.Commit()

            return dt;

            //MessageBox.Show("Data Updated Successfully")   

        }

        public bool update_password(string str1, string str2,string str3)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("update_password", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                //Dim STR As String = inv(0).ToString()
                cmd.Parameters.AddWithValue("@mcode", str1);
             
                cmd.Parameters.AddWithValue("@old_password", str2);
                cmd.Parameters.AddWithValue("@new_password", str3);


                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }

        public DataTable select_member_inc(string str)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction

            cmd = new SqlCommand("select_member_inc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@mcode", str);
          
            adp = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            //trans.Commit()

            return dt;

            //MessageBox.Show("Data Updated Successfully")   

        }


        public bool update_member(ArrayList arr)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("update_member", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                //Dim STR As String = inv(0).ToString()
                cmd.Parameters.AddWithValue("@loginid", arr[0].ToString());
                cmd.Parameters.AddWithValue("@epin", arr[1].ToString());
                cmd.Parameters.AddWithValue("@email", arr[2].ToString());
                cmd.Parameters.AddWithValue("@fname", arr[3].ToString());
                cmd.Parameters.AddWithValue("@dob", arr[4].ToString());

                cmd.Parameters.AddWithValue("@bankname", arr[5].ToString());
                // cmd.Parameters.AddWithValue("@branchname", arr[6].ToString());
                cmd.Parameters.AddWithValue("@sex", arr[6].ToString());
                cmd.Parameters.AddWithValue("@mstatus", arr[7].ToString());
                cmd.Parameters.AddWithValue("@fathername", arr[8].ToString());

                cmd.Parameters.AddWithValue("@occupation", arr[9].ToString());
                cmd.Parameters.AddWithValue("@addr", arr[10].ToString());
                cmd.Parameters.AddWithValue("@nominee", arr[11].ToString());
                cmd.Parameters.AddWithValue("@nrelation", arr[12].ToString());
                cmd.Parameters.AddWithValue("@phone", arr[13].ToString());

                cmd.Parameters.AddWithValue("@bankacno", arr[14].ToString());
                cmd.Parameters.AddWithValue("@bankifsc", arr[15].ToString());
                cmd.Parameters.AddWithValue("@banktype", arr[16].ToString());
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }

        public DataTable view_total_buisness_details()
        {
            //try
            //{
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("view_total_buisness_details", con);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@prcode", str);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;



            //}
            //catch (Exception ex)
            //{

            //    //message(ex.ToString());
            //}
            //finally
            //{


            //}


        }


        public bool update_sms(string str1, string str2)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                //cmd = new SqlCommand("calculate_promotion_time", con);
                cmd = new SqlCommand("update_sms", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;



                cmd.Parameters.AddWithValue("@userid", str1);

                cmd.Parameters.AddWithValue("@password", str2);
              
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }

        public DataTable select_member_for_sms()
        {
            //try
            //{
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_member_for_sms", con);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@prcode", str);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;



            //}
            //catch (Exception ex)
            //{

            //    //message(ex.ToString());
            //}
            //finally
            //{


            //}


        }


        public DataTable select_category_product( string vCCode )
        {
            
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_category_product", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CCode", vCCode);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;
   
        }

        public DataTable select_category()
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_category", con);
            cmd.CommandType = CommandType.StoredProcedure;
          //  cmd.Parameters.AddWithValue("@CCode", vCCode);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataTable Select_Member_Team(string vCCode)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Select_Member_Team", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MCode", vCCode);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataTable select_relation()
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_relation", con);
            cmd.CommandType = CommandType.StoredProcedure;
            //  cmd.Parameters.AddWithValue("@CCode", vCCode);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataSet Account_Info(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Account_Info", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@memcode", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@from", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@to", Arr[2].ToString());

            adp = new SqlDataAdapter(cmd);
            DataSet dt = new DataSet();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataSet Member_Geneolgy(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Member_Geneolgy", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@memcode", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@from", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@to", Arr[2].ToString());

            adp = new SqlDataAdapter(cmd);
            DataSet dt = new DataSet();
            adp.Fill(dt);
            con.Close();

            return dt;

        }



        public DataTable Get_Member_Product(string vmcode, string vReceipt)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Get_Member_Product", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@memcode", vmcode);
            cmd.Parameters.AddWithValue("@Receipt", vReceipt);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }



        public ArrayList Update_Member_Details(ArrayList mem_dtl, DataTable dt)
        {
            ArrayList vSuccessful = new ArrayList();
            vSuccessful.Add(0);

            SqlTransaction trans = default(SqlTransaction);

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            trans = con.BeginTransaction("MyTransaction");


            try
            {

                cmd = new SqlCommand("Update_Member_Details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = trans;


                cmd.Parameters.AddWithValue("@loginid", (mem_dtl[0].ToString()));
                cmd.Parameters.AddWithValue("@usertype", mem_dtl[1].ToString());
                cmd.Parameters.AddWithValue("@email", mem_dtl[2].ToString());
                cmd.Parameters.AddWithValue("@password", mem_dtl[3].ToString());
                cmd.Parameters.AddWithValue("@sponsorid", mem_dtl[4].ToString());
                cmd.Parameters.AddWithValue("@epin", mem_dtl[5].ToString());
                cmd.Parameters.AddWithValue("@leftid", mem_dtl[6].ToString());
                cmd.Parameters.AddWithValue("@rightid", mem_dtl[7].ToString());
                cmd.Parameters.AddWithValue("@memidentity", mem_dtl[8].ToString());
                cmd.Parameters.AddWithValue("@fname", mem_dtl[9].ToString());

                cmd.Parameters.AddWithValue("@packagetype", mem_dtl[10].ToString());
                cmd.Parameters.AddWithValue("@pack1", mem_dtl[11].ToString());
                cmd.Parameters.AddWithValue("@pack_change", mem_dtl[12].ToString());
                cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(mem_dtl[13].ToString()));
                cmd.Parameters.AddWithValue("@payment_mode", mem_dtl[14].ToString());
                cmd.Parameters.AddWithValue("@ddno", mem_dtl[15].ToString());
                if (string.IsNullOrEmpty(mem_dtl[16].ToString()))
                {
                    cmd.Parameters.AddWithValue("@dddate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@dddate", mem_dtl[16].ToString());
                }
                //cmd.Parameters.AddWithValue("@djdate", mem_dtl(21).ToString())
                cmd.Parameters.AddWithValue("@djtime", Convert.ToInt32(mem_dtl[17].ToString()));
                cmd.Parameters.AddWithValue("@bankname", mem_dtl[18].ToString());
                cmd.Parameters.AddWithValue("@branchname", mem_dtl[19].ToString());


                cmd.Parameters.AddWithValue("@dob", mem_dtl[20].ToString());
                cmd.Parameters.AddWithValue("@sex", mem_dtl[21].ToString());
                cmd.Parameters.AddWithValue("@maritalstatus", mem_dtl[22].ToString());
                cmd.Parameters.AddWithValue("@fathername", mem_dtl[23].ToString());
                //cmd.Parameters.AddWithValue("@mothername", mem_dtl(27).ToString())
                cmd.Parameters.AddWithValue("@panno", mem_dtl[24].ToString());
                cmd.Parameters.AddWithValue("@occupation", mem_dtl[25].ToString());
                cmd.Parameters.AddWithValue("@paddress", mem_dtl[26].ToString());
                // cmd.Parameters.AddWithValue("@areaaddr", mem_dtl(31).ToString())
                cmd.Parameters.AddWithValue("@district", mem_dtl[27].ToString());
                cmd.Parameters.AddWithValue("@pincode", mem_dtl[28].ToString());
                cmd.Parameters.AddWithValue("@state", mem_dtl[29].ToString());


                cmd.Parameters.AddWithValue("@country", mem_dtl[30].ToString());
                cmd.Parameters.AddWithValue("@phone", mem_dtl[31].ToString());
                cmd.Parameters.AddWithValue("@nominee", mem_dtl[32].ToString());
                cmd.Parameters.AddWithValue("@nrelation", mem_dtl[33].ToString());
                cmd.Parameters.AddWithValue("@bankacno", mem_dtl[34].ToString());
                cmd.Parameters.AddWithValue("@ubanknamena", mem_dtl[35].ToString());
                cmd.Parameters.AddWithValue("@bankifscno", mem_dtl[36].ToString());
                cmd.Parameters.AddWithValue("@banktype", mem_dtl[37].ToString());
                cmd.Parameters.AddWithValue("@moneyreceiptno", mem_dtl[38].ToString());
                cmd.Parameters.AddWithValue("@updatedate", mem_dtl[39].ToString());


                cmd.Parameters.AddWithValue("@adduser", mem_dtl[40].ToString());
                cmd.Parameters.AddWithValue("@edituser", mem_dtl[41].ToString());
                cmd.Parameters.AddWithValue("@mname", mem_dtl[42].ToString());
                cmd.Parameters.AddWithValue("@lname", mem_dtl[43].ToString());
                cmd.Parameters.AddWithValue("@djdate", mem_dtl[44].ToString());

                cmd.Parameters.AddWithValue("@ddbank", mem_dtl[45].ToString());
                cmd.Parameters.AddWithValue("@city", mem_dtl[46].ToString());
                cmd.Parameters.AddWithValue("@position", mem_dtl[47].ToString());
                // cmd.Parameters.AddWithValue("@introcode", mem_dtl[48].ToString());
                cmd.Parameters.AddWithValue("@isleft", Convert.ToInt32(mem_dtl[48].ToString()));
                cmd.Parameters.AddWithValue("@isright", Convert.ToInt32(mem_dtl[49].ToString()));
                cmd.Parameters.AddWithValue("@loginno1", mem_dtl[50].ToString());
                cmd.Parameters.AddWithValue("@join_fees", Convert.ToDecimal(mem_dtl[51].ToString()));
                cmd.Parameters.AddWithValue("@tot_join_fees", Convert.ToDecimal(mem_dtl[52].ToString()));
                cmd.Parameters.AddWithValue("@plan", mem_dtl[53].ToString());
                cmd.Parameters.AddWithValue("@status", Convert.ToInt32(mem_dtl[54].ToString()));
                cmd.Parameters.AddWithValue("@purchase", dt);
                cmd.Parameters["@purchase"].SqlDbType = SqlDbType.Structured;
                cmd.Parameters["@purchase"].TypeName = "dbo.mem_purchase2";

                //cmd.Parameters.AddWithValue("@resMemberCode", "").Direction = ParameterDirection.Output;
                //cmd.Parameters["@resMemberCode"].Size = 100;
                //cmd.Parameters.AddWithValue("@resPass", "").Direction = ParameterDirection.Output;
                //cmd.Parameters["@resPass"].Size = 100;

                cmd.ExecuteNonQuery();

                vSuccessful[0] = 1;
                //vSuccessful.Add(cmd.Parameters["@resMemberCode"].Value);
                //vSuccessful.Add(cmd.Parameters["@resPass"].Value);


                cmd.Parameters.Clear();


                trans.Commit();


                return vSuccessful;
            }
            catch (Exception ex)
            {
                //message(ex.ToString());
                trans.Rollback();

                return vSuccessful;
            }
            finally
            {
                con.Close();
            }

        }



        public DataTable GetUpdatedMemberdetails(string vMCode)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("GetUpdatedMemberdetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MCode", vMCode);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataTable select_Epin_package()
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_Epin_package", con);
            cmd.CommandType = CommandType.StoredProcedure;
            //  cmd.Parameters.AddWithValue("@CCode", vCCode);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataTable Select_Package_Amount(string vPCode)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Select_Package_Amount", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PCode", vPCode);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }




        public DataTable check_Epin_sponsor(string loginId)
        {

            DataTable dt = new DataTable();

            try
            {
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }
                cmd = new SqlCommand("check_sponsor_details", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@loginid", loginId);

                adp = new SqlDataAdapter(cmd);
               
                adp.Fill(dt);
                con.Close();

                
                return dt;


            }
            catch (Exception ex)
            {
                return dt;

            }


        }




        public DataTable Direct_Commission(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("commissionDirect", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandTimeout = 0;

                cmd.Transaction = trans;




                cmd.Parameters.AddWithValue("@fromdt", arr[0].ToString());
                cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
                cmd.Parameters.AddWithValue("@adduser", arr[2].ToString());



                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                return dt1;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable fetch1stDt(string vType)
        {

            DataTable dt = new DataTable();

            try
            {
                if (con.State != ConnectionState.Open)
                {
                    con.Open();
                }
                cmd = new SqlCommand("selectFromDate4Comm", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@commissionType", vType);

                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt);
                con.Close();


                //return Convert.ToString(dt.Rows[0][0]);
                return dt;

            }
            catch (Exception ex)
            {
                //return Convert.ToString(dt.Rows[0][0]);
                return dt;
            }


        }



        public DataTable Select_Direct_CommDate(string vType)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Select_Direct_CommDate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Type", vType);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataTable select_DirectComm_ToDate(string str1, string str2)
        {
            //try
            //{
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_DirectComm_ToDate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@NoGen", str1);
            cmd.Parameters.AddWithValue("@Type", str2);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

                      

        }



        public DataTable Payment_Direct_Commission(string str1, string str2, string str3)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            cmd = new SqlCommand("Payment_Direct_Commission", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@NoGen", str1);
            cmd.Parameters.Add("@Mcode", str2);
            cmd.Parameters.Add("@Type", str3);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;

        }




        public bool Update_Direct_Payment(ArrayList arr)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Update_Direct_Payment", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                //Dim STR As String = inv(0).ToString()
                cmd.Parameters.AddWithValue("@mcode", arr[0].ToString());
                cmd.Parameters.AddWithValue("@Gen", Convert.ToInt32(arr[1].ToString()));
                cmd.Parameters.AddWithValue("@NetPayAmt", Convert.ToDecimal(arr[2].ToString()));
              
                cmd.Parameters.AddWithValue("@paydate", arr[3].ToString());
                cmd.Parameters.AddWithValue("@paymode", arr[4].ToString());
                cmd.Parameters.AddWithValue("@tds", Convert.ToDecimal(arr[5].ToString()));
                cmd.Parameters.AddWithValue("@deduction", Convert.ToDecimal(arr[6].ToString()));
                cmd.Parameters.AddWithValue("@bank", arr[7].ToString());
                cmd.Parameters.AddWithValue("@branch", arr[8].ToString());
                cmd.Parameters.AddWithValue("@ddno", arr[9].ToString());
                if (arr[10] == "")
                {
                    cmd.Parameters.AddWithValue("@dddate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@dddate", arr[10].ToString());
                }
                cmd.Parameters.AddWithValue("@adduser", arr[11].ToString());
                cmd.Parameters.AddWithValue("@PaidUnpaid", arr[12].ToString());
                cmd.Parameters.AddWithValue("@Type", arr[13].ToString());


                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable Binary_Commission(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            //SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction();
            try
            {

                //cmd = new SqlCommand("Commission_Binary_2ratio1", con);
                cmd = new SqlCommand("CalculateMultiTimeBinary", con);
                cmd.CommandType = CommandType.StoredProcedure;


                //cmd.Transaction = trans;




                //cmd.Parameters.AddWithValue("@fromdt", arr[0].ToString());
                //cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
                //cmd.Parameters.AddWithValue("@User", arr[2].ToString());

                cmd.CommandTimeout = 0;

                cmd.Parameters.AddWithValue("@fromdt", arr[0].ToString());
                cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
                //cmd.Parameters.AddWithValue("@fromdt", (DateTime.Parse(arr[0].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                //cmd.Parameters.AddWithValue("@todt", (DateTime.Parse(arr[1].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));

                ////cmd.Parameters.AddWithValue("@User", arr[2].ToString());




                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                //trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                //trans.Rollback();
                return dt1;
                //msg(ex.Message);
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable Spill_Commission(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("commissionSpill", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandTimeout = 0;

                cmd.Transaction = trans;




                cmd.Parameters.AddWithValue("@fromdt", arr[0].ToString());
                cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
                cmd.Parameters.AddWithValue("@adduser", arr[2].ToString());



                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                return dt1;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }


        public DataTable Search_Product_Delivered(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Search_Product_Delivered", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@mcode", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@sponsor", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@introcode", Arr[2].ToString());
            cmd.Parameters.AddWithValue("@amount", Arr[3].ToString());
            cmd.Parameters.AddWithValue("@dateFrm", Arr[4].ToString());
            cmd.Parameters.AddWithValue("@dateTo", Arr[5].ToString());
            cmd.Parameters.AddWithValue("@receipt", Arr[6].ToString());







            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public Boolean MemProductStatusChange(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }


            try
            {


                cmd = new SqlCommand("MemProductStatusChange", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@active", Arr[0].ToString());
                cmd.Parameters.AddWithValue("@mcode", Arr[1].ToString());
                cmd.Parameters.AddWithValue("@VerifyBy", Arr[2].ToString());

                adp = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                con.Close();

                return true;


            }

            catch (Exception ex)
            {
                return false;
            }


            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }




        }







        public ArrayList Delete_Member(ArrayList arr)
        {

            ArrayList vSuccessful = new ArrayList();


            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Delete_Member", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;




                cmd.Parameters.AddWithValue("@mcode", arr[0].ToString());
                cmd.Parameters.AddWithValue("@res", "").Direction = ParameterDirection.Output;
                cmd.Parameters["@res"].Size = 100;


                cmd.ExecuteNonQuery();



                vSuccessful.Add(cmd.Parameters["@res"].Value);






                cmd.Parameters.Clear();

                trans.Commit();
                con.Close();

                return vSuccessful;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                vSuccessful[0] = 0;
                return vSuccessful;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public Boolean Member_Rewards(ArrayList arr)
        {

          


            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Member_Rewards", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;




                //cmd.Parameters.AddWithValue("@mcode", arr[0].ToString());
                //cmd.Parameters.AddWithValue("@res", "").Direction = ParameterDirection.Output;
                //cmd.Parameters["@res"].Size = 100;


                cmd.ExecuteNonQuery();

              

                trans.Commit();
                con.Close();

                return true;


            }
            catch (Exception ex)
            {
                trans.Rollback();
              
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable Select_Member_Reward_list(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Select_Member_Reward_list", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@mcode", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@sponsor", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@introcode", Arr[2].ToString());
            cmd.Parameters.AddWithValue("@frmDt", Arr[3].ToString());
            cmd.Parameters.AddWithValue("@toDt", Arr[4].ToString());
          



            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }



        public DataTable Select_Member_Reward(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Select_Member_Reward", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@mcode", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@sponsor", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@introcode", Arr[2].ToString());
            cmd.Parameters.AddWithValue("@frmDt", Arr[3].ToString());
            cmd.Parameters.AddWithValue("@toDt", Arr[4].ToString());




            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }



        public Boolean Update_Member_Reward_Despatchaed(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }


            try
            {


                cmd = new SqlCommand("Update_Member_Reward_Despatchaed", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@active", Arr[0].ToString());
                cmd.Parameters.AddWithValue("@mcode", Arr[1].ToString());
                cmd.Parameters.AddWithValue("@VerifyBy", Arr[2].ToString());
                cmd.Parameters.AddWithValue("@rewardcode", Arr[3].ToString());
                cmd.Parameters.AddWithValue("@nogen", Arr[4].ToString());
                cmd.Parameters.AddWithValue("@LeftPoint", Arr[5].ToString());
                cmd.Parameters.AddWithValue("@RightPoint", Arr[6].ToString());

                adp = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                con.Close();

                return true;


            }

            catch (Exception ex)
            {
                return false;
            }


            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }

        }


        public Boolean Update_Member_Reward_Request(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }


            try
            {


                cmd = new SqlCommand("Update_Member_Reward_Request", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@active", Arr[0].ToString());
                cmd.Parameters.AddWithValue("@mcode", Arr[1].ToString());
                cmd.Parameters.AddWithValue("@VerifyBy", Arr[2].ToString());
                cmd.Parameters.AddWithValue("@rewardcode", Arr[3].ToString());
                cmd.Parameters.AddWithValue("@nogen", Arr[4].ToString());
                cmd.Parameters.AddWithValue("@LeftPoint", Arr[5].ToString());
                cmd.Parameters.AddWithValue("@RightPoint", Arr[6].ToString());

                adp = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                con.Close();

                return true;


            }

            catch (Exception ex)
            {
                return false;
            }


            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }




        }


        public DataTable Calculate_Member_Royality(ArrayList Arr)
        {

            DataTable dt1 = new DataTable();

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Calculate_Member_Royality", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;




                cmd.Parameters.AddWithValue("@fromdt", Arr[0].ToString());
                cmd.Parameters.AddWithValue("@todt", Arr[1].ToString());
                cmd.Parameters.AddWithValue("@User", Arr[2].ToString());



                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                return dt1;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }




        public ArrayList Insert_Repurchase(ArrayList Arr,DataTable dt)
        {
            ArrayList res = new ArrayList();
            res.Add(0);

            DataTable dt1 = new DataTable();

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Insert_Repurchase", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;




                cmd.Parameters.AddWithValue("@Member_Code", Arr[0].ToString());
                cmd.Parameters.AddWithValue("@date", Arr[1].ToString());
                cmd.Parameters.AddWithValue("@Adduser", Arr[2].ToString());


                cmd.Parameters.AddWithValue("@purchase", dt);

                cmd.Parameters["@purchase"].SqlDbType = SqlDbType.Structured;
                cmd.Parameters["@purchase"].TypeName = "dbo.Mem_Re_Purchase";

                cmd.Parameters.AddWithValue("@resMoneyReceipt", "").Direction = ParameterDirection.Output;
                cmd.Parameters["@resMoneyReceipt"].Size = 100;


                cmd.ExecuteNonQuery();

                trans.Commit();

                res[0] = 1;
                res.Add(cmd.Parameters["@resMoneyReceipt"].Value);


                cmd.Parameters.Clear();     
                con.Close();

                return res;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                return res;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }





        public DataTable Request_Epin(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Request_Epin", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


              
                cmd.Parameters.AddWithValue("@Package", arr[0].ToString());
                cmd.Parameters.AddWithValue("@NoEpin", Convert.ToInt32(arr[1].ToString()));
                cmd.Parameters.AddWithValue("@Date", arr[2].ToString());  
                cmd.Parameters.AddWithValue("@RequestedBy", arr[3].ToString());
             


                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                return dt1;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable Select_Requested_Epin(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            cmd = new SqlCommand("Select_Requested_Epin", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dateFrm", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@dateTO", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@Package", Arr[2].ToString());
            cmd.Parameters.AddWithValue("@RequestedBy", Arr[3].ToString());
         

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }



        public DataTable Select_Requested_Epin_Generate(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            cmd = new SqlCommand("Select_Requested_Epin_Generate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@dateFrm", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@dateTO", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@Package", Arr[2].ToString());
            cmd.Parameters.AddWithValue("@RequestedBy", Arr[3].ToString());


            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }




        public DataTable Member_Epin_Transfer(string str1, string str2, string str3, string str4)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Member_Epin_Transfer", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", str1);
            cmd.Parameters.AddWithValue("@todt", str2);
            cmd.Parameters.AddWithValue("@Mcode", str3);
            cmd.Parameters.AddWithValue("@Pcode", str4);

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }



        public bool Update_Epin_Transfer_Status(string str1, string str2, string str3)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Update_Epin_Transfer_Status", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                cmd.Parameters.AddWithValue("@TransferFrom", str1);
                cmd.Parameters.AddWithValue("@TransferTo", str2);
                cmd.Parameters.AddWithValue("@Epins", str3);


                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
               

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }




        public DataTable Commission_BV_Level(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            //SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Commission_BV_Level", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandTimeout = 0;

                //cmd.Transaction = trans;




                //cmd.Parameters.AddWithValue("@fromdt", arr[0].ToString());
                //cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
                //cmd.Parameters.AddWithValue("@User", arr[2].ToString());

                cmd.Parameters.AddWithValue("@fromdt", (DateTime.Parse(arr[0].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                cmd.Parameters.AddWithValue("@todt", (DateTime.Parse(arr[1].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                cmd.Parameters.AddWithValue("@User", arr[2].ToString());




                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                //trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                //trans.Rollback();
                return dt1;
                //msg(ex.Message);
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable Search_Product_Details(ArrayList arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Search_Product_Details", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", arr[0].ToString());
            cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
            cmd.Parameters.AddWithValue("@Mcode", arr[2].ToString());
            cmd.Parameters.AddWithValue("@Ccode", arr[3].ToString());
            cmd.Parameters.AddWithValue("@Pcode", arr[4].ToString());

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }


        public DataTable View_Binary_Commission_Details(ArrayList arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("View_Binary_Commission_Details", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", arr[0].ToString());
            cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
            cmd.Parameters.AddWithValue("@Mcode", arr[2].ToString());
            cmd.Parameters.AddWithValue("@AllRecord", arr[3].ToString());
            cmd.Parameters.AddWithValue("@TType", arr[4].ToString());
            cmd.Parameters.AddWithValue("@PayStatus", arr[5].ToString());
          

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }


        public DataTable Payment_Direct_Commission_New(string str1, string str2, string str3, string str4, string str5)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            cmd = new SqlCommand("Payment_Direct_Commission_New", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@NoGen", str1);
            cmd.Parameters.Add("@Mcode", str2);
            cmd.Parameters.Add("@Type", str3);
            cmd.Parameters.Add("@frmdt", str4);
            cmd.Parameters.Add("@todt", str5);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;

        }



        public DataTable Payment_Direct_Commission_OneReceipt(string NoGen, string Mcode, string vType, string FDate, string TDate, string PStatus)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            cmd = new SqlCommand("Payment_Direct_Commission_OneTime", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@NoGen", NoGen);
            cmd.Parameters.Add("@Mcode", Mcode);
            cmd.Parameters.Add("@Type", vType);
            cmd.Parameters.Add("@frmdt", FDate);
            cmd.Parameters.Add("@todt", TDate);
            cmd.Parameters.Add("@PayStatus", PStatus);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;

        }




        public bool Update_Direct_Payment_OneReceipt(ArrayList arr)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Update_Direct_Payment_OneReceipt", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                //Dim STR As String = inv(0).ToString()
                cmd.Parameters.AddWithValue("@mcode", arr[0].ToString());
                cmd.Parameters.AddWithValue("@Gen", Convert.ToInt32(arr[1].ToString()));
                cmd.Parameters.AddWithValue("@NetPayAmt", Convert.ToDecimal(arr[2].ToString()));

                cmd.Parameters.AddWithValue("@paydate", arr[3].ToString());
                cmd.Parameters.AddWithValue("@paymode", arr[4].ToString());
                cmd.Parameters.AddWithValue("@tds", Convert.ToDecimal(arr[5].ToString()));
                cmd.Parameters.AddWithValue("@deduction", Convert.ToDecimal(arr[6].ToString()));
                cmd.Parameters.AddWithValue("@bank", arr[7].ToString());
                cmd.Parameters.AddWithValue("@branch", arr[8].ToString());
                cmd.Parameters.AddWithValue("@ddno", arr[9].ToString());
                if (arr[10] == "")
                {
                    cmd.Parameters.AddWithValue("@dddate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@dddate", arr[10].ToString());
                }
                cmd.Parameters.AddWithValue("@adduser", arr[11].ToString());
                cmd.Parameters.AddWithValue("@PaidUnpaid", arr[12].ToString());
                cmd.Parameters.AddWithValue("@Type", arr[13].ToString());
                cmd.Parameters.AddWithValue("@FDate", arr[14].ToString());
                cmd.Parameters.AddWithValue("@TDate", arr[15].ToString());
                cmd.Parameters.AddWithValue("@MLevel", arr[16].ToString());


                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }


        public DataTable Get_Member_Tree(string str)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction

            cmd = new SqlCommand("Get_Member_Tree", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@loginid", str);
            adp = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            //trans.Commit()

            return dt;

            //MessageBox.Show("Data Updated Successfully")




        }



        public DataTable select_Package_category(string vPCode)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("select_Package_category", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PCode", vPCode);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataTable Select_Member_Send_Message(string str1, string str2, string str3, string str4, string str5, string str6)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Select_Member_Send_Message", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", str1);
            cmd.Parameters.AddWithValue("@todt", str2);
            cmd.Parameters.AddWithValue("@Introcode", str3);
            cmd.Parameters.AddWithValue("@Mcode", str4);
            cmd.Parameters.AddWithValue("@Mname", str5);
            cmd.Parameters.AddWithValue("@Pcode", str6);

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }




        public DataTable Generate_Rewards(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            //SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction();
            try
            {


                cmd = new SqlCommand("Generate_Rewards", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandTimeout = 0;


                cmd.Parameters.AddWithValue("@fromdt", (DateTime.Parse(arr[0].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                cmd.Parameters.AddWithValue("@todt", (DateTime.Parse(arr[1].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                cmd.Parameters.AddWithValue("@User", arr[2].ToString());




                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                //trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                //trans.Rollback();
                return dt1;
                //msg(ex.Message);
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }




        public DataTable check_Intro_Position(string vIntro, string vPosition)
        {
           
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("check_Intro_Position", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@intro", vIntro);
            cmd.Parameters.AddWithValue("@Position", vPosition);


            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;



        }


        public DataTable Forget_GetMemberdetails(string vMCode, string vType)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Forget_GetMemberdetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@McodeOrPhone", vMCode);
            cmd.Parameters.AddWithValue("@vType", vType);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataTable Level_Commission(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Cmmission_Level", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandTimeout = 0;

                cmd.Transaction = trans;




                cmd.Parameters.AddWithValue("@fromdt", arr[0].ToString());
                cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
                cmd.Parameters.AddWithValue("@adduser", arr[2].ToString());



                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                return dt1;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable MPSSB_Commission(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

          //  trans = con.BeginTransaction();
            try
            {

               // cmd = new SqlCommand("Commission_MPSSB", con);

                cmd = new SqlCommand("Calculate_No_Days_SingleLeg", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandTimeout = 0;

              //  cmd.Transaction = trans;




                //cmd.Parameters.AddWithValue("@fromdt", arr[0].ToString());
                //cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
                //cmd.Parameters.AddWithValue("@User", arr[2].ToString());

                cmd.Parameters.AddWithValue("@fromdt", (DateTime.Parse(arr[0].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                cmd.Parameters.AddWithValue("@todt", (DateTime.Parse(arr[1].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                cmd.Parameters.AddWithValue("@User", arr[2].ToString());




                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

              //  trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
              //  trans.Rollback();
                return dt1;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable SpillDevelopment_Commission(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Commission_SpillDevelopment", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandTimeout = 0;

                cmd.Transaction = trans;




                cmd.Parameters.AddWithValue("@fromdt", arr[0].ToString());
                cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
                cmd.Parameters.AddWithValue("@adduser", arr[2].ToString());



                //cmd.ExecuteNonQuery();



                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                return dt1;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }





        public DataTable PopulateRootLevel(string vMCode)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            //cmd = new SqlCommand("PopulateRootLevel", con);
            cmd = new SqlCommand("PopulateRootLevel_Magic", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Mcode", vMCode);


            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }


        public DataTable PopulateSubLevelMember(string vMCode)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            //cmd = new SqlCommand("PopulateSubLevel", con);
            cmd = new SqlCommand("PopulateSubLevel_Magic", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Mcode", vMCode);


            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }



        public DataTable Payment_Direct_Commission_Common(string NoGen, string Mcode, string vType, string FDate, string TDate, string PStatus)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            cmd = new SqlCommand("Payment_Direct_Commission_Common", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@NoGen", NoGen);
            cmd.Parameters.Add("@Mcode", Mcode);
            cmd.Parameters.Add("@Type", vType);
            cmd.Parameters.Add("@frmdt", FDate);
            cmd.Parameters.Add("@todt", TDate);
            cmd.Parameters.Add("@PayStatus", PStatus);
            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;

        }






        public string Update_Common_Payment_OneReceipt(ArrayList arr)
        {

            string vMoneyReceipt = "";


            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Update_Common_Payment_OneReceipt", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                //Dim STR As String = inv(0).ToString()
                cmd.Parameters.AddWithValue("@mcode", arr[0].ToString());
                cmd.Parameters.AddWithValue("@Gen", arr[1].ToString());
                cmd.Parameters.AddWithValue("@NetPayAmt", Convert.ToDecimal(arr[2].ToString()));

                cmd.Parameters.AddWithValue("@paydate", arr[3].ToString());
                cmd.Parameters.AddWithValue("@paymode", arr[4].ToString());
                cmd.Parameters.AddWithValue("@tds", Convert.ToDecimal(arr[5].ToString()));
                cmd.Parameters.AddWithValue("@deduction", Convert.ToDecimal(arr[6].ToString()));
                cmd.Parameters.AddWithValue("@bank", arr[7].ToString());
                cmd.Parameters.AddWithValue("@branch", arr[8].ToString());
                cmd.Parameters.AddWithValue("@ddno", arr[9].ToString());
                if (arr[10] == "")
                {
                    cmd.Parameters.AddWithValue("@dddate", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@dddate", arr[10].ToString());
                }
                cmd.Parameters.AddWithValue("@adduser", arr[11].ToString());
                cmd.Parameters.AddWithValue("@PaidUnpaid", arr[12].ToString());
                cmd.Parameters.AddWithValue("@Type", arr[13].ToString());
                cmd.Parameters.AddWithValue("@FDate", arr[14].ToString());
                cmd.Parameters.AddWithValue("@TDate", arr[15].ToString());
                cmd.Parameters.AddWithValue("@MLevel", arr[16].ToString());

                cmd.Parameters.AddWithValue("@DirectAmt", arr[17].ToString());
                cmd.Parameters.AddWithValue("@SpillAmt", arr[18].ToString());
                cmd.Parameters.AddWithValue("@SpillDevAmt", arr[19].ToString());
                cmd.Parameters.AddWithValue("@BinaryAmt", arr[20].ToString());
                cmd.Parameters.AddWithValue("@MPSSBAmt", arr[21].ToString());
                cmd.Parameters.AddWithValue("@LevelAmt", arr[22].ToString());




                cmd.Parameters.AddWithValue("@resReceipt", "").Direction = ParameterDirection.Output;
                cmd.Parameters["@resReceipt"].Size = 100;


                cmd.ExecuteNonQuery();


                vMoneyReceipt = cmd.Parameters["@resReceipt"].Value.ToString();


                cmd.Parameters.Clear();

                trans.Commit();

                return vMoneyReceipt;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return vMoneyReceipt;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public bool Admin_update_password(string str1, string str2, string str3)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Admin_update_password", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                //Dim STR As String = inv(0).ToString()
                cmd.Parameters.AddWithValue("@mcode", str1);

                cmd.Parameters.AddWithValue("@old_password", str2);
                cmd.Parameters.AddWithValue("@new_password", str3);


                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable Search_Member_Epin_Delete(string str1, string str2, string str3, string str4)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Search_Member_Epin_Delete", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@frmdt", str1);
            cmd.Parameters.AddWithValue("@todt", str2);
            cmd.Parameters.AddWithValue("@Mcode", str3);
            cmd.Parameters.AddWithValue("@Pcode", str4);

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }




        public bool Delete_Epin_Details(string str1, string str2, string str3)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Delete_Epin_Details", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


               
                cmd.Parameters.AddWithValue("@requestedby", str1);
                cmd.Parameters.AddWithValue("@Epins", str3);


                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;


            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }





        public bool reject_epin_request(string str1)
        {
            SqlTransaction trans = default(SqlTransaction);

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            trans = con.BeginTransaction("MyTransaction");


            try
            {


                cmd = new SqlCommand("reject_epin_request", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = trans;

                cmd.Parameters.AddWithValue("@reqestno", str1);
               
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();



                trans.Commit();


                return true;
            }
            catch (Exception ex)
            {
                //message(ex.ToString());
                trans.Rollback();

                return false;
            }
            finally
            {
                con.Close();
            }

        }

        public bool Admin_update_Loginid(string str1, string str2)
        {

            SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            trans = con.BeginTransaction();
            try
            {

                cmd = new SqlCommand("Admin_Update_Loginid", con);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Transaction = trans;


                //Dim STR As String = inv(0).ToString()
              

                cmd.Parameters.AddWithValue("@old_mcode", str1);
                cmd.Parameters.AddWithValue("@new_mcode", str2);


                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();

                trans.Commit();

                return true;
                //message("Data added Successfully")

            }
            catch (Exception ex)
            {
                trans.Rollback();
                return false;
                //message(ex.Message)
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable Magic_ReArrange(string vUser, string vAllRows)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
          
            cmd = new SqlCommand("Arrange_MagicPool", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Edit_User", vUser);
            cmd.Parameters.AddWithValue("@AllRows", vAllRows);



            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }



        public DataTable Generate_MagicPool(ArrayList arr)
        {

            DataTable dt1 = new DataTable();

            //SqlTransaction trans = default(SqlTransaction);
            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }

            //trans = con.BeginTransaction();
            try
            {


                cmd = new SqlCommand("Generate_Rewards_MagicPool", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandTimeout = 0;



                cmd.Parameters.AddWithValue("@fromdt", (DateTime.Parse(arr[0].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                cmd.Parameters.AddWithValue("@todt", (DateTime.Parse(arr[1].ToString(), System.Globalization.CultureInfo.CreateSpecificCulture("en-CA"))));
                cmd.Parameters.AddWithValue("@User", arr[2].ToString());




                adp = new SqlDataAdapter(cmd);

                adp.Fill(dt1);


                cmd.Parameters.Clear();

                //trans.Commit();
                con.Close();

                return dt1;


            }
            catch (Exception ex)
            {
                //trans.Rollback();
                return dt1;
                //msg(ex.Message);
            }
            finally
            {
                cmd.Parameters.Clear();
                con.Close();
            }
        }



        public DataTable Select_Member_MagicGift_list(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Select_Member_MagicGift_list", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@mcode", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@sponsor", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@introcode", Arr[2].ToString());
            cmd.Parameters.AddWithValue("@frmDt", Arr[3].ToString());
            cmd.Parameters.AddWithValue("@toDt", Arr[4].ToString());




            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }


        public DataTable Select_Member_MagicGift(ArrayList Arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("Select_Member_MagicGift", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@mcode", Arr[0].ToString());
            cmd.Parameters.AddWithValue("@sponsor", Arr[1].ToString());
            cmd.Parameters.AddWithValue("@introcode", Arr[2].ToString());
            cmd.Parameters.AddWithValue("@frmDt", Arr[3].ToString());
            cmd.Parameters.AddWithValue("@toDt", Arr[4].ToString());




            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();

            return dt;

        }



        public DataTable View_Commission_Summary(ArrayList arr)
        {

            if (con.State != ConnectionState.Open)
            {
                con.Open();
            }
            cmd = new SqlCommand("View_Commission_Summary", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@frmdt", arr[0].ToString());
            cmd.Parameters.AddWithValue("@todt", arr[1].ToString());
            cmd.Parameters.AddWithValue("@Mcode", arr[2].ToString());
            cmd.Parameters.AddWithValue("@PayStatus", arr[3].ToString());

            adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            con.Close();
            return dt;


        }



    }








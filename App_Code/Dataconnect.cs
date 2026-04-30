using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;



namespace Dataacces
{

   public class Dataconnect
    {
        //public static string connstring = "Data Source=DESKTOP-V7BJOPN; Initial Catalog=PS_LIFEQ_DB; Integrated Security=true";
       //public static string connstring = "Data Source=p1420.use1.mysecurecloudhost.com; Initial Catalog=PS_ALGOSPARX_DB; User Id=ultramoc_AlgoSparx_user; Password=4R62ix@f315@#";
        //public static string connstring = "Data Source=345.345.209.4; Initial Catalog=PS_ALGOSPARX_DB; User Id=sa; Password=g3M1Xh54izZ!*H";

        public static string connstring = "Data Source=WIN-E9RGEF1OU8N; Initial Catalog=PS_ALGOSPARX_DB; User Id=sa; Password=g3M1Xh54izZ!*H";

       //ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
      // public static string connstring = ConfigurationSettings.AppSettings["Abhinavprayasconn"].ToString();
       SqlConnection objcon = new SqlConnection(connstring);
       SqlCommand objcmd = new SqlCommand();
    
       public bool Opencon()
       {
           try
           {
               if (objcon.State == ConnectionState.Closed)
               {
                   objcon.Open();
               }
               objcmd.Connection = objcon;
               return true;
           }
           catch (Exception ex) { throw new Exception("Error: In Open connesction"); return false; }
       }

       public bool Closecon()
       {
           try
           {
               if (objcon.State == ConnectionState.Open)
               {
                   objcon.Close();
               }
               objcmd.Dispose();
               return true;
           }
           catch (Exception ex) { throw new Exception("Error: In Close connesction"); return false; }
       }
       public static int ExecuteQuery(SqlCommand sqlcmd)
       {


           try
           {

               int affectedrecord = 0;
               Dataconnect objdc = new Dataconnect();

               if (objdc.Opencon() == true)
               {


                   SqlTransaction transaction;

                   transaction = objdc.objcon.BeginTransaction();
                   sqlcmd.Connection = objdc.objcon;
                   sqlcmd.CommandTimeout = 2800;
                   sqlcmd.Transaction = transaction;


                   try
                   {
                       affectedrecord = sqlcmd.ExecuteNonQuery();
                       transaction.Commit();
                       objdc.Closecon();
                       objdc = null;
                       return affectedrecord;

                   }

                   catch (Exception ex)
                   {

                       transaction.Rollback();

                       throw ex;

                   }


               }

               else
               {
                   return 0;
               }

           }

           catch (Exception ex) { throw ex;/* new Exception("Error: In ExecuteNonquery");*/ }








           ///--- Old Withou Transaction----------------------

           //try
           //{
           //    Dataconnect objdc = new Dataconnect();
           //    int affectedrecord = 0;
           //    if (objdc.Opencon() == true)
           //    {
           //        sqlcmd.Connection = objdc.objcon;
           //        affectedrecord = sqlcmd.ExecuteNonQuery();
           //        objdc.Closecon();
           //        objdc = null;
           //        return affectedrecord;
           //    }
           //    else { return affectedrecord; }

           //}
           //catch (Exception ex) { throw ex;/* new Exception("Error: In ExecuteNonquery");*/ }

       }



       //public static int ExecuteQuery(SqlCommand sqlcmd)
       //{           
       //    try
       //    {
       //        Dataconnect objdc = new Dataconnect();
       //        int affectedrecord = 0;
       //        if (objdc.Opencon() == true)
       //        {
       //            sqlcmd.Connection = objdc.objcon;
       //            sqlcmd.CommandTimeout = 150;
       //            affectedrecord = sqlcmd.ExecuteNonQuery();
       //            objdc.Closecon();
       //            objdc = null;
       //            return affectedrecord;
       //        }
       //        else { return affectedrecord; }

       //    }
       //    catch (Exception ex) { throw ex;/* new Exception("Error: In ExecuteNonquery");*/ }
       
       //}
     
       public static DataTable Generatedatatable(SqlCommand sqlcmd) 
       {
           try { Dataconnect objdc = new Dataconnect();

           if (objdc.Opencon() == true)
           {
               sqlcmd.Connection = objdc.objcon;
               SqlDataReader dr;
               DataTable objdt = new DataTable();
               dr = sqlcmd.ExecuteReader();
               objdt.Load(dr);
               objdc.Closecon();
               objdc = null;
               return objdt;
           }
           else { return null; }
           }
           catch (Exception Exception) { throw Exception /*new Exception("Error: In Generatedatatable")*/; }
       }
        public DataSet RetrieveRecords(DataSet ds, SqlCommand cmd)
    {
        try
        {
            cmd.Connection = objcon;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            Opencon();
            da.Fill(ds);
            return ds;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
       {
            Closecon();
        }
    }
        public DataTable RetrieveRecordsdt(DataTable objdt, SqlCommand cmd)
        {
            try
            {
                Dataconnect objdc = new Dataconnect();

                if (objdc.Opencon() == true)
                {
                    cmd.Connection = objdc.objcon;
                    SqlDataReader dr;
                    
                    dr = cmd.ExecuteReader();
                    objdt.Load(dr);
                    objdc.Closecon();
                    objdc = null;
                    return objdt;
                }
                else { return null; }
            }
            catch (Exception Exception) { throw Exception /*new Exception("Error: In Generatedatatable")*/; }
            //try
            //{
            //    cmd.Connection = objcon;
            //    cmd.CommandTimeout = 28000;
            //    SqlDataAdapter da = new SqlDataAdapter(cmd);
            //    Opencon();
            //    da.Fill(dt);
            //    return dt;
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            //finally
            
            //{
            //    Closecon();
            //}
        }
        public void FillGV(GridView gv, SqlCommand cmd)
        {
            try
            {
                DataSet ds = new DataSet();
                Opencon();
                cmd.Connection = objcon;
                RetrieveRecords(ds, cmd);
                gv.DataSource = ds;
                gv.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Closecon();
            }
        }

        public static int Executescalar(SqlCommand sqlcmd)
        {
            try
            {
                Dataconnect objdc = new Dataconnect();
                int affectedrecord = 0;
                if (objdc.Opencon() == true)
                {
                    sqlcmd.Connection = objdc.objcon;
                    affectedrecord =Convert.ToInt16( sqlcmd.ExecuteScalar());
                    objdc.Closecon();
                    objdc = null;
                    return affectedrecord;
                }
                else { return affectedrecord; }

            }
            catch (Exception ex) { throw ex;/* new Exception("Error: In ExecuteNonquery");*/ }

        }
     


       internal int InsertToPurchaseItems()
       {
           throw new NotImplementedException();
       }

       internal int RegistrationByUser()
       {
           throw new NotImplementedException();
       }

       internal static void ExecuteQuery()
       {
           throw new NotImplementedException();
       }
    }
}

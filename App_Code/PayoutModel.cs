
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

public class PayoutModel
{
    public string mobile { get; set; }
    public string AccountNumber { get; set; }
    public string IfscCode { get; set; }
    public string IsPayoutactive { get; set; }
    public string bankName { get; set; }
    public string AccountHolderName { get; set; }
    public string address { get; set; }
    public string bankid { get; set; }
    public string emailid { get; set; }
    public string WorkingWallet { get; set; }
    public string Payoutamount { get; set; }
}


    public class Result
    {
        public string status { get; set; }
        public string message { get; set; }
        public string remark { get; set; }
    }   
 

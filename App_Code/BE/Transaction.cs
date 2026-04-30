using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RechargeReturn
/// </summary>
public class Transaction
{
	/// <summary>
	/// FOR ADDING SENDERS
	/// </summary>

    //public string status { get; set; }
    public string transaction_date { get; set; }
    public string errorcode { get; set; }

    public string payid { get; set; }
    //public string txstatus_desc { get; set; }
    public string txnid { get; set; }
    //public string bank_ref { get; set; }
    //public string mode { get; set; }
    //public string account_number { get; set; }
    //public string amount { get; set; }
    //public string charge { get; set; }

    public TransactionResult data { get; set; }


    public string response_code { get; set; }
    public string status { get; set; }
    public string status_id { get; set; }
    public string utr { get; set; }
    public string report_id { get; set; }
    public string orderid { get; set; }
    public string message { get; set; }
}
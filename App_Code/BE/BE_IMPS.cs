using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RechargeReturn
/// </summary>
public class BE_IMPS
{
	/// <summary>
	/// FOR ADDING SENDERS
	/// </summary>
    public string senderid { get; set; }
    public string Mobile_number { get; set; }
    public string mobile_number { get; set; }
    public bool otp { get; set; }

    public string status { get; set; }
    public string response_code { get; set; }
    public string message { get; set; }

    public string name { get; set; }
    public string limit { get; set; }
    public string beneficiaryid { get; set; }
    public string payid { get; set; }
    public string orderid { get; set; }
    public string txnid { get; set; }
    public string utr { get; set; }
    public string amount { get; set; }
    public string transaction_date { get; set; }

    public string ChannelType { get; set; }
    public string AddedBy { get; set; }
    public string clientid { get; set; }
    public string BankName { get; set; }
    public string BankCode { get; set; }
    public string Accountnumber { get; set; }
    public string fromWallet { get; set; }

    public string first_name { get; set; }
    public string last_name { get; set; }
    public string remaining_limit { get; set; }
    public string dob { get; set; }
    public string total_limit { get; set; }
    public string user_id { get; set; }

    public string pin_code { get; set; }
    public string card_number { get; set; }

}
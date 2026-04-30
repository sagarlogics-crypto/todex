using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RechargeReturn
/// </summary>
public class TransactionResult
{
	/// <summary>
	/// FOR ADDING SENDERS
	/// </summary>

    public string payid { get; set; }
    public string txstatus_desc { get; set; }
    public string tid { get; set; }
    public string bank_ref { get; set; }
    public string mode { get; set; }
    public string account_number { get; set; }
    public string amount { get; set; }
    public string charge { get; set; }


    //payid":89,"txstatus_desc":"Success","tid":"1255230925","bank_ref":"902216139980","mode":"IMPS","account_number":"918010099011520","amount":"100.00","charge":"
}
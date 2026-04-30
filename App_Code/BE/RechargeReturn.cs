using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for RechargeReturn
/// </summary>
public class RechargeReturn
{
	
    public string payid { get; set; }
    public string operator_ref { get; set; }
    public string status { get; set; }
    public string status_id { get; set; }
    public string utr { get; set; }
    public string report_id { get; set; }
    public string orderid { get; set; }
    public string message { get; set; }
    public string txstatus_desc { get; set; }

    public string provider_id { get; set; }
    public string number { get; set; }
    public string amount { get; set; }
    public string name { get; set; }
    public string duedate { get; set; }
    public string TrxType { get; set; }
    public string ClientId { get; set; }

}
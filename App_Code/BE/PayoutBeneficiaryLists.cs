using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BankList
/// </summary>
public class PayoutBeneficiaryLists
{
    public string page { get; set; }
    public string total_pages { get; set; }
    public string total_results { get; set; }
    public List<PayoutBeneficiaryList> results { get; set; }
    
}
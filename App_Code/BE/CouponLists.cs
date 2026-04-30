using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BE_BankList
/// </summary>
public class CouponLists
{
    
    public string status { get; set; }
    public List<CouponList> Coupons { get; set; }
    public List<Coupondata> data { get; set; }
}
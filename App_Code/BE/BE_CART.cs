using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BE_CART
/// </summary>
public class BE_CART
{
	public BE_CART()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    
    public int ItemId { get; set; }
    public string ItemCode { get; set; }
    public string ItemName { get; set; }
    public double Rate { get; set; }
    public float Discount { get; set; }
    public float Qnty { get; set; }
    public float TaxRate { get; set; }
    public double TaxAmount { get; set; }
}
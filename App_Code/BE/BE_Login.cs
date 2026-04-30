using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BE_Login
/// </summary>
public class BE_Login
{
	public BE_Login()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public string LoginId { get; set; }
    public string UserPassword { get; set; }
    public int UserId { get; set; }
    public int CompanyId { get; set; }
}
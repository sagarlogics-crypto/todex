using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BE_Global
/// </summary>
public class BE_GSTGlobal
{
    public BE_GSTGlobal()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public string LoginId { get; set; }
    public string UserPassword { get; set; }
    public int UserId { get; set; }
    public int CompanyId { get; set; }
    public Int64 ProductId { get; set; }
    public string UserCode { get; set; }
    public string Condition { get; set; }
}
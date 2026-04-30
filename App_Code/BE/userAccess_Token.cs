using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BankList
/// </summary>
public class userAccess_Token
{
    public string id { get; set; }
    public string name { get; set; }
    public string email { get; set; }
    public string mobile { get; set; }
    public profile1 profile { get; set; }
    public balance1 balance { get; set; }
    public string company { get; set; }
    public string card { get; set; }
    public string role { get; set; }
    public string status { get; set; }
    public class balance1
    {
        public string id { get; set; }
        public string user_id { get; set; }
        public string user_balance { get; set; }
        public string aeps_balance { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }
    public class profile1
    {
        public string id { get; set; }
        public string user_id { get; set; }
        public string kyc { get; set; }
        public string address { get; set; }
        public string first_name { get; set; }
        public string walletid { get; set; }
        public string last_name { get; set; }
        public string pin_code { get; set; }
        public string pan_card { get; set; }
        public string company_name { get; set; }
    }
}
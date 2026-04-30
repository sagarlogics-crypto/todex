using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for BankList
/// </summary>
public class providersList
{
    public string title { get; set; }
    public List<services1> services { get; set; }
    public List<providers1> providers { get; set; }

    public class services1
    {
        public string id { get; set; }
        public string service_name { get; set; }
        public string description { get; set; }
        public string icon { get; set; }
        public string url { get; set; }
        public string company_id { get; set; }
        public string active { get; set; }
        public string type { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }
    public class providers1
    {
        public string id { get; set; }
        public string provider_name { get; set; }
        public string service_id { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public string icon { get; set; }
    }
}
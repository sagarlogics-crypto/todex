using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

/// <summary>
/// Summary description for Offer
/// </summary>
class RootObject
{
    [JsonProperty("response")]
    public data response { get; set; }
}

class data
{
    [JsonProperty("Offer")]
    public Dictionary<string, Offers> Offer { get; set; }
}

class Offers
{
    [JsonProperty(PropertyName = "id")]
    public string id { get; set; }
    [JsonProperty(PropertyName = "preview_url")]
    public string preview_url { get; set; }
    [JsonProperty(PropertyName = "name")]
    public string name { get; set; }
    [JsonProperty(PropertyName = "payout_cap")]
    public string payout_cap { get; set; }
    [JsonProperty(PropertyName = "payout_type")]
    public string payout_type { get; set; }
    [JsonProperty(PropertyName = "percent_payout")]
    public string percent_payout { get; set; }
    [JsonProperty(PropertyName = "protocol")]
    public string protocol { get; set; }
    [JsonProperty(PropertyName = "status")]
    public string status { get; set; }
    [JsonProperty(PropertyName = "show_custom_variables")]
    public string show_custom_variables { get; set; }
    [JsonProperty(PropertyName = "terms_and_conditions")]
    public string terms_and_conditions { get; set; }
    [JsonProperty(PropertyName = "description")]
    public string description { get; set; }
    [JsonProperty(PropertyName = "default_payout")]
    public string default_payout { get; set; }
    [JsonProperty(PropertyName = "default_goal_name")]
    public string default_goal_name { get; set; }
    [JsonProperty(PropertyName = "currency")]
    public string currency { get; set; }
    [JsonProperty(PropertyName = "conversion_cap")]
    public string conversion_cap { get; set; }

    [JsonProperty(PropertyName = "expiration_date")]
    public string expiration_date { get; set; }

    [JsonProperty(PropertyName = "featured")]
    public string featured { get; set; }

}
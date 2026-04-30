using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

/// <summary>
/// Summary description for BankList
/// </summary>
[JsonObject(MemberSerialization = MemberSerialization.OptIn)]
public class CouponList
{
    [JsonProperty(PropertyName = "featured")]
    public string featured { get; set; }
    [JsonProperty(PropertyName = "exclusive")]
    public string exclusive { get; set; }
    [JsonProperty(PropertyName = "promo_id")]
    public string promo_id { get; set; }
    [JsonProperty(PropertyName = "offer_id")]
    public string offer_id { get; set; }
    [JsonProperty(PropertyName = "offer_name")]
    public string offer_name { get; set; }
    [JsonProperty(PropertyName = "coupon_title")]
    public string coupon_title { get; set; }
    [JsonProperty(PropertyName = "category")]
    public string category { get; set; }
    [JsonProperty(PropertyName = "coupon_description")]
    public string coupon_description { get; set; }
    [JsonProperty(PropertyName = "coupon_type")]
    public string coupon_type { get; set; }
    [JsonProperty(PropertyName = "coupon_code")]
    public string coupon_code { get; set; }
    [JsonProperty(PropertyName = "link")]
    public string link { get; set; }
    [JsonProperty(PropertyName = "coupon_expiry")]
    public string coupon_expiry { get; set; }
    [JsonProperty(PropertyName = "added")]
    public string added { get; set; }
    [JsonProperty(PropertyName = "preview_url")]
    public string preview_url { get; set; }
    [JsonProperty(PropertyName = "store_name")]
    public string store_name { get; set; }
    [JsonProperty(PropertyName = "store_link")]
    public string store_link { get; set; }
    [JsonProperty(PropertyName = "store_image")]
    public string store_image { get; set; }


}
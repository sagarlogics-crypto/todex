using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AutoGeneratePassword
/// </summary>
public class AutoGenerateQueryString
{
    public AutoGenerateQueryString()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public static string GenerateQueryString(int StringLength)
    {
        string _allowedChars = "123456789ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxuz";
        Random randNum = new Random();
        char[] chars = new char[StringLength];
        int allowedCharCount = _allowedChars.Length;
        for (int i = 0; i < StringLength; i++)
        {
            chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
        }
        return new string(chars);
    }
public static string GenerateQueryStringPass(int StringLength)
    {
        string _allowedChars = "123456789";
        Random randNum = new Random();
        char[] chars = new char[StringLength];
        int allowedCharCount = _allowedChars.Length;
        for (int i = 0; i < StringLength; i++)
        {
            chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
        }
        return new string(chars);
    }
    public static string GenerateQueryStringHashCode(int StringLength)
    {
        string _allowedChars = "123456789abcdefghijklmnopqrstuvwxuz";
        Random randNum = new Random();
        char[] chars = new char[StringLength];
        int allowedCharCount = _allowedChars.Length;
        for (int i = 0; i < StringLength; i++)
        {
            chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
        }
        return new string(chars);
    }
    public static string GenerateTicketId(int StringLength)
    {
        string _allowedChars = "123456789";
        Random randNum = new Random();
        char[] chars = new char[StringLength];
        int allowedCharCount = _allowedChars.Length;
        for (int i = 0; i < StringLength; i++)
        {
            chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
        }
        return new string(chars);
    }
    public static string GenerateOTP(int StringLength)
    {
        string _allowedChars = "123456789";
        Random randNum = new Random();
        char[] chars = new char[StringLength];
        int allowedCharCount = _allowedChars.Length;
        for (int i = 0; i < StringLength; i++)
        {
            chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
        }
        return new string(chars);
    }
}
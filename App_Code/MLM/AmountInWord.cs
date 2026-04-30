using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.CSharp;

/// <summary>
/// Summary description for AmountInWord
/// </summary>
public class AmountInWord
{
	public AmountInWord()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public string AmountWord(int amount)
    {
        string ToWords = null;
        //string ToPaise = null;
        string[] FixWord = null;
        int X = 0;
        int i = 0;
        int j = 0;
        int NmMode = 0;

        FixWord = new string[90];
        FixWord[1] = "One ";
        FixWord[2] = "Two ";
        FixWord[3] = "Three ";
        FixWord[4] = "Four ";
        FixWord[5] = "Five ";
        FixWord[6] = "Six ";
        FixWord[7] = "Seven ";
        FixWord[8] = "Eight ";
        FixWord[9] = "Nine ";
        FixWord[10] = "Ten ";
        FixWord[11] = "Eleven ";
        FixWord[12] = "Twelve ";
        FixWord[13] = "Thirteen ";
        FixWord[14] = "Fourteen ";
        FixWord[15] = "Fifteen ";
        FixWord[16] = "Sixteen ";
        FixWord[17] = "Seventeen ";
        FixWord[18] = "Eighteen ";
        FixWord[19] = "Nineteen ";
        FixWord[20] = "Twenty ";

        for (i = 21; i <= 90; i++)
        {
            if (i == 30)
                FixWord[30] = "Thirty ";
            else if (i == 40)
                FixWord[30] = "Forty ";
            else if (i == 50)
                FixWord[30] = "Fifty ";
            else if (i == 60)
                FixWord[30] = "Sixty ";
            else if (i == 70)
                FixWord[30] = "Seventy ";
            else if (i == 80)
                FixWord[30] = "Eighty ";
            else if (i == 90)
                FixWord[30] = "Ninety ";
            else
                FixWord[30] = "";
        }

        ToWords = "";
        //ToPaise = "";

        j = amount;

        //---------------------- Crores ---------------------
        //Crores
        if (j >= 10000000 & j <= 999999999)
        {
            X = Convert.ToInt32(j / 10000000);
            if (X >= 1 & X <= 19)
            {
                ToWords = ToWords + FixWord[X] + "Crore ";
            }
            if (X >= 20 & X <= 99)
            {
                if (Convert.ToInt32(X / 10) == X / 10)
                {
                    ToWords = ToWords + FixWord[X] + "Crore ";
                }
                else
                {
                    NmMode = X % 10;
                    ToWords = ToWords + FixWord[X - NmMode];
                    ToWords = ToWords + FixWord[NmMode] + "Crore ";
                }
            }
            j = j - (X * 10000000);
        }
        //---------------------- Lakhs---------------------
        //Lakhs
        if (j >= 100000 & j <= 9999999)
        {
            X = Convert.ToInt32(j / 100000);
            if (X >= 1 & X <= 19)
            {
                ToWords = ToWords + FixWord[X] + "Lakh ";
            }
            if (X >= 20 & X <= 99)
            {
                if (Convert.ToInt32(X / 10) == X / 10)
                {
                    ToWords = ToWords + FixWord[X] + "Lakh ";
                }
                else
                {
                    NmMode = X % 10;
                    ToWords = ToWords + FixWord[X - NmMode];
                    ToWords = ToWords + FixWord[NmMode] + "Lakh ";
                }
            }
            j = j - (X * 100000);
        }
        //---------------------- Thousands---------------------
        //Thousands
        if (j >= 1000 & j <= 99999)
        {
            X = Convert.ToInt32(j / 1000);
            if (X >= 1 & X <= 19)
            {
                ToWords = ToWords + FixWord[X] + "Thousand ";
            }
            if (X >= 20 & X <= 99)
            {
                if (Convert.ToInt32(X / 10) == X / 10)
                {
                    ToWords = ToWords + FixWord[X] + "Thousand ";
                }
                else
                {
                    NmMode = X % 10;
                    ToWords = ToWords + FixWord[X - NmMode];
                    ToWords = ToWords + FixWord[NmMode] + "Thousand ";
                }
            }
            j = j - (X * 1000);
        }
        //---------------------- Hundreds---------------------
        //Hundreds
        if (j >= 100 & j <= 999)
        {
            X = Convert.ToInt32(j / 100);
            if (X >= 1 & X <= 99)
            {
                ToWords = ToWords + FixWord[X] + "Hundred ";
            }
            j = j - (X * 100);
        }
        //---------------------- 1 To 99 ( Below 100 ) ---------------------
        if (j >= 1 & j <= 99)
        {
            X = j;
            if (j >= 1 & j <= 19)
            {
                ToWords = ToWords + FixWord[X];
            }

            if (X >= 20 & X <= 99)
            {
                if (Convert.ToInt32(X / 10) == X / 10)
                {
                    ToWords = ToWords + FixWord[X];
                }
                else
                {
                    NmMode = X % 10;
                    ToWords = ToWords + FixWord[X - NmMode];
                    ToWords = ToWords + FixWord[NmMode];
                }
            }
            //j = j - (x * 1000)
        }

        return ToWords + "Only";



        //------------------ Paise --------------------
        //j = String.Format(amount, "0.00");
        //j = Microsoft.VisualBasic.Right(j, 2);
        //if (Conversion.Val(Microsoft.VisualBasic.Right(j, 2)) != 0)
        //{
        //    j = Microsoft.VisualBasic.Right(j, 2);
        //    X = j;
        //    if (j >= 1 & j <= 19)
        //    {
        //        ToPaise = ToPaise + FixWord[X];
        //        //& gSub_String
        //    }
        //    if (X >= 20 & X <= 99)
        //    {
        //        if (Convert.ToInt32(X / 10) == X / 10)
        //        {
        //            ToPaise = ToPaise + FixWord[X];
        //            //& gSub_String
        //        }
        //        else
        //        {
        //            NmMode = X % 10;
        //            ToPaise = ToPaise + FixWord[X - NmMode];
        //            ToPaise = ToPaise + FixWord[NmMode];
        //            //& gSub_String
        //        }
        //    }
        //}
        //if (string.IsNullOrEmpty(ToPaise))
        //{
        //    AmountInWord = ToWords + " Only";
        //}
        //else if (string.IsNullOrEmpty(ToWords))
        //{
        //    AmountInWord = ToPaise + " Only";
        //}
        //else if (string.IsNullOrEmpty(ToPaise) & string.IsNullOrEmpty(ToWords))
        //{
        //    AmountInWord = "";
        //}
        //else
        //{
        //    //AmountInWord = gCurr_Symbol & " " & ToWords & "and " & ToPaise & " Only"
        //    AmountInWord = ToWords + "and " + ToPaise + " Only";
        //}
    }

  


  
}

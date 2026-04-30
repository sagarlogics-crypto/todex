using System;

/// <summary>
/// Summary description for aiw
/// </summary>
public class aiw
{
	public aiw()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public string amountinword(string amount)
    {
        string word = "Rupees ";

        string[] strArr = amount.Split('.');
        for (int i = 0; i <= strArr.Length - 1; i++)
        {
            if (strArr[i].Length >= 8)
                word = word + crore(Convert.ToInt32(strArr[i]));
            else if (strArr[i].Length >= 6)
                word = word + lakh(Convert.ToInt32(strArr[i]));
            else if (strArr[i].Length >= 4)
                word = word + thousand(Convert.ToInt32(strArr[i]));
            else if (strArr[i].Length >= 3)
                word = word + hunderd(Convert.ToInt32(strArr[i]));
            else
                if (i == 0)
                    word = word + tenth(Convert.ToInt32(strArr[i]));
                else
                    if (strArr[i].Length == 1)
                        word = word + tenth(Convert.ToInt32(strArr[i]) * 10);
                    else
                        word = word + tenth(Convert.ToInt32(strArr[i]));

            if (strArr.Length > 1)
            {
                if (Convert.ToInt32(strArr[1]) > 0)
                {
                    if (i == 0)
                        word = word + "and ";
                    else if (i == 1)
                        word = word + "Paise";
                }
            }
        }

        return word + " Only";
    }

    private string crore(int cr)
    {
        int croreDiv = cr / 10000000;
        int croreRem = cr % 10000000;

        string word = calc(croreDiv) + " Crore ";
        word = word + lakh(croreRem);
        return word;
    }

    private string lakh(int la)
    {
        int lakhDiv = la / 100000;
        int lakhRem = la % 100000;

        string word = calc(lakhDiv) + " Lakh ";
        word = word + thousand(lakhRem);
        return word;
    }

    private string thousand(int ts)
    {
        int thousandDiv = ts / 1000;
        int thousandRem = ts % 1000;

        string word = calc(thousandDiv) + " Thousand ";
        word = word + hunderd(thousandRem);
        return word;
    }

    private string hunderd(int h)
    {
        int hunderdDiv = h / 100;
        int hundredRem = h % 100;

        string word = calc(hunderdDiv) + " Hundred ";
        word = word + tenth(hundredRem);
        return word;
    }

    private string tenth(int t)
    {
        string word = "";
        if ((t <= 20) || ((t > 20) && (t % 10 == 0) && (t <= 90)))
        {
            word = inWord(t);
        }
        else
        {
            int tenthDiv = (t / 10) * 10;
            int tenthRem = t % 10;

            word = inWord(tenthDiv) + inWord(tenthRem);
        }
        return word;
    }

    private string calc(int amt)
    {
        string word = "";
        if ((amt <= 20) || ((amt > 20) && (amt % 10 == 0) && (amt <= 90)))
        {
            word = inWord(amt);
        }
        else
        {
            int len = amt.ToString().Length;

            if (len >= 8)
                word = word + crore(amt);
            else if (len >= 6)
                word = word + lakh(amt);
            else if (len >= 4)
                word = word + thousand(amt);
            else if (len >= 3)
                word = word + hunderd(amt);
            else
                word = word + tenth(amt);
        }
        return word;
    }

    private string inWord(int number)
    {
        string word = "";

        if (number == 1)
            word = "One";
        else if (number == 2)
            word = "Two";
        else if (number == 3)
            word = "Three";
        else if (number == 4)
            word = "Four";
        else if (number == 5)
            word = "Five";
        else if (number == 6)
            word = "Six";
        else if (number == 7)
            word = "Seven";
        else if (number == 8)
            word = "Eight";
        else if (number == 9)
            word = "Nine";
        else if (number == 10)
            word = "Ten";
        else if (number == 11)
            word = "Eleven";
        else if (number == 12)
            word = "Twelve";
        else if (number == 13)
            word = "Thirteen";
        else if (number == 14)
            word = "Forteen";
        else if (number == 15)
            word = "Fifteen";
        else if (number == 16)
            word = "Sixteen";
        else if (number == 17)
            word = "Seventeen";
        else if (number == 18)
            word = "Eighteen";
        else if (number == 19)
            word = "Nineteen";
        else if (number == 20)
            word = "Twenty";
        else if (number == 30)
            word = "Thirty";
        else if (number == 40)
            word = "Forty";
        else if (number == 50)
            word = "Fifty";
        else if (number == 60)
            word = "Sixty";
        else if (number == 70)
            word = "Seventy";
        else if (number == 80)
            word = "Eighty";
        else if (number == 90)
            word = "Ninety";

        return word + " ";
    }
}

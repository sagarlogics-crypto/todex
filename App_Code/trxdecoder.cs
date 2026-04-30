using Nethereum.RPC.Eth.DTOs;
using System;
using System.Globalization;
using System.Linq;
using System.Numerics;

//public static class Erc20Decoder
//{
//    public static DecodedTxResult DecodeErc20Tx(Nethereum.RPC.Eth.DTOs.Transaction tx, int decimals)
//    {
//        if (tx == null) throw new ArgumentNullException(nameof(tx));
//        if (string.IsNullOrWhiteSpace(tx.Input) || tx.Input.Length < 10)
//            throw new Exception("Invalid input data.");

//        string input = tx.Input.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? tx.Input.Substring(2) : tx.Input;
//        string methodId = "0x" + input.Substring(0, 8);

//        const string transfer = "0xa9059cbb";      // transfer(address,uint256)
//        const string approve = "0x095ea7b3";       // approve(address,uint256)
//        const string transferFrom = "0x23b872dd";  // transferFrom(address,address,uint256)

//        string methodName;
//        int expectedParams;
//        if (string.Equals(methodId, transfer, StringComparison.OrdinalIgnoreCase)) { methodName = "transfer"; expectedParams = 2; }
//        else if (string.Equals(methodId, approve, StringComparison.OrdinalIgnoreCase)) { methodName = "approve"; expectedParams = 2; }
//        else if (string.Equals(methodId, transferFrom, StringComparison.OrdinalIgnoreCase)) { methodName = "transferFrom"; expectedParams = 3; }
//        else throw new Exception("Unsupported method ID: " + methodId);

//        string paramData = input.Substring(8);
//        if (paramData.Length < expectedParams * 64)
//            throw new Exception("Not enough data to decode parameters.");

//        // helper to read 32-byte word
//        string Word(int index) => paramData.Substring(index * 64, 64);

//        string toAddress;
//        BigInteger rawAmount;

//        if (methodName == "transfer" || methodName == "approve")
//        {
//            toAddress = "0x" + Word(0).Substring(24, 40);
//            rawAmount = ParseUint256(Word(1));
//        }
//        else // transferFrom(from,to,amount)
//        {
//            toAddress = "0x" + Word(1).Substring(24, 40);
//            rawAmount = ParseUint256(Word(2));
//        }

//        var divisor = BigInteger.Pow(new BigInteger(10), decimals);

//        // safer: keep exact raw + also decimal if fits
//        decimal amountDec;
//        try { amountDec = (decimal)rawAmount / (decimal)divisor; }
//        catch { amountDec = 0m; } // fallback if overflow

//        return new DecodedTxResult
//        {
//            Status = true,
//            Method = methodName,
//            From = tx.From,
//            Contract = tx.To, // token contract called
//            To = toAddress,
//            AmountRaw = rawAmount.ToString(),
//            Amount = amountDec
//        };
//    }

//    private static BigInteger ParseUint256(string hex64)
//    {
//        // hex64 is 64 hex chars (32 bytes), big-endian unsigned
//        var bytes = Enumerable.Range(0, hex64.Length / 2)
//            .Select(i => byte.Parse(hex64.Substring(i * 2, 2), NumberStyles.HexNumber))
//            .ToArray();

//        // BigInteger expects little-endian; add 0 byte to force unsigned
//        Array.Reverse(bytes);
//        var unsigned = bytes.Concat(new byte[] { 0 }).ToArray();
//        return new BigInteger(unsigned);
//    }
//}


public class DecodedTxResult
{
    public bool Status { get; set; }
    public string Method { get; set; }
    public string From { get; set; }
    public string Contract { get; set; }
    public string To { get; set; }
    public string AmountRaw { get; set; }
    public decimal Amount { get; set; }
}

public class BuyTokenRequest
{
    public string UID { get; set; }
    public string RAddress { get; set; }
    public string RecAddress { get; set; }
    public decimal amountusd { get; set; }
    public decimal CrypToAmt { get; set; }
    public string txn { get; set; }
    public decimal amountlist { get; set; }
    public decimal LivePrice { get; set; }
    public string name { get; set; }
}

public static class Erc20Decoder
{
    //var tx = await web3.Eth.Transactions.GetTransactionByHash
    //                                .SendRequestAsync<Nethereum.RPC.Eth.DTOs.Transaction>(txHash);

    public static DecodedTxResult DecodeErc20Tx(Nethereum.RPC.Eth.DTOs.Transaction tx, int decimals)
    {
        if (tx == null) throw new ArgumentNullException("tx");
        if (string.IsNullOrEmpty(tx.Input) || tx.Input.Length < 10)
            throw new Exception("Invalid input data.");

        string input = tx.Input;
        string methodId = input.Substring(0, 10); // 0x + 8 chars
        string methodsTransfer = "0xa9059cbb";
        string methodsApprove = "0x095ea7b3";

        string methodName = null;
        if (string.Equals(methodId, methodsTransfer, StringComparison.OrdinalIgnoreCase))
        {
            methodName = "transfer";
        }
        else if (string.Equals(methodId, methodsApprove, StringComparison.OrdinalIgnoreCase))
        {
            methodName = "approve";
        }
        else
        {
            throw new Exception("Unsupported method ID: " + methodId);
        }

        // Remove methodId (0x + 8 chars) → rest are parameters
        string paramData = input.Substring(10);

        // Each param is 32 bytes = 64 hex chars
        if (paramData.Length < 128)
            throw new Exception("Not enough data to decode parameters.");

        // First 32 bytes => address (right-most 40 hex chars)
        string firstParam = paramData.Substring(0, 64);
        string addressHex = firstParam.Substring(24, 40); // last 40 chars
        string toAddress = "0x" + addressHex;

        // Second 32 bytes => uint256 amount
        string amountHex = paramData.Substring(64, 64);
        BigInteger rawAmount = BigInteger.Parse(amountHex, NumberStyles.AllowHexSpecifier);

        decimal amount = 0m;
        BigInteger divisor = BigInteger.Pow(new BigInteger(10), decimals);
        // Convert BigInteger to decimal (NOTE: may overflow for extremely large values)
        amount = (decimal)rawAmount / (decimal)divisor;

        DecodedTxResult result = new DecodedTxResult();
        result.Status = true;
        result.Method = methodName;
        result.From = tx.From;
        result.Contract = tx.To;
        result.To = toAddress;
        result.AmountRaw = rawAmount.ToString();
        result.Amount = amount;

        return result;
    }
}

using Nethereum.Web3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

public class decodehash
{
    //public async Task<List<return_DecodedTxResult>> decodetrxHash(string trxhash)
    public List<return_DecodedTxResult> decodetrxHash(string trxhash)
    {
        string JSONString = string.Empty;
        List<return_DecodedTxResult> ReturnResult = new List<return_DecodedTxResult>();
        return_DecodedTxResult result = new return_DecodedTxResult();
        try
        {
            // Create Web3 client
            var web3 = new Web3("https://bsc-dataseed.binance.org");

            // Get transaction details
            //Nethereum.RPC.Eth.DTOs.Transaction tx = await web3.Eth.Transactions.GetTransactionByHash.SendRequestAsync(txHash);
            // Get transaction details (sync)
            Nethereum.RPC.Eth.DTOs.Transaction tx = web3.Eth.Transactions
                                 .GetTransactionByHash
                                 .SendRequestAsync(trxhash)
                                 .GetAwaiter()
                                 .GetResult();

            // Decode BEP20/ERC20 transfer
            DecodedTxResult decoded = Erc20Decoder.DecodeErc20Tx(tx, 18); // 18 decimals for USDT BEP20
            result.status = true;
            result.message = "Data Return";
            result.method = decoded.Method;
            result.from = decoded.From;
            result.contract = decoded.Contract;
            result.to = decoded.To;
            result.AmountRaw = decoded.AmountRaw;
            result.Amount = decoded.Amount;
            ReturnResult.Add(result);
        }
        catch (Exception ex)
        {
            result.status = false;
            result.message = "Failed: Exception : "+ex.Message.ToString();
            result.method = "";
            result.from = "";
            result.contract = "";
            result.to = "";
            result.AmountRaw = "";
            result.Amount = 0;
            //result.data = null;
            ReturnResult.Add(result);
        }
        return ReturnResult;
    }
}

public class return_DecodedTxResult
{
    public bool status { get; set; }
    public string message { get; set; }
    public string method { get; set; }
    public string from { get; set; }
    public string contract { get; set; }
    public string to { get; set; }
    public string AmountRaw { get; set; }
    public decimal Amount { get; set; }
}
using System.Text.RegularExpressions;
using SwiftParserApp.Models;

namespace SwiftParserApp.Services
{
    public class SwiftParser : ISwiftParser
    {
        public Transaction ParseMT103(string rawText)
        {
            var transaction = new Transaction();

            var refMatch = Regex.Match(rawText, @":20:(.+)");
            if (refMatch.Success)
            {
                transaction.Reference = refMatch.Groups[1].Value.Trim();
            }

            var amountMatch = Regex.Match(rawText, @":32A:\d{6}([A-Z]{3})([\d,\.]+)");
            if (amountMatch.Success)
            {
                transaction.Currency = amountMatch.Groups[1].Value;
                string amountStr = amountMatch.Groups[2].Value.Replace(',', '.');
                if (decimal.TryParse(amountStr, out decimal amount))
                {
                    transaction.Amount = amount;
                }
            }

            var senderMatch = Regex.Match(rawText, @":50K:([^\r\n]+)([\r\n\s\w\d,\?]+?)(?=\r?\n:[0-9])");
            if (senderMatch.Success)
            {
                transaction.SenderAccount = senderMatch.Groups[1].Value.Trim();
                transaction.SenderNameAndAddress = senderMatch.Groups[2].Value.Trim().Replace("\r\n", " ");
            }

            var receiverMatch = Regex.Match(rawText, @":59:([^\r\n]+)([\r\n\s\w\d,\.]+?)(?=\r?\n:[0-9]|-})");
            if (receiverMatch.Success)
            {
                transaction.ReceiverAccount = receiverMatch.Groups[1].Value.Trim();
                transaction.ReceiverNameAndAddress = receiverMatch.Groups[2].Value.Trim().Replace("\r\n", " ");
            }

            var paymentMatch = Regex.Match(rawText, @":70:([\r\n\s\w\d\-\.\/]+?)(?=\r?\n:[0-9]|-})");
            if (paymentMatch.Success) transaction.PaymentDetails = paymentMatch.Groups[1].Value.Trim().Replace("\r\n", " ");

            var chargeMatch = Regex.Match(rawText, @":71A:([^\r\n\-]+)");
            if (chargeMatch.Success) transaction.ChargeDetails = chargeMatch.Groups[1].Value.Trim();

            return transaction;
        }

        //public Transaction ParseMT103(string rawText)
        //{
        //    var transaction = new Transaction();

        //    var lines = rawText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        //    for (int i = 0; i < lines.Length; i++)
        //    {
        //        string currentLine = lines[i].Trim();

        //        if (currentLine.StartsWith(":20:"))
        //        {
        //            transaction.Reference = currentLine.Substring(4);
        //        }
        //        else if (currentLine.StartsWith(":32A:"))
        //        {
        //            string data = currentLine.Substring(5); 
        //            transaction.Currency = data.Substring(6, 3);

        //            string amountStr = data.Substring(9).Replace(',', '.');
        //            if (decimal.TryParse(amountStr, System.Globalization.CultureInfo.InvariantCulture, out decimal amt))
        //            {
        //                transaction.Amount = amt;
        //            }
        //        }
        //        else if (currentLine.StartsWith(":50K:"))
        //        {
        //            transaction.SenderAccount = currentLine.Substring(5);

        //            var details = new List<string>();
        //            while (i + 1 < lines.Length && !lines[i + 1].Trim().StartsWith(":"))
        //            {
        //                i++;
        //                details.Add(lines[i].Trim());
        //            }
        //            transaction.SenderNameAndAddress = string.Join(" ", details);
        //        }
        //        else if (currentLine.StartsWith(":59:"))
        //        {
        //            transaction.ReceiverAccount = currentLine.Substring(4);

        //            var details = new List<string>();
        //            while (i + 1 < lines.Length && !lines[i + 1].Trim().StartsWith(":") && !lines[i + 1].Trim().StartsWith("-}"))
        //            {
        //                i++;
        //                details.Add(lines[i].Trim());
        //            }
        //            transaction.ReceiverNameAndAddress = string.Join(" ", details);
        //        }
        //        else if (currentLine.StartsWith(":70:"))
        //        {
        //            var details = new List<string> { currentLine.Substring(4) };
        //            while (i + 1 < lines.Length && !lines[i + 1].Trim().StartsWith(":") && !lines[i + 1].Trim().StartsWith("-}"))
        //            {
        //                i++;
        //                details.Add(lines[i].Trim());
        //            }
        //            transaction.PaymentDetails = string.Join(" ", details);
        //        }
        //        else if (currentLine.StartsWith(":71A:"))
        //        {
        //            transaction.ChargeDetails = currentLine.Substring(5);
        //        }
        //    }

        //    return transaction;
        //}
    }
}


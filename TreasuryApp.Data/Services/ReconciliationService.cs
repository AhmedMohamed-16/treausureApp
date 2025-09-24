using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TreasuryApp.Core.Models;

namespace TreasuryApp.Data.Services
{
    /// <summary>
    /// Service for reconciling bank statement rows with transactions using fuzzy matching.
    /// </summary>
    public class ReconciliationService
    {
        public class BankStatementRow
        {
            public DateTime Date { get; set; }
            public decimal Amount { get; set; }
            public string Reference { get; set; }
        }

        public class MatchResult
        {
            public BankStatementRow StatementRow { get; set; }
            public Transaction Transaction { get; set; }
            public double Confidence { get; set; }
            public string MatchType { get; set; }
        }

        /// <summary>
        /// Attempts to match bank statement rows to transactions using fuzzy logic.
        /// </summary>
        public List<MatchResult> Reconcile(IEnumerable<BankStatementRow> statementRows, IEnumerable<Transaction> transactions)
        {
            var results = new List<MatchResult>();
            foreach (var row in statementRows)
            {
                // 1. Exact amount match
                var exact = transactions.Where(t => t.Amount == row.Amount).ToList();
                var best = exact.FirstOrDefault(t => t.Date.Date == row.Date.Date);
                if (best != null)
                {
                    results.Add(new MatchResult { StatementRow = row, Transaction = best, Confidence = 1.0, MatchType = "Exact Amount & Date" });
                    continue;
                }
                // 2. Amount match + date within ±3 days
                best = exact.FirstOrDefault(t => Math.Abs((t.Date - row.Date).TotalDays) <= 3);
                if (best != null)
                {
                    results.Add(new MatchResult { StatementRow = row, Transaction = best, Confidence = 0.8, MatchType = "Amount & Date ±3d" });
                    continue;
                }
                // 3. Fuzzy reference text match
                var normRef = Normalize(row.Reference);
                var fuzzy = transactions
                    .Select(t => new { t, Score = FuzzyScore(normRef, Normalize(t.Description)) })
                    .Where(x => x.Score > 0.7)
                    .OrderByDescending(x => x.Score)
                    .FirstOrDefault();
                if (fuzzy != null)
                {
                    results.Add(new MatchResult { StatementRow = row, Transaction = fuzzy.t, Confidence = fuzzy.Score, MatchType = "Reference Fuzzy" });
                    continue;
                }
                // No match
                results.Add(new MatchResult { StatementRow = row, Transaction = null, Confidence = 0.0, MatchType = "No Match" });
            }
            return results;
        }

        private string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            text = text.ToLowerInvariant();
            text = Regex.Replace(text, "[^a-z0-9]", "");
            return text;
        }

        // Simple fuzzy score: normalized Levenshtein similarity
        private double FuzzyScore(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return 0.0;
            int dist = Levenshtein(a, b);
            int maxLen = Math.Max(a.Length, b.Length);
            return maxLen == 0 ? 1.0 : 1.0 - (double)dist / maxLen;
        }

        // Levenshtein distance
        private int Levenshtein(string a, string b)
        {
            var dp = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) dp[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) dp[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
                for (int j = 1; j <= b.Length; j++)
                    dp[i, j] = Math.Min(
                        Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1),
                        dp[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1)
                    );
            return dp[a.Length, b.Length];
        }
    }
}

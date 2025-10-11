using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DynamicProgrammingApp.Model;

namespace DynamicProgrammingApp.Controller
{
    public class DPController
    {
        public List<Candidate> Candidates { get; private set; } = new List<Candidate>();
        public void LoadData(string filePath)
        {
            var lines = File.ReadAllLines(filePath).Skip(1);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                var c = new Candidate
                {
                    CandidateName = parts[0],
                    Party = parts[1],
                    State = parts[2],
                    Resources = int.Parse(parts[3]),
                    Votes = int.Parse(parts[4])
                };
                Candidates.Add(c);
            }
        }
        public int Knapsack(int maxResources)
        {
            int n = Candidates.Count;
            int[,] dp = new int[n + 1, maxResources + 1];

            for (int i = 1; i <= n; i++)
            {
                for (int w = 1; w <= maxResources; w++)
                {
                    if (Candidates[i - 1].Resources <= w)
                    {
                        dp[i, w] = Math.Max(
                            Candidates[i - 1].Votes + dp[i - 1, w - Candidates[i - 1].Resources],
                            dp[i - 1, w]
                        );
                    }
                    else
                    {
                        dp[i, w] = dp[i - 1, w];
                    }
                }
            }

            return dp[n, maxResources];
        }
        public int LCS(string str1, string str2)
        {
            int m = str1.Length, n = str2.Length;
            int[,] dp = new int[m + 1, n + 1];

            for (int i = 1; i <= m; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if (str1[i - 1] == str2[j - 1])
                        dp[i, j] = dp[i - 1, j - 1] + 1;
                    else
                        dp[i, j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
                }
            }

            return dp[m, n];
        }
    }
}

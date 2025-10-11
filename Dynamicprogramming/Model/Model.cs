using System;

namespace DynamicProgrammingApp.Model
{
    public class Candidate
    {
        public string CandidateName { get; set; }
        public string Party { get; set; }
        public string State { get; set; }
        public int Resources { get; set; }
        public int Votes { get; set; }
    }
}
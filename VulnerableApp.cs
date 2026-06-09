using System;
using System.Collections.Generic;

namespace SentinelTestSonar
{
    // Code smell: Long method (>20 lines)
    public class VulnerableApp
    {
        public void ProcessData(string input)
        {
            // Duplicate code pattern
            var data = ParseInput(input);
            if (data != null)
            {
                Console.WriteLine("Processing...");
            }
            
            // Unused variable
            var unused = "not used anywhere";
            
            // Magic number without explanation
            if (data.Count > 42)
            {
                Console.WriteLine("Data is large");
            }
            
            // Nested ternary (complexity issue)
            var result = data.Count > 0 ? data[0].ToString() : "empty";
            
            // Security hotspot: SQL injection risk
            string query = $"SELECT * FROM users WHERE id = {input}";
            ExecuteQuery(query);
        }
        
        // Duplicate method logic
        public void ProcessDataAgain(string input)
        {
            var data = ParseInput(input);
            if (data != null)
            {
                Console.WriteLine("Processing...");
            }
            var unused = "not used anywhere";
        }
        
        private List<string> ParseInput(string input)
        {
            return new List<string> { input };
        }
        
        private void ExecuteQuery(string query)
        {
            // Security issue: No parameterized queries
            Console.WriteLine($"Executing: {query}");
        }
    }
}

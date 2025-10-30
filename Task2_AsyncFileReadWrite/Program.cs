using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_AsyncFileReadWrite
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Relative paths from project root
            string projectRoot = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;
            string inputPath = Path.Combine(projectRoot, "Files", "input.txt");
            string outputPath = Path.Combine(projectRoot, "Files", "output.txt");

            try
            {
                // Read asynchronously
                string content;
                using (var reader = new StreamReader(inputPath, Encoding.UTF8))
                {
                    content = await reader.ReadToEndAsync();
                }

                // Process content
                string processed = content.ToUpperInvariant();

                // Write asynchronously
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    await writer.WriteAsync(processed);
                }

                Console.WriteLine("File processed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}

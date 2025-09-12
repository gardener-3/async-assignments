using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;



//Async File Processor
//Goal: Create a program that reads large text files asynchronously and counts word frequency.
//Requirements:
//Use StreamReader.ReadLineAsync() to process the file line by line.
//Process multiple files concurrently.
//Ensure thread-safety when updating the shared dictionary of word counts.
//Bonus: Print top 10 most frequent words across all files.



namespace async_file_processor
{
    internal class FileProcessor
    {
        private static Regex WordSplitRegex = new(@"\W+", RegexOptions.Compiled);
        public static async Task<IEnumerable<KeyValuePair<string, int>>> GetWordCount(string directoryPath, bool selectTop10=false)
        {
            var wordCount = new ConcurrentDictionary<string, int>();
            var files = Directory.EnumerateFiles(directoryPath).ToList();
            var fileTasks = files.ConvertAll(file=>GetTextInfoTask(file,wordCount));            
            await Task.WhenAll(fileTasks);
            return selectTop10 ? wordCount.OrderByDescending(x => x.Value).Take(10).ToList(): wordCount.OrderByDescending(x => x.Value).ToList();
        }

        private async static Task GetTextInfoTask(string filePath, ConcurrentDictionary<string, int> wordCount)
        {
            using var streamReader = new StreamReader(filePath);
            while (!streamReader.EndOfStream)
            {
                var line = await streamReader.ReadLineAsync();
                if (line == null) { return; }
                var words = WordSplitRegex.Split(line).Where(s => s != String.Empty).ToArray<string>();
                foreach (var word in words)
                {
                    wordCount.AddOrUpdate(word.ToLowerInvariant(), 1,(_,count)=>++count);
                }
            }
        }
    }
}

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
        
        public static async Task<ConcurrentDictionary<string, int>> GetWordCount(string directoryPath)
        {
            var wordCount = new ConcurrentDictionary<string, int>();
            var files = Directory.EnumerateFiles(directoryPath).ToList();
            var fileTasks = files.ConvertAll(file=>GetTextInfoTask(file,wordCount));
            // iterate thru files
            // for each file
            // read lines get words and insert in dictionary , if present increment count 
            // return dictionary
            // 
            await Task.WhenAll(fileTasks);
            return wordCount;
        }

        private async static Task GetTextInfoTask(string filePath, ConcurrentDictionary<string, int> wordCount)
        {
            using var streamReader = new StreamReader(filePath);
            while (!streamReader.EndOfStream)
            {
                var line = await streamReader.ReadLineAsync();
                if (line == null) { return; }
                var words = Regex.Split(line, @"\W+").Where(s => s != String.Empty).ToArray<string>();
                foreach (var word in words)
                {
                    wordCount.AddOrUpdate(word, 1, UpdateValueFactory);
                }
            }
        }

        private static int UpdateValueFactory(string _, int count)
        {
            return ++count;
        }
    }
}

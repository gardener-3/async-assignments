using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Humanizer;

//Goal: Implement a small app that downloads the HTML content of multiple URLs in parallel.
//Input: A list of 10 URLs.
//Requirements:
//Fetch them asynchronously using HttpClient.
//Use Task.WhenAll to run all requests in parallel.
//Report total elapsed time and size of each page.
//Bonus: Add a cancellation token that cancels all requests if one fails.


namespace web_scraper
{
    internal class Scraper
    {

        private static readonly HttpClient client = new HttpClient();
        
        public static async ValueTask<Tuple<string,string>> Scrape(List<string> urls)
        {
            long totalContentLength = 0;
            Stopwatch sw = Stopwatch.StartNew();
            var tasks = urls.ConvertAll(client.GetAsync);
            var results = await Task.WhenAll(tasks);
            sw.Stop();

            foreach (var item in results)
            {
                totalContentLength += item.Content.Headers.ContentLength.GetValueOrDefault(0);
            }
            return Tuple.Create(sw.Elapsed.Humanize(), totalContentLength.Bytes().ToFullWords());

        }       

    }
}

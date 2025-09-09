namespace web_scraper
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var listOfUrls = new List<string>()
            {
                "https://www.scrapethissite.com/pages/simple/",
                "https://www.scrapethissite.com/pages/forms/",
                "https://www.scrapethissite.com/pages/ajax-javascript/",
                "https://www.scrapethissite.com/pages/frames/",
                "https://www.scrapethissite.com/pages/advanced/"
            };

            var result = await Scraper.Scrape(listOfUrls);

            Console.WriteLine("it took {0} and the size was {1}",result.Item1,result.Item2);
        }
    }
}

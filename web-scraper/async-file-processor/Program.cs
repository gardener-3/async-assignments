namespace async_file_processor
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // gets the top 10 
            var result = await FileProcessor.GetWordCount("D:\\sex-pear\\shakespeare-dataset\\text",true);
        }
    }
}

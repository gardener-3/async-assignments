namespace async_file_processor
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var result = await FileProcessor.GetWordCount("D:\\sex-pear\\shakespeare-dataset\\text");
        }
    }
}

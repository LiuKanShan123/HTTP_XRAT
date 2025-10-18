using System;
using System.Threading.Tasks;
using XRat.Client;

namespace client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            Console.WriteLine("Starting XRat Client V2...");
            
            var client = new XRatClient();
            await client.StartAsync();
            
            Console.WriteLine("XRat Client V2 stopped");
        }
    }
}

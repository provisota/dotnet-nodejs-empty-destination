using System;
using System.Text.Json;

namespace Test
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var response = new Models.OrderResponse
            {
                Id = 1,
                Item = "Sample Item",
                Quantity = 10
            };

            string json = JsonSerializer.Serialize(response);
            Console.WriteLine(json);
        }
    }
}

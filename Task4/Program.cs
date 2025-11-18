// See https://aka.ms/new-console-template for more information

using Task4;

var cache = new LRUCache(500);

while (true)
{
    Console.WriteLine("Enter command: put/get/print/exit");
    string command = Console.ReadLine()?.ToLower();

    if (command == "exit") break;

    if (command == "put")
    {
        Console.Write("Enter key: ");
        string key = Console.ReadLine();

        Console.Write("Enter value: ");
        string value = Console.ReadLine();

        Console.Write("Enter TTL in seconds: ");
        int ttl = int.Parse(Console.ReadLine());

        cache.Put(key, value, ttl);
        Console.WriteLine($"Added {key} = {value}, TTL = {ttl} seconds\n");
    }
    else if (command == "get")
    {
        Console.Write("Enter key: ");
        string key = Console.ReadLine();

        string val = cache.Get(key);
        if (val == null) Console.WriteLine("Key not found or expired.\n");
        else Console.WriteLine($"Value: {val}\n");
    }
    else if (command == "print")
    {
        cache.PrintCache();
    }
    else
    {
        Console.WriteLine("Unknown command.\n");
    }
}

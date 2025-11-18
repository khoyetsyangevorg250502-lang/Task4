using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Task4
{
   
    public class LRUCache
    {
        private int capacity;
        private Dictionary<string, CacheItem> cache = new Dictionary<string, CacheItem>();
        private LinkedList<string> usageOrder = new LinkedList<string>();

        public LRUCache(int capacity)
        {
            this.capacity = capacity;

            // Load from DB at startup
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            foreach (var item in db.CacheItems.ToList())
            {
                if (item.Expiration > DateTime.Now)
                {
                    cache[item.Key] = item;
                    usageOrder.AddLast(item.Key);
                }
            }
        }

        public string Get(string key)
        {
            if (!cache.ContainsKey(key)) return null;

            var item = cache[key];
            if (DateTime.Now > item.Expiration)
            {
                Remove(key);
                return null;
            }

            usageOrder.Remove(key);
            usageOrder.AddFirst(key);

            return item.Value;
        }

        public void Put(string key, string value, int ttlSeconds)
        {
            var expiration = DateTime.Now.AddSeconds(ttlSeconds);

            using var db = new AppDbContext();

            if (cache.ContainsKey(key))
            {
                cache[key].Value = value;
                cache[key].Expiration = expiration;

                usageOrder.Remove(key);
                usageOrder.AddFirst(key);

                var dbItem = db.CacheItems.FirstOrDefault(x => x.Key == key);
                if (dbItem != null)
                {
                    dbItem.Value = value;
                    dbItem.Expiration = expiration;
                    db.SaveChanges();
                }
            }
            else
            {
                if (cache.Count >= capacity)
                {
                    string lruKey = usageOrder.Last.Value;
                    Remove(lruKey);
                }

                var newItem = new CacheItem { Key = key, Value = value, Expiration = expiration };
                cache[key] = newItem;
                usageOrder.AddFirst(key);

                db.CacheItems.Add(newItem);
                db.SaveChanges();
            }
        }

        private void Remove(string key)
        {
            cache.Remove(key);
            usageOrder.Remove(key);

            using var db = new AppDbContext();
            var dbItem = db.CacheItems.FirstOrDefault(x => x.Key == key);
            if (dbItem != null)
            {
                db.CacheItems.Remove(dbItem);
                db.SaveChanges();
            }
        }

        public void PrintCache()
        {
            Console.WriteLine("Cache state:");
            foreach (var k in usageOrder)
            {
                var item = cache[k];
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}, Expires at: {item.Expiration:T}");
            }
            Console.WriteLine();
        }
    }

}


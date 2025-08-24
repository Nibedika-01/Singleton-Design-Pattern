using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonDesignPattern
{
    class UploadService
    {
        private UploadService() { }

        private static UploadService _instance;
        private static readonly object _lock = new object();

        public static UploadService Instance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new UploadService();
                    }
                }
            }
            return _instance;
        }
    }

    class Program {
        static void Main(string[] args)
        {
            Thread t1 = new Thread(() =>
            {
                var instance = UploadService.Instance();
                Console.WriteLine("Thread 1 got instance: " + instance.GetHashCode());
            });
            Thread t2 = new Thread(() =>
            {
                var instance = UploadService.Instance();
                Console.WriteLine("Thread 2 got instance: " + instance.GetHashCode());
            });
            
            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();
        }
    }


}

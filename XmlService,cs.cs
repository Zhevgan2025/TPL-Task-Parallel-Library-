using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Parallel_Library
{
    public class XMLService
    {
        private readonly string filePath1 = "books.xml1";
        private readonly string filePath2 = "books.xml2";
        private readonly string filePath3 = "books.xml3";

        private readonly SemaphoreSlim file1Semaphore = new SemaphoreSlim(1, 1);
        private readonly SemaphoreSlim file2Semaphore = new SemaphoreSlim(1, 1);
        private readonly SemaphoreSlim file3Semaphore = new SemaphoreSlim(1, 1);

        private readonly object consoleLock = new object();


        private SemaphoreSlim GetSemaphore(string filePath)
        {
            if (filePath == filePath1)
            {
                return file1Semaphore;
            }

            if (filePath == filePath2)
            {
                return file2Semaphore;
            }

            return file3Semaphore;
        }

        public void SerializeInTwoTasks(List<Book> allBooks)
        {

            if (allBooks.Count < 20)
            {
                Console.WriteLine("Error: need at least 20 books.");
                return;
            }

            List<Book> firstTen = allBooks.GetRange(0, 10);
            List<Book> secondTen = allBooks.GetRange(10, 10);

            Task Task1 = Task.Run(() => SerializeToFile(firstTen, filePath1));
            Task Task2 = Task.Run(() => SerializeToFile(secondTen, filePath2));

            Task.WaitAll(Task1, Task2);

            Console.WriteLine("Recording in two files finished");
        }


        public void SerializeToFile(List<Book> books, string filePath)
        {
            SemaphoreSlim semaphore = GetSemaphore(filePath);

            semaphore.Wait();

            try
            {
                XmlSerializer serializator = new XmlSerializer(typeof(List<Book>));

                using (FileStream bk = new FileStream(filePath, FileMode.Create))
                {
                    serializator.Serialize(bk, books);
                }

                Console.WriteLine($"Data recorded in {filePath} finished");
            }
            finally
            {
                semaphore.Release();
            }
        }

        public List<Book> DeserializeFromFile(string filePath)
        {
            SemaphoreSlim semaphore = GetSemaphore(filePath);

            semaphore.Wait();

            try
            {
                XmlSerializer serializator = new XmlSerializer(typeof(List<Book>));

                using (FileStream bk = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    List<Book>? result = serializator.Deserialize(bk) as List<Book>;
                    return result ?? new List<Book>();
                }
            }
            finally
            {
                semaphore.Release();
            }
        }

        public void ReadTwoFilesAndWriteThird()
        {
            List<Book>? booksFromFile1 = null;
            List<Book>? booksFromFile2 = null;

            Task task1 = Task.Run(() =>
            {
                booksFromFile1 = DeserializeFromFile(filePath1);
                Console.WriteLine("File 1 was read");
            });

            Task task2 = Task.Run(() =>
            {
                booksFromFile2 = DeserializeFromFile(filePath2);
                Console.WriteLine("File 2 was read");
            });

            Task.WaitAll(task1, task2);

            List<Book> allBooks = new List<Book>();

            if (booksFromFile1 != null)
            {
                allBooks.AddRange(booksFromFile1);
            }

            if (booksFromFile2 != null)
            {
                allBooks.AddRange(booksFromFile2);
            }

            SerializeToFile(allBooks, filePath3);

            


            Console.WriteLine("File 3 was created");
        }

        public async Task ReadThirdFileAndPrintAsync()
        {
            List<Book> books = await Task.Run(() => DeserializeFromFile(filePath3));

            Console.WriteLine("File 3 was read asynchronously");
            
            List<Task> printTasks = new List<Task>();

            foreach (Book book in books)
            {
                Task printTask = Task.Run(() =>
                {
                    lock (consoleLock)
                    {
                        Console.WriteLine("-");
                        Console.WriteLine($"Name: {book.Name}");
                        Console.WriteLine($"Author: {book.Author}");
                        Console.WriteLine($"Year: {book.Year}");
                        Console.WriteLine($"Genre: {book.Genre}");
                        Console.WriteLine($"Publisher: {book.Publisher}");
                    }

                });

                printTasks.Add(printTask);
            }

            await Task.WhenAll(printTasks);
            Console.WriteLine("All books were printed asynchronously");

        }
    }
}



using System;

namespace Parallel_Library
{

 class Program
    {
        static async Task Main(string[] args)
        {
            XMLService service = new XMLService();

            BooksCollection booksCollection = new BooksCollection();

            List<Book> books = booksCollection.Books;

            service.SerializeInTwoTasks(books);
            service.ReadTwoFilesAndWriteThird();

            List<Book> file1Books = service.DeserializeFromFile("books.xml1");
            List<Book> file2Books = service.DeserializeFromFile("books.xml2");
            List<Book> file3Books = service.DeserializeFromFile("books.xml3");

            Console.WriteLine($"File 1 count: {file1Books.Count}");
            Console.WriteLine($"File 2 count: {file2Books.Count}");
            Console.WriteLine($"File 3 count: {file3Books.Count}");

            await service.ReadThirdFileAndPrintAsync();

            Console.WriteLine("Program finished");


        }
    }



};


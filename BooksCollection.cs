using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parallel_Library
{

    public class BooksCollection
    {
        public List<Book> Books = new List<Book>()
        {
            new Book("The Hobbit", "J.R.R. Tolkien", 1937, "Fantasy", "George Allen & Unwin"),
            new Book("1984", "George Orwell", 1949, "Dystopian", "Secker & Warburg"),
            new Book("Fahrenheit 451", "Ray Bradbury", 1953, "Science Fiction", "Ballantine Books"),
            new Book("The Catcher in the Rye", "J.D. Salinger", 1951, "Realistic Fiction", "Little, Brown and Company"),
            new Book("To Kill a Mockingbird", "Harper Lee", 1960, "Southern Gothic", "J.B. Lippincott & Co."),
            new Book("Brave New World", "Aldous Huxley", 1932, "Dystopian", "Chatto & Windus"),
            new Book("The Great Gatsby", "F. Scott Fitzgerald", 1925, "Novel", "Charles Scribner's Sons"),
            new Book("Moby-Dick", "Herman Melville", 1851, "Adventure", "Harper & Brothers"),
            new Book("Pride and Prejudice", "Jane Austen", 1813, "Romance", "T. Egerton"),
            new Book("Crime and Punishment", "Fyodor Dostoevsky", 1866, "Psychological Fiction", "The Russian Messenger"),
            new Book("The Lord of the Rings", "J.R.R. Tolkien", 1954, "Fantasy", "George Allen & Unwin"),
            new Book("Animal Farm", "George Orwell", 1945, "Political Satire", "Secker & Warburg"),
            new Book("Dune", "Frank Herbert", 1965, "Science Fiction", "Chilton Books"),
            new Book("Dracula", "Bram Stoker", 1897, "Gothic Horror", "Archibald Constable and Company"),
            new Book("Frankenstein", "Mary Shelley", 1818, "Gothic Fiction", "Lackington, Hughes, Harding, Mavor & Jones"),
            new Book("The Picture of Dorian Gray", "Oscar Wilde", 1890, "Philosophical Fiction", "Ward, Lock and Company"),
            new Book("War and Peace", "Leo Tolstoy", 1869, "Historical Novel", "The Russian Messenger"),
            new Book("The Alchemist", "Paulo Coelho", 1988, "Adventure Fiction", "HarperTorch"),
            new Book("The Little Prince", "Antoine de Saint-Exupéry", 1943, "Novella", "Reynal & Hitchcock"),
            new Book("Harry Potter and the Philosopher's Stone", "J.K. Rowling", 1997, "Fantasy", "Bloomsbury")
        };
    }


}

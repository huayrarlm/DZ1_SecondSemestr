using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookStore.Classes
{
    public class Library
    {
        public List<Book> BooksList { get; set; } = new List<Book>();
        public Dictionary<long, Author> AuthorsDictionary { get; set; } = new Dictionary<long, Author>();
        public Dictionary<long, Genre> GenresDictionary { get; set; } = new Dictionary<long, Genre>();

        public void ImportDataFromFileBooks()
        {
            string filePath = @"..\..\Files\Books.txt";
            if (!new FileInfo(filePath).Exists)
            {
                Console.WriteLine($"Файла с данным путем: {filePath}, не существует.");
                return;
            }
            
            string[] stringText = File.ReadAllLines(filePath);
            foreach (string str in stringText)
            {
                string[] temporaryArray = str.Replace('.', ',').Split(new string[] { ", " }, StringSplitOptions.None);

                string nameBook = temporaryArray[1];

                if (!long.TryParse(temporaryArray[0], out long id))
                {
                    Console.WriteLine("Ошибка в парсинге Id");
                    return;
                }
                if (!long.TryParse(temporaryArray[2], out long authorId))
                {
                    Console.WriteLine("Ошибка в парсинге AuthorId");
                    return;
                }
                if (!long.TryParse(temporaryArray[3], out long genresId))
                {
                    Console.WriteLine("Ошибка в парсинге GenresId");
                    return;
                }
                if (!bool.TryParse(temporaryArray[4], out bool discount))
                {
                    Console.WriteLine("Ошибка в парсинге Discount");
                    return;
                }
                BooksList.Add(new Book(id, nameBook, authorId, genresId, discount));
            }
            Console.WriteLine("Успешно. Книги добавлены");
        }
        public void ImportDataFromFileAuthors()
        {
            string filePath = @"..\..\Files\Authors.txt";
            if (!new FileInfo(filePath).Exists)
            {
                Console.WriteLine($"Файла с данным путем: {filePath}, не существует.");
                return;
            }

            string[] stringText = File.ReadAllLines(filePath);
            foreach (string str in stringText)
            {
                string[] temporaryArray = str.Replace('.', ',').Split(new string[] { ", " }, StringSplitOptions.None);

                if (!long.TryParse(temporaryArray[0], out long id))
                {
                    Console.WriteLine("Ошибка в парсинге Id");
                }

                string lastFirstName = temporaryArray[1];

                AuthorsDictionary.Add(id, new Author(id, lastFirstName));
            }
            Console.WriteLine("Успешно. Авторы добавлены");
        }
        public void ImportDataFromFileGenres()
        {
            string filePath = @"..\..\Files\Genres.txt";
            if (!new FileInfo(filePath).Exists)
            {
                Console.WriteLine($"Файла с данным путем: {filePath}, не существует.");
                return;
            }

            string[] stringText = File.ReadAllLines(filePath);
            foreach (string str in stringText)
            {
                string[] temporaryArray = str.Replace('.', ',').Split(new string[] { ", " }, StringSplitOptions.None);

                if (!long.TryParse(temporaryArray[0], out long id))
                {
                    Console.WriteLine("Ошибка в парсинге Id");
                    return;
                }

                string type = temporaryArray[1];

                GenresDictionary.Add(id, new Genre(id, type));
            }
            Console.WriteLine("Успешно. Жанры добавлены");
        }
        public void ImportDataFromFile()
        {
            ImportDataFromFileBooks();
            ImportDataFromFileAuthors();
            ImportDataFromFileGenres();
        }
        
        public void ChangeBookList(long id, string nameBook, string author, string genre, bool discount = false)
        {
            foreach (var book in BooksList)
            {
                if (book.Id == id)
                {
                    if (string.IsNullOrEmpty(nameBook) == false)
                    {
                        book.NameBook = nameBook;
                    }

                    if (string.IsNullOrEmpty(author) == false)
                    {
                        long authorId = 0;
                        if (SearchAuthor(author) != 0)
                        {
                            authorId = SearchAuthor(author);
                        }
                        else
                        {
                            authorId = AuthorsDictionary.Keys.Max() + 1;
                            AuthorsDictionary.Add(authorId, new Author(authorId, author));
                        }
                        book.AuthorId = authorId;
                    }
                    
                    if (string.IsNullOrEmpty(genre) == false)
                    {
                        long genresId = 0;
                        if (SearchGenre(genre) != 0)
                        {
                            genresId = SearchGenre(genre);
                        }
                        else
                        {
                            genresId = GenresDictionary.Keys.Max() + 1;
                            GenresDictionary.Add(genresId, new Genre(genresId, genre));
                        }
                        book.GenresId = genresId;
                    }

                    book.Discount = discount;

                    Console.WriteLine("Успешно. Книга изменена.");
                    return;
                }
            }
            Console.WriteLine("Ошибка. Такой книги не существует.");
            return;
        }

        public void DeleteBookList(long id)
        {
            foreach (var book in BooksList)
            {
                if (book.Id == id)
                {
                    BooksList.Remove(book);
                    Console.WriteLine("Успешно. Книга удалена.");
                    return;
                }
            }
            Console.WriteLine("Ошибка. Такой книги не существует.");
            return;
        }

        public void AddBookList(string nameBook, string author, string genre, bool discount = false)
        {
            long authorId = 0;
            if (SearchAuthor(author) != 0)
            {
                authorId = SearchAuthor(author);
            }
            else
            {
                authorId = AuthorsDictionary.Keys.Max() + 1;
                AuthorsDictionary.Add(authorId, new Author(authorId, author));
            }

            long genresId = 0;
            if (SearchGenre(genre) != 0)
            {
                genresId = SearchGenre(genre);
            }
            else
            {
                genresId = GenresDictionary.Keys.Max() + 1;
                GenresDictionary.Add(genresId, new Genre(genresId, genre));
            }
            var bookNew = new Book(nameBook, authorId, genresId, discount);
            BooksList.Add(bookNew);
            Console.WriteLine($"Успешно. Книга добавлена. Id: {bookNew.Id},  Название: {bookNew.NameBook}, Автор: {author}");
            return;
        }

        public long SearchAuthor(string authorName)
        {
            foreach (var author in AuthorsDictionary)
            {
                if (author.Value.LastFirstName.ToLower() == authorName.ToLower())
                {
                    Console.WriteLine("Автор найден");
                    return author.Key;
                }
            }
            Console.WriteLine("Автор не найден");
            return 0;
        }

        public long SearchGenre(string genreType)
        {
            foreach (var genre in GenresDictionary)
            {
                if (genre.Value.Type.ToLower() == genreType.ToLower())
                {
                    Console.WriteLine("Жанр найден");
                    return genre.Key;
                }
            }
            Console.WriteLine("Жанр не найден");
            return 0;
        }
    }
}

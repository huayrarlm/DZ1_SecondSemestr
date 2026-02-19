using System;

namespace BookStore.Classes
{
    public class Book
    {
        private static long idCount = 1;
        public long Id { get; set; }
        public string NameBook { get; set; }
        public long AuthorId { get; set; }
        public long GenresId { get; set; }
        public bool Discount { get; set; }

        public Book(long id, string nameBook, long authorId, long genresId, bool discount)
        {
            Id = id;
            NameBook = nameBook;
            AuthorId = authorId;
            GenresId = genresId;
            Discount = discount;

            if (id >= idCount)
            {
                idCount = id + 1;
            }
        }

        public Book(string nameBook, long authorId, long genresId, bool discount)
        {
            Id = idCount++;
            NameBook = nameBook;
            AuthorId = authorId;
            GenresId = genresId;
            Discount = discount;
        }
    }
}

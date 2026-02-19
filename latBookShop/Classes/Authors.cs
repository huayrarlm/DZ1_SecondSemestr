using System;

namespace BookStore.Classes
{
    public class Author
    {
        public long Id { get; set; }
        public string LastFirstName { get; set; }

        public Author(long id, string lastFirstName)
        {
            Id = id;
            LastFirstName = lastFirstName;
        }
    }
}

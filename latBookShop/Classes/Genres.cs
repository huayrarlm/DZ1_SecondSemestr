using System;

namespace BookStore.Classes
{
    public class Genre
    {
        public long Id { get; set; }
        public string Type { get; set; }

        public Genre(long id, string type)
        {
            Id = id;
            Type = type;
        }
    }
}

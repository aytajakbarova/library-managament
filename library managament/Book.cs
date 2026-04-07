using System;
using System.Collections.Generic;
using System.Text;

namespace library_managament
{
    public record Book
    {
        public string Title { get; init; }
        public string Author { get; init; }
        public BookCode Code { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}

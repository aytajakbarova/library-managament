using System;
using System.Collections.Generic;
using System.Text;

namespace library_managament
{
    public class LibraryBook:IBorrowable
    {
        public LibraryBook Info { get; set; }
        private bool IsBorrowed = false;
        public LibraryBook(Book book)
        {  Info = book; }
        public void Borrow()
        {
            if (IsBorrowed)
                Console.WriteLine("Already borrowed");
            else
            {
                IsBorrowed=true;
                Console.WriteLine($"{Info.Title} goturuldu.");
            }
        }
        public void Return()
        {
            if (!IsBorrowed)
                Console.WriteLine("not borrowed")
                    else
            {
                IsBorrowed=false;
                Console.WriteLine($"{Info.Title} qaytarildi.");
            }
        }

    }
}

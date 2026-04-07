using library_managament;

var book1 = new Book
{
    Title = "miras",
    Author = "varis",
    Code = new BookCode("A", 1),
    CreatedAt = DateTime.Now,
};
var book2 = new Book
{
    Title = "artxaos",
    Author = "qaraqan",
    Code = new BookCode("A", 2),
    CreatedAt = DateTime.Now,
};
LibraryBook lbook1 = new LibraryBook(book1);
LibraryBook lbook2 = new LibraryBook(book2);
lbook1.Borrow();
lbook1.Return();
lbook2.Borrow();
lbook2.Return();
Console.WriteLine($"yenidirmi? {book1.CreatedAt.IsNew()}");
Console.WriteLine($"yenidirmi? {book2.CreatedAt.IsNew()}");





using Librar;

internal class Program
{
    private static void Main(string[] args)
    {
        Library library = new Library();

        // Add Books
        library.Books.Add(new Book(1, "Clean Code", "Robert C. Martin"));
        library.Books.Add(new Book(2, "Pragmatic Programmer", "Andy Hunt"));

        // Add a Member
        Member member = new Member(1, "Alice");
        library.Members.Add(member);

        // Borrow Clean Code
        Book cleanCode = library.GetBookByTitle("Clean Code");
        Console.WriteLine(member.BorrowBook(cleanCode));  // Success

        // Try to borrow Clean Code again
        Console.WriteLine(member.BorrowBook(cleanCode));  // Not available

        // Return Clean Code
        Console.WriteLine(member.ReturnBook(cleanCode));  // Success
    }
}
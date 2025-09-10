using Grade;

internal class Program
{
    private static void Main(string[] args)
    {
        Gradebook gradebook = new Gradebook();

        Student alice = new Student(1, "Alice");
        alice.Marks.Add("Math", 90);
        alice.Marks.Add("Science", 80);
        //alice.AddMark("Math", 100);

        Student bob = new Student(2, "Bob");
        bob.Marks.Add("Math", 85);
        bob.Marks.Add("Science", 95);

        gradebook.AddStudent(alice);
        gradebook.AddStudent(bob);

        gradebook.PrintRankings();
    }
}
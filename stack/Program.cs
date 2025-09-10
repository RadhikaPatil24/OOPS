internal class Program
{
    private static void Main(string[] args)
    {
        Document doc = new Document();

        doc.AddText("Hello");
        doc.AddText(" World");
        doc.ShowContent();

        doc.Undo();
        doc.ShowContent();

        doc.Redo();
        doc.ShowContent();
    }
}
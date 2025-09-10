// DocumentEditor.cs
using System;
using System.Collections.Generic;

public class Document
{
    private string content;
    private Stack<string> undoStack;
    private Stack<string> redoStack;

    public Document()
    {
        content = string.Empty;
        undoStack = new Stack<string>();
        redoStack = new Stack<string>();
    }

    public void AddText(string text)
    {
        undoStack.Push(content);
        content += text;
        redoStack.Clear();
    }

    public void Undo()
    {
        if (undoStack.Count > 0)
        {
            redoStack.Push(content);
            content = undoStack.Pop();
        }
        else
        {
            Console.WriteLine("Nothing to undo.");
        }
    }

    public void Redo()
    {
        if (redoStack.Count > 0)
        {
            undoStack.Push(content);
            content = redoStack.Pop();
        }
        else
        {
            Console.WriteLine("Nothing to redo.");
        }
    }

    public void ShowContent()
    {
        Console.WriteLine("Current Document: \"" + content + "\"");
    }
}

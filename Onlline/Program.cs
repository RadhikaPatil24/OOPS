using Onlline;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Question> quiz = new List<Question>
        {
            new MCQQuestion("Q1: What is 2 + 2?", new List<string> { "3", "4", "5" }, "4"),
            new TrueFalseQuestion("Q2: Earth is flat?", "False")
        };

        int correct = 0, wrong = 0;

        foreach (var question in quiz)
        {
            question.Ask();
            string userAnswer = Console.ReadLine();

            if (question.CheckAnswer(userAnswer))
            {
                Console.WriteLine("Correct!\n");
                correct++;
            }
            else
            {
                Console.WriteLine($"Wrong! Correct answer: {question.CorrectAnswer}\n");
                wrong++;
            }
        }

        Console.WriteLine($"Correct: {correct}");
        Console.WriteLine($"Wrong: {wrong}");
        Console.WriteLine($"Final Score: {correct}/{quiz.Count}");
    }
}

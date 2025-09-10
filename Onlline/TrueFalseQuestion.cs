using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onlline
{
   
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string text, string correctAnswer)
            : base(text, correctAnswer)
        {
        }

        public override void Ask()
        {
            Console.WriteLine(Text + " (True/False)");
            Console.Write("Your answer: ");
        }

        public override bool CheckAnswer(string userInput)
        {
            return userInput.Equals(CorrectAnswer, StringComparison.OrdinalIgnoreCase);
        }
    }

}

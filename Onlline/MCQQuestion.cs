using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onlline
{
    using System;
    using System.Collections.Generic;

    public class MCQQuestion : Question
    {
        // Field
        private List<string> options;

        // Property
        public List<string> Options
        {
            get { return options; }
            set { options = value; }
        }

        public MCQQuestion(string text, List<string> options, string correctAnswer)
            : base(text, correctAnswer)
        {
            this.options = options;
        }

        public override void Ask()
        {
            Console.WriteLine(Text);
            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {options[i]}");
            }
            Console.Write("Your answer (enter the option number): ");
        }

        public override bool CheckAnswer(string userInput)
        {
            if (int.TryParse(userInput, out int selectedIndex))
            {
                if (selectedIndex >= 1 && selectedIndex <= options.Count)
                {
                    return options[selectedIndex - 1].Equals(CorrectAnswer, StringComparison.OrdinalIgnoreCase);
                }
            }
            return false;
        }
    }

}

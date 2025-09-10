using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onlline
{
    public abstract class Question
    {
        // Fields
        private string text;
        private string correctAnswer;

        // Properties
        public string Text
        {
            get { return text; }
            set { text = value; }
        }

        public string CorrectAnswer
        {
            get { return correctAnswer; }
            set { correctAnswer = value; }
        }

        // Constructor
        public Question(string text, string correctAnswer)
        {
            this.text = text;
            this.correctAnswer = correctAnswer;
        }

        public abstract void Ask();
        public abstract bool CheckAnswer(string userAnswer);
    }


}

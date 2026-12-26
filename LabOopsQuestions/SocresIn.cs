
using System;

namespace LabOopsQuestions
{
    internal class ScoresIn
    {
        // Private array
        int[] _data = new int[3];

        // Indexer with index validation
        public int this[int index]
        {
            get
            {
                if (index >= 0 && index < 3)
                {
                    return _data[index];
                }
                else
                {
                    return -1;
                }
            }

            set
            {
                if (index >= 0 && index < 3)
                {
                    _data[index] = value;
                }
                else
                {
                    Console.WriteLine("Invalid index");
                }
            }
        }

        static void Main(string[] args)
        {
            ScoresIn s = new ScoresIn();

            // Assign values
            s[0] = 80;
            s[1] = 75;
            s[5] = 90;

            // Display values
            Console.WriteLine("Scores[1] = " + s[1]);
            Console.WriteLine("Scores[5] = " + s[5]);
        }
    }
}

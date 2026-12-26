using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions
{
    internal class DisposeDemo1 : IDisposable
    {
        public void Dispose() 
        {
            Console.WriteLine("Dispose called");
        }
    }
}

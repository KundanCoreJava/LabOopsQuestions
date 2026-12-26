using System.Text;

namespace LabOopsQuestions
{
    internal class DisposeDemo12 : IDisposable
    {
        FileStream fs;

        public DisposeDemo12(string filePath)
        {
            fs = new FileStream(filePath,FileMode.Create);
        }

        public void WriteLine(string str)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(str);
            fs.Write(bytes, 0, bytes.Length);
        }
        
        //Implementing the Dispose method by implementing IDispose Interface
        public void Dispose()
        {
            if(fs != null)
            {
                fs.Dispose();
            }
        }
    }
    class TestDisposeDemo12
    {
        static void Main(string[] args)
        {
            DisposeDemo12 d1 = new DisposeDemo12("D:\\Csharp7\\Text1.txt");
            d1.WriteLine("Hello World");
            d1.Dispose();

            using (DisposeDemo12 d2 = new DisposeDemo12("D:\\CSharp7\\Test2.txt"))
            {
                d2.WriteLine("Hello World");
            }
            ;

            //New way of calling “using” from C# 8.0
            {
                using DisposeDemo12 d3 = new DisposeDemo12("D:\\CSharp7\\Test3.txt");
                d3.WriteLine("Hello World");

            }
        }
    }
}

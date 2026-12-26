using LabOopsQuestions.@interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace LabOopsQuestions.@interface
{
    internal interface IMusicPlayer
    {
        void MusicPlayer();
    }


    class SmartPhone : ICamera, IMusicPlayer
    {
        public void MusicPlayer()
        {
            Console.WriteLine("Music is Playing.");
        }

        public void TakePhoto()
        {
            Console.WriteLine("Photo captured.");
        }

        static void Main(string[] args)
        {
            SmartPhone obj = new SmartPhone();
            obj.TakePhoto();
            obj.MusicPlayer();
        }
    }
}

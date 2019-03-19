using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Threading;

namespace TestProject
{
    class ThreadCommon
    {
        public ThreadCommon()
        {
            TestString();
            Thread ChildThread = new Thread(TestString);
            ChildThread.Start();
            Console.Read();
        }
        string MainInfo = "MainThread?";
        int Test = 11;
        private void TestString()
        {
            Console.WriteLine("\r\nMainInfo:" + MainInfo + ",int-" + Test + "|Thread" + Thread.CurrentThread.ManagedThreadId);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Designpattern
{

    abstract class FileProcessor
    {
        public void DoAction()
        {
            Connect();
            Read();
            Process();
             Close();

        }
        public abstract void Connect();
        public abstract void Read();
        public abstract void Process();
        public abstract void Close();
    }
    internal class JsonProcessor:FileProcessor
    {
        public override void  Connect()
        {
            Console.WriteLine("Coonect To Json file");
        }
        public override void Read()
        {
            Console.WriteLine("Read from the  jsonfile");
        }
        public override  void Process()
        {
            Console.WriteLine(" Process Jsonfile");

        }
        public override void Close()
        {
            Console.WriteLine("close json file");
        }
    }

    internal class XMLProcessor : FileProcessor
    {
        public override void Connect()
        {
            Console.WriteLine("Coonect To XML file");
        }
        public override void Read()
        {
            Console.WriteLine("Read from the  XML file");
        }
        public override void Process()
        {
            Console.WriteLine(" Process XML file");

        }
        public override void Close()
        {
            Console.WriteLine("close XML file");
        }
    }
}

using System;

namespace DocumentManagementSystem
{
    class DocumentProgram
    {
        public void OpenDocument()
        {
            Console.WriteLine("Document acildi");
        }

        public virtual void EditDocument()
        {
            Console.WriteLine("Pro ve Expert versiyalarda edit edile biler");
        }

        public virtual void SaveDocument()
        {
            Console.WriteLine("Pro ve Expert versiyalarda save edile biler");
        }
    }

    class ProDocumentProgram : DocumentProgram
    {
        public sealed override void EditDocument()
        {
            Console.WriteLine("Document edit edildi");
        }

        public override void SaveDocument()
        {
            Console.WriteLine("Document .doc formatinda save olundu, pdf formati ucun Expert paketi alin");
        }
    }

    class ExpertDocument : ProDocumentProgram
    {
        public override void SaveDocument()
        {
            Console.WriteLine("Document .pdf formatinda save olundu");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Acar sozunu daxil edin (basic, pro, expert): ");
            string key = Console.ReadLine().Trim().ToLower();

            DocumentProgram docProgram = null;

            switch (key)
            {
                case "basic":
                    docProgram = new DocumentProgram();
                    break;
                case "pro":
                    docProgram = new ProDocumentProgram();
                    break;
                case "expert":
                    docProgram = new ExpertDocument();
                    break;
                default:
                    Console.WriteLine("Yanlis acar soz daxil edilib!");
                    return;
            }

            Console.WriteLine("Netice");
            docProgram.OpenDocument();
            docProgram.EditDocument();
            docProgram.SaveDocument();
        }
    }
}

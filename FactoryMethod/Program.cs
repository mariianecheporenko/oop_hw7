using System;
namespace FactoryMethodExample
{
    //абстрактний клас творця, який має абстрактний метод FactoryMethod, що приймає тип продукта
    public abstract class DocumentCreator
    {
        public abstract Document FactoryMethod(int type);
        public void OpenDocument(int type)
        {
            Document doc = FactoryMethod(type);
            doc.Open();
        }
    }

    public class ConcreteDocumentCreator : DocumentCreator
    {
        public override Document FactoryMethod(int type)
        {
            switch (type)
            {
                //повертає об'єкт A, якщо type==1
                case 1: return new WordDocument();
                //повертає об'єкт B, якщо type==2  
                case 2: return new PdfDocument();
                default: throw new ArgumentException("Invalid type.", "type");
            }
        }
    }

    public abstract class Document
    {
        public abstract void Open();
    } //абстрактний клас продукт

    //конкретні продукти з різною реалізацією
    public class WordDocument : Document 
    {
        public override void Open()
        {
            Console.WriteLine("Відкриття документу Word...");
        }
    }

    public class PdfDocument : Document 
    {
        public override void Open()
        {
            Console.WriteLine("Відкриття документу PDF...");
            // ... тут могла б бути логіка відкриття .pdf файлу
        }
    }

    class MainApp
    {
        static void Main()
        {       //створюємо творця
            DocumentCreator creator = new ConcreteDocumentCreator();
            for (int i = 1; i <= 2; i++)
            {
                //створюємо спочатку продукт з типом 1, потім з типом 2
                // var Document = creator.FactoryMethod(i);
                // Console.WriteLine("Where id = {0}, Created {1} ", i, Document.GetType());
                creator.OpenDocument(i);
            }
            Console.ReadKey();
        }
    }
}


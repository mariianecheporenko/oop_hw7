using System;
using System.Collections;
using System.Text; 
namespace CompositeExample
{
    class MainApp
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string companyName = "АВК";
            Console.WriteLine($"Структура компанії \"{companyName}\"");
            Console.WriteLine(new String('=', 20 + companyName.Length));


            Manager ceo = new Manager("Артем Клімчук", "Генеральний Деректор");

            Manager techLead = new Manager("Дмитро Малєєв", "Технічний Директор");
            Manager designLead = new Manager("Олег Псюк", "Арт-Директор");
            
            ceo.Add(techLead);
            ceo.Add(designLead);

            techLead.Add(new Employee("Тетяна Работяга", "Розробник"));
            techLead.Add(new Employee("Маруся Н", "QA Інженер"));

            designLead.Add(new Employee("Єгор Смарагд", "Дизайнер"));

            ceo.Add(new Employee("Вова Ґанґстер", "Особистий Асистент"));
            

            ceo.Display(1);

            Console.Read();
        }
    }

    
    abstract class EmployeeComponent
    {
        protected string name;
        protected string position; 

        public EmployeeComponent(string name, string position)
        {
            this.name = name;
            this.position = position;
        }

     
        public abstract void Add(EmployeeComponent c);
        public abstract void Remove(EmployeeComponent c);
        public abstract void Display(int depth);
    }


    class Manager : EmployeeComponent
    {
        private ArrayList children = new ArrayList();
        
        public Manager(string name, string position)
            : base(name, position)
        {
        }

        public override void Add(EmployeeComponent component)
        {
            children.Add(component);
        }

        public override void Remove(EmployeeComponent component)
        {
            children.Remove(component);
        }

        public override void Display(int depth)
        {
            Console.WriteLine(new String('-', depth) + $"{name} ({position})");

            foreach (EmployeeComponent component in children)
            {
                component.Display(depth + 2);
            }
        }
    }


    class Employee : EmployeeComponent
    {
        public Employee(string name, string position)
            : base(name, position)
        {
        }

    
        public override void Add(EmployeeComponent c)
        {
            Console.WriteLine("Неможливо додати підлеглого до робітника");
        }

        public override void Remove(EmployeeComponent c)
        {
            Console.WriteLine("Неможливо видалити підлеглого у робітника");
        }

        public override void Display(int depth)
        {
            Console.WriteLine(new String('-', depth) + $"{name} ({position})");
        }
    }
}
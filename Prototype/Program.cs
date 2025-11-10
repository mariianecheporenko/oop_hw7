using System;
using System.Text;

namespace Decorator.Examples
{
        abstract class ChristmasTree
    {
        public abstract string Display();
    }

   
    class BasicChristmasTree : ChristmasTree
    {
        public override string Display()
        {
            return "Проста ялинка";
        }
    }

    
    abstract class TreeDecorator : ChristmasTree
    {
        protected ChristmasTree tree;

      
        public TreeDecorator(ChristmasTree tree)
        {
            this.tree = tree;
        }

        public override string Display()
        {
            return tree.Display();
        }
    }

    class WithOrnaments : TreeDecorator
    {
        private string ornamentStyle;

        public WithOrnaments(ChristmasTree tree, string style = "червоні кулі") : base(tree)
        {
            this.ornamentStyle = style;
        }

        public override string Display()
        {
        
            return base.Display() + " з прикрасами (" + this.ornamentStyle + ")";
        }
    }


    class WithGarlands : TreeDecorator
    {
        public WithGarlands(ChristmasTree tree) : base(tree) { }

        public override string Display()
        {
            
            return base.Display() + ", що прикрашена гірляндами";
        }


        public void Shine()
        {
            Console.WriteLine(" -> Ялинка починає яскраво світитися! *мерехтить*");
        }
    }


    class MainApp
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            ChristmasTree tree = new BasicChristmasTree();
            Console.WriteLine(tree.Display());

            tree = new WithOrnaments(tree, "сині зірки");
            Console.WriteLine(tree.Display());

            tree = new WithGarlands(tree);
            Console.WriteLine(tree.Display());

            if (tree is WithGarlands)
            {
                WithGarlands treeWithGarlands = (WithGarlands)tree;
                treeWithGarlands.Shine();
            }

            Console.WriteLine("----------");

            ChristmasTree fullTree = new WithGarlands(
                                        new WithOrnaments(
                                            new BasicChristmasTree(), "золоті шишки"
                                        )
                                     );

            Console.WriteLine(fullTree.Display());
            ((WithGarlands)fullTree).Shine(); 

            Console.Read();
        }
    }
}
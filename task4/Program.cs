using System;
using System.Collections.Generic;

namespace PrototypePattern
{
    public class Virus : ICloneable
    {
        public double Weight { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public List<Virus> Children { get; set; }

        public Virus(string name, string species, double weight, int age)
        {
            Name = name;
            Species = species;
            Weight = weight;
            Age = age;
            Children = new List<Virus>();
        }

        public object Clone()
        {
            Virus clone = (Virus)this.MemberwiseClone();

            clone.Children = new List<Virus>();

            foreach (var child in this.Children)
            {
                clone.Children.Add((Virus)child.Clone());
            }

            return clone;
        }

        public void PrintHierarchy(string indent = "")
        {
            Console.WriteLine($"{indent}— {Name} ({Species}, {Age} років, {Weight}г)");
            foreach (var child in Children)
            {
                child.PrintHierarchy(indent + "  ");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Virus grandfather = new Virus("Дідусь Ковід", "Corona", 0.5, 2);

            Virus father = new Virus("Тато Омікрон", "Corona", 0.3, 1);
            grandfather.Children.Add(father);

            Virus child1 = new Virus("Син Еріс", "Corona", 0.1, 0);
            Virus child2 = new Virus("Донька Пірола", "Corona", 0.1, 0);
            father.Children.Add(child1);
            father.Children.Add(child2);

            Console.WriteLine("ОРИГІНАЛЬНЕ СІМЕЙСТВО:");
            grandfather.PrintHierarchy();

            Console.WriteLine("\n--- Клонування дідуся (і всього його дерева)... ---");
            Virus grandfatherClone = (Virus)grandfather.Clone();

            grandfatherClone.Name = "Дідусь Ковід (КЛОН)";
            grandfatherClone.Children[0].Name = "Тато Омікрон (КЛОН)";
            grandfatherClone.Children[0].Children[0].Name = "Син Еріс (КЛОН)";

            Console.WriteLine("\nКЛОНОВАНЕ СІМЕЙСТВО (після змін імен):");
            grandfatherClone.PrintHierarchy();

            Console.WriteLine("\nПЕРЕВІРКА ОРИГІНАЛУ (має залишитись без змін):");
            grandfather.PrintHierarchy();

            Console.WriteLine("\nРЕЗУЛЬТАТ: Глибоке копіювання працює, оригінал не змінився.");
        }
    }
}
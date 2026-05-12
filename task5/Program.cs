using System;
using System.Collections.Generic;

namespace BuilderPattern
{
    public class Character
    {
        public string Name { get; set; }
        public string Build { get; set; } 
        public string HairColor { get; set; }
        public string Clothing { get; set; }
        public List<string> Inventory { get; set; } = new List<string>();
        public List<string> Deeds { get; set; } = new List<string>(); 

        public void DisplayInfo()
        {
            Console.WriteLine($"Ім'я: {Name}");
            Console.WriteLine($"Статура: {Build}, Колір волосся: {HairColor}");
            Console.WriteLine($"Одяг: {Clothing}");
            Console.WriteLine($"Інвентар: {string.Join(", ", Inventory)}");
            Console.WriteLine($"Список справ: {string.Join(", ", Deeds)}");
            Console.WriteLine(new string('-', 30));
        }
    }

    public interface ICharacterBuilder
    {
        ICharacterBuilder SetName(string name);
        ICharacterBuilder SetAppearance(string build, string hairColor);
        ICharacterBuilder SetEquipment(string clothing, List<string> items);
        ICharacterBuilder AddDeed(string deed); 
        Character Build();
    }
    public class HeroBuilder : ICharacterBuilder
    {
        private Character _character = new Character();

        public ICharacterBuilder SetName(string name) { _character.Name = name; return this; }
        public ICharacterBuilder SetAppearance(string build, string hairColor)
        {
            _character.Build = build;
            _character.HairColor = hairColor;
            return this;
        }
        public ICharacterBuilder SetEquipment(string clothing, List<string> items)
        {
            _character.Clothing = clothing;
            _character.Inventory.AddRange(items);
            return this;
        }
        public ICharacterBuilder AddDeed(string deed)
        {
            _character.Deeds.Add("Добра справа: " + deed);
            return this;
        }
        public Character Build() => _character;
    }

    public class EnemyBuilder : ICharacterBuilder
    {
        private Character _character = new Character();

        public ICharacterBuilder SetName(string name) { _character.Name = name; return this; }
        public ICharacterBuilder SetAppearance(string build, string hairColor)
        {
            _character.Build = build;
            _character.HairColor = hairColor;
            return this;
        }
        public ICharacterBuilder SetEquipment(string clothing, List<string> items)
        {
            _character.Clothing = clothing;
            _character.Inventory.AddRange(items);
            return this;
        }
        public ICharacterBuilder AddDeed(string deed)
        {
            _character.Deeds.Add("Злодіяння: " + deed);
            return this;
        }
        public Character Build() => _character;
    }

    public class Director
    {
        public Character ConstructDreamHero(ICharacterBuilder builder)
        {
            return builder.SetName("Еліс Світла")
                          .SetAppearance("Спортивна", "Золотаве")
                          .SetEquipment("Срібна броня", new List<string> { "Меч Екскалібур", "Щит віри" })
                          .AddDeed("Врятувала село від дракона")
                          .AddDeed("Зцілила пораненого лісника")
                          .Build();
        }

        public Character ConstructArchEnemy(ICharacterBuilder builder)
        {
            return builder.SetName("Моргорт Темний")
                          .SetAppearance("Худорлява", "Чорне як ніч")
                          .SetEquipment("Чорна мантія", new List<string> { "Посох хаосу", "Кільце тіней" })
                          .AddDeed("Захопив королівство")
                          .AddDeed("Викрав сонце")
                          .Build();
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Director director = new Director();

            HeroBuilder heroBuilder = new HeroBuilder();
            Character myHero = director.ConstructDreamHero(heroBuilder);
            Console.WriteLine("ВАШ ГЕРОЙ:");
            myHero.DisplayInfo();

            EnemyBuilder enemyBuilder = new EnemyBuilder();
            Character myEnemy = director.ConstructArchEnemy(enemyBuilder);
            Console.WriteLine("ВАШ ВОРОГ:");
            myEnemy.DisplayInfo();
        }
    }
}
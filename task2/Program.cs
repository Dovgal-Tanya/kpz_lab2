using System;

namespace TechFactory
{
    public interface ILaptop { string GetInfo(); }
    public interface ISmartphone { string GetInfo(); }

    public class IProneLaptop : ILaptop { public string GetInfo() => "IProne Laptop: Стильний та потужний."; }
    public class IProneSmartphone : ISmartphone { public string GetInfo() => "IProne Smartphone: Найкраща камера."; }

    public class KiaomiLaptop : ILaptop { public string GetInfo() => "Kiaomi Laptop: Топ за свої гроші."; }
    public class KiaomiSmartphone : ISmartphone { public string GetInfo() => "Kiaomi Smartphone: Швидка зарядка."; }

   
    public class BalaxyLaptop : ILaptop { public string GetInfo() => "Balaxy Laptop: Яскравий екран."; }
    public class BalaxySmartphone : ISmartphone { public string GetInfo() => "Balaxy Smartphone: Інноваційний гнучкий екран."; }

    public interface IDeviceFactory
    {
        ILaptop CreateLaptop();
        ISmartphone CreateSmartphone();
    }

    public class IProneFactory : IDeviceFactory
    {
        public ILaptop CreateLaptop() => new IProneLaptop();
        public ISmartphone CreateSmartphone() => new IProneSmartphone();
    }

    public class KiaomiFactory : IDeviceFactory
    {
        public ILaptop CreateLaptop() => new KiaomiLaptop();
        public ISmartphone CreateSmartphone() => new KiaomiSmartphone();
    }

    public class BalaxyFactory : IDeviceFactory
    {
        public ILaptop CreateLaptop() => new BalaxyLaptop();
        public ISmartphone CreateSmartphone() => new BalaxySmartphone();
    }

    class Program
    {
        static void ClientCode(IDeviceFactory factory)
        {
            var laptop = factory.CreateLaptop();
            var smartphone = factory.CreateSmartphone();

            Console.WriteLine(laptop.GetInfo());
            Console.WriteLine(smartphone.GetInfo());
            Console.WriteLine("-------------------------");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Виробництво IProne:");
            ClientCode(new IProneFactory());

            Console.WriteLine("Виробництво Kiaomi:");
            ClientCode(new KiaomiFactory());

            Console.WriteLine("Виробництво Balaxy:");
            ClientCode(new BalaxyFactory());
        }
    }
}
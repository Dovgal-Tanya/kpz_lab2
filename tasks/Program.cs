using System;
using System.Collections.Generic;

namespace SubscriptionSystem
{
    public abstract class Subscription
    {
        public abstract double MonthlyFee { get; }
        public abstract int MinimumPeriod { get; } 
        public abstract List<string> Channels { get; }
    }

    public class DomesticSubscription : Subscription
    {
        public override double MonthlyFee => 150.0;
        public override int MinimumPeriod => 1;
        public override List<string> Channels => new List<string> { "Новини", "Кіно", "Спорт" };
    }

    public class EducationalSubscription : Subscription
    {
        public override double MonthlyFee => 100.0;
        public override int MinimumPeriod => 3;
        public override List<string> Channels => new List<string> { "Discovery", "History", "National Geographic" };
    }

    public class PremiumSubscription : Subscription
    {
        public override double MonthlyFee => 300.0;
        public override int MinimumPeriod => 1;
        public override List<string> Channels => new List<string> { "Всі канали", "4K контент", "Без реклами" };
    }

    public abstract class SubscriptionPurchaser
    {
        public abstract Subscription CreateSubscription();

        public void Purchase()
        {
            var sub = CreateSubscription();
            Console.WriteLine($"Підписку оформлено через {this.GetType().Name}.");
            Console.WriteLine($"Ціна: {sub.MonthlyFee} грн/міс. Мін. термін: {sub.MinimumPeriod} міс.");
            Console.WriteLine($"Доступні канали: {string.Join(", ", sub.Channels)}\n");
        }
    }

    public class WebSite : SubscriptionPurchaser
    {
        public override Subscription CreateSubscription() => new PremiumSubscription(); 
    }

    public class MobileApp : SubscriptionPurchaser
    {
        public override Subscription CreateSubscription() => new DomesticSubscription(); 
    }

    public class ManagerCall : SubscriptionPurchaser
    {
        public override Subscription CreateSubscription() => new EducationalSubscription(); 
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            SubscriptionPurchaser web = new WebSite();
            web.Purchase();

            SubscriptionPurchaser app = new MobileApp();
            app.Purchase();

            SubscriptionPurchaser manager = new ManagerCall();
            manager.Purchase();
        }
    }
}
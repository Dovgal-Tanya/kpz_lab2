using System;
using System.Threading.Tasks;

namespace SingletonPattern
{
    public sealed class Authenticator
    {
        private static Authenticator _instance = null;

        private static readonly object _padlock = new object();

        private Authenticator()
        {
            Console.WriteLine("--- Authenticator ініціалізовано вперше ---");
        }

        public static Authenticator GetInstance()
        {
            if (_instance == null)
            {
                lock (_padlock)
                {
                    if (_instance == null)
                    {
                        _instance = new Authenticator();
                    }
                }
            }
            return _instance;
        }

        public void AuthenticateUser(string username)
        {
            Console.WriteLine($"Користувач {username} успішно пройшов перевірку через Authenticator.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Спроба отримати екземпляр у декількох потоках одночасно...");

            Parallel.Invoke(
                () => {
                    Authenticator auth1 = Authenticator.GetInstance();
                    auth1.AuthenticateUser("Tanya");
                },
                () => {
                    Authenticator auth2 = Authenticator.GetInstance();
                    auth2.AuthenticateUser("Admin");
                },
                () => {
                    Authenticator auth3 = Authenticator.GetInstance();
                    auth3.AuthenticateUser("Guest");
                }
            );

            Authenticator finalAuth1 = Authenticator.GetInstance();
            Authenticator finalAuth2 = Authenticator.GetInstance();

            if (ReferenceEquals(finalAuth1, finalAuth2))
            {
                Console.WriteLine("\nРЕЗУЛЬТАТ: Обидва об'єкти є одним і тим самим екземпляром. Singleton працює!");
            }
        }
    }
}
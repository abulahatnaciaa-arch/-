using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace аммммммм
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] books =
            {
                "ВойнаИМир-Толстой-1869-4,8",
                "ПреступлениеИНаказание-Достоевский-1866-4,7",
                "1984-Оруэлл-1949-4,6",
                "МастерИМарагарита-Булагков-1967-4,9",
                "ВластелинКолец-Толкин-1954-4,8",
                "ГарриПоттер-Роулинг-1997-4,3",
                "ВишневыйСад-Чехов-1904-4,5",
                "НоваяКнига-Автор-2020-4,1"
            };
            Console.WriteLine("===Анализ библиотеки===");

            Console.WriteLine("Книги с рейтингом > 4,5");
            var highRated = books.Where(b => Convert.ToDouble(b.Split('-')[3]) > 4.5);
            foreach (var book in highRated)
            {
                Console.WriteLine($" - {book.Split('-')[0]}");
            }
            Console.WriteLine("Книги после 2015 года");
            var years = books.Where(y => Convert.ToInt32(y.Split('-')[2]) > 2015);
            foreach (var year in years)
            {
                Console.WriteLine($" - {year.Split('-')[0]} {year.Split('-')[2]}");
            }

            Console.WriteLine("топ три книги по рейтингу:");
            var top3 = books.OrderByDescending(b => Convert.ToDouble(b.Split('-')[3])).Take(3);
            foreach (var t in top3)
            {
                Console.WriteLine($" - {t.Split('-')[0]} - {t.Split('-')[3]}");
            }
            Console.WriteLine("Самая старая и самая новая книга:");
            var starWithV = books.Where(b => b.StartsWith("B"));
            foreach(var v in starWithV)
            {
                Console.WriteLine($" - {v}");
            }

            //Самая старая и самая новая книга
            var oldestBook = books.OrderBy(b => Convert.ToInt32(b.Split('-')[2])).First();
            var newstBook = books.OrderByDescending(b => Convert.ToInt32(b.Split('-')[2])).First();
            Console.WriteLine($"Самая старая книга:{oldestBook.Split('-')[0]}{oldestBook.Split('-')[2]};.");
            Console.WriteLine($"Самая новая книга {newstBook.Split('-')[0]} {newstBook.Split('-')[2]}");

            // Cредний рейтинг 
            var average = books.Average(b => Convert.ToDouble(b.Split('-')[3]));
            Console.WriteLine($"{average:F2}");
        }
    }
}

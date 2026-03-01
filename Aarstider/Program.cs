namespace Aarstider
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter a month to see what season it is in:");
            FindSeason();
        }
        public enum Seasons
        {
            Summer,
            Autumn,
            Winter,
            Spring
        }
        static string FindSeason()
        {
            string userInput = Console.ReadLine();
            switch (userInput)
            {
                case "June":
                    Console.WriteLine(Seasons.Summer);
                    break;
                case "July":
                    Console.WriteLine(Seasons.Summer);
                    break;
                case "August":
                    Console.WriteLine(Seasons.Summer);
                    break;
                case "june":
                    Console.WriteLine(Seasons.Summer);
                    break;
                case "july":
                    Console.WriteLine(Seasons.Summer);
                    break;
                case "august":
                    Console.WriteLine(Seasons.Summer);
                    break;
                case "September":
                    Console.WriteLine(Seasons.Autumn);
                    break;
                case "October":
                    Console.WriteLine(Seasons.Autumn);
                    break;
                case "November":
                    Console.WriteLine(Seasons.Autumn);
                    break;
                case "september":
                    Console.WriteLine(Seasons.Autumn);
                    break;
                case "october":
                    Console.WriteLine(Seasons.Autumn);
                    break;
                case "november":
                    Console.WriteLine(Seasons.Autumn);
                    break;
                case "December":
                    Console.WriteLine(Seasons.Winter);
                    break;
                case "January":
                    Console.WriteLine(Seasons.Winter);
                    break;
                case "February":
                    Console.WriteLine(Seasons.Winter);
                    break;
                case "december":
                    Console.WriteLine(Seasons.Winter);
                    break;
                case "january":
                    Console.WriteLine(Seasons.Winter);
                    break;
                case "february":
                    Console.WriteLine(Seasons.Winter);
                    break;
                case "March":
                    Console.WriteLine(Seasons.Spring);
                    break;
                case "April":
                    Console.WriteLine(Seasons.Spring);
                    break;
                case "May":
                    Console.WriteLine(Seasons.Spring);
                    break;
                case "march":
                    Console.WriteLine(Seasons.Spring);
                    break;
                case "april":
                    Console.WriteLine(Seasons.Spring);
                    break;
                case "may":
                    Console.WriteLine(Seasons.Spring);
                    break;
            }
            return "";
        }
    }
}



namespace PROEKT
{
    internal class Program
    {
        static void Main()
        {
            string[] questions = { "Сколько будет 2 плюс 2, умноженное на 2?", "Бревно нужно распилить на 10 частей. Сколько надо сделать распилов?", "На двух руках 10 пальцев. Сколько пальцев на 5 руках?", "Укол делают каждые полчаса. Сколько нужно минут для трех уколов?", "5 свечей горело, 2 потухли. Сколько свечей осталось?" };
            int[] Answers = { 6, 9, 25, 60, 2 };
            for (int i = 0; i < 100; i++)
            {
                int random = new Random().Next(0, questions.Length);
                int random1 = new Random().Next(0, questions.Length);
                string random2 = questions[random];
                questions[random] = questions[random1];
                questions[random1] = random2;

                int random3 = Answers[random];
                Answers[random] = Answers[random1];
                Answers[random1] = random3;
            }

            Console.Write("Введите имя ");
            string name = Console.ReadLine();
            
            int correctAnswersCount = 0;
            for (int i = 0; i < questions.Length; i++)
            {
                Console.WriteLine(questions[i]);
                int userResponse = Proverka();
                if (userResponse == Answers[i])
                {
                    correctAnswersCount++;
                }
            }

            string text = "";
            switch (correctAnswersCount)
            {
                case 0: text = "Идиот."; break;
                case 1: text = "Кретин."; break;
                case 2: text = "Дурак."; break;
                case 3: text = "Нормальный."; break;
                case 4: text = "Талант!"; break;
                case 5: text = "Гений!"; break;
            }

            Console.WriteLine($"{name} Вы {text}");
        }
        static int Proverka()
        {
            while (true)
            {
                Console.Write("введите число ");
                string otv = Console.ReadLine();
                if(int.TryParse(otv,out int number))
                {
                    return number;
                }
                Console.Write("это не число, введите число ");
            }
        }
    }
}

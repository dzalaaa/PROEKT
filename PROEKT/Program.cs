internal class Program
{
    private static void Main(string[] args)
    {
        List<string> questions = ["Сколько будет 2 плюс 2, умноженное на 2?", "Бревно нужно распилить на 10 частей. Сколько надо сделать распилов?", "На двух руках 10 пальцев. Сколько пальцев на 5 руках?", "Укол делают каждые полчаса. Сколько нужно минут для трех уколов?", "5 свечей горело, 2 потухли. Сколько свечей осталось?"];
        List<int> Answers = [6, 9, 25, 60, 2];
        while (true)
        {

            for (int i = 0; i < 100; i++)
            {
                int random = new Random().Next(0, questions.Count);
                int random1 = new Random().Next(0, questions.Count);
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
            for (int i = 0; i < questions.Count; i++)
            {
                Console.WriteLine(questions[i]);
                Console.Write("Введите число ");
                int userResponse = Proverka();
                if (userResponse == Answers[i])
                {
                    correctAnswersCount++;
                }
            }
            string text = Diagnoz(correctAnswersCount, questions.Count);

            Console.WriteLine($"{name} Вы {text}");

            File.AppendAllText("results.txt", name + " " + correctAnswersCount + " " + text + "\n");

            Console.Write("Хотите добавить вопрос? (да/нет) ");
            string OR1 = Console.ReadLine();
            if (OR1 == "да")
            {
                questions = Vopros(questions);
                Answers = Otvet(Answers);
            }
            Console.Write("Хотите удалить вопрос? (да/нет) ");
            string OR2 = Console.ReadLine();
            if (OR2 == "да")
            {
                Delete(questions, Answers);
            }

            Console.WriteLine("Хотите увидеть результаты? (да/нет) ");
            string result = Console.ReadLine();
            if (result == "да")
            {
                GetResults();
            }

            Console.Write("Хотите продолжить? (да/нет) ");
            string OR = Console.ReadLine();
            if (OR == "нет")
            {
                break;
            }

        }
    }
    static string Diagnoz(int correctAnswersCount, int questionsCount)
    {
        string text = "";
        double procent = (double)correctAnswersCount / questionsCount * 100;

        if (procent == 0)
        {
            return "идиот";
        }
        if (procent <= 20)
        {
            return "Кретин.";
        }
        if (procent <= 40)
        {
            return "Дурак.";
        }
        if (procent <= 60)
        {
            return "Нормальный.";
        }
        if (procent <= 80)
        {
            return "Талант!";
        }
        return "Гений!";

    }
    static int Proverka()
    {
        while (true)
        {
            string otv = Console.ReadLine();
            if (int.TryParse(otv, out int number))
            {
                return number;
            }
            Console.Write("это не число, введите число ");
        }
    }
    static List<string> Vopros(List<string> questions)
    {
        Console.Write("Введите вопрос ");
        string question = Console.ReadLine();
        questions.Add(question);
        return questions;
    }
    static List<int> Otvet(List<int> answers)
    {
        Console.Write("Введите ответ ");
        int answer = Proverka();
        answers.Add(answer);
        return answers;
    }
    static void Delete(List<string> questions, List<int> answers)
    {
        for (int i = 0; i < questions.Count; i++)
        {
            Console.WriteLine(i + 1 + " " + questions[i]);
        }
        Console.Write("Введите номер вопроса который хотите удалить ");
        int del1 = Proverka2(questions);
        questions.RemoveAt(del1 - 1);
        answers.RemoveAt(del1 - 1);
    }
    static int Proverka2(List<string> questions)
    {
        while (true)
        {
            string otv = Console.ReadLine();
            if (int.TryParse(otv, out int number))
            {
                if (number > 0 && number <= questions.Count)
                {
                    return number;
                }
                Console.Write("Вы вышли из диапазона, введите число из диапазона ");
            }
            else
            {
                Console.Write("это не число, введите число ");
            }
        }
    }
    static void GetResults()
    {
        Console.WriteLine();
        Console.WriteLine(string.Format("|{0, -10}|{1, -25}|{2, -10}|", "Имя", "Число верных ответов", "Диагноз"));
        Console.WriteLine("-------------------------------------------------");
        string[] result = File.ReadAllLines("results.txt");
        foreach (string line in result)
        {
            string[] parts = line.Split();
            Console.WriteLine(string.Format("|{0, -10}|{1, -25}|{2, -10}|", parts[0], parts[1], parts[2]));
            Console.WriteLine("-------------------------------------------------");
        }
    }
}
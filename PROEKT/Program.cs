internal class Program
{
    private static void Main(string[] args)
    {
        if (File.Exists("questions.txt") == false)
        {
            List<string> startQuestions =
            [
                "Укол делается раз в 30 минут, сколько времени надо на 3 укола?60",
                    "На 2 руках 10 пальцев, сколько пальцев на 5 руках?25",
                    "Горело 5 свечей, 2 потухли, сколько осталось?2",
                    "2 + 2 * 2?6",
                    "Сколько распилов нужно сделать, чтобы распилить бревно на 10 частей?9"
            ];
            foreach (string question in startQuestions)
            {
                File.AppendAllText("questions.txt", question + "\n");
            }
        }
        while (true)
        {
            List<string> questions = File.ReadAllLines("questions.txt").Where(line => !string.IsNullOrWhiteSpace(line)).ToList();

            for (int i = 0; i < 100; i++)
            {
                int firstQuestion = new Random().Next(questions.Count);
                int secondQuestion = new Random().Next(questions.Count);
                string question = questions[firstQuestion];
                questions[firstQuestion] = questions[secondQuestion];
                questions[secondQuestion] = question;
            }

            Console.Write("Введите имя ");
            string name = Console.ReadLine();

            int correctAnswersCount = 0;
            for (int i = 0; i < questions.Count; i++)
            {
                string question = questions[i].Split('?')[0] + "?";
                int answer = Convert.ToInt32(questions[i].Split('?')[1]);
                Console.WriteLine(question);
                Console.Write("Введите число ");
                int userResponse = Proverka();
                if (userResponse == answer)
                {
                    correctAnswersCount++;
                }
            }
            string text = Diagnoz(correctAnswersCount, questions.Count);

            Console.WriteLine($"{name} Вы {text}");

            File.AppendAllText("results.txt", name + " " + correctAnswersCount + " " + text + "\n");

            Console.Write("Хотите добавить вопрос? (да/нет) ");
            string input1 = ReadYesNo();
            if (input1 == "да")
            {
                questions = AddQuestion();
            }

            Console.Write("Хотите удалить вопрос? (да/нет) ");
            string input2 = ReadYesNo();
            if (input2 == "да")
            {
                Delete(questions);
            }

            Console.WriteLine("Хотите увидеть результаты? (да/нет) ");
            string result = ReadYesNo();
            if (result == "да")
            {
                GetResults();
            }

            Console.Write("Хотите продолжить? (да/нет) ");
            string OR = ReadYesNo();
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
    static List<string> AddQuestion()
    {
        Console.WriteLine("Введите вопрос ");
        string question = Console.ReadLine().Trim().TrimEnd('?');
        Console.WriteLine("Введите ответ ");
        int answer = Proverka();
        File.AppendAllText("questions.txt", question + "?" + answer + "\n");
        List<string> questions = File.ReadAllLines("questions.txt").Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
        return questions;
    }
    static void Delete(List<string> questions)
    {
        for (int i = 0; i < questions.Count; i++)
        {
            Console.WriteLine(i + 1 + " " + questions[i]);
        }
        if (questions.Count > 1)
        {
            Console.Write("Введите номер вопроса который хотите удалить ");
            int del1 = Proverka2(questions);
            questions.RemoveAt(del1 - 1);
            File.WriteAllLines("questions.txt", questions);
            return;
        }
        else
        {
            Console.Write("В тесте должен остаться хотя бы один вопрос!");
            Console.WriteLine();
            return;
        }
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
    static string ReadYesNo()
    {
        while (true)
        {
            string input = Console.ReadLine().Trim();
            if (input == "да" || input == "ДА" || input == "Да" || input == "дА")
            {
                return "да";
            }
            if (input == "нет" || input == "Нет" || input == "НЕТ" || input == "нЕт" || input == "неТ" || input == "НЕт" || input == "нЕТ" || input == "НеТ")
            {
                return "нет";
            }
            Console.Write("Введите да или нет! ");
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
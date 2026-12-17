//int[] arr = { 1, 2, 2, 3, 4, 5, 5, 6 };

//int even = 0, odd = 0, unique = 0;

//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i] % 2 == 0) even++;
//    else odd++;

//    int count = 0;
//    for (int j = 0; j < arr.Length; j++)
//        if (arr[i] == arr[j]) count++;

//    if (count == 1) unique++;
//}

//Console.WriteLine($"Парных: {even}, Непарных: {odd}, Уникальных: {unique}");




//int[] arr = { 1, 5, 8, 3, 10, 2, 7 };

//Console.Write("Введите число: ");
//int limit = int.Parse(Console.ReadLine()!);

//int count = 0;
//foreach (int x in arr)
//{
//    if (x < limit) count++;
//}

//Console.WriteLine($"Количество значений меньше {limit}: {count}");



//int[] arr = { 7, 6, 5, 3, 4, 7, 6, 5, 8, 7, 6, 5 };

//Console.Write("Введите 3 числа через пробел: ");
//string[] input = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//int a = int.Parse(input[0]);
//int b = int.Parse(input[1]);
//int c = int.Parse(input[2]);

//int count = 0;
//for (int i = 0; i <= arr.Length - 3; i++)
//{
//    if (arr[i] == a && arr[i + 1] == b && arr[i + 2] == c)
//        count++;
//}

//Console.WriteLine($"Количество повторений последовательности: {count}");







//int[] a = { 1, 2, 3, 4, 2, 5 };
//int[] b = { 3, 4, 5, 6, 4, 7 };

//List<int> temp = new List<int>();

//foreach (int x in a)
//{
//    if (Array.IndexOf(b, x) != -1 && !temp.Contains(x))
//        temp.Add(x);
//}

//int[] result = temp.ToArray();
//Console.WriteLine(string.Join(" ", result));







//int[,] arr =
//{
//    { 5, 12, 3 },
//    { 9, 1, 14 },
//    { 7, 8, 2 }
//};

//int min = arr[0, 0];
//int max = arr[0, 0];

//for (int i = 0; i < arr.GetLength(0); i++)
//{
//    for (int j = 0; j < arr.GetLength(1); j++)
//    {
//        if (arr[i, j] < min) min = arr[i, j];
//        if (arr[i, j] > max) max = arr[i, j];
//    }
//}

//Console.WriteLine($"Минимум: {min}, Максимум: {max}");






//Console.Write("Введите предложение: ");
//string text = Console.ReadLine()!;

//string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//Console.WriteLine($"Количество слов: {words.Length}");






//Console.Write("Введите предложение: ");
//string text = Console.ReadLine()!;

//string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//for (int i = 0; i < words.Length; i++)
//{
//    char[] chars = words[i].ToCharArray();
//    Array.Reverse(chars);
//    words[i] = new string(chars);
//}

//Console.WriteLine(string.Join(" ", words));







//Console.Write("Введите предложение: ");
//string text = Console.ReadLine()!;

//string vowels = "aeiouyAEIOUYаеєиіїоуюяАЕЄИІЇОУЮЯёыэЁЫЭ";
//int count = 0;

//foreach (char c in text)
//{
//    if (vowels.Contains(c))
//        count++;
//}

//Console.WriteLine($"Количество гласных: {count}");




//Console.Write("Введите строку: ");
//string text = Console.ReadLine()!;

//Console.Write("Подстрока для поиска: ");
//string sub = Console.ReadLine()!;

//int count = 0;
//int index = 0;

//if (sub.Length > 0)
//{
//    while ((index = text.IndexOf(sub, index)) != -1)
//    {
//        count++;
//        index += sub.Length;
//    }
//}

//Console.WriteLine($"Результат поиска: {count}");





//if (args.Length == 0)
//{
//    Console.WriteLine("Передайте строку через аргументы командной строки.");
//    return;
//}

//Permute("", args[0]);

//void Permute(string prefix, string rest)
//{
//    if (rest.Length == 0)
//    {
//        Console.WriteLine(prefix);
//        return;
//    }

//    for (int i = 0; i < rest.Length; i++)
//    {
//        Permute(prefix + rest[i], rest.Remove(i, 1));
//    }
//}






//if (args.Length == 0)
//{
//    Console.WriteLine("Передайте текст через аргументы командной строки.");
//    return;
//}

//string text = string.Join(" ", args);
//Dictionary<char, int> freq = new Dictionary<char, int>();

//foreach (char c in text)
//{
//    if (c == ' ') continue;

//    if (freq.ContainsKey(c)) freq[c]++;
//    else freq[c] = 1;
//}

//foreach (var item in freq)
//{
//    Console.WriteLine($"{item.Key}: {item.Value}");
//}





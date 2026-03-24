// Task-1
// var numbers = new List<int>(){1, 2, 3, 2, 5, 2};
// var index = numbers.LastIndexOf(2);
// Console.WriteLine($"**Ожидаемый результат:**");
// Console.WriteLine($"{index}");//худи индексша
// Console.WriteLine(numbers[5]);-иш ракама хдша меёба

// Task-2
// var numbersA = new List<int>() { 1, 2, 3, 4, 5 };
// var numbersB = new List<int>() { 2, 3, 5 };
// var poxozhie = numbersB.All(x=> numbersA.Contains(x));
// Console.WriteLine(poxozhie);

// Task-3
// var letters = new List<string>() { "A", "B", "C", "D" };
// letters.Reverse();
// Console.WriteLine(string.Join(", ", letters));


// Task4-Variyanti1

// var clearList = new List<int>() { 1, 2, 3 };
// if (clearList.Count != 0)
// {
//     Console.WriteLine("false");
// }
// clearList.Clear();
// if(clearList.Count == 0)
// {
//     Console.WriteLine("true");
// }

// Task4-Variyanti2
// var clearList = new List<int>(){1,2,3};
// clearList.Count();
// Console.WriteLine("До очистки: " + (clearList.Count == 0));
// clearList.Clear();
// clearList.Count();
// Console.WriteLine("После очистки: " + (clearList.Count == 0));


// Task-5
// var values = new List<int>() { 10, 20, 30, 40, 50 };
// for (int i = 1; i <= 3; i++)
// {
//     Console.Write(values[i] + ", ");
// }


// Task-6

// var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };
// mixedNumbers.Sort();
// Console.WriteLine(string.Join(", ", mixedNumbers));
// mixedNumbers.Reverse();
// Console.WriteLine(string.Join(", ", mixedNumbers));


// Task-7

// var clearList = new List<int>() { 1, 2, 3 };
// if (clearList.Count != 0)
// {
//     Console.WriteLine($"До очистки: {clearList.Count}");
// }
// clearList.Clear();
// Console.WriteLine($"После очистки: {clearList.Count}");


// Task-8

// var minMaxList = new List<int>() { 12, 3, 45, 7, 19 };
// Console.WriteLine($"Минимум: {minMaxList.Min()}");
// Console.WriteLine($"Максимум: {minMaxList.Max()}");


// Task-9

// var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };
// conditionList.RemoveAll(x=> x % 2 == 0);
// Console.WriteLine("[" + string.Join(", ", conditionList) + "]");


// Task10

// var shuffleList = new List<int>() { 1, 2, 3, 4, 5 };
// Random random = new Random();
// for (int i = 0; i <= 5; i++)
// {
//     int randomnumber = random.Next(1, 5);
//     shuffleList.Add(randomnumber);
// }
// foreach(var number in shuffleList)
// {
//     Console.Write(number + " ");
// }

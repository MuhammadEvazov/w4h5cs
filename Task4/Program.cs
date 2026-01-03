

using Task4;

System.Console.Write("Enter a value: ");
int num = int.Parse(Console.ReadLine());

var number = new Counter(num);

number.Increase();
number.Increase(25);

number.Decrease();
number.Decrease(10);

Console.WriteLine(number.value);
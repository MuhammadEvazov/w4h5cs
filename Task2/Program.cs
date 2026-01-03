
int cnt = 0;
List<string> words = new List<string>();
while (true)
{ 
    Console.Write("Enter new word: ");
    var word = Console.ReadLine();
    
    if (word == "end")
    {
        break;
    }
    words.Add(word!);
    cnt++;
    
}

foreach (var word in words)
{
    Console.WriteLine(word);
}
Console.WriteLine($"Count = {cnt}");

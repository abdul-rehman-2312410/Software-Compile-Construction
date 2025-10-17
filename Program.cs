Console.WriteLine("Enter a paragraph:");
string s1 = Console.ReadLine();
string substring1 = s1.Substring(0, 10);
string substring2 = s1.Substring(1, 10);
Console.WriteLine($"The first 10 characters are: {substring1}");
Console.WriteLine($"The first 10 characters are: {substring2}");

char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
foreach (char vowel in vowels)
{
    if (s1.IndexOf(vowel) == -1)
        continue;
    if (s1.LastIndexOf(vowel) == -1)
        continue;
    Console.WriteLine($"First Index of {vowel} in s1 = {s1.IndexOf(vowel)}");
    Console.WriteLine($"Last Index of {vowel} in s1 = {s1.LastIndexOf(vowel)}");
}


Console.WriteLine($"S1 in lower case: {s1.ToLower()}");
Console.WriteLine($"S1 in UPPER CASE: {s1.ToUpper()}");

string[] tokenString = s1.Split(' ', ',');
foreach (string token in tokenString)
{
    Console.WriteLine(token);
}
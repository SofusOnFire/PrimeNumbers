// See https://aka.ms/new-console-template for more information

var primeNumbers = new List<int>();

primeNumbers.Add(2);
primeNumbers.Add(3);

for (int i = 4; i <= 100; i++)
{
    bool isPrime = true;

    for (int j = 0; j < primeNumbers.Count; j++)
    {
        if (i % primeNumbers[j] == 0)
        {
            isPrime = false;
            break;
        }
    }

    if (isPrime)
    {
        primeNumbers.Add(i);
    }
}

foreach (var number in primeNumbers)
{
    Console.WriteLine(number);
}
string CalcularMedia(double nota1, double nota2, double nota3)
{
    return $"Média: {(nota1 + nota2 + nota3) / 3}";
}

string r = CalcularMedia(1, 2, 3);

Console.WriteLine($"{r}");




Console.Write("Введите количество дней: ");
double x = Convert.ToDouble(Console.ReadLine());

double u;
u = x / 7;
double e = Math.Round(u, 0);

Console.WriteLine($"Количество полных недель равно: {e}");
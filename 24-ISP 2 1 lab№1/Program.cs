//Lab 1
Console.Write("Введите x: ");
double x = double.Parse(Console.ReadLine());
Console.WriteLine($"R={(Math.Pow(Math.Sin(x*x +4), 3) + 4.3)/(Math.Pow(Math.Sin(x), 3))}");

//Lab 2
Console.Write("Введите сторону квадрата: ");
double S_x = double.Parse(Console.ReadLine());
double S_k1 = x * x;
double S_o = 1 / 4 * Math.PI * (x * x);
double S_k2 = (x * x) / 2;
Console.WriteLine($"Площадь вписанного квадрата в окружность равна:{S_k2}, площадь вписанного квадрата меньше в 2 раза");

//Lab 3
Console.Write("Введите номер квартиры: ");
double num = double.Parse(Console.ReadLine());
Console.WriteLine($"Номер подъезда:{ Math.Round((num - 1) / 55)}");
double ent = (num - 1) % 55;
Console.WriteLine($"Номер этажа:{Math.Round((ent - 1)/7)}");
Console.WriteLine($"Квартира является {Math.Round((ent - 1) % 7)} по счету на этаже");

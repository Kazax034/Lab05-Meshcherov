
Console.Write("Введите температуру: ");
int temperature = Convert.ToInt32(Console.ReadLine());

string result = temperature switch
{
    < 0 => "Мороз",
    >= 0 and <= 14 => "Прохладно",
    >= 15 and <= 24 => "Комфортно",
    >= 25 and <= 34 => "Жарко",
    >= 35 => "Очень жарко"
};
Console.WriteLine(result);




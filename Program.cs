
Console.Write("Введите роль (admin, teacher, user): ");
string role = Console.ReadLine()!.Trim().ToLower();

Console.Write("Аккаунт подтверждён? (да/нет): ");
string answer = Console.ReadLine()!.Trim().ToLower();

bool isConfirmed = answer == "да";

string result = role switch
{
    "admin" => "Полный доступ",

    "teacher" when !isConfirmed =>
        "Требуется подтверждение",

    "teacher" => "Доступ преподавателя",

    "user" => "Ограниченный доступ",

    _ => "Доступ запрещён"
};

Console.WriteLine(result);


Console.Write("Введите количество баллов: ");
int score = Convert.ToInt32(Console.ReadLine());

string result = score switch
{
    >= 0 and <= 39 => "Неудовлетворительно",
    >= 40 and <= 59 => "Удовлетворительно",
    >= 60 and <= 79 => "Хорошо",
    >= 80 and <= 100 => "Отлично",
    _ => "Ошибка"
};

Console.WriteLine(result);



class Program
{
    // 1) Логин студента из ФИО латиницей:
    //    - фамилия (первое слово) маленькими буквами, только латинские буквы a–z: дефис, апостроф и т. п. убрать;
    //    - от фамилии оставить не больше 10 букв;
    //    - затем точка и первая буква имени (второе слово), тоже маленькая.
    // Пример: "Akhmetova Aigerim Bolatkyzy" → "akhmetova.a", "Shcherbakov Fyodor Pavlovich" → "shcherbako.f"
    static string Login(string latinName)
    {
      string[] parts = latinName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    string surname = parts[0].ToLower();
    string name = parts[1].ToLower();

    string cleanSurname = "";

    foreach (char c in surname)
    {
        if (c >= 'a' && c <= 'z')
        {
            cleanSurname += c;
        }
    }

    if (cleanSurname.Length > 10)
    {
        cleanSurname = cleanSurname.Substring(0, 10);
    }

    string cleanName = "";

    foreach (char c in name)
    {
        if (c >= 'a' && c <= 'z')
        {
            cleanName += c;
        }
    }

    return cleanSurname + "." + cleanName[0];
    }

    // 2) Логины для всей группы, в том же порядке, что и names.
    //    Если такой же логин уже встречался выше по списку, добавьте к нему номер:
    //    второй такой логин получает 2, третий — 3 и т. д.
    // Пример: "Kim Anna", "Kim Aleksei", "Li Yan", "Kim Arina" → "kim.a", "kim.a2", "li.y", "kim.a3"
    static string[] UniqueLogins(string[] names)
    {
      string[] result = new string[names.Length];

    Dictionary<string, int> counts = new Dictionary<string, int>();

    for (int i = 0; i < names.Length; i++)
    {
        string login = Login(names[i]);

        if (counts.ContainsKey(login))
        {
            counts[login]++;
            result[i] = login + counts[login];
        }
        else
        {
            counts[login] = 1;
            result[i] = login;
        }
    }
        return result;
    }

    // 3) Проверка пароля. Верните причину по ПЕРВОМУ нарушенному правилу, в таком порядке:
    //    - короче 8 символов           → "короче 8 символов"
    //    - есть пробел                 → "есть пробел"
    //    - нет цифры                   → "нет цифры"
    //    - нет заглавной буквы A–Z     → "нет заглавной буквы"
    //    - нет строчной буквы a–z      → "нет строчной буквы"
    //    - содержит часть логина до точки, без учёта регистра → "содержит логин"
    //    Все правила выполнены → "надёжный".
    //    Буквы считаются только латинские: русская "П" — не заглавная буква A–Z.
    // Пример: CheckPassword("kim.a", "Kim12345a") → "содержит логин"
    static string CheckPassword(string login, string password)
    {
       
    if (password.Length < 8)
        return "короче 8 символов";

    if (password.Any(char.IsWhiteSpace))
        return "есть пробел";

        bool hasDigit = false;
    bool hasUpper = false;
    bool hasLower = false;

    foreach (char c in password)
    {
        if (c >= '0' && c <= '9')
            hasDigit = true;

        if (c >= 'A' && c <= 'Z')
            hasUpper = true;

        if (c >= 'a' && c <= 'z')
            hasLower = true;
    }

    if (!hasDigit)
        return "нет цифры";

    if (!hasUpper)
        return "нет заглавной буквы";

    if (!hasLower)
        return "нет строчной буквы";

    int dot = login.IndexOf('.');
    string surname = dot >= 0 ? login.Substring(0, dot) : login;

    if (password.Contains(surname, StringComparison.OrdinalIgnoreCase))
        return "содержит логин";

    return "надёжный";
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Запуск со своим ФИО латиницей: dotnet run -- "Familiya Imya"
        if (args.Length > 0)
        {
            string mine = string.Join(" ", args);
            Console.WriteLine($"{mine} → {Login(mine)}");
            return;
        }

        Check("Login(\"Akhmetova Aigerim Bolatkyzy\")", Login("Akhmetova Aigerim Bolatkyzy"), "akhmetova.a");
        Check("Login(\"Kim Anna Sergeevna\")", Login("Kim Anna Sergeevna"), "kim.a");
        Check("Login(\"Shcherbakov Fyodor Pavlovich\")", Login("Shcherbakov Fyodor Pavlovich"), "shcherbako.f");
        Check("Login(\"Petrova-Sidorova Mariya Ivanovna\")", Login("Petrova-Sidorova Mariya Ivanovna"), "petrovasid.m");
        Check("Login(\"O'Neil Kate\")", Login("O'Neil Kate"), "oneil.k");

        Check("UniqueLogins(Kim Anna, Kim Aleksei, Li Yan, Kim Arina)",
            string.Join(", ", UniqueLogins(new[] { "Kim Anna", "Kim Aleksei", "Li Yan", "Kim Arina" })),
            "kim.a, kim.a2, li.y, kim.a3");
        Check("UniqueLogins(Aliev Murat, Aliev Miras)",
            string.Join(", ", UniqueLogins(new[] { "Aliev Murat", "Aliev Miras" })),
            "aliev.m, aliev.m2");
        Check("UniqueLogins(Li Yan)", string.Join(", ", UniqueLogins(new[] { "Li Yan" })), "li.y");

        Check("CheckPassword(kim.a, \"Ab1\")", CheckPassword("kim.a", "Ab1"), "короче 8 символов");
        Check("CheckPassword(kim.a, \"Abc 12345\")", CheckPassword("kim.a", "Abc 12345"), "есть пробел");
        Check("CheckPassword(kim.a, \"Abcdefgh\")", CheckPassword("kim.a", "Abcdefgh"), "нет цифры");
        Check("CheckPassword(kim.a, \"abcdefg1\")", CheckPassword("kim.a", "abcdefg1"), "нет заглавной буквы");
        Check("CheckPassword(kim.a, \"ПАРОЛЬ12a\")", CheckPassword("kim.a", "ПАРОЛЬ12a"), "нет заглавной буквы");
        Check("CheckPassword(kim.a, \"ABCDEFG1\")", CheckPassword("kim.a", "ABCDEFG1"), "нет строчной буквы");
        Check("CheckPassword(kim.a, \"Kim12345a\")", CheckPassword("kim.a", "Kim12345a"), "содержит логин");
        Check("CheckPassword(kim.a, \"Zxcv1234\")", CheckPassword("kim.a", "Zxcv1234"), "надёжный");
        Check("CheckPassword(aliev.m2, \"Ali3vRocks\")", CheckPassword("aliev.m2", "Ali3vRocks"), "надёжный");

        Console.WriteLine();
        Console.WriteLine($"Логины группы {OurGroup.Name}:");
        string[] logins = UniqueLogins(OurGroup.Latin);
        for (int i = 0; i < OurGroup.Latin.Length; i++)
        {
            string login = i < logins.Length ? logins[i] : "?";
            Console.WriteLine($"{i + 1}. {OurGroup.Latin[i]} → {login}");
        }
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}

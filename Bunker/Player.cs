using System.Collections.Generic;

namespace Bunker
{
    public class Player
    {
        public string Name { get; set; }
        public string Profession { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string Health { get; set; }
        public string Phobia { get; set; }
        public string Hobby { get; set; }
        public string Luggage { get; set; }
        public string Knowledge { get; set; }
        public bool IsInBunker { get; set; }
        public int VotesAgainst { get; set; }
    }

    public static class GameData
    {
        public static List<string> Names = new List<string>
        {
            "Игрок", "Игрок", "Игрок", "Игрок", "Игрок", "Игрок", "Игрок", "Игрок",
        };
        public static List<string> Professions = new List<string>
        {
            "Врач", "Инженер", "Учитель", "Пожарный", "Программист",
            "Строитель", "Фермер", "Ученый", "Повар", "Солдат"
        };

        public static List<string> Genders = new List<string> { "Мужской", "Женский" };

        public static List<string> HealthConditions = new List<string>
        {
            "Частично здоров", "Идеальное здоровье", "ВИЧ", "Авитаминоз", "Алкоголизм", "Аллергия на животных",
            "Анорексия", "Астма", "Бессонница", "Биполярное расстройство", "Болезнь Альцгеймера",
            "Ветрянка", "Гайморит", "Гастрит", "Гемофилия", "Гепатит B", "Глаукома", "Глухонемота",
            "Дальтонизм", "Депрессия", "Диарея", "Заикание", "Кариес", "Косоглазие", "Межпозвоночная грыжа",
            "Мигрень", "Мочекаменная болезнь", "Наркомания", "Недержание мочи", "Ожирение", "Остеохондроз",
            "Отсутствие ноги", "Отсутствие руки", "Паранойя", "Плоскостопие", "Пневмония", "Простуда",
            "Псориаз", "Птичий грипп", "Рак крови", "Рак лёгкого", "Сахарный диабет второго типа",
            "Сахарный диабет первого типа", "Синдром Туретта", "Слепота", "Туберкулёз", "Умственная отсталость",
            "Цинга", "Шизофрения", "Эпилепсия", "Язва желудка", "Гипертония"
        };

        public static List<string> Phobias = new List<string>
        {
            "Арахнофобия", "Клаустрофобия", "Акрофобия", "Агорафобия",
            "Никтофобия", "Аэрофобия", "Нет фобий"
        };

        public static List<string> Hobbies = new List<string>
        {
            "Чтение", "Спорт", "Музыка", "Рисование", "Программирование",
            "Садоводство", "Кулинария", "Путешествия", "Фотография"
        };

        public static List<string> LuggageItems = new List<string>
        {
            "Аптечка", "Фонарик", "Книга", "Инструменты", "Еда",
            "Вода", "Одежда", "Документы", "Радио", "Будильник",
            "Коробка спичек", "Консервы", "Ноутбук", "Одноразовые маски"
        };

        public static List<string> Knowledge = new List<string>
        {
            "Медицина", "Инженерия", "Выживание", "Строительство",
            "Сельское хозяйство", "Электроника", "Психология", "Кулинария"
        };
    }

    public static class Catastrophes
    {
        public static List<Catastrophe> All = new List<Catastrophe>
        {
            new Catastrophe
            {
                Name = "Зомби-Вирус",
                Description = "Прогрессирующая во времени и пространстве распространения инфекционного заболевания среди людей способное стать источником чрезвычайной ситуации. Люди теперь зомби. Малая часть зомби ходит по земле которая неизбежно погибнет.",
                Population = "8,5 млн человек",
                Duration = "30 месяцев",
                Area = "210 м²",
                AdditionalInfo = "В бункере помимо продовольствия и спальных мест на время нахождения, есть библиотека, бункером управляет искусственный интеллект и в бункере имеется выход в естественный грот с подземной рекой по ней можно попасть куда-угодно (можно делать вылазки)",
                Inventory = new List<string>
                {
                    "Набор Инсулина на 5 лет на двух человек (диабетикам)",
                    "Автономная медиатека с порно",
                    "Запас пива на полгода"
                }
            },
            new Catastrophe
            {
                Name = "Ядерная война",
                Description = "Несколько противоборствующих сторон одновременно запустили друг на друга залп ядерных боеголовок после взрывов погибло большое количество людей и разразились огромные пожары всю планету окутала ядерная пыль закрывшая солнечный свет и приведшая к долгой ядерной зиме наблюдаются проблемы с почтой, водой и растительностью на поверхности нужна химическая обработка.",
                Population = "10 млн человек",
                Duration = "48 месяцев",
                Area = "300 м²",
                AdditionalInfo = "Разрушения на поверхности: требуется восстановление городов и инфраструктур.\nДоп информация: Комната отдыха (музыка/кино).\nВ бункере обитают полчища крыс",
                Inventory = new List<string>
                {
                    "Книги по очистке воды",
                    "Керосиновые лампы",
                    "Запас топлива",
                    "Шахматы",
                    "Аптечка для душевнобольных (литий и другие препараты) на 3 года",
                    "Набор столярных инструментов"
                }
            }
        };

        public static Catastrophe GetRandomCatastrophe(System.Random random)
        {
            return All[random.Next(All.Count)];
        }
    }

    public class Catastrophe
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Population { get; set; }
        public string Duration { get; set; }
        public string Area { get; set; }
        public string AdditionalInfo { get; set; }
        public List<string> Inventory { get; set; }
    }
}
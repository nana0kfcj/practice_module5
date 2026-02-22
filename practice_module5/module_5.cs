
//builder строитель
namespace
 public interface IReportBuilder
{
    void SetHeader(string header);
    void SetFooter(string footer);
    void SetContent(string content);
    void AddSection(string SectionName, string sectionContent)
    return GetReport();
}


public class TextReportBuilder : IReportBuilder
{
    private Report report = new Report();

    public void AddSection(string SectionName, string SectionName)
    {
        report
    }
}



public class ReportDirector
{
    public void ConstructorReport(IReportBuilder builder)
    {
        builder.SetHeader("report header");
        builder.SetFooter("reports footer");
        builder.SetContent("the content of the footer");

        builder.AddSection("instraction");
    }
}

public class Report
{
    public string Header { get; set; }
    public string Footer { get; set; } = "";
    public string Content { get; set; }

    public List<string> Sectinons { get:} = new list<Section>();

    public Report()
    {
        Sectinons = new list<Section>();
    }


    public void Export()

    Console.WriteLine(Header);
    Console.WriteLine(Footer);
    Console.WriteLine(Content);
    foreach (string section in Sectinons)
    {
        Console.WriteLine(section);
    }

    public override string ToString()
    {
        return $"{Header}\n {Content}\n{Footer\n{string.Join}}"
    }
}

//prototype
// простые классы снаряжения
public class Weapon : ICloneable
{
    public string Name;
    public int Damage;
    public object Clone() => new Weapon { Name = this.Name, Damage = this.Damage };
}

public class Armor : ICloneable
{
    public string Name;
    public int Defense;
    public object Clone() => new Armor { Name = this.Name, Defense = this.Defense };
}

public class Skill : ICloneable
{
    public string Name;
    public object Clone() => new Skill { Name = this.Name };
}

// главный класс перса
public class Character : ICloneable
{
    public string Name;
    public int Health;
    public Weapon CurrentWeapon;
    public Armor CurrentArmor;
    public List<Skill> Skills = new List<Skill>();

    // нлубокое клонирование
    public object Clone()
    {
        // создаем нового перса и копируем простые поля
        Character clone = new Character();
        clone.Name = this.Name;
        clone.Health = this.Health;

        // Клонируем вложенные объекты (Глубокая копия)
        clone.CurrentWeapon = (Weapon)this.CurrentWeapon.Clone();
        clone.CurrentArmor = (Armor)this.CurrentArmor.Clone();

        foreach (var skill in this.Skills)
        {
            clone.Skills.Add((Skill)skill.Clone());
        }

        return clone;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Персонаж: {Name}, ХП: {Health}, Оружие: {CurrentWeapon.Name} ({CurrentWeapon.Damage} урона)");
    }
}

//singlton одиночка 
// уровни логирования
public enum LogLevel { INFO, WARNING, ERROR }

public class Logger
{
    private static Logger _instance;
    private static readonly object _lock = new object();

    private LogLevel _currentLevel = LogLevel.INFO;
    private string _logFilePath = "log.txt";

    //  приватный конструктор
    private Logger() { }

    // статический метод получения экземпляра 
    public static Logger GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new Logger();
                }
            }
        }
        return _instance;
    }

    public void SetLogLevel(LogLevel level) => _currentLevel = level;

    // простой метод для "загрузки настроек" имитация чтения файла
    public void LoadConfig(string path)
    {
        Console.WriteLine($"[Система] Загрузка настроек из {path}...");
        _currentLevel = LogLevel.INFO; // для примера
        _logFilePath = "app_logs.txt";
    }

    // запись в файл
    public void Log(string message, LogLevel level)
    {
        if (level >= _currentLevel)
        {
            lock (_lock) // Чтобы потоки не писали в файл одновременно
            {
                string logRecord = $"[{DateTime.Now}] [{level}] {message}";
                File.AppendAllText(_logFilePath, logRecord + Environment.NewLine);
                Console.WriteLine("записано в лог: " + logRecord);
            }
        }
    }
}

// класс для чтения
public class LogReader
{
    public void ReadLogs(string path, LogLevel filter)
    {
        if (!File.Exists(path)) return;

        Console.WriteLine($"--- Чтение логов (Фильтр: {filter}) ---");
        string[] lines = File.ReadAllLines(path);
        foreach (var line in lines)
        {
            if (line.Contains($"[{filter}]"))
            {
                Console.WriteLine(line);
            }
        }
    }
}


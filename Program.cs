using System;
using System.Collections.Generic;
using System.Linq;

// интерфейс калибровки
interface ICalibratable
{
    void ApplyOffset(double offset);
}

//  класс измерений
abstract class Measurement : ICalibratable
{
    // идентификатор задается только при создании
    public string SensorId { get; }

    // запрещаем изменение значения извне
    public double Value { get; private set; }

    // время измерения
    public DateTime Time { get; }

    // конструктор базового класса
    protected Measurement(string sensorId, double value)
    {
        SensorId = sensorId;
        Value = value;
        Time = DateTime.Now;
    }

    // свойство единицы измерения
    public abstract string Unit { get; }

    // метод проверки корректности
    public abstract bool IsValid();

    // метод калибровки
    public void ApplyOffset(double offset) => Value += offset;

    // переопределение строкового представления
    public override string ToString()
    {
        return $"Датчик: {SensorId}, " +
               $"Значение: {Value:F2} {Unit}, " +
               $"Время: {Time:HH.mm.ss}, " +
               $"Корректность: {IsValid()}";
    }
}

// класс измерения температуры
class TemperatureMeasurement : Measurement
{
    public TemperatureMeasurement(string id, double value)
        : base(id, value) { }

    public override string Unit => "C";

    // проверяем допустимость температуры
    public override bool IsValid() => Value >= -273.15;
}

// класс измерения давления
class PressureMeasurement : Measurement
{
    public PressureMeasurement(string id, double value)
        : base(id, value) { }

    public override string Unit => "kPa";

    // Давление должно быть положительным
    public override bool IsValid() => Value > 0;
}

// обобщенный класс для хранения измерений
class DataSeries<T> where T : IComparable<T>
{
    private List<T> data = new List<T>();

    // добавление элемента
    public void Add(T value) => data.Add(value);

    // поиск минимума и максимума
    public T Min() => data.Min()!;
    public T Max() => data.Max()!;

    // возвращаем элементы больше порога
    public IEnumerable<T> Above(T threshold)
    {
        foreach (T value in data)
            if (value.CompareTo(threshold) > 0)
                yield return value;
    }
}

// запись измерения
record Sample(string SensorId, string Category, double Value, int RunId);

class Program
{
    // Главный метод программы
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. Задание 1");
            Console.WriteLine("2. Задание 2");
            Console.WriteLine("3. Задание 3");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите задание: ");

            switch (Console.ReadLine())
            {
                case "1": Task1(); break;
                case "2": Task2(); break;
                case "3": Task3(); break;
                case "0": return;
                case null: return;
                default: Console.WriteLine("no"); break;
            }
        }
    }

    // ==============================
    // ЗАДАНИЕ 1
    // ==============================

    static void Task1()
    {
        Console.WriteLine("\n=== ЗАДАНИЕ 1 ===");

        // 1. массив показаний температуры
        double[] a = {
            20.5, 21.3, -5.2, 22.4,
            23.1, 60.5, 19.8, 20.2,
            -10.5, 24.7, 25.3, 35.6
        };

        // 2  вычисление среднего значения
        double sum = a.Sum();
        double average = sum / a.Length;
        Console.WriteLine($"Среднее: {average:F2}");

        // 3 целая и дробная части
        int whole = (int)average;
        double fraction = average - whole;

        Console.WriteLine($"Целая часть: {whole}");
        Console.WriteLine($"Дробная часть: {fraction:F2}");

        // 4 подсчет количества выбросов
        int count = 0;

        foreach (double x in a)
        {
            // проверяем абсолютное отклонение от среднего значения
            if (Math.Abs(x - average) > 15)
                count++;
        }

        Console.WriteLine($"Количество выбросов: {count}");

        // 5. получаем последний элемент
        double last = a[^1];

        // классификация через switch
        string category = last switch
        {
            < 0 => "Ниже нуля",
            < 25 => "Норма",
            < 40 => "Повышенная",
            _ => "Критическая"
        };

        Console.WriteLine($"ПОследнее измерение: {last}");
        Console.WriteLine($"Категория: {category}");

        // 6 удаляем первый и последний элементы
        double[] b = a[1..^1];

        Console.WriteLine("Массив после среза:");
        Console.WriteLine(string.Join(" ", b));

        // 7 скользящее среднее по парам соседей
        double[] result = new double[b.Length - 1];

        Console.WriteLine("Скользящее среднее:");

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = (b[i] + b[i + 1]) / 2;
            Console.Write($"{result[i]:F2} ");
        }

        Console.WriteLine();
    }

    // ==============================
    // ЗАДАНИЕ 2
    // ==============================

    static void Task2()
    {
        Console.WriteLine("\n=== ЗАДАНИЕ 2 ===");

        // создаем массив объектов разных типов с общим родитель классом Measurement
        Measurement[] measurements = {
            new TemperatureMeasurement("T1", 20.5),
            new TemperatureMeasurement("T2", -280),
            new TemperatureMeasurement("T3", 35.2),
            new PressureMeasurement("P1", 101.3),
            new PressureMeasurement("P2", -5),
            new PressureMeasurement("P3", 98.7)
        };

        // dыводим исходные измерения
        Console.WriteLine("\nДо калибровки:");

        foreach (Measurement m in measurements)
            Console.WriteLine(m);

        // задаем калибровочную поправку
        double offset = 2.0;

        // калибруем через интерфейс
        foreach (ICalibratable m in measurements)
            m.ApplyOffset(offset);

        Console.WriteLine($"\nПоправка: {offset}");

        Console.WriteLine("\nПосле калибровки");

        foreach (Measurement m in measurements)
            Console.WriteLine(m);
    }

    // ==============================
    // ЗАДАНИЕ 3
    // ==============================

    static void Task3()
    {
        Console.WriteLine("\n=== ЗАДАНИЕ 3 ===");

        // создаем серию измерений
        DataSeries<double> series = new DataSeries<double>();

        foreach (double x in new double[] { 10.5, -5.2, 30.1, 45.5, 20.3 })
            series.Add(x);

        // мин, макс, эл больше порога
        Console.WriteLine($"Минимум: {series.Min()}");
        Console.WriteLine($"Максимум: {series.Max()}");
        Console.WriteLine("Больше 20: " + string.Join(" ", series.Above(20)));

        // создаем список из записей
        List<Sample> samples = new List<Sample>
        {
            new Sample("T1", "Temperature", 20.5, 1),
            new Sample("T2", "Temperature", 25.3, 1),
            new Sample("P1", "Pressure", 101.3, 1),
            new Sample("P2", "Pressure", 98.7, 1),
            new Sample("T1", "Temperature", 22.4, 2),
            new Sample("T2", "Temperature", 35.6, 2),
            new Sample("P1", "Pressure", 105.2, 2),
            new Sample("P2", "Pressure", 95.1, 2),
            new Sample("T1", "Temperature", 18.5, 3),
            new Sample("P1", "Pressure", 110.5, 3)
        };

        // фильтрация категории и сортировка по убыванию
        var query = samples.Where(s => s.Category == "Temperature")
                           .OrderByDescending(s => s.Value);

        Console.WriteLine("\nВыбранная категория:");

        foreach (var s in query)
            Console.WriteLine(s);

        // группировка по категориям
        Console.WriteLine("\nСводка:");

        foreach (var g in samples.GroupBy(s => s.Category))
            Console.WriteLine($"{g.Key}: кол-во {g.Count()}, " +
                $"среднее {g.Average(s => s.Value):F2}, максимум {g.Max(s => s.Value)}");

        // датчик с максимальным значением
        Console.WriteLine("\nМаксимальный датчик:");
        Console.WriteLine(samples.MaxBy(s => s.Value));

        // словарь с количеством замеров по запускам
        Dictionary<int, int> runs = samples.GroupBy(s => s.RunId)
                                          .ToDictionary(g => g.Key, g => g.Count());

        foreach (var r in runs)
            Console.WriteLine($"Запуск {r.Key}: {r.Value}");

        // отложенное выполнение LINQ добавляем элемент и повторяем тот же запрос
        samples.Add(new Sample("T3", "Temperature", 50.5, 3));

        Console.WriteLine("\nПосле добавления:");

        foreach (var s in query)
            Console.WriteLine(s);
    }
}

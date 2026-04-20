using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_1_4;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        PrintHeader("ЛАБОРАТОРНА РОБОТА 1.4: ДОСЛІДЖЕННЯ АЛГОРИТМІВ СОРТУВАННЯ");
        Console.WriteLine("Варіант: 8");
        Console.WriteLine("Поля класу студента: прізвище, день, місяць і рік народження");
        Console.WriteLine("Ключ сортування: місяць народження (за зростанням)");
        Console.WriteLine("Рівень 1: масив + сортування розподіленого підрахунку");
        Console.WriteLine("Рівень 2: односпрямований список + сортування розподіленого підрахунку");
        Console.WriteLine("Рівень 3: масив + швидке сортування з розділенням на три частини\n");

        DemonstrateLevel1();
        DemonstrateLevel2();
        DemonstrateLevel3();

        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
        Console.WriteLine("К І Н Е Ц Ь");
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Демонструє завдання першого рівня.
    /// </summary>
    private static void DemonstrateLevel1()
    {
        PrintSection("ЗАВДАННЯ ПЕРШОГО РІВНЯ");

        Student[] students = BuildDemoStudentsArray();
        PrintStudentsTable(students, "МАСИВ ДО СОРТУВАННЯ", "•");

        StudentSortingService.SortArrayByBirthMonthCounting(students);
        PrintStudentsTable(students, "МАСИВ ПІСЛЯ СОРТУВАННЯ (РОЗПОДІЛЕНОГО ПІДРАХУНКУ)", "✓");
    }

    /// <summary>
    /// Демонструє завдання другого рівня.
    /// </summary>
    private static void DemonstrateLevel2()
    {
        PrintSection("ЗАВДАННЯ ДРУГОГО РІВНЯ");

        StudentSinglyLinkedList list = BuildDemoStudentsLinkedList();
        PrintStudentsTable(list.ToArray(), "ОДНОСПРЯМОВАНИЙ СПИСОК ДО СОРТУВАННЯ", "•");

        StudentSortingService.SortLinkedListByBirthMonthCounting(list);
        PrintStudentsTable(list.ToArray(), "ОДНОСПРЯМОВАНИЙ СПИСОК ПІСЛЯ СОРТУВАННЯ", "✓");
    }

    /// <summary>
    /// Демонструє завдання третього рівня.
    /// </summary>
    private static void DemonstrateLevel3()
    {
        PrintSection("ЗАВДАННЯ ТРЕТЬОГО РІВНЯ");

        Student[] students = BuildDemoStudentsArray();
        PrintStudentsTable(students, "МАСИВ ДО СОРТУВАННЯ (ШВИДКЕ СОРТУВАННЯ, 3 ЧАСТИНИ)", "•");

        StudentSortingService.SortArrayByBirthMonthThreeWayQuickSort(students);
        PrintStudentsTable(students, "МАСИВ ПІСЛЯ СОРТУВАННЯ (ШВИДКЕ СОРТУВАННЯ, 3 ЧАСТИНИ)", "✓");
    }

    /// <summary>
    /// Створює тестовий масив студентів.
    /// </summary>
    /// <returns>Масив студентів.</returns>
    private static Student[] BuildDemoStudentsArray()
    {
        return
        [
            new Student("Петренко", 14, 9, 2005),
            new Student("Іваненко", 3, 2, 2004),
            new Student("Шевченко", 28, 11, 2003),
            new Student("Коваль", 7, 2, 2005),
            new Student("Бондар", 19, 6, 2004),
            new Student("Мельник", 30, 1, 2002),
            new Student("Ткаченко", 12, 6, 2003),
            new Student("Лисенко", 25, 9, 2004),
            new Student("Кравчук", 1, 12, 2005),
            new Student("Олійник", 9, 4, 2003)
        ];
    }

    /// <summary>
    /// Створює тестовий односпрямований список студентів.
    /// </summary>
    /// <returns>Заповнений односпрямований список.</returns>
    private static StudentSinglyLinkedList BuildDemoStudentsLinkedList()
    {
        Student[] students =
        [
            new Student("Гончар", 16, 8, 2003),
            new Student("Романюк", 2, 3, 2004),
            new Student("Савчук", 11, 10, 2005),
            new Student("Данилюк", 6, 3, 2002),
            new Student("Яремчук", 21, 5, 2004),
            new Student("Захаренко", 29, 1, 2003),
            new Student("Павлюк", 8, 7, 2005),
            new Student("Сидоренко", 4, 5, 2002)
        ];

        StudentSinglyLinkedList list = new();
        foreach (Student student in students)
        {
            list.AddLast(student);
        }

        return list;
    }

    /// <summary>
    /// Друкує таблицю студентів.
    /// </summary>
    /// <param name="students">Колекція студентів.</param>
    /// <param name="title">Заголовок таблиці.</param>
    /// <param name="mark">Позначка рядка.</param>
    private static void PrintStudentsTable(IReadOnlyCollection<Student> students, string title, string mark)
    {
        Console.WriteLine($"╔════════════════════════ {title} ════════════════════════╗");
        Console.WriteLine("║ №  │ Позн. │ Прізвище          │ День │ Міс │ Рік  │ Дата       ║");
        Console.WriteLine("╠════╪═══════╪═══════════════════╪══════╪═════╪══════╪════════════╣");

        if (students.Count == 0)
        {
            Console.WriteLine("║  - │   -   │ (порожньо)                                               ║");
            Console.WriteLine("╚════╧═══════╧═══════════════════╧══════╧═════╧══════╧════════════╝\n");
            return;
        }

        int index = 1;
        foreach (Student student in students)
        {
            Console.WriteLine(
                $"║ {index,2} │ {mark,5} │ {TrimOrPad(student.LastName, 17)} │ {student.BirthDay,4} │ {student.BirthMonth,3} │ {student.BirthYear,4} │ {student.BirthDate:dd.MM.yyyy} ║");
            index++;
        }

        Console.WriteLine("╚════╧═══════╧═══════════════════╧══════╧═════╧══════╧════════════╝\n");
    }

    /// <summary>
    /// Обрізає або доповнює рядок до заданої довжини.
    /// </summary>
    /// <param name="value">Вхідний рядок.</param>
    /// <param name="length">Бажана довжина.</param>
    /// <returns>Рядок фіксованої довжини.</returns>
    private static string TrimOrPad(string value, int length)
    {
        if (value.Length == length)
        {
            return value;
        }

        if (value.Length > length)
        {
            return value[..(length - 1)] + "…";
        }

        return value.PadRight(length);
    }

    /// <summary>
    /// Друкує головний заголовок програми.
    /// </summary>
    /// <param name="title">Текст заголовка.</param>
    private static void PrintHeader(string title)
    {
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
        Console.WriteLine(title);
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Друкує заголовок секції.
    /// </summary>
    /// <param name="title">Назва секції.</param>
    private static void PrintSection(string title)
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine($"║ {title.PadRight(80)} ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════╝");
    }
}
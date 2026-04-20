using System;

namespace Lab_1_4;

/// <summary>
/// Представляє студента для задач сортування.
/// </summary>
public sealed class Student
{
    private const int MIN_MONTH = 1;
    private const int MAX_MONTH = 12;
    private const int MIN_YEAR = 1900;

    /// <summary>
    /// Прізвище студента.
    /// </summary>
    public string LastName { get; }

    /// <summary>
    /// День народження.
    /// </summary>
    public int BirthDay { get; }

    /// <summary>
    /// Місяць народження.
    /// </summary>
    public int BirthMonth { get; }

    /// <summary>
    /// Рік народження.
    /// </summary>
    public int BirthYear { get; }

    /// <summary>
    /// Повна дата народження.
    /// </summary>
    public DateTime BirthDate => new(BirthYear, BirthMonth, BirthDay);

    /// <summary>
    /// Ініціалізує об'єкт студента з валідацією.
    /// </summary>
    /// <param name="lastName">Прізвище.</param>
    /// <param name="birthDay">День народження.</param>
    /// <param name="birthMonth">Місяць народження.</param>
    /// <param name="birthYear">Рік народження.</param>
    public Student(string lastName, int birthDay, int birthMonth, int birthYear)
    {
        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Прізвище не може бути порожнім.", nameof(lastName));
        }

        if (birthMonth is < MIN_MONTH or > MAX_MONTH)
        {
            throw new ArgumentOutOfRangeException(nameof(birthMonth), "Місяць має бути в межах 1..12.");
        }

        if (birthYear < MIN_YEAR || birthYear > DateTime.Now.Year)
        {
            throw new ArgumentOutOfRangeException(nameof(birthYear), "Рік народження некоректний.");
        }

        int daysInMonth = DateTime.DaysInMonth(birthYear, birthMonth);
        if (birthDay < 1 || birthDay > daysInMonth)
        {
            throw new ArgumentOutOfRangeException(nameof(birthDay), $"День має бути в межах 1..{daysInMonth} для цього місяця.");
        }

        LastName = lastName.Trim();
        BirthDay = birthDay;
        BirthMonth = birthMonth;
        BirthYear = birthYear;
    }

    /// <summary>
    /// Повертає коротке представлення студента.
    /// </summary>
    /// <returns>Рядок з прізвищем та датою народження.</returns>
    public override string ToString()
    {
        return $"{LastName}, {BirthDay:D2}.{BirthMonth:D2}.{BirthYear}";
    }

    /// <summary>
    /// Порівнює двох студентів за ключовими полями.
    /// </summary>
    /// <param name="obj">Об'єкт для порівняння.</param>
    /// <returns>true, якщо значення полів збігаються.</returns>
    public override bool Equals(object? obj)
    {
        return obj is Student other
               && string.Equals(LastName, other.LastName, StringComparison.OrdinalIgnoreCase)
               && BirthDay == other.BirthDay
               && BirthMonth == other.BirthMonth
               && BirthYear == other.BirthYear;
    }

    /// <summary>
    /// Повертає хеш-код об'єкта.
    /// </summary>
    /// <returns>Хеш-код студента.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(LastName.ToUpperInvariant(), BirthDay, BirthMonth, BirthYear);
    }
}
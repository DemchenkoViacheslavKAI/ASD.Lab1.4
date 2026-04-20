using System;

namespace Lab_1_4;

/// <summary>
/// Надає алгоритми сортування студентів за місяцем народження.
/// </summary>
public static class StudentSortingService
{
    private const int MIN_MONTH = 1;
    private const int MAX_MONTH = 12;
    private const int MONTH_RANGE = MAX_MONTH - MIN_MONTH + 1;

    /// <summary>
    /// Сортує масив студентів алгоритмом розподіленого підрахунку за місяцем народження (за зростанням).
    /// </summary>
    /// <param name="students">Масив студентів.</param>
    public static void SortArrayByBirthMonthCounting(Student[] students)
    {
        ArgumentNullException.ThrowIfNull(students);

        if (students.Length < 2)
        {
            return;
        }

        int[] counts = new int[MONTH_RANGE];
        foreach (Student student in students)
        {
            counts[student.BirthMonth - MIN_MONTH]++;
        }

        for (int index = 1; index < counts.Length; index++)
        {
            counts[index] += counts[index - 1];
        }

        Student[] buffer = new Student[students.Length];

        for (int index = students.Length - 1; index >= 0; index--)
        {
            Student student = students[index];
            int monthIndex = student.BirthMonth - MIN_MONTH;
            int targetIndex = --counts[monthIndex];
            buffer[targetIndex] = student;
        }

        Array.Copy(buffer, students, students.Length);
    }

    /// <summary>
    /// Сортує односпрямований список алгоритмом розподіленого підрахунку за місяцем народження (за зростанням).
    /// </summary>
    /// <param name="list">Односпрямований список студентів.</param>
    public static void SortLinkedListByBirthMonthCounting(StudentSinglyLinkedList list)
    {
        ArgumentNullException.ThrowIfNull(list);

        Student[] students = list.ToArray();
        SortArrayByBirthMonthCounting(students);
        list.ReplaceWith(students);
    }

    /// <summary>
    /// Сортує масив студентів швидким сортуванням з розділенням на три частини за місяцем народження.
    /// </summary>
    /// <param name="students">Масив студентів.</param>
    public static void SortArrayByBirthMonthThreeWayQuickSort(Student[] students)
    {
        ArgumentNullException.ThrowIfNull(students);

        if (students.Length < 2)
        {
            return;
        }

        ThreeWayQuickSort(students, 0, students.Length - 1);
    }

    /// <summary>
    /// Виконує рекурсивне сортування підмасиву методом розділення на три частини.
    /// </summary>
    /// <param name="students">Масив студентів.</param>
    /// <param name="left">Ліва межа.</param>
    /// <param name="right">Права межа.</param>
    private static void ThreeWayQuickSort(Student[] students, int left, int right)
    {
        if (left >= right)
        {
            return;
        }

        int pivotMonth = students[left].BirthMonth;
        int lessThan = left;
        int greaterThan = right;
        int current = left + 1;

        while (current <= greaterThan)
        {
            int currentMonth = students[current].BirthMonth;
            if (currentMonth < pivotMonth)
            {
                Swap(students, lessThan, current);
                lessThan++;
                current++;
            }
            else if (currentMonth > pivotMonth)
            {
                Swap(students, current, greaterThan);
                greaterThan--;
            }
            else
            {
                current++;
            }
        }

        ThreeWayQuickSort(students, left, lessThan - 1);
        ThreeWayQuickSort(students, greaterThan + 1, right);
    }

    /// <summary>
    /// Міняє місцями два елементи масиву.
    /// </summary>
    /// <param name="students">Масив студентів.</param>
    /// <param name="leftIndex">Перший індекс.</param>
    /// <param name="rightIndex">Другий індекс.</param>
    private static void Swap(Student[] students, int leftIndex, int rightIndex)
    {
        if (leftIndex == rightIndex)
        {
            return;
        }

        Student temp = students[leftIndex];
        students[leftIndex] = students[rightIndex];
        students[rightIndex] = temp;
    }
}
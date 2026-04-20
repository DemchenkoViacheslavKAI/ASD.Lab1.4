using System;
using System.Collections.Generic;

namespace Lab_1_4;

/// <summary>
/// Односпрямований список студентів.
/// </summary>
public sealed class StudentSinglyLinkedList
{
    /// <summary>
    /// Внутрішній вузол односпрямованого списку.
    /// </summary>
    private sealed class Node
    {
        /// <summary>
        /// Дані вузла.
        /// </summary>
        public Student Value { get; }

        /// <summary>
        /// Посилання на наступний вузол.
        /// </summary>
        public Node? Next { get; set; }

        /// <summary>
        /// Створює новий вузол.
        /// </summary>
        /// <param name="value">Значення для вузла.</param>
        public Node(Student value)
        {
            Value = value;
        }
    }

    private Node? head;
    private Node? tail;

    /// <summary>
    /// Кількість елементів у списку.
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// Додає студента в кінець списку.
    /// </summary>
    /// <param name="student">Студент для додавання.</param>
    public void AddLast(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);

        Node node = new(student);

        if (head is null)
        {
            head = node;
            tail = node;
            Count = 1;
            return;
        }

        tail!.Next = node;
        tail = node;
        Count++;
    }

    /// <summary>
    /// Повертає вміст списку як масив.
    /// </summary>
    /// <returns>Масив студентів у поточному порядку.</returns>
    public Student[] ToArray()
    {
        Student[] students = new Student[Count];
        Node? current = head;
        int index = 0;

        while (current is not null)
        {
            students[index] = current.Value;
            index++;
            current = current.Next;
        }

        return students;
    }

    /// <summary>
    /// Замінює вміст списку елементами з колекції.
    /// </summary>
    /// <param name="students">Нова послідовність студентів.</param>
    public void ReplaceWith(IEnumerable<Student> students)
    {
        ArgumentNullException.ThrowIfNull(students);

        Clear();
        foreach (Student student in students)
        {
            AddLast(student);
        }
    }

    /// <summary>
    /// Очищає список.
    /// </summary>
    public void Clear()
    {
        head = null;
        tail = null;
        Count = 0;
    }
}
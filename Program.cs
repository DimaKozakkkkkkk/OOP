﻿using lab_14;
using System.Collections;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// 1) Створення 4 об’єктів згідно з варіантом 14
var items = new List<Row>
{
    new("abc123XYZ"),
    new("Hello2025!"),
    new("CSharp_90"),
    new("lab14row@33")
};

Console.WriteLine($"Створено об’єктів Row: {Row.InstancesCreated}");

Console.WriteLine("\n=== Початкові значення ===");
items.ForEach(i => Console.WriteLine(i.Value));


// === Демонстрація методів класу Row ===
Console.WriteLine("\n=== Демонстрація методів Row ===");

foreach (var r in items)
{
    Console.WriteLine($"\nРядок: {r.Value}");
    Console.WriteLine($"Літери: {r.GetLetters()}");
    Console.WriteLine($"Цифри: {r.GetDigits()}");

    r.Regroup();
    Console.WriteLine($"Після перегрупування: {r.Value}");
}


// === Колекції ===

// Масив
Row[] array = items.ToArray();
Console.WriteLine("\n=== Масив (Array) ===");
foreach (var x in array) Console.WriteLine(x);

// Оновлення елемента масиву
array[0] = new Row("ОновленийПерший");

// Пошук у масиві
int idx = Array.FindIndex(array, x => x.Value.Contains("lab", StringComparison.OrdinalIgnoreCase));
Console.WriteLine($"Знайдений індекс у масиві: {idx}");


// List<T>
var list = new List<Row>(items);
list.Add(new Row("ДоданийДоСписку"));
list.RemoveAt(1);

Console.WriteLine("\n=== List<T> ===");
foreach (var x in list) Console.WriteLine(x);


// ArrayList
var arrayList = new ArrayList();
foreach (var x in items) arrayList.Add(x);
arrayList.Add("НеРядок");
arrayList.RemoveAt(2);

Console.WriteLine("\n=== ArrayList ===");
foreach (var obj in arrayList)
{
    if (obj is Row r) Console.WriteLine(r);
    else Console.WriteLine($"[Не Row: {obj}]");
}


// === Бінарне дерево (POSTORDER) ===
Console.WriteLine("\n=== Бінарне дерево: POSTORDER ===");

var tree = new BinaryTree<Row>(new RowComparer());

foreach (var x in items)
    tree.Add(x);

Console.WriteLine("Чи містить дерево елемент \"CSharp_90\"? " + tree.Contains(items[2]));

Console.WriteLine("\nПостордер-обхід:");
foreach (var x in tree)
    Console.WriteLine(x);

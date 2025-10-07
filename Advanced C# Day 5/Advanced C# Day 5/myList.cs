using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C__Day_5
{
    internal class myList <T> : IDisposable where T : IComparable
    {
            T[] arr = new T[1];
            int count = 0;
            int capacity = 1;

            string filePath = @"E:\ITI\List.txt";
            TextWriter? writer;
        public myList()
        {
            writer = new StreamWriter(new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read));
            Console.WriteLine("File Connection Opened.");
        }

        public myList(int length)
        {
            arr = new T[length];
            capacity = length;
            count = 0;
            writer = new StreamWriter(new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read));
            Console.WriteLine("File Connection Opened.");

        }

        public myList(T[] inArr)
        {
            capacity = inArr.Length;

            arr = new T[capacity];
            writer = new StreamWriter(new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read));
            Console.WriteLine("File Connection Opened.");

            foreach (var item in inArr)
            {
                arr[count] = item;
                writer.WriteLine(item.ToString());
                count++;
            }
        }

        public void Add(T item)
            {
                if (count < capacity)
                {
                    arr[count] = item;
                    count++;
                }
                else
                {
                    capacity *= 2;
                    T[] newArr = new T[capacity];
                    int tempCounter = 0;
                    for (int i = 0; i < count; i++)
                    {
                        newArr[tempCounter] = arr[i];
                        tempCounter++;
                    }

                    newArr[tempCounter] = item;
                    tempCounter++;
                    count = tempCounter;
                    arr = newArr;
                }
                writer?.WriteLine(item.ToString());

            }

            public bool Remove(T item)
            {
                for (int i = 0; i < count; i++)
                {
                    if (arr[i].CompareTo(item) == 0)
                    {
                        for (int j = i; j < count - 1; j++)
                        {
                            arr[j] = arr[j + 1];
                        }
                        count--;
                        return true;
                    }
                }
                return false;
            }

            public T this[int i]
            {
                get
                {
                    if (i >= 0 && i < count)
                        return arr[i];
                    else
                        throw new IndexOutOfRangeException();
                }
                set
                {
                    if (i >= 0 && i < count)
                        arr[i] = value;
                    else
                        throw new IndexOutOfRangeException();
                }
            }

            public void Print()
            {
                for (int i = 0; i < count; i++)
                {
                    Console.Write(arr[i] + " ");
                }
                Console.WriteLine();
            }


            public void Dispose()
            {
                writer?.Dispose();
                writer = null;
                Console.WriteLine("connection closed");
            }
        }

    }


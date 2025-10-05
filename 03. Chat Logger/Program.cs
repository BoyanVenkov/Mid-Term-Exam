using System;
using System.Collections.Generic;
using System.Linq;

List<string> chat = new List<string>();

string input = Console.ReadLine();

while (input != "end")
{
    string[] array1 = input.Split().ToArray();

    if (array1[0] == "Chat")
    {
        chat.Add(array1[1]);
    }

    if (array1[0] == "Delete")
    {
        if (chat.Contains(array1[1]))
        {
            chat.Remove(array1[1]);
        }
    }

    if (array1[0] == "Edit")
    {
        if (chat.Contains(array1[1]))
        {
            int index = chat.IndexOf(array1[1]);
            chat[index] = array1[2];
        }
    }

    if (array1[0] == "Pin")
    {
        if (chat.Contains(array1[1]))
        {
            chat.Remove(array1[1]);
            chat.Add(array1[1]);
        }
    }

    if (array1[0] == "Spam")
    {
        for (int i = 1; i < array1.Length; i++)
        {
            chat.Add(array1[i]);
        }
    }

    input = Console.ReadLine();
}

foreach (string message in chat)
{
    Console.WriteLine(message);
}
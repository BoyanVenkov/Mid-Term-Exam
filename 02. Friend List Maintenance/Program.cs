using System;
using System.Xml.Linq;

string[] names = Console.ReadLine().Split(", ").ToArray();

string input = Console.ReadLine();
int lostNames = 0;
int blacklistedNames = 0;
int changedNames = 0;

while (input != "Report")
{
    string[] array = input.Split().ToArray();

    if (array[0] == "Blacklist")
    {
        string nameToBlacklist = array[1];
        bool found = false;

        for (int i = 0; i < names.Length; i++)
        {
            if (names[i] == nameToBlacklist)
            {
                Console.WriteLine($"{names[i]} was blacklisted.");
                names[i] = "Blacklisted";
                blacklistedNames++;
                found = true;
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine($"{nameToBlacklist} was not found.");
        }
    }

    else if (array[0] == "Error")
    {
        int index1 = int.Parse(array[1]);
        if (index1 >= 0 && index1 < names.Length)
        {
            if (names[index1] != "Blacklisted" && names[index1] != "Lost")
            {
                Console.WriteLine($"{names[index1]} was lost due to an error.");
                names[index1] = "Lost";
                lostNames++;
            }
        }
    }

    else if (array[0] == "Change")
    {
        int index2 = int.Parse(array[1]);
        string newName = array[2];

        if (index2 >= 0 && index2 < names.Length)
        {
            Console.WriteLine($"{names[index2]} changed his username to {newName}.");
            names[index2] = newName;
            changedNames++;
        }
    }

    input = Console.ReadLine();
}

Console.WriteLine($"Blacklisted names: {blacklistedNames}");
Console.WriteLine($"Lost names: {lostNames}");
Console.WriteLine(string.Join(" ", names));
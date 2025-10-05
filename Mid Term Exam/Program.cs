double budget = double.Parse(Console.ReadLine());
int students = int.Parse(Console.ReadLine());
double flourPrice = double.Parse(Console.ReadLine());
double eggPrice  = double.Parse(Console.ReadLine());
double apronPrice =  double.Parse(Console.ReadLine());

int totalApron = (int)Math.Ceiling(students * 1.2);
double totalEggPrice = eggPrice * students * 10;
double totalFlourPrice = flourPrice * students;
int freeFlour = students / 5;

double studentsPrice = students * flourPrice +totalApron * apronPrice + totalEggPrice - freeFlour * flourPrice;

if (studentsPrice > budget)
{
    Console.WriteLine($"{studentsPrice - budget:f2}$ more needed.");
}
else 
{
    Console.WriteLine($"Items purchased for {studentsPrice:f2}$.");
}

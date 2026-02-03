using static System.Console;
//ex.1
Write($"Enter a number:");
int x = int.Parse(ReadLine());
addTen(ref x);
WriteLine($"After:{x}");
void addTen(ref int x)
{
    if (x < 100)
    {
        x += 10;
    }
}
//ex.2
Write($"Enter a number:");
int y = int.Parse(ReadLine());
addOne(ref y);
WriteLine($"After:{y}");
void addOne(ref int y)
{
    if (y % 2 == 0)
    {
        y += 1;
    }
}
//ex.3
Write($"Enter a number1:");
int m = int.Parse(ReadLine());
Write($"Enter a number2:");
int n = int.Parse(ReadLine());
makeZero(ref m, ref n);
WriteLine($"After:{m},{n}");
void makeZero(ref int m, ref int n)
{
    if (m > n)
    {
        m = 0;
    }
    else
    {
        n = 0;
    }
}
//ex.4
Write($"Enter a number:");
int num = int.Parse(ReadLine());
Write($"Enter a maxNumber:");
int max = int.Parse(ReadLine());
maxLimit(ref num, ref max);
WriteLine($"After:{num}");
void maxLimit(ref int num, ref int max)
{
    if (num > max)
    {
        num = max;
    }
}
//ex 5
Write($"Enter a number1:");
int num1 = int.Parse(ReadLine());
Write($"Enter a number2:");
int num2 = int.Parse(ReadLine());
plusFive(ref num1, ref num2);
WriteLine($"After:{num1},{num2}");
void plusFive(ref int num1, ref int num2)
{
    if (num1 < num2)
    {
        num1 += 5;
    }
    else
    {
        num2 += 5;
    }
}
//ex. 6
Write($"Enter a number:");
int b = int.Parse(ReadLine());
isNegative(ref b);
WriteLine($"After:{b}");
void isNegative(ref int b)
{
    if (b < 0)
    {
        b = 0;
    }
}
//ex.7
Write($"Enter a number1:");
int c = int.Parse(ReadLine());
Write($"Enter a number2:");
int d = int.Parse(ReadLine());
reduceNum(ref c, ref d);
WriteLine($"After:{c},{d}");
void reduceNum(ref int c, ref int d)
{
    if (c > d)
    {
        c -= 10;
    }
    else
    {
        d -= 10;
    }
}

using System;

class Program3
{
    public double p, n, r;

    public Program3()
    {
    }

    public Program3(Program3 o)
    {
        this.p = o.p;
        this.n = o.n;
        this.r = o.r;
    }
}

class DemoCopyCon
{
    static void Main()
    {
        Program3 p1 = new Program3();
        p1.p = 10;
        p1.n = 12;
        p1.r = 13;

        Program3 p2 = new Program3(p1);

        Console.WriteLine(p2.p);
        Console.WriteLine(p2.n);
        Console.WriteLine(p2.r);
    }
}
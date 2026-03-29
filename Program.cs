using System;

public class Program
{
    public static void Main(string[] args)
    {
        HaloGeneric hg = new HaloGeneric();
        hg.sapaUser("Bahut");

        DataGeneric<string> data = new DataGeneric<string>("103022400089");
        data.PrintData();
    }
}
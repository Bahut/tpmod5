using System;

public class HaloGeneric
{
    public void sapaUser<T>(T nama)
    {
        Console.WriteLine("Halo user " + nama);
    }
}
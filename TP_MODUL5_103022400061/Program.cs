using System;

class Program
{
    static void Main(string[] args)
    {
        
        HaloGeneric halo = new HaloGeneric();
        halo.SapaUser<string>("Hilmy Rafi");

        
        DataGeneric<string> dataNIM = new DataGeneric<string>("13022400061");
        dataNIM.PrintData();
    }
}
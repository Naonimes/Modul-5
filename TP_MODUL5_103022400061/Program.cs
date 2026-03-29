using System;

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric halo = new HaloGeneric();
        // Ganti "Praktikan" dengan nama panggilanmu
        halo.SapaUser<string>("Praktikan");
    }
}
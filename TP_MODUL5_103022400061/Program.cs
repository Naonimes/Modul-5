using System;

class Program
{
    static void Main(string[] args)
    {
        DataGeneric<string> dataNIM = new DataGeneric<string>("103022400061");
        dataNIM.PrintData();
    }
}
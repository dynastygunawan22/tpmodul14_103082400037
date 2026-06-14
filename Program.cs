using System;
using System.Collections.Generic;

// Kelas untuk menampilkan sapaan dengan generic type
internal sealed class HaloGeneric
{
    public void SapaUser<T>(T user)
    {
        Console.WriteLine($"Halo user {user}");
    }
}

// Kelas generic untuk menyimpan dan menampilkan data
internal sealed class DataGeneric<T>
{
    private readonly T _data;

    public DataGeneric(T data)
    {
        _data = data;
    }

    public void PrintData()
    {
        Console.WriteLine($"Data yang tersimpan adalah: {_data}");
    }
}

// Program utama
internal static class Program
{
    private static void Main(string[] args)
    {
        // Membuat objek untuk menampilkan sapaan
        var haloGeneric = new HaloGeneric();
        haloGeneric.SapaUser("Dynasty Danna Gunawan");

        // Membuat objek untuk menyimpan data NIM
        var dataNim = new DataGeneric<string>("103082400037");
        dataNim.PrintData();
    }
}

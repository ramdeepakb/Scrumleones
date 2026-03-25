using System.Text;

namespace Scrumleones.Application.Utilities;

public static class Crc32Calculator
{
    private static readonly uint[] Table = GenerateTable();

    private static uint[] GenerateTable()
    {
        uint[] table = new uint[256];
        for (uint i = 0; i < 256; i++)
        {
            uint crc = i;
            for (int j = 0; j < 8; j++)
            {
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
            }
            table[i] = crc;
        }
        return table;
    }

    public static string Compute(string json)
    {
        string salted = "SCRUMLEONES:" + json;
        byte[] bytes = Encoding.UTF8.GetBytes(salted);
        uint crc = 0xFFFFFFFF;
        foreach (byte b in bytes)
        {
            crc = (crc >> 8) ^ Table[(crc ^ b) & 0xFF];
        }
        crc ^= 0xFFFFFFFF;
        return crc.ToString("x8");
    }
}

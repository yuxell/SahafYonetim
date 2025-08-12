using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Utilities
{
    internal static class Hasher
    {
        public static string Md5Hash(string mesaj)
        {
            MD5 md5 = MD5.Create();
            byte[] bytes = System.Text.UTF8Encoding.UTF8.GetBytes(mesaj);
            byte[] hashData = md5.ComputeHash(bytes);
            string strHasDaha = "";
            foreach (byte b in hashData)
            {
                strHasDaha += b.ToString("x1");
            }
            return strHasDaha;

        }
    }
}

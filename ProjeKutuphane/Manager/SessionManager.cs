using ProjeKutuphane.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Manager
{
    internal static class SessionManager
    {
        public static Kullanici CurrentUser { get; set; }
    }
}

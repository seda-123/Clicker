using System;
using System.Collections.Generic;
using System.Text;

namespace Clicker
{
    public static class SesionActual
    {
        public static byte IdUser { get; set; }
        public static string UserName { get; set; } = string.Empty;
        public static string Rol { get; set; } = string.Empty;
        public static string Password { get; set; } = string.Empty;
    }
}

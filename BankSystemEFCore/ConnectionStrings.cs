using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystemEFCore
{
    public static class ConnectionStrings
    {
        public static string defaultConnection { get; } = @"Server=5K-309-06\SQLEXPRESS;Database=BankSystemEFCoreDB;Trusted_Connection=True;TrustServerCertificate=True;";
    }
}

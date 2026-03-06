using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace CheckDB
{
    class Program
    {
        static void Main()
        {
            var options = new DbContextOptionsBuilder<BakeryShopContext>()
                .UseSqlServer("Data Source=MSI;Initial Catalog=WebBanDoNgotV3;Integrated Security=True;Encrypt=True;Trust Server Certificate=True")
                .Options;

            using (var context = new BakeryShopContext(options))
            {
                var kms = context.KhuyenMais.ToList();
                foreach(var k in kms)
                {
                    Console.WriteLine($"ID: {k.IdKm}, Ma: {k.MaKm}, TinhTrang: {k.TinhTrang}, KetThuc: {k.NgayKetThuc}");
                }
            }
        }
    }
}

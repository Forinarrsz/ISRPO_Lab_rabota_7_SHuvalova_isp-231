using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Rabota_7_shuvalova_isp_231
{
    internal class Player
    {
        private int health = 100;
        public void TakeDamage(int damage)
        {
            if (damage > 0)
            {
                health -= damage;
                Console.WriteLine($"Получено урона: {damage}, Осталось: {health}");
            }
        }
        public int GetHealth() { return health; }

    }
}

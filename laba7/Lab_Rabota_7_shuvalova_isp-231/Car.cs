using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Rabota_7_shuvalova_isp_231
{
    internal class Car
    {
        public string model;
        private int _currentSpeed;
        protected string engineType;

        public void Accelerate(int speed)
        {
            if (speed > 0)
            {
                _currentSpeed += speed;
                Console.WriteLine($"Разгон: {_currentSpeed} km/h");
            }

        }
        private void CheckEngine() { Console.WriteLine("Проверка двигателя..."); }
        protected void SetEngine(string type) { engineType = type; }

    }
}

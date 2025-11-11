namespace Lab_Rabota_7_shuvalova_isp_231
{
    internal class Student
    {

        public string name;
        public int age;
        public string group;
        public Student()
        {
            Console.WriteLine("Создание объекта Студент");
            name = "Неизвестно";
            age = 18;
            group = "Неизвестно";
        }

        public Student(string YourName) { name = YourName; age = 18; group = "Неизвестно"; }
        public Student(string YourName, int YourAge) { name = YourName; age = YourAge; group = "Неизвестно"; }
        public Student(string YourName, int YourAge, string YourGroup) { this.name = YourName; this.age = 18; this.group = YourGroup; }
        public void printInfo()
        {
            Console.WriteLine($"Name: {name} Age: {age}, Group: {group}");
        }


        public bool IsAdult()
        {
            return age >= 18;
        }
    }
}

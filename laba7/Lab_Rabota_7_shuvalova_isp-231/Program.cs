namespace Lab_Rabota_7_shuvalova_isp_231
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Student vasya = new Student();
            Console.WriteLine(vasya);

            vasya.name = "Vasya";
            vasya.age = 18;
            vasya.group = "ISP-231";
            vasya.printInfo();
            //мини задание 1
            Student Petya = new Student();
            Petya.name = "Petya";
            Petya.age = 20;
            Petya.group = "ISP-231";
            Petya.printInfo();

            Console.WriteLine($"Студент {vasya.name} совершеннолетний - {vasya.IsAdult()}");
           
            
            Car mycar = new Car();
            mycar.model = "Tesla";
            Console.WriteLine($"Model: {mycar.model}");
            mycar.Accelerate(20);


            Player player = new Player();
            player.TakeDamage(23);
            Console.WriteLine(player.GetHealth());
            //player.health = 1000; - Ошибка. Поле является приватным

            Television tv = new Television();
            tv.SetVolume(50);
            tv.SetVolume(150);

            Student anton = new();
            anton.printInfo();
            Student maxim = new Student("Maxim", 19, "ISP-231");

            BankAccount bank_acc = new BankAccount();
            bank_acc.Deposit(50);
            bank_acc.Withdraw(23);

            Person bob = new(68);
            bob.CheckAge();

            Person tom = new(37);
            tom.CheckAge();
            Console.WriteLine(Person.retirementAge);
            Person.retirementAge = 67;

        }
    }

}

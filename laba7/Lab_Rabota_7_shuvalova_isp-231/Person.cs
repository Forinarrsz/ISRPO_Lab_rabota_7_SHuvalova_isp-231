
namespace Lab_Rabota_7_shuvalova_isp_231
{
    internal class Person
    {
        int ageOfOerson;
        public static int retirementAge = 65;
        public Person(int ageOfOerson)
        {
            this.ageOfOerson = ageOfOerson;
        }
        public void CheckAge()
        {
            if (ageOfOerson >= retirementAge) Console.WriteLine("Уже на пенсии");
            else Console.WriteLine($"Сколько лет до пенсии: {retirementAge - ageOfOerson}");
        }
    }
}

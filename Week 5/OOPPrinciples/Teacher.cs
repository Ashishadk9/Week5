namespace OOPPrinciples
{
    public class Teacher
    {
        // TODO 1: property Name
        public string Name = "";

        // TODO 2: virtual Teaching() printing "Teacher teaches in English"
        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // TODO 3: SalaryInfo() that cannot be overridden by any child
        //         (omit virtual — non-virtual methods cannot be overridden)
        public void SalaryInfo()
    {
        Console.WriteLine($"{Name}: salary information cannot be overridden by child classes.");
    }
    }


    public class NepaliTeacher : Teacher
    {
        // TODO 4: override Teaching()
        public override void Teaching()
    {
        Console.WriteLine("NepaliTeacher teaches in Nepali");
    }
    }

    public class EnglishTeacher : Teacher
    {
        // TODO 5: do NOT override Teaching() — inherit it
    }
}
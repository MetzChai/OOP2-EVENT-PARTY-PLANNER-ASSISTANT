namespace EventPlannerApp
{
    public abstract class Guest
    {
        public string Name { get; set; }
        public int Age { get; set; }

        protected Guest(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public abstract string GetInfo();
    }
}

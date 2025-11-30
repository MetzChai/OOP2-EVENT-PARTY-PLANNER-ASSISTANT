namespace EventPlannerApp
{
    public class RegularGuest : Guest
    {
        public RegularGuest(string name, int age)
            : base(name, age) { }

        public override string GetInfo()
        {
            return $"{Name} (Regular Guest, Age {Age})";
        }
    }
}

namespace EventPlannerApp
{
    public class VIPGuest : Guest
    {
        public string Privilege { get; set; }

        public VIPGuest(string name, int age, string privilege)
            : base(name, age)
        {
            Privilege = privilege;
        }

        public override string GetInfo()
        {
            return $"{Name} (VIP, Age {Age}) - Privilege: {Privilege}";
        }
    }
}

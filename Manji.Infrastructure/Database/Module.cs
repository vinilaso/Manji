namespace Manji.Infrastructure.Database
{
    internal sealed class Module 
    {
        public static readonly Module Identity = new("IDENTITY");

        public string Name { get; }

        private Module(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}

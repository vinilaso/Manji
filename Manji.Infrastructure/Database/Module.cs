namespace Manji.Infrastructure.Database
{
    internal sealed class Module 
    {
        public static readonly Module Identity = new("IDENTITY");
        public static readonly Module Music = new("MUSIC");
        public static readonly Module Gallery = new("GALLERY");
        public static readonly Module Files = new("FILES");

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

namespace InnLex.Shared.Attributes
{
    public class EnumName : Attribute
    {
        public string Name { get; set; }

        public EnumName(string name)
        {
            Name = name;
        }
    }
}

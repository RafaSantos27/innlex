namespace InnLex.Data.Query.Attributes
{
    [AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = false)]
    public sealed class AttributeQueryAlias : Attribute
    {
        public string Alias { get; } = string.Empty;

        public AttributeQueryAlias(string alias) => Alias = alias;
    }

    [AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = false)]
    public sealed class AttributeEnumReference : Attribute
    {
        public string PropertyName { get; } = string.Empty;

        public AttributeEnumReference(string propertyName) => PropertyName = propertyName;

        public AttributeEnumReference(Type propertyName) => PropertyName = "";
    }

    [AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = false)]
    public sealed class AttributeListReference : Attribute
    {
        public string PropertyName { get; } = string.Empty;

        public string PropertyReference { get; } = string.Empty;

        public AttributeListReference(string propertyName, string propertyReference)
        {
            PropertyName = propertyName;
            PropertyReference = propertyReference;
        }
    }
}

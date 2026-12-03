namespace PlainToolkit.ObjectiveC.Attributes;

[AttributeUsage(AttributeTargets.Struct)]
public class TypeAliasAttribute<T> : Attribute where T : unmanaged;
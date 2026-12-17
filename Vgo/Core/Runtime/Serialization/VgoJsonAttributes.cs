#nullable enable
namespace Vgo.Core.Serialization
{
    using System;

    public enum DefaultValueHandling
    {
        Include,
        Ignore,
        Populate,
        IgnoreAndPopulate
    }

    public enum Required
    {
        Default,
        Always
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class JsonObjectAttribute : Attribute
    {
        public JsonObjectAttribute(string name) { }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class JsonIgnoreAttribute : Attribute
    {
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class JsonPropertyAttribute : Attribute
    {
        public JsonPropertyAttribute(string name) { Name = name; }

        public string Name { get; }
        public Required Required { get; set; }
        public DefaultValueHandling DefaultValueHandling { get; set; }
    }
}

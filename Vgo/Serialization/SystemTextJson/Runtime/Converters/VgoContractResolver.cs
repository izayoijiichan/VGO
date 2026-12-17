// ----------------------------------------------------------------------
// @Namespace : Vgo.Serialization.SystemTextJson.CoreConverters
// @Class     : VgoContractResolver
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Serialization.SystemTextJson.CoreConverters
{
    using Vgo.Core.Serialization;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Globalization;
    using System.Reflection;
    using System.Text.Json;
    using System.Text.Json.Serialization.Metadata;

    /// <summary>
    /// VGO Contract Resolver
    /// </summary>
    public class VgoContractResolver : DefaultJsonTypeInfoResolver
    {
        /// <summary>Create VGO serialization metadata.</summary>
        public VgoContractResolver()
        {
            Modifiers.Add(ApplyVgoContract);
        }

        private static void ApplyVgoContract(JsonTypeInfo info)
        {
            if (info.Kind != JsonTypeInfoKind.Object)
            {
                return;
            }

            for (int i = info.Properties.Count - 1; i >= 0; i--)
            {
                if (info.Properties[i].AttributeProvider?.IsDefined(typeof(Vgo.Core.Serialization.JsonIgnoreAttribute), true) == true)
                {
                    info.Properties.RemoveAt(i);
                }
            }

            var defaults = new List<(Action<object, object?> Set, object? Value)>();

            foreach (JsonPropertyInfo property in info.Properties)
            {
                if (property.AttributeProvider is not MemberInfo member)
                {
                    continue;
                }

                JsonPropertyAttribute? attribute = member.GetCustomAttribute<JsonPropertyAttribute>();
                if (attribute == null)
                {
                    continue;
                }

                property.Name = attribute.Name;
                property.IsRequired = attribute.Required == Required.Always;

                object? defaultValue = member.GetCustomAttribute<DefaultValueAttribute>()?.Value;
                if (defaultValue == null && property.PropertyType.IsValueType)
                {
                    defaultValue = Activator.CreateInstance(property.PropertyType);
                }

                if (attribute.DefaultValueHandling == DefaultValueHandling.Ignore || attribute.DefaultValueHandling == DefaultValueHandling.IgnoreAndPopulate)
                {
                    object? ignoredValue = defaultValue;
                    Type targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                    if (ignoredValue != null && targetType.IsEnum && !targetType.IsInstanceOfType(ignoredValue))
                    {
                        ignoredValue = Enum.ToObject(targetType, ignoredValue);
                    }
                    property.ShouldSerialize = (instance, value) => value != null && !Equals(value, ignoredValue);
                }

                if (property.Set != null)
                {
                    Action<object, object?> set = property.Set;
                    if (attribute.DefaultValueHandling == DefaultValueHandling.Populate || attribute.DefaultValueHandling == DefaultValueHandling.IgnoreAndPopulate)
                    {
                        if (defaultValue != null && !property.PropertyType.IsInstanceOfType(defaultValue))
                        {
                            Type targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                            defaultValue = targetType.IsEnum
                                ? Enum.ToObject(targetType, defaultValue)
                                : Convert.ChangeType(defaultValue, targetType, CultureInfo.InvariantCulture);
                        }

                        defaults.Add((set, defaultValue));
                    }

                    bool required = property.IsRequired;
                    property.Set = (instance, value) =>
                    {
                        if (value != null)
                        {
                            set(instance, value);
                        }
                        else if (required)
                        {
                            throw new JsonException($"Required property '{attribute.Name}' cannot be null.");
                        }
                    };
                }
            }

            if (defaults.Count != 0 && info.CreateObject != null)
            {
                Func<object> create = info.CreateObject;
                info.CreateObject = () =>
                {
                    object instance = create();
                    foreach (var item in defaults)
                    {
                        item.Set(instance, item.Value);
                    }
                    return instance;
                };
            }
        }
    }
}

// ----------------------------------------------------------------------
// @Namespace : Vgo.Core
// @Class     : VgoExtensions
// ----------------------------------------------------------------------
#nullable enable
namespace Vgo.Core
{
    using Vgo.Core.Serialization;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;

    /// <summary>
    /// VGO Extensions.
    /// </summary>
    [Serializable]
    public class VgoExtensions : KeyedCollection<string, ExModel>
    {
        #region Fields

        private readonly IVgoJsonSerializer? _Serializer;

        #endregion

        #region Constructors

        /// <summary>Create an extension collection.</summary>
        public VgoExtensions() { }

        /// <summary>Create an extension collection with a JSON serializer.</summary>
        public VgoExtensions(IVgoJsonSerializer serializer)
        {
            _Serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        }

        #endregion

        #region Protected Methods

        /// <summary>Gets the key for an item.</summary>
        protected override string GetKeyForItem(ExModel item)
        {
            return item.key;
        }

        #endregion

        #region Public Methods

        /// <summary>Adds a serialized extension.</summary>
        public void Add<T>(in string key, in T value, IVgoJsonSerializer? serializer = null)
        {
            IVgoJsonSerializer selected = serializer ?? _Serializer ?? throw new InvalidOperationException("A JSON serializer is required for VGO extensions.");
            Add(new ExModel(key, selected.SerializeJson(value)));
        }

        /// <summary>Gets a deserialized extension.</summary>
        public T GetValue<T>(in string key, IVgoJsonSerializer? serializer = null) where T : class, new()
        {
            IVgoJsonSerializer selected = serializer ?? _Serializer ?? throw new InvalidOperationException("A JSON serializer is required for VGO extensions.");
            return selected.DeserializeJson<T>(this[key].json) ?? throw new InvalidOperationException($"Extension '{key}' deserialized to null.");
        }

        /// <summary>Gets an extension if it exists.</summary>
        public T? GetValueOrDefault<T>(in string key, IVgoJsonSerializer? serializer = null) where T : class, new()
        {
            return Contains(key) ? GetValue<T>(key, serializer) : default;
        }

        /// <summary>Attempts to add an extension.</summary>
        public bool TryAdd<T>(in string key, in T value, IVgoJsonSerializer? serializer = null)
        {
            if (Contains(key))
            {
                return false;
            }

            Add(key, value, serializer);
            return true;
        }

        /// <summary>Attempts to get an extension.</summary>
        public bool TryGetValue<T>(in string key, out T? value, IVgoJsonSerializer? serializer = null) where T : class, new()
        {
            if (Contains(key))
            {
                value = GetValue<T>(key, serializer);
                return true;
            }

            value = default;
            return false;
        }

        /// <summary>Gets raw JSON values for serialization.</summary>
        public Dictionary<string, string> GetConverterDictionary()
        {
            var dictionary = new Dictionary<string, string>();
            foreach (ExModel item in Items)
            {
                dictionary.Add(item.key, item.json);
            }
            return dictionary;
        }

        /// <summary>Adds raw JSON values during deserialization.</summary>
        public void SetConverterDictionary(IDictionary<string, string>? values)
        {
            if (values == null)
            {
                return;
            }

            foreach (var item in values)
            {
                Add(new ExModel(item.Key, item.Value));
            }
        }

        #endregion
    }
}

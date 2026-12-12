using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.Mvc
{
	/// <summary>Represents the base class for value providers whose values come from a collection that implements the <see cref="T:System.Collections.Generic.IDictionary`2" /> interface.</summary>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x02000083 RID: 131
	public class DictionaryValueProvider<TValue> : IEnumerableValueProvider, IValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.DictionaryValueProvider`1" /> class.</summary>
		/// <param name="dictionary">The name/value pairs that are used to initialize the value provider.</param>
		/// <param name="culture">Information about a specific culture, such as the names of the culture, the writing system, and the calendar used.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="dictionary" /> parameter is null.</exception>
		// Token: 0x060003E4 RID: 996 RVA: 0x0000BA4C File Offset: 0x00009C4C
		public DictionaryValueProvider(IDictionary<string, TValue> dictionary, CultureInfo culture)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			foreach (KeyValuePair<string, TValue> keyValuePair in dictionary)
			{
				object obj = keyValuePair.Value;
				string text = Convert.ToString(obj, culture);
				this._values[keyValuePair.Key] = new ValueProviderResult(obj, text, culture);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000BAE0 File Offset: 0x00009CE0
		private PrefixContainer PrefixContainer
		{
			get
			{
				if (this._prefixContainer == null)
				{
					this._prefixContainer = new PrefixContainer(this._values.Keys);
				}
				return this._prefixContainer;
			}
		}

		/// <summary>Determines whether the collection contains the specified prefix.</summary>
		/// <returns>true if the collection contains the specified prefix; otherwise, false.</returns>
		/// <param name="prefix">The prefix to search for.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="prefix" /> parameter is null.</exception>
		// Token: 0x060003E6 RID: 998 RVA: 0x0000BB06 File Offset: 0x00009D06
		public virtual bool ContainsPrefix(string prefix)
		{
			return this.PrefixContainer.ContainsPrefix(prefix);
		}

		/// <summary>Returns a value object using the specified key and controller context.</summary>
		/// <returns>The value object for the specified key.</returns>
		/// <param name="key">The key of the value object to retrieve.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is null.</exception>
		// Token: 0x060003E7 RID: 999 RVA: 0x0000BB14 File Offset: 0x00009D14
		public virtual ValueProviderResult GetValue(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ValueProviderResult valueProviderResult;
			this._values.TryGetValue(key, out valueProviderResult);
			return valueProviderResult;
		}

		/// <summary>Gets the keys from the prefix.</summary>
		/// <returns>The keys from the prefix.</returns>
		/// <param name="prefix">the prefix.</param>
		// Token: 0x060003E8 RID: 1000 RVA: 0x0000BB3F File Offset: 0x00009D3F
		public virtual IDictionary<string, string> GetKeysFromPrefix(string prefix)
		{
			return this.PrefixContainer.GetKeysFromPrefix(prefix);
		}

		// Token: 0x0400010E RID: 270
		private PrefixContainer _prefixContainer;

		// Token: 0x0400010F RID: 271
		private readonly Dictionary<string, ValueProviderResult> _values = new Dictionary<string, ValueProviderResult>(StringComparer.OrdinalIgnoreCase);
	}
}

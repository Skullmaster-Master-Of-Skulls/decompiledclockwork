using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.ModelBinding
{
	/// <summary>Represents the base class for value providers whose values come from a collection that implements the <see cref="T:System.Collections.Generic.IDictionary`2" /> interface.</summary>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x0200064C RID: 1612
	public class DictionaryValueProvider<TValue> : IValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.DictionaryValueProvider`1" /> class.</summary>
		/// <param name="dictionary">The dictionary.</param>
		/// <param name="culture">The culture information.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="dictionary" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06004F89 RID: 20361 RVA: 0x001142E6 File Offset: 0x001124E6
		public DictionaryValueProvider(IDictionary<string, TValue> dictionary, CultureInfo culture)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this._prefixes = new PrefixContainer(dictionary.Keys);
			this.AddValues(dictionary, culture);
		}

		// Token: 0x06004F8A RID: 20362 RVA: 0x00114328 File Offset: 0x00112528
		private void AddValues(IDictionary<string, TValue> dictionary, CultureInfo culture)
		{
			foreach (KeyValuePair<string, TValue> keyValuePair in dictionary)
			{
				object obj = keyValuePair.Value;
				string text = Convert.ToString(obj, culture);
				this._values[keyValuePair.Key] = new ValueProviderResult(obj, text, culture);
			}
		}

		/// <summary>Returns a value that indicates whether the dictionary contains the specified prefix.</summary>
		/// <param name="prefix">The prefix.</param>
		/// <returns>
		///     <see langword="true" /> if the dictionary contains the specified prefix; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004F8B RID: 20363 RVA: 0x00114398 File Offset: 0x00112598
		public virtual bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			return this._prefixes.ContainsPrefix(prefix);
		}

		/// <summary>Retrieves a value object using the specified key.</summary>
		/// <param name="key">The key.</param>
		/// <returns>The value object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06004F8C RID: 20364 RVA: 0x001143B4 File Offset: 0x001125B4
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

		// Token: 0x04002A85 RID: 10885
		private readonly PrefixContainer _prefixes;

		// Token: 0x04002A86 RID: 10886
		private readonly Dictionary<string, ValueProviderResult> _values = new Dictionary<string, ValueProviderResult>(StringComparer.OrdinalIgnoreCase);
	}
}

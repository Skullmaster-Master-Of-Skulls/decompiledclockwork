using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace System.Web.ModelBinding
{
	/// <summary>Represents the base class for value providers whose values come from a name/value collection.</summary>
	// Token: 0x02000663 RID: 1635
	public class NameValueCollectionValueProvider : IValueProvider, IUnvalidatedValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.NameValueCollectionValueProvider" /> class by using a collection and culture information.</summary>
		/// <param name="collection">The collection.</param>
		/// <param name="culture">The culture information.</param>
		// Token: 0x06005031 RID: 20529 RVA: 0x00114EE9 File Offset: 0x001130E9
		public NameValueCollectionValueProvider(NameValueCollection collection, CultureInfo culture)
			: this(collection, null, culture)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.NameValueCollectionValueProvider" /> class by using a collection, an unvalidated version of the collection, and culture information.</summary>
		/// <param name="collection">The collection.</param>
		/// <param name="unvalidatedCollection">The unvalidated collection.</param>
		/// <param name="culture">The culture information.</param>
		// Token: 0x06005032 RID: 20530 RVA: 0x00114EF4 File Offset: 0x001130F4
		public NameValueCollectionValueProvider(NameValueCollection collection, NameValueCollection unvalidatedCollection, CultureInfo culture)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this._culture = culture;
			this._prefixes = new PrefixContainer(collection.Keys.Cast<string>());
			this._validatedCollection = collection;
			this._unvalidatedCollection = unvalidatedCollection ?? collection;
			foreach (object obj in collection)
			{
				string text = (string)obj;
				if (text != null)
				{
					this._values[text] = new NameValueCollectionValueProvider.ValueProviderResultPlaceholder(text, this);
				}
			}
		}

		/// <summary>Returns a value that indicates whether the value provider contains the specified prefix.</summary>
		/// <param name="prefix">The prefix.</param>
		/// <returns>
		///     <see langword="true" /> if the value provider contains the specified prefix; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005033 RID: 20531 RVA: 0x00114FAC File Offset: 0x001131AC
		public virtual bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			return this._prefixes.ContainsPrefix(prefix);
		}

		/// <summary>Returns the value for the specified key.</summary>
		/// <param name="key">The key.</param>
		/// <returns>The value for the specified key.</returns>
		// Token: 0x06005034 RID: 20532 RVA: 0x00114FC8 File Offset: 0x001131C8
		public virtual ValueProviderResult GetValue(string key)
		{
			return this.GetValue(key, false);
		}

		/// <summary>Returns the value for the specified key and optionally enables the caller to specify whether request validation should be skipped.</summary>
		/// <param name="key">The key.</param>
		/// <param name="skipValidation">
		///       <see langword="true" /> to skip validation; otherwise, <see langword="false" />. </param>
		/// <returns>The value for the specified key.</returns>
		// Token: 0x06005035 RID: 20533 RVA: 0x00114FD4 File Offset: 0x001131D4
		public virtual ValueProviderResult GetValue(string key, bool skipValidation)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			NameValueCollectionValueProvider.ValueProviderResultPlaceholder valueProviderResultPlaceholder;
			this._values.TryGetValue(key, out valueProviderResultPlaceholder);
			if (valueProviderResultPlaceholder == null)
			{
				return null;
			}
			if (!skipValidation)
			{
				return valueProviderResultPlaceholder.ValidatedResult;
			}
			return valueProviderResultPlaceholder.UnvalidatedResult;
		}

		// Token: 0x04002AB4 RID: 10932
		private readonly CultureInfo _culture;

		// Token: 0x04002AB5 RID: 10933
		private readonly PrefixContainer _prefixes;

		// Token: 0x04002AB6 RID: 10934
		private readonly Dictionary<string, NameValueCollectionValueProvider.ValueProviderResultPlaceholder> _values = new Dictionary<string, NameValueCollectionValueProvider.ValueProviderResultPlaceholder>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04002AB7 RID: 10935
		private readonly NameValueCollection _validatedCollection;

		// Token: 0x04002AB8 RID: 10936
		private readonly NameValueCollection _unvalidatedCollection;

		// Token: 0x02000A2C RID: 2604
		private sealed class ValueProviderResultPlaceholder
		{
			// Token: 0x06006E40 RID: 28224 RVA: 0x001892CC File Offset: 0x001874CC
			public ValueProviderResultPlaceholder(string key, NameValueCollectionValueProvider valueProvider)
			{
				this._validatedResultAccessor = () => NameValueCollectionValueProvider.ValueProviderResultPlaceholder.GetResultFromCollection(key, valueProvider, true);
				this._unvalidatedResultAccessor = () => NameValueCollectionValueProvider.ValueProviderResultPlaceholder.GetResultFromCollection(key, valueProvider, false);
			}

			// Token: 0x06006E41 RID: 28225 RVA: 0x00189318 File Offset: 0x00187518
			private static ValueProviderResult GetResultFromCollection(string key, NameValueCollectionValueProvider valueProvider, bool useValidatedCollection)
			{
				NameValueCollection nameValueCollection = (useValidatedCollection ? valueProvider._validatedCollection : valueProvider._unvalidatedCollection);
				string[] values = nameValueCollection.GetValues(key);
				string text = nameValueCollection[key];
				return new ValueProviderResult(values, text, valueProvider._culture);
			}

			// Token: 0x17001E33 RID: 7731
			// (get) Token: 0x06006E42 RID: 28226 RVA: 0x00189354 File Offset: 0x00187554
			public ValueProviderResult ValidatedResult
			{
				get
				{
					return LazyInitializer.EnsureInitialized<ValueProviderResult>(ref this._validatedResult, this._validatedResultAccessor);
				}
			}

			// Token: 0x17001E34 RID: 7732
			// (get) Token: 0x06006E43 RID: 28227 RVA: 0x00189367 File Offset: 0x00187567
			public ValueProviderResult UnvalidatedResult
			{
				get
				{
					return LazyInitializer.EnsureInitialized<ValueProviderResult>(ref this._unvalidatedResult, this._unvalidatedResultAccessor);
				}
			}

			// Token: 0x04003ACA RID: 15050
			private readonly Func<ValueProviderResult> _validatedResultAccessor;

			// Token: 0x04003ACB RID: 15051
			private readonly Func<ValueProviderResult> _unvalidatedResultAccessor;

			// Token: 0x04003ACC RID: 15052
			private ValueProviderResult _validatedResult;

			// Token: 0x04003ACD RID: 15053
			private ValueProviderResult _unvalidatedResult;
		}
	}
}

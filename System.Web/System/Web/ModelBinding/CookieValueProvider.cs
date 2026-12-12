using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a value provider for cookie values.</summary>
	// Token: 0x02000623 RID: 1571
	public sealed class CookieValueProvider : IValueProvider, IUnvalidatedValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.CookieValueProvider" /> class.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		// Token: 0x06004EB8 RID: 20152 RVA: 0x00111D93 File Offset: 0x0010FF93
		public CookieValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
			: this(modelBindingExecutionContext, modelBindingExecutionContext.HttpContext.Request.Unvalidated)
		{
		}

		// Token: 0x06004EB9 RID: 20153 RVA: 0x00111DAC File Offset: 0x0010FFAC
		internal CookieValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, UnvalidatedRequestValuesBase unvalidatedValues)
			: this(modelBindingExecutionContext.HttpContext.Request.Cookies, unvalidatedValues.Cookies, CultureInfo.CurrentCulture)
		{
		}

		// Token: 0x06004EBA RID: 20154 RVA: 0x00111DD0 File Offset: 0x0010FFD0
		internal CookieValueProvider(HttpCookieCollection collection, HttpCookieCollection unvalidatedCollection, CultureInfo culture)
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
					this._values[text] = new CookieValueProvider.ValueProviderResultPlaceholder(text, this);
				}
			}
		}

		/// <summary>Returns a value that indicates whether the cookie collection contains the specified prefix.</summary>
		/// <param name="prefix">The prefix.</param>
		/// <returns>
		///     <see langword="true" /> if the cookie collection contains the specified prefix; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004EBB RID: 20155 RVA: 0x00111E88 File Offset: 0x00110088
		public bool ContainsPrefix(string prefix)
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
		// Token: 0x06004EBC RID: 20156 RVA: 0x00111EA4 File Offset: 0x001100A4
		public ValueProviderResult GetValue(string key)
		{
			return this.GetValue(key, false);
		}

		/// <summary>Retrieves a value object using the specified key and a parameter that specifies whether validation should be skipped.</summary>
		/// <param name="key">The key.</param>
		/// <param name="skipValidation">
		///       <see langword="true" /> to skip validation; otherwise, <see langword="false" />.</param>
		/// <returns>The value object.</returns>
		// Token: 0x06004EBD RID: 20157 RVA: 0x00111EB0 File Offset: 0x001100B0
		public ValueProviderResult GetValue(string key, bool skipValidation)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			CookieValueProvider.ValueProviderResultPlaceholder valueProviderResultPlaceholder;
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

		// Token: 0x04002A47 RID: 10823
		private readonly CultureInfo _culture;

		// Token: 0x04002A48 RID: 10824
		private readonly PrefixContainer _prefixes;

		// Token: 0x04002A49 RID: 10825
		private readonly Dictionary<string, CookieValueProvider.ValueProviderResultPlaceholder> _values = new Dictionary<string, CookieValueProvider.ValueProviderResultPlaceholder>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04002A4A RID: 10826
		private readonly HttpCookieCollection _validatedCollection;

		// Token: 0x04002A4B RID: 10827
		private readonly HttpCookieCollection _unvalidatedCollection;

		// Token: 0x02000A12 RID: 2578
		private sealed class ValueProviderResultPlaceholder
		{
			// Token: 0x06006DD8 RID: 28120 RVA: 0x001888B0 File Offset: 0x00186AB0
			public ValueProviderResultPlaceholder(string key, CookieValueProvider valueProvider)
			{
				this._validatedResultAccessor = () => CookieValueProvider.ValueProviderResultPlaceholder.GetResultFromCollection(key, valueProvider, true);
				this._unvalidatedResultAccessor = () => CookieValueProvider.ValueProviderResultPlaceholder.GetResultFromCollection(key, valueProvider, false);
			}

			// Token: 0x06006DD9 RID: 28121 RVA: 0x001888FC File Offset: 0x00186AFC
			private static ValueProviderResult GetResultFromCollection(string key, CookieValueProvider valueProvider, bool useValidatedCollection)
			{
				HttpCookieCollection httpCookieCollection = (useValidatedCollection ? valueProvider._validatedCollection : valueProvider._unvalidatedCollection);
				string value = httpCookieCollection[key].Value;
				return new ValueProviderResult(value, value, valueProvider._culture);
			}

			// Token: 0x17001E29 RID: 7721
			// (get) Token: 0x06006DDA RID: 28122 RVA: 0x00188935 File Offset: 0x00186B35
			public ValueProviderResult ValidatedResult
			{
				get
				{
					return LazyInitializer.EnsureInitialized<ValueProviderResult>(ref this._validatedResult, this._validatedResultAccessor);
				}
			}

			// Token: 0x17001E2A RID: 7722
			// (get) Token: 0x06006DDB RID: 28123 RVA: 0x00188948 File Offset: 0x00186B48
			public ValueProviderResult UnvalidatedResult
			{
				get
				{
					return LazyInitializer.EnsureInitialized<ValueProviderResult>(ref this._unvalidatedResult, this._unvalidatedResultAccessor);
				}
			}

			// Token: 0x04003A88 RID: 14984
			private readonly Func<ValueProviderResult> _validatedResultAccessor;

			// Token: 0x04003A89 RID: 14985
			private readonly Func<ValueProviderResult> _unvalidatedResultAccessor;

			// Token: 0x04003A8A RID: 14986
			private ValueProviderResult _validatedResult;

			// Token: 0x04003A8B RID: 14987
			private ValueProviderResult _unvalidatedResult;
		}
	}
}

using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	/// <summary>Represents a value provider for single key/value lookups.</summary>
	// Token: 0x02000689 RID: 1673
	public abstract class SimpleValueProvider : IValueProvider
	{
		/// <summary>Gets the execution context.</summary>
		/// <returns>The execution context.</returns>
		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x06005102 RID: 20738 RVA: 0x001170F0 File Offset: 0x001152F0
		// (set) Token: 0x06005103 RID: 20739 RVA: 0x001170F8 File Offset: 0x001152F8
		private protected ModelBindingExecutionContext ModelBindingExecutionContext { protected get; private set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.SimpleValueProvider" /> class by using the specified execution context.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		// Token: 0x06005104 RID: 20740 RVA: 0x00117101 File Offset: 0x00115301
		protected SimpleValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
			: this(modelBindingExecutionContext, CultureInfo.CurrentCulture)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.SimpleValueProvider" /> class by using the specified execution context and culture information.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <param name="cultureInfo">The culture information.</param>
		// Token: 0x06005105 RID: 20741 RVA: 0x0011710F File Offset: 0x0011530F
		protected SimpleValueProvider(ModelBindingExecutionContext modelBindingExecutionContext, CultureInfo cultureInfo)
		{
			this.ModelBindingExecutionContext = modelBindingExecutionContext;
			this._cultureInfo = cultureInfo;
		}

		/// <summary>Gets a value that indicates whether the value provider contains the specified prefix.</summary>
		/// <param name="prefix">The prefix.</param>
		/// <returns>
		///     <see langword="true" /> if the value provider contains the specified prefix; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="prefix" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06005106 RID: 20742 RVA: 0x00117125 File Offset: 0x00115325
		public virtual bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			return this.FetchValue(prefix) != null;
		}

		/// <summary>Calls the <see cref="M:System.Web.ModelBinding.SimpleValueProvider.FetchValue(System.String)" /> method and then uses the returned value to instantiate a new instance of the <see cref="T:System.Web.ModelBinding.ValueProviderResult" /> class.</summary>
		/// <param name="key">The key of the value to retrieve.</param>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="key" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06005107 RID: 20743 RVA: 0x00117140 File Offset: 0x00115340
		public virtual ValueProviderResult GetValue(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			object obj = this.FetchValue(key);
			if (obj == null)
			{
				return null;
			}
			string text = Convert.ToString(obj, this._cultureInfo);
			return new ValueProviderResult(obj, text, this._cultureInfo);
		}

		/// <summary>When implemented in a derived class, returns the value for the specified key.</summary>
		/// <param name="key">The key of the value to retrieve.</param>
		/// <returns>The value.</returns>
		// Token: 0x06005108 RID: 20744
		protected abstract object FetchValue(string key);

		// Token: 0x04002ADD RID: 10973
		private CultureInfo _cultureInfo;
	}
}

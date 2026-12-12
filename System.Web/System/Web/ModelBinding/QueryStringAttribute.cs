using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents an attribute that specifies that model binding values are provided by a query string value.</summary>
	// Token: 0x02000665 RID: 1637
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class QueryStringAttribute : ValueProviderSourceAttribute, IUnvalidatedValueProviderSource, IValueProviderSource
	{
		/// <summary>Gets the key of the query string value.</summary>
		/// <returns>The key of the query string value.</returns>
		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06005038 RID: 20536 RVA: 0x0011504F File Offset: 0x0011324F
		// (set) Token: 0x06005039 RID: 20537 RVA: 0x00115057 File Offset: 0x00113257
		public string Key { get; private set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.QueryStringAttribute" /> class.</summary>
		// Token: 0x0600503A RID: 20538 RVA: 0x00115060 File Offset: 0x00113260
		public QueryStringAttribute()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.QueryStringAttribute" /> class using the specified query string key.</summary>
		/// <param name="key">The key.</param>
		// Token: 0x0600503B RID: 20539 RVA: 0x00115069 File Offset: 0x00113269
		public QueryStringAttribute(string key)
		{
			this.Key = key;
		}

		/// <summary>Returns the value provider.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <returns>The value provider.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelBindingExecutionContext" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600503C RID: 20540 RVA: 0x0011507F File Offset: 0x0011327F
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new QueryStringValueProvider(modelBindingExecutionContext);
		}

		/// <summary>Returns the name of the model.</summary>
		/// <returns>The name of the model.</returns>
		// Token: 0x0600503D RID: 20541 RVA: 0x00115095 File Offset: 0x00113295
		public override string GetModelName()
		{
			return this.Key;
		}

		/// <summary>Gets or sets a value that indicates whether query string values are validated.</summary>
		/// <returns>
		///     <see langword="true" /> if query string values are validated; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x0600503E RID: 20542 RVA: 0x0011509D File Offset: 0x0011329D
		// (set) Token: 0x0600503F RID: 20543 RVA: 0x001150A5 File Offset: 0x001132A5
		public bool ValidateInput
		{
			get
			{
				return this._validateInput;
			}
			set
			{
				this._validateInput = value;
			}
		}

		// Token: 0x04002AB9 RID: 10937
		private bool _validateInput = true;
	}
}

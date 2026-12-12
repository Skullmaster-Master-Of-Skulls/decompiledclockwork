using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents an attribute that specifies that the values for model binding are provided by a cookie.</summary>
	// Token: 0x0200063A RID: 1594
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class CookieAttribute : ValueProviderSourceAttribute, IUnvalidatedValueProviderSource, IValueProviderSource
	{
		/// <summary>Gets the name of the cookie.</summary>
		/// <returns>The name of the cookie.</returns>
		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x06004F0A RID: 20234 RVA: 0x00112B4B File Offset: 0x00110D4B
		// (set) Token: 0x06004F0B RID: 20235 RVA: 0x00112B53 File Offset: 0x00110D53
		public string Name { get; private set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.CookieAttribute" /> class.</summary>
		// Token: 0x06004F0C RID: 20236 RVA: 0x00112B5C File Offset: 0x00110D5C
		public CookieAttribute()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.CookieAttribute" /> class using the specified cookie name.</summary>
		/// <param name="name">The name of the cookie.</param>
		// Token: 0x06004F0D RID: 20237 RVA: 0x00112B65 File Offset: 0x00110D65
		public CookieAttribute(string name)
		{
			this.Name = name;
		}

		/// <summary>Returns the value provider.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <returns>The value provider.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelBindingExecutionContext" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06004F0E RID: 20238 RVA: 0x00112B7B File Offset: 0x00110D7B
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new CookieValueProvider(modelBindingExecutionContext);
		}

		/// <summary>Returns the model name.</summary>
		/// <returns>The model name.</returns>
		// Token: 0x06004F0F RID: 20239 RVA: 0x00112B91 File Offset: 0x00110D91
		public override string GetModelName()
		{
			return this.Name;
		}

		/// <summary>Gets or sets a value that specifies whether cookie values should be validated.</summary>
		/// <returns>
		///     <see langword="true" /> if cookie values are validated; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x06004F10 RID: 20240 RVA: 0x00112B99 File Offset: 0x00110D99
		// (set) Token: 0x06004F11 RID: 20241 RVA: 0x00112BA1 File Offset: 0x00110DA1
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

		// Token: 0x04002A5E RID: 10846
		private bool _validateInput = true;
	}
}

using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents an attribute that specifies that values for model binding are provided by a form field.</summary>
	// Token: 0x0200064F RID: 1615
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class FormAttribute : ValueProviderSourceAttribute, IUnvalidatedValueProviderSource, IValueProviderSource
	{
		/// <summary>Gets the name of the form field.</summary>
		/// <returns>The name of the form field.</returns>
		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x06004F91 RID: 20369 RVA: 0x00114429 File Offset: 0x00112629
		// (set) Token: 0x06004F92 RID: 20370 RVA: 0x00114431 File Offset: 0x00112631
		public string FieldName { get; private set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.FormAttribute" /> class.</summary>
		// Token: 0x06004F93 RID: 20371 RVA: 0x0011443A File Offset: 0x0011263A
		public FormAttribute()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.FormAttribute" /> class using the specified form field name.</summary>
		/// <param name="fieldName">The name of the form field.</param>
		// Token: 0x06004F94 RID: 20372 RVA: 0x00114443 File Offset: 0x00112643
		public FormAttribute(string fieldName)
		{
			this.FieldName = fieldName;
		}

		/// <summary>Gets the value provider.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <returns>The value provider.</returns>
		// Token: 0x06004F95 RID: 20373 RVA: 0x00114459 File Offset: 0x00112659
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new FormValueProvider(modelBindingExecutionContext);
		}

		/// <summary>Gets the model name.</summary>
		/// <returns>The model name.</returns>
		// Token: 0x06004F96 RID: 20374 RVA: 0x0011446F File Offset: 0x0011266F
		public override string GetModelName()
		{
			return this.FieldName;
		}

		/// <summary>Gets or sets a value that indicates whether the form data is validated.</summary>
		/// <returns>
		///     <see langword="true" /> if the form data is validated; otherwise, <see langword="false" />.</returns>
		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x06004F97 RID: 20375 RVA: 0x00114477 File Offset: 0x00112677
		// (set) Token: 0x06004F98 RID: 20376 RVA: 0x0011447F File Offset: 0x0011267F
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

		// Token: 0x04002A87 RID: 10887
		private bool _validateInput = true;
	}
}

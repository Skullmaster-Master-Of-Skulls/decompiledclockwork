using System;

namespace System.Web.ModelBinding
{
	/// <summary>Represents an attribute that specifies that values for model binding are provided by a control.</summary>
	// Token: 0x02000638 RID: 1592
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class ControlAttribute : ValueProviderSourceAttribute
	{
		/// <summary>Gets the control ID.</summary>
		/// <returns>The control ID.</returns>
		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06004EFD RID: 20221 RVA: 0x00112A11 File Offset: 0x00110C11
		// (set) Token: 0x06004EFE RID: 20222 RVA: 0x00112A19 File Offset: 0x00110C19
		public string ControlID { get; private set; }

		/// <summary>Gets the property name.</summary>
		/// <returns>The property name.</returns>
		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06004EFF RID: 20223 RVA: 0x00112A22 File Offset: 0x00110C22
		// (set) Token: 0x06004F00 RID: 20224 RVA: 0x00112A2A File Offset: 0x00110C2A
		public string PropertyName { get; private set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ControlAttribute" /> class.</summary>
		// Token: 0x06004F01 RID: 20225 RVA: 0x00112A33 File Offset: 0x00110C33
		public ControlAttribute()
			: this(null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ControlAttribute" /> class using the specified control ID.</summary>
		/// <param name="controlID">The control ID.</param>
		// Token: 0x06004F02 RID: 20226 RVA: 0x00112A3D File Offset: 0x00110C3D
		public ControlAttribute(string controlID)
			: this(controlID, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.ModelBinding.ControlAttribute" /> class using the specified control ID and property name.</summary>
		/// <param name="controlID">The control ID.</param>
		/// <param name="propertyName">The property name.</param>
		// Token: 0x06004F03 RID: 20227 RVA: 0x00112A47 File Offset: 0x00110C47
		public ControlAttribute(string controlID, string propertyName)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		/// <summary>Gets the value provider.</summary>
		/// <param name="modelBindingExecutionContext">The execution context.</param>
		/// <returns>The value provider.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="modelBindingExecutionContext" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06004F04 RID: 20228 RVA: 0x00112A5D File Offset: 0x00110C5D
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new ControlValueProvider(modelBindingExecutionContext, this.PropertyName);
		}

		/// <summary>Gets the model name.</summary>
		/// <returns>The model name.</returns>
		// Token: 0x06004F05 RID: 20229 RVA: 0x00112A79 File Offset: 0x00110C79
		public override string GetModelName()
		{
			return this.ControlID;
		}
	}
}

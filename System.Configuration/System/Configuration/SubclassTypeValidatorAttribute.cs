using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to perform validation on a configuration property. This class cannot be inherited.</summary>
	// Token: 0x02000094 RID: 148
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class SubclassTypeValidatorAttribute : ConfigurationValidatorAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SubclassTypeValidatorAttribute" /> class.</summary>
		/// <param name="baseClass">The base class type.</param>
		// Token: 0x060005FB RID: 1531 RVA: 0x0001CBFA File Offset: 0x0001ADFA
		public SubclassTypeValidatorAttribute(Type baseClass)
		{
			this._baseClass = baseClass;
		}

		/// <summary>Gets the validator attribute instance.</summary>
		/// <returns>The current <see cref="T:System.Configuration.ConfigurationValidatorBase" /> instance.</returns>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001CC09 File Offset: 0x0001AE09
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new SubclassTypeValidator(this._baseClass);
			}
		}

		/// <summary>Gets the base type of the object being validated.</summary>
		/// <returns>The base type of the object being validated.</returns>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0001CC16 File Offset: 0x0001AE16
		public Type BaseClass
		{
			get
			{
				return this._baseClass;
			}
		}

		// Token: 0x04000352 RID: 850
		private Type _baseClass;
	}
}

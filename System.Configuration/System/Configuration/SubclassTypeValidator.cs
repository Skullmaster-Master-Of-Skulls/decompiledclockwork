using System;

namespace System.Configuration
{
	/// <summary>Validates that an object is a derived class of a specified type.</summary>
	// Token: 0x02000093 RID: 147
	public sealed class SubclassTypeValidator : ConfigurationValidatorBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.SubclassTypeValidator" /> class.</summary>
		/// <param name="baseClass">The base class to validate against.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="baseClass" /> is <see langword="null" />.</exception>
		// Token: 0x060005F8 RID: 1528 RVA: 0x0001CB57 File Offset: 0x0001AD57
		public SubclassTypeValidator(Type baseClass)
		{
			if (baseClass == null)
			{
				throw new ArgumentNullException("baseClass");
			}
			this._base = baseClass;
		}

		/// <summary>Determines whether an object can be validated based on type.</summary>
		/// <param name="type">The object type.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="type" /> parameter matches a type that can be validated; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005F9 RID: 1529 RVA: 0x0001CB7A File Offset: 0x0001AD7A
		public override bool CanValidate(Type type)
		{
			return type == typeof(Type);
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The object value.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="value" /> is not of a <see cref="T:System.Type" /> that can be derived from <paramref name="baseClass" /> as defined in the constructor.</exception>
		// Token: 0x060005FA RID: 1530 RVA: 0x0001CB8C File Offset: 0x0001AD8C
		public override void Validate(object value)
		{
			if (value == null)
			{
				return;
			}
			if (!(value is Type))
			{
				ValidatorUtils.HelperParamValidation(value, typeof(Type));
			}
			if (!this._base.IsAssignableFrom((Type)value))
			{
				throw new ArgumentException(SR.GetString("Subclass_validator_error", new object[]
				{
					((Type)value).FullName,
					this._base.FullName
				}));
			}
		}

		// Token: 0x04000351 RID: 849
		private Type _base;
	}
}

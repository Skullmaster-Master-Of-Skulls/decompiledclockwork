using System;

namespace System.Configuration
{
	/// <summary>Serves as the base class for the <see cref="N:System.Configuration" /> validator attribute types.</summary>
	// Token: 0x0200003D RID: 61
	[AttributeUsage(AttributeTargets.Property)]
	public class ConfigurationValidatorAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationValidatorAttribute" /> class.</summary>
		// Token: 0x060002D3 RID: 723 RVA: 0x00012047 File Offset: 0x00010247
		protected ConfigurationValidatorAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationValidatorAttribute" /> class using the specified validator type.</summary>
		/// <param name="validator">The validator type to use when creating an instance of <see cref="T:System.Configuration.ConfigurationValidatorAttribute" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="validator" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="validator" /> is not derived from <see cref="T:System.Configuration.ConfigurationValidatorBase" />.</exception>
		// Token: 0x060002D4 RID: 724 RVA: 0x00012050 File Offset: 0x00010250
		public ConfigurationValidatorAttribute(Type validator)
		{
			if (validator == null)
			{
				throw new ArgumentNullException("validator");
			}
			if (!typeof(ConfigurationValidatorBase).IsAssignableFrom(validator))
			{
				throw new ArgumentException(SR.GetString("Validator_Attribute_param_not_validator", new object[] { "ConfigurationValidatorBase" }));
			}
			this._validator = validator;
		}

		/// <summary>Gets the validator attribute instance.</summary>
		/// <returns>The current <see cref="T:System.Configuration.ConfigurationValidatorBase" />.</returns>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x000120AE File Offset: 0x000102AE
		public virtual ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return (ConfigurationValidatorBase)TypeUtil.CreateInstanceRestricted(this._declaringType, this._validator);
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000120C6 File Offset: 0x000102C6
		internal void SetDeclaringType(Type declaringType)
		{
			if (declaringType == null)
			{
				return;
			}
			if (this._declaringType == null)
			{
				this._declaringType = declaringType;
				return;
			}
			this._declaringType != declaringType;
		}

		/// <summary>Gets the type of the validator attribute.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the current validator attribute instance.</returns>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x000120F5 File Offset: 0x000102F5
		public Type ValidatorType
		{
			get
			{
				return this._validator;
			}
		}

		// Token: 0x04000218 RID: 536
		internal Type _declaringType;

		// Token: 0x04000219 RID: 537
		private readonly Type _validator;
	}
}

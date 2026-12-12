using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to perform string validation on a configuration property. This class cannot be inherited.</summary>
	// Token: 0x02000092 RID: 146
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class StringValidatorAttribute : ConfigurationValidatorAttribute
	{
		/// <summary>Gets an instance of the <see cref="T:System.Configuration.StringValidator" /> class.</summary>
		/// <returns>A current <see cref="T:System.Configuration.StringValidator" /> settings in a <see cref="T:System.Configuration.ConfigurationValidatorBase" /> validator instance.</returns>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0001CACF File Offset: 0x0001ACCF
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new StringValidator(this._minLength, this._maxLength, this._invalidChars);
			}
		}

		/// <summary>Gets or sets the minimum allowed value for the string to assign to the property.</summary>
		/// <returns>An integer that indicates the allowed minimum length for the string to assign to the property.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is greater than <see cref="P:System.Configuration.StringValidatorAttribute.MaxLength" />.</exception>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0001CAE8 File Offset: 0x0001ACE8
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x0001CAF0 File Offset: 0x0001ACF0
		public int MinLength
		{
			get
			{
				return this._minLength;
			}
			set
			{
				if (this._maxLength < value)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Validator_min_greater_than_max"));
				}
				this._minLength = value;
			}
		}

		/// <summary>Gets or sets the maximum length allowed for the string to assign to the property.</summary>
		/// <returns>An integer that indicates the maximum allowed length for the string to assign to the property.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than <see cref="P:System.Configuration.StringValidatorAttribute.MinLength" />.</exception>
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0001CB17 File Offset: 0x0001AD17
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0001CB1F File Offset: 0x0001AD1F
		public int MaxLength
		{
			get
			{
				return this._maxLength;
			}
			set
			{
				if (this._minLength > value)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Validator_min_greater_than_max"));
				}
				this._maxLength = value;
			}
		}

		/// <summary>Gets or sets the invalid characters for the property.</summary>
		/// <returns>The string that contains the set of characters that are not allowed for the property.</returns>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0001CB46 File Offset: 0x0001AD46
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0001CB4E File Offset: 0x0001AD4E
		public string InvalidCharacters
		{
			get
			{
				return this._invalidChars;
			}
			set
			{
				this._invalidChars = value;
			}
		}

		// Token: 0x0400034E RID: 846
		private int _minLength;

		// Token: 0x0400034F RID: 847
		private int _maxLength = int.MaxValue;

		// Token: 0x04000350 RID: 848
		private string _invalidChars;
	}
}

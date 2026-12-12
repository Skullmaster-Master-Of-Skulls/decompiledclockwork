using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to perform integer validation on a configuration property. This class cannot be inherited.</summary>
	// Token: 0x02000066 RID: 102
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class IntegerValidatorAttribute : ConfigurationValidatorAttribute
	{
		/// <summary>Gets an instance of the <see cref="T:System.Configuration.IntegerValidator" /> class.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationValidatorBase" /> validator instance.</returns>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0001413C File Offset: 0x0001233C
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new IntegerValidator(this._min, this._max, this._excludeRange);
			}
		}

		/// <summary>Gets or sets the minimum value allowed for the property.</summary>
		/// <returns>An integer that indicates the allowed minimum value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is greater than <see cref="P:System.Configuration.IntegerValidatorAttribute.MaxValue" />.</exception>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00014155 File Offset: 0x00012355
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x0001415D File Offset: 0x0001235D
		public int MinValue
		{
			get
			{
				return this._min;
			}
			set
			{
				if (this._max < value)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Validator_min_greater_than_max"));
				}
				this._min = value;
			}
		}

		/// <summary>Gets or sets the maximum value allowed for the property.</summary>
		/// <returns>An integer that indicates the allowed maximum value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than <see cref="P:System.Configuration.IntegerValidatorAttribute.MinValue" />.</exception>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00014184 File Offset: 0x00012384
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0001418C File Offset: 0x0001238C
		public int MaxValue
		{
			get
			{
				return this._max;
			}
			set
			{
				if (this._min > value)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Validator_min_greater_than_max"));
				}
				this._max = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to include or exclude the integers in the range defined by the <see cref="P:System.Configuration.IntegerValidatorAttribute.MinValue" /> and <see cref="P:System.Configuration.IntegerValidatorAttribute.MaxValue" /> property values.</summary>
		/// <returns>
		///   <see langword="true" /> if the value must be excluded; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x000141B3 File Offset: 0x000123B3
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x000141BB File Offset: 0x000123BB
		public bool ExcludeRange
		{
			get
			{
				return this._excludeRange;
			}
			set
			{
				this._excludeRange = value;
			}
		}

		// Token: 0x04000287 RID: 647
		private int _min = int.MinValue;

		// Token: 0x04000288 RID: 648
		private int _max = int.MaxValue;

		// Token: 0x04000289 RID: 649
		private bool _excludeRange;
	}
}

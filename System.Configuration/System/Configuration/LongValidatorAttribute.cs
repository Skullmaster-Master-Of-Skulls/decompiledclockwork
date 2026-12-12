using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to perform long-integer validation on a configuration property. This class cannot be inherited.</summary>
	// Token: 0x0200006E RID: 110
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class LongValidatorAttribute : ConfigurationValidatorAttribute
	{
		/// <summary>Gets an instance of the <see cref="T:System.Configuration.LongValidator" /> class.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationValidatorBase" /> validator instance.</returns>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00014628 File Offset: 0x00012828
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new LongValidator(this._min, this._max, this._excludeRange);
			}
		}

		/// <summary>Gets or sets the minimum value allowed for the property.</summary>
		/// <returns>An integer that indicates the allowed minimum value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is greater than <see cref="P:System.Configuration.LongValidatorAttribute.MaxValue" />.</exception>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00014667 File Offset: 0x00012867
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0001466F File Offset: 0x0001286F
		public long MinValue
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
		/// <returns>A long integer that indicates the allowed maximum value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than <see cref="P:System.Configuration.LongValidatorAttribute.MinValue" />.</exception>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00014696 File Offset: 0x00012896
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x0001469E File Offset: 0x0001289E
		public long MaxValue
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

		/// <summary>Gets or sets a value that indicates whether to include or exclude the integers in the range defined by the <see cref="P:System.Configuration.LongValidatorAttribute.MinValue" /> and <see cref="P:System.Configuration.LongValidatorAttribute.MaxValue" /> property values.</summary>
		/// <returns>
		///   <see langword="true" /> if the value must be excluded; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x000146C5 File Offset: 0x000128C5
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x000146CD File Offset: 0x000128CD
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

		// Token: 0x0400029D RID: 669
		private long _min = long.MinValue;

		// Token: 0x0400029E RID: 670
		private long _max = long.MaxValue;

		// Token: 0x0400029F RID: 671
		private bool _excludeRange;
	}
}

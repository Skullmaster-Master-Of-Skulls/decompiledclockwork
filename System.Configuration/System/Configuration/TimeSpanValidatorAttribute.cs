using System;
using System.Globalization;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to perform time validation on a configuration property. This class cannot be inherited.</summary>
	// Token: 0x0200009A RID: 154
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class TimeSpanValidatorAttribute : ConfigurationValidatorAttribute
	{
		/// <summary>Gets an instance of the <see cref="T:System.Configuration.TimeSpanValidator" /> class.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationValidatorBase" /> validator instance.</returns>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001CEC9 File Offset: 0x0001B0C9
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				return new TimeSpanValidator(this._min, this._max, this._excludeRange);
			}
		}

		/// <summary>Gets the absolute minimum <see cref="T:System.TimeSpan" /> value.</summary>
		/// <returns>The allowed minimum <see cref="T:System.TimeSpan" /> value.</returns>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001CEE2 File Offset: 0x0001B0E2
		public TimeSpan MinValue
		{
			get
			{
				return this._min;
			}
		}

		/// <summary>Gets the absolute maximum <see cref="T:System.TimeSpan" /> value.</summary>
		/// <returns>The allowed maximum <see cref="T:System.TimeSpan" /> value.</returns>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0001CEEA File Offset: 0x0001B0EA
		public TimeSpan MaxValue
		{
			get
			{
				return this._max;
			}
		}

		/// <summary>Gets or sets the relative minimum <see cref="T:System.TimeSpan" /> value.</summary>
		/// <returns>The minimum allowed <see cref="T:System.TimeSpan" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value represents more than <see cref="P:System.Configuration.TimeSpanValidatorAttribute.MaxValue" />.</exception>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001CEF2 File Offset: 0x0001B0F2
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001CF08 File Offset: 0x0001B108
		public string MinValueString
		{
			get
			{
				return this._min.ToString();
			}
			set
			{
				TimeSpan timeSpan = TimeSpan.Parse(value, CultureInfo.InvariantCulture);
				if (this._max < timeSpan)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Validator_min_greater_than_max"));
				}
				this._min = timeSpan;
			}
		}

		/// <summary>Gets or sets the relative maximum <see cref="T:System.TimeSpan" /> value.</summary>
		/// <returns>The allowed maximum <see cref="T:System.TimeSpan" /> value.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value represents less than <see cref="P:System.Configuration.TimeSpanValidatorAttribute.MinValue" />.</exception>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001CF4B File Offset: 0x0001B14B
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0001CF60 File Offset: 0x0001B160
		public string MaxValueString
		{
			get
			{
				return this._max.ToString();
			}
			set
			{
				TimeSpan timeSpan = TimeSpan.Parse(value, CultureInfo.InvariantCulture);
				if (this._min > timeSpan)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("Validator_min_greater_than_max"));
				}
				this._max = timeSpan;
			}
		}

		/// <summary>Gets or sets a value that indicates whether to include or exclude the integers in the range as defined by <see cref="P:System.Configuration.TimeSpanValidatorAttribute.MinValueString" /> and <see cref="P:System.Configuration.TimeSpanValidatorAttribute.MaxValueString" />.</summary>
		/// <returns>
		///   <see langword="true" /> if the value must be excluded; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001CFA3 File Offset: 0x0001B1A3
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001CFAB File Offset: 0x0001B1AB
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

		// Token: 0x04000357 RID: 855
		private TimeSpan _min = TimeSpan.MinValue;

		// Token: 0x04000358 RID: 856
		private TimeSpan _max = TimeSpan.MaxValue;

		// Token: 0x04000359 RID: 857
		private bool _excludeRange;

		/// <summary>Gets the absolute minimum value allowed.</summary>
		// Token: 0x0400035A RID: 858
		public const string TimeSpanMinValue = "-10675199.02:48:05.4775808";

		/// <summary>Gets the absolute maximum value allowed.</summary>
		// Token: 0x0400035B RID: 859
		public const string TimeSpanMaxValue = "10675199.02:48:05.4775807";
	}
}

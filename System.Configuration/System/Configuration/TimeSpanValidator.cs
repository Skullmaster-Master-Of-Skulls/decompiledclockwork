using System;

namespace System.Configuration
{
	/// <summary>Provides validation of a <see cref="T:System.TimeSpan" /> object.</summary>
	// Token: 0x02000099 RID: 153
	public class TimeSpanValidator : ConfigurationValidatorBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.TimeSpanValidator" /> class, based on supplied parameters.</summary>
		/// <param name="minValue">A <see cref="T:System.TimeSpan" /> object that specifies the minimum time allowed to pass validation.</param>
		/// <param name="maxValue">A <see cref="T:System.TimeSpan" /> object that specifies the maximum time allowed to pass validation.</param>
		// Token: 0x0600060A RID: 1546 RVA: 0x0001CDDE File Offset: 0x0001AFDE
		public TimeSpanValidator(TimeSpan minValue, TimeSpan maxValue)
			: this(minValue, maxValue, false, 0L)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.TimeSpanValidator" /> class, based on supplied parameters.</summary>
		/// <param name="minValue">A <see cref="T:System.TimeSpan" /> object that specifies the minimum time allowed to pass validation.</param>
		/// <param name="maxValue">A <see cref="T:System.TimeSpan" /> object that specifies the maximum time allowed to pass validation.</param>
		/// <param name="rangeIsExclusive">A <see cref="T:System.Boolean" /> value that specifies whether the validation range is exclusive.</param>
		// Token: 0x0600060B RID: 1547 RVA: 0x0001CDEB File Offset: 0x0001AFEB
		public TimeSpanValidator(TimeSpan minValue, TimeSpan maxValue, bool rangeIsExclusive)
			: this(minValue, maxValue, rangeIsExclusive, 0L)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.TimeSpanValidator" /> class, based on supplied parameters.</summary>
		/// <param name="minValue">A <see cref="T:System.TimeSpan" /> object that specifies the minimum time allowed to pass validation.</param>
		/// <param name="maxValue">A <see cref="T:System.TimeSpan" /> object that specifies the maximum time allowed to pass validation.</param>
		/// <param name="rangeIsExclusive">A <see cref="T:System.Boolean" /> value that specifies whether the validation range is exclusive.</param>
		/// <param name="resolutionInSeconds">An <see cref="T:System.Int64" /> value that specifies a number of seconds.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="resolutionInSeconds" /> is less than <see langword="0" />.  
		/// -or-
		///  <paramref name="minValue" /> is greater than <paramref name="maxValue" />.</exception>
		// Token: 0x0600060C RID: 1548 RVA: 0x0001CDF8 File Offset: 0x0001AFF8
		public TimeSpanValidator(TimeSpan minValue, TimeSpan maxValue, bool rangeIsExclusive, long resolutionInSeconds)
		{
			if (resolutionInSeconds < 0L)
			{
				throw new ArgumentOutOfRangeException("resolutionInSeconds");
			}
			if (minValue > maxValue)
			{
				throw new ArgumentOutOfRangeException("minValue", SR.GetString("Validator_min_greater_than_max"));
			}
			this._minValue = minValue;
			this._maxValue = maxValue;
			this._resolution = resolutionInSeconds;
			this._flags = (rangeIsExclusive ? TimeSpanValidator.ValidationFlags.ExclusiveRange : TimeSpanValidator.ValidationFlags.None);
		}

		/// <summary>Determines whether the type of the object can be validated.</summary>
		/// <param name="type">The type of the object.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="type" /> parameter matches a <see cref="T:System.TimeSpan" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600060D RID: 1549 RVA: 0x00018F63 File Offset: 0x00017163
		public override bool CanValidate(Type type)
		{
			return type == typeof(TimeSpan);
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The value of an object.</param>
		// Token: 0x0600060E RID: 1550 RVA: 0x0001CE73 File Offset: 0x0001B073
		public override void Validate(object value)
		{
			ValidatorUtils.HelperParamValidation(value, typeof(TimeSpan));
			ValidatorUtils.ValidateScalar((TimeSpan)value, this._minValue, this._maxValue, this._resolution, this._flags == TimeSpanValidator.ValidationFlags.ExclusiveRange);
		}

		// Token: 0x04000353 RID: 851
		private TimeSpanValidator.ValidationFlags _flags;

		// Token: 0x04000354 RID: 852
		private TimeSpan _minValue = TimeSpan.MinValue;

		// Token: 0x04000355 RID: 853
		private TimeSpan _maxValue = TimeSpan.MaxValue;

		// Token: 0x04000356 RID: 854
		private long _resolution;

		// Token: 0x020000D8 RID: 216
		private enum ValidationFlags
		{
			// Token: 0x040004AE RID: 1198
			None,
			// Token: 0x040004AF RID: 1199
			ExclusiveRange
		}
	}
}

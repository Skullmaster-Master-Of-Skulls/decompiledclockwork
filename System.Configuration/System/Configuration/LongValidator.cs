using System;

namespace System.Configuration
{
	/// <summary>Provides validation of an <see cref="T:System.Int64" /> value.</summary>
	// Token: 0x0200006D RID: 109
	public class LongValidator : ConfigurationValidatorBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.LongValidator" /> class.</summary>
		/// <param name="minValue">An <see cref="T:System.Int64" /> value that specifies the minimum length of the <see langword="long" /> value.</param>
		/// <param name="maxValue">An <see cref="T:System.Int64" /> value that specifies the maximum length of the <see langword="long" /> value.</param>
		// Token: 0x06000415 RID: 1045 RVA: 0x0001453B File Offset: 0x0001273B
		public LongValidator(long minValue, long maxValue)
			: this(minValue, maxValue, false, 1L)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.LongValidator" /> class.</summary>
		/// <param name="minValue">An <see cref="T:System.Int64" /> value that specifies the minimum length of the <see langword="long" /> value.</param>
		/// <param name="maxValue">An <see cref="T:System.Int64" /> value that specifies the maximum length of the <see langword="long" /> value.</param>
		/// <param name="rangeIsExclusive">A <see cref="T:System.Boolean" /> value that specifies whether the validation range is exclusive.</param>
		// Token: 0x06000416 RID: 1046 RVA: 0x00014548 File Offset: 0x00012748
		public LongValidator(long minValue, long maxValue, bool rangeIsExclusive)
			: this(minValue, maxValue, rangeIsExclusive, 1L)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.LongValidator" /> class.</summary>
		/// <param name="minValue">An <see cref="T:System.Int64" /> value that specifies the minimum length of the <see langword="long" /> value.</param>
		/// <param name="maxValue">An <see cref="T:System.Int64" /> value that specifies the maximum length of the <see langword="long" /> value.</param>
		/// <param name="rangeIsExclusive">A <see cref="T:System.Boolean" /> value that specifies whether the validation range is exclusive.</param>
		/// <param name="resolution">An <see cref="T:System.Int64" /> value that specifies a specific value that must be matched.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="resolution" /> is equal to or less than <see langword="0" />.  
		/// -or-
		///  <paramref name="maxValue" /> is less than <paramref name="minValue" />.</exception>
		// Token: 0x06000417 RID: 1047 RVA: 0x00014558 File Offset: 0x00012758
		public LongValidator(long minValue, long maxValue, bool rangeIsExclusive, long resolution)
		{
			if (resolution <= 0L)
			{
				throw new ArgumentOutOfRangeException("resolution");
			}
			if (minValue > maxValue)
			{
				throw new ArgumentOutOfRangeException("minValue", SR.GetString("Validator_min_greater_than_max"));
			}
			this._minValue = minValue;
			this._maxValue = maxValue;
			this._resolution = resolution;
			this._flags = (rangeIsExclusive ? LongValidator.ValidationFlags.ExclusiveRange : LongValidator.ValidationFlags.None);
		}

		/// <summary>Determines whether the type of the object can be validated.</summary>
		/// <param name="type">The type of object.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="type" /> parameter matches an <see cref="T:System.Int64" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000418 RID: 1048 RVA: 0x000145DE File Offset: 0x000127DE
		public override bool CanValidate(Type type)
		{
			return type == typeof(long);
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The value of an object.</param>
		// Token: 0x06000419 RID: 1049 RVA: 0x000145F0 File Offset: 0x000127F0
		public override void Validate(object value)
		{
			ValidatorUtils.HelperParamValidation(value, typeof(long));
			ValidatorUtils.ValidateScalar<long>((long)value, this._minValue, this._maxValue, this._resolution, this._flags == LongValidator.ValidationFlags.ExclusiveRange);
		}

		// Token: 0x04000299 RID: 665
		private LongValidator.ValidationFlags _flags;

		// Token: 0x0400029A RID: 666
		private long _minValue = long.MinValue;

		// Token: 0x0400029B RID: 667
		private long _maxValue = long.MaxValue;

		// Token: 0x0400029C RID: 668
		private long _resolution = 1L;

		// Token: 0x020000D5 RID: 213
		private enum ValidationFlags
		{
			// Token: 0x040004A4 RID: 1188
			None,
			// Token: 0x040004A5 RID: 1189
			ExclusiveRange
		}
	}
}

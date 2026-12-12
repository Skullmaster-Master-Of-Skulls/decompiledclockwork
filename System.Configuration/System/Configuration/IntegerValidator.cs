using System;

namespace System.Configuration
{
	/// <summary>Provides validation of an <see cref="T:System.Int32" /> value.</summary>
	// Token: 0x02000065 RID: 101
	public class IntegerValidator : ConfigurationValidatorBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IntegerValidator" /> class.</summary>
		/// <param name="minValue">An <see cref="T:System.Int32" /> object that specifies the minimum value.</param>
		/// <param name="maxValue">An <see cref="T:System.Int32" /> object that specifies the maximum value.</param>
		// Token: 0x060003E0 RID: 992 RVA: 0x00014040 File Offset: 0x00012240
		public IntegerValidator(int minValue, int maxValue)
			: this(minValue, maxValue, false, 1)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IntegerValidator" /> class.</summary>
		/// <param name="minValue">An <see cref="T:System.Int32" /> object that specifies the minimum value.</param>
		/// <param name="maxValue">An <see cref="T:System.Int32" /> object that specifies the maximum value.</param>
		/// <param name="rangeIsExclusive">
		///   <see langword="true" /> to specify that the validation range is exclusive. Inclusive means the value to be validated must be within the specified range; exclusive means that it must be below the minimum or above the maximum.</param>
		// Token: 0x060003E1 RID: 993 RVA: 0x0001404C File Offset: 0x0001224C
		public IntegerValidator(int minValue, int maxValue, bool rangeIsExclusive)
			: this(minValue, maxValue, rangeIsExclusive, 1)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.IntegerValidator" /> class.</summary>
		/// <param name="minValue">An <see cref="T:System.Int32" /> object that specifies the minimum length of the integer value.</param>
		/// <param name="maxValue">An <see cref="T:System.Int32" /> object that specifies the maximum length of the integer value.</param>
		/// <param name="rangeIsExclusive">A <see cref="T:System.Boolean" /> value that specifies whether the validation range is exclusive.</param>
		/// <param name="resolution">An <see cref="T:System.Int32" /> object that specifies a value that must be matched.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="resolution" /> is less than <see langword="0" />.  
		/// -or-
		///  <paramref name="minValue" /> is greater than <paramref name="maxValue" />.</exception>
		// Token: 0x060003E2 RID: 994 RVA: 0x00014058 File Offset: 0x00012258
		public IntegerValidator(int minValue, int maxValue, bool rangeIsExclusive, int resolution)
		{
			if (resolution <= 0)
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
			this._flags = (rangeIsExclusive ? IntegerValidator.ValidationFlags.ExclusiveRange : IntegerValidator.ValidationFlags.None);
		}

		/// <summary>Determines whether the type of the object can be validated.</summary>
		/// <param name="type">The type of the object.</param>
		/// <returns>
		///   <see langword="true" /> if the <paramref name="type" /> parameter matches an <see cref="T:System.Int32" /> value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003E3 RID: 995 RVA: 0x000140D4 File Offset: 0x000122D4
		public override bool CanValidate(Type type)
		{
			return type == typeof(int);
		}

		/// <summary>Determines whether the value of an object is valid.</summary>
		/// <param name="value">The value to be validated.</param>
		// Token: 0x060003E4 RID: 996 RVA: 0x000140E6 File Offset: 0x000122E6
		public override void Validate(object value)
		{
			ValidatorUtils.HelperParamValidation(value, typeof(int));
			ValidatorUtils.ValidateScalar<int>((int)value, this._minValue, this._maxValue, this._resolution, this._flags == IntegerValidator.ValidationFlags.ExclusiveRange);
		}

		// Token: 0x04000283 RID: 643
		private IntegerValidator.ValidationFlags _flags;

		// Token: 0x04000284 RID: 644
		private int _minValue = int.MinValue;

		// Token: 0x04000285 RID: 645
		private int _maxValue = int.MaxValue;

		// Token: 0x04000286 RID: 646
		private int _resolution = 1;

		// Token: 0x020000D4 RID: 212
		private enum ValidationFlags
		{
			// Token: 0x040004A1 RID: 1185
			None,
			// Token: 0x040004A2 RID: 1186
			ExclusiveRange
		}
	}
}

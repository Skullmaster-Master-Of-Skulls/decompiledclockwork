using System;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x020000A1 RID: 161
	internal static class ValidatorUtils
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x0001D976 File Offset: 0x0001BB76
		public static void HelperParamValidation(object value, Type allowedType)
		{
			if (value == null)
			{
				return;
			}
			if (value.GetType() != allowedType)
			{
				throw new ArgumentException(SR.GetString("Validator_value_type_invalid"), string.Empty);
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001D99F File Offset: 0x0001BB9F
		public static void ValidateScalar<T>(T value, T min, T max, T resolution, bool exclusiveRange) where T : IComparable<T>
		{
			ValidatorUtils.ValidateRangeImpl<T>(value, min, max, exclusiveRange);
			ValidatorUtils.ValidateResolution(resolution.ToString(), Convert.ToInt64(value, CultureInfo.InvariantCulture), Convert.ToInt64(resolution, CultureInfo.InvariantCulture));
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001D9E0 File Offset: 0x0001BBE0
		private static void ValidateRangeImpl<T>(T value, T min, T max, bool exclusiveRange) where T : IComparable<T>
		{
			IComparable<T> comparable = value;
			IComparable<T> comparable2 = max;
			bool flag = false;
			if (comparable.CompareTo(min) >= 0)
			{
				flag = true;
			}
			if (flag && comparable.CompareTo(max) > 0)
			{
				flag = false;
			}
			if (!(flag ^ exclusiveRange))
			{
				string text;
				if (min.Equals(max))
				{
					if (exclusiveRange)
					{
						text = SR.GetString("Validation_scalar_range_violation_not_different");
					}
					else
					{
						text = SR.GetString("Validation_scalar_range_violation_not_equal");
					}
				}
				else if (exclusiveRange)
				{
					text = SR.GetString("Validation_scalar_range_violation_not_outside_range");
				}
				else
				{
					text = SR.GetString("Validation_scalar_range_violation_not_in_range");
				}
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, text, new object[]
				{
					min.ToString(),
					max.ToString()
				}));
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001DAA6 File Offset: 0x0001BCA6
		private static void ValidateResolution(string resolutionAsString, long value, long resolution)
		{
			if (value % resolution != 0L)
			{
				throw new ArgumentException(SR.GetString("Validator_scalar_resolution_violation", new object[] { resolutionAsString }));
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001DAC8 File Offset: 0x0001BCC8
		public static void ValidateScalar(TimeSpan value, TimeSpan min, TimeSpan max, long resolutionInSeconds, bool exclusiveRange)
		{
			ValidatorUtils.ValidateRangeImpl<TimeSpan>(value, min, max, exclusiveRange);
			if (resolutionInSeconds > 0L)
			{
				ValidatorUtils.ValidateResolution(TimeSpan.FromSeconds((double)resolutionInSeconds).ToString(), value.Ticks, resolutionInSeconds * 10000000L);
			}
		}
	}
}

using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000757 RID: 1879
	internal static class StdValidatorsAndConverters
	{
		// Token: 0x17001A61 RID: 6753
		// (get) Token: 0x06005A9B RID: 23195 RVA: 0x0013B514 File Offset: 0x00139714
		internal static TypeConverter InfiniteTimeSpanConverter
		{
			get
			{
				if (StdValidatorsAndConverters.s_infiniteTimeSpanConverter == null)
				{
					StdValidatorsAndConverters.s_infiniteTimeSpanConverter = new InfiniteTimeSpanConverter();
				}
				return StdValidatorsAndConverters.s_infiniteTimeSpanConverter;
			}
		}

		// Token: 0x17001A62 RID: 6754
		// (get) Token: 0x06005A9C RID: 23196 RVA: 0x0013B52C File Offset: 0x0013972C
		internal static TypeConverter TimeSpanMinutesConverter
		{
			get
			{
				if (StdValidatorsAndConverters.s_timeSpanMinutesConverter == null)
				{
					StdValidatorsAndConverters.s_timeSpanMinutesConverter = new TimeSpanMinutesConverter();
				}
				return StdValidatorsAndConverters.s_timeSpanMinutesConverter;
			}
		}

		// Token: 0x17001A63 RID: 6755
		// (get) Token: 0x06005A9D RID: 23197 RVA: 0x0013B544 File Offset: 0x00139744
		internal static TypeConverter TimeSpanMinutesOrInfiniteConverter
		{
			get
			{
				if (StdValidatorsAndConverters.s_timeSpanMinutesOrInfiniteConverter == null)
				{
					StdValidatorsAndConverters.s_timeSpanMinutesOrInfiniteConverter = new TimeSpanMinutesOrInfiniteConverter();
				}
				return StdValidatorsAndConverters.s_timeSpanMinutesOrInfiniteConverter;
			}
		}

		// Token: 0x17001A64 RID: 6756
		// (get) Token: 0x06005A9E RID: 23198 RVA: 0x0013B55C File Offset: 0x0013975C
		internal static TypeConverter TimeSpanSecondsConverter
		{
			get
			{
				if (StdValidatorsAndConverters.s_timeSpanSecondsConverter == null)
				{
					StdValidatorsAndConverters.s_timeSpanSecondsConverter = new TimeSpanSecondsConverter();
				}
				return StdValidatorsAndConverters.s_timeSpanSecondsConverter;
			}
		}

		// Token: 0x17001A65 RID: 6757
		// (get) Token: 0x06005A9F RID: 23199 RVA: 0x0013B574 File Offset: 0x00139774
		internal static TypeConverter TimeSpanSecondsOrInfiniteConverter
		{
			get
			{
				if (StdValidatorsAndConverters.s_timeSpanSecondsOrInfiniteConverter == null)
				{
					StdValidatorsAndConverters.s_timeSpanSecondsOrInfiniteConverter = new TimeSpanSecondsOrInfiniteConverter();
				}
				return StdValidatorsAndConverters.s_timeSpanSecondsOrInfiniteConverter;
			}
		}

		// Token: 0x17001A66 RID: 6758
		// (get) Token: 0x06005AA0 RID: 23200 RVA: 0x0013B58C File Offset: 0x0013978C
		internal static TypeConverter WhiteSpaceTrimStringConverter
		{
			get
			{
				if (StdValidatorsAndConverters.s_whiteSpaceTrimStringConverter == null)
				{
					StdValidatorsAndConverters.s_whiteSpaceTrimStringConverter = new WhiteSpaceTrimStringConverter();
				}
				return StdValidatorsAndConverters.s_whiteSpaceTrimStringConverter;
			}
		}

		// Token: 0x17001A67 RID: 6759
		// (get) Token: 0x06005AA1 RID: 23201 RVA: 0x0013B5A4 File Offset: 0x001397A4
		internal static TypeConverter VersionConverter
		{
			get
			{
				if (StdValidatorsAndConverters.s_versionConverter == null)
				{
					StdValidatorsAndConverters.s_versionConverter = new VersionConverter();
				}
				return StdValidatorsAndConverters.s_versionConverter;
			}
		}

		// Token: 0x17001A68 RID: 6760
		// (get) Token: 0x06005AA2 RID: 23202 RVA: 0x0013B5BC File Offset: 0x001397BC
		internal static ConfigurationValidatorBase RegexMatchTimeoutValidator
		{
			get
			{
				if (StdValidatorsAndConverters.s_regexMatchTimeoutValidator == null)
				{
					StdValidatorsAndConverters.s_regexMatchTimeoutValidator = new RegexMatchTimeoutValidator();
				}
				return StdValidatorsAndConverters.s_regexMatchTimeoutValidator;
			}
		}

		// Token: 0x17001A69 RID: 6761
		// (get) Token: 0x06005AA3 RID: 23203 RVA: 0x0013B5D4 File Offset: 0x001397D4
		internal static ConfigurationValidatorBase PositiveTimeSpanValidator
		{
			get
			{
				if (StdValidatorsAndConverters.s_positiveTimeSpanValidator == null)
				{
					StdValidatorsAndConverters.s_positiveTimeSpanValidator = new PositiveTimeSpanValidator();
				}
				return StdValidatorsAndConverters.s_positiveTimeSpanValidator;
			}
		}

		// Token: 0x17001A6A RID: 6762
		// (get) Token: 0x06005AA4 RID: 23204 RVA: 0x0013B5EC File Offset: 0x001397EC
		internal static ConfigurationValidatorBase NonEmptyStringValidator
		{
			get
			{
				if (StdValidatorsAndConverters.s_nonEmptyStringValidator == null)
				{
					StdValidatorsAndConverters.s_nonEmptyStringValidator = new StringValidator(1);
				}
				return StdValidatorsAndConverters.s_nonEmptyStringValidator;
			}
		}

		// Token: 0x17001A6B RID: 6763
		// (get) Token: 0x06005AA5 RID: 23205 RVA: 0x0013B605 File Offset: 0x00139805
		internal static ConfigurationValidatorBase NonZeroPositiveIntegerValidator
		{
			get
			{
				if (StdValidatorsAndConverters.s_nonZeroPositiveIntegerValidator == null)
				{
					StdValidatorsAndConverters.s_nonZeroPositiveIntegerValidator = new IntegerValidator(1, int.MaxValue);
				}
				return StdValidatorsAndConverters.s_nonZeroPositiveIntegerValidator;
			}
		}

		// Token: 0x17001A6C RID: 6764
		// (get) Token: 0x06005AA6 RID: 23206 RVA: 0x0013B623 File Offset: 0x00139823
		internal static ConfigurationValidatorBase PositiveIntegerValidator
		{
			get
			{
				if (StdValidatorsAndConverters.s_positiveIntegerValidator == null)
				{
					StdValidatorsAndConverters.s_positiveIntegerValidator = new IntegerValidator(0, int.MaxValue);
				}
				return StdValidatorsAndConverters.s_positiveIntegerValidator;
			}
		}

		// Token: 0x04002FFA RID: 12282
		private static TypeConverter s_infiniteTimeSpanConverter;

		// Token: 0x04002FFB RID: 12283
		private static TypeConverter s_timeSpanMinutesConverter;

		// Token: 0x04002FFC RID: 12284
		private static TypeConverter s_timeSpanMinutesOrInfiniteConverter;

		// Token: 0x04002FFD RID: 12285
		private static TypeConverter s_timeSpanSecondsConverter;

		// Token: 0x04002FFE RID: 12286
		private static TypeConverter s_timeSpanSecondsOrInfiniteConverter;

		// Token: 0x04002FFF RID: 12287
		private static TypeConverter s_whiteSpaceTrimStringConverter;

		// Token: 0x04003000 RID: 12288
		private static TypeConverter s_versionConverter;

		// Token: 0x04003001 RID: 12289
		private static ConfigurationValidatorBase s_regexMatchTimeoutValidator;

		// Token: 0x04003002 RID: 12290
		private static ConfigurationValidatorBase s_positiveTimeSpanValidator;

		// Token: 0x04003003 RID: 12291
		private static ConfigurationValidatorBase s_nonEmptyStringValidator;

		// Token: 0x04003004 RID: 12292
		private static ConfigurationValidatorBase s_nonZeroPositiveIntegerValidator;

		// Token: 0x04003005 RID: 12293
		private static ConfigurationValidatorBase s_positiveIntegerValidator;
	}
}

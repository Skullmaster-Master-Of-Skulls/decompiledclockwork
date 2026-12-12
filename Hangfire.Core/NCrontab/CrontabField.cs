using System;
using System.Collections;
using System.Globalization;
using System.IO;

namespace NCrontab
{
	// Token: 0x0200012A RID: 298
	[Serializable]
	internal sealed class CrontabField : ICrontabField
	{
		// Token: 0x0600079B RID: 1947 RVA: 0x00018AF8 File Offset: 0x00016CF8
		public static CrontabField Parse(CrontabFieldKind kind, string expression)
		{
			return CrontabField.TryParse<CrontabField>(kind, expression, (CrontabField v) => v, delegate(ExceptionProvider e)
			{
				throw e();
			});
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00018B54 File Offset: 0x00016D54
		public static CrontabField TryParse(CrontabFieldKind kind, string expression)
		{
			return CrontabField.TryParse<CrontabField>(kind, expression, (CrontabField v) => v, (ExceptionProvider _) => null);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00018BB0 File Offset: 0x00016DB0
		public static T TryParse<T>(CrontabFieldKind kind, string expression, Func<CrontabField, T> valueSelector, Func<ExceptionProvider, T> errorSelector)
		{
			CrontabField crontabField = new CrontabField(CrontabFieldImpl.FromKind(kind));
			ExceptionProvider exceptionProvider = crontabField._impl.TryParse<ExceptionProvider>(expression, new CrontabFieldAccumulator<ExceptionProvider>(crontabField.Accumulate<ExceptionProvider>), null, (ExceptionProvider e) => e);
			if (exceptionProvider != null)
			{
				return errorSelector(exceptionProvider);
			}
			return valueSelector(crontabField);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00018C20 File Offset: 0x00016E20
		public static CrontabField Seconds(string expression)
		{
			return CrontabField.Parse(CrontabFieldKind.Second, expression);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00018C2C File Offset: 0x00016E2C
		public static CrontabField Minutes(string expression)
		{
			return CrontabField.Parse(CrontabFieldKind.Minute, expression);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00018C38 File Offset: 0x00016E38
		public static CrontabField Hours(string expression)
		{
			return CrontabField.Parse(CrontabFieldKind.Hour, expression);
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00018C44 File Offset: 0x00016E44
		public static CrontabField Days(string expression)
		{
			return CrontabField.Parse(CrontabFieldKind.Day, expression);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00018C50 File Offset: 0x00016E50
		public static CrontabField Months(string expression)
		{
			return CrontabField.Parse(CrontabFieldKind.Month, expression);
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00018C5C File Offset: 0x00016E5C
		public static CrontabField DaysOfWeek(string expression)
		{
			return CrontabField.Parse(CrontabFieldKind.DayOfWeek, expression);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00018C68 File Offset: 0x00016E68
		private CrontabField(CrontabFieldImpl impl)
		{
			if (impl == null)
			{
				throw new ArgumentNullException("impl");
			}
			this._impl = impl;
			this._bits = new BitArray(impl.ValueCount);
			this._bits.SetAll(false);
			this._minValueSet = int.MaxValue;
			this._maxValueSet = -1;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00018CC8 File Offset: 0x00016EC8
		public int GetFirst()
		{
			if (this._minValueSet >= 2147483647)
			{
				return -1;
			}
			return this._minValueSet;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00018CE4 File Offset: 0x00016EE4
		public int Next(int start)
		{
			if (start < this._minValueSet)
			{
				return this._minValueSet;
			}
			int num = this.ValueToIndex(start);
			int num2 = this.ValueToIndex(this._maxValueSet);
			for (int i = num; i <= num2; i++)
			{
				if (this._bits[i])
				{
					return this.IndexToValue(i);
				}
			}
			return -1;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00018D48 File Offset: 0x00016F48
		private int IndexToValue(int index)
		{
			return index + this._impl.MinValue;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00018D58 File Offset: 0x00016F58
		private int ValueToIndex(int value)
		{
			return value - this._impl.MinValue;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00018D68 File Offset: 0x00016F68
		public bool Contains(int value)
		{
			return this._bits[this.ValueToIndex(value)];
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00018D7C File Offset: 0x00016F7C
		private T Accumulate<T>(int start, int end, int interval, T success, Func<ExceptionProvider, T> errorSelector)
		{
			int minValue = this._impl.MinValue;
			int maxValue = this._impl.MaxValue;
			if (start == end)
			{
				if (start < 0)
				{
					if (interval <= 1)
					{
						this._minValueSet = minValue;
						this._maxValueSet = maxValue;
						this._bits.SetAll(true);
						return success;
					}
					start = minValue;
					end = maxValue;
				}
				else
				{
					if (start < minValue)
					{
						return this.OnValueBelowMinError<T>(start, errorSelector);
					}
					if (start > maxValue)
					{
						return this.OnValueAboveMaxError<T>(start, errorSelector);
					}
				}
			}
			else
			{
				if (start > end)
				{
					end ^= start;
					start ^= end;
					end ^= start;
				}
				if (start < 0)
				{
					start = minValue;
				}
				else if (start < minValue)
				{
					return this.OnValueBelowMinError<T>(start, errorSelector);
				}
				if (end < 0)
				{
					end = maxValue;
				}
				else if (end > maxValue)
				{
					return this.OnValueAboveMaxError<T>(end, errorSelector);
				}
			}
			if (interval < 1)
			{
				interval = 1;
			}
			int i;
			for (i = start - minValue; i <= end - minValue; i += interval)
			{
				this._bits[i] = true;
			}
			if (this._minValueSet > start)
			{
				this._minValueSet = start;
			}
			i += minValue - interval;
			if (this._maxValueSet < i)
			{
				this._maxValueSet = i;
			}
			return success;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00018EB4 File Offset: 0x000170B4
		private T OnValueAboveMaxError<T>(int value, Func<ExceptionProvider, T> errorSelector)
		{
			return errorSelector(() => new CrontabException(string.Format("{0} is higher than the maximum allowable value for the [{1}] field. ", value, this._impl.Kind) + string.Format("Value must be between {0} and {1} (all inclusive).", this._impl.MinValue, this._impl.MaxValue)));
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00018EEC File Offset: 0x000170EC
		private T OnValueBelowMinError<T>(int value, Func<ExceptionProvider, T> errorSelector)
		{
			return errorSelector(() => new CrontabException(string.Format("{0} is lower than the minimum allowable value for the [{1}] field. ", value, this._impl.Kind) + string.Format("Value must be between {0} and {1} (all inclusive).", this._impl.MinValue, this._impl.MaxValue)));
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00018F24 File Offset: 0x00017124
		public override string ToString()
		{
			return this.ToString(null);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00018F30 File Offset: 0x00017130
		public string ToString(string format)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			if (!(format == "G") && format != null)
			{
				if (!(format == "N"))
				{
					throw new FormatException();
				}
				this.Format(stringWriter);
			}
			else
			{
				this.Format(stringWriter, true);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00018F9C File Offset: 0x0001719C
		public void Format(TextWriter writer)
		{
			this.Format(writer, false);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00018FA8 File Offset: 0x000171A8
		public void Format(TextWriter writer, bool noNames)
		{
			this._impl.Format(this, writer, noNames);
		}

		// Token: 0x04000259 RID: 601
		private readonly BitArray _bits;

		// Token: 0x0400025A RID: 602
		private int _minValueSet;

		// Token: 0x0400025B RID: 603
		private int _maxValueSet;

		// Token: 0x0400025C RID: 604
		private readonly CrontabFieldImpl _impl;
	}
}

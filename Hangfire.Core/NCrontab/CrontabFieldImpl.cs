using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;

namespace NCrontab
{
	// Token: 0x0200012C RID: 300
	[Serializable]
	internal sealed class CrontabFieldImpl : IObjectReference
	{
		// Token: 0x060007B5 RID: 1973 RVA: 0x00018FB8 File Offset: 0x000171B8
		public static CrontabFieldImpl FromKind(CrontabFieldKind kind)
		{
			if (!Enum.IsDefined(typeof(CrontabFieldKind), kind))
			{
				string text = string.Join(", ", Enum.GetNames(typeof(CrontabFieldKind)));
				throw new ArgumentException(string.Format("Invalid crontab field kind. Valid values are {0}.", text), "kind");
			}
			return CrontabFieldImpl.FieldByKind[(int)kind];
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00019020 File Offset: 0x00017220
		private CrontabFieldImpl(CrontabFieldKind kind, int minValue, int maxValue, string[] names)
		{
			this.Kind = kind;
			this.MinValue = minValue;
			this.MaxValue = maxValue;
			this._names = names;
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00019048 File Offset: 0x00017248
		public CrontabFieldKind Kind { get; }

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00019050 File Offset: 0x00017250
		public int MinValue { get; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00019058 File Offset: 0x00017258
		public int MaxValue { get; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00019060 File Offset: 0x00017260
		public int ValueCount
		{
			get
			{
				return this.MaxValue - this.MinValue + 1;
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00019074 File Offset: 0x00017274
		public void Format(ICrontabField field, TextWriter writer)
		{
			this.Format(field, writer, false);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00019080 File Offset: 0x00017280
		public void Format(ICrontabField field, TextWriter writer, bool noNames)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			int num = field.GetFirst();
			int num2 = 0;
			while (num != -1)
			{
				int num3 = num;
				int num4;
				do
				{
					num4 = num;
					num = field.Next(num4 + 1);
				}
				while (num - num4 == 1);
				if (num2 == 0 && num3 == this.MinValue && num4 == this.MaxValue)
				{
					writer.Write('*');
					return;
				}
				if (num2 > 0)
				{
					writer.Write(',');
				}
				if (num3 == num4)
				{
					this.FormatValue(num3, writer, noNames);
				}
				else
				{
					this.FormatValue(num3, writer, noNames);
					writer.Write('-');
					this.FormatValue(num4, writer, noNames);
				}
				num2++;
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00019148 File Offset: 0x00017348
		private void FormatValue(int value, TextWriter writer, bool noNames)
		{
			if (!noNames && this._names != null)
			{
				int num = value - this.MinValue;
				writer.Write(this._names[num]);
				return;
			}
			if (value >= 0 && value < 100)
			{
				CrontabFieldImpl.FastFormatNumericValue(value, writer);
				return;
			}
			writer.Write(value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000191B0 File Offset: 0x000173B0
		private static void FastFormatNumericValue(int value, TextWriter writer)
		{
			if (value >= 10)
			{
				writer.Write((char)(48 + value / 10));
				writer.Write((char)(48 + value % 10));
				return;
			}
			writer.Write((char)(48 + value));
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x000191E4 File Offset: 0x000173E4
		public void Parse(string str, CrontabFieldAccumulator<ExceptionProvider> acc)
		{
			this.TryParse<ExceptionProvider>(str, acc, null, delegate(ExceptionProvider ep)
			{
				throw ep();
			});
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00019224 File Offset: 0x00017424
		public T TryParse<T>(string str, CrontabFieldAccumulator<T> acc, T success, Func<ExceptionProvider, T> errorSelector)
		{
			if (acc == null)
			{
				throw new ArgumentNullException("acc");
			}
			if (string.IsNullOrEmpty(str))
			{
				return success;
			}
			T t;
			try
			{
				t = this.InternalParse<T>(str, acc, success, errorSelector);
			}
			catch (FormatException ex)
			{
				t = this.OnParseException<T>(ex, str, errorSelector);
			}
			catch (CrontabException ex2)
			{
				t = this.OnParseException<T>(ex2, str, errorSelector);
			}
			return t;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x000192A0 File Offset: 0x000174A0
		private T OnParseException<T>(Exception innerException, string str, Func<ExceptionProvider, T> errorSelector)
		{
			return errorSelector(() => new CrontabException(string.Format("'{0}' is not a valid [{1}] crontab field expression.", str, this.Kind), innerException));
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000192E0 File Offset: 0x000174E0
		private T InternalParse<T>(string str, CrontabFieldAccumulator<T> acc, T success, Func<ExceptionProvider, T> errorSelector)
		{
			if (str.Length == 0)
			{
				return errorSelector(() => new CrontabException("A crontab field value cannot be empty."));
			}
			int num = str.IndexOf(",");
			if (num > 0)
			{
				T t = success;
				IEnumerator<string> enumerator = ((IEnumerable<string>)str.Split(StringSeparatorStock.Comma)).GetEnumerator();
				while (enumerator.MoveNext() && t == null)
				{
					t = this.InternalParse<T>(enumerator.Current, acc, success, errorSelector);
				}
				return t;
			}
			int num2 = 1;
			int num3 = str.IndexOf("/");
			if (num3 > 0)
			{
				num2 = int.Parse(str.Substring(num3 + 1), CultureInfo.InvariantCulture);
				str = str.Substring(0, num3);
			}
			if (str.Length == 1 && str[0] == '*')
			{
				return acc(-1, -1, num2, success, errorSelector);
			}
			int num4 = str.IndexOf("-");
			if (num4 > 0)
			{
				int num5 = this.ParseValue(str.Substring(0, num4));
				int num6 = this.ParseValue(str.Substring(num4 + 1));
				return acc(num5, num6, num2, success, errorSelector);
			}
			int num7 = this.ParseValue(str);
			if (num2 == 1)
			{
				return acc(num7, num7, 1, success, errorSelector);
			}
			return acc(num7, this.MaxValue, num2, success, errorSelector);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00019450 File Offset: 0x00017650
		private int ParseValue(string str)
		{
			if (str.Length == 0)
			{
				throw new CrontabException("A crontab field value cannot be empty.");
			}
			char c = str[0];
			if (c >= '0' && c <= '9')
			{
				return int.Parse(str, CultureInfo.InvariantCulture);
			}
			if (this._names == null)
			{
				throw new CrontabException(string.Format("'{0}' is not a valid [{3}] crontab field value. It must be a numeric value between {1} and {2} (all inclusive).", new object[]
				{
					str,
					this.MinValue.ToString(),
					this.MaxValue.ToString(),
					this.Kind.ToString()
				}));
			}
			for (int i = 0; i < this._names.Length; i++)
			{
				if (CrontabFieldImpl.Comparer.IsPrefix(this._names[i], str, CompareOptions.IgnoreCase))
				{
					return i + this.MinValue;
				}
			}
			string text = string.Join(", ", this._names);
			throw new CrontabException(string.Format("'{0}' is not a known value name. Use one of the following: {1}.", str, text));
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0001955C File Offset: 0x0001775C
		object IObjectReference.GetRealObject(StreamingContext context)
		{
			return CrontabFieldImpl.FromKind(this.Kind);
		}

		// Token: 0x0400025D RID: 605
		public static readonly CrontabFieldImpl Second = new CrontabFieldImpl(CrontabFieldKind.Second, 0, 59, null);

		// Token: 0x0400025E RID: 606
		public static readonly CrontabFieldImpl Minute = new CrontabFieldImpl(CrontabFieldKind.Minute, 0, 59, null);

		// Token: 0x0400025F RID: 607
		public static readonly CrontabFieldImpl Hour = new CrontabFieldImpl(CrontabFieldKind.Hour, 0, 23, null);

		// Token: 0x04000260 RID: 608
		public static readonly CrontabFieldImpl Day = new CrontabFieldImpl(CrontabFieldKind.Day, 1, 31, null);

		// Token: 0x04000261 RID: 609
		public static readonly CrontabFieldImpl Month = new CrontabFieldImpl(CrontabFieldKind.Month, 1, 12, new string[]
		{
			"January", "February", "March", "April", "May", "June", "July", "August", "September", "October",
			"November", "December"
		});

		// Token: 0x04000262 RID: 610
		public static readonly CrontabFieldImpl DayOfWeek = new CrontabFieldImpl(CrontabFieldKind.DayOfWeek, 0, 6, new string[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });

		// Token: 0x04000263 RID: 611
		private static readonly CrontabFieldImpl[] FieldByKind = new CrontabFieldImpl[]
		{
			CrontabFieldImpl.Second,
			CrontabFieldImpl.Minute,
			CrontabFieldImpl.Hour,
			CrontabFieldImpl.Day,
			CrontabFieldImpl.Month,
			CrontabFieldImpl.DayOfWeek
		};

		// Token: 0x04000264 RID: 612
		private static readonly CompareInfo Comparer = CultureInfo.InvariantCulture.CompareInfo;

		// Token: 0x04000265 RID: 613
		private readonly string[] _names;
	}
}

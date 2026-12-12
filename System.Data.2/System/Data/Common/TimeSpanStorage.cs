using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x02000327 RID: 807
	internal sealed class TimeSpanStorage : DataStorage
	{
		// Token: 0x060032BB RID: 12987 RVA: 0x0013AD2C File Offset: 0x0013A12C
		public TimeSpanStorage(DataColumn column)
			: base(column, typeof(TimeSpan), TimeSpanStorage.defaultValue, StorageType.TimeSpan)
		{
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x0013AD58 File Offset: 0x0013A158
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Sum:
				{
					decimal num = 0m;
					foreach (int num2 in records)
					{
						if (!this.IsNull(num2))
						{
							num += this.values[num2].Ticks;
							flag = true;
						}
					}
					if (flag)
					{
						return TimeSpan.FromTicks((long)Math.Round(num));
					}
					return null;
				}
				case AggregateType.Mean:
				{
					decimal num3 = 0m;
					int num4 = 0;
					foreach (int num5 in records)
					{
						if (!this.IsNull(num5))
						{
							num3 += this.values[num5].Ticks;
							num4++;
						}
					}
					if (num4 > 0)
					{
						return TimeSpan.FromTicks((long)Math.Round(num3 / num4));
					}
					return null;
				}
				case AggregateType.Min:
				{
					TimeSpan timeSpan = TimeSpan.MaxValue;
					foreach (int num6 in records)
					{
						if (!this.IsNull(num6))
						{
							timeSpan = ((TimeSpan.Compare(this.values[num6], timeSpan) < 0) ? this.values[num6] : timeSpan);
							flag = true;
						}
					}
					if (flag)
					{
						return timeSpan;
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					TimeSpan timeSpan2 = TimeSpan.MinValue;
					foreach (int num7 in records)
					{
						if (!this.IsNull(num7))
						{
							timeSpan2 = ((TimeSpan.Compare(this.values[num7], timeSpan2) >= 0) ? this.values[num7] : timeSpan2);
							flag = true;
						}
					}
					if (flag)
					{
						return timeSpan2;
					}
					return this.NullValue;
				}
				case AggregateType.First:
					if (records.Length != 0)
					{
						return this.values[records[0]];
					}
					return null;
				case AggregateType.Count:
					return base.Aggregate(records, kind);
				case AggregateType.StDev:
				{
					int num8 = 0;
					decimal num9 = 0m;
					foreach (int num10 in records)
					{
						if (!this.IsNull(num10))
						{
							num9 += this.values[num10].Ticks;
							num8++;
						}
					}
					if (num8 > 1)
					{
						double num11 = 0.0;
						decimal num12 = num9 / num8;
						foreach (int num13 in records)
						{
							if (!this.IsNull(num13))
							{
								double num14 = (double)(this.values[num13].Ticks - num12);
								num11 += num14 * num14;
							}
						}
						ulong num15 = (ulong)Math.Round(Math.Sqrt(num11 / (double)(num8 - 1)));
						if (num15 > 9223372036854775807UL)
						{
							num15 = 9223372036854775807UL;
						}
						return TimeSpan.FromTicks((long)num15);
					}
					return null;
				}
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(TimeSpan));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x0013B0F4 File Offset: 0x0013A4F4
		public override int Compare(int recordNo1, int recordNo2)
		{
			TimeSpan timeSpan = this.values[recordNo1];
			TimeSpan timeSpan2 = this.values[recordNo2];
			if (timeSpan == TimeSpanStorage.defaultValue || timeSpan2 == TimeSpanStorage.defaultValue)
			{
				int num = base.CompareBits(recordNo1, recordNo2);
				if (num != 0)
				{
					return num;
				}
			}
			return TimeSpan.Compare(timeSpan, timeSpan2);
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x0013B14C File Offset: 0x0013A54C
		public override int CompareValueTo(int recordNo, object value)
		{
			if (this.NullValue == value)
			{
				if (this.IsNull(recordNo))
				{
					return 0;
				}
				return 1;
			}
			else
			{
				TimeSpan timeSpan = this.values[recordNo];
				if (TimeSpanStorage.defaultValue == timeSpan && this.IsNull(recordNo))
				{
					return -1;
				}
				return timeSpan.CompareTo((TimeSpan)value);
			}
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x0013B1A4 File Offset: 0x0013A5A4
		private static TimeSpan ConvertToTimeSpan(object value)
		{
			Type type = value.GetType();
			if (type == typeof(string))
			{
				return TimeSpan.Parse((string)value);
			}
			if (type == typeof(int))
			{
				return new TimeSpan((long)((int)value));
			}
			if (type == typeof(long))
			{
				return new TimeSpan((long)value);
			}
			return (TimeSpan)value;
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x0013B21C File Offset: 0x0013A61C
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = TimeSpanStorage.ConvertToTimeSpan(value);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x0013B250 File Offset: 0x0013A650
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x0013B280 File Offset: 0x0013A680
		public override object Get(int record)
		{
			TimeSpan timeSpan = this.values[record];
			if (timeSpan != TimeSpanStorage.defaultValue)
			{
				return timeSpan;
			}
			return base.GetBits(record);
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x0013B2B8 File Offset: 0x0013A6B8
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = TimeSpanStorage.defaultValue;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = TimeSpanStorage.ConvertToTimeSpan(value);
			base.SetNullBit(record, false);
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x0013B304 File Offset: 0x0013A704
		public override void SetCapacity(int capacity)
		{
			TimeSpan[] array = new TimeSpan[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
			base.SetCapacity(capacity);
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x0013B34C File Offset: 0x0013A74C
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToTimeSpan(s);
		}

		// Token: 0x060032C6 RID: 12998 RVA: 0x0013B364 File Offset: 0x0013A764
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((TimeSpan)value);
		}

		// Token: 0x060032C7 RID: 12999 RVA: 0x0013B37C File Offset: 0x0013A77C
		protected override object GetEmptyStorage(int recordCount)
		{
			return new TimeSpan[recordCount];
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x0013B390 File Offset: 0x0013A790
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			TimeSpan[] array = (TimeSpan[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x0013B3C8 File Offset: 0x0013A7C8
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (TimeSpan[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001DC9 RID: 7625
		private static readonly TimeSpan defaultValue = TimeSpan.Zero;

		// Token: 0x04001DCA RID: 7626
		private TimeSpan[] values;
	}
}

using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x02000151 RID: 337
	internal sealed class Int64Storage : DataStorage
	{
		// Token: 0x0600156A RID: 5482 RVA: 0x00244408 File Offset: 0x00243808
		internal Int64Storage(DataColumn column)
			: base(column, typeof(long), 0L)
		{
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x00244438 File Offset: 0x00243838
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Sum:
				{
					long num = 0L;
					checked
					{
						foreach (int num2 in records)
						{
							if (base.HasValue(num2))
							{
								num += this.values[num2];
								flag = true;
							}
						}
						if (flag)
						{
							return num;
						}
						return this.NullValue;
					}
				}
				case AggregateType.Mean:
				{
					decimal num3 = 0m;
					int num4 = 0;
					foreach (int num5 in records)
					{
						if (base.HasValue(num5))
						{
							num3 += this.values[num5];
							num4++;
							flag = true;
						}
					}
					if (flag)
					{
						long num6 = (long)(num3 / num4);
						return num6;
					}
					return this.NullValue;
				}
				case AggregateType.Min:
				{
					long num7 = long.MaxValue;
					foreach (int num8 in records)
					{
						if (base.HasValue(num8))
						{
							num7 = Math.Min(this.values[num8], num7);
							flag = true;
						}
					}
					if (flag)
					{
						return num7;
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					long num9 = long.MinValue;
					foreach (int num10 in records)
					{
						if (base.HasValue(num10))
						{
							num9 = Math.Max(this.values[num10], num9);
							flag = true;
						}
					}
					if (flag)
					{
						return num9;
					}
					return this.NullValue;
				}
				case AggregateType.First:
					if (records.Length > 0)
					{
						return this.values[records[0]];
					}
					return null;
				case AggregateType.Count:
					return base.Aggregate(records, kind);
				case AggregateType.Var:
				case AggregateType.StDev:
				{
					int num11 = 0;
					double num12 = 0.0;
					double num13 = 0.0;
					foreach (int num14 in records)
					{
						if (base.HasValue(num14))
						{
							num12 += (double)this.values[num14];
							num13 += (double)this.values[num14] * (double)this.values[num14];
							num11++;
						}
					}
					if (num11 <= 1)
					{
						return this.NullValue;
					}
					double num15 = (double)num11 * num13 - num12 * num12;
					double num16 = num15 / (num12 * num12);
					if (num16 < 1E-15 || num15 < 0.0)
					{
						num15 = 0.0;
					}
					else
					{
						num15 /= (double)(num11 * (num11 - 1));
					}
					if (kind == AggregateType.StDev)
					{
						return Math.Sqrt(num15);
					}
					return num15;
				}
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(long));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x00244768 File Offset: 0x00243B68
		public override int Compare(int recordNo1, int recordNo2)
		{
			long num = this.values[recordNo1];
			long num2 = this.values[recordNo2];
			if (num == 0L || num2 == 0L)
			{
				int num3 = base.CompareBits(recordNo1, recordNo2);
				if (num3 != 0)
				{
					return num3;
				}
			}
			if (num < num2)
			{
				return -1;
			}
			if (num <= num2)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x002447B8 File Offset: 0x00243BB8
		public override int CompareValueTo(int recordNo, object value)
		{
			if (this.NullValue == value)
			{
				if (!base.HasValue(recordNo))
				{
					return 0;
				}
				return 1;
			}
			else
			{
				long num = this.values[recordNo];
				if (0L == num && !base.HasValue(recordNo))
				{
					return -1;
				}
				return num.CompareTo((long)value);
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00244808 File Offset: 0x00243C08
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToInt64(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x00244848 File Offset: 0x00243C48
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00244878 File Offset: 0x00243C78
		public override object Get(int record)
		{
			long num = this.values[record];
			if (num != 0L)
			{
				return num;
			}
			return base.GetBits(record);
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x002448A8 File Offset: 0x00243CA8
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = 0L;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = ((IConvertible)value).ToInt64(base.FormatProvider);
			base.SetNullBit(record, false);
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x002448F8 File Offset: 0x00243CF8
		public override void SetCapacity(int capacity)
		{
			long[] array = new long[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
			base.SetCapacity(capacity);
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x00244948 File Offset: 0x00243D48
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToInt64(s);
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x00244968 File Offset: 0x00243D68
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((long)value);
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x00244988 File Offset: 0x00243D88
		protected override object GetEmptyStorage(int recordCount)
		{
			return new long[recordCount];
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x002449A8 File Offset: 0x00243DA8
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			long[] array = (long[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, !base.HasValue(record));
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x002449E8 File Offset: 0x00243DE8
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (long[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04000CA2 RID: 3234
		private const long defaultValue = 0L;

		// Token: 0x04000CA3 RID: 3235
		private long[] values;
	}
}

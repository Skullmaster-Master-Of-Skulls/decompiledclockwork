using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x0200032A RID: 810
	internal sealed class UInt64Storage : DataStorage
	{
		// Token: 0x060032E7 RID: 13031 RVA: 0x0013BF20 File Offset: 0x0013B320
		public UInt64Storage(DataColumn column)
			: base(column, typeof(ulong), 0UL, StorageType.UInt64)
		{
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x0013BF48 File Offset: 0x0013B348
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Sum:
				{
					ulong num = 0UL;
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
						ulong num6 = (ulong)(num3 / num4);
						return num6;
					}
					return this.NullValue;
				}
				case AggregateType.Min:
				{
					ulong num7 = ulong.MaxValue;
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
					ulong num9 = 0UL;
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
					if (records.Length != 0)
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
							num12 += this.values[num14];
							num13 += this.values[num14] * this.values[num14];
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
				throw ExprException.Overflow(typeof(ulong));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x0013C260 File Offset: 0x0013B660
		public override int Compare(int recordNo1, int recordNo2)
		{
			ulong num = this.values[recordNo1];
			ulong num2 = this.values[recordNo2];
			if (num.Equals(0UL) || num2.Equals(0UL))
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

		// Token: 0x060032EA RID: 13034 RVA: 0x0013C2B0 File Offset: 0x0013B6B0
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
				ulong num = this.values[recordNo];
				if (num == 0UL && !base.HasValue(recordNo))
				{
					return -1;
				}
				return num.CompareTo((ulong)value);
			}
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x0013C2F8 File Offset: 0x0013B6F8
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToUInt64(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x0013C334 File Offset: 0x0013B734
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x0013C35C File Offset: 0x0013B75C
		public override object Get(int record)
		{
			ulong num = this.values[record];
			if (!num.Equals(0UL))
			{
				return num;
			}
			return base.GetBits(record);
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x0013C38C File Offset: 0x0013B78C
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = 0UL;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = ((IConvertible)value).ToUInt64(base.FormatProvider);
			base.SetNullBit(record, false);
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x0013C3D8 File Offset: 0x0013B7D8
		public override void SetCapacity(int capacity)
		{
			ulong[] array = new ulong[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
			base.SetCapacity(capacity);
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x0013C420 File Offset: 0x0013B820
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToUInt64(s);
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x0013C438 File Offset: 0x0013B838
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((ulong)value);
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x0013C450 File Offset: 0x0013B850
		protected override object GetEmptyStorage(int recordCount)
		{
			return new ulong[recordCount];
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x0013C464 File Offset: 0x0013B864
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			ulong[] array = (ulong[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, !base.HasValue(record));
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x0013C498 File Offset: 0x0013B898
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (ulong[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001DCF RID: 7631
		private const ulong defaultValue = 0UL;

		// Token: 0x04001DD0 RID: 7632
		private ulong[] values;
	}
}

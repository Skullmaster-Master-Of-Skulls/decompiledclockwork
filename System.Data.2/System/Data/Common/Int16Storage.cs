using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x02000304 RID: 772
	internal sealed class Int16Storage : DataStorage
	{
		// Token: 0x060030E5 RID: 12517 RVA: 0x001304FC File Offset: 0x0012F8FC
		internal Int16Storage(DataColumn column)
			: base(column, typeof(short), 0, StorageType.Int16)
		{
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x00130524 File Offset: 0x0012F924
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
								num += unchecked((long)this.values[num2]);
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
					long num3 = 0L;
					int num4 = 0;
					foreach (int num5 in records)
					{
						if (base.HasValue(num5))
						{
							checked
							{
								num3 += unchecked((long)this.values[num5]);
							}
							num4++;
							flag = true;
						}
					}
					checked
					{
						if (flag)
						{
							short num6 = (short)(num3 / unchecked((long)num4));
							return num6;
						}
						return this.NullValue;
					}
				}
				case AggregateType.Min:
				{
					short num7 = short.MaxValue;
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
					short num9 = short.MinValue;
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
				{
					int num11 = 0;
					for (int m = 0; m < records.Length; m++)
					{
						if (base.HasValue(records[m]))
						{
							num11++;
						}
					}
					return num11;
				}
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
				throw ExprException.Overflow(typeof(short));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060030E7 RID: 12519 RVA: 0x0013084C File Offset: 0x0012FC4C
		public override int Compare(int recordNo1, int recordNo2)
		{
			short num = this.values[recordNo1];
			short num2 = this.values[recordNo2];
			if (num == 0 || num2 == 0)
			{
				int num3 = base.CompareBits(recordNo1, recordNo2);
				if (num3 != 0)
				{
					return num3;
				}
			}
			return (int)(num - num2);
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x00130884 File Offset: 0x0012FC84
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
				short num = this.values[recordNo];
				if (num == 0 && !base.HasValue(recordNo))
				{
					return -1;
				}
				return num.CompareTo((short)value);
			}
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x001308CC File Offset: 0x0012FCCC
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToInt16(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x00130908 File Offset: 0x0012FD08
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x00130930 File Offset: 0x0012FD30
		public override object Get(int record)
		{
			short num = this.values[record];
			if (num != 0)
			{
				return num;
			}
			return base.GetBits(record);
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x00130958 File Offset: 0x0012FD58
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = 0;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = ((IConvertible)value).ToInt16(base.FormatProvider);
			base.SetNullBit(record, false);
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x001309A4 File Offset: 0x0012FDA4
		public override void SetCapacity(int capacity)
		{
			short[] array = new short[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
			base.SetCapacity(capacity);
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x001309EC File Offset: 0x0012FDEC
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToInt16(s);
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x00130A04 File Offset: 0x0012FE04
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((short)value);
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x00130A1C File Offset: 0x0012FE1C
		protected override object GetEmptyStorage(int recordCount)
		{
			return new short[recordCount];
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x00130A30 File Offset: 0x0012FE30
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			short[] array = (short[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, !base.HasValue(record));
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x00130A64 File Offset: 0x0012FE64
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (short[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001D64 RID: 7524
		private const short defaultValue = 0;

		// Token: 0x04001D65 RID: 7525
		private short[] values;
	}
}

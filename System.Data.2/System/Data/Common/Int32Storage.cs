using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x02000305 RID: 773
	internal sealed class Int32Storage : DataStorage
	{
		// Token: 0x060030F3 RID: 12531 RVA: 0x00130A84 File Offset: 0x0012FE84
		internal Int32Storage(DataColumn column)
			: base(column, typeof(int), 0, StorageType.Int32)
		{
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x00130AAC File Offset: 0x0012FEAC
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
							int num6 = (int)(num3 / unchecked((long)num4));
							return num6;
						}
						return this.NullValue;
					}
				}
				case AggregateType.Min:
				{
					int num7 = int.MaxValue;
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
					int num9 = int.MinValue;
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
				throw ExprException.Overflow(typeof(int));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x00130DD4 File Offset: 0x001301D4
		public override int Compare(int recordNo1, int recordNo2)
		{
			int num = this.values[recordNo1];
			int num2 = this.values[recordNo2];
			if (num == 0 || num2 == 0)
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

		// Token: 0x060030F6 RID: 12534 RVA: 0x00130E14 File Offset: 0x00130214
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
				int num = this.values[recordNo];
				if (num == 0 && !base.HasValue(recordNo))
				{
					return -1;
				}
				return num.CompareTo((int)value);
			}
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x00130E5C File Offset: 0x0013025C
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToInt32(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x00130E98 File Offset: 0x00130298
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x00130EC0 File Offset: 0x001302C0
		public override object Get(int record)
		{
			int num = this.values[record];
			if (num != 0)
			{
				return num;
			}
			return base.GetBits(record);
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x00130EE8 File Offset: 0x001302E8
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = 0;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = ((IConvertible)value).ToInt32(base.FormatProvider);
			base.SetNullBit(record, false);
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x00130F34 File Offset: 0x00130334
		public override void SetCapacity(int capacity)
		{
			int[] array = new int[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
			base.SetCapacity(capacity);
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x00130F7C File Offset: 0x0013037C
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToInt32(s);
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x00130F94 File Offset: 0x00130394
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((int)value);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x00130FAC File Offset: 0x001303AC
		protected override object GetEmptyStorage(int recordCount)
		{
			return new int[recordCount];
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x00130FC0 File Offset: 0x001303C0
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			int[] array = (int[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, !base.HasValue(record));
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x00130FF4 File Offset: 0x001303F4
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (int[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001D66 RID: 7526
		private const int defaultValue = 0;

		// Token: 0x04001D67 RID: 7527
		private int[] values;
	}
}

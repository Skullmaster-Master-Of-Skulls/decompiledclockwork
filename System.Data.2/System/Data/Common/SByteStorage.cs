using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x0200030F RID: 783
	internal sealed class SByteStorage : DataStorage
	{
		// Token: 0x06003178 RID: 12664 RVA: 0x00132F48 File Offset: 0x00132348
		public SByteStorage(DataColumn column)
			: base(column, typeof(sbyte), 0, StorageType.SByte)
		{
		}

		// Token: 0x06003179 RID: 12665 RVA: 0x00132F70 File Offset: 0x00132370
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			checked
			{
				try
				{
					switch (kind)
					{
					case AggregateType.Sum:
					{
						long num = 0L;
						foreach (int num2 in records)
						{
							if (!this.IsNull(num2))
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
					case AggregateType.Mean:
					{
						long num3 = 0L;
						int num4 = 0;
						foreach (int num5 in records)
						{
							if (!this.IsNull(num5))
							{
								num3 += unchecked((long)this.values[num5]);
								unchecked
								{
									num4++;
									flag = true;
								}
							}
						}
						if (flag)
						{
							sbyte b = (sbyte)(num3 / unchecked((long)num4));
							return b;
						}
						return this.NullValue;
					}
					case AggregateType.Min:
					{
						sbyte b2 = sbyte.MaxValue;
						foreach (int num6 in records)
						{
							if (!this.IsNull(num6))
							{
								b2 = Math.Min(this.values[num6], b2);
								flag = true;
							}
						}
						if (flag)
						{
							return b2;
						}
						return this.NullValue;
					}
					case AggregateType.Max:
					{
						sbyte b3 = sbyte.MinValue;
						foreach (int num7 in records)
						{
							if (!this.IsNull(num7))
							{
								b3 = Math.Max(this.values[num7], b3);
								flag = true;
							}
						}
						if (flag)
						{
							return b3;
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
						int num8 = 0;
						double num9 = 0.0;
						double num10 = 0.0;
						unchecked
						{
							foreach (int num11 in records)
							{
								if (!this.IsNull(num11))
								{
									num9 += (double)this.values[num11];
									num10 += (double)this.values[num11] * (double)this.values[num11];
									num8++;
								}
							}
							if (num8 <= 1)
							{
								return this.NullValue;
							}
							double num12 = (double)num8 * num10 - num9 * num9;
							double num13 = num12 / (num9 * num9);
							if (num13 < 1E-15 || num12 < 0.0)
							{
								num12 = 0.0;
							}
							else
							{
								num12 /= (double)(num8 * (num8 - 1));
							}
							if (kind == AggregateType.StDev)
							{
								return Math.Sqrt(num12);
							}
							return num12;
						}
					}
					}
				}
				catch (OverflowException)
				{
					throw ExprException.Overflow(typeof(sbyte));
				}
				throw ExceptionBuilder.AggregateException(kind, this.DataType);
			}
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x00133270 File Offset: 0x00132670
		public override int Compare(int recordNo1, int recordNo2)
		{
			sbyte b = this.values[recordNo1];
			sbyte b2 = this.values[recordNo2];
			if (b.Equals(0) || b2.Equals(0))
			{
				int num = base.CompareBits(recordNo1, recordNo2);
				if (num != 0)
				{
					return num;
				}
			}
			return b.CompareTo(b2);
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x001332BC File Offset: 0x001326BC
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
				sbyte b = this.values[recordNo];
				if (b == 0 && this.IsNull(recordNo))
				{
					return -1;
				}
				return b.CompareTo((sbyte)value);
			}
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x00133304 File Offset: 0x00132704
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToSByte(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x00133340 File Offset: 0x00132740
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x00133368 File Offset: 0x00132768
		public override object Get(int record)
		{
			sbyte b = this.values[record];
			if (!b.Equals(0))
			{
				return b;
			}
			return base.GetBits(record);
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x00133398 File Offset: 0x00132798
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = 0;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = ((IConvertible)value).ToSByte(base.FormatProvider);
			base.SetNullBit(record, false);
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x001333E4 File Offset: 0x001327E4
		public override void SetCapacity(int capacity)
		{
			sbyte[] array = new sbyte[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
			base.SetCapacity(capacity);
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x0013342C File Offset: 0x0013282C
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToSByte(s);
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x00133444 File Offset: 0x00132844
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((sbyte)value);
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x0013345C File Offset: 0x0013285C
		protected override object GetEmptyStorage(int recordCount)
		{
			return new sbyte[recordCount];
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x00133470 File Offset: 0x00132870
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			sbyte[] array = (sbyte[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x001334A0 File Offset: 0x001328A0
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (sbyte[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001D8B RID: 7563
		private const sbyte defaultValue = 0;

		// Token: 0x04001D8C RID: 7564
		private sbyte[] values;
	}
}

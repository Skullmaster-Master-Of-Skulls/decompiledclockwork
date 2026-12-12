using System;
using System.Collections;
using System.Xml;

namespace System.Data.Common
{
	// Token: 0x02000312 RID: 786
	internal sealed class SingleStorage : DataStorage
	{
		// Token: 0x06003188 RID: 12680 RVA: 0x00133614 File Offset: 0x00132A14
		public SingleStorage(DataColumn column)
			: base(column, typeof(float), 0f, StorageType.Single)
		{
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x00133640 File Offset: 0x00132A40
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Sum:
				{
					float num = 0f;
					foreach (int num2 in records)
					{
						if (!this.IsNull(num2))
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
				case AggregateType.Mean:
				{
					double num3 = 0.0;
					int num4 = 0;
					foreach (int num5 in records)
					{
						if (!this.IsNull(num5))
						{
							num3 += (double)this.values[num5];
							num4++;
							flag = true;
						}
					}
					if (flag)
					{
						float num6 = (float)(num3 / (double)num4);
						return num6;
					}
					return this.NullValue;
				}
				case AggregateType.Min:
				{
					float num7 = float.MaxValue;
					foreach (int num8 in records)
					{
						if (!this.IsNull(num8))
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
					float num9 = float.MinValue;
					foreach (int num10 in records)
					{
						if (!this.IsNull(num10))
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
						if (!this.IsNull(num14))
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
				throw ExprException.Overflow(typeof(float));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x0600318A RID: 12682 RVA: 0x00133950 File Offset: 0x00132D50
		public override int Compare(int recordNo1, int recordNo2)
		{
			float num = this.values[recordNo1];
			float num2 = this.values[recordNo2];
			if (num == 0f || num2 == 0f)
			{
				int num3 = base.CompareBits(recordNo1, recordNo2);
				if (num3 != 0)
				{
					return num3;
				}
			}
			return num.CompareTo(num2);
		}

		// Token: 0x0600318B RID: 12683 RVA: 0x00133998 File Offset: 0x00132D98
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
				float num = this.values[recordNo];
				if (0f == num && this.IsNull(recordNo))
				{
					return -1;
				}
				return num.CompareTo((float)value);
			}
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x001339E4 File Offset: 0x00132DE4
		public override object ConvertValue(object value)
		{
			if (this.NullValue != value)
			{
				if (value != null)
				{
					value = ((IConvertible)value).ToSingle(base.FormatProvider);
				}
				else
				{
					value = this.NullValue;
				}
			}
			return value;
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x00133A20 File Offset: 0x00132E20
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x00133A48 File Offset: 0x00132E48
		public override object Get(int record)
		{
			float num = this.values[record];
			if (num != 0f)
			{
				return num;
			}
			return base.GetBits(record);
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x00133A74 File Offset: 0x00132E74
		public override void Set(int record, object value)
		{
			if (this.NullValue == value)
			{
				this.values[record] = 0f;
				base.SetNullBit(record, true);
				return;
			}
			this.values[record] = ((IConvertible)value).ToSingle(base.FormatProvider);
			base.SetNullBit(record, false);
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x00133AC4 File Offset: 0x00132EC4
		public override void SetCapacity(int capacity)
		{
			float[] array = new float[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
			base.SetCapacity(capacity);
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x00133B0C File Offset: 0x00132F0C
		public override object ConvertXmlToObject(string s)
		{
			return XmlConvert.ToSingle(s);
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x00133B24 File Offset: 0x00132F24
		public override string ConvertObjectToXml(object value)
		{
			return XmlConvert.ToString((float)value);
		}

		// Token: 0x06003193 RID: 12691 RVA: 0x00133B3C File Offset: 0x00132F3C
		protected override object GetEmptyStorage(int recordCount)
		{
			return new float[recordCount];
		}

		// Token: 0x06003194 RID: 12692 RVA: 0x00133B50 File Offset: 0x00132F50
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			float[] array = (float[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x06003195 RID: 12693 RVA: 0x00133B80 File Offset: 0x00132F80
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (float[])store;
			base.SetNullStorage(nullbits);
		}

		// Token: 0x04001DAC RID: 7596
		private const float defaultValue = 0f;

		// Token: 0x04001DAD RID: 7597
		private float[] values;
	}
}

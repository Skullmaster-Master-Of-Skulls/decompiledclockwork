using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000199 RID: 409
	internal sealed class SqlStringStorage : DataStorage
	{
		// Token: 0x060017FF RID: 6143 RVA: 0x0024FB08 File Offset: 0x0024EF08
		public SqlStringStorage(DataColumn column)
			: base(column, typeof(SqlString), SqlString.Null, SqlString.Null)
		{
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x0024FB48 File Offset: 0x0024EF48
		public override object Aggregate(int[] recordNos, AggregateType kind)
		{
			try
			{
				switch (kind)
				{
				case AggregateType.Min:
				{
					int num = -1;
					int i;
					for (i = 0; i < recordNos.Length; i++)
					{
						if (!this.IsNull(recordNos[i]))
						{
							num = recordNos[i];
							break;
						}
					}
					if (num >= 0)
					{
						for (i++; i < recordNos.Length; i++)
						{
							if (!this.IsNull(recordNos[i]) && this.Compare(num, recordNos[i]) > 0)
							{
								num = recordNos[i];
							}
						}
						return this.Get(num);
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					int num2 = -1;
					int i;
					for (i = 0; i < recordNos.Length; i++)
					{
						if (!this.IsNull(recordNos[i]))
						{
							num2 = recordNos[i];
							break;
						}
					}
					if (num2 >= 0)
					{
						for (i++; i < recordNos.Length; i++)
						{
							if (this.Compare(num2, recordNos[i]) < 0)
							{
								num2 = recordNos[i];
							}
						}
						return this.Get(num2);
					}
					return this.NullValue;
				}
				case AggregateType.Count:
				{
					int num3 = 0;
					for (int i = 0; i < recordNos.Length; i++)
					{
						if (!this.IsNull(recordNos[i]))
						{
							num3++;
						}
					}
					return num3;
				}
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(SqlString));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x0024FCA8 File Offset: 0x0024F0A8
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.Compare(this.values[recordNo1], this.values[recordNo2]);
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x0024FCE8 File Offset: 0x0024F0E8
		public int Compare(SqlString valueNo1, SqlString valueNo2)
		{
			if (valueNo1.IsNull && valueNo2.IsNull)
			{
				return 0;
			}
			if (valueNo1.IsNull)
			{
				return -1;
			}
			if (valueNo2.IsNull)
			{
				return 1;
			}
			return this.Table.Compare(valueNo1.Value, valueNo2.Value);
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x0024FD38 File Offset: 0x0024F138
		public override int CompareValueTo(int recordNo, object value)
		{
			return this.Compare(this.values[recordNo], (SqlString)value);
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x0024FD68 File Offset: 0x0024F168
		public override object ConvertValue(object value)
		{
			if (value != null)
			{
				return SqlConvert.ConvertToSqlString(value);
			}
			return this.NullValue;
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x0024FD98 File Offset: 0x0024F198
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0024FDC8 File Offset: 0x0024F1C8
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0024FDF8 File Offset: 0x0024F1F8
		public override int GetStringLength(int record)
		{
			SqlString sqlString = this.values[record];
			if (!sqlString.IsNull)
			{
				return sqlString.Value.Length;
			}
			return 0;
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x0024FE38 File Offset: 0x0024F238
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0024FE58 File Offset: 0x0024F258
		public override void Set(int record, object value)
		{
			this.values[record] = SqlConvert.ConvertToSqlString(value);
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0024FE88 File Offset: 0x0024F288
		public override void SetCapacity(int capacity)
		{
			SqlString[] array = new SqlString[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0024FEC8 File Offset: 0x0024F2C8
		public override object ConvertXmlToObject(string s)
		{
			SqlString sqlString = default(SqlString);
			string text = "<col>" + s + "</col>";
			StringReader stringReader = new StringReader(text);
			IXmlSerializable xmlSerializable = sqlString;
			using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return (SqlString)xmlSerializable;
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x0024FF48 File Offset: 0x0024F348
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x0024FFA8 File Offset: 0x0024F3A8
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlString[recordCount];
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0024FFC8 File Offset: 0x0024F3C8
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlString[] array = (SqlString[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x00250018 File Offset: 0x0024F418
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlString[])store;
		}

		// Token: 0x04000D18 RID: 3352
		private SqlString[] values;
	}
}

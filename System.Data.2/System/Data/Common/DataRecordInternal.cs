using System;
using System.ComponentModel;
using System.Data.ProviderBase;

namespace System.Data.Common
{
	// Token: 0x0200032E RID: 814
	internal sealed class DataRecordInternal : DbDataRecord, ICustomTypeDescriptor
	{
		// Token: 0x0600332B RID: 13099 RVA: 0x0013C6B4 File Offset: 0x0013BAB4
		internal DataRecordInternal(SchemaInfo[] schemaInfo, object[] values, PropertyDescriptorCollection descriptors, FieldNameLookup fieldNameLookup)
		{
			this._schemaInfo = schemaInfo;
			this._values = values;
			this._propertyDescriptors = descriptors;
			this._fieldNameLookup = fieldNameLookup;
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x0013C6E4 File Offset: 0x0013BAE4
		internal DataRecordInternal(object[] values, PropertyDescriptorCollection descriptors, FieldNameLookup fieldNameLookup)
		{
			this._values = values;
			this._propertyDescriptors = descriptors;
			this._fieldNameLookup = fieldNameLookup;
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x0013C70C File Offset: 0x0013BB0C
		internal void SetSchemaInfo(SchemaInfo[] schemaInfo)
		{
			this._schemaInfo = schemaInfo;
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x0600332E RID: 13102 RVA: 0x0013C720 File Offset: 0x0013BB20
		public override int FieldCount
		{
			get
			{
				return this._schemaInfo.Length;
			}
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x0013C738 File Offset: 0x0013BB38
		public override int GetValues(object[] values)
		{
			if (values == null)
			{
				throw ADP.ArgumentNull("values");
			}
			int num = ((values.Length < this._schemaInfo.Length) ? values.Length : this._schemaInfo.Length);
			for (int i = 0; i < num; i++)
			{
				values[i] = this._values[i];
			}
			return num;
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x0013C788 File Offset: 0x0013BB88
		public override string GetName(int i)
		{
			return this._schemaInfo[i].name;
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x0013C7A8 File Offset: 0x0013BBA8
		public override object GetValue(int i)
		{
			return this._values[i];
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x0013C7C0 File Offset: 0x0013BBC0
		public override string GetDataTypeName(int i)
		{
			return this._schemaInfo[i].typeName;
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x0013C7E0 File Offset: 0x0013BBE0
		public override Type GetFieldType(int i)
		{
			return this._schemaInfo[i].type;
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x0013C800 File Offset: 0x0013BC00
		public override int GetOrdinal(string name)
		{
			return this._fieldNameLookup.GetOrdinal(name);
		}

		// Token: 0x1700082A RID: 2090
		public override object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x1700082B RID: 2091
		public override object this[string name]
		{
			get
			{
				return this.GetValue(this.GetOrdinal(name));
			}
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x0013C84C File Offset: 0x0013BC4C
		public override bool GetBoolean(int i)
		{
			return (bool)this._values[i];
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x0013C868 File Offset: 0x0013BC68
		public override byte GetByte(int i)
		{
			return (byte)this._values[i];
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x0013C884 File Offset: 0x0013BC84
		public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			int num = 0;
			byte[] array = (byte[])this._values[i];
			num = array.Length;
			if (dataIndex > 2147483647L)
			{
				throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
			}
			int num2 = (int)dataIndex;
			if (buffer == null)
			{
				return (long)num;
			}
			try
			{
				if (num2 < num)
				{
					if (num2 + length > num)
					{
						num -= num2;
					}
					else
					{
						num = length;
					}
				}
				Array.Copy(array, num2, buffer, bufferIndex, num);
			}
			catch (Exception ex)
			{
				if (ADP.IsCatchableExceptionType(ex))
				{
					num = array.Length;
					if (length < 0)
					{
						throw ADP.InvalidDataLength((long)length);
					}
					if (bufferIndex < 0 || bufferIndex >= buffer.Length)
					{
						throw ADP.InvalidDestinationBufferIndex(length, bufferIndex, "bufferIndex");
					}
					if (dataIndex < 0L || dataIndex >= (long)num)
					{
						throw ADP.InvalidSourceBufferIndex(length, dataIndex, "dataIndex");
					}
					if (num + bufferIndex > buffer.Length)
					{
						throw ADP.InvalidBufferSizeOrIndex(num, bufferIndex);
					}
				}
				throw;
			}
			return (long)num;
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x0013C968 File Offset: 0x0013BD68
		public override char GetChar(int i)
		{
			string text = (string)this._values[i];
			char[] array = text.ToCharArray();
			return array[0];
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x0013C990 File Offset: 0x0013BD90
		public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			int num = 0;
			string text = (string)this._values[i];
			char[] array = text.ToCharArray();
			num = array.Length;
			if (dataIndex > 2147483647L)
			{
				throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
			}
			int num2 = (int)dataIndex;
			if (buffer == null)
			{
				return (long)num;
			}
			try
			{
				if (num2 < num)
				{
					if (num2 + length > num)
					{
						num -= num2;
					}
					else
					{
						num = length;
					}
				}
				Array.Copy(array, num2, buffer, bufferIndex, num);
			}
			catch (Exception ex)
			{
				if (ADP.IsCatchableExceptionType(ex))
				{
					num = array.Length;
					if (length < 0)
					{
						throw ADP.InvalidDataLength((long)length);
					}
					if (bufferIndex < 0 || bufferIndex >= buffer.Length)
					{
						throw ADP.InvalidDestinationBufferIndex(buffer.Length, bufferIndex, "bufferIndex");
					}
					if (num2 < 0 || num2 >= num)
					{
						throw ADP.InvalidSourceBufferIndex(num, dataIndex, "dataIndex");
					}
					if (num + bufferIndex > buffer.Length)
					{
						throw ADP.InvalidBufferSizeOrIndex(num, bufferIndex);
					}
				}
				throw;
			}
			return (long)num;
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x0013CA7C File Offset: 0x0013BE7C
		public override Guid GetGuid(int i)
		{
			return (Guid)this._values[i];
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x0013CA98 File Offset: 0x0013BE98
		public override short GetInt16(int i)
		{
			return (short)this._values[i];
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x0013CAB4 File Offset: 0x0013BEB4
		public override int GetInt32(int i)
		{
			return (int)this._values[i];
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x0013CAD0 File Offset: 0x0013BED0
		public override long GetInt64(int i)
		{
			return (long)this._values[i];
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x0013CAEC File Offset: 0x0013BEEC
		public override float GetFloat(int i)
		{
			return (float)this._values[i];
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x0013CB08 File Offset: 0x0013BF08
		public override double GetDouble(int i)
		{
			return (double)this._values[i];
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x0013CB24 File Offset: 0x0013BF24
		public override string GetString(int i)
		{
			return (string)this._values[i];
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x0013CB40 File Offset: 0x0013BF40
		public override decimal GetDecimal(int i)
		{
			return (decimal)this._values[i];
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x0013CB5C File Offset: 0x0013BF5C
		public override DateTime GetDateTime(int i)
		{
			return (DateTime)this._values[i];
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x0013CB78 File Offset: 0x0013BF78
		public override bool IsDBNull(int i)
		{
			object obj = this._values[i];
			return obj == null || Convert.IsDBNull(obj);
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x0013CB9C File Offset: 0x0013BF9C
		AttributeCollection ICustomTypeDescriptor.GetAttributes()
		{
			return new AttributeCollection(null);
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x0013CBB0 File Offset: 0x0013BFB0
		string ICustomTypeDescriptor.GetClassName()
		{
			return null;
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x0013CBC0 File Offset: 0x0013BFC0
		string ICustomTypeDescriptor.GetComponentName()
		{
			return null;
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x0013CBD0 File Offset: 0x0013BFD0
		TypeConverter ICustomTypeDescriptor.GetConverter()
		{
			return null;
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x0013CBE0 File Offset: 0x0013BFE0
		EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
		{
			return null;
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x0013CBF0 File Offset: 0x0013BFF0
		PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
		{
			return null;
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x0013CC00 File Offset: 0x0013C000
		object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
		{
			return null;
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x0013CC10 File Offset: 0x0013C010
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x0013CC24 File Offset: 0x0013C024
		EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
		{
			return new EventDescriptorCollection(null);
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x0013CC38 File Offset: 0x0013C038
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
		{
			return ((ICustomTypeDescriptor)this).GetProperties(null);
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x0013CC4C File Offset: 0x0013C04C
		PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
		{
			if (this._propertyDescriptors == null)
			{
				this._propertyDescriptors = new PropertyDescriptorCollection(null);
			}
			return this._propertyDescriptors;
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x0013CC74 File Offset: 0x0013C074
		object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x04001E01 RID: 7681
		private SchemaInfo[] _schemaInfo;

		// Token: 0x04001E02 RID: 7682
		private object[] _values;

		// Token: 0x04001E03 RID: 7683
		private PropertyDescriptorCollection _propertyDescriptors;

		// Token: 0x04001E04 RID: 7684
		private FieldNameLookup _fieldNameLookup;
	}
}

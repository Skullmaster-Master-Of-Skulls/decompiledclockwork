using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x0200019A RID: 410
	internal sealed class SqlUdtStorage : DataStorage
	{
		// Token: 0x06001810 RID: 6160 RVA: 0x00250038 File Offset: 0x0024F438
		public SqlUdtStorage(DataColumn column, Type type)
			: this(column, type, SqlUdtStorage.GetStaticNullForUdtType(type))
		{
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x00250058 File Offset: 0x0024F458
		private SqlUdtStorage(DataColumn column, Type type, object nullValue)
			: base(column, type, nullValue, nullValue, typeof(ICloneable).IsAssignableFrom(type))
		{
			this.implementsIXmlSerializable = typeof(IXmlSerializable).IsAssignableFrom(type);
			this.implementsIComparable = typeof(IComparable).IsAssignableFrom(type);
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x002500B8 File Offset: 0x0024F4B8
		internal static object GetStaticNullForUdtType(Type type)
		{
			object obj;
			if (!SqlUdtStorage.TypeToNull.TryGetValue(type, out obj))
			{
				PropertyInfo property = type.GetProperty("Null", BindingFlags.Static | BindingFlags.Public);
				if (property != null)
				{
					obj = property.GetValue(null, null);
				}
				else
				{
					FieldInfo field = type.GetField("Null", BindingFlags.Static | BindingFlags.Public);
					if (field == null)
					{
						throw ExceptionBuilder.INullableUDTwithoutStaticNull(type.AssemblyQualifiedName);
					}
					obj = field.GetValue(null);
				}
				lock (SqlUdtStorage.TypeToNull)
				{
					SqlUdtStorage.TypeToNull[type] = obj;
				}
			}
			return obj;
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x00250158 File Offset: 0x0024F558
		public override bool IsNull(int record)
		{
			return ((INullable)this.values[record]).IsNull;
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x00250178 File Offset: 0x0024F578
		public override object Aggregate(int[] records, AggregateType kind)
		{
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x00250198 File Offset: 0x0024F598
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.CompareValueTo(recordNo1, this.values[recordNo2]);
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x002501B8 File Offset: 0x0024F5B8
		public override int CompareValueTo(int recordNo1, object value)
		{
			if (DBNull.Value == value)
			{
				value = this.NullValue;
			}
			if (this.implementsIComparable)
			{
				IComparable comparable = (IComparable)this.values[recordNo1];
				return comparable.CompareTo(value);
			}
			if (this.NullValue != value)
			{
				throw ExceptionBuilder.IComparableNotImplemented(this.DataType.AssemblyQualifiedName);
			}
			INullable nullable = (INullable)this.values[recordNo1];
			if (!nullable.IsNull)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x00250228 File Offset: 0x0024F628
		public override void Copy(int recordNo1, int recordNo2)
		{
			base.CopyBits(recordNo1, recordNo2);
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x00250258 File Offset: 0x0024F658
		public override object Get(int recordNo)
		{
			return this.values[recordNo];
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x00250278 File Offset: 0x0024F678
		public override void Set(int recordNo, object value)
		{
			if (DBNull.Value == value)
			{
				this.values[recordNo] = this.NullValue;
				base.SetNullBit(recordNo, true);
				return;
			}
			if (value == null)
			{
				if (this.IsValueType)
				{
					throw ExceptionBuilder.StorageSetFailed();
				}
				this.values[recordNo] = this.NullValue;
				base.SetNullBit(recordNo, true);
				return;
			}
			else
			{
				if (!this.DataType.IsInstanceOfType(value))
				{
					throw ExceptionBuilder.StorageSetFailed();
				}
				this.values[recordNo] = value;
				base.SetNullBit(recordNo, false);
				return;
			}
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x002502F8 File Offset: 0x0024F6F8
		public override void SetCapacity(int capacity)
		{
			object[] array = new object[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
			base.SetCapacity(capacity);
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x00250348 File Offset: 0x0024F748
		public override object ConvertXmlToObject(string s)
		{
			if (this.implementsIXmlSerializable)
			{
				object obj = Activator.CreateInstance(this.DataType, true);
				string text = "<col>" + s + "</col>";
				StringReader stringReader = new StringReader(text);
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					((IXmlSerializable)obj).ReadXml(xmlTextReader);
				}
				return obj;
			}
			StringReader stringReader2 = new StringReader(s);
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(this.DataType);
			return xmlSerializer.Deserialize(stringReader2);
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x002503E8 File Offset: 0x0024F7E8
		public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			if (xmlAttrib == null)
			{
				string text = xmlReader.GetAttribute("InstanceType", "urn:schemas-microsoft-com:xml-msdata");
				if (text == null)
				{
					string attribute = xmlReader.GetAttribute("InstanceType", "http://www.w3.org/2001/XMLSchema-instance");
					if (attribute != null)
					{
						text = XSDSchema.XsdtoClr(attribute).FullName;
					}
				}
				Type type = ((text == null) ? this.DataType : Type.GetType(text));
				object obj = Activator.CreateInstance(type, true);
				((IXmlSerializable)obj).ReadXml(xmlReader);
				return obj;
			}
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(this.DataType, xmlAttrib);
			return xmlSerializer.Deserialize(xmlReader);
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x00250478 File Offset: 0x0024F878
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			if (this.implementsIXmlSerializable)
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					((IXmlSerializable)value).WriteXml(xmlTextWriter);
					goto IL_0047;
				}
			}
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(value.GetType());
			xmlSerializer.Serialize(stringWriter, value);
			IL_0047:
			return stringWriter.ToString();
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x002504F8 File Offset: 0x0024F8F8
		public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
			if (xmlAttrib == null)
			{
				((IXmlSerializable)value).WriteXml(xmlWriter);
				return;
			}
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(this.DataType, xmlAttrib);
			xmlSerializer.Serialize(xmlWriter, value);
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x00250538 File Offset: 0x0024F938
		protected override object GetEmptyStorage(int recordCount)
		{
			return new object[recordCount];
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x00250558 File Offset: 0x0024F958
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			object[] array = (object[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x00250588 File Offset: 0x0024F988
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (object[])store;
		}

		// Token: 0x04000D19 RID: 3353
		private object[] values;

		// Token: 0x04000D1A RID: 3354
		private readonly bool implementsIXmlSerializable;

		// Token: 0x04000D1B RID: 3355
		private readonly bool implementsIComparable;

		// Token: 0x04000D1C RID: 3356
		private static readonly Dictionary<Type, object> TypeToNull = new Dictionary<Type, object>();
	}
}

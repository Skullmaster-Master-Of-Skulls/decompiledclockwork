using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000159 RID: 345
	internal sealed class ObjectStorage : DataStorage
	{
		// Token: 0x0600159E RID: 5534 RVA: 0x00245358 File Offset: 0x00244758
		internal ObjectStorage(DataColumn column, Type type)
			: base(column, type, ObjectStorage.defaultValue, DBNull.Value, typeof(ICloneable).IsAssignableFrom(type))
		{
			this.implementsIXmlSerializable = typeof(IXmlSerializable).IsAssignableFrom(type);
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x002453A8 File Offset: 0x002447A8
		public override object Aggregate(int[] records, AggregateType kind)
		{
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x002453C8 File Offset: 0x002447C8
		public override int Compare(int recordNo1, int recordNo2)
		{
			object obj = this.values[recordNo1];
			object obj2 = this.values[recordNo2];
			if (obj == obj2)
			{
				return 0;
			}
			if (obj == null)
			{
				return -1;
			}
			if (obj2 == null)
			{
				return 1;
			}
			IComparable comparable = obj as IComparable;
			if (comparable != null)
			{
				try
				{
					return comparable.CompareTo(obj2);
				}
				catch (ArgumentException ex)
				{
					ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				}
			}
			return this.CompareWithFamilies(obj, obj2);
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x00245448 File Offset: 0x00244848
		public override int CompareValueTo(int recordNo1, object value)
		{
			object obj = this.Get(recordNo1);
			if (obj is IComparable && value.GetType() == obj.GetType())
			{
				return ((IComparable)obj).CompareTo(value);
			}
			if (obj == value)
			{
				return 0;
			}
			if (obj == null)
			{
				if (this.NullValue == value)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (this.NullValue == value || value == null)
				{
					return 1;
				}
				return this.CompareWithFamilies(obj, value);
			}
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x002454B8 File Offset: 0x002448B8
		private int CompareTo(object valueNo1, object valueNo2)
		{
			if (valueNo1 == null)
			{
				return -1;
			}
			if (valueNo2 == null)
			{
				return 1;
			}
			if (valueNo1 == valueNo2)
			{
				return 0;
			}
			if (valueNo1 == this.NullValue)
			{
				return -1;
			}
			if (valueNo2 == this.NullValue)
			{
				return 1;
			}
			if (valueNo1 is IComparable)
			{
				try
				{
					return ((IComparable)valueNo1).CompareTo(valueNo2);
				}
				catch (ArgumentException ex)
				{
					ExceptionBuilder.TraceExceptionWithoutRethrow(ex);
				}
			}
			return this.CompareWithFamilies(valueNo1, valueNo2);
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x00245538 File Offset: 0x00244938
		private int CompareWithFamilies(object valueNo1, object valueNo2)
		{
			ObjectStorage.Families family = this.GetFamily(valueNo1.GetType());
			ObjectStorage.Families family2 = this.GetFamily(valueNo2.GetType());
			if (family < family2)
			{
				return -1;
			}
			if (family > family2)
			{
				return 1;
			}
			switch (family)
			{
			case ObjectStorage.Families.DATETIME:
				valueNo1 = Convert.ToDateTime(valueNo1, base.FormatProvider);
				valueNo2 = Convert.ToDateTime(valueNo1, base.FormatProvider);
				goto IL_0138;
			case ObjectStorage.Families.NUMBER:
				valueNo1 = Convert.ToDouble(valueNo1, base.FormatProvider);
				valueNo2 = Convert.ToDouble(valueNo2, base.FormatProvider);
				goto IL_0138;
			case ObjectStorage.Families.BOOLEAN:
				valueNo1 = Convert.ToBoolean(valueNo1, base.FormatProvider);
				valueNo2 = Convert.ToBoolean(valueNo2, base.FormatProvider);
				goto IL_0138;
			case ObjectStorage.Families.ARRAY:
			{
				Array array = (Array)valueNo1;
				Array array2 = (Array)valueNo2;
				if (array.Length > array2.Length)
				{
					return 1;
				}
				if (array.Length < array2.Length)
				{
					return -1;
				}
				for (int i = 0; i < array.Length; i++)
				{
					int num = this.CompareTo(array.GetValue(i), array2.GetValue(i));
					if (num != 0)
					{
						return num;
					}
				}
				return 0;
			}
			}
			valueNo1 = valueNo1.ToString();
			valueNo2 = valueNo2.ToString();
			IL_0138:
			return ((IComparable)valueNo1).CompareTo(valueNo2);
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x00245698 File Offset: 0x00244A98
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x002456B8 File Offset: 0x00244AB8
		public override object Get(int recordNo)
		{
			object obj = this.values[recordNo];
			if (obj != null)
			{
				return obj;
			}
			return this.NullValue;
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x002456E8 File Offset: 0x00244AE8
		private ObjectStorage.Families GetFamily(Type dataType)
		{
			switch (Type.GetTypeCode(dataType))
			{
			case TypeCode.Boolean:
				return ObjectStorage.Families.BOOLEAN;
			case TypeCode.Char:
				return ObjectStorage.Families.STRING;
			case TypeCode.SByte:
				return ObjectStorage.Families.STRING;
			case TypeCode.Byte:
				return ObjectStorage.Families.STRING;
			case TypeCode.Int16:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.UInt16:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.Int32:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.UInt32:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.Int64:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.UInt64:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.Single:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.Double:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.Decimal:
				return ObjectStorage.Families.NUMBER;
			case TypeCode.DateTime:
				return ObjectStorage.Families.DATETIME;
			case TypeCode.String:
				return ObjectStorage.Families.STRING;
			}
			if (typeof(TimeSpan) == dataType)
			{
				return ObjectStorage.Families.DATETIME;
			}
			if (dataType.IsArray)
			{
				return ObjectStorage.Families.ARRAY;
			}
			return ObjectStorage.Families.STRING;
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x00245788 File Offset: 0x00244B88
		public override bool IsNull(int record)
		{
			return null == this.values[record];
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x002457A8 File Offset: 0x00244BA8
		public override void Set(int recordNo, object value)
		{
			if (this.NullValue == value)
			{
				this.values[recordNo] = null;
				return;
			}
			if (this.DataType == typeof(object) || this.DataType.IsInstanceOfType(value))
			{
				this.values[recordNo] = value;
				return;
			}
			Type type = value.GetType();
			if (this.DataType == typeof(Guid) && type == typeof(string))
			{
				this.values[recordNo] = new Guid((string)value);
				return;
			}
			if (this.DataType != typeof(byte[]))
			{
				throw ExceptionBuilder.StorageSetFailed();
			}
			if (type == typeof(bool))
			{
				this.values[recordNo] = BitConverter.GetBytes((bool)value);
				return;
			}
			if (type == typeof(char))
			{
				this.values[recordNo] = BitConverter.GetBytes((char)value);
				return;
			}
			if (type == typeof(short))
			{
				this.values[recordNo] = BitConverter.GetBytes((short)value);
				return;
			}
			if (type == typeof(int))
			{
				this.values[recordNo] = BitConverter.GetBytes((int)value);
				return;
			}
			if (type == typeof(long))
			{
				this.values[recordNo] = BitConverter.GetBytes((long)value);
				return;
			}
			if (type == typeof(ushort))
			{
				this.values[recordNo] = BitConverter.GetBytes((ushort)value);
				return;
			}
			if (type == typeof(uint))
			{
				this.values[recordNo] = BitConverter.GetBytes((uint)value);
				return;
			}
			if (type == typeof(ulong))
			{
				this.values[recordNo] = BitConverter.GetBytes((ulong)value);
				return;
			}
			if (type == typeof(float))
			{
				this.values[recordNo] = BitConverter.GetBytes((float)value);
				return;
			}
			if (type == typeof(double))
			{
				this.values[recordNo] = BitConverter.GetBytes((double)value);
				return;
			}
			throw ExceptionBuilder.StorageSetFailed();
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x002459A8 File Offset: 0x00244DA8
		public override void SetCapacity(int capacity)
		{
			object[] array = new object[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, array, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = array;
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x002459E8 File Offset: 0x00244DE8
		public override object ConvertXmlToObject(string s)
		{
			Type dataType = this.DataType;
			if (dataType == typeof(byte[]))
			{
				return Convert.FromBase64String(s);
			}
			if (dataType == typeof(Type))
			{
				return Type.GetType(s);
			}
			if (dataType == typeof(Guid))
			{
				return new Guid(s);
			}
			if (dataType == typeof(Uri))
			{
				return new Uri(s);
			}
			if (this.implementsIXmlSerializable)
			{
				object obj = Activator.CreateInstance(this.DataType, true);
				StringReader stringReader = new StringReader(s);
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					((IXmlSerializable)obj).ReadXml(xmlTextReader);
				}
				return obj;
			}
			StringReader stringReader2 = new StringReader(s);
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(dataType);
			return xmlSerializer.Deserialize(stringReader2);
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00245AC8 File Offset: 0x00244EC8
		public override object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			bool flag = false;
			bool flag2 = false;
			object obj;
			if (xmlAttrib == null)
			{
				Type type = null;
				string attribute = xmlReader.GetAttribute("InstanceType", "urn:schemas-microsoft-com:xml-msdata");
				if (attribute == null || attribute.Length == 0)
				{
					string text = xmlReader.GetAttribute("type", "http://www.w3.org/2001/XMLSchema-instance");
					if (text != null && text.Length > 0)
					{
						string[] array = text.Split(new char[] { ':' });
						if (array.Length == 2 && xmlReader.LookupNamespace(array[0]) == "http://www.w3.org/2001/XMLSchema")
						{
							text = array[1];
						}
						type = XSDSchema.XsdtoClr(text);
						flag = true;
					}
					else if (this.DataType == typeof(object))
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					obj = xmlReader.ReadString();
				}
				else if (attribute == "Type")
				{
					obj = Type.GetType(xmlReader.ReadString());
					xmlReader.Read();
				}
				else
				{
					if (type == null)
					{
						type = ((attribute == null) ? this.DataType : Type.GetType(attribute));
					}
					if (type == typeof(char) || type == typeof(Guid))
					{
						flag = true;
					}
					if (type == typeof(object))
					{
						throw ExceptionBuilder.CanNotDeserializeObjectType();
					}
					TypeLimiter.EnsureTypeIsAllowed(type);
					if (!flag)
					{
						obj = Activator.CreateInstance(type, true);
						((IXmlSerializable)obj).ReadXml(xmlReader);
					}
					else
					{
						if (type == typeof(string) && xmlReader.NodeType == XmlNodeType.Element && xmlReader.IsEmptyElement)
						{
							obj = string.Empty;
						}
						else
						{
							obj = xmlReader.ReadString();
							if (type != typeof(byte[]))
							{
								obj = SqlConvert.ChangeTypeForXML(obj, type);
							}
							else
							{
								obj = Convert.FromBase64String(obj.ToString());
							}
						}
						xmlReader.Read();
					}
				}
			}
			else
			{
				XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(this.DataType, xmlAttrib);
				obj = xmlSerializer.Deserialize(xmlReader);
			}
			return obj;
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x00245C88 File Offset: 0x00245088
		public override string ConvertObjectToXml(object value)
		{
			if (value == null || value == this.NullValue)
			{
				return string.Empty;
			}
			Type dataType = this.DataType;
			if (dataType == typeof(byte[]) || (dataType == typeof(object) && value is byte[]))
			{
				return Convert.ToBase64String((byte[])value);
			}
			if (dataType == typeof(Type) || (dataType == typeof(object) && value is Type))
			{
				return ((Type)value).AssemblyQualifiedName;
			}
			if (!DataStorage.IsTypeCustomType(value.GetType()))
			{
				return (string)SqlConvert.ChangeTypeForXML(value, typeof(string));
			}
			if (Type.GetTypeCode(value.GetType()) != TypeCode.Object)
			{
				return value.ToString();
			}
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			if (this.implementsIXmlSerializable)
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					((IXmlSerializable)value).WriteXml(xmlTextWriter);
				}
				return stringWriter.ToString();
			}
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(value.GetType());
			xmlSerializer.Serialize(stringWriter, value);
			return stringWriter.ToString();
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x00245DB8 File Offset: 0x002451B8
		public override void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
			if (xmlAttrib == null)
			{
				((IXmlSerializable)value).WriteXml(xmlWriter);
				return;
			}
			XmlSerializer xmlSerializer = ObjectStorage.GetXmlSerializer(value.GetType(), xmlAttrib);
			xmlSerializer.Serialize(xmlWriter, value);
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x00245DF8 File Offset: 0x002451F8
		protected override object GetEmptyStorage(int recordCount)
		{
			return new object[recordCount];
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00245E18 File Offset: 0x00245218
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			object[] array = (object[])store;
			array[storeIndex] = this.values[record];
			bool flag = this.IsNull(record);
			nullbits.Set(storeIndex, flag);
			if (!flag && array[storeIndex] is DateTime)
			{
				DateTime dateTime = (DateTime)array[storeIndex];
				if (dateTime.Kind == DateTimeKind.Local)
				{
					array[storeIndex] = DateTime.SpecifyKind(dateTime.ToUniversalTime(), DateTimeKind.Local);
				}
			}
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x00245E88 File Offset: 0x00245288
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (object[])store;
			for (int i = 0; i < this.values.Length; i++)
			{
				if (this.values[i] is DateTime)
				{
					DateTime dateTime = (DateTime)this.values[i];
					if (dateTime.Kind == DateTimeKind.Local)
					{
						this.values[i] = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc).ToLocalTime();
					}
				}
			}
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00245EF8 File Offset: 0x002452F8
		internal static XmlSerializer GetXmlSerializer(Type type)
		{
			return ObjectStorage._serializerFactory.CreateSerializer(type);
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00245F18 File Offset: 0x00245318
		internal static XmlSerializer GetXmlSerializer(Type type, XmlRootAttribute attribute)
		{
			XmlSerializer xmlSerializer = null;
			KeyValuePair<Type, XmlRootAttribute> keyValuePair = new KeyValuePair<Type, XmlRootAttribute>(type, attribute);
			Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer> dictionary = ObjectStorage._tempAssemblyCache;
			if (dictionary == null || !dictionary.TryGetValue(keyValuePair, out xmlSerializer))
			{
				lock (ObjectStorage._tempAssemblyCacheLock)
				{
					dictionary = ObjectStorage._tempAssemblyCache;
					if (dictionary == null || !dictionary.TryGetValue(keyValuePair, out xmlSerializer))
					{
						if (dictionary != null)
						{
							Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer> dictionary2 = new Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>(1 + dictionary.Count, ObjectStorage.TempAssemblyComparer.Default);
							foreach (KeyValuePair<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer> keyValuePair2 in dictionary)
							{
								dictionary2.Add(keyValuePair2.Key, keyValuePair2.Value);
							}
							dictionary = dictionary2;
						}
						else
						{
							dictionary = new Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer>(ObjectStorage.TempAssemblyComparer.Default);
						}
						keyValuePair = new KeyValuePair<Type, XmlRootAttribute>(type, new XmlRootAttribute());
						keyValuePair.Value.ElementName = attribute.ElementName;
						keyValuePair.Value.Namespace = attribute.Namespace;
						keyValuePair.Value.DataType = attribute.DataType;
						keyValuePair.Value.IsNullable = attribute.IsNullable;
						xmlSerializer = ObjectStorage._serializerFactory.CreateSerializer(type, attribute);
						dictionary.Add(keyValuePair, xmlSerializer);
						ObjectStorage._tempAssemblyCache = dictionary;
					}
				}
			}
			return xmlSerializer;
		}

		// Token: 0x04000CB8 RID: 3256
		private static readonly object defaultValue = null;

		// Token: 0x04000CB9 RID: 3257
		private object[] values;

		// Token: 0x04000CBA RID: 3258
		private readonly bool implementsIXmlSerializable;

		// Token: 0x04000CBB RID: 3259
		private static readonly object _tempAssemblyCacheLock = new object();

		// Token: 0x04000CBC RID: 3260
		private static Dictionary<KeyValuePair<Type, XmlRootAttribute>, XmlSerializer> _tempAssemblyCache;

		// Token: 0x04000CBD RID: 3261
		private static readonly XmlSerializerFactory _serializerFactory = new XmlSerializerFactory();

		// Token: 0x0200015A RID: 346
		private enum Families
		{
			// Token: 0x04000CBF RID: 3263
			DATETIME,
			// Token: 0x04000CC0 RID: 3264
			NUMBER,
			// Token: 0x04000CC1 RID: 3265
			STRING,
			// Token: 0x04000CC2 RID: 3266
			BOOLEAN,
			// Token: 0x04000CC3 RID: 3267
			ARRAY
		}

		// Token: 0x0200015B RID: 347
		private class TempAssemblyComparer : IEqualityComparer<KeyValuePair<Type, XmlRootAttribute>>
		{
			// Token: 0x060015B4 RID: 5556 RVA: 0x002460B8 File Offset: 0x002454B8
			private TempAssemblyComparer()
			{
			}

			// Token: 0x060015B5 RID: 5557 RVA: 0x002460D8 File Offset: 0x002454D8
			public bool Equals(KeyValuePair<Type, XmlRootAttribute> x, KeyValuePair<Type, XmlRootAttribute> y)
			{
				return x.Key == y.Key && ((x.Value == null && y.Value == null) || (x.Value != null && y.Value != null && x.Value.ElementName == y.Value.ElementName && x.Value.Namespace == y.Value.Namespace && x.Value.DataType == y.Value.DataType && x.Value.IsNullable == y.Value.IsNullable));
			}

			// Token: 0x060015B6 RID: 5558 RVA: 0x002461A8 File Offset: 0x002455A8
			public int GetHashCode(KeyValuePair<Type, XmlRootAttribute> obj)
			{
				return obj.Key.GetHashCode() + obj.Value.ElementName.GetHashCode();
			}

			// Token: 0x04000CC4 RID: 3268
			internal static readonly IEqualityComparer<KeyValuePair<Type, XmlRootAttribute>> Default = new ObjectStorage.TempAssemblyComparer();
		}
	}
}

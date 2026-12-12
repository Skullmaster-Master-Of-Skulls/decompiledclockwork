using System;
using System.Globalization;
using System.Runtime.Serialization;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000083 RID: 131
	internal class JsonFormatterConverter : IFormatterConverter
	{
		// Token: 0x060006B0 RID: 1712 RVA: 0x0001C71D File Offset: 0x0001A91D
		public JsonFormatterConverter(JsonSerializerInternalReader reader, JsonISerializableContract contract, JsonProperty member)
		{
			ValidationUtils.ArgumentNotNull(reader, "reader");
			ValidationUtils.ArgumentNotNull(contract, "contract");
			this._reader = reader;
			this._contract = contract;
			this._member = member;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0001C750 File Offset: 0x0001A950
		private T GetTokenValue<T>(object value)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			return (T)((object)global::System.Convert.ChangeType(((JValue)value).Value, typeof(T), CultureInfo.InvariantCulture));
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0001C784 File Offset: 0x0001A984
		public object Convert(object value, Type type)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			JToken jtoken = value as JToken;
			if (jtoken == null)
			{
				throw new ArgumentException("Value is not a JToken.", "value");
			}
			return this._reader.CreateISerializableItem(jtoken, type, this._contract, this._member);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001C7CF File Offset: 0x0001A9CF
		public object Convert(object value, TypeCode typeCode)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			if (value is JValue)
			{
				value = ((JValue)value).Value;
			}
			return global::System.Convert.ChangeType(value, typeCode, CultureInfo.InvariantCulture);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0001C7FD File Offset: 0x0001A9FD
		public bool ToBoolean(object value)
		{
			return this.GetTokenValue<bool>(value);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0001C806 File Offset: 0x0001AA06
		public byte ToByte(object value)
		{
			return this.GetTokenValue<byte>(value);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001C80F File Offset: 0x0001AA0F
		public char ToChar(object value)
		{
			return this.GetTokenValue<char>(value);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0001C818 File Offset: 0x0001AA18
		public DateTime ToDateTime(object value)
		{
			return this.GetTokenValue<DateTime>(value);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001C821 File Offset: 0x0001AA21
		public decimal ToDecimal(object value)
		{
			return this.GetTokenValue<decimal>(value);
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0001C82A File Offset: 0x0001AA2A
		public double ToDouble(object value)
		{
			return this.GetTokenValue<double>(value);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001C833 File Offset: 0x0001AA33
		public short ToInt16(object value)
		{
			return this.GetTokenValue<short>(value);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0001C83C File Offset: 0x0001AA3C
		public int ToInt32(object value)
		{
			return this.GetTokenValue<int>(value);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001C845 File Offset: 0x0001AA45
		public long ToInt64(object value)
		{
			return this.GetTokenValue<long>(value);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001C84E File Offset: 0x0001AA4E
		public sbyte ToSByte(object value)
		{
			return this.GetTokenValue<sbyte>(value);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001C857 File Offset: 0x0001AA57
		public float ToSingle(object value)
		{
			return this.GetTokenValue<float>(value);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0001C860 File Offset: 0x0001AA60
		public string ToString(object value)
		{
			return this.GetTokenValue<string>(value);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0001C869 File Offset: 0x0001AA69
		public ushort ToUInt16(object value)
		{
			return this.GetTokenValue<ushort>(value);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001C872 File Offset: 0x0001AA72
		public uint ToUInt32(object value)
		{
			return this.GetTokenValue<uint>(value);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001C87B File Offset: 0x0001AA7B
		public ulong ToUInt64(object value)
		{
			return this.GetTokenValue<ulong>(value);
		}

		// Token: 0x04000265 RID: 613
		private readonly JsonSerializerInternalReader _reader;

		// Token: 0x04000266 RID: 614
		private readonly JsonISerializableContract _contract;

		// Token: 0x04000267 RID: 615
		private readonly JsonProperty _member;
	}
}

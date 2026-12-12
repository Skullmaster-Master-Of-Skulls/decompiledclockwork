using System;
using System.Collections;
using System.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x020002C1 RID: 705
	internal abstract class XmlBaseConverter : XmlValueConverter
	{
		// Token: 0x0600290F RID: 10511 RVA: 0x000D65D4 File Offset: 0x000D47D4
		protected XmlBaseConverter(XmlSchemaType schemaType)
		{
			XmlSchemaDatatype datatype = schemaType.Datatype;
			while (schemaType != null && !(schemaType is XmlSchemaSimpleType))
			{
				schemaType = schemaType.BaseXmlSchemaType;
			}
			if (schemaType == null)
			{
				schemaType = XmlSchemaType.GetBuiltInSimpleType(datatype.TypeCode);
			}
			this.schemaType = schemaType;
			this.typeCode = schemaType.TypeCode;
			this.clrTypeDefault = schemaType.Datatype.ValueType;
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x000D6638 File Offset: 0x000D4838
		protected XmlBaseConverter(XmlTypeCode typeCode)
		{
			if (typeCode != XmlTypeCode.Item)
			{
				if (typeCode != XmlTypeCode.Node)
				{
					if (typeCode == XmlTypeCode.AnyAtomicType)
					{
						this.clrTypeDefault = XmlBaseConverter.XmlAtomicValueType;
					}
				}
				else
				{
					this.clrTypeDefault = XmlBaseConverter.XPathNavigatorType;
				}
			}
			else
			{
				this.clrTypeDefault = XmlBaseConverter.XPathItemType;
			}
			this.typeCode = typeCode;
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x000D6686 File Offset: 0x000D4886
		protected XmlBaseConverter(XmlBaseConverter converterAtomic)
		{
			this.schemaType = converterAtomic.schemaType;
			this.typeCode = converterAtomic.typeCode;
			this.clrTypeDefault = Array.CreateInstance(converterAtomic.DefaultClrType, 0).GetType();
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x000D66BD File Offset: 0x000D48BD
		protected XmlBaseConverter(XmlBaseConverter converterAtomic, Type clrTypeDefault)
		{
			this.schemaType = converterAtomic.schemaType;
			this.typeCode = converterAtomic.typeCode;
			this.clrTypeDefault = clrTypeDefault;
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000D66E4 File Offset: 0x000D48E4
		public override bool ToBoolean(bool value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x000D66FD File Offset: 0x000D48FD
		public override bool ToBoolean(DateTime value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x000D6716 File Offset: 0x000D4916
		public override bool ToBoolean(DateTimeOffset value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x000D672F File Offset: 0x000D492F
		public override bool ToBoolean(decimal value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x000D6748 File Offset: 0x000D4948
		public override bool ToBoolean(double value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x000D6761 File Offset: 0x000D4961
		public override bool ToBoolean(int value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x000D677A File Offset: 0x000D497A
		public override bool ToBoolean(long value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x000D6793 File Offset: 0x000D4993
		public override bool ToBoolean(float value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x000D67AC File Offset: 0x000D49AC
		public override bool ToBoolean(string value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x000D67C0 File Offset: 0x000D49C0
		public override bool ToBoolean(object value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x000D67D4 File Offset: 0x000D49D4
		public override DateTime ToDateTime(bool value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000D67ED File Offset: 0x000D49ED
		public override DateTime ToDateTime(DateTime value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000D6806 File Offset: 0x000D4A06
		public override DateTime ToDateTime(DateTimeOffset value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000D681F File Offset: 0x000D4A1F
		public override DateTime ToDateTime(decimal value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x000D6838 File Offset: 0x000D4A38
		public override DateTime ToDateTime(double value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000D6851 File Offset: 0x000D4A51
		public override DateTime ToDateTime(int value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x000D686A File Offset: 0x000D4A6A
		public override DateTime ToDateTime(long value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x000D6883 File Offset: 0x000D4A83
		public override DateTime ToDateTime(float value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x000D689C File Offset: 0x000D4A9C
		public override DateTime ToDateTime(string value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x000D68B0 File Offset: 0x000D4AB0
		public override DateTime ToDateTime(object value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x000D68C4 File Offset: 0x000D4AC4
		public override DateTimeOffset ToDateTimeOffset(bool value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x000D68DD File Offset: 0x000D4ADD
		public override DateTimeOffset ToDateTimeOffset(DateTime value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x000D68F6 File Offset: 0x000D4AF6
		public override DateTimeOffset ToDateTimeOffset(DateTimeOffset value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x000D690F File Offset: 0x000D4B0F
		public override DateTimeOffset ToDateTimeOffset(decimal value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000D6928 File Offset: 0x000D4B28
		public override DateTimeOffset ToDateTimeOffset(double value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x000D6941 File Offset: 0x000D4B41
		public override DateTimeOffset ToDateTimeOffset(int value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x000D695A File Offset: 0x000D4B5A
		public override DateTimeOffset ToDateTimeOffset(long value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x000D6973 File Offset: 0x000D4B73
		public override DateTimeOffset ToDateTimeOffset(float value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x000D698C File Offset: 0x000D4B8C
		public override DateTimeOffset ToDateTimeOffset(string value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x000D69A0 File Offset: 0x000D4BA0
		public override DateTimeOffset ToDateTimeOffset(object value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x000D69B4 File Offset: 0x000D4BB4
		public override decimal ToDecimal(bool value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x000D69CD File Offset: 0x000D4BCD
		public override decimal ToDecimal(DateTime value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x000D69E6 File Offset: 0x000D4BE6
		public override decimal ToDecimal(DateTimeOffset value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x000D69FF File Offset: 0x000D4BFF
		public override decimal ToDecimal(decimal value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x000D6A18 File Offset: 0x000D4C18
		public override decimal ToDecimal(double value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x000D6A31 File Offset: 0x000D4C31
		public override decimal ToDecimal(int value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x000D6A4A File Offset: 0x000D4C4A
		public override decimal ToDecimal(long value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x000D6A63 File Offset: 0x000D4C63
		public override decimal ToDecimal(float value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x000D6A7C File Offset: 0x000D4C7C
		public override decimal ToDecimal(string value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x000D6A90 File Offset: 0x000D4C90
		public override decimal ToDecimal(object value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x000D6AA4 File Offset: 0x000D4CA4
		public override double ToDouble(bool value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x000D6ABD File Offset: 0x000D4CBD
		public override double ToDouble(DateTime value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x000D6AD6 File Offset: 0x000D4CD6
		public override double ToDouble(DateTimeOffset value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x000D6AEF File Offset: 0x000D4CEF
		public override double ToDouble(decimal value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x000D6B08 File Offset: 0x000D4D08
		public override double ToDouble(double value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x000D6B21 File Offset: 0x000D4D21
		public override double ToDouble(int value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000D6B3A File Offset: 0x000D4D3A
		public override double ToDouble(long value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x000D6B53 File Offset: 0x000D4D53
		public override double ToDouble(float value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x000D6B6C File Offset: 0x000D4D6C
		public override double ToDouble(string value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x000D6B80 File Offset: 0x000D4D80
		public override double ToDouble(object value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000D6B94 File Offset: 0x000D4D94
		public override int ToInt32(bool value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000D6BAD File Offset: 0x000D4DAD
		public override int ToInt32(DateTime value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x000D6BC6 File Offset: 0x000D4DC6
		public override int ToInt32(DateTimeOffset value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x000D6BDF File Offset: 0x000D4DDF
		public override int ToInt32(decimal value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x000D6BF8 File Offset: 0x000D4DF8
		public override int ToInt32(double value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x000D6C11 File Offset: 0x000D4E11
		public override int ToInt32(int value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x000D6C2A File Offset: 0x000D4E2A
		public override int ToInt32(long value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x000D6C43 File Offset: 0x000D4E43
		public override int ToInt32(float value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x000D6C5C File Offset: 0x000D4E5C
		public override int ToInt32(string value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x000D6C70 File Offset: 0x000D4E70
		public override int ToInt32(object value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x000D6C84 File Offset: 0x000D4E84
		public override long ToInt64(bool value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x000D6C9D File Offset: 0x000D4E9D
		public override long ToInt64(DateTime value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x000D6CB6 File Offset: 0x000D4EB6
		public override long ToInt64(DateTimeOffset value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x000D6CCF File Offset: 0x000D4ECF
		public override long ToInt64(decimal value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x000D6CE8 File Offset: 0x000D4EE8
		public override long ToInt64(double value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x000D6D01 File Offset: 0x000D4F01
		public override long ToInt64(int value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x000D6D1A File Offset: 0x000D4F1A
		public override long ToInt64(long value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x000D6D33 File Offset: 0x000D4F33
		public override long ToInt64(float value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x000D6D4C File Offset: 0x000D4F4C
		public override long ToInt64(string value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x000D6D60 File Offset: 0x000D4F60
		public override long ToInt64(object value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x000D6D74 File Offset: 0x000D4F74
		public override float ToSingle(bool value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x000D6D8D File Offset: 0x000D4F8D
		public override float ToSingle(DateTime value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x000D6DA6 File Offset: 0x000D4FA6
		public override float ToSingle(DateTimeOffset value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x000D6DBF File Offset: 0x000D4FBF
		public override float ToSingle(decimal value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x000D6DD8 File Offset: 0x000D4FD8
		public override float ToSingle(double value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x000D6DF1 File Offset: 0x000D4FF1
		public override float ToSingle(int value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x000D6E0A File Offset: 0x000D500A
		public override float ToSingle(long value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x000D6E23 File Offset: 0x000D5023
		public override float ToSingle(float value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x000D6E3C File Offset: 0x000D503C
		public override float ToSingle(string value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x000D6E50 File Offset: 0x000D5050
		public override float ToSingle(object value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x000D6E64 File Offset: 0x000D5064
		public override string ToString(bool value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x000D6E7D File Offset: 0x000D507D
		public override string ToString(DateTime value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x000D6E96 File Offset: 0x000D5096
		public override string ToString(DateTimeOffset value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x000D6EAF File Offset: 0x000D50AF
		public override string ToString(decimal value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x000D6EC8 File Offset: 0x000D50C8
		public override string ToString(double value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x000D6EE1 File Offset: 0x000D50E1
		public override string ToString(int value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x000D6EFA File Offset: 0x000D50FA
		public override string ToString(long value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x000D6F13 File Offset: 0x000D5113
		public override string ToString(float value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x000D6F2C File Offset: 0x000D512C
		public override string ToString(string value, IXmlNamespaceResolver nsResolver)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, nsResolver);
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x000D6F40 File Offset: 0x000D5140
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, nsResolver);
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x000D6F54 File Offset: 0x000D5154
		public override string ToString(string value)
		{
			return this.ToString(value, null);
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x000D6F5E File Offset: 0x000D515E
		public override string ToString(object value)
		{
			return this.ToString(value, null);
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x000D6F68 File Offset: 0x000D5168
		public override object ChangeType(bool value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x000D6F78 File Offset: 0x000D5178
		public override object ChangeType(DateTime value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000D6F88 File Offset: 0x000D5188
		public override object ChangeType(DateTimeOffset value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x000D6F98 File Offset: 0x000D5198
		public override object ChangeType(decimal value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000D6FA8 File Offset: 0x000D51A8
		public override object ChangeType(double value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x000D6FB8 File Offset: 0x000D51B8
		public override object ChangeType(int value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x000D6FC8 File Offset: 0x000D51C8
		public override object ChangeType(long value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x000D6FD8 File Offset: 0x000D51D8
		public override object ChangeType(float value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x000D6FE8 File Offset: 0x000D51E8
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return this.ChangeType(value, destinationType, nsResolver);
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x000D6FF3 File Offset: 0x000D51F3
		public override object ChangeType(string value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x000D6FFE File Offset: 0x000D51FE
		public override object ChangeType(object value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600297A RID: 10618 RVA: 0x000D7009 File Offset: 0x000D5209
		protected XmlSchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x000D7011 File Offset: 0x000D5211
		protected XmlTypeCode TypeCode
		{
			get
			{
				return this.typeCode;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x000D701C File Offset: 0x000D521C
		protected string XmlTypeName
		{
			get
			{
				XmlSchemaType baseXmlSchemaType = this.schemaType;
				if (baseXmlSchemaType != null)
				{
					while (baseXmlSchemaType.QualifiedName.IsEmpty)
					{
						baseXmlSchemaType = baseXmlSchemaType.BaseXmlSchemaType;
					}
					return XmlBaseConverter.QNameToString(baseXmlSchemaType.QualifiedName);
				}
				if (this.typeCode == XmlTypeCode.Node)
				{
					return "node";
				}
				if (this.typeCode == XmlTypeCode.AnyAtomicType)
				{
					return "xdt:anyAtomicType";
				}
				return "item";
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x000D7079 File Offset: 0x000D5279
		protected Type DefaultClrType
		{
			get
			{
				return this.clrTypeDefault;
			}
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x000D7081 File Offset: 0x000D5281
		protected static bool IsDerivedFrom(Type derivedType, Type baseType)
		{
			while (derivedType != null)
			{
				if (derivedType == baseType)
				{
					return true;
				}
				derivedType = derivedType.BaseType;
			}
			return false;
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x000D70A4 File Offset: 0x000D52A4
		protected Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType)
		{
			if (sourceType == destinationType)
			{
				return new InvalidCastException(Res.GetString("XmlConvert_TypeBadMapping", new object[] { this.XmlTypeName, sourceType.Name }));
			}
			return new InvalidCastException(Res.GetString("XmlConvert_TypeBadMapping2", new object[] { this.XmlTypeName, sourceType.Name, destinationType.Name }));
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x000D7114 File Offset: 0x000D5314
		protected static string QNameToString(XmlQualifiedName name)
		{
			if (name.Namespace.Length == 0)
			{
				return name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2001/XMLSchema")
			{
				return "xs:" + name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2003/11/xpath-datatypes")
			{
				return "xdt:" + name.Name;
			}
			return "{" + name.Namespace + "}" + name.Name;
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x000D7196 File Offset: 0x000D5396
		protected virtual object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			throw this.CreateInvalidClrMappingException(value.GetType(), destinationType);
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x000D71A5 File Offset: 0x000D53A5
		protected static byte[] StringToBase64Binary(string value)
		{
			return Convert.FromBase64String(XmlConvert.TrimString(value));
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x000D71B2 File Offset: 0x000D53B2
		protected static DateTime StringToDate(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x000D71C0 File Offset: 0x000D53C0
		protected static DateTime StringToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x000D71D0 File Offset: 0x000D53D0
		protected static TimeSpan StringToDayTimeDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.DayTimeDuration).ToTimeSpan(XsdDuration.DurationType.DayTimeDuration);
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x000D71F0 File Offset: 0x000D53F0
		protected static TimeSpan StringToDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToTimeSpan(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x000D720D File Offset: 0x000D540D
		protected static DateTime StringToGDay(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay);
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x000D721C File Offset: 0x000D541C
		protected static DateTime StringToGMonth(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth);
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x000D722E File Offset: 0x000D542E
		protected static DateTime StringToGMonthDay(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay);
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x000D723D File Offset: 0x000D543D
		protected static DateTime StringToGYear(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear);
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000D724C File Offset: 0x000D544C
		protected static DateTime StringToGYearMonth(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth);
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x000D725A File Offset: 0x000D545A
		protected static DateTimeOffset StringToDateOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date);
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x000D7268 File Offset: 0x000D5468
		protected static DateTimeOffset StringToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x000D7276 File Offset: 0x000D5476
		protected static DateTimeOffset StringToGDayOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay);
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000D7285 File Offset: 0x000D5485
		protected static DateTimeOffset StringToGMonthOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth);
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x000D7297 File Offset: 0x000D5497
		protected static DateTimeOffset StringToGMonthDayOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay);
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000D72A6 File Offset: 0x000D54A6
		protected static DateTimeOffset StringToGYearOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear);
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x000D72B5 File Offset: 0x000D54B5
		protected static DateTimeOffset StringToGYearMonthOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth);
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000D72C4 File Offset: 0x000D54C4
		protected static byte[] StringToHexBinary(string value)
		{
			byte[] array;
			try
			{
				array = XmlConvert.FromBinHexString(XmlConvert.TrimString(value), false);
			}
			catch (XmlException ex)
			{
				throw new FormatException(ex.Message);
			}
			return array;
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x000D7300 File Offset: 0x000D5500
		protected static XmlQualifiedName StringToQName(string value, IXmlNamespaceResolver nsResolver)
		{
			value = value.Trim();
			string text;
			string text2;
			try
			{
				ValidateNames.ParseQNameThrow(value, out text, out text2);
			}
			catch (XmlException ex)
			{
				throw new FormatException(ex.Message);
			}
			if (nsResolver == null)
			{
				throw new InvalidCastException(Res.GetString("XmlConvert_TypeNoNamespace", new object[] { value, text }));
			}
			string text3 = nsResolver.LookupNamespace(text);
			if (text3 == null)
			{
				throw new InvalidCastException(Res.GetString("XmlConvert_TypeNoNamespace", new object[] { value, text }));
			}
			return new XmlQualifiedName(text2, text3);
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000D7390 File Offset: 0x000D5590
		protected static DateTime StringToTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time);
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x000D739E File Offset: 0x000D559E
		protected static DateTimeOffset StringToTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time);
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x000D73AC File Offset: 0x000D55AC
		protected static TimeSpan StringToYearMonthDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.YearMonthDuration).ToTimeSpan(XsdDuration.DurationType.YearMonthDuration);
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x000D73C9 File Offset: 0x000D55C9
		protected static string AnyUriToString(Uri value)
		{
			return value.OriginalString;
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x000D73D1 File Offset: 0x000D55D1
		protected static string Base64BinaryToString(byte[] value)
		{
			return Convert.ToBase64String(value);
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x000D73DC File Offset: 0x000D55DC
		protected static string DateToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date).ToString();
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000D7400 File Offset: 0x000D5600
		protected static string DateTimeToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x000D7424 File Offset: 0x000D5624
		protected static string DayTimeDurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.DayTimeDuration).ToString(XsdDuration.DurationType.DayTimeDuration);
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x000D7444 File Offset: 0x000D5644
		protected static string DurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToString(XsdDuration.DurationType.Duration);
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000D7464 File Offset: 0x000D5664
		protected static string GDayToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay).ToString();
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x000D7488 File Offset: 0x000D5688
		protected static string GMonthToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth).ToString();
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000D74B0 File Offset: 0x000D56B0
		protected static string GMonthDayToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay).ToString();
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x000D74D4 File Offset: 0x000D56D4
		protected static string GYearToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear).ToString();
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x000D74F8 File Offset: 0x000D56F8
		protected static string GYearMonthToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth).ToString();
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x000D751C File Offset: 0x000D571C
		protected static string DateOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date).ToString();
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x000D7540 File Offset: 0x000D5740
		protected static string DateTimeOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x000D7564 File Offset: 0x000D5764
		protected static string GDayOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay).ToString();
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x000D7588 File Offset: 0x000D5788
		protected static string GMonthOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth).ToString();
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x000D75B0 File Offset: 0x000D57B0
		protected static string GMonthDayOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay).ToString();
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000D75D4 File Offset: 0x000D57D4
		protected static string GYearOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear).ToString();
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x000D75F8 File Offset: 0x000D57F8
		protected static string GYearMonthOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth).ToString();
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x000D761C File Offset: 0x000D581C
		protected static string QNameToString(XmlQualifiedName qname, IXmlNamespaceResolver nsResolver)
		{
			if (nsResolver == null)
			{
				return "{" + qname.Namespace + "}" + qname.Name;
			}
			string text = nsResolver.LookupPrefix(qname.Namespace);
			if (text == null)
			{
				throw new InvalidCastException(Res.GetString("XmlConvert_TypeNoPrefix", new object[]
				{
					qname.ToString(),
					qname.Namespace
				}));
			}
			if (text.Length == 0)
			{
				return qname.Name;
			}
			return text + ":" + qname.Name;
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x000D76A0 File Offset: 0x000D58A0
		protected static string TimeToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time).ToString();
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x000D76C4 File Offset: 0x000D58C4
		protected static string TimeOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time).ToString();
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x000D76E8 File Offset: 0x000D58E8
		protected static string YearMonthDurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.YearMonthDuration).ToString(XsdDuration.DurationType.YearMonthDuration);
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x000D7705 File Offset: 0x000D5905
		internal static DateTime DateTimeOffsetToDateTime(DateTimeOffset value)
		{
			return value.LocalDateTime;
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x000D7710 File Offset: 0x000D5910
		internal static int DecimalToInt32(decimal value)
		{
			if (value < -2147483648m || value > 2147483647m)
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Int32"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (int)value;
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x000D7770 File Offset: 0x000D5970
		protected static long DecimalToInt64(decimal value)
		{
			if (value < -9223372036854775808m || value > 9223372036854775807m)
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Int64"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (long)value;
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x000D77D8 File Offset: 0x000D59D8
		protected static ulong DecimalToUInt64(decimal value)
		{
			if (value < 0m || value > 18446744073709551615m)
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"UInt64"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (ulong)value;
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x000D7830 File Offset: 0x000D5A30
		protected static byte Int32ToByte(int value)
		{
			if (value < 0 || value > 255)
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Byte"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (byte)value;
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x000D7874 File Offset: 0x000D5A74
		protected static short Int32ToInt16(int value)
		{
			if (value < -32768 || value > 32767)
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Int16"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (short)value;
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x000D78BC File Offset: 0x000D5ABC
		protected static sbyte Int32ToSByte(int value)
		{
			if (value < -128 || value > 127)
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"SByte"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (sbyte)value;
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x000D7900 File Offset: 0x000D5B00
		protected static ushort Int32ToUInt16(int value)
		{
			if (value < 0 || value > 65535)
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"UInt16"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (ushort)value;
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x000D7944 File Offset: 0x000D5B44
		protected static int Int64ToInt32(long value)
		{
			if (value < -2147483648L || value > 2147483647L)
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"Int32"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (int)value;
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x000D7990 File Offset: 0x000D5B90
		protected static uint Int64ToUInt32(long value)
		{
			if (value < 0L || value > (long)((ulong)(-1)))
			{
				string text = "XmlConvert_Overflow";
				object[] array = new string[]
				{
					XmlConvert.ToString(value),
					"UInt32"
				};
				throw new OverflowException(Res.GetString(text, array));
			}
			return (uint)value;
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x000D79D2 File Offset: 0x000D5BD2
		protected static DateTime UntypedAtomicToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x000D79E4 File Offset: 0x000D5BE4
		protected static DateTimeOffset UntypedAtomicToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x040011F7 RID: 4599
		private XmlSchemaType schemaType;

		// Token: 0x040011F8 RID: 4600
		private XmlTypeCode typeCode;

		// Token: 0x040011F9 RID: 4601
		private Type clrTypeDefault;

		// Token: 0x040011FA RID: 4602
		protected static readonly Type ICollectionType = typeof(ICollection);

		// Token: 0x040011FB RID: 4603
		protected static readonly Type IEnumerableType = typeof(IEnumerable);

		// Token: 0x040011FC RID: 4604
		protected static readonly Type IListType = typeof(IList);

		// Token: 0x040011FD RID: 4605
		protected static readonly Type ObjectArrayType = typeof(object[]);

		// Token: 0x040011FE RID: 4606
		protected static readonly Type StringArrayType = typeof(string[]);

		// Token: 0x040011FF RID: 4607
		protected static readonly Type XmlAtomicValueArrayType = typeof(XmlAtomicValue[]);

		// Token: 0x04001200 RID: 4608
		protected static readonly Type DecimalType = typeof(decimal);

		// Token: 0x04001201 RID: 4609
		protected static readonly Type Int32Type = typeof(int);

		// Token: 0x04001202 RID: 4610
		protected static readonly Type Int64Type = typeof(long);

		// Token: 0x04001203 RID: 4611
		protected static readonly Type StringType = typeof(string);

		// Token: 0x04001204 RID: 4612
		protected static readonly Type XmlAtomicValueType = typeof(XmlAtomicValue);

		// Token: 0x04001205 RID: 4613
		protected static readonly Type ObjectType = typeof(object);

		// Token: 0x04001206 RID: 4614
		protected static readonly Type ByteType = typeof(byte);

		// Token: 0x04001207 RID: 4615
		protected static readonly Type Int16Type = typeof(short);

		// Token: 0x04001208 RID: 4616
		protected static readonly Type SByteType = typeof(sbyte);

		// Token: 0x04001209 RID: 4617
		protected static readonly Type UInt16Type = typeof(ushort);

		// Token: 0x0400120A RID: 4618
		protected static readonly Type UInt32Type = typeof(uint);

		// Token: 0x0400120B RID: 4619
		protected static readonly Type UInt64Type = typeof(ulong);

		// Token: 0x0400120C RID: 4620
		protected static readonly Type XPathItemType = typeof(XPathItem);

		// Token: 0x0400120D RID: 4621
		protected static readonly Type DoubleType = typeof(double);

		// Token: 0x0400120E RID: 4622
		protected static readonly Type SingleType = typeof(float);

		// Token: 0x0400120F RID: 4623
		protected static readonly Type DateTimeType = typeof(DateTime);

		// Token: 0x04001210 RID: 4624
		protected static readonly Type DateTimeOffsetType = typeof(DateTimeOffset);

		// Token: 0x04001211 RID: 4625
		protected static readonly Type BooleanType = typeof(bool);

		// Token: 0x04001212 RID: 4626
		protected static readonly Type ByteArrayType = typeof(byte[]);

		// Token: 0x04001213 RID: 4627
		protected static readonly Type XmlQualifiedNameType = typeof(XmlQualifiedName);

		// Token: 0x04001214 RID: 4628
		protected static readonly Type UriType = typeof(Uri);

		// Token: 0x04001215 RID: 4629
		protected static readonly Type TimeSpanType = typeof(TimeSpan);

		// Token: 0x04001216 RID: 4630
		protected static readonly Type XPathNavigatorType = typeof(XPathNavigator);
	}
}

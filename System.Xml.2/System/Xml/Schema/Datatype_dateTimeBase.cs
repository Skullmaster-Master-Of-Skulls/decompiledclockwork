using System;

namespace System.Xml.Schema
{
	// Token: 0x02000212 RID: 530
	internal class Datatype_dateTimeBase : Datatype_anySimpleType
	{
		// Token: 0x060021B9 RID: 8633 RVA: 0x000B6DAC File Offset: 0x000B4FAC
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlDateTimeConverter.Create(schemaType);
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x000B6DB4 File Offset: 0x000B4FB4
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.dateTimeFacetsChecker;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060021BB RID: 8635 RVA: 0x000B6DBB File Offset: 0x000B4FBB
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.DateTime;
			}
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000B6DBF File Offset: 0x000B4FBF
		internal Datatype_dateTimeBase()
		{
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000B6DC7 File Offset: 0x000B4FC7
		internal Datatype_dateTimeBase(XsdDateTimeFlags dateTimeFlags)
		{
			this.dateTimeFlags = dateTimeFlags;
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x000B6DD6 File Offset: 0x000B4FD6
		public override Type ValueType
		{
			get
			{
				return Datatype_dateTimeBase.atomicValueType;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060021BF RID: 8639 RVA: 0x000B6DDD File Offset: 0x000B4FDD
		internal override Type ListValueType
		{
			get
			{
				return Datatype_dateTimeBase.listValueType;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x000B6DE4 File Offset: 0x000B4FE4
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x000B6DE7 File Offset: 0x000B4FE7
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000B6DF0 File Offset: 0x000B4FF0
		internal override int Compare(object value1, object value2)
		{
			DateTime dateTime = (DateTime)value1;
			DateTime dateTime2 = (DateTime)value2;
			if (dateTime.Kind == DateTimeKind.Unspecified || dateTime2.Kind == DateTimeKind.Unspecified)
			{
				return dateTime.CompareTo(dateTime2);
			}
			return dateTime.ToUniversalTime().CompareTo(dateTime2.ToUniversalTime());
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x000B6E3C File Offset: 0x000B503C
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.dateTimeFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				XsdDateTime xsdDateTime;
				if (!XsdDateTime.TryParse(s, this.dateTimeFlags, out xsdDateTime))
				{
					ex = new FormatException(Res.GetString("XmlConvert_BadFormat", new object[]
					{
						s,
						this.dateTimeFlags.ToString()
					}));
				}
				else
				{
					DateTime dateTime = DateTime.MinValue;
					try
					{
						dateTime = xsdDateTime;
					}
					catch (ArgumentException ex2)
					{
						return ex2;
					}
					ex = DatatypeImplementation.dateTimeFacetsChecker.CheckValueFacets(dateTime, this);
					if (ex == null)
					{
						typedValue = dateTime;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x04000E77 RID: 3703
		private static readonly Type atomicValueType = typeof(DateTime);

		// Token: 0x04000E78 RID: 3704
		private static readonly Type listValueType = typeof(DateTime[]);

		// Token: 0x04000E79 RID: 3705
		private XsdDateTimeFlags dateTimeFlags;
	}
}

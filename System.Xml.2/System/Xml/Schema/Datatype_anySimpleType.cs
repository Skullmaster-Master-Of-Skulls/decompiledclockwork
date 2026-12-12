using System;

namespace System.Xml.Schema
{
	// Token: 0x02000207 RID: 519
	internal class Datatype_anySimpleType : DatatypeImplementation
	{
		// Token: 0x06002160 RID: 8544 RVA: 0x000B67DC File Offset: 0x000B49DC
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlUntypedConverter.Untyped;
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x000B67E3 File Offset: 0x000B49E3
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.miscFacetsChecker;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x000B67EA File Offset: 0x000B49EA
		public override Type ValueType
		{
			get
			{
				return Datatype_anySimpleType.atomicValueType;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x000B67F1 File Offset: 0x000B49F1
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x000B67F5 File Offset: 0x000B49F5
		internal override Type ListValueType
		{
			get
			{
				return Datatype_anySimpleType.listValueType;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x000B67FC File Offset: 0x000B49FC
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.None;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x000B6800 File Offset: 0x000B4A00
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x000B6803 File Offset: 0x000B4A03
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x000B6806 File Offset: 0x000B4A06
		internal override int Compare(object value1, object value2)
		{
			return string.Compare(value1.ToString(), value2.ToString(), StringComparison.Ordinal);
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x000B681A File Offset: 0x000B4A1A
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = XmlComplianceUtil.NonCDataNormalize(s);
			return null;
		}

		// Token: 0x04000E6A RID: 3690
		private static readonly Type atomicValueType = typeof(string);

		// Token: 0x04000E6B RID: 3691
		private static readonly Type listValueType = typeof(string[]);
	}
}

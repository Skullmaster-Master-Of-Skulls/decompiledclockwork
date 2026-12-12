using System;

namespace System.Xml.Schema
{
	// Token: 0x02000208 RID: 520
	internal class Datatype_anyAtomicType : Datatype_anySimpleType
	{
		// Token: 0x0600216C RID: 8556 RVA: 0x000B684E File Offset: 0x000B4A4E
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlAnyConverter.AnyAtomic;
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x000B6855 File Offset: 0x000B4A55
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x000B6858 File Offset: 0x000B4A58
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}
	}
}

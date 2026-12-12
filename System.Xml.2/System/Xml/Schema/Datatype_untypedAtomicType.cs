using System;

namespace System.Xml.Schema
{
	// Token: 0x02000209 RID: 521
	internal class Datatype_untypedAtomicType : Datatype_anyAtomicType
	{
		// Token: 0x06002170 RID: 8560 RVA: 0x000B6864 File Offset: 0x000B4A64
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlUntypedConverter.Untyped;
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x000B686B File Offset: 0x000B4A6B
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002172 RID: 8562 RVA: 0x000B686E File Offset: 0x000B4A6E
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UntypedAtomic;
			}
		}
	}
}

using System;

namespace System.Xml
{
	/// <summary>Represents the XML type for the string. This allows the string to be read as a particular XML type, for example a CDATA section type.</summary>
	// Token: 0x02000129 RID: 297
	public enum XmlTokenizedType
	{
		/// <summary>CDATA type.</summary>
		// Token: 0x04000649 RID: 1609
		CDATA,
		/// <summary>ID type.</summary>
		// Token: 0x0400064A RID: 1610
		ID,
		/// <summary>IDREF type.</summary>
		// Token: 0x0400064B RID: 1611
		IDREF,
		/// <summary>IDREFS type.</summary>
		// Token: 0x0400064C RID: 1612
		IDREFS,
		/// <summary>ENTITY type.</summary>
		// Token: 0x0400064D RID: 1613
		ENTITY,
		/// <summary>ENTITIES type.</summary>
		// Token: 0x0400064E RID: 1614
		ENTITIES,
		/// <summary>NMTOKEN type.</summary>
		// Token: 0x0400064F RID: 1615
		NMTOKEN,
		/// <summary>NMTOKENS type.</summary>
		// Token: 0x04000650 RID: 1616
		NMTOKENS,
		/// <summary>NOTATION type.</summary>
		// Token: 0x04000651 RID: 1617
		NOTATION,
		/// <summary>ENUMERATION type.</summary>
		// Token: 0x04000652 RID: 1618
		ENUMERATION,
		/// <summary>QName type.</summary>
		// Token: 0x04000653 RID: 1619
		QName,
		/// <summary>NCName type.</summary>
		// Token: 0x04000654 RID: 1620
		NCName,
		/// <summary>No type.</summary>
		// Token: 0x04000655 RID: 1621
		None
	}
}

using System;

namespace System.Xml.Schema
{
	/// <summary>Represents the validity of an XML item validated by the <see cref="T:System.Xml.Schema.XmlSchemaValidator" /> class.</summary>
	// Token: 0x020002BD RID: 701
	public enum XmlSchemaValidity
	{
		/// <summary>The validity of the XML item is not known.</summary>
		// Token: 0x040011B9 RID: 4537
		NotKnown,
		/// <summary>The XML item is valid.</summary>
		// Token: 0x040011BA RID: 4538
		Valid,
		/// <summary>The XML item is invalid.</summary>
		// Token: 0x040011BB RID: 4539
		Invalid
	}
}

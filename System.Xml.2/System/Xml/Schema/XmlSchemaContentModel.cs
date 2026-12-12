using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Specifies the order and structure of the child elements of a type.</summary>
	// Token: 0x0200027D RID: 637
	public abstract class XmlSchemaContentModel : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the content of the type.</summary>
		/// <returns>Provides the content of the type.</returns>
		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06002642 RID: 9794
		// (set) Token: 0x06002643 RID: 9795
		[XmlIgnore]
		public abstract XmlSchemaContent Content { get; set; }
	}
}

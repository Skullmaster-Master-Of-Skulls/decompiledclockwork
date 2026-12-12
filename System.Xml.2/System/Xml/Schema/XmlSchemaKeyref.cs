using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>This class represents the <see langword="keyref" /> element from XMLSchema as specified by the World Wide Web Consortium (W3C).</summary>
	// Token: 0x0200029D RID: 669
	public class XmlSchemaKeyref : XmlSchemaIdentityConstraint
	{
		/// <summary>Gets or sets the name of the key that this constraint refers to in another simple or complex type.</summary>
		/// <returns>The QName of the key that this constraint refers to.</returns>
		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600270B RID: 9995 RVA: 0x000CF46B File Offset: 0x000CD66B
		// (set) Token: 0x0600270C RID: 9996 RVA: 0x000CF473 File Offset: 0x000CD673
		[XmlAttribute("refer")]
		public XmlQualifiedName Refer
		{
			get
			{
				return this.refer;
			}
			set
			{
				this.refer = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x0400110E RID: 4366
		private XmlQualifiedName refer = XmlQualifiedName.Empty;
	}
}

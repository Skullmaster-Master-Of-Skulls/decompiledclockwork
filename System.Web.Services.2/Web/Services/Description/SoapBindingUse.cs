using System;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Specifies whether the message parts are encoded as abstract type definitions or concrete schema definitions.</summary>
	// Token: 0x0200008C RID: 140
	public enum SoapBindingUse
	{
		/// <summary>Specifies an empty string ("") value for the corresponding XML <see langword="use" /> attribute.</summary>
		// Token: 0x0400040B RID: 1035
		[XmlIgnore]
		Default,
		/// <summary>The message parts are encoded using given encoding rules.</summary>
		// Token: 0x0400040C RID: 1036
		[XmlEnum("encoded")]
		Encoded,
		/// <summary>The message parts represent a concrete schema.</summary>
		// Token: 0x0400040D RID: 1037
		[XmlEnum("literal")]
		Literal
	}
}

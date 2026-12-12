using System;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Specifies whether the import is made to the server or to the client computer.</summary>
	// Token: 0x02000078 RID: 120
	public enum ServiceDescriptionImportStyle
	{
		/// <summary>Specifies that the import should be made to the client computer.</summary>
		// Token: 0x040002FF RID: 767
		[XmlEnum("client")]
		Client,
		/// <summary>Specifies that the import should be made to the server.</summary>
		// Token: 0x04000300 RID: 768
		[XmlEnum("server")]
		Server,
		/// <summary>Specifies that the import should be made to a server interface.</summary>
		// Token: 0x04000301 RID: 769
		[XmlEnum("serverInterface")]
		ServerInterface
	}
}

using System;

namespace System.Web.Services.Protocols
{
	/// <summary>When overridden in a derived class, specifies a SOAP extension should run with an XML Web service method.</summary>
	// Token: 0x02000102 RID: 258
	public abstract class SoapExtensionAttribute : Attribute
	{
		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Type" /> of the SOAP extension.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the SOAP extension.</returns>
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060008D3 RID: 2259
		public abstract Type ExtensionType { get; }

		/// <summary>When overridden in a derived class, gets or set the priority of the SOAP extension.</summary>
		/// <returns>The priority of the SOAP extension.</returns>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060008D4 RID: 2260
		// (set) Token: 0x060008D5 RID: 2261
		public abstract int Priority { get; set; }
	}
}

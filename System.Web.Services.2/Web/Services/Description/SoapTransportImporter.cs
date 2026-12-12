using System;
using System.Security.Permissions;

namespace System.Web.Services.Description
{
	/// <summary>Serves as a base class for derived classes that import SOAP transmission protocols into XML Web services.</summary>
	// Token: 0x02000098 RID: 152
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class SoapTransportImporter
	{
		/// <summary>When overridden in a derived class, this method determines whether the specified transport protocol is supported by the XML Web service.</summary>
		/// <param name="transport">A URI representing the transport protocol to be checked. </param>
		/// <returns>
		///     <see langword="true" /> if the transport protocol is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600055A RID: 1370
		public abstract bool IsSupportedTransport(string transport);

		/// <summary>When overridden in a derived class, this method uses information contained in the <see cref="T:System.Web.Services.Description.ServiceDescription" /> object model (available through the <see cref="P:System.Web.Services.Description.SoapTransportImporter.ImportContext" /> property) to add transport-specific code to the class being generated.</summary>
		// Token: 0x0600055B RID: 1371
		public abstract void ImportClass();

		/// <summary>Gets or sets a reference to the <see cref="T:System.Web.Services.Description.SoapProtocolImporter" /> performing the import action.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.Services.Description.SoapProtocolImporter" /> performing the import action.</returns>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0002E978 File Offset: 0x0002CB78
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x0002E980 File Offset: 0x0002CB80
		public SoapProtocolImporter ImportContext
		{
			get
			{
				return this.protocolImporter;
			}
			set
			{
				this.protocolImporter = value;
			}
		}

		// Token: 0x04000441 RID: 1089
		private SoapProtocolImporter protocolImporter;
	}
}

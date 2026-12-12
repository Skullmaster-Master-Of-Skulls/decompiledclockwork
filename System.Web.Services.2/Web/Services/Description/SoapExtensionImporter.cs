using System;
using System.CodeDom;
using System.Security.Permissions;

namespace System.Web.Services.Description
{
	/// <summary>Provides a common interface and functionality for classes to generate code attributes that specify SOAP extensions.</summary>
	// Token: 0x02000086 RID: 134
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public abstract class SoapExtensionImporter
	{
		/// <summary>When overridden in a derived class, adds code attribute declarations to any method that represents an operation in a binding.</summary>
		/// <param name="metadata">A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> into which the <see cref="M:System.Web.Services.Description.SoapExtensionImporter.ImportMethod(System.CodeDom.CodeAttributeDeclarationCollection)" />  method can place new <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> instances.</param>
		// Token: 0x060004C4 RID: 1220
		public abstract void ImportMethod(CodeAttributeDeclarationCollection metadata);

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Description.SoapProtocolImporter" /> instance that invokes the <see cref="M:System.Web.Services.Description.SoapExtensionImporter.ImportMethod(System.CodeDom.CodeAttributeDeclarationCollection)" /> method.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.SoapProtocolImporter" /> instance that invokes the <see cref="M:System.Web.Services.Description.SoapExtensionImporter.ImportMethod(System.CodeDom.CodeAttributeDeclarationCollection)" /> method.</returns>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0002AC39 File Offset: 0x00028E39
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0002AC41 File Offset: 0x00028E41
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

		// Token: 0x040003F9 RID: 1017
		private SoapProtocolImporter protocolImporter;
	}
}

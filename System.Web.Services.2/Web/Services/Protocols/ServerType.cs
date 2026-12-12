using System;
using System.Security.Permissions;
using System.Security.Policy;

namespace System.Web.Services.Protocols
{
	/// <summary>The .NET Framework uses the <see cref="T:System.Web.Services.Protocols.ServerType" /> class to process XML Web service requests.</summary>
	// Token: 0x020000F7 RID: 247
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ServerType
	{
		/// <summary>Creates a new <see cref="T:System.Web.Services.Protocols.ServerType" />.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> that exposes the XML Web service.</param>
		// Token: 0x06000853 RID: 2131 RVA: 0x0003CA7C File Offset: 0x0003AC7C
		public ServerType(Type type)
		{
			this.type = type;
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x0003CA8B File Offset: 0x0003AC8B
		internal Type Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x0003CA93 File Offset: 0x0003AC93
		internal Evidence Evidence
		{
			get
			{
				new SecurityPermission(SecurityPermissionFlag.ControlEvidence).Assert();
				return this.Type.Assembly.Evidence;
			}
		}

		// Token: 0x0400053E RID: 1342
		private Type type;
	}
}

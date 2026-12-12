using System;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	// Token: 0x0200015C RID: 348
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[Serializable]
	public class ClientBuildManagerParameter
	{
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x00046497 File Offset: 0x00045497
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x0004649F File Offset: 0x0004549F
		public PrecompilationFlags PrecompilationFlags
		{
			get
			{
				return this._precompilationFlags;
			}
			set
			{
				this._precompilationFlags = value;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x000464A8 File Offset: 0x000454A8
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x000464B0 File Offset: 0x000454B0
		public string StrongNameKeyFile
		{
			get
			{
				return this._strongNameKeyFile;
			}
			set
			{
				this._strongNameKeyFile = value;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x000464B9 File Offset: 0x000454B9
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x000464C1 File Offset: 0x000454C1
		public string StrongNameKeyContainer
		{
			get
			{
				return this._strongNameKeyContainer;
			}
			set
			{
				this._strongNameKeyContainer = value;
			}
		}

		// Token: 0x04001611 RID: 5649
		private string _strongNameKeyFile;

		// Token: 0x04001612 RID: 5650
		private string _strongNameKeyContainer;

		// Token: 0x04001613 RID: 5651
		private PrecompilationFlags _precompilationFlags;
	}
}

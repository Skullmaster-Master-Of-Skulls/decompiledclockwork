using System;

namespace System.Configuration.Install
{
	/// <summary>Specifies what an installer should do during an uninstallation.</summary>
	// Token: 0x02000017 RID: 23
	public enum UninstallAction
	{
		/// <summary>Removes the resource the installer created.</summary>
		// Token: 0x040000C6 RID: 198
		Remove,
		/// <summary>Leaves the resource created by the installer as is.</summary>
		// Token: 0x040000C7 RID: 199
		NoAction
	}
}

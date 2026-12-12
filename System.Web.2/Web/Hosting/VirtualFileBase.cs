using System;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	// Token: 0x02000139 RID: 313
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class VirtualFileBase : MarshalByRefObject
	{
		// Token: 0x06000EE6 RID: 3814 RVA: 0x00043653 File Offset: 0x00042653
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x00043656 File Offset: 0x00042656
		public virtual string Name
		{
			get
			{
				return this._virtualPath.FileName;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00043663 File Offset: 0x00042663
		public string VirtualPath
		{
			get
			{
				return this._virtualPath.VirtualPathString;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x00043670 File Offset: 0x00042670
		internal VirtualPath VirtualPathObject
		{
			get
			{
				return this._virtualPath;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000EEA RID: 3818
		public abstract bool IsDirectory { get; }

		// Token: 0x040015AA RID: 5546
		internal VirtualPath _virtualPath;
	}
}

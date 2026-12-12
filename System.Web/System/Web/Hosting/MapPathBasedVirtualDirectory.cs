using System;
using System.Collections;

namespace System.Web.Hosting
{
	// Token: 0x020007D0 RID: 2000
	internal class MapPathBasedVirtualDirectory : VirtualDirectory
	{
		// Token: 0x0600600B RID: 24587 RVA: 0x0014BBD5 File Offset: 0x00149DD5
		public MapPathBasedVirtualDirectory(string virtualPath)
			: base(virtualPath)
		{
		}

		// Token: 0x17001B7A RID: 7034
		// (get) Token: 0x0600600C RID: 24588 RVA: 0x0014BBDE File Offset: 0x00149DDE
		public override IEnumerable Directories
		{
			get
			{
				return new MapPathBasedVirtualPathCollection(global::System.Web.VirtualPath.CreateNonRelative(base.VirtualPath), RequestedEntryType.Directories);
			}
		}

		// Token: 0x17001B7B RID: 7035
		// (get) Token: 0x0600600D RID: 24589 RVA: 0x0014BBF1 File Offset: 0x00149DF1
		public override IEnumerable Files
		{
			get
			{
				return new MapPathBasedVirtualPathCollection(global::System.Web.VirtualPath.CreateNonRelative(base.VirtualPath), RequestedEntryType.Files);
			}
		}

		// Token: 0x17001B7C RID: 7036
		// (get) Token: 0x0600600E RID: 24590 RVA: 0x0014BC04 File Offset: 0x00149E04
		public override IEnumerable Children
		{
			get
			{
				return new MapPathBasedVirtualPathCollection(global::System.Web.VirtualPath.CreateNonRelative(base.VirtualPath), RequestedEntryType.All);
			}
		}
	}
}

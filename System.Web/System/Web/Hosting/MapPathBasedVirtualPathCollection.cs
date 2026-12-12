using System;
using System.Collections;

namespace System.Web.Hosting
{
	// Token: 0x020007D2 RID: 2002
	internal class MapPathBasedVirtualPathCollection : MarshalByRefObject, IEnumerable
	{
		// Token: 0x0600600F RID: 24591 RVA: 0x0014BC17 File Offset: 0x00149E17
		internal MapPathBasedVirtualPathCollection(VirtualPath virtualPath, RequestedEntryType requestedEntryType)
		{
			this._virtualPath = virtualPath;
			this._requestedEntryType = requestedEntryType;
		}

		// Token: 0x06006010 RID: 24592 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06006011 RID: 24593 RVA: 0x0014BC2D File Offset: 0x00149E2D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new MapPathBasedVirtualPathEnumerator(this._virtualPath, this._requestedEntryType);
		}

		// Token: 0x04003238 RID: 12856
		private VirtualPath _virtualPath;

		// Token: 0x04003239 RID: 12857
		private RequestedEntryType _requestedEntryType;
	}
}

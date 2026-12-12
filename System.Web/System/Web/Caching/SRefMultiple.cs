using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;

namespace System.Web.Caching
{
	// Token: 0x02000894 RID: 2196
	internal class SRefMultiple
	{
		// Token: 0x06006712 RID: 26386 RVA: 0x0016BCC1 File Offset: 0x00169EC1
		internal void AddSRefTarget(object o)
		{
			this._srefs.Add(new SRef(o));
		}

		// Token: 0x17001CC9 RID: 7369
		// (get) Token: 0x06006713 RID: 26387 RVA: 0x0016BCD4 File Offset: 0x00169ED4
		internal long ApproximateSize
		{
			[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
			get
			{
				return this._srefs.Sum<SRef>((SRef s) => s.ApproximateSize);
			}
		}

		// Token: 0x06006714 RID: 26388 RVA: 0x0016BD00 File Offset: 0x00169F00
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal void Dispose()
		{
			foreach (SRef sref in this._srefs)
			{
				sref.Dispose();
			}
		}

		// Token: 0x0400353E RID: 13630
		private List<SRef> _srefs = new List<SRef>();
	}
}

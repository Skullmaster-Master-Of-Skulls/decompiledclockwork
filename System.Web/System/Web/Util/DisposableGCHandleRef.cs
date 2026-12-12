using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001E3 RID: 483
	internal class DisposableGCHandleRef<T> : IDisposable where T : class, IDisposable
	{
		// Token: 0x060017BF RID: 6079 RVA: 0x0004A6A0 File Offset: 0x000488A0
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		public DisposableGCHandleRef(T t)
		{
			this._handle = GCHandle.Alloc(t);
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060017C0 RID: 6080 RVA: 0x0004A6B9 File Offset: 0x000488B9
		public T Target
		{
			[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
			get
			{
				return (T)((object)this._handle.Target);
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0004A6CB File Offset: 0x000488CB
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		public void Dispose()
		{
			this.Target.Dispose();
			if (this._handle.IsAllocated)
			{
				this._handle.Free();
			}
		}

		// Token: 0x0400172F RID: 5935
		private GCHandle _handle;
	}
}

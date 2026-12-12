using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001D4 RID: 468
	[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
	internal sealed class PinnedArraySegment<T> : IDisposable
	{
		// Token: 0x0600177D RID: 6013 RVA: 0x00049808 File Offset: 0x00047A08
		internal PinnedArraySegment(ArraySegment<T> segment)
		{
			segment = new ArraySegment<T>(segment.Array, segment.Offset, segment.Count);
			this._gcHandle = GCHandle.Alloc(segment.Array, GCHandleType.Pinned);
			this._pointer = Marshal.UnsafeAddrOfPinnedArrayElement(segment.Array, segment.Offset);
			this._count = segment.Count;
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x0600177E RID: 6014 RVA: 0x00049870 File Offset: 0x00047A70
		public int Count
		{
			get
			{
				this.ThrowIfDisposed();
				return this._count;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x0004987E File Offset: 0x00047A7E
		public IntPtr Pointer
		{
			get
			{
				this.ThrowIfDisposed();
				return this._pointer;
			}
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x0004988C File Offset: 0x00047A8C
		public void Dispose()
		{
			if (this._pointer != IntPtr.Zero)
			{
				this._pointer = IntPtr.Zero;
				this._gcHandle.Free();
			}
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x000498B6 File Offset: 0x00047AB6
		private void ThrowIfDisposed()
		{
			if (this._pointer == IntPtr.Zero)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x04001714 RID: 5908
		private int _count;

		// Token: 0x04001715 RID: 5909
		private GCHandle _gcHandle;

		// Token: 0x04001716 RID: 5910
		private IntPtr _pointer;
	}
}

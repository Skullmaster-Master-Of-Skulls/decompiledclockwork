using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001FF RID: 511
	internal class SafeNativeOverlapped : SafeHandle
	{
		// Token: 0x06001331 RID: 4913 RVA: 0x00065904 File Offset: 0x00063B04
		internal SafeNativeOverlapped()
			: this(IntPtr.Zero)
		{
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x00065911 File Offset: 0x00063B11
		internal unsafe SafeNativeOverlapped(NativeOverlapped* handle)
			: this((IntPtr)((void*)handle))
		{
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0006591F File Offset: 0x00063B1F
		internal SafeNativeOverlapped(IntPtr handle)
			: base(IntPtr.Zero, true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x00065934 File Offset: 0x00063B34
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00065948 File Offset: 0x00063B48
		public unsafe void ReinitializeNativeOverlapped()
		{
			IntPtr handle = this.handle;
			if (handle != IntPtr.Zero)
			{
				((NativeOverlapped*)(void*)handle)->InternalHigh = IntPtr.Zero;
				((NativeOverlapped*)(void*)handle)->InternalLow = IntPtr.Zero;
				((NativeOverlapped*)(void*)handle)->EventHandle = IntPtr.Zero;
			}
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0006599C File Offset: 0x00063B9C
		protected unsafe override bool ReleaseHandle()
		{
			IntPtr intPtr = Interlocked.Exchange(ref this.handle, IntPtr.Zero);
			if (intPtr != IntPtr.Zero && !NclUtilities.HasShutdownStarted)
			{
				Overlapped.Free((NativeOverlapped*)(void*)intPtr);
			}
			return true;
		}

		// Token: 0x0400153F RID: 5439
		internal static readonly SafeNativeOverlapped Zero = new SafeNativeOverlapped();
	}
}

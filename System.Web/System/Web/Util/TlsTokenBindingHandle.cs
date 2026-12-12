using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Web.Hosting;

namespace System.Web.Util
{
	// Token: 0x020001C9 RID: 457
	internal sealed class TlsTokenBindingHandle : HeapAllocHandle
	{
		// Token: 0x06001756 RID: 5974 RVA: 0x00049384 File Offset: 0x00047584
		internal TlsTokenBindingHandle(IntPtr mgdContext)
		{
			int num = UnsafeIISMethods.MgdGetTlsTokenBindingIdentifiers(mgdContext, ref this.handle, out this._providedTokenBlob, out this._providedTokenBlobSize, out this._referredTokenBlob, out this._referredtokenBlobSize);
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x000493C2 File Offset: 0x000475C2
		public byte[] GetProvidedToken()
		{
			return this.GetTokenImpl(this._providedTokenBlob, this._providedTokenBlobSize);
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x000493D6 File Offset: 0x000475D6
		public byte[] GetReferredToken()
		{
			return this.GetTokenImpl(this._referredTokenBlob, this._referredtokenBlobSize);
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x000493EC File Offset: 0x000475EC
		private byte[] GetTokenImpl(IntPtr blob, uint blobSize)
		{
			if (blob == IntPtr.Zero || blobSize == 0U)
			{
				return null;
			}
			byte[] array = new byte[blobSize];
			int num = array.Length;
			bool flag = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				base.DangerousAddRef(ref flag);
				Marshal.Copy(blob, array, 0, num);
			}
			finally
			{
				if (flag)
				{
					base.DangerousRelease();
				}
			}
			return array;
		}

		// Token: 0x04001702 RID: 5890
		private readonly IntPtr _providedTokenBlob;

		// Token: 0x04001703 RID: 5891
		private readonly uint _providedTokenBlobSize;

		// Token: 0x04001704 RID: 5892
		private readonly IntPtr _referredTokenBlob;

		// Token: 0x04001705 RID: 5893
		private readonly uint _referredtokenBlobSize;
	}
}

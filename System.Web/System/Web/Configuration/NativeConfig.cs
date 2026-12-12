using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200071C RID: 1820
	internal sealed class NativeConfig : CriticalFinalizerObject, IDisposable
	{
		// Token: 0x0600579B RID: 22427 RVA: 0x00132DCE File Offset: 0x00130FCE
		private NativeConfig()
		{
		}

		// Token: 0x0600579C RID: 22428 RVA: 0x00132DD8 File Offset: 0x00130FD8
		internal NativeConfig(string version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			int num = 0;
			using (new IISVersionHelper(version))
			{
				num = UnsafeIISMethods.MgdCreateNativeConfigSystem(out this._nativeConfig);
			}
			Misc.ThrowIfFailedHr(num);
		}

		// Token: 0x0600579D RID: 22429 RVA: 0x00132E30 File Offset: 0x00131030
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		~NativeConfig()
		{
			this.Dispose(false);
		}

		// Token: 0x0600579E RID: 22430 RVA: 0x00132E60 File Offset: 0x00131060
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600579F RID: 22431 RVA: 0x00132E70 File Offset: 0x00131070
		private void Dispose(bool disposing)
		{
			if (this._nativeConfig != IntPtr.Zero)
			{
				IntPtr intPtr = Interlocked.Exchange(ref this._nativeConfig, IntPtr.Zero);
				if (intPtr != IntPtr.Zero)
				{
					int num = UnsafeIISMethods.MgdReleaseNativeConfigSystem(intPtr);
					Misc.ThrowIfFailedHr(num);
				}
			}
		}

		// Token: 0x060057A0 RID: 22432 RVA: 0x00132EBC File Offset: 0x001310BC
		internal string GetSiteNameFromId(uint siteID)
		{
			IntPtr zero = IntPtr.Zero;
			int num = 0;
			string text = null;
			try
			{
				text = ((UnsafeIISMethods.MgdGetSiteNameFromId(this._nativeConfig, siteID, out zero, out num) == 0 && zero != IntPtr.Zero) ? StringUtil.StringFromWCharPtr(zero, num) : string.Empty);
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero);
				}
			}
			return text;
		}

		// Token: 0x060057A1 RID: 22433 RVA: 0x00132F2C File Offset: 0x0013112C
		internal string MapPathDirect(string siteName, VirtualPath path)
		{
			string text = null;
			IntPtr zero = IntPtr.Zero;
			int num = 0;
			try
			{
				int num2 = UnsafeIISMethods.MgdMapPathDirect(this._nativeConfig, siteName, path.VirtualPathString, out zero, out num);
				if (num2 < 0)
				{
					throw new InvalidOperationException(SR.GetString("Cannot_map_path", new object[] { path.VirtualPathString }));
				}
				text = ((zero != IntPtr.Zero) ? StringUtil.StringFromWCharPtr(zero, num) : null);
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeBSTR(zero);
				}
			}
			return text;
		}

		// Token: 0x060057A2 RID: 22434 RVA: 0x00132FBC File Offset: 0x001311BC
		internal int MgdGetAppCollection(string siteName, string virtualPath, out IntPtr pBstr, out int cBstr, out IntPtr pAppCollection, out int count)
		{
			return UnsafeIISMethods.MgdGetAppCollection(this._nativeConfig, siteName, virtualPath, out pBstr, out cBstr, out pAppCollection, out count);
		}

		// Token: 0x060057A3 RID: 22435 RVA: 0x00132FD2 File Offset: 0x001311D2
		internal bool MgdIsWithinApp(string siteName, string appPath, string virtualPath)
		{
			return UnsafeIISMethods.MgdIsWithinApp(this._nativeConfig, siteName, appPath, virtualPath);
		}

		// Token: 0x060057A4 RID: 22436 RVA: 0x00132FE2 File Offset: 0x001311E2
		internal int MgdGetVrPathCreds(string siteName, string virtualPath, out IntPtr bstrUserName, out int cchUserName, out IntPtr bstrPassword, out int cchPassword)
		{
			return UnsafeIISMethods.MgdGetVrPathCreds(this._nativeConfig, siteName, virtualPath, out bstrUserName, out cchUserName, out bstrPassword, out cchPassword);
		}

		// Token: 0x060057A5 RID: 22437 RVA: 0x00132FF8 File Offset: 0x001311F8
		internal uint MgdResolveSiteName(string siteName)
		{
			return UnsafeIISMethods.MgdResolveSiteName(this._nativeConfig, siteName);
		}

		// Token: 0x060057A6 RID: 22438 RVA: 0x00133006 File Offset: 0x00131206
		internal int MgdGetAppPathForPath(uint siteId, string virtualPath, out IntPtr bstrPath, out int cchPath)
		{
			return UnsafeIISMethods.MgdGetAppPathForPath(this._nativeConfig, siteId, virtualPath, out bstrPath, out cchPath);
		}

		// Token: 0x04002E93 RID: 11923
		private IntPtr _nativeConfig;
	}
}

using System;
using System.IO;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Security
{
	// Token: 0x020005DA RID: 1498
	internal class FileSecurityDescriptorWrapper : IDisposable
	{
		// Token: 0x06004BAD RID: 19373 RVA: 0x00101B1C File Offset: 0x000FFD1C
		~FileSecurityDescriptorWrapper()
		{
			this.FreeSecurityDescriptor();
		}

		// Token: 0x06004BAE RID: 19374 RVA: 0x00101B48 File Offset: 0x000FFD48
		internal FileSecurityDescriptorWrapper(string strFile)
		{
			this._FileName = FileUtil.RemoveTrailingDirectoryBackSlash(strFile);
			this._securityDescriptor = UnsafeNativeMethods.GetFileSecurityDescriptor(this._FileName);
		}

		// Token: 0x06004BAF RID: 19375 RVA: 0x00101B70 File Offset: 0x000FFD70
		internal bool IsAccessAllowed(IntPtr iToken, int iAccess)
		{
			if (iToken == IntPtr.Zero)
			{
				return true;
			}
			if (this._SecurityDescriptorBeingFreed)
			{
				return this.IsAccessAllowedUsingNewSecurityDescriptor(iToken, iAccess);
			}
			this._Lock.AcquireReaderLock();
			try
			{
				try
				{
					if (!this._SecurityDescriptorBeingFreed)
					{
						if (this._securityDescriptor == IntPtr.Zero)
						{
							return true;
						}
						if (this._securityDescriptor == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
						{
							return false;
						}
						return UnsafeNativeMethods.IsAccessToFileAllowed(this._securityDescriptor, iToken, iAccess) != 0;
					}
				}
				finally
				{
					this._Lock.ReleaseReaderLock();
				}
			}
			catch
			{
				throw;
			}
			return this.IsAccessAllowedUsingNewSecurityDescriptor(iToken, iAccess);
		}

		// Token: 0x06004BB0 RID: 19376 RVA: 0x00101C28 File Offset: 0x000FFE28
		private bool IsAccessAllowedUsingNewSecurityDescriptor(IntPtr iToken, int iAccess)
		{
			if (iToken == IntPtr.Zero)
			{
				return true;
			}
			IntPtr fileSecurityDescriptor = UnsafeNativeMethods.GetFileSecurityDescriptor(this._FileName);
			if (fileSecurityDescriptor == IntPtr.Zero)
			{
				return true;
			}
			if (fileSecurityDescriptor == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
			{
				return false;
			}
			bool flag;
			try
			{
				try
				{
					flag = UnsafeNativeMethods.IsAccessToFileAllowed(fileSecurityDescriptor, iToken, iAccess) != 0;
				}
				finally
				{
					UnsafeNativeMethods.FreeFileSecurityDescriptor(fileSecurityDescriptor);
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		// Token: 0x06004BB1 RID: 19377 RVA: 0x00101CA4 File Offset: 0x000FFEA4
		internal void OnCacheItemRemoved(string key, object value, CacheItemRemovedReason reason)
		{
			this.FreeSecurityDescriptor();
		}

		// Token: 0x06004BB2 RID: 19378 RVA: 0x00101CAC File Offset: 0x000FFEAC
		internal void FreeSecurityDescriptor()
		{
			if (!this.IsSecurityDescriptorValid())
			{
				return;
			}
			this._SecurityDescriptorBeingFreed = true;
			this._Lock.AcquireWriterLock();
			try
			{
				try
				{
					if (this.IsSecurityDescriptorValid())
					{
						IntPtr securityDescriptor = this._securityDescriptor;
						this._securityDescriptor = UnsafeNativeMethods.INVALID_HANDLE_VALUE;
						UnsafeNativeMethods.FreeFileSecurityDescriptor(securityDescriptor);
					}
				}
				finally
				{
					this._Lock.ReleaseWriterLock();
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06004BB3 RID: 19379 RVA: 0x00101D28 File Offset: 0x000FFF28
		internal bool IsSecurityDescriptorValid()
		{
			return this._securityDescriptor != UnsafeNativeMethods.INVALID_HANDLE_VALUE && this._securityDescriptor != IntPtr.Zero;
		}

		// Token: 0x06004BB4 RID: 19380 RVA: 0x00101D50 File Offset: 0x000FFF50
		internal string GetCacheDependencyPath()
		{
			if (this._securityDescriptor == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
			{
				return null;
			}
			if (this._securityDescriptor != IntPtr.Zero)
			{
				return this._FileName;
			}
			return FileUtil.GetFirstExistingDirectory(FileSecurityDescriptorWrapper.AppRoot, this._FileName);
		}

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x06004BB5 RID: 19381 RVA: 0x00101D9C File Offset: 0x000FFF9C
		private static string AppRoot
		{
			get
			{
				string text = FileSecurityDescriptorWrapper._AppRoot;
				if (text == null)
				{
					InternalSecurityPermissions.AppPathDiscovery.Assert();
					text = Path.GetFullPath(HttpRuntime.AppDomainAppPathInternal);
					text = FileUtil.RemoveTrailingDirectoryBackSlash(text);
				}
				return text;
			}
		}

		// Token: 0x06004BB6 RID: 19382 RVA: 0x00101DCF File Offset: 0x000FFFCF
		void IDisposable.Dispose()
		{
			this.FreeSecurityDescriptor();
			GC.SuppressFinalize(this);
		}

		// Token: 0x040028C4 RID: 10436
		private IntPtr _securityDescriptor;

		// Token: 0x040028C5 RID: 10437
		internal bool _AnonymousAccessChecked;

		// Token: 0x040028C6 RID: 10438
		internal bool _AnonymousAccess;

		// Token: 0x040028C7 RID: 10439
		private bool _SecurityDescriptorBeingFreed;

		// Token: 0x040028C8 RID: 10440
		private string _FileName;

		// Token: 0x040028C9 RID: 10441
		private ReadWriteSpinLock _Lock;

		// Token: 0x040028CA RID: 10442
		private static string _AppRoot;
	}
}

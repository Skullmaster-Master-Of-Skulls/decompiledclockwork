using System;
using System.Collections;
using System.IO;

namespace System.Web.Util
{
	// Token: 0x020001FD RID: 509
	internal class FileEnumerator : FileData, IEnumerable, IEnumerator, IDisposable
	{
		// Token: 0x06001908 RID: 6408 RVA: 0x0004D7B8 File Offset: 0x0004B9B8
		internal static FileEnumerator Create(string path)
		{
			return new FileEnumerator(path);
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x0004D7C0 File Offset: 0x0004B9C0
		private FileEnumerator(string path)
		{
			this._path = Path.GetFullPath(path);
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x0004D7E0 File Offset: 0x0004B9E0
		~FileEnumerator()
		{
			((IDisposable)this).Dispose();
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x0004D80C File Offset: 0x0004BA0C
		private bool SkipCurrent()
		{
			return this._wfd.cFileName == "." || this._wfd.cFileName == "..";
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x00004335 File Offset: 0x00002535
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x0004D840 File Offset: 0x0004BA40
		bool IEnumerator.MoveNext()
		{
			for (;;)
			{
				if (this._hFindFile == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
				{
					this._hFindFile = UnsafeNativeMethods.FindFirstFile(this._path + "\\*.*", out this._wfd);
					if (this._hFindFile == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
					{
						break;
					}
				}
				else if (!UnsafeNativeMethods.FindNextFile(this._hFindFile, out this._wfd))
				{
					return false;
				}
				if (!this.SkipCurrent())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x00004335 File Offset: 0x00002535
		object IEnumerator.Current
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x0004D8B4 File Offset: 0x0004BAB4
		void IEnumerator.Reset()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x0004D8BB File Offset: 0x0004BABB
		void IDisposable.Dispose()
		{
			if (this._hFindFile != UnsafeNativeMethods.INVALID_HANDLE_VALUE)
			{
				UnsafeNativeMethods.FindClose(this._hFindFile);
				this._hFindFile = UnsafeNativeMethods.INVALID_HANDLE_VALUE;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x040017A7 RID: 6055
		private IntPtr _hFindFile = UnsafeNativeMethods.INVALID_HANDLE_VALUE;
	}
}

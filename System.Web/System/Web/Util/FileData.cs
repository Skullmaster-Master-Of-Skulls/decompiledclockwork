using System;

namespace System.Web.Util
{
	// Token: 0x020001FC RID: 508
	internal abstract class FileData
	{
		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x0004D75C File Offset: 0x0004B95C
		internal string Name
		{
			get
			{
				return this._wfd.cFileName;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x0004D769 File Offset: 0x0004B969
		internal string FullName
		{
			get
			{
				return this._path + "\\" + this._wfd.cFileName;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x0004D786 File Offset: 0x0004B986
		internal bool IsDirectory
		{
			get
			{
				return (this._wfd.dwFileAttributes & 16U) > 0U;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x0004D799 File Offset: 0x0004B999
		internal bool IsHidden
		{
			get
			{
				return (this._wfd.dwFileAttributes & 2U) > 0U;
			}
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x0004D7AB File Offset: 0x0004B9AB
		internal FindFileData GetFindFileData()
		{
			return new FindFileData(ref this._wfd);
		}

		// Token: 0x040017A5 RID: 6053
		protected string _path;

		// Token: 0x040017A6 RID: 6054
		protected UnsafeNativeMethods.WIN32_FIND_DATA _wfd;
	}
}

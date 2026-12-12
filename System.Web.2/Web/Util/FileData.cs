using System;

namespace System.Web.Util
{
	// Token: 0x02000765 RID: 1893
	internal abstract class FileData
	{
		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x06005BF7 RID: 23543 RVA: 0x00171394 File Offset: 0x00170394
		internal string Name
		{
			get
			{
				return this._wfd.cFileName;
			}
		}

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x06005BF8 RID: 23544 RVA: 0x001713A1 File Offset: 0x001703A1
		internal string FullName
		{
			get
			{
				return this._path + "\\" + this._wfd.cFileName;
			}
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x06005BF9 RID: 23545 RVA: 0x001713BE File Offset: 0x001703BE
		internal bool IsDirectory
		{
			get
			{
				return (this._wfd.dwFileAttributes & 16U) != 0U;
			}
		}

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x06005BFA RID: 23546 RVA: 0x001713D4 File Offset: 0x001703D4
		internal bool IsHidden
		{
			get
			{
				return (this._wfd.dwFileAttributes & 2U) != 0U;
			}
		}

		// Token: 0x06005BFB RID: 23547 RVA: 0x001713E9 File Offset: 0x001703E9
		internal FindFileData GetFindFileData()
		{
			return new FindFileData(ref this._wfd);
		}

		// Token: 0x04003137 RID: 12599
		protected string _path;

		// Token: 0x04003138 RID: 12600
		protected UnsafeNativeMethods.WIN32_FIND_DATA _wfd;
	}
}

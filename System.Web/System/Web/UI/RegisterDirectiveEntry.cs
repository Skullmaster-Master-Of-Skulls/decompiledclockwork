using System;

namespace System.Web.UI
{
	// Token: 0x02000241 RID: 577
	internal abstract class RegisterDirectiveEntry : SourceLineInfo
	{
		// Token: 0x06001ADF RID: 6879 RVA: 0x00054501 File Offset: 0x00052701
		internal RegisterDirectiveEntry(string tagPrefix)
		{
			this._tagPrefix = tagPrefix;
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x00054510 File Offset: 0x00052710
		internal string TagPrefix
		{
			get
			{
				return this._tagPrefix;
			}
		}

		// Token: 0x04001871 RID: 6257
		private string _tagPrefix;
	}
}

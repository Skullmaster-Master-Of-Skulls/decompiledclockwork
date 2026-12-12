using System;

namespace System.Web.Security
{
	// Token: 0x020005DB RID: 1499
	internal class FileAccessFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x06004BB7 RID: 19383 RVA: 0x00101DDD File Offset: 0x000FFFDD
		internal FileAccessFailedErrorFormatter(string strFile)
		{
			this._strFile = strFile;
			if (this._strFile == null)
			{
				this._strFile = string.Empty;
			}
		}

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06004BB8 RID: 19384 RVA: 0x00100D80 File Offset: 0x000FEF80
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06004BB9 RID: 19385 RVA: 0x00101DFF File Offset: 0x000FFFFF
		protected override string Description
		{
			get
			{
				return SR.GetString("Assess_Denied_Description3");
			}
		}

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x06004BBA RID: 19386 RVA: 0x00101E0B File Offset: 0x0010000B
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Section_Title3");
			}
		}

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x06004BBB RID: 19387 RVA: 0x00101E18 File Offset: 0x00100018
		protected override string MiscSectionContent
		{
			get
			{
				string text;
				if (this._strFile.Length > 0)
				{
					text = SR.GetString("Assess_Denied_Misc_Content3", new object[] { HttpRuntime.GetSafePath(this._strFile) });
				}
				else
				{
					text = SR.GetString("Assess_Denied_Misc_Content3_2");
				}
				this.AdaptiveMiscContent.Add(text);
				return text;
			}
		}

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x06004BBC RID: 19388 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x06004BBD RID: 19389 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x06004BBE RID: 19390 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040028CB RID: 10443
		private string _strFile;
	}
}

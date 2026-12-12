using System;

namespace System.Web.Security
{
	// Token: 0x020005D4 RID: 1492
	internal class AuthFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x06004B89 RID: 19337 RVA: 0x000099DF File Offset: 0x00007BDF
		internal AuthFailedErrorFormatter()
		{
		}

		// Token: 0x06004B8A RID: 19338 RVA: 0x00100D1C File Offset: 0x000FEF1C
		internal static string GetErrorText()
		{
			if (AuthFailedErrorFormatter._strErrorText != null)
			{
				return AuthFailedErrorFormatter._strErrorText;
			}
			object syncObject = AuthFailedErrorFormatter._syncObject;
			lock (syncObject)
			{
				if (AuthFailedErrorFormatter._strErrorText == null)
				{
					AuthFailedErrorFormatter._strErrorText = new AuthFailedErrorFormatter().GetErrorMessage();
				}
			}
			return AuthFailedErrorFormatter._strErrorText;
		}

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x06004B8B RID: 19339 RVA: 0x00100D80 File Offset: 0x000FEF80
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x06004B8C RID: 19340 RVA: 0x00100D8C File Offset: 0x000FEF8C
		protected override string Description
		{
			get
			{
				return SR.GetString("Assess_Denied_Description1");
			}
		}

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x06004B8D RID: 19341 RVA: 0x00100D98 File Offset: 0x000FEF98
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_MiscTitle1");
			}
		}

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x06004B8E RID: 19342 RVA: 0x00100DA4 File Offset: 0x000FEFA4
		protected override string MiscSectionContent
		{
			get
			{
				string @string = SR.GetString("Assess_Denied_MiscContent1");
				this.AdaptiveMiscContent.Add(@string);
				return @string;
			}
		}

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x06004B8F RID: 19343 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06004B90 RID: 19344 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x06004B91 RID: 19345 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040028B1 RID: 10417
		private static string _strErrorText;

		// Token: 0x040028B2 RID: 10418
		private static object _syncObject = new object();
	}
}

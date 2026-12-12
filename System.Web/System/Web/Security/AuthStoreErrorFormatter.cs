using System;

namespace System.Web.Security
{
	// Token: 0x020005D2 RID: 1490
	internal sealed class AuthStoreErrorFormatter : ErrorFormatter
	{
		// Token: 0x06004B76 RID: 19318 RVA: 0x000099DF File Offset: 0x00007BDF
		internal AuthStoreErrorFormatter()
		{
		}

		// Token: 0x06004B77 RID: 19319 RVA: 0x00100AF8 File Offset: 0x000FECF8
		internal static string GetErrorText()
		{
			if (AuthStoreErrorFormatter.s_errMsg != null)
			{
				return AuthStoreErrorFormatter.s_errMsg;
			}
			object obj = AuthStoreErrorFormatter.s_Lock;
			lock (obj)
			{
				if (AuthStoreErrorFormatter.s_errMsg != null)
				{
					return AuthStoreErrorFormatter.s_errMsg;
				}
				AuthStoreErrorFormatter authStoreErrorFormatter = new AuthStoreErrorFormatter();
				AuthStoreErrorFormatter.s_errMsg = authStoreErrorFormatter.GetErrorMessage();
			}
			return AuthStoreErrorFormatter.s_errMsg;
		}

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x06004B78 RID: 19320 RVA: 0x00100B68 File Offset: 0x000FED68
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("AuthStoreNotInstalled_Title");
			}
		}

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x06004B79 RID: 19321 RVA: 0x00100B74 File Offset: 0x000FED74
		protected override string Description
		{
			get
			{
				return SR.GetString("AuthStoreNotInstalled_Description");
			}
		}

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x06004B7A RID: 19322 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string MiscSectionTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x06004B7B RID: 19323 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string MiscSectionContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06004B7C RID: 19324 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x06004B7D RID: 19325 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x06004B7E RID: 19326 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040028AE RID: 10414
		private static string s_errMsg = null;

		// Token: 0x040028AF RID: 10415
		private static object s_Lock = new object();
	}
}

using System;

namespace System.Web.Security
{
	// Token: 0x0200034C RID: 844
	internal class PassportAuthFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x060028D8 RID: 10456 RVA: 0x000B2EF9 File Offset: 0x000B1EF9
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("PassportAuthFailed_Title");
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x060028D9 RID: 10457 RVA: 0x000B2F05 File Offset: 0x000B1F05
		protected override string Description
		{
			get
			{
				return SR.GetString("PassportAuthFailed_Description");
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x000B2F11 File Offset: 0x000B1F11
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x060028DB RID: 10459 RVA: 0x000B2F1D File Offset: 0x000B1F1D
		protected override string MiscSectionContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060028DC RID: 10460 RVA: 0x000B2F20 File Offset: 0x000B1F20
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060028DD RID: 10461 RVA: 0x000B2F23 File Offset: 0x000B1F23
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x000B2F26 File Offset: 0x000B1F26
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}
	}
}

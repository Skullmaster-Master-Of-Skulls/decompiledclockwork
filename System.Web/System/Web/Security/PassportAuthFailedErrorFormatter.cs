using System;

namespace System.Web.Security
{
	// Token: 0x020005EC RID: 1516
	internal class PassportAuthFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x06004C69 RID: 19561 RVA: 0x00104F04 File Offset: 0x00103104
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("PassportAuthFailed_Title");
			}
		}

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x06004C6A RID: 19562 RVA: 0x00104F10 File Offset: 0x00103110
		protected override string Description
		{
			get
			{
				return SR.GetString("PassportAuthFailed_Description");
			}
		}

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x06004C6B RID: 19563 RVA: 0x00100D80 File Offset: 0x000FEF80
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x06004C6C RID: 19564 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string MiscSectionContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x06004C6D RID: 19565 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x06004C6E RID: 19566 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x06004C6F RID: 19567 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}
	}
}

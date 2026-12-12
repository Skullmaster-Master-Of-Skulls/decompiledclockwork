using System;
using System.Collections.Specialized;

namespace System.Web.Configuration
{
	// Token: 0x02000767 RID: 1895
	internal class UrlAuthFailedErrorFormatter : ErrorFormatter
	{
		// Token: 0x06005B5C RID: 23388 RVA: 0x0013CDBC File Offset: 0x0013AFBC
		internal UrlAuthFailedErrorFormatter()
		{
		}

		// Token: 0x06005B5D RID: 23389 RVA: 0x0013CDCF File Offset: 0x0013AFCF
		internal static string GetErrorText()
		{
			return UrlAuthFailedErrorFormatter.GetErrorText(HttpContext.Current);
		}

		// Token: 0x06005B5E RID: 23390 RVA: 0x0013CDDC File Offset: 0x0013AFDC
		internal static string GetErrorText(HttpContext context)
		{
			bool isCustomErrorEnabled = context.IsCustomErrorEnabled;
			return new UrlAuthFailedErrorFormatter().GetErrorMessage(context, isCustomErrorEnabled);
		}

		// Token: 0x17001AC7 RID: 6855
		// (get) Token: 0x06005B5F RID: 23391 RVA: 0x00100D80 File Offset: 0x000FEF80
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Title");
			}
		}

		// Token: 0x17001AC8 RID: 6856
		// (get) Token: 0x06005B60 RID: 23392 RVA: 0x0013CDFC File Offset: 0x0013AFFC
		protected override string Description
		{
			get
			{
				return SR.GetString("Assess_Denied_Description2");
			}
		}

		// Token: 0x17001AC9 RID: 6857
		// (get) Token: 0x06005B61 RID: 23393 RVA: 0x0013CE08 File Offset: 0x0013B008
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("Assess_Denied_Section_Title2");
			}
		}

		// Token: 0x17001ACA RID: 6858
		// (get) Token: 0x06005B62 RID: 23394 RVA: 0x0013CE14 File Offset: 0x0013B014
		protected override string MiscSectionContent
		{
			get
			{
				string text = HttpUtility.FormatPlainTextAsHtml(SR.GetString("Assess_Denied_Misc_Content2"));
				this.AdaptiveMiscContent.Add(text);
				return text;
			}
		}

		// Token: 0x17001ACB RID: 6859
		// (get) Token: 0x06005B63 RID: 23395 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001ACC RID: 6860
		// (get) Token: 0x06005B64 RID: 23396 RVA: 0x0000298D File Offset: 0x00000B8D
		protected override string ColoredSquareContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001ACD RID: 6861
		// (get) Token: 0x06005B65 RID: 23397 RVA: 0x0013CE3F File Offset: 0x0013B03F
		protected override StringCollection AdaptiveMiscContent
		{
			get
			{
				return this._adaptiveMiscContent;
			}
		}

		// Token: 0x17001ACE RID: 6862
		// (get) Token: 0x06005B66 RID: 23398 RVA: 0x00007722 File Offset: 0x00005922
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04003033 RID: 12339
		private StringCollection _adaptiveMiscContent = new StringCollection();
	}
}

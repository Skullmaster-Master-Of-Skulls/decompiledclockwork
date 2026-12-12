using System;

namespace System.Web.Handlers
{
	// Token: 0x0200027E RID: 638
	internal class TraceHandlerErrorFormatter : ErrorFormatter
	{
		// Token: 0x06002104 RID: 8452 RVA: 0x000911A5 File Offset: 0x000901A5
		internal TraceHandlerErrorFormatter(bool isRemote)
		{
			this._isRemote = isRemote;
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06002105 RID: 8453 RVA: 0x000911B4 File Offset: 0x000901B4
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("Trace_Error_Title");
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x000911C0 File Offset: 0x000901C0
		protected override string Description
		{
			get
			{
				if (this._isRemote)
				{
					return SR.GetString("Trace_Error_LocalOnly_Description");
				}
				return HttpUtility.HtmlEncode(SR.GetString("Trace_Error_Enabled_Description"));
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06002107 RID: 8455 RVA: 0x000911E4 File Offset: 0x000901E4
		protected override string MiscSectionTitle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x000911E7 File Offset: 0x000901E7
		protected override string MiscSectionContent
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x000911EC File Offset: 0x000901EC
		protected override string ColoredSquareTitle
		{
			get
			{
				string @string = SR.GetString("Generic_Err_Details_Title");
				this.AdaptiveMiscContent.Add(@string);
				return @string;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x00091214 File Offset: 0x00090214
		protected override string ColoredSquareDescription
		{
			get
			{
				string text;
				if (this._isRemote)
				{
					text = HttpUtility.HtmlEncode(SR.GetString("Trace_Error_LocalOnly_Details_Desc"));
				}
				else
				{
					text = HttpUtility.HtmlEncode(SR.GetString("Trace_Error_Enabled_Details_Desc"));
				}
				this.AdaptiveMiscContent.Add(text);
				return text;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x0009125C File Offset: 0x0009025C
		protected override string ColoredSquareContent
		{
			get
			{
				string text;
				if (this._isRemote)
				{
					text = HttpUtility.HtmlEncode(SR.GetString("Trace_Error_LocalOnly_Details_Sample"));
				}
				else
				{
					text = HttpUtility.HtmlEncode(SR.GetString("Trace_Error_Enabled_Details_Sample"));
				}
				return base.WrapWithLeftToRightTextFormatIfNeeded(text);
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x0009129A File Offset: 0x0009029A
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x0600210D RID: 8461 RVA: 0x0009129D File Offset: 0x0009029D
		internal override bool CanBeShownToAllUsers
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04001AED RID: 6893
		private bool _isRemote;
	}
}

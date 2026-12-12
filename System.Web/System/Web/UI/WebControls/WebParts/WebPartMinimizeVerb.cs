using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A7 RID: 1447
	internal sealed class WebPartMinimizeVerb : WebPartActionVerb
	{
		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x0600494B RID: 18763 RVA: 0x000F3B71 File Offset: 0x000F1D71
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartMinimizeVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001584 RID: 5508
		// (get) Token: 0x0600494C RID: 18764 RVA: 0x000F3B91 File Offset: 0x000F1D91
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartMinimizeVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x17001585 RID: 5509
		// (get) Token: 0x0600494D RID: 18765 RVA: 0x000F3BB4 File Offset: 0x000F1DB4
		// (set) Token: 0x0600494E RID: 18766 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartMinimizeVerb_Description")]
		public override string Description
		{
			get
			{
				object obj = base.ViewState["Description"];
				if (obj != null)
				{
					return (string)obj;
				}
				return this.DefaultDescription;
			}
			set
			{
				base.ViewState["Description"] = value;
			}
		}

		// Token: 0x17001586 RID: 5510
		// (get) Token: 0x0600494F RID: 18767 RVA: 0x000F3BE4 File Offset: 0x000F1DE4
		// (set) Token: 0x06004950 RID: 18768 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartMinimizeVerb_Text")]
		public override string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return this.DefaultText;
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}

		// Token: 0x04002796 RID: 10134
		private string _defaultDescription;

		// Token: 0x04002797 RID: 10135
		private string _defaultText;
	}
}

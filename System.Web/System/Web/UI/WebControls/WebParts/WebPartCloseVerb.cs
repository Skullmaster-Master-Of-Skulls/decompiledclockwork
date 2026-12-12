using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000581 RID: 1409
	internal sealed class WebPartCloseVerb : WebPartActionVerb
	{
		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x0600476C RID: 18284 RVA: 0x000EB811 File Offset: 0x000E9A11
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartCloseVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x0600476D RID: 18285 RVA: 0x000EB831 File Offset: 0x000E9A31
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartCloseVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x0600476E RID: 18286 RVA: 0x000EB854 File Offset: 0x000E9A54
		// (set) Token: 0x0600476F RID: 18287 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartCloseVerb_Description")]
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

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06004770 RID: 18288 RVA: 0x000EB884 File Offset: 0x000E9A84
		// (set) Token: 0x06004771 RID: 18289 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartCloseVerb_Text")]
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

		// Token: 0x040026F5 RID: 9973
		private string _defaultDescription;

		// Token: 0x040026F6 RID: 9974
		private string _defaultText;
	}
}

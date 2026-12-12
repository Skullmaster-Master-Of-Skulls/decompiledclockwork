using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005A2 RID: 1442
	internal sealed class WebPartHelpVerb : WebPartActionVerb
	{
		// Token: 0x17001562 RID: 5474
		// (get) Token: 0x06004847 RID: 18503 RVA: 0x000ECE9E File Offset: 0x000EB09E
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartHelpVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001563 RID: 5475
		// (get) Token: 0x06004848 RID: 18504 RVA: 0x000ECEBE File Offset: 0x000EB0BE
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartHelpVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x17001564 RID: 5476
		// (get) Token: 0x06004849 RID: 18505 RVA: 0x000ECEE0 File Offset: 0x000EB0E0
		// (set) Token: 0x0600484A RID: 18506 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartHelpVerb_Description")]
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

		// Token: 0x17001565 RID: 5477
		// (get) Token: 0x0600484B RID: 18507 RVA: 0x000ECF10 File Offset: 0x000EB110
		// (set) Token: 0x0600484C RID: 18508 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartHelpVerb_Text")]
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

		// Token: 0x0400272B RID: 10027
		private string _defaultDescription;

		// Token: 0x0400272C RID: 10028
		private string _defaultText;
	}
}

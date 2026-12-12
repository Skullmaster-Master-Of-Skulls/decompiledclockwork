using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200059B RID: 1435
	internal sealed class WebPartEditVerb : WebPartActionVerb
	{
		// Token: 0x17001557 RID: 5463
		// (get) Token: 0x0600482E RID: 18478 RVA: 0x000ECCDE File Offset: 0x000EAEDE
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartEditVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001558 RID: 5464
		// (get) Token: 0x0600482F RID: 18479 RVA: 0x000ECCFE File Offset: 0x000EAEFE
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartEditVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x17001559 RID: 5465
		// (get) Token: 0x06004830 RID: 18480 RVA: 0x000ECD20 File Offset: 0x000EAF20
		// (set) Token: 0x06004831 RID: 18481 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartEditVerb_Description")]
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

		// Token: 0x1700155A RID: 5466
		// (get) Token: 0x06004832 RID: 18482 RVA: 0x000ECD50 File Offset: 0x000EAF50
		// (set) Token: 0x06004833 RID: 18483 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartEditVerb_Text")]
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

		// Token: 0x0400271E RID: 10014
		private string _defaultDescription;

		// Token: 0x0400271F RID: 10015
		private string _defaultText;
	}
}

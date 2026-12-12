using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058E RID: 1422
	internal sealed class WebPartConnectVerb : WebPartActionVerb
	{
		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x060047DC RID: 18396 RVA: 0x000EC564 File Offset: 0x000EA764
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartConnectVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x060047DD RID: 18397 RVA: 0x000EC584 File Offset: 0x000EA784
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartConnectVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x060047DE RID: 18398 RVA: 0x000EC5A4 File Offset: 0x000EA7A4
		// (set) Token: 0x060047DF RID: 18399 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartConnectVerb_Description")]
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

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x060047E0 RID: 18400 RVA: 0x000EC5D4 File Offset: 0x000EA7D4
		// (set) Token: 0x060047E1 RID: 18401 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartConnectVerb_Text")]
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

		// Token: 0x0400270F RID: 9999
		private string _defaultDescription;

		// Token: 0x04002710 RID: 10000
		private string _defaultText;
	}
}

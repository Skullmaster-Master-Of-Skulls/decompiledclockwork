using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200058F RID: 1423
	internal sealed class WebPartDeleteVerb : WebPartActionVerb
	{
		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x060047E3 RID: 18403 RVA: 0x000EC602 File Offset: 0x000EA802
		private string DefaultDescription
		{
			get
			{
				if (this._defaultDescription == null)
				{
					this._defaultDescription = SR.GetString("WebPartDeleteVerb_Description");
				}
				return this._defaultDescription;
			}
		}

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x060047E4 RID: 18404 RVA: 0x000EC622 File Offset: 0x000EA822
		private string DefaultText
		{
			get
			{
				if (this._defaultText == null)
				{
					this._defaultText = SR.GetString("WebPartDeleteVerb_Text");
				}
				return this._defaultText;
			}
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x060047E5 RID: 18405 RVA: 0x000EC644 File Offset: 0x000EA844
		// (set) Token: 0x060047E6 RID: 18406 RVA: 0x000EA50A File Offset: 0x000E870A
		[WebSysDefaultValue("WebPartDeleteVerb_Description")]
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

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x060047E7 RID: 18407 RVA: 0x000EC674 File Offset: 0x000EA874
		// (set) Token: 0x060047E8 RID: 18408 RVA: 0x000EA552 File Offset: 0x000E8752
		[WebSysDefaultValue("WebPartDeleteVerb_Text")]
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

		// Token: 0x04002711 RID: 10001
		private string _defaultDescription;

		// Token: 0x04002712 RID: 10002
		private string _defaultText;
	}
}

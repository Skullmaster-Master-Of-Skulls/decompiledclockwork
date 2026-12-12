using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200071C RID: 1820
	internal sealed class WebPartDeleteVerb : WebPartActionVerb
	{
		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06005860 RID: 22624 RVA: 0x0016380D File Offset: 0x0016280D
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

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06005861 RID: 22625 RVA: 0x0016382D File Offset: 0x0016282D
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

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06005862 RID: 22626 RVA: 0x00163850 File Offset: 0x00162850
		// (set) Token: 0x06005863 RID: 22627 RVA: 0x0016387E File Offset: 0x0016287E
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

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06005864 RID: 22628 RVA: 0x00163894 File Offset: 0x00162894
		// (set) Token: 0x06005865 RID: 22629 RVA: 0x001638C2 File Offset: 0x001628C2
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

		// Token: 0x04002FDF RID: 12255
		private string _defaultDescription;

		// Token: 0x04002FE0 RID: 12256
		private string _defaultText;
	}
}

using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005BC RID: 1468
	[SupportsEventValidation]
	internal sealed class ZoneLinkButton : LinkButton
	{
		// Token: 0x06004A8E RID: 19086 RVA: 0x000F7B54 File Offset: 0x000F5D54
		public ZoneLinkButton(WebZone owner, string eventArgument)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._eventArgument = eventArgument;
		}

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06004A8F RID: 19087 RVA: 0x000F7B78 File Offset: 0x000F5D78
		// (set) Token: 0x06004A90 RID: 19088 RVA: 0x000F7B8E File Offset: 0x000F5D8E
		public string ImageUrl
		{
			get
			{
				if (this._imageUrl == null)
				{
					return string.Empty;
				}
				return this._imageUrl;
			}
			set
			{
				this._imageUrl = value;
			}
		}

		// Token: 0x06004A91 RID: 19089 RVA: 0x000F7B98 File Offset: 0x000F5D98
		protected override PostBackOptions GetPostBackOptions()
		{
			if (!string.IsNullOrEmpty(this._eventArgument) && this._owner.Page != null)
			{
				return new PostBackOptions(this._owner, this._eventArgument)
				{
					RequiresJavaScriptProtocol = true
				};
			}
			return base.GetPostBackOptions();
		}

		// Token: 0x06004A92 RID: 19090 RVA: 0x000F7BE0 File Offset: 0x000F5DE0
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			string imageUrl = this.ImageUrl;
			if (!string.IsNullOrEmpty(imageUrl))
			{
				Image image = new Image();
				image.ImageUrl = base.ResolveClientUrl(imageUrl);
				string toolTip = this.ToolTip;
				if (!string.IsNullOrEmpty(toolTip))
				{
					image.ToolTip = toolTip;
				}
				string text = this.Text;
				if (!string.IsNullOrEmpty(text))
				{
					image.AlternateText = text;
				}
				image.Page = this.Page;
				image.RenderControl(writer);
				return;
			}
			base.RenderContents(writer);
		}

		// Token: 0x04002814 RID: 10260
		private WebZone _owner;

		// Token: 0x04002815 RID: 10261
		private string _eventArgument;

		// Token: 0x04002816 RID: 10262
		private string _imageUrl;
	}
}

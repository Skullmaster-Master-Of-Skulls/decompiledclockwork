using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="link" /> element on the server.</summary>
	// Token: 0x02000356 RID: 854
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlLink : HtmlControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlLink" /> class.</summary>
		// Token: 0x0600274C RID: 10060 RVA: 0x0007FBDD File Offset: 0x0007DDDD
		public HtmlLink()
			: base("link")
		{
		}

		/// <summary>Gets or sets the URL target of the link specified in the <see cref="T:System.Web.UI.HtmlControls.HtmlLink" /> control. </summary>
		/// <returns>The URL target of the link.</returns>
		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x0007FBEC File Offset: 0x0007DDEC
		// (set) Token: 0x0600274E RID: 10062 RVA: 0x0007DB9C File Offset: 0x0007BD9C
		[WebCategory("Action")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public virtual string Href
		{
			get
			{
				string text = base.Attributes["href"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["href"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlLink" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x0600274F RID: 10063 RVA: 0x0007FC14 File Offset: 0x0007DE14
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.Href))
			{
				base.Attributes["href"] = base.ResolveClientUrl(this.Href);
			}
			base.RenderAttributes(writer);
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlLink" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object. </summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x06002750 RID: 10064 RVA: 0x0007FC46 File Offset: 0x0007DE46
		protected internal override void Render(HtmlTextWriter writer)
		{
			writer.WriteBeginTag(this.TagName);
			this.RenderAttributes(writer);
			writer.Write(" />");
		}
	}
}

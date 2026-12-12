using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Provides programmatic access to the document's <see langword="&lt;html&gt;" /> element on the server, which represents the document's root.</summary>
	// Token: 0x02000338 RID: 824
	public class HtmlElement : HtmlContainerControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlElement" /> class.</summary>
		// Token: 0x0600262C RID: 9772 RVA: 0x0007DB00 File Offset: 0x0007BD00
		public HtmlElement()
			: base("html")
		{
		}

		/// <summary>Gets or sets the <see langword="manifest" /> attribute.</summary>
		/// <returns>The <see langword="manifest" /> attribute..</returns>
		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x0007DB10 File Offset: 0x0007BD10
		// (set) Token: 0x0600262E RID: 9774 RVA: 0x0007DB38 File Offset: 0x0007BD38
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Manifest
		{
			get
			{
				string text = base.Attributes["manifest"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["manifest"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlElement" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance that receives the rendered content.</param>
		// Token: 0x0600262F RID: 9775 RVA: 0x0007DB50 File Offset: 0x0007BD50
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "manifest");
			base.RenderAttributes(writer);
		}
	}
}

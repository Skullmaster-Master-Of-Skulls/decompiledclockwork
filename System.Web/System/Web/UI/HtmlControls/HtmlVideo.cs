using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Provides programmatic access to the HTML <see langword="&lt;video&gt;" /> element on the server.</summary>
	// Token: 0x0200033E RID: 830
	public class HtmlVideo : HtmlContainerControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlVideo" /> class.</summary>
		// Token: 0x06002644 RID: 9796 RVA: 0x0007DD00 File Offset: 0x0007BF00
		public HtmlVideo()
			: base("video")
		{
		}

		/// <summary>Gets or sets the <see langword="poster" /> attribute.</summary>
		/// <returns>The <see langword="poster" /> attribute.</returns>
		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06002645 RID: 9797 RVA: 0x0007DD10 File Offset: 0x0007BF10
		// (set) Token: 0x06002646 RID: 9798 RVA: 0x0007DD38 File Offset: 0x0007BF38
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Poster
		{
			get
			{
				string text = base.Attributes["poster"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["poster"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the <see langword="src" /> attribute.</summary>
		/// <returns>The <see langword="src" /> attribute.</returns>
		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06002647 RID: 9799 RVA: 0x0007DD50 File Offset: 0x0007BF50
		// (set) Token: 0x06002648 RID: 9800 RVA: 0x0007DC0C File Offset: 0x0007BE0C
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Src
		{
			get
			{
				string text = base.Attributes["src"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["src"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlVideo" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance that receives the rendered content.</param>
		// Token: 0x06002649 RID: 9801 RVA: 0x0007DD78 File Offset: 0x0007BF78
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.PreProcessRelativeReferenceAttribute(writer, "poster");
			base.RenderAttributes(writer);
		}
	}
}

using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Provides programmatic access to the HTML <see langword="&lt;track&gt;" /> element.</summary>
	// Token: 0x0200033D RID: 829
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlTrack : HtmlControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTrack" /> class.</summary>
		// Token: 0x06002640 RID: 9792 RVA: 0x0007DCC8 File Offset: 0x0007BEC8
		public HtmlTrack()
			: base("track")
		{
		}

		/// <summary>Gets or sets the <see langword="src" /> attribute.</summary>
		/// <returns>The <see langword="src" /> attribute.</returns>
		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06002641 RID: 9793 RVA: 0x0007DCD8 File Offset: 0x0007BED8
		// (set) Token: 0x06002642 RID: 9794 RVA: 0x0007DC0C File Offset: 0x0007BE0C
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

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlTrack" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance that receives the rendered content.</param>
		// Token: 0x06002643 RID: 9795 RVA: 0x0007DCA8 File Offset: 0x0007BEA8
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}

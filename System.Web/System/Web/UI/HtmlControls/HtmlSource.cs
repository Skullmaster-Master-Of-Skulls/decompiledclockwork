using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Provides programmatic access to the HTML <see langword="&lt;source&gt;" /> element on the server.</summary>
	// Token: 0x0200033C RID: 828
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlSource : HtmlControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlSource" /> class.</summary>
		// Token: 0x0600263C RID: 9788 RVA: 0x0007DC70 File Offset: 0x0007BE70
		public HtmlSource()
			: base("source")
		{
		}

		/// <summary>Gets or sets the <see langword="src" /> attribute.</summary>
		/// <returns>The <see langword="src" /> attribute.</returns>
		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x0600263D RID: 9789 RVA: 0x0007DC80 File Offset: 0x0007BE80
		// (set) Token: 0x0600263E RID: 9790 RVA: 0x0007DC0C File Offset: 0x0007BE0C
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

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlSource" /> control's attributes into the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance that receives the rendered content.</param>
		// Token: 0x0600263F RID: 9791 RVA: 0x0007DCA8 File Offset: 0x0007BEA8
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}

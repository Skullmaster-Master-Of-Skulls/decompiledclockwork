using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Provides programmatic access to the HTML <see langword="embed" /> element on the server.</summary>
	// Token: 0x0200033A RID: 826
	public class HtmlEmbed : HtmlContainerControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlEmbed" /> class.</summary>
		// Token: 0x06002634 RID: 9780 RVA: 0x0007DBD4 File Offset: 0x0007BDD4
		public HtmlEmbed()
			: base("embed")
		{
		}

		/// <summary>Gets or sets the <see langword="src" /> attribute.</summary>
		/// <returns>The <see langword="src" /> attribute.</returns>
		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x0007DBE4 File Offset: 0x0007BDE4
		// (set) Token: 0x06002636 RID: 9782 RVA: 0x0007DC0C File Offset: 0x0007BE0C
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

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlEmbed" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance that receives the rendered content.</param>
		// Token: 0x06002637 RID: 9783 RVA: 0x0007DC24 File Offset: 0x0007BE24
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
		}
	}
}

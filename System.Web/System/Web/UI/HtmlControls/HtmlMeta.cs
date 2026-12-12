using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;meta&gt;" /> tag on the server. </summary>
	// Token: 0x02000357 RID: 855
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlMeta : HtmlControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlMeta" /> class. </summary>
		// Token: 0x06002751 RID: 10065 RVA: 0x0007FC66 File Offset: 0x0007DE66
		public HtmlMeta()
			: base("meta")
		{
		}

		/// <summary>Gets or sets the metadata property value defined by the <see cref="T:System.Web.UI.HtmlControls.HtmlMeta" /> control.</summary>
		/// <returns>The metadata property value. </returns>
		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x0007FC74 File Offset: 0x0007DE74
		// (set) Token: 0x06002753 RID: 10067 RVA: 0x0007FC9C File Offset: 0x0007DE9C
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Content
		{
			get
			{
				string text = base.Attributes["content"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["content"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets an <see cref="T:System.Web.UI.HtmlControls.HtmlMeta" /> control property that is included in the HTTP response header.</summary>
		/// <returns>The name of the HTTP response header item. </returns>
		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x0007FCB4 File Offset: 0x0007DEB4
		// (set) Token: 0x06002755 RID: 10069 RVA: 0x0007FCDC File Offset: 0x0007DEDC
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string HttpEquiv
		{
			get
			{
				string text = base.Attributes["http-equiv"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["http-equiv"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the metadata property name defined by the <see cref="T:System.Web.UI.HtmlControls.HtmlMeta" /> control. </summary>
		/// <returns>The property name. </returns>
		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x0007FCF4 File Offset: 0x0007DEF4
		// (set) Token: 0x06002757 RID: 10071 RVA: 0x0007DF68 File Offset: 0x0007C168
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Name
		{
			get
			{
				string text = base.Attributes["name"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["name"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets a <see langword="scheme" /> attribute used to interpret the metadata property value defined by the <see cref="T:System.Web.UI.HtmlControls.HtmlMeta" /> control.</summary>
		/// <returns>The <see langword="scheme" /> attribute. </returns>
		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002758 RID: 10072 RVA: 0x0007FD1C File Offset: 0x0007DF1C
		// (set) Token: 0x06002759 RID: 10073 RVA: 0x0007FD44 File Offset: 0x0007DF44
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Scheme
		{
			get
			{
				string text = base.Attributes["scheme"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["scheme"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlMeta" /> control to the client's browser using the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> used to render the <see cref="T:System.Web.UI.HtmlControls.HtmlMeta" /> control's content on the client's browser.</param>
		// Token: 0x0600275A RID: 10074 RVA: 0x0007FD5C File Offset: 0x0007DF5C
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (base.EnableLegacyRendering)
			{
				base.Render(writer);
				return;
			}
			writer.WriteBeginTag(this.TagName);
			this.RenderAttributes(writer);
			writer.Write(" />");
		}
	}
}

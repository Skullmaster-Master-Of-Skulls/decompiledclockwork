using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;title&gt;" /> element on the server.</summary>
	// Token: 0x02000360 RID: 864
	public class HtmlTitle : HtmlControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTitle" /> class.</summary>
		// Token: 0x06002808 RID: 10248 RVA: 0x000815B8 File Offset: 0x0007F7B8
		public HtmlTitle()
			: base("title")
		{
		}

		/// <summary>Gets or sets the text of the HTML <see langword="&lt;title&gt;" /> element.</summary>
		/// <returns>The text of the HTML <see langword="&lt;title&gt;" /> element. The default value is an empty string ("").</returns>
		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06002809 RID: 10249 RVA: 0x000815C5 File Offset: 0x0007F7C5
		// (set) Token: 0x0600280A RID: 10250 RVA: 0x000815DB File Offset: 0x0007F7DB
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual string Text
		{
			get
			{
				if (this._text == null)
				{
					return string.Empty;
				}
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		/// <summary>Notifies the <see cref="T:System.Web.UI.HtmlControls.HtmlTitle" /> control that an XML or HTML element was parsed and adds that element to the <see cref="T:System.Web.UI.ControlCollection" /> collection of the control.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element.</param>
		// Token: 0x0600280B RID: 10251 RVA: 0x000815E4 File Offset: 0x0007F7E4
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl)
			{
				this._text = ((LiteralControl)obj).Text;
				return;
			}
			base.AddParsedSubObject(obj);
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.ControlCollection" /> collection for the <see cref="T:System.Web.UI.HtmlControls.HtmlTitle" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> object to contain the current server control's child server controls.</returns>
		// Token: 0x0600280C RID: 10252 RVA: 0x00059CB4 File Offset: 0x00057EB4
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this);
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlTitle" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		// Token: 0x0600280D RID: 10253 RVA: 0x00081607 File Offset: 0x0007F807
		protected internal override void Render(HtmlTextWriter writer)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Title);
			if (this.HasControls() || base.HasRenderDelegate())
			{
				this.RenderChildren(writer);
			}
			else if (this._text != null)
			{
				writer.Write(this._text);
			}
			writer.RenderEndTag();
		}

		// Token: 0x04001DDD RID: 7645
		private string _text;
	}
}

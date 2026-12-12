using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x020004B2 RID: 1202
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HtmlTitle : HtmlControl
	{
		// Token: 0x06003855 RID: 14421 RVA: 0x000F01B0 File Offset: 0x000EF1B0
		public HtmlTitle()
			: base("title")
		{
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06003856 RID: 14422 RVA: 0x000F01BD File Offset: 0x000EF1BD
		// (set) Token: 0x06003857 RID: 14423 RVA: 0x000F01D3 File Offset: 0x000EF1D3
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[WebCategory("Appearance")]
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

		// Token: 0x06003858 RID: 14424 RVA: 0x000F01DC File Offset: 0x000EF1DC
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl)
			{
				this._text = ((LiteralControl)obj).Text;
				return;
			}
			base.AddParsedSubObject(obj);
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x000F01FF File Offset: 0x000EF1FF
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this);
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x000F0207 File Offset: 0x000EF207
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

		// Token: 0x040025DD RID: 9693
		private string _text;
	}
}

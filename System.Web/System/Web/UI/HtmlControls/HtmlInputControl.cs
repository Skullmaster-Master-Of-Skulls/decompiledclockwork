using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Serves as the abstract base class that defines the methods, properties, and events common to all HTML input controls, such as the <see langword="&lt;input type=text&gt;" />, <see langword="&lt;input type=submit&gt;" />, and <see langword="&lt;input type= file&gt;" /> elements.</summary>
	// Token: 0x0200034D RID: 845
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public abstract class HtmlInputControl : HtmlControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputControl" /> class.</summary>
		/// <param name="type">The type of input control. </param>
		// Token: 0x060026DE RID: 9950 RVA: 0x0007EFF6 File Offset: 0x0007D1F6
		protected HtmlInputControl(string type)
			: base("input")
		{
			this._type = type;
			base.Attributes["type"] = type;
		}

		/// <summary>Gets or sets the unique identifier name for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputControl" /> control.</summary>
		/// <returns>A string that represents the value of the <see cref="P:System.Web.UI.Control.UniqueID" /> property.</returns>
		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x0007F01B File Offset: 0x0007D21B
		// (set) Token: 0x060026E0 RID: 9952 RVA: 0x00006164 File Offset: 0x00004364
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Name
		{
			get
			{
				return this.UniqueID;
			}
			set
			{
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x0007F023 File Offset: 0x0007D223
		internal virtual string RenderedNameAttribute
		{
			get
			{
				return this.Name;
			}
		}

		/// <summary>Gets or sets the value associated with the <see cref="T:System.Web.UI.HtmlControls.HtmlInputControl" /> control.</summary>
		/// <returns>The value associated with the <see cref="T:System.Web.UI.HtmlControls.HtmlInputControl" />.</returns>
		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060026E2 RID: 9954 RVA: 0x0007F02C File Offset: 0x0007D22C
		// (set) Token: 0x060026E3 RID: 9955 RVA: 0x0007F054 File Offset: 0x0007D254
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Value
		{
			get
			{
				string text = base.Attributes["value"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["value"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets the type of an <see cref="T:System.Web.UI.HtmlControls.HtmlInputControl" />.</summary>
		/// <returns>A string that contains the type of an <see cref="T:System.Web.UI.HtmlControls.HtmlInputControl" />.</returns>
		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x0007F06C File Offset: 0x0007D26C
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Type
		{
			get
			{
				string text = base.Attributes["type"];
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				if (this._type == null)
				{
					return string.Empty;
				}
				return this._type;
			}
		}

		/// <summary>Renders the attributes of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputControl" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render to the client.</param>
		// Token: 0x060026E5 RID: 9957 RVA: 0x0007F0A8 File Offset: 0x0007D2A8
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			writer.WriteAttribute("name", this.RenderedNameAttribute);
			base.Attributes.Remove("name");
			bool flag = false;
			string type = this.Type;
			if (!string.IsNullOrEmpty(type))
			{
				writer.WriteAttribute("type", type);
				base.Attributes.Remove("type");
				flag = true;
			}
			base.RenderAttributes(writer);
			if (flag && base.DesignMode)
			{
				base.Attributes.Add("type", type);
			}
			writer.Write(" /");
		}

		// Token: 0x04001DC4 RID: 7620
		private string _type;
	}
}

using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a label control, which displays text on a Web page.</summary>
	// Token: 0x0200044C RID: 1100
	[ControlBuilder(typeof(LabelControlBuilder))]
	[ControlValueProperty("Text")]
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Text")]
	[ParseChildren(false)]
	[Designer("System.Web.UI.Design.WebControls.LabelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxData("<{0}:Label runat=\"server\" Text=\"Label\"></{0}:Label>")]
	public class Label : WebControl, ITextControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.Label" /> class.</summary>
		// Token: 0x0600351E RID: 13598 RVA: 0x00085287 File Offset: 0x00083487
		public Label()
		{
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x000AC2E4 File Offset: 0x000AA4E4
		internal Label(HtmlTextWriterTag tag)
			: base(tag)
		{
		}

		/// <summary>Gets or sets the identifier for a server control that the <see cref="T:System.Web.UI.WebControls.Label" /> control is associated with.</summary>
		/// <returns>A string value corresponding to the <see cref="P:System.Web.UI.Control.ID" /> for a server control contained in the Web form. The default is an empty string (""), indicating that the <see cref="T:System.Web.UI.WebControls.Label" /> control is not associated with another server control.</returns>
		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06003520 RID: 13600 RVA: 0x000AC2F0 File Offset: 0x000AA4F0
		// (set) Token: 0x06003521 RID: 13601 RVA: 0x000AC31D File Offset: 0x000AA51D
		[DefaultValue("")]
		[IDReferenceProperty]
		[TypeConverter(typeof(AssociatedControlConverter))]
		[WebCategory("Accessibility")]
		[WebSysDescription("Label_AssociatedControlID")]
		[Themeable(false)]
		public virtual string AssociatedControlID
		{
			get
			{
				string text = (string)this.ViewState["AssociatedControlID"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AssociatedControlID"] = value;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06003522 RID: 13602 RVA: 0x000AC330 File Offset: 0x000AA530
		// (set) Token: 0x06003523 RID: 13603 RVA: 0x000AC359 File Offset: 0x000AA559
		internal bool AssociatedControlInControlTree
		{
			get
			{
				object obj = this.ViewState["AssociatedControlNotInControlTree"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AssociatedControlNotInControlTree"] = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06003524 RID: 13604 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06003525 RID: 13605 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool RequiresLegacyRendering
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the HTML tag that is used to render the <see cref="T:System.Web.UI.WebControls.Label" /> control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value used to render the <see cref="T:System.Web.UI.WebControls.Label" />.</returns>
		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06003526 RID: 13606 RVA: 0x000AC371 File Offset: 0x000AA571
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				if (this.AssociatedControlID.Length != 0)
				{
					return HtmlTextWriterTag.Label;
				}
				return base.TagKey;
			}
		}

		/// <summary>Gets or sets the text content of the <see cref="T:System.Web.UI.WebControls.Label" /> control.</summary>
		/// <returns>The text content of the control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06003527 RID: 13607 RVA: 0x000AC38C File Offset: 0x000AA58C
		// (set) Token: 0x06003528 RID: 13608 RVA: 0x000A9B35 File Offset: 0x000A7D35
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Label_Text")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (this.HasControls())
				{
					this.Controls.Clear();
				}
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>Adds the HTML attributes and styles of a <see cref="T:System.Web.UI.WebControls.Label" /> control to render to the specified output stream. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		/// <exception cref="T:System.Web.HttpException">The control specified in the <see cref="P:System.Web.UI.WebControls.Label.AssociatedControlID" /> property cannot be found.</exception>
		// Token: 0x06003529 RID: 13609 RVA: 0x000AC3BC File Offset: 0x000AA5BC
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			string associatedControlID = this.AssociatedControlID;
			if (associatedControlID.Length != 0)
			{
				if (this.AssociatedControlInControlTree)
				{
					Control control = this.FindControl(associatedControlID);
					if (control == null)
					{
						if (!base.DesignMode)
						{
							throw new HttpException(SR.GetString("LabelForNotFound", new object[] { associatedControlID, this.ID }));
						}
					}
					else
					{
						writer.AddAttribute(HtmlTextWriterAttribute.For, control.ClientID);
					}
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.For, associatedControlID);
				}
			}
			base.AddAttributesToRender(writer);
		}

		/// <summary>Notifies the control that an element was parsed and adds the element to the <see cref="T:System.Web.UI.WebControls.Label" /> control.</summary>
		/// <param name="obj">An object that represents the parsed element.</param>
		// Token: 0x0600352A RID: 13610 RVA: 0x000AC438 File Offset: 0x000AA638
		protected override void AddParsedSubObject(object obj)
		{
			if (this.HasControls())
			{
				base.AddParsedSubObject(obj);
				return;
			}
			if (obj is LiteralControl)
			{
				if (this._textSetByAddParsedSubObject)
				{
					this.Text += ((LiteralControl)obj).Text;
				}
				else
				{
					this.Text = ((LiteralControl)obj).Text;
				}
				this._textSetByAddParsedSubObject = true;
				return;
			}
			string text = this.Text;
			if (text.Length != 0)
			{
				this.Text = string.Empty;
				base.AddParsedSubObject(new LiteralControl(text));
			}
			base.AddParsedSubObject(obj);
		}

		/// <summary>Loads the previously saved state for the control. </summary>
		/// <param name="savedState">An object that contains the saved view state values for the control. </param>
		// Token: 0x0600352B RID: 13611 RVA: 0x000AC4CC File Offset: 0x000AA6CC
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				base.LoadViewState(savedState);
				string text = (string)this.ViewState["Text"];
				if (text != null && this.HasControls())
				{
					this.Controls.Clear();
				}
			}
		}

		/// <summary>Renders the contents of the <see cref="T:System.Web.UI.WebControls.Label" /> into the specified writer.</summary>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		// Token: 0x0600352C RID: 13612 RVA: 0x000AC50F File Offset: 0x000AA70F
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (base.HasRenderingData())
			{
				base.RenderContents(writer);
				return;
			}
			writer.Write(this.Text);
		}

		// Token: 0x040021B5 RID: 8629
		private bool _textSetByAddParsedSubObject;
	}
}

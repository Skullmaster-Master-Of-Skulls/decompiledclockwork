using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Reserves a location on the Web page to display static text.</summary>
	// Token: 0x0200045A RID: 1114
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Text")]
	[Designer("System.Web.UI.Design.WebControls.LiteralDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ControlBuilder(typeof(LiteralControlBuilder))]
	public class Literal : Control, ITextControl
	{
		/// <summary>Gets or sets an enumeration value that specifies how the content in the <see cref="T:System.Web.UI.WebControls.Literal" /> control is rendered.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.LiteralMode" /> enumeration values. The default is <see langword="Transform" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified type is not one of the <see cref="T:System.Web.UI.WebControls.LiteralMode" /> enumeration values. </exception>
		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x060035F2 RID: 13810 RVA: 0x000AE75C File Offset: 0x000AC95C
		// (set) Token: 0x060035F3 RID: 13811 RVA: 0x000AE785 File Offset: 0x000AC985
		[DefaultValue(LiteralMode.Transform)]
		[WebCategory("Behavior")]
		[WebSysDescription("Literal_Mode")]
		public LiteralMode Mode
		{
			get
			{
				object obj = this.ViewState["Mode"];
				if (obj != null)
				{
					return (LiteralMode)obj;
				}
				return LiteralMode.Transform;
			}
			set
			{
				if (value < LiteralMode.Transform || value > LiteralMode.Encode)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Mode"] = value;
			}
		}

		/// <summary>Gets or sets the caption displayed in the <see cref="T:System.Web.UI.WebControls.Literal" /> control.</summary>
		/// <returns>The caption displayed in the <see cref="T:System.Web.UI.WebControls.Literal" /> control.</returns>
		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x060035F4 RID: 13812 RVA: 0x000AE7B0 File Offset: 0x000AC9B0
		// (set) Token: 0x060035F5 RID: 13813 RVA: 0x00087B09 File Offset: 0x00085D09
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Literal_Text")]
		public string Text
		{
			get
			{
				string text = (string)this.ViewState["Text"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>Notifies the <see cref="T:System.Web.UI.WebControls.Literal" /> control that an XML or HTML element was parsed and adds that element to the <see cref="T:System.Web.UI.ControlCollection" /> of the control.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element.</param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="obj" /> is not of type <see cref="T:System.Web.UI.LiteralControl" />.</exception>
		// Token: 0x060035F6 RID: 13814 RVA: 0x000AE7E0 File Offset: 0x000AC9E0
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl)
			{
				this.Text = ((LiteralControl)obj).Text;
				return;
			}
			throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
			{
				"Literal",
				obj.GetType().Name.ToString(CultureInfo.InvariantCulture)
			}));
		}

		/// <summary>Creates an <see cref="T:System.Web.UI.EmptyControlCollection" /> object for the current instance of the <see cref="T:System.Web.UI.WebControls.Literal" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> object to contain the current server control's child server controls.</returns>
		// Token: 0x060035F7 RID: 13815 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		/// <summary>Set input focus to a control; the <see cref="M:System.Web.UI.WebControls.Literal.Focus" /> base control method is not supported on a <see cref="T:System.Web.UI.WebControls.Literal" /> control.</summary>
		/// <exception cref="T:System.NotSupportedException">The <see cref="M:System.Web.UI.WebControls.Literal.Focus" /> was called on a <see cref="T:System.Web.UI.WebControls.Literal" />.</exception>
		// Token: 0x060035F8 RID: 13816 RVA: 0x00060E49 File Offset: 0x0005F049
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[] { base.GetType().Name }));
		}

		/// <summary>Sends server control content to a provided <see cref="T:System.Web.UI.HtmlTextWriter" /> object, which writes the content to be rendered on the client.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object that receives the server control content.</param>
		// Token: 0x060035F9 RID: 13817 RVA: 0x000AE83C File Offset: 0x000ACA3C
		protected internal override void Render(HtmlTextWriter writer)
		{
			string text = this.Text;
			if (text.Length != 0)
			{
				if (this.Mode != LiteralMode.Encode)
				{
					writer.Write(text);
					return;
				}
				HttpUtility.HtmlEncode(text, writer);
			}
		}
	}
}

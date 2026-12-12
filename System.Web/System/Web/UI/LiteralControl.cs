using System;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Represents HTML elements, text, and any other strings in an ASP.NET page that do not require processing on the server.</summary>
	// Token: 0x020002BF RID: 703
	[ToolboxItem(false)]
	public class LiteralControl : Control, ITextControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.LiteralControl" /> class that contains a literal string to be rendered on the requested ASP.NET page.</summary>
		// Token: 0x06001FD7 RID: 8151 RVA: 0x00065484 File Offset: 0x00063684
		public LiteralControl()
		{
			base.PreventAutoID();
			base.SetEnableViewStateInternal(false);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.LiteralControl" /> class with the specified text.</summary>
		/// <param name="text">The text to be rendered on the requested Web page. </param>
		// Token: 0x06001FD8 RID: 8152 RVA: 0x00065499 File Offset: 0x00063699
		public LiteralControl(string text)
			: this()
		{
			this._text = ((text != null) ? text : string.Empty);
		}

		/// <summary>Gets or sets the text content of the <see cref="T:System.Web.UI.LiteralControl" /> object.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the text content of the literal control. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x000654B2 File Offset: 0x000636B2
		// (set) Token: 0x06001FDA RID: 8154 RVA: 0x000654BA File Offset: 0x000636BA
		public virtual string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = ((value != null) ? value : string.Empty);
			}
		}

		/// <summary>Creates an <see cref="T:System.Web.UI.EmptyControlCollection" /> object for the current instance of the <see cref="T:System.Web.UI.LiteralControl" /> class.</summary>
		/// <returns>The <see cref="T:System.Web.UI.EmptyControlCollection" /> for the current control.</returns>
		// Token: 0x06001FDB RID: 8155 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		/// <summary>Writes the content of the <see cref="T:System.Web.UI.LiteralControl" /> object to the ASP.NET page.</summary>
		/// <param name="output">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that renders the content of the <see cref="T:System.Web.UI.LiteralControl" /> to the requesting client. </param>
		// Token: 0x06001FDC RID: 8156 RVA: 0x000654CD File Offset: 0x000636CD
		protected internal override void Render(HtmlTextWriter output)
		{
			output.Write(this._text);
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000654DB File Offset: 0x000636DB
		internal override void InitRecursive(Control namingContainer)
		{
			this.ResolveAdapter();
			if (base.AdapterInternal != null)
			{
				base.AdapterInternal.OnInit(EventArgs.Empty);
				return;
			}
			this.OnInit(EventArgs.Empty);
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x00065508 File Offset: 0x00063708
		internal override void LoadRecursive()
		{
			if (base.AdapterInternal != null)
			{
				base.AdapterInternal.OnLoad(EventArgs.Empty);
				return;
			}
			this.OnLoad(EventArgs.Empty);
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x0006552E File Offset: 0x0006372E
		internal override void PreRenderRecursiveInternal()
		{
			if (base.AdapterInternal != null)
			{
				base.AdapterInternal.OnPreRender(EventArgs.Empty);
				return;
			}
			this.OnPreRender(EventArgs.Empty);
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x00065554 File Offset: 0x00063754
		internal override void UnloadRecursive(bool dispose)
		{
			if (base.AdapterInternal != null)
			{
				base.AdapterInternal.OnUnload(EventArgs.Empty);
			}
			else
			{
				this.OnUnload(EventArgs.Empty);
			}
			if (dispose)
			{
				this.Dispose();
			}
		}

		// Token: 0x04001AB5 RID: 6837
		internal string _text;
	}
}

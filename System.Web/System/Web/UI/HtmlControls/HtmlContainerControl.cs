using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Serves as the abstract base class for HTML server controls that map to HTML elements that are required to have an opening and a closing tag.</summary>
	// Token: 0x02000343 RID: 835
	public abstract class HtmlContainerControl : HtmlControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlContainerControl" /> class using default values.</summary>
		// Token: 0x0600267C RID: 9852 RVA: 0x0007E3AE File Offset: 0x0007C5AE
		protected HtmlContainerControl()
			: this("span")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlContainerControl" /> class using the specified tag name.</summary>
		/// <param name="tag">A string that specifies the tag name of the control. </param>
		// Token: 0x0600267D RID: 9853 RVA: 0x0007E3BB File Offset: 0x0007C5BB
		public HtmlContainerControl(string tag)
			: base(tag)
		{
		}

		/// <summary>Gets or sets the content found between the opening and closing tags of the specified HTML server control.</summary>
		/// <returns>The HTML content between opening and closing tags of an HTML server control.</returns>
		/// <exception cref="T:System.Web.HttpException">There is more than one HTML server control.- or -The HTML server control is not a <see cref="T:System.Web.UI.LiteralControl" /> or a <see cref="T:System.Web.UI.DataBoundLiteralControl" />. </exception>
		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x0600267E RID: 9854 RVA: 0x0007E3C4 File Offset: 0x0007C5C4
		// (set) Token: 0x0600267F RID: 9855 RVA: 0x0007E461 File Offset: 0x0007C661
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[HtmlControlPersistable(false)]
		public virtual string InnerHtml
		{
			get
			{
				if (base.IsLiteralContent())
				{
					return ((LiteralControl)this.Controls[0]).Text;
				}
				if (this.HasControls() && this.Controls.Count == 1 && this.Controls[0] is DataBoundLiteralControl)
				{
					return ((DataBoundLiteralControl)this.Controls[0]).Text;
				}
				if (this.Controls.Count == 0)
				{
					return string.Empty;
				}
				throw new HttpException(SR.GetString("Inner_Content_not_literal", new object[] { this.ID }));
			}
			set
			{
				this.Controls.Clear();
				this.Controls.Add(new LiteralControl(value));
				this.ViewState["innerhtml"] = value;
			}
		}

		/// <summary>Gets or sets the text between the opening and closing tags of the specified HTML server control.</summary>
		/// <returns>The text between the opening and closing tags of an HTML server control.</returns>
		/// <exception cref="T:System.Web.HttpException">There is more than one HTML server control.- or - The HTML server control is not a <see cref="T:System.Web.UI.LiteralControl" /> or a <see cref="T:System.Web.UI.DataBoundLiteralControl" />. </exception>
		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002680 RID: 9856 RVA: 0x0007E490 File Offset: 0x0007C690
		// (set) Token: 0x06002681 RID: 9857 RVA: 0x0007E49D File Offset: 0x0007C69D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[HtmlControlPersistable(false)]
		public virtual string InnerText
		{
			get
			{
				return HttpUtility.HtmlDecode(this.InnerHtml);
			}
			set
			{
				this.InnerHtml = HttpUtility.HtmlEncode(value);
			}
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.ControlCollection" /> object to hold the child controls (both literal and server) of the server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> that contains the <see cref="T:System.Web.UI.HtmlControls.HtmlControl" /> child server controls.</returns>
		// Token: 0x06002682 RID: 9858 RVA: 0x00059CB4 File Offset: 0x00057EB4
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this);
		}

		/// <summary>Restores the <see cref="T:System.Web.UI.HtmlControls.HtmlContainerControl" /> control's view state from a previous page request that was saved by the <see cref="M:System.Web.UI.Control.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the control state to be restored.</param>
		// Token: 0x06002683 RID: 9859 RVA: 0x0007E4AC File Offset: 0x0007C6AC
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				base.LoadViewState(savedState);
				string text = (string)this.ViewState["innerhtml"];
				if (text != null)
				{
					this.Controls.Clear();
					this.Controls.Add(new LiteralControl(text));
				}
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlContainerControl" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the <see cref="T:System.Web.UI.HtmlControls.HtmlContainerControl" /> content.</param>
		// Token: 0x06002684 RID: 9860 RVA: 0x0007E4F8 File Offset: 0x0007C6F8
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
			this.RenderChildren(writer);
			this.RenderEndTag(writer);
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlContainerControl" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance that receives the rendered content.</param>
		// Token: 0x06002685 RID: 9861 RVA: 0x0007E50F File Offset: 0x0007C70F
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			this.ViewState.Remove("innerhtml");
			base.RenderAttributes(writer);
		}

		/// <summary>Renders the closing tag for the <see cref="T:System.Web.UI.HtmlControls.HtmlContainerControl" /> control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x06002686 RID: 9862 RVA: 0x0007E528 File Offset: 0x0007C728
		protected virtual void RenderEndTag(HtmlTextWriter writer)
		{
			writer.WriteEndTag(this.TagName);
		}
	}
}

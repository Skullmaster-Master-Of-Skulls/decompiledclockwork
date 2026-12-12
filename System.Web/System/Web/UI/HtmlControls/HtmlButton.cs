using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;button&gt;" /> tag on the server.</summary>
	// Token: 0x02000342 RID: 834
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlButton : HtmlContainerControl, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> class.</summary>
		// Token: 0x0600266F RID: 9839 RVA: 0x0007E212 File Offset: 0x0007C412
		public HtmlButton()
			: base("button")
		{
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when the <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> control is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> control is clicked; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x0007E220 File Offset: 0x0007C420
		// (set) Token: 0x06002671 RID: 9841 RVA: 0x0007DEFD File Offset: 0x0007C0FD
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = this.ViewState["CausesValidation"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["CausesValidation"] = value;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> causes validation when it posts back to the server.</summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> control causes validation when it posts back to the server. The default value is an empty string ("") indicating that this property is not set.</returns>
		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x0007E24C File Offset: 0x0007C44C
		// (set) Token: 0x06002673 RID: 9843 RVA: 0x0007E02D File Offset: 0x0007C22D
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("PostBackControl_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				string text = (string)this.ViewState["ValidationGroup"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValidationGroup"] = value;
			}
		}

		/// <summary>Occurs when the user clicks an <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> control on the client Web page.</summary>
		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06002674 RID: 9844 RVA: 0x0007E279 File Offset: 0x0007C479
		// (remove) Token: 0x06002675 RID: 9845 RVA: 0x0007E28C File Offset: 0x0007C48C
		[WebCategory("Action")]
		[WebSysDescription("HtmlControl_OnServerClick")]
		public event EventHandler ServerClick
		{
			add
			{
				base.Events.AddHandler(HtmlButton.EventServerClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlButton.EventServerClick, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event and registers client script for generating a postback.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x06002676 RID: 9846 RVA: 0x0007E29F File Offset: 0x0007C49F
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && base.Events[HtmlButton.EventServerClick] != null)
			{
				this.Page.RegisterPostBackScript();
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		// Token: 0x06002677 RID: 9847 RVA: 0x0007E2D0 File Offset: 0x0007C4D0
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			bool flag = base.Events[HtmlButton.EventServerClick] != null;
			if (this.Page != null && flag)
			{
				Util.WriteOnClickAttribute(writer, this, false, true, this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0, this.ValidationGroup);
			}
			base.RenderAttributes(writer);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.HtmlControls.HtmlButton.ServerClick" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002678 RID: 9848 RVA: 0x0007E338 File Offset: 0x0007C538
		protected virtual void OnServerClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlButton.EventServerClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The event arguments.</param>
		// Token: 0x06002679 RID: 9849 RVA: 0x0007E366 File Offset: 0x0007C566
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.HtmlControls.HtmlButton" /> control when it posts back to the server. </summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x0600267A RID: 9850 RVA: 0x0007E36F File Offset: 0x0007C56F
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnServerClick(EventArgs.Empty);
		}

		// Token: 0x04001DB5 RID: 7605
		private static readonly object EventServerClick = new object();
	}
}

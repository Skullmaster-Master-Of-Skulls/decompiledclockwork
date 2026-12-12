using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;input type= text&gt;" /> and <see langword="&lt;input type= password&gt;" /> elements on the server.</summary>
	// Token: 0x02000355 RID: 853
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	[ValidationProperty("Value")]
	public class HtmlInputText : HtmlInputControl, IPostBackDataHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputText" /> class using default values.</summary>
		// Token: 0x0600273A RID: 10042 RVA: 0x0007DDD0 File Offset: 0x0007BFD0
		public HtmlInputText()
			: base("text")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputText" /> class using the specified input control type.</summary>
		/// <param name="type">The type of input control. </param>
		// Token: 0x0600273B RID: 10043 RVA: 0x0007DDDD File Offset: 0x0007BFDD
		public HtmlInputText(string type)
			: base(type)
		{
		}

		/// <summary>Gets or sets the maximum number of characters that can be entered in the text box.</summary>
		/// <returns>The maximum number of characters that can be entered in the text box.</returns>
		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x0007FA28 File Offset: 0x0007DC28
		// (set) Token: 0x0600273D RID: 10045 RVA: 0x0007F1AE File Offset: 0x0007D3AE
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int MaxLength
		{
			get
			{
				string text = (string)this.ViewState["maxlength"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["maxlength"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the width of the text box.</summary>
		/// <returns>The width, in characters, of the text box.</returns>
		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x0007FA5C File Offset: 0x0007DC5C
		// (set) Token: 0x0600273F RID: 10047 RVA: 0x0007F212 File Offset: 0x0007D412
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Size
		{
			get
			{
				string text = base.Attributes["size"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["size"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the contents of the text box.</summary>
		/// <returns>The text contained in the text box. The default is an empty string ("").</returns>
		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06002740 RID: 10048 RVA: 0x0007FA8C File Offset: 0x0007DC8C
		// (set) Token: 0x06002741 RID: 10049 RVA: 0x0007F054 File Offset: 0x0007D254
		public override string Value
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

		/// <summary>Occurs when the <see cref="P:System.Web.UI.HtmlControls.HtmlInputText.Value" /> property is changed on the server.</summary>
		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06002742 RID: 10050 RVA: 0x0007FAB4 File Offset: 0x0007DCB4
		// (remove) Token: 0x06002743 RID: 10051 RVA: 0x0007FAC7 File Offset: 0x0007DCC7
		[WebCategory("Action")]
		[WebSysDescription("HtmlInputText_ServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputText.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputText.EventServerChange, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.HtmlControls.HtmlInputText.ServerChange" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x06002744 RID: 10052 RVA: 0x0007FADC File Offset: 0x0007DCDC
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputText.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002745 RID: 10053 RVA: 0x0007FB0C File Offset: 0x0007DD0C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			bool disabled = base.Disabled;
			if (!disabled && this.Page != null)
			{
				this.Page.RegisterEnabledControl(this);
			}
			if ((!disabled && base.Events[HtmlInputText.EventServerChange] == null) || base.Type.Equals("password", StringComparison.OrdinalIgnoreCase))
			{
				this.ViewState.SetItemDirty("value", false);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlInputText" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		// Token: 0x06002746 RID: 10054 RVA: 0x0007EFAE File Offset: 0x0007D1AE
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.RenderAttributes(writer);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.RenderedNameAttribute);
			}
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> interface method by calling the <see cref="M:System.Web.UI.HtmlControls.HtmlInputText.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> method.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlInputText" /> control's state has changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002747 RID: 10055 RVA: 0x0007FB77 File Offset: 0x0007DD77
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputText" /> control. </summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlInputText" /> control's state has changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002748 RID: 10056 RVA: 0x0007FB84 File Offset: 0x0007DD84
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string value = this.Value;
			string text = postCollection.GetValues(postDataKey)[0];
			if (!value.Equals(text))
			{
				base.ValidateEvent(postDataKey);
				this.Value = text;
				return true;
			}
			return false;
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" /> interface method by calling the <see cref="M:System.Web.UI.HtmlControls.HtmlInputText.RaisePostDataChangedEvent" /> method.</summary>
		// Token: 0x06002749 RID: 10057 RVA: 0x0007FBBC File Offset: 0x0007DDBC
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.HtmlControls.HtmlInputText.OnServerChange(System.EventArgs)" /> method to signal the <see cref="T:System.Web.UI.HtmlControls.HtmlInputText" /> control that the state of the control has changed.</summary>
		// Token: 0x0600274A RID: 10058 RVA: 0x0007FBC4 File Offset: 0x0007DDC4
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DCB RID: 7627
		private static readonly object EventServerChange = new object();
	}
}

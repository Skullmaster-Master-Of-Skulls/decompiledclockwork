using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;input type= radio&gt;" /> element on the server.</summary>
	// Token: 0x02000352 RID: 850
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	public class HtmlInputRadioButton : HtmlInputControl, IPostBackDataHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> class.</summary>
		// Token: 0x0600271C RID: 10012 RVA: 0x0007F70D File Offset: 0x0007D90D
		public HtmlInputRadioButton()
			: base("radio")
		{
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control is selected.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control is selected; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x0600271D RID: 10013 RVA: 0x0007F71C File Offset: 0x0007D91C
		// (set) Token: 0x0600271E RID: 10014 RVA: 0x0007EE7E File Offset: 0x0007D07E
		[WebCategory("Default")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Checked
		{
			get
			{
				string text = base.Attributes["checked"];
				return text != null && text.Equals("checked");
			}
			set
			{
				if (value)
				{
					base.Attributes["checked"] = "checked";
					return;
				}
				base.Attributes["checked"] = null;
			}
		}

		/// <summary>Gets or sets the name of the group that the instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> class is associated with.</summary>
		/// <returns>The group of check box controls that the instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> class is a member of.</returns>
		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x0600271F RID: 10015 RVA: 0x0007F74C File Offset: 0x0007D94C
		// (set) Token: 0x06002720 RID: 10016 RVA: 0x0007DF68 File Offset: 0x0007C168
		public override string Name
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

		/// <summary>Gets or sets the value associated with the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control.</summary>
		/// <returns>The value associated with the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control.</returns>
		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06002721 RID: 10017 RVA: 0x0007F774 File Offset: 0x0007D974
		// (set) Token: 0x06002722 RID: 10018 RVA: 0x0007F7A4 File Offset: 0x0007D9A4
		public override string Value
		{
			get
			{
				string text = base.Value;
				if (text.Length != 0)
				{
					return text;
				}
				text = this.ID;
				if (text != null)
				{
					return text;
				}
				return this.UniqueID;
			}
			set
			{
				base.Value = value;
			}
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002723 RID: 10019 RVA: 0x0007F7B0 File Offset: 0x0007D9B0
		internal override string RenderedNameAttribute
		{
			get
			{
				string text = base.RenderedNameAttribute;
				string uniqueID = this.UniqueID;
				int num = uniqueID.LastIndexOf(base.IdSeparator);
				if (num >= 0)
				{
					text = uniqueID.Substring(0, num + 1) + text;
				}
				return text;
			}
		}

		/// <summary>Occurs when the value of the <see cref="P:System.Web.UI.HtmlControls.HtmlInputRadioButton.Checked" /> property of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control changes between posts to the server.</summary>
		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06002724 RID: 10020 RVA: 0x0007F7EE File Offset: 0x0007D9EE
		// (remove) Token: 0x06002725 RID: 10021 RVA: 0x0007F801 File Offset: 0x0007DA01
		[WebCategory("Action")]
		[WebSysDescription("Control_OnServerCheckChanged")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputRadioButton.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputRadioButton.EventServerChange, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event and registers the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control as one that requires postback handling.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002726 RID: 10022 RVA: 0x0007F814 File Offset: 0x0007DA14
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && !base.Disabled)
			{
				this.Page.RegisterRequiresPostBack(this);
				this.Page.RegisterEnabledControl(this);
			}
			if (base.Events[HtmlInputRadioButton.EventServerChange] == null && !base.Disabled)
			{
				this.ViewState.SetItemDirty("checked", false);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.HtmlControls.HtmlInputRadioButton.ServerChange" /> event. This allows you to create a custom event handler when the event is raised.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002727 RID: 10023 RVA: 0x0007F87C File Offset: 0x0007DA7C
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputRadioButton.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered output.</param>
		// Token: 0x06002728 RID: 10024 RVA: 0x0007F8AC File Offset: 0x0007DAAC
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.Value, this.RenderedNameAttribute);
			}
			writer.WriteAttribute("value", this.Value);
			base.Attributes.Remove("value");
			base.RenderAttributes(writer);
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> method by calling the <see cref="M:System.Web.UI.HtmlControls.HtmlInputRadioButton.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> method.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control's state has changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002729 RID: 10025 RVA: 0x0007F905 File Offset: 0x0007DB05
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control's state has changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600272A RID: 10026 RVA: 0x0007F910 File Offset: 0x0007DB10
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.RenderedNameAttribute];
			bool flag = false;
			if (text != null && text.Equals(this.Value))
			{
				if (!this.Checked)
				{
					base.ValidateEvent(this.Value, this.RenderedNameAttribute);
					this.Checked = true;
					flag = true;
				}
			}
			else if (this.Checked)
			{
				this.Checked = false;
			}
			return flag;
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" /> method by calling the <see cref="M:System.Web.UI.HtmlControls.HtmlInputRadioButton.RaisePostDataChangedEvent" /> method.</summary>
		// Token: 0x0600272B RID: 10027 RVA: 0x0007F972 File Offset: 0x0007DB72
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.HtmlControls.HtmlInputRadioButton.OnServerChange(System.EventArgs)" /> method to signal the <see cref="T:System.Web.UI.HtmlControls.HtmlInputRadioButton" /> control that the state of the control has changed.</summary>
		// Token: 0x0600272C RID: 10028 RVA: 0x0007F97A File Offset: 0x0007DB7A
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DCA RID: 7626
		private static readonly object EventServerChange = new object();
	}
}

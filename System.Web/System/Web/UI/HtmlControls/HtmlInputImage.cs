using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;input type= image&gt;" /> element on the server.</summary>
	// Token: 0x02000350 RID: 848
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlInputImage : HtmlInputControl, IPostBackDataHandler, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> class.</summary>
		// Token: 0x06002700 RID: 9984 RVA: 0x0007F3E1 File Offset: 0x0007D5E1
		public HtmlInputImage()
			: base("image")
		{
		}

		/// <summary>Gets or sets the alignment of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control in relation to other elements on the Web page.</summary>
		/// <returns>The alignment of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control in relation to other elements on the Web page.</returns>
		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x0007F3F0 File Offset: 0x0007D5F0
		// (set) Token: 0x06002702 RID: 9986 RVA: 0x0007EB70 File Offset: 0x0007CD70
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Align
		{
			get
			{
				string text = base.Attributes["align"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["align"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the alternative text that the browser displays if the image is unavailable or has not been downloaded.</summary>
		/// <returns>The alternative text for the specified image. The default value is an empty string ("").</returns>
		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x0007F418 File Offset: 0x0007D618
		// (set) Token: 0x06002704 RID: 9988 RVA: 0x0007F440 File Offset: 0x0007D640
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		public string Alt
		{
			get
			{
				string text = base.Attributes["alt"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["alt"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the border width for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control.</summary>
		/// <returns>The border width, in pixels, for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control.</returns>
		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x0007F458 File Offset: 0x0007D658
		// (set) Token: 0x06002706 RID: 9990 RVA: 0x0007EBB6 File Offset: 0x0007CDB6
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Border
		{
			get
			{
				string text = base.Attributes["border"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["border"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the location of the image file.</summary>
		/// <returns>The location of the image file. The default value is an empty string ("").</returns>
		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x0007F488 File Offset: 0x0007D688
		// (set) Token: 0x06002708 RID: 9992 RVA: 0x0007DC0C File Offset: 0x0007BE0C
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Src
		{
			get
			{
				string text = base.Attributes["src"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["src"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> if validation is performed when the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control is clicked; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06002709 RID: 9993 RVA: 0x0007F4B0 File Offset: 0x0007D6B0
		// (set) Token: 0x0600270A RID: 9994 RVA: 0x0007DEFD File Offset: 0x0007C0FD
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

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control causes validation when it posts back to the server.</summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control causes validation when it posts back to the server. The default value is an empty string (""), indicating that this property is not set. </returns>
		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x0600270B RID: 9995 RVA: 0x0007F4DC File Offset: 0x0007D6DC
		// (set) Token: 0x0600270C RID: 9996 RVA: 0x0007E02D File Offset: 0x0007C22D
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

		/// <summary>Occurs on the server when the user clicks an <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control.</summary>
		// Token: 0x14000044 RID: 68
		// (add) Token: 0x0600270D RID: 9997 RVA: 0x0007F509 File Offset: 0x0007D709
		// (remove) Token: 0x0600270E RID: 9998 RVA: 0x0007F51C File Offset: 0x0007D71C
		[WebCategory("Action")]
		[WebSysDescription("HtmlInputImage_OnServerClick")]
		public event ImageClickEventHandler ServerClick
		{
			add
			{
				base.Events.AddHandler(HtmlInputImage.EventServerClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputImage.EventServerClick, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600270F RID: 9999 RVA: 0x0007F52F File Offset: 0x0007D72F
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null)
			{
				if (!base.Disabled)
				{
					this.Page.RegisterRequiresPostBack(this);
				}
				if (this.CausesValidation)
				{
					this.Page.RegisterPostBackScript();
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.HtmlControls.HtmlInputImage.ServerClick" /> event.</summary>
		/// <param name="e">An <see cref="T:System.Web.UI.ImageClickEventArgs" /> that contains event data. </param>
		// Token: 0x06002710 RID: 10000 RVA: 0x0007F568 File Offset: 0x0007D768
		protected virtual void OnServerClick(ImageClickEventArgs e)
		{
			ImageClickEventHandler imageClickEventHandler = (ImageClickEventHandler)base.Events[HtmlInputImage.EventServerClick];
			if (imageClickEventHandler != null)
			{
				imageClickEventHandler(this, e);
			}
		}

		/// <summary>Enables the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control to raise events on postback.</summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x06002711 RID: 10001 RVA: 0x0007F596 File Offset: 0x0007D796
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x06002712 RID: 10002 RVA: 0x0007F59F File Offset: 0x0007D79F
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnServerClick(new ImageClickEventArgs(this._x, this._y));
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> interface method by calling the <see cref="M:System.Web.UI.HtmlControls.HtmlInputImage.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> method.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control's state has changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002713 RID: 10003 RVA: 0x0007F5D1 File Offset: 0x0007D7D1
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control's state has changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002714 RID: 10004 RVA: 0x0007F5DC File Offset: 0x0007D7DC
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.RenderedNameAttribute + ".x"];
			string text2 = postCollection[this.RenderedNameAttribute + ".y"];
			if (text != null && text2 != null && text.Length > 0 && text2.Length > 0)
			{
				base.ValidateEvent(this.UniqueID);
				this._x = int.Parse(text, CultureInfo.InvariantCulture);
				this._y = int.Parse(text2, CultureInfo.InvariantCulture);
				this.Page.RegisterRequiresRaiseEvent(this);
			}
			return false;
		}

		/// <summary>Implements the <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" /> interface method by calling the <see cref="M:System.Web.UI.HtmlControls.HtmlInputImage.RaisePostDataChangedEvent" /> method.</summary>
		// Token: 0x06002715 RID: 10005 RVA: 0x0007F66A File Offset: 0x0007D86A
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Notifies the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control that the state of the control has changed.</summary>
		// Token: 0x06002716 RID: 10006 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RaisePostDataChangedEvent()
		{
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlInputImage" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.HtmlControls.HtmlInputImage.Src" /> property contains a malformed URL.</exception>
		// Token: 0x06002717 RID: 10007 RVA: 0x0007F674 File Offset: 0x0007D874
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			if (this.Page != null)
			{
				Util.WriteOnClickAttribute(writer, this, true, false, this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0, this.ValidationGroup);
			}
			base.RenderAttributes(writer);
		}

		// Token: 0x04001DC6 RID: 7622
		private static readonly object EventServerClick = new object();

		// Token: 0x04001DC7 RID: 7623
		private int _x;

		// Token: 0x04001DC8 RID: 7624
		private int _y;
	}
}

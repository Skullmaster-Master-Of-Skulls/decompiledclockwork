using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the <see langword="&lt;textarea&gt;" /> HTML element on the server.</summary>
	// Token: 0x0200035F RID: 863
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	[ValidationProperty("Value")]
	public class HtmlTextArea : HtmlContainerControl, IPostBackDataHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> class.</summary>
		// Token: 0x060027F3 RID: 10227 RVA: 0x0008133C File Offset: 0x0007F53C
		public HtmlTextArea()
			: base("textarea")
		{
		}

		/// <summary>Gets or sets the width (in characters) of the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control.</summary>
		/// <returns>The width (in characters) of the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control. The default value is <see langword="-1" />, which indicates that this property is not set.</returns>
		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x060027F4 RID: 10228 RVA: 0x0008134C File Offset: 0x0007F54C
		// (set) Token: 0x060027F5 RID: 10229 RVA: 0x0008137A File Offset: 0x0007F57A
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Cols
		{
			get
			{
				string text = base.Attributes["cols"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["cols"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the unique identifier name for the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control.</summary>
		/// <returns>A string that represents the value of the <see cref="P:System.Web.UI.Control.UniqueID" /> property.</returns>
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x060027F6 RID: 10230 RVA: 0x0007F01B File Offset: 0x0007D21B
		// (set) Token: 0x060027F7 RID: 10231 RVA: 0x00006164 File Offset: 0x00004364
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

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060027F8 RID: 10232 RVA: 0x00081392 File Offset: 0x0007F592
		internal string RenderedNameAttribute
		{
			get
			{
				return this.Name;
			}
		}

		/// <summary>Gets or sets the height (in characters) of the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control.</summary>
		/// <returns>The height (in characters) of the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control. The default value is <see langword="-1" />, which indicates that this property is not set.</returns>
		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x0008139C File Offset: 0x0007F59C
		// (set) Token: 0x060027FA RID: 10234 RVA: 0x000813CA File Offset: 0x0007F5CA
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Rows
		{
			get
			{
				string text = base.Attributes["rows"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["rows"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets or sets the text entered in the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control.</summary>
		/// <returns>The text entered in the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x060027FB RID: 10235 RVA: 0x000813E2 File Offset: 0x0007F5E2
		// (set) Token: 0x060027FC RID: 10236 RVA: 0x000813EA File Offset: 0x0007F5EA
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Value
		{
			get
			{
				return this.InnerText;
			}
			set
			{
				this.InnerText = value;
			}
		}

		/// <summary>Occurs when the content of the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control changes between posts to the server.</summary>
		// Token: 0x14000049 RID: 73
		// (add) Token: 0x060027FD RID: 10237 RVA: 0x000813F3 File Offset: 0x0007F5F3
		// (remove) Token: 0x060027FE RID: 10238 RVA: 0x00081406 File Offset: 0x0007F606
		[WebCategory("Action")]
		[WebSysDescription("HtmlTextArea_OnServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlTextArea.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlTextArea.EventServerChange, value);
			}
		}

		/// <summary>Notifies the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control that an object was parsed and adds the object to the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control's <see cref="T:System.Web.UI.ControlCollection" /> object. </summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element. </param>
		/// <exception cref="T:System.Web.HttpException">The object specified by the <paramref name="obj" /> parameter can only be of the type <see cref="T:System.Web.UI.LiteralControl" /> or <see cref="T:System.Web.UI.DataBoundLiteralControl" />.</exception>
		// Token: 0x060027FF RID: 10239 RVA: 0x0008141C File Offset: 0x0007F61C
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl || obj is DataBoundLiteralControl)
			{
				base.AddParsedSubObject(obj);
				return;
			}
			throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
			{
				"HtmlTextArea",
				obj.GetType().Name.ToString(CultureInfo.InvariantCulture)
			}));
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x06002800 RID: 10240 RVA: 0x00081478 File Offset: 0x0007F678
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.RenderedNameAttribute);
			}
			writer.WriteAttribute("name", this.RenderedNameAttribute);
			base.Attributes.Remove("name");
			base.RenderAttributes(writer);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.HtmlControls.HtmlTextArea.ServerChange" /> event of the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002801 RID: 10241 RVA: 0x000814CC File Offset: 0x0007F6CC
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlTextArea.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x06002802 RID: 10242 RVA: 0x000814FC File Offset: 0x0007F6FC
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!base.Disabled)
			{
				if (base.Events[HtmlTextArea.EventServerChange] == null)
				{
					this.ViewState.SetItemDirty("value", false);
				}
				if (this.Page != null)
				{
					this.Page.RegisterEnabledControl(this);
				}
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" />. </summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control's state has changed as a result of postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002803 RID: 10243 RVA: 0x0008154F File Offset: 0x0007F74F
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control's state has changed as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002804 RID: 10244 RVA: 0x0008155C File Offset: 0x0007F75C
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string value = this.Value;
			string text = postCollection.GetValues(postDataKey)[0];
			if (value == null || !value.Equals(text))
			{
				base.ValidateEvent(postDataKey);
				this.Value = text;
				return true;
			}
			return false;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" />.</summary>
		// Token: 0x06002805 RID: 10245 RVA: 0x00081597 File Offset: 0x0007F797
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.HtmlControls.HtmlTextArea.OnServerChange(System.EventArgs)" /> method to signal the <see cref="T:System.Web.UI.HtmlControls.HtmlTextArea" /> control that the state of the control has changed.</summary>
		// Token: 0x06002806 RID: 10246 RVA: 0x0008159F File Offset: 0x0007F79F
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DDC RID: 7644
		private static readonly object EventServerChange = new object();
	}
}

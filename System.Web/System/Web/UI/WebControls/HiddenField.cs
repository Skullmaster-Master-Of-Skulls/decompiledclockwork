using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a hidden field used to store a non-displayed value.</summary>
	// Token: 0x0200042D RID: 1069
	[ControlValueProperty("Value")]
	[DefaultEvent("ValueChanged")]
	[DefaultProperty("Value")]
	[Designer("System.Web.UI.Design.WebControls.HiddenFieldDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[NonVisualControl]
	[SupportsEventValidation]
	public class HiddenField : Control, IPostBackDataHandler
	{
		/// <summary>Gets or sets a value indicating whether themes apply to this control.</summary>
		/// <returns>Always returns <see langword="false" /> to indicate that this control does not support themes.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to set this property.</exception>
		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060033D4 RID: 13268 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x060033D5 RID: 13269 RVA: 0x00060DC7 File Offset: 0x0005EFC7
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool EnableTheming
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>Gets or sets the skin to apply to the control.</summary>
		/// <returns>Always returns an empty string ("") to indicate that themes are not supported.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to set this property.</exception>
		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060033D6 RID: 13270 RVA: 0x0002871A File Offset: 0x0002691A
		// (set) Token: 0x060033D7 RID: 13271 RVA: 0x00060DC7 File Offset: 0x0005EFC7
		[DefaultValue("")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string SkinID
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>Gets or sets the value of the hidden field.</summary>
		/// <returns>The value of the hidden field. The default is an empty string ("").</returns>
		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x060033D8 RID: 13272 RVA: 0x000A8F98 File Offset: 0x000A7198
		// (set) Token: 0x060033D9 RID: 13273 RVA: 0x000A8FC5 File Offset: 0x000A71C5
		[Bindable(true)]
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HiddenField_Value")]
		public virtual string Value
		{
			get
			{
				string text = (string)this.ViewState["Value"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Value"] = value;
			}
		}

		/// <summary>Occurs when the value of the <see cref="T:System.Web.UI.WebControls.HiddenField" /> control changes between posts to the server.</summary>
		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x060033DA RID: 13274 RVA: 0x000A8FD8 File Offset: 0x000A71D8
		// (remove) Token: 0x060033DB RID: 13275 RVA: 0x000A8FEB File Offset: 0x000A71EB
		[WebCategory("Action")]
		[WebSysDescription("HiddenField_OnValueChanged")]
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(HiddenField.EventValueChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(HiddenField.EventValueChanged, value);
			}
		}

		/// <summary>Creates an <see cref="T:System.Web.UI.EmptyControlCollection" /> object used to indicate that child controls are not allowed.</summary>
		/// <returns>Always returns an <see cref="T:System.Web.UI.EmptyControlCollection" /> object.</returns>
		// Token: 0x060033DC RID: 13276 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		/// <summary>Sets input focus to this control.</summary>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to call this method.</exception>
		// Token: 0x060033DD RID: 13277 RVA: 0x00060E49 File Offset: 0x0005F049
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[] { base.GetType().Name }));
		}

		/// <summary>Processes postback data for a <see cref="T:System.Web.UI.WebControls.HiddenField" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.HiddenField" /> control's state changes as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x060033DE RID: 13278 RVA: 0x000A9000 File Offset: 0x000A7200
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			base.ValidateEvent(this.UniqueID);
			string value = this.Value;
			string text = postCollection[postDataKey];
			if (!value.Equals(text, StringComparison.Ordinal))
			{
				this.Value = text;
				return true;
			}
			return false;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x060033DF RID: 13279 RVA: 0x000A903C File Offset: 0x000A723C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.SaveValueViewState)
			{
				this.ViewState.SetItemDirty("Value", false);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.HiddenField.ValueChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x060033E0 RID: 13280 RVA: 0x000A9060 File Offset: 0x000A7260
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HiddenField.EventValueChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Notifies the ASP.NET application that the state of the <see cref="T:System.Web.UI.WebControls.HiddenField" /> control has changed.</summary>
		// Token: 0x060033E1 RID: 13281 RVA: 0x000A908E File Offset: 0x000A728E
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnValueChanged(EventArgs.Empty);
		}

		/// <summary>Renders the Web server control content to the client's browser using the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object used to render the server control content on the client's browser. </param>
		// Token: 0x060033E2 RID: 13282 RVA: 0x000A909C File Offset: 0x000A729C
		protected internal override void Render(HtmlTextWriter writer)
		{
			string uniqueID = this.UniqueID;
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
				this.Page.ClientScript.RegisterForEventValidation(uniqueID);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
			if (uniqueID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Name, uniqueID);
			}
			if (this.ID != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			}
			string value = this.Value;
			if (value.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Value, value);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x060033E3 RID: 13283 RVA: 0x000A912B File Offset: 0x000A732B
		private bool SaveValueViewState
		{
			get
			{
				return base.Events[HiddenField.EventValueChanged] != null || !this.Visible || base.GetType() != typeof(HiddenField);
			}
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" /> method.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the server control's state changes as a result of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x060033E4 RID: 13284 RVA: 0x000A9161 File Offset: 0x000A7361
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>For a description of this member, see the <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" /> method.</summary>
		// Token: 0x060033E5 RID: 13285 RVA: 0x000A916B File Offset: 0x000A736B
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0400217E RID: 8574
		private static readonly object EventValueChanged = new object();
	}
}

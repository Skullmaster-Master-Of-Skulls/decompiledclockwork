using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Defines the methods, properties, and events for server-side access to the HTML5 <see langword="input" /> element.</summary>
	// Token: 0x02000340 RID: 832
	[DefaultEvent("ServerChange")]
	[ValidationProperty("Value")]
	public class HtmlInputGenericControl : HtmlInputControl, IPostBackDataHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputGenericControl" /> class.</summary>
		// Token: 0x0600264E RID: 9806 RVA: 0x0007DDD0 File Offset: 0x0007BFD0
		public HtmlInputGenericControl()
			: base("text")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputGenericControl" /> class based on the specified type.</summary>
		/// <param name="type">The type of the control.</param>
		// Token: 0x0600264F RID: 9807 RVA: 0x0007DDDD File Offset: 0x0007BFDD
		public HtmlInputGenericControl(string type)
			: base(type)
		{
		}

		/// <summary>Occurs when the content of the HTML5 <see langword="input" /> element changes between posts to the server.</summary>
		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06002650 RID: 9808 RVA: 0x0007DDE6 File Offset: 0x0007BFE6
		// (remove) Token: 0x06002651 RID: 9809 RVA: 0x0007DDF9 File Offset: 0x0007BFF9
		[WebCategory("Action")]
		[WebSysDescription("HtmlInputText_ServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputGenericControl.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputGenericControl.EventServerChange, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.HtmlControls.HtmlInputGenericControl.ServerChange" /> event.</summary>
		/// <param name="e">The event data.</param>
		// Token: 0x06002652 RID: 9810 RVA: 0x0007DE0C File Offset: 0x0007C00C
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputGenericControl.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">The event data.</param>
		// Token: 0x06002653 RID: 9811 RVA: 0x0007DE3A File Offset: 0x0007C03A
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!base.Disabled && this.Page != null)
			{
				this.Page.RegisterEnabledControl(this);
			}
		}

		/// <summary>When implemented in a derived class, processes postback data for an HTML5 <see langword="input" /> element.</summary>
		/// <param name="postDataKey">The index in the posted collection that references the content to load.</param>
		/// <param name="postCollection">The collection of all posted values.</param>
		/// <returns>
		///     <see langword="true" /> if the state of the HTML5 <see langword="input" /> element changes because of the postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002654 RID: 9812 RVA: 0x0007DE5F File Offset: 0x0007C05F
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the HTML5 <see langword="input" /> element.</summary>
		/// <param name="postDataKey">The index in the posted collection that references the content to load.</param>
		/// <param name="postCollection">The collection of all posted values.</param>
		/// <returns>
		///     <see langword="true" /> if the posted content differs from the content in a previous postback; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002655 RID: 9813 RVA: 0x0007DE6C File Offset: 0x0007C06C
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

		/// <summary>When implemented in a derived class, invokes the <see cref="M:System.Web.UI.HtmlControls.HtmlInputGenericControl.OnServerChange(System.EventArgs)" /> method when the posted data for the HTML5 <see langword="input" /> element has changed.</summary>
		// Token: 0x06002656 RID: 9814 RVA: 0x0007DEA4 File Offset: 0x0007C0A4
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Invokes the <see cref="M:System.Web.UI.HtmlControls.HtmlInputGenericControl.OnServerChange(System.EventArgs)" /> method when the posted data for the <see cref="T:System.Web.UI.HtmlControls.HtmlInputGenericControl" /> element has changed.</summary>
		// Token: 0x06002657 RID: 9815 RVA: 0x0007DEAC File Offset: 0x0007C0AC
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DB3 RID: 7603
		private static readonly object EventServerChange = new object();
	}
}

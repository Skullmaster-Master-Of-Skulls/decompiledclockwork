using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200049D RID: 1181
	[DefaultEvent("ServerChange")]
	[SupportsEventValidation]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HtmlInputCheckBox : HtmlInputControl, IPostBackDataHandler
	{
		// Token: 0x06003720 RID: 14112 RVA: 0x000ED4AA File Offset: 0x000EC4AA
		public HtmlInputCheckBox()
			: base("checkbox")
		{
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06003721 RID: 14113 RVA: 0x000ED4B8 File Offset: 0x000EC4B8
		// (set) Token: 0x06003722 RID: 14114 RVA: 0x000ED4E6 File Offset: 0x000EC4E6
		[WebCategory("Default")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(MinimizableAttributeTypeConverter))]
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

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06003723 RID: 14115 RVA: 0x000ED512 File Offset: 0x000EC512
		// (remove) Token: 0x06003724 RID: 14116 RVA: 0x000ED525 File Offset: 0x000EC525
		[WebSysDescription("Control_OnServerCheckChanged")]
		[WebCategory("Action")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputCheckBox.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputCheckBox.EventServerChange, value);
			}
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x000ED538 File Offset: 0x000EC538
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && !base.Disabled)
			{
				this.Page.RegisterRequiresPostBack(this);
				this.Page.RegisterEnabledControl(this);
			}
			if (base.Events[HtmlInputCheckBox.EventServerChange] == null && !base.Disabled)
			{
				this.ViewState.SetItemDirty("checked", false);
			}
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x000ED5A0 File Offset: 0x000EC5A0
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputCheckBox.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x000ED5CE File Offset: 0x000EC5CE
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x000ED5D8 File Offset: 0x000EC5D8
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			bool flag = !string.IsNullOrEmpty(text);
			bool flag2 = flag != this.Checked;
			this.Checked = flag;
			if (flag)
			{
				base.ValidateEvent(postDataKey);
			}
			return flag2;
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x000ED616 File Offset: 0x000EC616
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.RenderAttributes(writer);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.RenderedNameAttribute);
			}
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x000ED63D File Offset: 0x000EC63D
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x000ED645 File Offset: 0x000EC645
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x040025C4 RID: 9668
		private static readonly object EventServerChange = new object();
	}
}

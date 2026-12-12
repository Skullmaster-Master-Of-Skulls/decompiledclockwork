using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x020004A0 RID: 1184
	[SupportsEventValidation]
	[DefaultEvent("ServerClick")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HtmlInputImage : HtmlInputControl, IPostBackDataHandler, IPostBackEventHandler
	{
		// Token: 0x06003747 RID: 14151 RVA: 0x000ED948 File Offset: 0x000EC948
		public HtmlInputImage()
			: base("image")
		{
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06003748 RID: 14152 RVA: 0x000ED958 File Offset: 0x000EC958
		// (set) Token: 0x06003749 RID: 14153 RVA: 0x000ED980 File Offset: 0x000EC980
		[DefaultValue("")]
		[WebCategory("Appearance")]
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

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x0600374A RID: 14154 RVA: 0x000ED998 File Offset: 0x000EC998
		// (set) Token: 0x0600374B RID: 14155 RVA: 0x000ED9C0 File Offset: 0x000EC9C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Appearance")]
		[Localizable(true)]
		[DefaultValue("")]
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

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x0600374C RID: 14156 RVA: 0x000ED9D8 File Offset: 0x000EC9D8
		// (set) Token: 0x0600374D RID: 14157 RVA: 0x000EDA06 File Offset: 0x000ECA06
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

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x0600374E RID: 14158 RVA: 0x000EDA20 File Offset: 0x000ECA20
		// (set) Token: 0x0600374F RID: 14159 RVA: 0x000EDA48 File Offset: 0x000ECA48
		[DefaultValue("")]
		[WebCategory("Appearance")]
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

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06003750 RID: 14160 RVA: 0x000EDA60 File Offset: 0x000ECA60
		// (set) Token: 0x06003751 RID: 14161 RVA: 0x000EDA89 File Offset: 0x000ECA89
		[DefaultValue(true)]
		[WebCategory("Behavior")]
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

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06003752 RID: 14162 RVA: 0x000EDAA4 File Offset: 0x000ECAA4
		// (set) Token: 0x06003753 RID: 14163 RVA: 0x000EDAD1 File Offset: 0x000ECAD1
		[WebCategory("Behavior")]
		[WebSysDescription("PostBackControl_ValidationGroup")]
		[DefaultValue("")]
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

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06003754 RID: 14164 RVA: 0x000EDAE4 File Offset: 0x000ECAE4
		// (remove) Token: 0x06003755 RID: 14165 RVA: 0x000EDAF7 File Offset: 0x000ECAF7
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

		// Token: 0x06003756 RID: 14166 RVA: 0x000EDB0A File Offset: 0x000ECB0A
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

		// Token: 0x06003757 RID: 14167 RVA: 0x000EDB44 File Offset: 0x000ECB44
		protected virtual void OnServerClick(ImageClickEventArgs e)
		{
			ImageClickEventHandler imageClickEventHandler = (ImageClickEventHandler)base.Events[HtmlInputImage.EventServerClick];
			if (imageClickEventHandler != null)
			{
				imageClickEventHandler(this, e);
			}
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x000EDB72 File Offset: 0x000ECB72
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x000EDB7B File Offset: 0x000ECB7B
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			if (this.CausesValidation)
			{
				this.Page.Validate(this.ValidationGroup);
			}
			this.OnServerClick(new ImageClickEventArgs(this._x, this._y));
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x000EDBAD File Offset: 0x000ECBAD
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x000EDBB8 File Offset: 0x000ECBB8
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

		// Token: 0x0600375C RID: 14172 RVA: 0x000EDC46 File Offset: 0x000ECC46
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x000EDC4E File Offset: 0x000ECC4E
		protected virtual void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x000EDC50 File Offset: 0x000ECC50
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			if (this.Page != null)
			{
				Util.WriteOnClickAttribute(writer, this, true, false, this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0, this.ValidationGroup);
			}
			base.RenderAttributes(writer);
		}

		// Token: 0x040025C6 RID: 9670
		private static readonly object EventServerClick = new object();

		// Token: 0x040025C7 RID: 9671
		private int _x;

		// Token: 0x040025C8 RID: 9672
		private int _y;
	}
}

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020006D5 RID: 1749
	[Designer("System.Web.UI.Design.WebControls.WebParts.PageCatalogPartDesigner, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PageCatalogPart : CatalogPart
	{
		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x060055CE RID: 21966 RVA: 0x0015B6FC File Offset: 0x0015A6FC
		// (set) Token: 0x060055CF RID: 21967 RVA: 0x0015B72E File Offset: 0x0015A72E
		[WebSysDefaultValue("PageCatalogPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("PageCatalogPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		// Token: 0x060055D0 RID: 21968 RVA: 0x0015B744 File Offset: 0x0015A744
		public override WebPartDescriptionCollection GetAvailableWebPartDescriptions()
		{
			if (base.DesignMode)
			{
				return PageCatalogPart.DesignModeAvailableWebParts;
			}
			if (this._availableWebPartDescriptions == null)
			{
				WebPartCollection webPartCollection;
				if (base.WebPartManager != null)
				{
					WebPartCollection closedWebParts = this.GetClosedWebParts();
					if (closedWebParts != null)
					{
						webPartCollection = closedWebParts;
					}
					else
					{
						webPartCollection = new WebPartCollection();
					}
				}
				else
				{
					webPartCollection = new WebPartCollection();
				}
				ArrayList arrayList = new ArrayList();
				foreach (object obj in webPartCollection)
				{
					WebPart webPart = (WebPart)obj;
					if (!(webPart is UnauthorizedWebPart))
					{
						WebPartDescription webPartDescription = new WebPartDescription(webPart);
						arrayList.Add(webPartDescription);
					}
				}
				this._availableWebPartDescriptions = new WebPartDescriptionCollection(arrayList);
			}
			return this._availableWebPartDescriptions;
		}

		// Token: 0x060055D1 RID: 21969 RVA: 0x0015B808 File Offset: 0x0015A808
		private WebPartCollection GetClosedWebParts()
		{
			ArrayList arrayList = new ArrayList();
			WebPartCollection webParts = base.WebPartManager.WebParts;
			if (webParts != null)
			{
				foreach (object obj in webParts)
				{
					WebPart webPart = (WebPart)obj;
					if (webPart.IsClosed)
					{
						arrayList.Add(webPart);
					}
				}
			}
			return new WebPartCollection(arrayList);
		}

		// Token: 0x060055D2 RID: 21970 RVA: 0x0015B884 File Offset: 0x0015A884
		public override WebPart GetWebPart(WebPartDescription description)
		{
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			WebPartDescriptionCollection availableWebPartDescriptions = this.GetAvailableWebPartDescriptions();
			if (!availableWebPartDescriptions.Contains(description))
			{
				throw new ArgumentException(SR.GetString("CatalogPart_UnknownDescription"), "description");
			}
			return description.WebPart;
		}

		// Token: 0x060055D3 RID: 21971 RVA: 0x0015B8CC File Offset: 0x0015A8CC
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (base.WebPartManager != null)
			{
				base.WebPartManager.WebPartAdded += this.OnWebPartsChanged;
				base.WebPartManager.WebPartClosed += this.OnWebPartsChanged;
				base.WebPartManager.WebPartDeleted += this.OnWebPartsChanged;
			}
		}

		// Token: 0x060055D4 RID: 21972 RVA: 0x0015B92D File Offset: 0x0015A92D
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this._availableWebPartDescriptions = null;
		}

		// Token: 0x060055D5 RID: 21973 RVA: 0x0015B93D File Offset: 0x0015A93D
		private void OnWebPartsChanged(object sender, WebPartEventArgs e)
		{
			this._availableWebPartDescriptions = null;
		}

		// Token: 0x060055D6 RID: 21974 RVA: 0x0015B946 File Offset: 0x0015A946
		protected internal override void Render(HtmlTextWriter writer)
		{
		}

		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x060055D7 RID: 21975 RVA: 0x0015B948 File Offset: 0x0015A948
		// (set) Token: 0x060055D8 RID: 21976 RVA: 0x0015B950 File Offset: 0x0015A950
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string AccessKey
		{
			get
			{
				return base.AccessKey;
			}
			set
			{
				base.AccessKey = value;
			}
		}

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x060055D9 RID: 21977 RVA: 0x0015B959 File Offset: 0x0015A959
		// (set) Token: 0x060055DA RID: 21978 RVA: 0x0015B961 File Offset: 0x0015A961
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x060055DB RID: 21979 RVA: 0x0015B96A File Offset: 0x0015A96A
		// (set) Token: 0x060055DC RID: 21980 RVA: 0x0015B972 File Offset: 0x0015A972
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[Browsable(false)]
		public override string BackImageUrl
		{
			get
			{
				return base.BackImageUrl;
			}
			set
			{
				base.BackImageUrl = value;
			}
		}

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x060055DD RID: 21981 RVA: 0x0015B97B File Offset: 0x0015A97B
		// (set) Token: 0x060055DE RID: 21982 RVA: 0x0015B983 File Offset: 0x0015A983
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Themeable(false)]
		public override Color BorderColor
		{
			get
			{
				return base.BorderColor;
			}
			set
			{
				base.BorderColor = value;
			}
		}

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x060055DF RID: 21983 RVA: 0x0015B98C File Offset: 0x0015A98C
		// (set) Token: 0x060055E0 RID: 21984 RVA: 0x0015B994 File Offset: 0x0015A994
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x060055E1 RID: 21985 RVA: 0x0015B99D File Offset: 0x0015A99D
		// (set) Token: 0x060055E2 RID: 21986 RVA: 0x0015B9A5 File Offset: 0x0015A9A5
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[Browsable(false)]
		public override Unit BorderWidth
		{
			get
			{
				return base.BorderWidth;
			}
			set
			{
				base.BorderWidth = value;
			}
		}

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x060055E3 RID: 21987 RVA: 0x0015B9AE File Offset: 0x0015A9AE
		// (set) Token: 0x060055E4 RID: 21988 RVA: 0x0015B9B6 File Offset: 0x0015A9B6
		[Themeable(false)]
		[CssClassProperty]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override string CssClass
		{
			get
			{
				return base.CssClass;
			}
			set
			{
				base.CssClass = value;
			}
		}

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x060055E5 RID: 21989 RVA: 0x0015B9BF File Offset: 0x0015A9BF
		// (set) Token: 0x060055E6 RID: 21990 RVA: 0x0015B9C7 File Offset: 0x0015A9C7
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string DefaultButton
		{
			get
			{
				return base.DefaultButton;
			}
			set
			{
				base.DefaultButton = value;
			}
		}

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x060055E7 RID: 21991 RVA: 0x0015B9D0 File Offset: 0x0015A9D0
		// (set) Token: 0x060055E8 RID: 21992 RVA: 0x0015B9D8 File Offset: 0x0015A9D8
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ContentDirection Direction
		{
			get
			{
				return base.Direction;
			}
			set
			{
				base.Direction = value;
			}
		}

		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x060055E9 RID: 21993 RVA: 0x0015B9E1 File Offset: 0x0015A9E1
		// (set) Token: 0x060055EA RID: 21994 RVA: 0x0015B9E9 File Offset: 0x0015A9E9
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x060055EB RID: 21995 RVA: 0x0015B9F2 File Offset: 0x0015A9F2
		// (set) Token: 0x060055EC RID: 21996 RVA: 0x0015B9F8 File Offset: 0x0015A9F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(false)]
		[Browsable(false)]
		[Themeable(false)]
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

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x060055ED RID: 21997 RVA: 0x0015BA2A File Offset: 0x0015AA2A
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override FontInfo Font
		{
			get
			{
				return base.Font;
			}
		}

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x060055EE RID: 21998 RVA: 0x0015BA32 File Offset: 0x0015AA32
		// (set) Token: 0x060055EF RID: 21999 RVA: 0x0015BA3A File Offset: 0x0015AA3A
		[Themeable(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x060055F0 RID: 22000 RVA: 0x0015BA43 File Offset: 0x0015AA43
		// (set) Token: 0x060055F1 RID: 22001 RVA: 0x0015BA4B File Offset: 0x0015AA4B
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[Browsable(false)]
		public override string GroupingText
		{
			get
			{
				return base.GroupingText;
			}
			set
			{
				base.GroupingText = value;
			}
		}

		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x060055F2 RID: 22002 RVA: 0x0015BA54 File Offset: 0x0015AA54
		// (set) Token: 0x060055F3 RID: 22003 RVA: 0x0015BA5C File Offset: 0x0015AA5C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Themeable(false)]
		public override Unit Height
		{
			get
			{
				return base.Height;
			}
			set
			{
				base.Height = value;
			}
		}

		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x060055F4 RID: 22004 RVA: 0x0015BA65 File Offset: 0x0015AA65
		// (set) Token: 0x060055F5 RID: 22005 RVA: 0x0015BA6D File Offset: 0x0015AA6D
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override HorizontalAlign HorizontalAlign
		{
			get
			{
				return base.HorizontalAlign;
			}
			set
			{
				base.HorizontalAlign = value;
			}
		}

		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x060055F6 RID: 22006 RVA: 0x0015BA76 File Offset: 0x0015AA76
		// (set) Token: 0x060055F7 RID: 22007 RVA: 0x0015BA7E File Offset: 0x0015AA7E
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ScrollBars ScrollBars
		{
			get
			{
				return base.ScrollBars;
			}
			set
			{
				base.ScrollBars = value;
			}
		}

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x060055F8 RID: 22008 RVA: 0x0015BA87 File Offset: 0x0015AA87
		// (set) Token: 0x060055F9 RID: 22009 RVA: 0x0015BA90 File Offset: 0x0015AA90
		[Browsable(false)]
		[DefaultValue("")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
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

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x060055FA RID: 22010 RVA: 0x0015BAC2 File Offset: 0x0015AAC2
		// (set) Token: 0x060055FB RID: 22011 RVA: 0x0015BACA File Offset: 0x0015AACA
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[Browsable(false)]
		public override short TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x060055FC RID: 22012 RVA: 0x0015BAD3 File Offset: 0x0015AAD3
		// (set) Token: 0x060055FD RID: 22013 RVA: 0x0015BADB File Offset: 0x0015AADB
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Themeable(false)]
		public override string ToolTip
		{
			get
			{
				return base.ToolTip;
			}
			set
			{
				base.ToolTip = value;
			}
		}

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x060055FE RID: 22014 RVA: 0x0015BAE4 File Offset: 0x0015AAE4
		// (set) Token: 0x060055FF RID: 22015 RVA: 0x0015BAEC File Offset: 0x0015AAEC
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Themeable(false)]
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06005600 RID: 22016 RVA: 0x0015BAF5 File Offset: 0x0015AAF5
		// (set) Token: 0x06005601 RID: 22017 RVA: 0x0015BAFD File Offset: 0x0015AAFD
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override Unit Width
		{
			get
			{
				return base.Width;
			}
			set
			{
				base.Width = value;
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x06005602 RID: 22018 RVA: 0x0015BB06 File Offset: 0x0015AB06
		// (set) Token: 0x06005603 RID: 22019 RVA: 0x0015BB0E File Offset: 0x0015AB0E
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Wrap
		{
			get
			{
				return base.Wrap;
			}
			set
			{
				base.Wrap = value;
			}
		}

		// Token: 0x04002F34 RID: 12084
		private WebPartDescriptionCollection _availableWebPartDescriptions;

		// Token: 0x04002F35 RID: 12085
		private static readonly WebPartDescriptionCollection DesignModeAvailableWebParts = new WebPartDescriptionCollection(new WebPartDescription[]
		{
			new WebPartDescription("webpart1", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[] { "1" }), null, null),
			new WebPartDescription("webpart2", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[] { "2" }), null, null),
			new WebPartDescription("webpart3", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[] { "3" }), null, null)
		});
	}
}

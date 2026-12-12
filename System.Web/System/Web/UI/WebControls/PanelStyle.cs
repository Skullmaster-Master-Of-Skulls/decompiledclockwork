using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the style for a <see cref="T:System.Web.UI.WebControls.Panel" /> control.</summary>
	// Token: 0x0200049A RID: 1178
	public class PanelStyle : Style
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.PanelStyle" /> class.</summary>
		/// <param name="bag">A <see cref="T:System.Web.UI.StateBag" /> object that represents the state bag in which to store style information.</param>
		// Token: 0x06003A8E RID: 14990 RVA: 0x000B723D File Offset: 0x000B543D
		public PanelStyle(StateBag bag)
			: base(bag)
		{
		}

		/// <summary>Gets or sets the URL of the background image for the panel control.</summary>
		/// <returns>The URL of the background image for the panel control. The default value is an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.Web.UI.WebControls.PanelStyle.BackImageUrl" /> property is <see langword="null" />.</exception>
		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06003A8F RID: 14991 RVA: 0x000BDE08 File Offset: 0x000BC008
		// (set) Token: 0x06003A90 RID: 14992 RVA: 0x000BDE32 File Offset: 0x000BC032
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[UrlProperty]
		[WebSysDescription("Panel_BackImageUrl")]
		public virtual string BackImageUrl
		{
			get
			{
				if (base.IsSet(65536))
				{
					return (string)base.ViewState["BackImageUrl"];
				}
				return string.Empty;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.ViewState["BackImageUrl"] = value;
				this.SetBit(65536);
			}
		}

		/// <summary>Gets or sets the direction in which to display controls that include text in a panel control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ContentDirection" /> values. The default is <see cref="F:System.Web.UI.WebControls.ContentDirection.NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The direction is not one of the <see cref="T:System.Web.UI.WebControls.ContentDirection" /> values.</exception>
		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06003A91 RID: 14993 RVA: 0x000BDE5E File Offset: 0x000BC05E
		// (set) Token: 0x06003A92 RID: 14994 RVA: 0x000BDE84 File Offset: 0x000BC084
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Panel_Direction")]
		public virtual ContentDirection Direction
		{
			get
			{
				if (base.IsSet(131072))
				{
					return (ContentDirection)base.ViewState["Direction"];
				}
				return ContentDirection.NotSet;
			}
			set
			{
				if (value < ContentDirection.NotSet || value > ContentDirection.RightToLeft)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["Direction"] = value;
				this.SetBit(131072);
			}
		}

		/// <summary>Gets or sets the horizontal alignment of the contents within a panel control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> values. The default is <see cref="F:System.Web.UI.WebControls.HorizontalAlign.NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The horizontal alignment is not one of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> values.</exception>
		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06003A93 RID: 14995 RVA: 0x000BDEBA File Offset: 0x000BC0BA
		// (set) Token: 0x06003A94 RID: 14996 RVA: 0x000BDEE0 File Offset: 0x000BC0E0
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Panel_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (base.IsSet(262144))
				{
					return (HorizontalAlign)base.ViewState["HorizontalAlign"];
				}
				return HorizontalAlign.NotSet;
			}
			set
			{
				if (value < HorizontalAlign.NotSet || value > HorizontalAlign.Justify)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["HorizontalAlign"] = value;
				this.SetBit(262144);
			}
		}

		/// <summary>Gets or sets the visibility and position of scroll bars in a panel control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ScrollBars" /> values. The default is <see cref="F:System.Web.UI.WebControls.ScrollBars.None" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.PanelStyle.ScrollBars" /> property is not one of the <see cref="T:System.Web.UI.WebControls.ScrollBars" /> values.</exception>
		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06003A95 RID: 14997 RVA: 0x000BDF16 File Offset: 0x000BC116
		// (set) Token: 0x06003A96 RID: 14998 RVA: 0x000BDF3C File Offset: 0x000BC13C
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Panel_ScrollBars")]
		public virtual ScrollBars ScrollBars
		{
			get
			{
				if (base.IsSet(524288))
				{
					return (ScrollBars)base.ViewState["ScrollBars"];
				}
				return ScrollBars.None;
			}
			set
			{
				if (value < ScrollBars.None || value > ScrollBars.Auto)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["ScrollBars"] = value;
				this.SetBit(524288);
			}
		}

		/// <summary>Gets or sets a value indicating whether the content wraps within the panel.</summary>
		/// <returns>
		///     <see langword="true" /> if the content wraps within the panel; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06003A97 RID: 14999 RVA: 0x000BDF72 File Offset: 0x000BC172
		// (set) Token: 0x06003A98 RID: 15000 RVA: 0x000BDF98 File Offset: 0x000BC198
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Panel_Wrap")]
		public virtual bool Wrap
		{
			get
			{
				return !base.IsSet(1048576) || (bool)base.ViewState["Wrap"];
			}
			set
			{
				base.ViewState["Wrap"] = value;
				this.SetBit(1048576);
			}
		}

		/// <summary>Duplicates the style properties of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object for the current instance of the <see cref="T:System.Web.UI.WebControls.PanelStyle" /> class.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> object that represents the style settings to copy.</param>
		// Token: 0x06003A99 RID: 15001 RVA: 0x000BDFBC File Offset: 0x000BC1BC
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				if (s is PanelStyle)
				{
					PanelStyle panelStyle = (PanelStyle)s;
					if (s.RegisteredCssClass.Length != 0)
					{
						if (panelStyle.IsSet(65536))
						{
							base.ViewState.Remove("BackImageUrl");
							base.ClearBit(65536);
						}
						if (panelStyle.IsSet(524288))
						{
							base.ViewState.Remove("ScrollBars");
							base.ClearBit(524288);
						}
						if (panelStyle.IsSet(1048576))
						{
							base.ViewState.Remove("Wrap");
							base.ClearBit(1048576);
						}
					}
					else
					{
						if (panelStyle.IsSet(65536))
						{
							this.BackImageUrl = panelStyle.BackImageUrl;
						}
						if (panelStyle.IsSet(524288))
						{
							this.ScrollBars = panelStyle.ScrollBars;
						}
						if (panelStyle.IsSet(1048576))
						{
							this.Wrap = panelStyle.Wrap;
						}
					}
					if (panelStyle.IsSet(131072))
					{
						this.Direction = panelStyle.Direction;
					}
					if (panelStyle.IsSet(262144))
					{
						this.HorizontalAlign = panelStyle.HorizontalAlign;
					}
				}
			}
		}

		/// <summary>Combines the style settings of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object with the current instance of the <see cref="T:System.Web.UI.WebControls.PanelStyle" /> class.</summary>
		/// <param name="s">A <see cref="T:System.Web.UI.WebControls.Style" /> object that represents the style settings to combine with the <see cref="T:System.Web.UI.WebControls.PanelStyle" /> object.</param>
		// Token: 0x06003A9A RID: 15002 RVA: 0x000BE0F8 File Offset: 0x000BC2F8
		public override void MergeWith(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				if (s is PanelStyle)
				{
					PanelStyle panelStyle = (PanelStyle)s;
					if (s.RegisteredCssClass.Length == 0)
					{
						if (panelStyle.IsSet(65536) && !base.IsSet(65536))
						{
							this.BackImageUrl = panelStyle.BackImageUrl;
						}
						if (panelStyle.IsSet(524288) && !base.IsSet(524288))
						{
							this.ScrollBars = panelStyle.ScrollBars;
						}
						if (panelStyle.IsSet(1048576) && !base.IsSet(1048576))
						{
							this.Wrap = panelStyle.Wrap;
						}
					}
					if (panelStyle.IsSet(131072) && !base.IsSet(131072))
					{
						this.Direction = panelStyle.Direction;
					}
					if (panelStyle.IsSet(262144) && !base.IsSet(262144))
					{
						this.HorizontalAlign = panelStyle.HorizontalAlign;
					}
				}
			}
		}

		/// <summary>Removes any defined style settings from the <see cref="T:System.Web.UI.WebControls.PanelStyle" /> class.</summary>
		// Token: 0x06003A9B RID: 15003 RVA: 0x000BE20C File Offset: 0x000BC40C
		public override void Reset()
		{
			if (base.IsSet(65536))
			{
				base.ViewState.Remove("BackImageUrl");
			}
			if (base.IsSet(131072))
			{
				base.ViewState.Remove("Direction");
			}
			if (base.IsSet(262144))
			{
				base.ViewState.Remove("HorizontalAlign");
			}
			if (base.IsSet(524288))
			{
				base.ViewState.Remove("ScrollBars");
			}
			if (base.IsSet(1048576))
			{
				base.ViewState.Remove("Wrap");
			}
			base.Reset();
		}

		// Token: 0x040022FF RID: 8959
		private const int PROP_BACKIMAGEURL = 65536;

		// Token: 0x04002300 RID: 8960
		private const int PROP_DIRECTION = 131072;

		// Token: 0x04002301 RID: 8961
		private const int PROP_HORIZONTALALIGN = 262144;

		// Token: 0x04002302 RID: 8962
		private const int PROP_SCROLLBARS = 524288;

		// Token: 0x04002303 RID: 8963
		private const int PROP_WRAP = 1048576;

		// Token: 0x04002304 RID: 8964
		private const string STR_BACKIMAGEURL = "BackImageUrl";

		// Token: 0x04002305 RID: 8965
		private const string STR_DIRECTION = "Direction";

		// Token: 0x04002306 RID: 8966
		private const string STR_HORIZONTALALIGN = "HorizontalAlign";

		// Token: 0x04002307 RID: 8967
		private const string STR_SCROLLBARS = "ScrollBars";

		// Token: 0x04002308 RID: 8968
		private const string STR_WRAP = "Wrap";
	}
}

using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Creates a control that displays an image on a page. When a hot spot region defined within the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control is clicked, the control either generates a postback to the server or navigates to a specified URL.</summary>
	// Token: 0x02000444 RID: 1092
	[DefaultEvent("Click")]
	[DefaultProperty("HotSpots")]
	[ParseChildren(true, "HotSpots")]
	[SupportsEventValidation]
	public class ImageMap : Image, IPostBackEventHandler
	{
		/// <summary>Gets or sets a value indicating whether the control can respond to user interaction.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is to respond to user clicks; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x060034EE RID: 13550 RVA: 0x000AAEE9 File Offset: 0x000A90E9
		// (set) Token: 0x060034EF RID: 13551 RVA: 0x000AAEF1 File Offset: 0x000A90F1
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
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

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.HotSpot" /> objects that represents the defined hot spot regions in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.HotSpotCollection" /> object that represents the defined hot spot regions in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control.</returns>
		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x060034F0 RID: 13552 RVA: 0x000ABDBF File Offset: 0x000A9FBF
		[WebCategory("Behavior")]
		[WebSysDescription("ImageMap_HotSpots")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public HotSpotCollection HotSpots
		{
			get
			{
				if (this._hotSpots == null)
				{
					this._hotSpots = new HotSpotCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._hotSpots).TrackViewState();
					}
				}
				return this._hotSpots;
			}
		}

		/// <summary>Gets or sets the default behavior for the <see cref="T:System.Web.UI.WebControls.HotSpot" /> objects of an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control when the <see cref="T:System.Web.UI.WebControls.HotSpot" /> objects are clicked.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HotSpotMode" /> enumeration values. The default is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified type is not one of the <see cref="T:System.Web.UI.WebControls.HotSpotMode" /> enumeration values. </exception>
		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x060034F1 RID: 13553 RVA: 0x000ABDF0 File Offset: 0x000A9FF0
		// (set) Token: 0x060034F2 RID: 13554 RVA: 0x000ABE19 File Offset: 0x000AA019
		[WebCategory("Behavior")]
		[DefaultValue(HotSpotMode.NotSet)]
		[WebSysDescription("HotSpot_HotSpotMode")]
		public virtual HotSpotMode HotSpotMode
		{
			get
			{
				object obj = this.ViewState["HotSpotMode"];
				if (obj != null)
				{
					return (HotSpotMode)obj;
				}
				return HotSpotMode.NotSet;
			}
			set
			{
				if (value < HotSpotMode.NotSet || value > HotSpotMode.Inactive)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["HotSpotMode"] = value;
			}
		}

		/// <summary>Gets or sets the target window or frame that displays the Web page content linked to when the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control is clicked.</summary>
		/// <returns>The target window or frame that displays the specified Web page when the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control is clicked. Values must begin with a letter in the range of A through Z (case-insensitive), except for the following special values, which begin with an underscore: 
		///             <see langword="_blank " />
		///           Renders the content in a new window without frames. 
		///             <see langword="_parent " />
		///           Renders the content in the immediate frameset parent. 
		///             <see langword="_search" />
		///           Renders the content in the search pane.
		///             <see langword="_self " />
		///           Renders the content in the frame with focus. 
		///             <see langword="_top " />
		///           Renders the content in the full window without frames. Check your browser documentation to determine if the <see langword="_search" /> value is supported.  For example, Microsoft Internet Explorer 5.0 and later support the <see langword="_search" /> target value.The default value is an empty string ("").</returns>
		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x060034F3 RID: 13555 RVA: 0x000ABE44 File Offset: 0x000AA044
		// (set) Token: 0x060034F4 RID: 13556 RVA: 0x000ABE71 File Offset: 0x000AA071
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("HotSpot_Target")]
		public virtual string Target
		{
			get
			{
				object obj = this.ViewState["Target"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		/// <summary>Occurs when a <see cref="T:System.Web.UI.WebControls.HotSpot" /> object in an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control is clicked.</summary>
		// Token: 0x140000AB RID: 171
		// (add) Token: 0x060034F5 RID: 13557 RVA: 0x000ABE84 File Offset: 0x000AA084
		// (remove) Token: 0x060034F6 RID: 13558 RVA: 0x000ABE97 File Offset: 0x000AA097
		[Category("Action")]
		[WebSysDescription("ImageMap_Click")]
		public event ImageMapEventHandler Click
		{
			add
			{
				base.Events.AddHandler(ImageMap.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ImageMap.EventClick, value);
			}
		}

		/// <summary>Adds the HTML attributes and styles of an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control to be rendered to the specified <see cref="T:System.Web.UI.HtmlTextWriter" />.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x060034F7 RID: 13559 RVA: 0x000ABEAA File Offset: 0x000AA0AA
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (this._hasHotSpots)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Usemap, "#ImageMap" + this.ClientID, false);
			}
		}

		/// <summary>Restores view-state information for the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control from a previous page request that was saved by the <see cref="M:System.Web.UI.WebControls.ImageMap.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control to restore. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="savedState" /> is not a valid <see cref="P:System.Web.UI.Control.ViewState" />.</exception>
		// Token: 0x060034F8 RID: 13560 RVA: 0x000ABED4 File Offset: 0x000AA0D4
		protected override void LoadViewState(object savedState)
		{
			object obj = null;
			object[] array = null;
			if (savedState != null)
			{
				array = (object[])savedState;
				if (array.Length != 2)
				{
					throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
				}
				obj = array[0];
			}
			base.LoadViewState(obj);
			if (array != null && array[1] != null)
			{
				((IStateManager)this.HotSpots).LoadViewState(array[1]);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.ImageMap.Click" /> event for the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control.</summary>
		/// <param name="e">An argument of type <see cref="T:System.Web.UI.WebControls.ImageMapEventArgs" /> that contains the event data. </param>
		// Token: 0x060034F9 RID: 13561 RVA: 0x000ABF28 File Offset: 0x000AA128
		protected virtual void OnClick(ImageMapEventArgs e)
		{
			ImageMapEventHandler imageMapEventHandler = (ImageMapEventHandler)base.Events[ImageMap.EventClick];
			if (imageMapEventHandler != null)
			{
				imageMapEventHandler(this, e);
			}
		}

		/// <summary>Sends the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control content to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object, which writes the content to render on the client.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object that receives the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control content. </param>
		// Token: 0x060034FA RID: 13562 RVA: 0x000ABF58 File Offset: 0x000AA158
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Enabled && !base.IsEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			this._hasHotSpots = this._hotSpots != null && this._hotSpots.Count > 0;
			base.Render(writer);
			if (this._hasHotSpots)
			{
				string text = "ImageMap" + this.ClientID;
				writer.AddAttribute(HtmlTextWriterAttribute.Name, text);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
				writer.RenderBeginTag(HtmlTextWriterTag.Map);
				HotSpotMode hotSpotMode = this.HotSpotMode;
				if (hotSpotMode == HotSpotMode.NotSet)
				{
					hotSpotMode = HotSpotMode.Navigate;
				}
				int num = 0;
				string target = this.Target;
				foreach (object obj in this._hotSpots)
				{
					HotSpot hotSpot = (HotSpot)obj;
					writer.AddAttribute(HtmlTextWriterAttribute.Shape, hotSpot.MarkupName, false);
					writer.AddAttribute(HtmlTextWriterAttribute.Coords, hotSpot.GetCoordinates());
					HotSpotMode hotSpotMode2 = hotSpot.HotSpotMode;
					if (hotSpotMode2 == HotSpotMode.NotSet)
					{
						hotSpotMode2 = hotSpotMode;
					}
					if (hotSpotMode2 == HotSpotMode.PostBack)
					{
						if (this.Page != null)
						{
							this.Page.VerifyRenderingInServerForm(this);
						}
						if (this.RenderingCompatibility < VersionUtil.Framework40 || base.IsEnabled)
						{
							string text2 = num.ToString(CultureInfo.InvariantCulture);
							writer.AddAttribute(HtmlTextWriterAttribute.Href, this.Page.ClientScript.GetPostBackClientHyperlink(this, text2, true));
						}
					}
					else if (hotSpotMode2 == HotSpotMode.Navigate)
					{
						if (this.RenderingCompatibility < VersionUtil.Framework40 || base.IsEnabled)
						{
							string text3 = base.ResolveClientUrl(hotSpot.NavigateUrl);
							writer.AddAttribute(HtmlTextWriterAttribute.Href, text3);
						}
						string text4 = hotSpot.Target;
						if (text4.Length == 0)
						{
							text4 = target;
						}
						if (text4.Length > 0)
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Target, text4);
						}
					}
					else if (hotSpotMode2 == HotSpotMode.Inactive)
					{
						writer.AddAttribute("nohref", "true");
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Title, hotSpot.AlternateText);
					writer.AddAttribute(HtmlTextWriterAttribute.Alt, hotSpot.AlternateText);
					string accessKey = hotSpot.AccessKey;
					if (accessKey.Length > 0)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, accessKey);
					}
					int tabIndex = (int)hotSpot.TabIndex;
					if (tabIndex != 0)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, tabIndex.ToString(NumberFormatInfo.InvariantInfo));
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Area);
					writer.RenderEndTag();
					num++;
				}
				writer.RenderEndTag();
			}
		}

		/// <summary>Saves any changes to an <see cref="T:System.Web.UI.WebControls.ImageMap" /> control's view-state that have occurred since the time the page was posted back to the server.</summary>
		/// <returns>Returns the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control's current view state. If there is no view state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x060034FB RID: 13563 RVA: 0x000AC1D0 File Offset: 0x000AA3D0
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = null;
			if (this._hotSpots != null && this._hotSpots.Count > 0)
			{
				obj2 = ((IStateManager)this._hotSpots).SaveViewState();
			}
			if (obj != null || obj2 != null)
			{
				return new object[] { obj, obj2 };
			}
			return null;
		}

		/// <summary>Tracks view-state changes to the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control so they can be stored in the control's <see cref="T:System.Web.UI.StateBag" /> object. This object is accessible through the <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x060034FC RID: 13564 RVA: 0x000AC220 File Offset: 0x000AA420
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._hotSpots != null)
			{
				((IStateManager)this._hotSpots).TrackViewState();
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" />. </summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x060034FD RID: 13565 RVA: 0x000AC23B File Offset: 0x000AA43B
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Raises events for the <see cref="T:System.Web.UI.WebControls.ImageMap" /> control when a form is posted back to the server.</summary>
		/// <param name="eventArgument">The argument for the event.</param>
		// Token: 0x060034FE RID: 13566 RVA: 0x000AC244 File Offset: 0x000AA444
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			string text = null;
			if (eventArgument != null && this._hotSpots != null)
			{
				int num = int.Parse(eventArgument, CultureInfo.InvariantCulture);
				if (num >= 0 && num < this._hotSpots.Count)
				{
					HotSpot hotSpot = this._hotSpots[num];
					HotSpotMode hotSpotMode = hotSpot.HotSpotMode;
					if (hotSpotMode == HotSpotMode.NotSet)
					{
						hotSpotMode = this.HotSpotMode;
					}
					if (hotSpotMode == HotSpotMode.PostBack)
					{
						text = hotSpot.PostBackValue;
					}
				}
			}
			if (text != null)
			{
				this.OnClick(new ImageMapEventArgs(text));
			}
		}

		// Token: 0x040021B1 RID: 8625
		private static readonly object EventClick = new object();

		// Token: 0x040021B2 RID: 8626
		private bool _hasHotSpots;

		// Token: 0x040021B3 RID: 8627
		private HotSpotCollection _hotSpots;
	}
}

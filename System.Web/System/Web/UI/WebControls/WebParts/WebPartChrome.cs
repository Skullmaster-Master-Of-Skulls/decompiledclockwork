using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Enables developers to override the rendering for only the selected sections of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server controls in a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone.</summary>
	// Token: 0x02000580 RID: 1408
	public class WebPartChrome
	{
		/// <summary>Initializes a new instance of the control.</summary>
		/// <param name="zone">The associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> control.</param>
		/// <param name="manager">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control on the current page. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="zone" /> is <see langword="null" />.</exception>
		// Token: 0x06004750 RID: 18256 RVA: 0x000EA5D8 File Offset: 0x000E87D8
		public WebPartChrome(WebPartZoneBase zone, WebPartManager manager)
		{
			if (zone == null)
			{
				throw new ArgumentNullException("zone");
			}
			this._zone = zone;
			this._page = zone.Page;
			this._designMode = zone.DesignMode;
			this._manager = manager;
			if (this._designMode)
			{
				this._personalizationEnabled = true;
			}
			else
			{
				this._personalizationEnabled = manager != null && manager.Personalization.IsModifiable;
			}
			if (manager != null)
			{
				this._personalizationScope = manager.Personalization.Scope;
				return;
			}
			this._personalizationScope = PersonalizationScope.Shared;
		}

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x06004751 RID: 18257 RVA: 0x000EA663 File Offset: 0x000E8863
		private WebPartConnectionCollection Connections
		{
			get
			{
				if (this._connections == null)
				{
					this._connections = this._manager.Connections;
				}
				return this._connections;
			}
		}

		/// <summary>Gets a value that indicates whether controls can be dragged into and out of the zone.</summary>
		/// <returns>A Boolean value that indicates whether controls can be dragged.</returns>
		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x06004752 RID: 18258 RVA: 0x000EA684 File Offset: 0x000E8884
		protected bool DragDropEnabled
		{
			get
			{
				return this.Zone.DragDropEnabled;
			}
		}

		/// <summary>Gets a reference to the current <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> instance.</summary>
		/// <returns>A reference to the current <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> on the Web page.</returns>
		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x06004753 RID: 18259 RVA: 0x000EA691 File Offset: 0x000E8891
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._manager;
			}
		}

		/// <summary>Gets a reference to the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zone.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> that is associated with the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" />.</returns>
		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x06004754 RID: 18260 RVA: 0x000EA699 File Offset: 0x000E8899
		protected WebPartZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x000EA6A4 File Offset: 0x000E88A4
		private Style CreateChromeStyleNoBorder(Style partChromeStyle)
		{
			Style style = new Style();
			style.CopyFrom(this.Zone.PartChromeStyle);
			if (style.BorderStyle != BorderStyle.NotSet)
			{
				style.BorderStyle = BorderStyle.NotSet;
			}
			if (style.BorderWidth != Unit.Empty)
			{
				style.BorderWidth = Unit.Empty;
			}
			if (style.BorderColor != Color.Empty)
			{
				style.BorderColor = Color.Empty;
			}
			return style;
		}

		// Token: 0x06004756 RID: 18262 RVA: 0x000EA714 File Offset: 0x000E8914
		private Style CreateChromeStyleWithBorder(Style partChromeStyle)
		{
			Style style = new Style();
			style.CopyFrom(partChromeStyle);
			if (style.BorderStyle == BorderStyle.NotSet)
			{
				style.BorderStyle = BorderStyle.Solid;
			}
			if (style.BorderWidth == Unit.Empty)
			{
				style.BorderWidth = Unit.Pixel(1);
			}
			if (style.BorderColor == Color.Empty)
			{
				style.BorderColor = Color.Black;
			}
			return style;
		}

		// Token: 0x06004757 RID: 18263 RVA: 0x000EA77C File Offset: 0x000E897C
		private Style CreateTitleTextStyle(Style partTitleStyle)
		{
			Style style = new Style();
			if (partTitleStyle.ForeColor != Color.Empty)
			{
				style.ForeColor = partTitleStyle.ForeColor;
			}
			style.Font.CopyFrom(partTitleStyle.Font);
			return style;
		}

		// Token: 0x06004758 RID: 18264 RVA: 0x000EA7C0 File Offset: 0x000E89C0
		private Style CreateTitleStyleWithoutFontOrAlign(Style partTitleStyle)
		{
			Style style = new Style();
			style.CopyFrom(partTitleStyle);
			style.Font.Reset();
			if (style.ForeColor != Color.Empty)
			{
				style.ForeColor = Color.Empty;
			}
			return style;
		}

		/// <summary>Creates the style object that supplies style attributes for each <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control rendered by the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" /> object.</summary>
		/// <param name="webPart">The control that is currently being rendered. </param>
		/// <param name="chromeType">The type of chrome for a particular control; one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" />  enumeration values.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for the <paramref name="webPart" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="chromeType" /> is not one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" />  enumeration values.</exception>
		// Token: 0x06004759 RID: 18265 RVA: 0x000EA804 File Offset: 0x000E8A04
		protected virtual Style CreateWebPartChromeStyle(WebPart webPart, PartChromeType chromeType)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (chromeType < PartChromeType.Default || chromeType > PartChromeType.BorderOnly)
			{
				throw new ArgumentOutOfRangeException("chromeType");
			}
			Style style;
			if (chromeType == PartChromeType.BorderOnly || chromeType == PartChromeType.TitleAndBorder)
			{
				if (this._chromeStyleWithBorder == null)
				{
					this._chromeStyleWithBorder = this.CreateChromeStyleWithBorder(this.Zone.PartChromeStyle);
				}
				style = this._chromeStyleWithBorder;
			}
			else
			{
				if (this._chromeStyleNoBorder == null)
				{
					this._chromeStyleNoBorder = this.CreateChromeStyleNoBorder(this.Zone.PartChromeStyle);
				}
				style = this._chromeStyleNoBorder;
			}
			if (this.WebPartManager != null && webPart == this.WebPartManager.SelectedWebPart)
			{
				Style style2 = new Style();
				style2.CopyFrom(style);
				style2.CopyFrom(this.Zone.SelectedPartChromeStyle);
				return style2;
			}
			return style;
		}

		// Token: 0x0600475A RID: 18266 RVA: 0x000EA8C0 File Offset: 0x000E8AC0
		private string GenerateDescriptionText(WebPart webPart)
		{
			string text = webPart.DisplayTitle;
			string description = webPart.Description;
			if (!string.IsNullOrEmpty(description))
			{
				text = text + " - " + description;
			}
			return text;
		}

		// Token: 0x0600475B RID: 18267 RVA: 0x000EA8F4 File Offset: 0x000E8AF4
		private string GenerateTitleText(WebPart webPart)
		{
			string text = webPart.DisplayTitle;
			string subtitle = webPart.Subtitle;
			if (!string.IsNullOrEmpty(subtitle))
			{
				text = text + " - " + subtitle;
			}
			return text;
		}

		/// <summary>Gets the client ID for the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" /> object as rendered in a Web page.</summary>
		/// <param name="webPart">The control currently being rendered. </param>
		/// <returns>A string that contains the client ID for the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x0600475C RID: 18268 RVA: 0x000EA925 File Offset: 0x000E8B25
		protected string GetWebPartChromeClientID(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			return webPart.WholePartID;
		}

		/// <summary>Gets the client ID for the table cell that contains the title for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <param name="webPart">The control currently being rendered. </param>
		/// <returns>A string that contains the client ID for the title of the <paramref name="webPart" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x0600475D RID: 18269 RVA: 0x000EA93B File Offset: 0x000E8B3B
		protected string GetWebPartTitleClientID(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			return webPart.TitleBarID;
		}

		/// <summary>Gets a collection of verbs that should be rendered with a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <param name="webPart">The control currently being rendered. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" /> containing all the verbs that should be rendered with <paramref name="webPart" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x0600475E RID: 18270 RVA: 0x000EA951 File Offset: 0x000E8B51
		protected virtual WebPartVerbCollection GetWebPartVerbs(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			return this.Zone.VerbsForWebPart(webPart);
		}

		/// <summary>Excludes specific verbs from being rendered, based on criteria provided by a developer.</summary>
		/// <param name="verbs">The collection of all verbs associated with the control referenced in the <paramref name="webPart" /> parameter. </param>
		/// <param name="webPart">The control currently being rendered. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" /> containing all verbs associated with the <paramref name="webPart" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="verbs" /> collection is <see langword="null" />.- or -<see langword="" />
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		// Token: 0x0600475F RID: 18271 RVA: 0x000EA970 File Offset: 0x000E8B70
		protected virtual WebPartVerbCollection FilterWebPartVerbs(WebPartVerbCollection verbs, WebPart webPart)
		{
			if (verbs == null)
			{
				throw new ArgumentNullException("verbs");
			}
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			WebPartVerbCollection webPartVerbCollection = new WebPartVerbCollection();
			foreach (object obj in verbs)
			{
				WebPartVerb webPartVerb = (WebPartVerb)obj;
				if (this.ShouldRenderVerb(webPartVerb, webPart))
				{
					webPartVerbCollection.Add(webPartVerb);
				}
			}
			return webPartVerbCollection;
		}

		// Token: 0x06004760 RID: 18272 RVA: 0x000EA9F4 File Offset: 0x000E8BF4
		private void RegisterStyle(Style style)
		{
			if (!style.IsEmpty)
			{
				string clientID = this.Zone.ClientID;
				string text = "_";
				int cssStyleIndex = this._cssStyleIndex;
				this._cssStyleIndex = cssStyleIndex + 1;
				string text2 = clientID + text + cssStyleIndex.ToString(NumberFormatInfo.InvariantInfo);
				this._page.Header.StyleSheet.CreateStyleRule(style, this.Zone, "." + text2);
				style.SetRegisteredCssClass(text2);
			}
		}

		/// <summary>Performs tasks that must be done prior to rendering <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
		// Token: 0x06004761 RID: 18273 RVA: 0x000EAA6C File Offset: 0x000E8C6C
		public virtual void PerformPreRender()
		{
			if (this._page != null && this._page.SupportsStyleSheets)
			{
				Style partChromeStyle = this.Zone.PartChromeStyle;
				Style partTitleStyle = this.Zone.PartTitleStyle;
				this._chromeStyleWithBorder = this.CreateChromeStyleWithBorder(partChromeStyle);
				this.RegisterStyle(this._chromeStyleWithBorder);
				this._chromeStyleNoBorder = this.CreateChromeStyleNoBorder(partChromeStyle);
				this.RegisterStyle(this._chromeStyleNoBorder);
				this._titleTextStyle = this.CreateTitleTextStyle(partTitleStyle);
				this.RegisterStyle(this._titleTextStyle);
				this._titleStyleWithoutFontOrAlign = this.CreateTitleStyleWithoutFontOrAlign(partTitleStyle);
				this.RegisterStyle(this._titleStyleWithoutFontOrAlign);
				if (this.Zone.RenderClientScript && this.Zone.WebPartVerbRenderMode == WebPartVerbRenderMode.Menu && this.Zone.Menu != null)
				{
					this.Zone.Menu.RegisterStyles();
				}
			}
		}

		/// <summary>Renders the main content area of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control, excluding the header and footer.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the <paramref name="webPart" /> content. </param>
		/// <param name="webPart">The control currently being rendered. </param>
		// Token: 0x06004762 RID: 18274 RVA: 0x000EAB48 File Offset: 0x000E8D48
		protected virtual void RenderPartContents(HtmlTextWriter writer, WebPart webPart)
		{
			if (!string.IsNullOrEmpty(webPart.ConnectErrorMessage))
			{
				if (!this.Zone.ErrorStyle.IsEmpty)
				{
					this.Zone.ErrorStyle.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.WriteEncodedText(webPart.ConnectErrorMessage);
				writer.RenderEndTag();
				return;
			}
			webPart.RenderControl(writer);
		}

		// Token: 0x06004763 RID: 18275 RVA: 0x000EABB0 File Offset: 0x000E8DB0
		private void RenderTitleBar(HtmlTextWriter writer, WebPart webPart)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			int num = 1;
			bool showTitleIcons = this.Zone.ShowTitleIcons;
			string text = null;
			if (showTitleIcons)
			{
				text = webPart.TitleIconImageUrl;
				if (!string.IsNullOrEmpty(text))
				{
					num++;
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					this.RenderTitleIcon(writer, webPart);
					writer.RenderEndTag();
				}
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			TableItemStyle partTitleStyle = this.Zone.PartTitleStyle;
			if (!partTitleStyle.Wrap)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
			}
			HorizontalAlign horizontalAlign = partTitleStyle.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(HorizontalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Align, converter.ConvertToString(horizontalAlign).ToLower(CultureInfo.InvariantCulture));
			}
			VerticalAlign verticalAlign = partTitleStyle.VerticalAlign;
			if (verticalAlign != VerticalAlign.NotSet)
			{
				TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(VerticalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, converter2.ConvertToString(verticalAlign).ToLower(CultureInfo.InvariantCulture));
			}
			if (this.Zone.RenderClientScript)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.GetWebPartTitleClientID(webPart));
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (showTitleIcons && !string.IsNullOrEmpty(text))
			{
				writer.Write("&nbsp;");
			}
			this.RenderTitleText(writer, webPart);
			writer.RenderEndTag();
			this.RenderVerbsInTitleBar(writer, webPart, num);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06004764 RID: 18276 RVA: 0x000EAD3E File Offset: 0x000E8F3E
		private void RenderTitleIcon(HtmlTextWriter writer, WebPart webPart)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, this.Zone.ResolveClientUrl(webPart.TitleIconImageUrl));
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, this.GenerateDescriptionText(webPart));
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
		}

		// Token: 0x06004765 RID: 18277 RVA: 0x000EAD78 File Offset: 0x000E8F78
		private void RenderTitleText(HtmlTextWriter writer, WebPart webPart)
		{
			if (this._titleTextStyle == null)
			{
				this._titleTextStyle = this.CreateTitleTextStyle(this.Zone.PartTitleStyle);
			}
			if (!this._titleTextStyle.IsEmpty)
			{
				this._titleTextStyle.AddAttributesToRender(writer, this.Zone);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Title, this.GenerateDescriptionText(webPart), true);
			string titleUrl = webPart.TitleUrl;
			string text = this.GenerateTitleText(webPart);
			if (!string.IsNullOrEmpty(titleUrl) && !this.DragDropEnabled)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Href, this.Zone.ResolveClientUrl(titleUrl));
				writer.RenderBeginTag(HtmlTextWriterTag.A);
			}
			else
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			writer.WriteEncodedText(text);
			writer.RenderEndTag();
			writer.Write("&nbsp;");
		}

		// Token: 0x06004766 RID: 18278 RVA: 0x000EAE30 File Offset: 0x000E9030
		private void RenderVerb(HtmlTextWriter writer, WebPart webPart, WebPartVerb verb)
		{
			bool flag = this.Zone.IsEnabled && verb.Enabled;
			ButtonType titleBarVerbButtonType = this.Zone.TitleBarVerbButtonType;
			WebControl webControl;
			if (verb == this.Zone.HelpVerb)
			{
				string text = this.Zone.ResolveClientUrl(webPart.HelpUrl);
				if (titleBarVerbButtonType == ButtonType.Button)
				{
					ZoneButton zoneButton = new ZoneButton(this.Zone, null);
					if (flag)
					{
						if (this.Zone.RenderClientScript)
						{
							zoneButton.OnClientClick = string.Concat(new string[]
							{
								"__wpm.ShowHelp('",
								Util.QuoteJScriptString(text),
								"', ",
								((int)webPart.HelpMode).ToString(CultureInfo.InvariantCulture),
								");return;"
							});
						}
						else if (webPart.HelpMode != WebPartHelpMode.Navigate)
						{
							zoneButton.OnClientClick = "window.open('" + Util.QuoteJScriptString(text) + "', '_blank', 'scrollbars=yes,resizable=yes,status=no,toolbar=no,menubar=no,location=no');return;";
						}
						else
						{
							zoneButton.OnClientClick = "window.location.href='" + Util.QuoteJScriptString(text) + "';return;";
						}
					}
					zoneButton.Text = verb.Text;
					webControl = zoneButton;
				}
				else
				{
					HyperLink hyperLink = new HyperLink();
					switch (webPart.HelpMode)
					{
					case WebPartHelpMode.Modal:
						if (this.Zone.RenderClientScript)
						{
							hyperLink.NavigateUrl = "javascript:__wpm.ShowHelp('" + Util.QuoteJScriptString(text) + "', 0)";
							goto IL_017E;
						}
						break;
					case WebPartHelpMode.Modeless:
						break;
					case WebPartHelpMode.Navigate:
						hyperLink.NavigateUrl = text;
						goto IL_017E;
					default:
						goto IL_017E;
					}
					hyperLink.NavigateUrl = text;
					hyperLink.Target = "_blank";
					IL_017E:
					hyperLink.Text = verb.Text;
					if (titleBarVerbButtonType == ButtonType.Image)
					{
						hyperLink.ImageUrl = verb.ImageUrl;
					}
					webControl = hyperLink;
				}
			}
			else if (verb == this.Zone.ExportVerb)
			{
				string exportUrl = this._manager.GetExportUrl(webPart);
				if (titleBarVerbButtonType == ButtonType.Button)
				{
					ZoneButton zoneButton2 = new ZoneButton(this.Zone, string.Empty);
					zoneButton2.Text = verb.Text;
					if (flag)
					{
						if (webPart.ExportMode == WebPartExportMode.All && this._personalizationScope == PersonalizationScope.User)
						{
							if (this.Zone.RenderClientScript)
							{
								zoneButton2.OnClientClick = "__wpm.ExportWebPart('" + Util.QuoteJScriptString(exportUrl) + "', true, false);return false;";
							}
							else
							{
								zoneButton2.OnClientClick = "if(__wpmExportWarning.length == 0 || confirm(__wpmExportWarning)){window.location='" + Util.QuoteJScriptString(exportUrl) + "';}return false;";
							}
						}
						else
						{
							zoneButton2.OnClientClick = "window.location='" + Util.QuoteJScriptString(exportUrl) + "';return false;";
						}
					}
					webControl = zoneButton2;
				}
				else
				{
					HyperLink hyperLink2 = new HyperLink();
					hyperLink2.Text = verb.Text;
					if (titleBarVerbButtonType == ButtonType.Image)
					{
						hyperLink2.ImageUrl = verb.ImageUrl;
					}
					hyperLink2.NavigateUrl = exportUrl;
					if (webPart.ExportMode == WebPartExportMode.All)
					{
						if (this.Zone.RenderClientScript)
						{
							hyperLink2.Attributes.Add("onclick", "return __wpm.ExportWebPart('', true, true)");
						}
						else
						{
							string text2 = "return (__wpmExportWarning.length == 0 || confirm(__wpmExportWarning))";
							hyperLink2.Attributes.Add("onclick", text2);
						}
					}
					webControl = hyperLink2;
				}
			}
			else
			{
				string eventArgument = verb.GetEventArgument(webPart.ID);
				string clientClickHandler = verb.ClientClickHandler;
				if (titleBarVerbButtonType == ButtonType.Button)
				{
					ZoneButton zoneButton3 = new ZoneButton(this.Zone, eventArgument);
					zoneButton3.Text = verb.Text;
					if (!string.IsNullOrEmpty(clientClickHandler) && flag)
					{
						zoneButton3.OnClientClick = clientClickHandler;
					}
					webControl = zoneButton3;
				}
				else
				{
					ZoneLinkButton zoneLinkButton = new ZoneLinkButton(this.Zone, eventArgument);
					zoneLinkButton.Text = verb.Text;
					if (titleBarVerbButtonType == ButtonType.Image)
					{
						zoneLinkButton.ImageUrl = verb.ImageUrl;
					}
					if (!string.IsNullOrEmpty(clientClickHandler) && flag)
					{
						zoneLinkButton.OnClientClick = clientClickHandler;
					}
					webControl = zoneLinkButton;
				}
				if (this._manager != null && flag)
				{
					if (verb == this.Zone.CloseVerb)
					{
						ProviderConnectionPointCollection providerConnectionPoints = this._manager.GetProviderConnectionPoints(webPart);
						if (providerConnectionPoints != null && providerConnectionPoints.Count > 0 && this.Connections.ContainsProvider(webPart))
						{
							string text3 = "if (__wpmCloseProviderWarning.length >= 0 && !confirm(__wpmCloseProviderWarning)) { return false; }";
							webControl.Attributes.Add("onclick", text3);
						}
					}
					else if (verb == this.Zone.DeleteVerb)
					{
						string text4 = "if (__wpmDeleteWarning.length >= 0 && !confirm(__wpmDeleteWarning)) { return false; }";
						webControl.Attributes.Add("onclick", text4);
					}
				}
			}
			webControl.ApplyStyle(this.Zone.TitleBarVerbStyle);
			webControl.ToolTip = string.Format(CultureInfo.CurrentCulture, verb.Description, new object[] { webPart.DisplayTitle });
			webControl.Enabled = verb.Enabled;
			webControl.Page = this._page;
			webControl.RenderControl(writer);
		}

		// Token: 0x06004767 RID: 18279 RVA: 0x000EB29C File Offset: 0x000E949C
		private void RenderVerbs(HtmlTextWriter writer, WebPart webPart, WebPartVerbCollection verbs)
		{
			if (verbs == null)
			{
				throw new ArgumentNullException("verbs");
			}
			WebPartVerb webPartVerb = null;
			foreach (object obj in verbs)
			{
				WebPartVerb webPartVerb2 = (WebPartVerb)obj;
				if (webPartVerb != null && (this.VerbRenderedAsLinkButton(webPartVerb2) || this.VerbRenderedAsLinkButton(webPartVerb)))
				{
					writer.Write("&nbsp;");
				}
				this.RenderVerb(writer, webPart, webPartVerb2);
				webPartVerb = webPartVerb2;
			}
		}

		// Token: 0x06004768 RID: 18280 RVA: 0x000EB324 File Offset: 0x000E9524
		private void RenderVerbsInTitleBar(HtmlTextWriter writer, WebPart webPart, int colspan)
		{
			WebPartVerbCollection webPartVerbCollection = this.GetWebPartVerbs(webPart);
			webPartVerbCollection = this.FilterWebPartVerbs(webPartVerbCollection, webPart);
			if (webPartVerbCollection != null && webPartVerbCollection.Count > 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
				colspan++;
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (this.Zone.RenderClientScript && this.Zone.WebPartVerbRenderMode == WebPartVerbRenderMode.Menu && this.Zone.Menu != null)
				{
					if (this._designMode)
					{
						this.Zone.Menu.Render(writer, webPart.WholePartID + "Verbs");
					}
					else
					{
						this.Zone.Menu.Render(writer, webPartVerbCollection, webPart.WholePartID + "Verbs", webPart, this.WebPartManager);
					}
				}
				else
				{
					this.RenderVerbs(writer, webPart, webPartVerbCollection);
				}
				writer.RenderEndTag();
			}
		}

		/// <summary>Renders a complete <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control with all its sections.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the <paramref name="webPart" /> content. </param>
		/// <param name="webPart">The control currently being rendered. </param>
		/// <exception cref="T:System.ArgumentNullException">The control that <paramref name="webPart" /> refers to is <see langword="null" />. </exception>
		// Token: 0x06004769 RID: 18281 RVA: 0x000EB3FC File Offset: 0x000E95FC
		public virtual void RenderWebPart(HtmlTextWriter writer, WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			bool flag = this.Zone.LayoutOrientation == Orientation.Vertical;
			PartChromeType effectiveChromeType = this.Zone.GetEffectiveChromeType(webPart);
			Style style = this.CreateWebPartChromeStyle(webPart, effectiveChromeType);
			if (!style.IsEmpty)
			{
				style.AddAttributesToRender(writer, this.Zone);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "2");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			if (flag)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			}
			else if (webPart.ChromeState != PartChromeState.Minimized)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			}
			if (this.Zone.RenderClientScript)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.GetWebPartChromeClientID(webPart));
			}
			if (!this._designMode && webPart.Hidden && this.WebPartManager != null && !this.WebPartManager.DisplayMode.ShowHiddenWebParts)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (effectiveChromeType == PartChromeType.TitleOnly || effectiveChromeType == PartChromeType.TitleAndBorder)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				if (this._titleStyleWithoutFontOrAlign == null)
				{
					this._titleStyleWithoutFontOrAlign = this.CreateTitleStyleWithoutFontOrAlign(this.Zone.PartTitleStyle);
				}
				if (!this._titleStyleWithoutFontOrAlign.IsEmpty)
				{
					this._titleStyleWithoutFontOrAlign.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderTitleBar(writer, webPart);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			if (webPart.ChromeState == PartChromeState.Minimized)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (!flag)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			}
			Style partStyle = this.Zone.PartStyle;
			if (!partStyle.IsEmpty)
			{
				partStyle.AddAttributesToRender(writer, this.Zone);
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Padding, this.Zone.PartChromePadding.ToString());
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderPartContents(writer, webPart);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0600476A RID: 18282 RVA: 0x000EB604 File Offset: 0x000E9804
		private bool ShouldRenderVerb(WebPartVerb verb, WebPart webPart)
		{
			if (verb == null)
			{
				return false;
			}
			if (!verb.Visible)
			{
				return false;
			}
			if (verb == this.Zone.CloseVerb && (!this._personalizationEnabled || !webPart.AllowClose || !this.Zone.AllowLayoutChange))
			{
				return false;
			}
			if (verb == this.Zone.ConnectVerb && this.WebPartManager != null)
			{
				if (this.WebPartManager.DisplayMode != WebPartManager.ConnectDisplayMode || webPart == this.WebPartManager.SelectedWebPart || !webPart.AllowConnect)
				{
					return false;
				}
				ConsumerConnectionPointCollection enabledConsumerConnectionPoints = this.WebPartManager.GetEnabledConsumerConnectionPoints(webPart);
				ProviderConnectionPointCollection enabledProviderConnectionPoints = this.WebPartManager.GetEnabledProviderConnectionPoints(webPart);
				if ((enabledConsumerConnectionPoints == null || enabledConsumerConnectionPoints.Count == 0) && (enabledProviderConnectionPoints == null || enabledProviderConnectionPoints.Count == 0))
				{
					return false;
				}
			}
			return (verb != this.Zone.DeleteVerb || (this._personalizationEnabled && this.Zone.AllowLayoutChange && !webPart.IsStatic && (!webPart.IsShared || this._personalizationScope != PersonalizationScope.User) && (this.WebPartManager == null || this.WebPartManager.DisplayMode.AllowPageDesign))) && (verb != this.Zone.EditVerb || this.WebPartManager == null || (this.WebPartManager.DisplayMode == WebPartManager.EditDisplayMode && webPart != this.WebPartManager.SelectedWebPart)) && (verb != this.Zone.HelpVerb || !string.IsNullOrEmpty(webPart.HelpUrl)) && (verb != this.Zone.MinimizeVerb || (this._personalizationEnabled && webPart.ChromeState != PartChromeState.Minimized && webPart.AllowMinimize && this.Zone.AllowLayoutChange)) && (verb != this.Zone.RestoreVerb || (this._personalizationEnabled && webPart.ChromeState != PartChromeState.Normal && this.Zone.AllowLayoutChange)) && (verb != this.Zone.ExportVerb || (this._personalizationEnabled && webPart.ExportMode != WebPartExportMode.None));
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x000EB7EF File Offset: 0x000E99EF
		private bool VerbRenderedAsLinkButton(WebPartVerb verb)
		{
			return this.Zone.TitleBarVerbButtonType == ButtonType.Link || string.IsNullOrEmpty(verb.ImageUrl);
		}

		// Token: 0x040026E7 RID: 9959
		private const string titleSeparator = " - ";

		// Token: 0x040026E8 RID: 9960
		private const string descriptionSeparator = " - ";

		// Token: 0x040026E9 RID: 9961
		private WebPartManager _manager;

		// Token: 0x040026EA RID: 9962
		private WebPartConnectionCollection _connections;

		// Token: 0x040026EB RID: 9963
		private WebPartZoneBase _zone;

		// Token: 0x040026EC RID: 9964
		private Page _page;

		// Token: 0x040026ED RID: 9965
		private bool _designMode;

		// Token: 0x040026EE RID: 9966
		private bool _personalizationEnabled;

		// Token: 0x040026EF RID: 9967
		private PersonalizationScope _personalizationScope;

		// Token: 0x040026F0 RID: 9968
		private Style _chromeStyleWithBorder;

		// Token: 0x040026F1 RID: 9969
		private Style _chromeStyleNoBorder;

		// Token: 0x040026F2 RID: 9970
		private Style _titleTextStyle;

		// Token: 0x040026F3 RID: 9971
		private Style _titleStyleWithoutFontOrAlign;

		// Token: 0x040026F4 RID: 9972
		private int _cssStyleIndex;
	}
}

using System;
using System.Globalization;
using System.Text;
using System.Web.UI.Adapters;
using System.Web.UI.HtmlControls;

namespace System.Web.UI.WebControls.Adapters
{
	/// <summary>Provides the means to modify the behavior of the <see cref="T:System.Web.UI.WebControls.Menu" /> control for specific browsers.</summary>
	// Token: 0x020005C0 RID: 1472
	public class MenuAdapter : WebControlAdapter, IPostBackEventHandler
	{
		/// <summary>Retrieves a strongly typed reference to the <see cref="T:System.Web.UI.WebControls.Menu" /> control associated with this <see cref="T:System.Web.UI.WebControls.Adapters.MenuAdapter" /> object.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Menu" /> control associated with the current <see cref="T:System.Web.UI.WebControls.Adapters.MenuAdapter" /> object.</returns>
		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x06004A9B RID: 19099 RVA: 0x000F7CAF File Offset: 0x000F5EAF
		protected new Menu Control
		{
			get
			{
				return (Menu)base.Control;
			}
		}

		/// <summary>Loads any control state information that was saved by the <see cref="M:System.Web.UI.WebControls.Adapters.MenuAdapter.SaveAdapterControlState" /> method during a previous request to the page.</summary>
		/// <param name="state">An <see cref="T:System.Object" /> in the form of a dictionary that contains the adapter's state information.</param>
		// Token: 0x06004A9C RID: 19100 RVA: 0x000F7CBC File Offset: 0x000F5EBC
		protected internal override void LoadAdapterControlState(object state)
		{
			if (state != null)
			{
				Pair pair = state as Pair;
				if (pair != null)
				{
					base.LoadAdapterViewState(pair.First);
					this._path = (string)pair.Second;
					return;
				}
				base.LoadAdapterViewState(null);
				this._path = state as string;
			}
		}

		// Token: 0x06004A9D RID: 19101 RVA: 0x000F7D08 File Offset: 0x000F5F08
		private string Escape(string path)
		{
			StringBuilder stringBuilder = null;
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < path.Length; i++)
			{
				char c = path[i];
				if (c != '\\')
				{
					if (c != '_')
					{
						num2++;
					}
					else
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder(path.Length + 5);
						}
						if (num2 > 0)
						{
							stringBuilder.Append(path, num, num2);
						}
						stringBuilder.Append("__");
						num = i + 1;
						num2 = 0;
					}
				}
				else if (i + 1 < path.Length && path[i + 1] == '\\')
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(path.Length + 5);
					}
					if (num2 > 0)
					{
						stringBuilder.Append(path, num, num2);
					}
					stringBuilder.Append("\\_\\");
					i++;
					num = i + 1;
					num2 = 0;
				}
				else
				{
					num2++;
				}
			}
			if (stringBuilder == null)
			{
				return path;
			}
			if (num2 > 0)
			{
				stringBuilder.Append(path, num, num2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004A9E RID: 19102 RVA: 0x000F7DFF File Offset: 0x000F5FFF
		private string UnEscape(string path)
		{
			return path.Replace("\\\\", "\\").Replace("\\_\\", "\\\\").Replace("__", "_");
		}

		/// <summary>Registers the associated <see cref="T:System.Web.UI.WebControls.Menu" /> control as one that requires control state.</summary>
		/// <param name="e">The <see cref="T:System.EventArgs" /> data associated with this event.</param>
		// Token: 0x06004A9F RID: 19103 RVA: 0x000F7E2F File Offset: 0x000F602F
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Control.Page.RegisterRequiresControlState(this.Control);
		}

		/// <summary>Handles the <see cref="M:System.Web.UI.Control.OnPreRender(System.EventArgs)" /> method for the associated <see cref="T:System.Web.UI.WebControls.Menu" /> control.</summary>
		/// <param name="e">The <see cref="T:System.EventArgs" /> data associated with this event.</param>
		// Token: 0x06004AA0 RID: 19104 RVA: 0x000F7E4E File Offset: 0x000F604E
		protected internal override void OnPreRender(EventArgs e)
		{
			this.Control.OnPreRender(e, false);
		}

		/// <summary>Saves any changes to the adapter private control state that have occurred since the page was posted back to the server.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the adapter's control state information as a <see cref="T:System.Web.UI.StateBag" />.</returns>
		// Token: 0x06004AA1 RID: 19105 RVA: 0x000F7E60 File Offset: 0x000F6060
		protected internal override object SaveAdapterControlState()
		{
			object obj = base.SaveAdapterViewState();
			if (obj != null)
			{
				return new Pair(obj, this._path);
			}
			if (this._path != null)
			{
				return this._path;
			}
			return null;
		}

		// Token: 0x06004AA2 RID: 19106 RVA: 0x000F7E94 File Offset: 0x000F6094
		private void RenderBreak(HtmlTextWriter writer)
		{
			if (this.Control.Orientation == Orientation.Vertical)
			{
				writer.WriteBreak();
				return;
			}
			writer.Write(' ');
		}

		/// <summary>Adds tag attributes and writes the markup for the opening tag of the control to the output stream emitted to the browser or device.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance containing methods to build and render the device-specific output.</param>
		// Token: 0x06004AA3 RID: 19107 RVA: 0x000F7EB4 File Offset: 0x000F60B4
		protected override void RenderBeginTag(HtmlTextWriter writer)
		{
			Menu control = this.Control;
			if (control.SkipLinkText.Length != 0)
			{
				new HyperLink
				{
					NavigateUrl = "#" + control.ClientID + "_SkipLink",
					ImageUrl = control.SpacerImageUrl,
					Text = control.SkipLinkText,
					Height = Unit.Pixel(1),
					Width = Unit.Pixel(1),
					Page = base.Page
				}.RenderControl(writer);
			}
			this._menuPanel = new Panel();
			this._menuPanel.ID = control.UniqueID;
			this._menuPanel.Page = base.Page;
			MenuItem menuItem;
			if (this._path != null)
			{
				menuItem = control.Items.FindItem(this._path.Split(new char[] { '\\' }), 0);
				this._titleItem = menuItem;
			}
			else
			{
				menuItem = control.RootItem;
			}
			SubMenuStyle subMenuStyle = control.GetSubMenuStyle(menuItem);
			if (!subMenuStyle.IsEmpty)
			{
				if (base.Page != null && base.Page.SupportsStyleSheets)
				{
					string subMenuCssClassName = control.GetSubMenuCssClassName(menuItem);
					if (subMenuCssClassName.Trim().Length > 0)
					{
						this._menuPanel.CssClass = subMenuCssClassName;
					}
				}
				else
				{
					this._menuPanel.ApplyStyle(subMenuStyle);
				}
			}
			this._menuPanel.Width = control.Width;
			this._menuPanel.Height = control.Height;
			this._menuPanel.Enabled = control.IsEnabled;
			this._menuPanel.RenderBeginTag(writer);
		}

		/// <summary>Writes the associated menu items in the associated <see cref="T:System.Web.UI.WebControls.Menu" /> control to the output stream as a series of hyperlinks.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> containing methods to build and render the device-specific output.</param>
		/// <exception cref="T:System.InvalidOperationException">The depth of the current item is more than allowed.-or-The current item is disabled.</exception>
		// Token: 0x06004AA4 RID: 19108 RVA: 0x000F8038 File Offset: 0x000F6238
		protected override void RenderContents(HtmlTextWriter writer)
		{
			Menu control = this.Control;
			int num = 0;
			if (this._titleItem == null)
			{
				num = 1;
				this._path = null;
				foreach (object obj in control.Items)
				{
					MenuItem menuItem = (MenuItem)obj;
					this.RenderItem(writer, menuItem, num++);
					if (control.StaticDisplayLevels > 1 && menuItem.ChildItems.Count > 0)
					{
						this.RenderContentsRecursive(writer, menuItem, 1, control.StaticDisplayLevels);
					}
				}
				return;
			}
			if (this._titleItem.Depth + 1 >= control.MaximumDepth)
			{
				throw new InvalidOperationException(SR.GetString("Menu_InvalidDepth"));
			}
			if (!this._titleItem.IsEnabled)
			{
				throw new InvalidOperationException(SR.GetString("Menu_InvalidNavigation"));
			}
			this.RenderItem(writer, this._titleItem, num++);
			foreach (object obj2 in this._titleItem.ChildItems)
			{
				MenuItem menuItem2 = (MenuItem)obj2;
				this.RenderItem(writer, menuItem2, num++);
			}
			if (base.PageAdapter != null)
			{
				base.PageAdapter.RenderPostBackEvent(writer, control.UniqueID, "u", SR.GetString("MenuAdapter_Up"), SR.GetString("MenuAdapter_UpOneLevel"));
				return;
			}
			new HyperLink
			{
				NavigateUrl = base.Page.ClientScript.GetPostBackClientHyperlink(control, "u"),
				Text = SR.GetString("MenuAdapter_UpOneLevel"),
				Page = base.Page
			}.RenderControl(writer);
		}

		// Token: 0x06004AA5 RID: 19109 RVA: 0x000F8210 File Offset: 0x000F6410
		private void RenderContentsRecursive(HtmlTextWriter writer, MenuItem parentItem, int depth, int maxDepth)
		{
			int num = 1;
			foreach (object obj in parentItem.ChildItems)
			{
				MenuItem menuItem = (MenuItem)obj;
				this.RenderItem(writer, menuItem, num++);
				if (depth + 1 < maxDepth && menuItem.ChildItems.Count > 0)
				{
					this.RenderContentsRecursive(writer, menuItem, depth + 1, maxDepth);
				}
			}
		}

		/// <summary>Creates final markup and writes the markup for the closing tag of the control to the output stream emitted to the browser or device.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance containing methods to build and render the device-specific output.</param>
		// Token: 0x06004AA6 RID: 19110 RVA: 0x000F8294 File Offset: 0x000F6494
		protected override void RenderEndTag(HtmlTextWriter writer)
		{
			this._menuPanel.RenderEndTag(writer);
			if (this.Control.SkipLinkText.Length != 0)
			{
				new HtmlAnchor
				{
					Name = this.Control.ClientID + "_SkipLink",
					Page = base.Page
				}.RenderControl(writer);
			}
		}

		// Token: 0x06004AA7 RID: 19111 RVA: 0x000F82F4 File Offset: 0x000F64F4
		private void RenderExpand(HtmlTextWriter writer, MenuItem item, Menu owner)
		{
			string expandImageUrl = item.GetExpandImageUrl();
			if (expandImageUrl.Length > 0)
			{
				Image image = new Image();
				image.ImageUrl = expandImageUrl;
				image.GenerateEmptyAlternateText = true;
				if (item.Depth < owner.StaticDisplayLevels)
				{
					image.AlternateText = string.Format(CultureInfo.CurrentCulture, owner.StaticPopOutImageTextFormatString, new object[] { item.Text });
				}
				else
				{
					image.AlternateText = string.Format(CultureInfo.CurrentCulture, owner.DynamicPopOutImageTextFormatString, new object[] { item.Text });
				}
				image.ImageAlign = ImageAlign.AbsMiddle;
				image.Page = base.Page;
				image.RenderControl(writer);
				return;
			}
			writer.Write(' ');
			if (item.Depth < owner.StaticDisplayLevels && owner.StaticPopOutImageTextFormatString.Length != 0)
			{
				writer.Write(HttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, owner.StaticPopOutImageTextFormatString, new object[] { item.Text })));
				return;
			}
			if (item.Depth >= owner.StaticDisplayLevels && owner.DynamicPopOutImageTextFormatString.Length != 0)
			{
				writer.Write(HttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, owner.DynamicPopOutImageTextFormatString, new object[] { item.Text })));
				return;
			}
			writer.Write(HttpUtility.HtmlEncode(SR.GetString("MenuAdapter_Expand", new object[] { item.Text })));
		}

		/// <summary>Renders a single menu item as a hyperlink.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> instance containing methods to build and render the device-specific output.</param>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.MenuItem" /> object containing the properties to write to the response stream. </param>
		/// <param name="position">The position of the specified <see cref="T:System.Web.UI.WebControls.MenuItem" /> object in the menu hierarchy.</param>
		// Token: 0x06004AA8 RID: 19112 RVA: 0x000F8458 File Offset: 0x000F6658
		protected internal virtual void RenderItem(HtmlTextWriter writer, MenuItem item, int position)
		{
			Menu control = this.Control;
			MenuItemStyle menuItemStyle = control.GetMenuItemStyle(item);
			string imageUrl = item.ImageUrl;
			int depth = item.Depth;
			int num = depth + 1;
			string toolTip = item.ToolTip;
			string navigateUrl = item.NavigateUrl;
			string text = item.Text;
			bool isEnabled = item.IsEnabled;
			bool selectable = item.Selectable;
			MenuItemCollection childItems = item.ChildItems;
			string text2 = null;
			if (depth < control.StaticDisplayLevels && control.StaticTopSeparatorImageUrl.Length != 0)
			{
				text2 = control.StaticTopSeparatorImageUrl;
			}
			else if (depth >= control.StaticDisplayLevels && control.DynamicTopSeparatorImageUrl.Length != 0)
			{
				text2 = control.DynamicTopSeparatorImageUrl;
			}
			if (text2 != null)
			{
				new Image
				{
					ImageUrl = text2,
					GenerateEmptyAlternateText = true,
					Page = base.Page
				}.RenderControl(writer);
				this.RenderBreak(writer);
			}
			if (menuItemStyle != null && !menuItemStyle.ItemSpacing.IsEmpty && (this._titleItem != null || position != 0))
			{
				this.RenderSpace(writer, menuItemStyle.ItemSpacing, control.Orientation);
			}
			Panel panel = new MenuAdapter.SpanPanel();
			panel.Enabled = isEnabled;
			panel.Page = base.Page;
			if (base.Page != null && base.Page.SupportsStyleSheets)
			{
				string cssClassName = control.GetCssClassName(item, false);
				if (cssClassName.Trim().Length > 0)
				{
					panel.CssClass = cssClassName;
				}
			}
			else if (menuItemStyle != null)
			{
				panel.ApplyStyle(menuItemStyle);
			}
			if (item.ToolTip.Length != 0)
			{
				panel.ToolTip = item.ToolTip;
			}
			panel.RenderBeginTag(writer);
			bool flag = position != 0 && childItems.Count != 0 && num >= control.StaticDisplayLevels && num < control.MaximumDepth;
			if (position != 0 && depth > 0 && control.StaticSubMenuIndent != Unit.Pixel(0) && depth < control.StaticDisplayLevels)
			{
				Image image = new Image();
				image.ImageUrl = control.SpacerImageUrl;
				image.GenerateEmptyAlternateText = true;
				double num2 = control.StaticSubMenuIndent.Value * (double)depth;
				if (num2 < 32767.0)
				{
					image.Width = new Unit(num2, control.StaticSubMenuIndent.Type);
				}
				else
				{
					image.Width = new Unit(32767.0, control.StaticSubMenuIndent.Type);
				}
				image.Height = Unit.Pixel(1);
				image.Page = base.Page;
				image.RenderControl(writer);
			}
			if (imageUrl.Length > 0 && item.NotTemplated())
			{
				Image image2 = new Image();
				image2.ImageUrl = imageUrl;
				if (toolTip.Length != 0)
				{
					image2.AlternateText = toolTip;
				}
				else
				{
					image2.GenerateEmptyAlternateText = true;
				}
				image2.Page = base.Page;
				image2.RenderControl(writer);
				writer.Write(' ');
			}
			bool flag2;
			string text3;
			if (base.Page != null && base.Page.SupportsStyleSheets)
			{
				text3 = control.GetCssClassName(item, true, out flag2);
			}
			else
			{
				text3 = string.Empty;
				flag2 = false;
			}
			if (isEnabled && (flag || selectable))
			{
				string accessKey = control.AccessKey;
				string text4 = (((position == 0 || (position == 1 && depth == 0)) && accessKey.Length != 0) ? accessKey : null);
				if (navigateUrl.Length > 0 && !flag)
				{
					if (base.PageAdapter != null)
					{
						PageAdapter pageAdapter = base.PageAdapter;
						string text5 = control.ResolveClientUrl(navigateUrl);
						bool flag3 = true;
						string @string = SR.GetString("Adapter_GoLabel");
						string text6;
						if (text4 == null)
						{
							if (this._currentAccessKey >= 10)
							{
								text6 = null;
							}
							else
							{
								int num3 = this._currentAccessKey;
								this._currentAccessKey = num3 + 1;
								text6 = num3.ToString(CultureInfo.InvariantCulture);
							}
						}
						else
						{
							text6 = text4;
						}
						pageAdapter.RenderBeginHyperlink(writer, text5, flag3, @string, text6);
						writer.Write(HttpUtility.HtmlEncode(item.FormattedText));
						base.PageAdapter.RenderEndHyperlink(writer);
					}
					else
					{
						HyperLink hyperLink = new HyperLink();
						hyperLink.NavigateUrl = control.ResolveClientUrl(navigateUrl);
						string text7 = item.Target;
						if (string.IsNullOrEmpty(text7))
						{
							text7 = control.Target;
						}
						if (!string.IsNullOrEmpty(text7))
						{
							hyperLink.Target = text7;
						}
						hyperLink.AccessKey = text4;
						hyperLink.Page = base.Page;
						if (writer is Html32TextWriter)
						{
							hyperLink.RenderBeginTag(writer);
							MenuAdapter.SpanPanel spanPanel = new MenuAdapter.SpanPanel();
							spanPanel.Page = base.Page;
							this.RenderStyle(writer, spanPanel, text3, menuItemStyle, flag2);
							spanPanel.RenderBeginTag(writer);
							item.RenderText(writer);
							spanPanel.RenderEndTag(writer);
							hyperLink.RenderEndTag(writer);
						}
						else
						{
							this.RenderStyle(writer, hyperLink, text3, menuItemStyle, flag2);
							hyperLink.RenderBeginTag(writer);
							item.RenderText(writer);
							hyperLink.RenderEndTag(writer);
						}
					}
				}
				else if (base.PageAdapter != null)
				{
					PageAdapter pageAdapter2 = base.PageAdapter;
					string uniqueID = control.UniqueID;
					string text8 = (flag ? 'o' : 'b').ToString() + this.Escape(item.InternalValuePath);
					string string2 = SR.GetString("Adapter_OKLabel");
					string formattedText = item.FormattedText;
					string text9 = null;
					string text10;
					if (text4 == null)
					{
						if (this._currentAccessKey >= 10)
						{
							text10 = null;
						}
						else
						{
							int num3 = this._currentAccessKey;
							this._currentAccessKey = num3 + 1;
							text10 = num3.ToString(CultureInfo.InvariantCulture);
						}
					}
					else
					{
						text10 = text4;
					}
					pageAdapter2.RenderPostBackEvent(writer, uniqueID, text8, string2, formattedText, text9, text10);
					if (flag)
					{
						this.RenderExpand(writer, item, control);
					}
				}
				else
				{
					HyperLink hyperLink2 = new HyperLink();
					hyperLink2.NavigateUrl = base.Page.ClientScript.GetPostBackClientHyperlink(control, (flag ? 'o' : 'b').ToString() + this.Escape(item.InternalValuePath), true);
					hyperLink2.AccessKey = text4;
					hyperLink2.Page = base.Page;
					if (writer is Html32TextWriter)
					{
						hyperLink2.RenderBeginTag(writer);
						MenuAdapter.SpanPanel spanPanel2 = new MenuAdapter.SpanPanel();
						spanPanel2.Page = base.Page;
						this.RenderStyle(writer, spanPanel2, text3, menuItemStyle, flag2);
						spanPanel2.RenderBeginTag(writer);
						item.RenderText(writer);
						if (flag)
						{
							this.RenderExpand(writer, item, control);
						}
						spanPanel2.RenderEndTag(writer);
						hyperLink2.RenderEndTag(writer);
					}
					else
					{
						this.RenderStyle(writer, hyperLink2, text3, menuItemStyle, flag2);
						hyperLink2.RenderBeginTag(writer);
						item.RenderText(writer);
						if (flag)
						{
							this.RenderExpand(writer, item, control);
						}
						hyperLink2.RenderEndTag(writer);
					}
				}
			}
			else
			{
				item.RenderText(writer);
			}
			panel.RenderEndTag(writer);
			this.RenderBreak(writer);
			if (menuItemStyle != null && !menuItemStyle.ItemSpacing.IsEmpty)
			{
				this.RenderSpace(writer, menuItemStyle.ItemSpacing, control.Orientation);
			}
			string text11 = null;
			if (item.SeparatorImageUrl.Length != 0)
			{
				text11 = item.SeparatorImageUrl;
			}
			else if (depth < control.StaticDisplayLevels && control.StaticBottomSeparatorImageUrl.Length != 0)
			{
				text11 = control.StaticBottomSeparatorImageUrl;
			}
			else if (depth >= control.StaticDisplayLevels && control.DynamicBottomSeparatorImageUrl.Length != 0)
			{
				text11 = control.DynamicBottomSeparatorImageUrl;
			}
			if (text11 != null)
			{
				new Image
				{
					ImageUrl = text11,
					GenerateEmptyAlternateText = true,
					Page = base.Page
				}.RenderControl(writer);
				this.RenderBreak(writer);
			}
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x000F8B50 File Offset: 0x000F6D50
		private void RenderSpace(HtmlTextWriter writer, Unit space, Orientation orientation)
		{
			Image image = new Image();
			image.ImageUrl = this.Control.SpacerImageUrl;
			image.GenerateEmptyAlternateText = true;
			image.Page = base.Page;
			if (orientation == Orientation.Vertical)
			{
				image.Height = space;
				image.Width = Unit.Pixel(1);
				image.RenderControl(writer);
				writer.WriteBreak();
				return;
			}
			image.Width = space;
			image.Height = Unit.Pixel(1);
			image.RenderControl(writer);
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x000F8BC6 File Offset: 0x000F6DC6
		private void RenderStyle(HtmlTextWriter writer, WebControl control, string className, MenuItemStyle style, bool applyInlineBorder)
		{
			if (!string.IsNullOrEmpty(className))
			{
				control.CssClass = className;
				if (applyInlineBorder)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, "none");
					writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "1em");
					return;
				}
			}
			else if (style != null)
			{
				control.ApplyStyle(style);
			}
		}

		/// <summary>Enables the <see cref="T:System.Web.UI.WebControls.Adapters.MenuAdapter" /> class to process an event raised when a page is posted back to the server.</summary>
		/// <param name="eventArgument">A <see cref="T:System.String" /> that contains an optional event argument to pass to the event handler.</param>
		// Token: 0x06004AAB RID: 19115 RVA: 0x000F8C00 File Offset: 0x000F6E00
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Used to maintain the path of the menu when a postback event is raised.</summary>
		/// <param name="eventArgument">A <see cref="T:System.String" /> that represents the path of the current node in the menu hierarchy.</param>
		/// <exception cref="T:System.InvalidOperationException">The depth of the current node is more than allowed. This can be caused by an invalid declaration, by a change since the last request, or by a forged (spoofed) request.</exception>
		// Token: 0x06004AAC RID: 19116 RVA: 0x000F8C0C File Offset: 0x000F6E0C
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument.Length == 0)
			{
				return;
			}
			char c = eventArgument[0];
			if (c != 'b')
			{
				if (c != 'o')
				{
					if (c != 'u')
					{
						return;
					}
					if (this._path != null)
					{
						MenuItem menuItem = this.Control.Items.FindItem(this._path.Split(new char[] { '\\' }), 0);
						if (menuItem != null)
						{
							MenuItem parent = menuItem.Parent;
							if (parent != null && menuItem.Depth + 1 > this.Control.StaticDisplayLevels)
							{
								this._path = parent.InternalValuePath;
								return;
							}
							this._path = null;
							return;
						}
					}
				}
				else
				{
					string text = this.UnEscape(HttpUtility.UrlDecode(eventArgument.Substring(1)));
					int num = 0;
					for (int i = 0; i < text.Length; i++)
					{
						if (text[i] == '\\' && ++num >= this.Control.MaximumDepth)
						{
							throw new InvalidOperationException(SR.GetString("Menu_InvalidDepth"));
						}
					}
					MenuItem menuItem2 = this.Control.Items.FindItem(text.Split(new char[] { '\\' }), 0);
					if (menuItem2 != null)
					{
						if (menuItem2.ChildItems.Count > 0)
						{
							this._path = text;
							return;
						}
						this.Control.InternalRaisePostBackEvent(text);
						return;
					}
				}
			}
			else
			{
				this.Control.InternalRaisePostBackEvent(this.UnEscape(HttpUtility.UrlDecode(eventArgument.Substring(1))));
			}
		}

		// Token: 0x06004AAD RID: 19117 RVA: 0x000F8D72 File Offset: 0x000F6F72
		internal void SetPath(string path)
		{
			this._path = path;
		}

		// Token: 0x04002817 RID: 10263
		private string _path;

		// Token: 0x04002818 RID: 10264
		private Panel _menuPanel;

		// Token: 0x04002819 RID: 10265
		private int _currentAccessKey;

		// Token: 0x0400281A RID: 10266
		private MenuItem _titleItem;

		// Token: 0x020009FB RID: 2555
		private class SpanPanel : Panel
		{
			// Token: 0x17001E1D RID: 7709
			// (get) Token: 0x06006D42 RID: 27970 RVA: 0x00186DDB File Offset: 0x00184FDB
			protected override HtmlTextWriterTag TagKey
			{
				get
				{
					return HtmlTextWriterTag.Span;
				}
			}
		}
	}
}

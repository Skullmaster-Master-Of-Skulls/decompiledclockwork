using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Telerik.Web.UI.RibbonBar.Renderers;

namespace Telerik.Web.UI
{
	// Token: 0x02000F46 RID: 3910
	[ToolboxItem(false)]
	[XmlRoot("Group")]
	[ParseChildren(ChildrenAsProperties = true)]
	public class RibbonBarGroup : WebControl, IRibbonBarSubComponent, IXmlSerializable
	{
		/// <summary>
		/// 	Gets or sets the text of the group.
		/// </summary>
		/// <value>
		/// 	The text of a group. The default value is empty
		/// 	string.
		/// </value>
		/// <remarks>
		/// 	Use the property to set the displayed text of the group.
		/// </remarks>
		// Token: 0x17002F30 RID: 12080
		// (get) Token: 0x0600950B RID: 38155 RVA: 0x00215424 File Offset: 0x00213624
		// (set) Token: 0x0600950C RID: 38156 RVA: 0x00215444 File Offset: 0x00213644
		[DefaultValue("")]
		public string Text
		{
			get
			{
				return (string)(this.ViewState["Text"] ?? string.Empty);
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the value property of the group.
		/// </summary>
		/// <remarks>
		/// You can use it to associate custom data with the group.
		/// </remarks>
		/// <example>
		///  This example illustrates how to use the <strong>Value</strong> property on <see cref="E:Telerik.Web.UI.RadRibbonBar.ButtonClick">ButtonClick</see> event.
		/// </example>
		/// <code lang="CS">
		/// protected void RadRibbonBar1_ButtonClick(object sender, RibbonBarButtonClickEventArgs e)
		/// {
		///     if ((e.Button.Container as RibbonBarGroup).Value == "SpecialGroup")
		///     {
		///         // trigger an action
		///     }
		/// }
		/// </code>
		/// <code lang="VB">
		/// Protected Sub RadRibbonBar1_ButtonClick(sender As Object, e As RibbonBarButtonClickEventArgs)
		/// 	If TryCast(e.Button.Container, RibbonBarGroup).Value = "SpecialGroup" Then
		/// 	    ' trigger the action
		/// 	End If
		/// End Sub
		/// </code>
		// Token: 0x17002F31 RID: 12081
		// (get) Token: 0x0600950D RID: 38157 RVA: 0x00215457 File Offset: 0x00213657
		// (set) Token: 0x0600950E RID: 38158 RVA: 0x00215477 File Offset: 0x00213677
		[DefaultValue("")]
		public string Value
		{
			get
			{
				return (string)(this.ViewState["Value"] ?? string.Empty);
			}
			set
			{
				this.ViewState["Value"] = value;
			}
		}

		/// <summary>
		///     Determines if the group's launcher will be available or not.
		/// </summary>
		/// <value>
		/// 	Boolean. The default value is true.
		/// </value>
		/// <remarks>
		/// 	Use the property to enable/disable the group's launcher button.
		/// </remarks>
		// Token: 0x17002F32 RID: 12082
		// (get) Token: 0x0600950F RID: 38159 RVA: 0x0021548A File Offset: 0x0021368A
		// (set) Token: 0x06009510 RID: 38160 RVA: 0x002154AB File Offset: 0x002136AB
		[DefaultValue(false)]
		public bool EnableLauncher
		{
			get
			{
				return (bool)(this.ViewState["EnableLauncher"] ?? false);
			}
			set
			{
				this.ViewState["EnableLauncher"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the url to an image displayed when the group is collapsed.
		/// </summary>
		/// <value>
		/// 	URL. The default value is empty
		/// 	string.
		/// </value>
		/// <remarks>
		/// 	Use the property to set the image for a collapsed group.
		/// </remarks>
		// Token: 0x17002F33 RID: 12083
		// (get) Token: 0x06009511 RID: 38161 RVA: 0x002154C3 File Offset: 0x002136C3
		// (set) Token: 0x06009512 RID: 38162 RVA: 0x002154CB File Offset: 0x002136CB
		[UrlProperty]
		public string CollapsedImageUrl { get; set; }

		/// <summary>
		/// 	Gets a <see cref="T:Telerik.Web.UI.RibbonBarItemCollection">RibbonBarItemCollection</see> object that contains the items of the group.
		/// </summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RibbonBarItemCollection">RibbonBarItemCollection</see> that contains the items of the group. By default
		/// 	the collection is empty (the group has no items).
		/// </value>
		/// <remarks>
		/// 	Use the <b>Items</b> property to access the items of the group. You can also use the <b>Items</b> property to
		/// 	manage the items. You can add, remove or modify items from the <b>Items</b> collection.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically modify the properties of the items inside the collection.
		///     <code lang="CS">
		/// 		group.Items[0].Enabled = true;
		///     </code>
		/// 	<code lang="VB">
		/// 		group.Items(0).Enabled = True
		///     </code>
		/// </example>
		// Token: 0x17002F34 RID: 12084
		// (get) Token: 0x06009513 RID: 38163 RVA: 0x002154D4 File Offset: 0x002136D4
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public RibbonBarItemCollection Items
		{
			get
			{
				if (this._items == null)
				{
					this._items = new RibbonBarItemCollection();
					this._items.Container = this;
					this._items.ParentWebControl = this;
				}
				return this._items;
			}
		}

		// Token: 0x17002F35 RID: 12085
		// (get) Token: 0x06009514 RID: 38164 RVA: 0x00215507 File Offset: 0x00213707
		// (set) Token: 0x06009515 RID: 38165 RVA: 0x0021550F File Offset: 0x0021370F
		public IRibbonBarSubComponent Container { get; internal set; }

		// Token: 0x17002F36 RID: 12086
		// (get) Token: 0x06009516 RID: 38166 RVA: 0x00215518 File Offset: 0x00213718
		public RadRibbonBar RibbonBar
		{
			get
			{
				if (this.Container == null)
				{
					return null;
				}
				return this.Container.RibbonBar;
			}
		}

		/// <summary>
		/// 	Gets a reference to the RibbonBarTab instance holding this group.
		/// </summary>
		/// <value>
		/// 	RibbonBarTab instance. If not set, the returned is null.
		/// </value>
		/// <remarks>
		/// 	Use the property to get the RibbonBarTab holding the group.
		/// </remarks>
		// Token: 0x17002F37 RID: 12087
		// (get) Token: 0x06009517 RID: 38167 RVA: 0x00215530 File Offset: 0x00213730
		public RibbonBarTab Tab
		{
			get
			{
				RibbonBarGroupCollection ribbonBarGroupCollection = this.Container as RibbonBarGroupCollection;
				return ribbonBarGroupCollection.Container as RibbonBarTab;
			}
		}

		/// <summary>
		/// Returns all functional Items in the Group. This excludes ButtonStrips and ToggleLists.
		/// </summary>
		/// <returns>A list with functional Items.</returns>
		// Token: 0x06009518 RID: 38168 RVA: 0x00215556 File Offset: 0x00213756
		public List<RibbonBarItem> GetFunctionalItems()
		{
			return this.GetFunctionalItems(false);
		}

		/// <summary>
		/// Returns functionl Items in the Group depending on their visibility.
		/// </summary>
		/// <param name="visibleOnly">Tells the method whether to filter out invisible functionl Items.</param>
		/// <returns>All functionl Items in the Group if <paramref name="visibleOnly" /> is false. 
		/// If <paramref name="visibleOnly" /> is true, returns only the visible Items.</returns>
		// Token: 0x06009519 RID: 38169 RVA: 0x0021555F File Offset: 0x0021375F
		public List<RibbonBarItem> GetFunctionalItems(bool visibleOnly)
		{
			return RibbonBarGroup.GetFunctionalItems(visibleOnly, this.Items);
		}

		/// <summary>
		/// Returns functionl Items in the Group depending on their visibility.
		/// </summary>
		/// <param name="visibleOnly">Tells the method whether to filter out invisible functionl Items.</param>
		/// <param name="itemsCollection">Tells the method which items collection to search through.</param>
		/// <returns>All functionl Items in the <paramref name="itemsCollection" /> if <paramref name="visibleOnly" /> is false. 
		/// If <paramref name="visibleOnly" /> is true, returns only the visible Items.</returns>
		// Token: 0x0600951A RID: 38170 RVA: 0x00215570 File Offset: 0x00213770
		internal static List<RibbonBarItem> GetFunctionalItems(bool visibleOnly, RibbonBarItemCollection itemsCollection)
		{
			List<RibbonBarItem> list = new List<RibbonBarItem>();
			foreach (RibbonBarItem ribbonBarItem in itemsCollection)
			{
				if (!visibleOnly || ribbonBarItem.Visible)
				{
					RibbonBarControlGroup ribbonBarControlGroup = ribbonBarItem as RibbonBarControlGroup;
					if (ribbonBarControlGroup != null)
					{
						list.AddRange(ribbonBarControlGroup.GetFunctionalItems(visibleOnly));
					}
					else
					{
						RibbonBarButtonStrip ribbonBarButtonStrip = ribbonBarItem as RibbonBarButtonStrip;
						if (ribbonBarButtonStrip != null)
						{
							list.AddRange(visibleOnly ? ribbonBarButtonStrip.GetVisibleButtons().ToArray() : ribbonBarButtonStrip.Buttons.ToArray());
						}
						else
						{
							RibbonBarToggleList ribbonBarToggleList = ribbonBarItem as RibbonBarToggleList;
							if (ribbonBarToggleList != null)
							{
								list.AddRange(visibleOnly ? ribbonBarToggleList.GetVisibleButtons().ToArray() : ribbonBarToggleList.ToggleButtons.ToArray());
							}
							else if (!(ribbonBarItem is RibbonBarTemplateItem))
							{
								list.Add(ribbonBarItem);
							}
						}
					}
				}
			}
			return list;
		}

		/// <summary>
		/// Returns strictly the <strong>Visible</strong> functionl Items in the Group.
		/// </summary>
		/// <returns>All visible functional Items in the Group.</returns>
		// Token: 0x0600951B RID: 38171 RVA: 0x00215660 File Offset: 0x00213860
		public List<RibbonBarItem> GetVisibleFunctionalItems()
		{
			return this.GetFunctionalItems(true);
		}

		/// <summary>
		/// Gets all RibbonBarToggleList items in the Group.
		/// </summary>
		// Token: 0x0600951C RID: 38172 RVA: 0x0021566C File Offset: 0x0021386C
		public List<RibbonBarToggleList> GetToggleLists()
		{
			List<RibbonBarToggleList> list = new List<RibbonBarToggleList>();
			foreach (RibbonBarItem ribbonBarItem in this.Items)
			{
				RibbonBarToggleList ribbonBarToggleList = ribbonBarItem as RibbonBarToggleList;
				if (ribbonBarToggleList != null)
				{
					list.Add(ribbonBarToggleList);
				}
			}
			return list;
		}

		/// <summary>
		///     Searches the <strong>RibbonBarGroup</strong> for the first
		///     <see cref="T:Telerik.Web.UI.RibbonBarButton">RibbonBarButton</see> which <see cref="P:Telerik.Web.UI.RibbonBarButton.Value">Value</see>
		///     property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RibbonBarButton">RibbonBarButton</see> whose <see cref="P:Telerik.Web.UI.RibbonBarButton.Value">Value</see> property is equal to the specified 
		/// 	value. If a button is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">
		/// 	The Value to search for.
		/// </param>
		// Token: 0x0600951D RID: 38173 RVA: 0x002156D0 File Offset: 0x002138D0
		public RibbonBarButton FindButtonByValue(string value)
		{
			foreach (RibbonBarItem ribbonBarItem in this.GetFunctionalItems())
			{
				switch (ribbonBarItem.ItemType)
				{
				case RibbonBarItemType.Button:
				{
					RibbonBarButton ribbonBarButton = (RibbonBarButton)ribbonBarItem;
					if (ribbonBarButton.Value.Equals(value))
					{
						return ribbonBarButton;
					}
					break;
				}
				case RibbonBarItemType.SplitButton:
				{
					RibbonBarSplitButton ribbonBarSplitButton = (RibbonBarSplitButton)ribbonBarItem;
					RibbonBarButton ribbonBarButton2 = ribbonBarSplitButton.FindButtonByValue(value);
					if (ribbonBarButton2 != null)
					{
						return ribbonBarButton2;
					}
					break;
				}
				}
			}
			return null;
		}

		/// <summary>
		///     Searches the <strong>RibbonBarGroup</strong> for the first
		///     <see cref="T:Telerik.Web.UI.RibbonBarToggleButton">RibbonBarToggleButton</see> which <see cref="P:Telerik.Web.UI.RibbonBarButton.Value">Value</see>
		///     property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RibbonBarToggleButton">RibbonBarToggleButton</see> whose <see cref="P:Telerik.Web.UI.RibbonBarButton.Value">Value</see> property is equal to the specifed 
		/// 	value. If a toggle button is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">
		/// 	The Value to search for.
		/// </param>
		// Token: 0x0600951E RID: 38174 RVA: 0x0021576C File Offset: 0x0021396C
		public RibbonBarToggleButton FindToggleButtonByValue(string value)
		{
			foreach (RibbonBarItem ribbonBarItem in this.GetFunctionalItems())
			{
				RibbonBarItemType itemType = ribbonBarItem.ItemType;
				if (itemType == RibbonBarItemType.ToggleButton)
				{
					RibbonBarToggleButton ribbonBarToggleButton = (RibbonBarToggleButton)ribbonBarItem;
					if (ribbonBarToggleButton.Value.Equals(value))
					{
						return ribbonBarToggleButton;
					}
				}
			}
			return null;
		}

		/// <summary>
		///     Searches the <strong>RibbonBarGroup</strong> for the first
		///     <see cref="T:Telerik.Web.UI.RibbonBarMenuItem">RibbonBarMenuItem</see> which <see cref="P:Telerik.Web.UI.RibbonBarMenuItem.Value">Value</see>
		///     property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RibbonBarMenuItem">RibbonBarMenuItem</see> whose <see cref="P:Telerik.Web.UI.RibbonBarMenuItem.Value">Value</see> property is equal to the specified 
		/// 	value. If a menu item is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">
		/// 	The Value to search for.
		/// </param>
		// Token: 0x0600951F RID: 38175 RVA: 0x002157E4 File Offset: 0x002139E4
		public RibbonBarMenuItem FindMenuItemByValue(string value)
		{
			foreach (RibbonBarItem ribbonBarItem in this.GetFunctionalItems())
			{
				RibbonBarItemType itemType = ribbonBarItem.ItemType;
				if (itemType == RibbonBarItemType.Menu)
				{
					RibbonBarMenu ribbonBarMenu = (RibbonBarMenu)ribbonBarItem;
					RibbonBarMenuItem ribbonBarMenuItem = ribbonBarMenu.FindMenuItemByValue(value);
					if (ribbonBarMenuItem != null)
					{
						return ribbonBarMenuItem;
					}
				}
			}
			return null;
		}

		// Token: 0x17002F38 RID: 12088
		// (get) Token: 0x06009520 RID: 38176 RVA: 0x00215858 File Offset: 0x00213A58
		protected IRenderer Renderer
		{
			get
			{
				if (this._renderer == null)
				{
					this._renderer = this.CreateControlRenderer();
				}
				return this._renderer;
			}
		}

		// Token: 0x06009521 RID: 38177 RVA: 0x00215874 File Offset: 0x00213A74
		protected override void RenderContents(HtmlTextWriter writer)
		{
			this.Renderer.RenderContents(writer);
		}

		// Token: 0x06009522 RID: 38178 RVA: 0x00215882 File Offset: 0x00213A82
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			((RibbonBarGroupRenderer)this.Renderer).RenderBeginTag(writer);
		}

		// Token: 0x06009523 RID: 38179 RVA: 0x00215895 File Offset: 0x00213A95
		protected virtual IRenderer CreateControlRenderer()
		{
			if (this.RibbonBar.ResolvedRenderMode == RenderMode.Lightweight)
			{
				return new RibbonBarGroupLiteRenderer(this);
			}
			return new RibbonBarGroupClassicRenderer(this);
		}

		// Token: 0x06009524 RID: 38180 RVA: 0x002158B2 File Offset: 0x00213AB2
		internal void BaseAddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
		}

		// Token: 0x17002F39 RID: 12089
		// (get) Token: 0x06009525 RID: 38181 RVA: 0x002158BB File Offset: 0x00213ABB
		// (set) Token: 0x06009526 RID: 38182 RVA: 0x002158C4 File Offset: 0x00213AC4
		public WebControl ParentWebControl
		{
			get
			{
				return this._parentWebControl;
			}
			internal set
			{
				this._parentWebControl = value;
				if (this._parentWebControl != null && !this._parentWebControl.Controls.Contains(this))
				{
					this._parentWebControl.Controls.Add(this);
				}
				this.Items.ParentWebControl = this;
			}
		}

		// Token: 0x06009527 RID: 38183 RVA: 0x00215910 File Offset: 0x00213B10
		internal static List<RibbonBarItem> GetSerializableItems(bool visibleOnly, RibbonBarItemCollection itemsCollection)
		{
			List<RibbonBarItem> list = new List<RibbonBarItem>();
			foreach (RibbonBarItem ribbonBarItem in itemsCollection)
			{
				if (!visibleOnly || ribbonBarItem.Visible)
				{
					RibbonBarControlGroup ribbonBarControlGroup = ribbonBarItem as RibbonBarControlGroup;
					if (ribbonBarControlGroup != null)
					{
						list.AddRange(ribbonBarControlGroup.GetSerializableItems(visibleOnly));
					}
					else
					{
						RibbonBarButtonStrip ribbonBarButtonStrip = ribbonBarItem as RibbonBarButtonStrip;
						if (ribbonBarButtonStrip != null)
						{
							list.AddRange(ribbonBarButtonStrip.Buttons.ToArray());
						}
						else
						{
							RibbonBarToggleList ribbonBarToggleList = ribbonBarItem as RibbonBarToggleList;
							if (ribbonBarToggleList != null)
							{
								list.AddRange(ribbonBarToggleList.GetVisibleButtons().ToArray());
							}
							else
							{
								list.Add(ribbonBarItem);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06009528 RID: 38184 RVA: 0x002159C8 File Offset: 0x00213BC8
		internal List<RibbonBarItem> GetSerializableItems(bool visibleOnly)
		{
			return RibbonBarGroup.GetSerializableItems(visibleOnly, this.Items);
		}

		// Token: 0x06009529 RID: 38185 RVA: 0x002159D6 File Offset: 0x00213BD6
		XmlSchema IXmlSerializable.GetSchema()
		{
			throw new Exception("The method or operation is not implemented.");
		}

		// Token: 0x0600952A RID: 38186 RVA: 0x002159E2 File Offset: 0x00213BE2
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			this.ReadXml(reader);
		}

		// Token: 0x0600952B RID: 38187 RVA: 0x002159EB File Offset: 0x00213BEB
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			this.WriteXml(writer);
		}

		// Token: 0x0600952C RID: 38188 RVA: 0x002159F4 File Offset: 0x00213BF4
		public void ReadXml(XmlReader reader)
		{
			XmlPersister.Deserialize(this, base.Attributes, null, reader);
			this.ReadXmlForButtons(reader);
		}

		// Token: 0x0600952D RID: 38189 RVA: 0x00215A0C File Offset: 0x00213C0C
		protected virtual void ReadXmlForButtons(XmlReader reader)
		{
			while (reader.Read())
			{
				if (reader.NodeType != XmlNodeType.EndElement && reader.NodeType != XmlNodeType.Comment)
				{
					string name;
					switch (name = reader.Name)
					{
					case "ToggleButton":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarToggleButton));
						RibbonBarToggleButton ribbonBarToggleButton = (RibbonBarToggleButton)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarToggleButton);
						break;
					}
					case "Button":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarButton));
						RibbonBarButton ribbonBarButton = (RibbonBarButton)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarButton);
						break;
					}
					case "ToggleList":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarToggleList));
						RibbonBarToggleList ribbonBarToggleList = (RibbonBarToggleList)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarToggleList);
						break;
					}
					case "ButtonStrip":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarButtonStrip));
						RibbonBarButtonStrip ribbonBarButtonStrip = (RibbonBarButtonStrip)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarButtonStrip);
						break;
					}
					case "SplitButton":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarSplitButton));
						RibbonBarSplitButton ribbonBarSplitButton = (RibbonBarSplitButton)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarSplitButton);
						break;
					}
					case "Menu":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarMenu));
						RibbonBarMenu ribbonBarMenu = (RibbonBarMenu)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarMenu);
						break;
					}
					case "DropDown":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarDropDown));
						RibbonBarDropDown ribbonBarDropDown = (RibbonBarDropDown)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarDropDown);
						break;
					}
					case "ComboBox":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarComboBox));
						RibbonBarComboBox ribbonBarComboBox = (RibbonBarComboBox)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarComboBox);
						break;
					}
					case "NumericTextBox":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarNumericTextBox));
						RibbonBarNumericTextBox ribbonBarNumericTextBox = (RibbonBarNumericTextBox)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarNumericTextBox);
						break;
					}
					case "ColorPicker":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarColorPicker));
						RibbonBarColorPicker ribbonBarColorPicker = (RibbonBarColorPicker)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarColorPicker);
						break;
					}
					case "Gallery":
					{
						XmlSerializer xmlSerializer = new XmlSerializer(typeof(RibbonBarGallery));
						RibbonBarGallery ribbonBarGallery = (RibbonBarGallery)xmlSerializer.Deserialize(reader);
						this.Items.Add(ribbonBarGallery);
						break;
					}
					case "ControlGroup":
					{
						using (XmlReader xmlReader = reader.ReadSubtree())
						{
							XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(RibbonBarControlGroup));
							RibbonBarControlGroup ribbonBarControlGroup = (RibbonBarControlGroup)xmlSerializer2.Deserialize(xmlReader);
							this.Items.Add(ribbonBarControlGroup);
						}
						reader.MoveToContent();
						break;
					}
					}
					reader.MoveToContent();
				}
			}
		}

		// Token: 0x0600952E RID: 38190 RVA: 0x00215DB8 File Offset: 0x00213FB8
		protected void WriteXml(XmlWriter writer)
		{
			XmlPersister.SerializePropertiesAsAttributes(this, writer);
			XmlPersister.SerializeAttributeCollectionAsAttributes(base.Attributes, writer);
			this.WriteXmlForButtons(writer);
		}

		// Token: 0x0600952F RID: 38191 RVA: 0x00215DD4 File Offset: 0x00213FD4
		protected virtual void WriteXmlForButtons(XmlWriter writer)
		{
			foreach (RibbonBarItem ribbonBarItem in this.Items)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(ribbonBarItem.GetType());
				xmlSerializer.Serialize(writer, ribbonBarItem);
			}
		}

		// Token: 0x04002AAD RID: 10925
		private RibbonBarItemCollection _items;

		// Token: 0x04002AAE RID: 10926
		private IRenderer _renderer;

		// Token: 0x04002AAF RID: 10927
		internal RadRibbonBar _ribbonBar;

		// Token: 0x04002AB0 RID: 10928
		private WebControl _parentWebControl;
	}
}

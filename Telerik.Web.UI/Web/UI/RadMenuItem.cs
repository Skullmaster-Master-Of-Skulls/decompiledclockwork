using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Telerik.Web.UI.Menu;
using Telerik.Web.UI.Menu.Renderers;

namespace Telerik.Web.UI
{
	/// <summary>Represents an item in the <see cref="T:Telerik.Web.UI.RadMenu" /> control.</summary>
	/// <remarks>
	/// 	<para>
	/// 		The <see cref="T:Telerik.Web.UI.RadMenu" /> control is made up of items. Items which are immediate children
	/// 		of the menu are root items. Items which are children of root items are child items.
	/// 	</para>
	/// 	<para>
	/// 		An item usually stores data in two properties, the <see cref="P:Telerik.Web.UI.RadMenuItem.Text" /> property and 
	/// 		the <see cref="P:Telerik.Web.UI.RadMenuItem.Value" /> property. The value of the <see cref="P:Telerik.Web.UI.RadMenuItem.Text" />property is displayed 
	/// 		in the <see cref="T:Telerik.Web.UI.RadMenu" /> control, and the <see cref="P:Telerik.Web.UI.RadMenuItem.Value" /> 
	/// 		property is used to store additional data.
	/// 	</para>
	/// 	<para>To create items, use one of the following methods:</para>
	/// 	<list type="bullet">
	/// 		<item>
	/// 			Use declarative syntax to define items inline in your page or user control.
	/// 		</item>
	/// 		<item>
	/// 			Use one of the constructors to dynamically create new instances of the
	/// 			<see cref="T:Telerik.Web.UI.RadMenuItem" /> class. These items can then be added to the
	/// 			<b>Items</b> collection of another item or menu.
	/// 		</item>
	/// 		<item>
	/// 			Data bind the <see cref="T:Telerik.Web.UI.RadMenu" /> control to a data source.
	/// 		</item>
	/// 	</list>
	/// 	<para>
	///         When the user clicks an item, the <see cref="T:Telerik.Web.UI.RadMenu" /> control can navigate
	///         to a linked Web page, post back to the server or select that item. If the
	///         <see cref="P:Telerik.Web.UI.RadMenuItem.NavigateUrl" /> property of an item is set, the
	///         <b>RadMenu</b> control navigates to the linked page. By default, a linked page
	///         is displayed in the same window or frame. To display the linked content in a different 
	/// 		window or frame, use the <see cref="P:Telerik.Web.UI.RadMenuItem.Target" /> property.
	///     </para>
	/// </remarks>
	/// <summary>Represents a single item in the RadMenu class.</summary>
	/// <remarks>
	/// 	<para>
	///         The <strong>RadMenu</strong> control is made up of a hierarchy of menu items
	///         represented by <b>RadMenuItem</b> objects. Menu items at the top level (level 0)
	///         that do not have a parent menu item are called root or top-level menu items. A
	///         menu item that has a parent menu item is called a submenu item. All root menu
	///         items are stored in the <see cref="P:Telerik.Web.UI.RadMenu.Items">Items</see> collection of the
	///         menu. Submenu items are stored in a parent menu item's
	///         <see cref="P:Telerik.Web.UI.RadMenuItem.Items">Items</see> collection. You can access a menu item's parent
	///         menu item by using the <see cref="P:Telerik.Web.UI.RadMenuItem.Owner">Owner</see> property.
	///     </para>
	/// 	<para>To create the menu items for a <b>RadMenu</b> control, use one of the
	///     following methods:</para>
	/// 	<list type="bullet">
	/// 		<item>Use declarative syntax to create static menu items.</item>
	/// 		<item>Use a constructor to dynamically create new instances of the
	///         <b>RadMenuItem</b> class. These <b>RadMenuItem</b> objects can then be added to the
	///         <b>Items</b> collection of their owner.</item>
	/// 		<item>Bind the <b>Menu</b> control to a data source.</item>
	/// 	</list>
	/// 	<para>
	///         When the user clicks a menu item, the <b>Menu</b> control can either navigate
	///         to a linked Web page or simply post back to the server. If the
	///         <see cref="P:Telerik.Web.UI.RadMenuItem.NavigateUrl">NavigateUrl</see> property of a menu item is set, the
	///         <b>RadMenu</b> control navigates to the linked page. By default, a linked page
	///         is displayed in the same window or frame as the <strong>RadMenu</strong>
	///         control. To display the linked content in a different window or frame, use the
	///         <see cref="P:Telerik.Web.UI.RadMenuItem.Target">Target</see> property.
	///     </para>
	/// 	<para>
	///         Each menu item has a <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> and a
	///         <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property. The value of the <b>Text</b> property
	///         is displayed in the <b>RadMenu</b> control, while the <b>Value</b> property is
	///         used to store any additional data about the menu item.
	///     </para>
	/// </remarks>
	/// <summary>
	/// This Class RadMenuItem object.
	/// </summary>
	// Token: 0x020011BB RID: 4539
	[DefaultProperty("Text")]
	[XmlRoot("Item")]
	[ToolboxItem(false)]
	public class RadMenuItem : NavigationItem, ICloneable, IRadMenuItemContainer
	{
		/// <summary>
		/// 	Gets a <see cref="T:Telerik.Web.UI.RadMenuItemCollection" /> object that contains the child items of the current RadMenuItem.
		/// </summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItemCollection" /> that contains the child items of the current RadMenuItem. By default
		/// 	the collection is empty (the item has no children).
		/// </value>
		/// <remarks>
		/// 	Use the <b>Items</b> property to access the child items of the RadMenuItem. You can also use the <b>Items</b> property to
		/// 	manage the child items - you can add, remove or modify items.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically modify the properties of a child item.
		///     <code lang="CS">
		/// 		RadMenuItem item = RadMenu1.FindItemByText("Test");
		/// 		item.Items[0].Text = "Example";
		/// 		item.Items[0].NavigateUrl = "http://www.example.com";
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim item As RadMenuItem = RadMenu1.FindItemByText("Test")
		/// 		item.Items(0).Text = "Example"
		/// 		item.Items(0).NavigateUrl = "http://www.example.com"
		///     </code>
		/// </example>
		// Token: 0x17003C12 RID: 15378
		// (get) Token: 0x0600BA52 RID: 47698 RVA: 0x00297CBA File Offset: 0x00295EBA
		[DefaultValue(null)]
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[MergableProperty(false)]
		public RadMenuItemCollection Items
		{
			get
			{
				return (RadMenuItemCollection)base.Children;
			}
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.IRadMenuItemContainer" /> object which contains the current menu item.
		/// </summary>
		/// <value>
		///     The object which contains the menu item. It might be an instance of the
		///     <see cref="T:Telerik.Web.UI.RadMenu" /> class or the <see cref="T:Telerik.Web.UI.RadMenuItem" />
		///     class depending on the hierarchy level.
		/// </value>
		/// <remarks>
		///     The value is of the <see cref="T:Telerik.Web.UI.IRadMenuItemContainer" /> type which is
		///     implemented by the <see cref="T:Telerik.Web.UI.RadMenu" /> and the
		///     <see cref="T:Telerik.Web.UI.RadMenuItem" /> classes. Use the <b>Owner</b> property when
		///     recursively traversing items in the <b>RadMenu</b> control.
		/// </remarks>
		// Token: 0x17003C13 RID: 15379
		// (get) Token: 0x0600BA53 RID: 47699 RVA: 0x00297CC7 File Offset: 0x00295EC7
		// (set) Token: 0x0600BA54 RID: 47700 RVA: 0x00297CCF File Offset: 0x00295ECF
		[Browsable(false)]
		public IRadMenuItemContainer Owner { get; internal set; }

		/// <summary>Gets or sets the data item represented by the item.</summary>
		/// <value>
		///     An object representing the data item to which the Item is bound to. The
		///     <strong>DataItem</strong> property will always return <strong>null</strong> when
		///     accessed outside of <see cref="E:Telerik.Web.UI.RadMenu.ItemDataBound">MenuItemDataBound</see>
		///     event handler.
		/// </value>
		/// <remarks>
		///     This property is applicable only during data binding. Use it along with the
		///     <see cref="E:Telerik.Web.UI.RadMenu.ItemDataBound">MenuItemDataBound</see> event to perform
		///     additional mapping of fields from the data item to
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> properties.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to map fields from the data item to
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">
		/// 		<strong>RadMenuItem</strong> properties. It assumes the user has subscribed to the
		///         MenuItemDataBound:RadMenu.MenuItemDataBound
		///         <see cref="E:Telerik.Web.UI.RadMenu.ItemDataBound">event.</see>
		/// 	</see>
		/// 	<code lang="CS">
		/// private void RadMenu1_MenuItemDataBound(object sender, Telerik.WebControls.ItemStripEventArgs e)
		/// {
		///     RadMenuItem item = e.Item;
		///     DataRowView dataRow = (DataRowView) e.Item.DataItem;
		///
		///     item.ImageUrl = "image" + dataRow["ID"].ToString() + ".gif";
		///     item.NavigateUrl = dataRow["URL"].ToString();
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub RadMenu1_MenuItemDataBound(ByVal sender As Object, ByVal e As ItemStripEventArgs) Handles RadMenu1.MenuItemDataBound
		///     Dim item As RadMenuItem = e.Item
		///     Dim dataRow As DataRowView = CType(e.Item.DataItem, DataRowView)
		///
		///     item.ImageUrl = "image" + dataRow("ID").ToString() + ".gif"
		///     item.NavigateUrl = dataRow("URL").ToString()
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x17003C14 RID: 15380
		// (get) Token: 0x0600BA55 RID: 47701 RVA: 0x00297CD8 File Offset: 0x00295ED8
		// (set) Token: 0x0600BA56 RID: 47702 RVA: 0x00297CE0 File Offset: 0x00295EE0
		[Browsable(false)]
		public override object DataItem
		{
			get
			{
				return base.DataItem;
			}
			set
			{
				base.DataItem = value;
			}
		}

		/// <summary>Gets or sets the text caption for the menu item.</summary>
		/// <value>The text of the item. The default value is empty string.</value>
		/// <example>
		///     This example demonstrates how to set the text of the item using the
		///     <strong>Text</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;telerik:RadMenu ID="RadMenu1"
		///         runat="server"&gt;<br />
		///         &lt;Items&gt;<br />
		///         &lt;telerik:RadMenuItem <strong>Text="News"</strong> /&gt;<br />
		///         &lt;telerik:RadMenuItem <strong>Text="News"</strong> /&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadMenu&gt;</para>
		/// 	</para>
		/// </example>
		/// <remarks>
		/// Use the <strong>Text</strong> property to specify the text to display for the
		/// item.
		/// </remarks>
		// Token: 0x17003C15 RID: 15381
		// (get) Token: 0x0600BA57 RID: 47703 RVA: 0x00297CE9 File Offset: 0x00295EE9
		// (set) Token: 0x0600BA58 RID: 47704 RVA: 0x00297CF1 File Offset: 0x00295EF1
		[Description("The display text of the item.")]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		/// <summary>Gets or sets the value associated with the menu item.</summary>
		/// <value>The value associated with the item. The default value is empty string.</value>
		/// <remarks>
		/// 	<para>Use the <b>Value</b> property to specify or determine the value associated
		///     with the item.</para>
		/// </remarks>
		// Token: 0x17003C16 RID: 15382
		// (get) Token: 0x0600BA59 RID: 47705 RVA: 0x00297CFA File Offset: 0x00295EFA
		// (set) Token: 0x0600BA5A RID: 47706 RVA: 0x00297D02 File Offset: 0x00295F02
		[Description("The value of the menu item")]
		public override string Value
		{
			get
			{
				return base.Value;
			}
			set
			{
				base.Value = value;
			}
		}

		/// <summary>Gets or sets the template for displaying the item.</summary>
		/// <value>
		/// 	<para>A <strong>ITemplate</strong> implemented object that contains the template
		///     for displaying the item. The default value is a null reference (<b>Nothing</b> in
		///     Visual Basic), which indicates that this property is not set.</para>
		/// 	<para>
		///         To specify common display for all menu items use the
		///         <see cref="P:Telerik.Web.UI.RadMenu.ItemTemplate">ItemTemplate</see> property of the
		///         <strong>RadMenu</strong> class.
		///     </para>
		/// </value>
		/// <example>
		/// 	<para>The following template demonstrates how to add a Calendar control in certain
		///     menu item.</para>
		/// 	<para>ASPX:</para>
		/// 	<para>&lt;telerik:RadMenu runat="server" ID="RadMenu1"&gt;</para>
		/// 	<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 		<para>&lt;Items&gt;</para>
		/// 		<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 			<para>&lt;telerik:RadMenuItem Text="Date"&gt;</para>
		/// 			<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 				<para>&lt;Items&gt;</para>
		/// 				<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 					<para>&lt;telerik:RadMenuItem Text="SelectDate"&gt;</para>
		/// 					<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 						<para>&lt;ItemTemplate&gt;</para>
		/// 						<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 							<para>&lt;asp:Calendar runat="server" ID="Calendar1"
		///                             /&gt;</para>
		/// 						</blockquote>
		/// 						<para>&lt;/ItemTemplate&gt;</para>
		/// 					</blockquote>
		/// 					<para>&lt;/telerik:RadMenuItem&gt;</para>
		/// 				</blockquote>
		/// 				<para>&lt;/Items&gt;</para>
		/// 			</blockquote>
		/// 			<para>&lt;/telerik:RadMenuItem&gt;</para>
		/// 		</blockquote>
		/// 		<para>&lt;/Items&gt;</para>
		/// 	</blockquote>
		/// 	<para>&lt;/telerik:RadMenu&gt;</para>
		/// </example>
		// Token: 0x17003C17 RID: 15383
		// (get) Token: 0x0600BA5B RID: 47707 RVA: 0x00297D0B File Offset: 0x00295F0B
		// (set) Token: 0x0600BA5C RID: 47708 RVA: 0x00297D13 File Offset: 0x00295F13
		[TemplateContainer(typeof(RadMenuItem))]
		[Bindable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public ITemplate ItemTemplate
		{
			get
			{
				return this.Template;
			}
			set
			{
				this.Template = value;
			}
		}

		/// <summary>
		/// Gets or sets the content template.
		/// </summary>
		/// <value>The content template.</value>
		// Token: 0x17003C18 RID: 15384
		// (get) Token: 0x0600BA5D RID: 47709 RVA: 0x00297D1C File Offset: 0x00295F1C
		// (set) Token: 0x0600BA5E RID: 47710 RVA: 0x00297D24 File Offset: 0x00295F24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Bindable(false)]
		[TemplateInstance(TemplateInstance.Single)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(MenuItemContentTemplateContainer))]
		[Browsable(false)]
		public virtual ITemplate ContentTemplate
		{
			get
			{
				return this._contentTemplate;
			}
			set
			{
				this._contentTemplate = value;
			}
		}

		/// <summary>
		/// Get the Content Template container of the <strong>RadMenuItem</strong>.
		/// </summary>
		// Token: 0x17003C19 RID: 15385
		// (get) Token: 0x0600BA5F RID: 47711 RVA: 0x00297D2D File Offset: 0x00295F2D
		[Browsable(false)]
		public MenuItemContentTemplateContainer ContentTemplateContainer
		{
			get
			{
				if (this._content == null)
				{
					this._content = new MenuItemContentTemplateContainer(this);
					this.EnsureChildControls();
				}
				return this._content;
			}
		}

		/// <summary>Specifies the settings for child item behavior.</summary>
		/// <value>
		///     An instance of the <see cref="T:Telerik.Web.UI.RadMenuItemGroupSettings">MenuItemGroupSettings</see>
		///     class.
		/// </value>
		/// <remarks>
		/// 	<para>You can customize the following settings</para>
		/// 	<list type="bullet">
		/// 		<item>item flow</item>
		/// 		<item>expand direction</item>
		/// 		<item>horizontal offset from the parent item</item>
		/// 		<item>vertical offset from the parent item</item>
		/// 		<item>width</item>
		/// 		<item>height</item>
		/// 	</list>
		/// 	<para>
		///         For more information check
		///         <see cref="T:Telerik.Web.UI.RadMenuItemGroupSettings">MenuItemGroupSettings</see>.
		///     </para>
		/// </remarks>
		// Token: 0x17003C1A RID: 15386
		// (get) Token: 0x0600BA60 RID: 47712 RVA: 0x00297D4F File Offset: 0x00295F4F
		[Category("Layout")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Child item settings")]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public RadMenuItemGroupSettings GroupSettings
		{
			get
			{
				return this._groupSettings;
			}
		}

		/// <summary>
		/// Gets or sets the expand behavior of the menu item.
		///
		/// When set to ExpandMode.WebService the RadMenuItem will populate its children from the web service specified by the RadMenu.WebService and RadMenu.WebServiceMethod properties.
		/// </summary>
		/// <value>
		/// On of the <see cref="T:Telerik.Web.UI.MenuItemExpandMode">MenuItemExpandMode</see> values. The default value is <c>ClientSide</c>.
		/// </value>
		// Token: 0x17003C1B RID: 15387
		// (get) Token: 0x0600BA61 RID: 47713 RVA: 0x00297D57 File Offset: 0x00295F57
		// (set) Token: 0x0600BA62 RID: 47714 RVA: 0x00297D78 File Offset: 0x00295F78
		[Description("The expand behavior of the item")]
		[DefaultValue(MenuItemExpandMode.ClientSide)]
		[Category("Behavior")]
		public MenuItemExpandMode ExpandMode
		{
			get
			{
				return (MenuItemExpandMode)(this.ViewState["ExpandMode"] ?? MenuItemExpandMode.ClientSide);
			}
			set
			{
				this.ViewState["ExpandMode"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the item image should have sprite support.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the item should have sprite support; otherwise
		///     <strong>False</strong>. The default value is <strong>False</strong>.
		/// </value>
		// Token: 0x17003C1C RID: 15388
		// (get) Token: 0x0600BA63 RID: 47715 RVA: 0x00297D90 File Offset: 0x00295F90
		// (set) Token: 0x0600BA64 RID: 47716 RVA: 0x00297DB1 File Offset: 0x00295FB1
		[DefaultValue(false)]
		[Description("A value indicating if an image sprite container should be used instead of the default image")]
		[ClientPropertyName("enableImageSprite")]
		[Category("Behavior")]
		[ClientControlProperty]
		public bool EnableImageSprite
		{
			get
			{
				return (bool)(this.ViewState["EnableImageSprite"] ?? false);
			}
			set
			{
				this.ViewState["EnableImageSprite"] = value;
			}
		}

		// Token: 0x17003C1D RID: 15389
		// (get) Token: 0x0600BA65 RID: 47717 RVA: 0x00297DC9 File Offset: 0x00295FC9
		internal bool EnableImageSpriteResolved
		{
			get
			{
				if (this.ViewState["EnableImageSprite"] == null)
				{
					return this.Menu != null && this.Menu.EnableImageSprites;
				}
				return this.EnableImageSprite;
			}
		}

		/// <summary>Gets or sets the URL to link to when the item is clicked.</summary>
		/// <value>
		/// The URL to link to when the item is clicked. The default value is empty
		/// string.
		/// </value>
		/// <example>
		///     The following example demonstrates how to use the <strong>NavigateUrl</strong>
		///     property 
		///     <para>
		/// 		<para class="sourcecode">&lt;telerik:RadMenu id="RadMenu1"
		///         runat="server"&gt;<br />
		///         &lt;Items&gt;<br />
		///         &lt;telerik:RadMenuItem Text="News" <strong>NavigateUrl="~/News.aspx"</strong>
		///         /&gt;<br />
		///         &lt;telerik:RadMenuItem Text="External URL"
		///         <strong>NavigateUrl="http://www.example.com"</strong> /&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadMenu&gt;</para>
		/// 	</para>
		/// </example>
		/// <remarks>
		/// Use the <strong>NavigateUrl</strong> property to specify the URL to link to when
		/// the item is clicked. Use "~" (tilde) in front of an URL within the same ASP.NET
		/// application. When specifying external URL do not forget the protocol (e.g.
		/// "http://").
		/// </remarks>
		// Token: 0x17003C1E RID: 15390
		// (get) Token: 0x0600BA66 RID: 47718 RVA: 0x00297DF9 File Offset: 0x00295FF9
		// (set) Token: 0x0600BA67 RID: 47719 RVA: 0x00297E01 File Offset: 0x00296001
		[Description("The URL to which the menu item navigates when selected.")]
		[UrlProperty]
		[Category("Navigation")]
		[Editor("Telerik.Web.Design.ControlItemUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[Bindable(true)]
		public override string NavigateUrl
		{
			get
			{
				return base.NavigateUrl;
			}
			set
			{
				base.NavigateUrl = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether clicking on the item will
		/// postback.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the menu item should postback; otherwise
		///     <strong>false</strong>. By default all the items will postback provided the user
		///     has subscribed to the <see cref="E:Telerik.Web.UI.RadMenu.ItemClick">ItemClick</see> event.
		/// </value>
		/// <remarks>
		///     If you subscribe to the <see cref="E:Telerik.Web.UI.RadMenu.ItemClick">ItemClick</see> all menu
		///     items will postback. To turn off that behavior you should set the
		///     <strong>PostBack</strong> property to <strong>false</strong>. This property cannot
		///     be set in design time.
		/// </remarks>
		// Token: 0x17003C1F RID: 15391
		// (get) Token: 0x0600BA68 RID: 47720 RVA: 0x00297E0A File Offset: 0x0029600A
		// (set) Token: 0x0600BA69 RID: 47721 RVA: 0x00297E2B File Offset: 0x0029602B
		[Description("Whether the item should postback")]
		[DefaultValue(true)]
		public bool PostBack
		{
			get
			{
				return (bool)(this.ViewState["PostBack"] ?? true);
			}
			set
			{
				this.ViewState["PostBack"] = value;
			}
		}

		/// <summary>Gets the <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> instance which contains the item.</summary>
		/// <remarks>
		///     Use this property to obtain an instance to the
		///     <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> object containing the item.
		/// </remarks>		
		// Token: 0x17003C20 RID: 15392
		// (get) Token: 0x0600BA6A RID: 47722 RVA: 0x00297E43 File Offset: 0x00296043
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public RadMenu Menu
		{
			get
			{
				return (RadMenu)base.Container;
			}
		}

		/// <summary>
		/// Sets or gets whether the item is separator. It also represents a logical state of
		/// the item. Might be used in some applications for keyboard navigation to omit processing
		/// items that are marked as separators.
		/// </summary>
		// Token: 0x17003C21 RID: 15393
		// (get) Token: 0x0600BA6B RID: 47723 RVA: 0x00297E50 File Offset: 0x00296050
		// (set) Token: 0x0600BA6C RID: 47724 RVA: 0x00297E71 File Offset: 0x00296071
		[DefaultValue(false)]
		[Description("Sets/gets that the item is separator. It also represents a logical state of the item. Might be used in some applications like keyboard navigation to omit processing of items that are marked like separators.")]
		[Category("Behavior")]
		public bool IsSeparator
		{
			get
			{
				return (bool)(this.ViewState["IsSeparator"] ?? false);
			}
			set
			{
				this.ViewState["IsSeparator"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the item is selected.
		/// </summary>
		/// <value>
		/// <c>True</c> if the item is selected; otherwise <c>false</c>. The default value is
		/// <c>false</c>.
		/// </value>
		/// <remarks>
		/// Only one item can be selected.
		/// </remarks>
		// Token: 0x17003C22 RID: 15394
		// (get) Token: 0x0600BA6D RID: 47725 RVA: 0x00297E89 File Offset: 0x00296089
		// (set) Token: 0x0600BA6E RID: 47726 RVA: 0x00297EB9 File Offset: 0x002960B9
		[Category("Behavior")]
		[Description("Whether the item is selected or not")]
		[DefaultValue(false)]
		public bool Selected
		{
			get
			{
				if (base.Container == null)
				{
					return this._selected;
				}
				return (bool)(this.ViewState["Selected"] ?? false);
			}
			set
			{
				if (base.Container == null)
				{
					this._selected = value;
					return;
				}
				if (value && this.Menu != null)
				{
					this.Menu.ClearSelectedItem();
				}
				this.ViewState["Selected"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the menu item is
		/// disabled.
		/// </summary>
		/// <value>
		/// The CSS class applied when the menu item is disabled. The default value is
		/// <strong>"disabled"</strong>.
		/// </value>
		/// <remarks>
		/// By default the visual appearance of disabled menu items is defined in the skin CSS
		/// file. You can use the <strong>DisabledCssClass</strong> property to specify unique
		/// appearance for the menu item when it is disabled.
		/// </remarks>
		// Token: 0x17003C23 RID: 15395
		// (get) Token: 0x0600BA6F RID: 47727 RVA: 0x00297EF7 File Offset: 0x002960F7
		// (set) Token: 0x0600BA70 RID: 47728 RVA: 0x00297F17 File Offset: 0x00296117
		[DefaultValue("rmDisabled")]
		[Description("CSS Class name applied to the menu item when it is disabled.")]
		[Category("Appearance")]
		public new string DisabledCssClass
		{
			get
			{
				return (string)(this.ViewState["DisabledCssClass"] ?? "rmDisabled");
			}
			set
			{
				this.ViewState["DisabledCssClass"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the menu item is
		/// opened (its child items are visible).
		/// </summary>
		/// <value>
		/// The CSS class applied when the menu item is opened. The default value is
		/// <strong>"expanded"</strong>.
		/// </value>
		/// <remarks>
		/// By default the visual appearance of opened menu items is defined in the skin CSS
		/// file. You can use the <strong>ExpandedCssClass</strong> property to specify unique
		/// appearance for the menu item when it is opened.
		/// </remarks>
		// Token: 0x17003C24 RID: 15396
		// (get) Token: 0x0600BA71 RID: 47729 RVA: 0x00297F2A File Offset: 0x0029612A
		// (set) Token: 0x0600BA72 RID: 47730 RVA: 0x00297F4A File Offset: 0x0029614A
		[Description("CSS class applied to the menu item when it is expanded.")]
		[Category("Appearance")]
		[DefaultValue("rmExpanded")]
		public string ExpandedCssClass
		{
			get
			{
				return (string)(this.ViewState["ExpandedCssClass"] ?? "rmExpanded");
			}
			set
			{
				this.ViewState["ExpandedCssClass"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the menu item is
		/// focused.
		/// </summary>
		/// <value>
		/// The CSS class applied when the menu item is focused. The default value is
		/// <strong>"focused"</strong>.
		/// </value>
		/// <remarks>
		/// By default the visual appearance of focused menu items is defined in the skin CSS
		/// file. You can use the <strong>FocusedCssClass</strong> property to specify unique
		/// appearance for the menu item when it is focused.
		/// </remarks>
		// Token: 0x17003C25 RID: 15397
		// (get) Token: 0x0600BA73 RID: 47731 RVA: 0x00297F5D File Offset: 0x0029615D
		// (set) Token: 0x0600BA74 RID: 47732 RVA: 0x00297F7D File Offset: 0x0029617D
		[Description("CSS class applied to the menu item when it is focused.")]
		[Category("Appearance")]
		[DefaultValue("rmFocused")]
		public string FocusedCssClass
		{
			get
			{
				return (string)(this.ViewState["FocusedCssClass"] ?? "rmFocused");
			}
			set
			{
				this.ViewState["FocusedCssClass"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the item is
		/// selected.
		/// </summary>
		/// <remarks>
		/// By default the visual appearance of selected items is defined in the skin CSS
		/// file. You can use the <strong>SelectedCssClass</strong> property to specify unique
		/// appearance for a item when it is selected.
		/// </remarks>
		// Token: 0x17003C26 RID: 15398
		// (get) Token: 0x0600BA75 RID: 47733 RVA: 0x00297F90 File Offset: 0x00296190
		// (set) Token: 0x0600BA76 RID: 47734 RVA: 0x00297FB0 File Offset: 0x002961B0
		[Description("Applied when the item is selected")]
		[DefaultValue("rmSelected")]
		[Category("Appearance")]
		public string SelectedCssClass
		{
			get
			{
				return (string)(this.ViewState["SelectedCssClass"] ?? "rmSelected");
			}
			set
			{
				this.ViewState["SelectedCssClass"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when the menu item is
		/// clicked.
		/// </summary>
		/// <value>
		/// The CSS class applied when the menu item is clicked. The default value is
		/// <strong>"clicked"</strong>.
		/// </value>
		/// <example>
		/// By default the visual appearance of clicked menu items is defined in the skin CSS
		/// file. You can use the <strong>ClickedCssClass</strong> property to specify unique
		/// appearance for the menu item when it is clicked.
		/// </example>
		// Token: 0x17003C27 RID: 15399
		// (get) Token: 0x0600BA77 RID: 47735 RVA: 0x00297FC3 File Offset: 0x002961C3
		// (set) Token: 0x0600BA78 RID: 47736 RVA: 0x00297FE3 File Offset: 0x002961E3
		[Category("Appearance")]
		[DefaultValue("rmClicked")]
		[Description("CSS class applied to the menu item when it is clicked.")]
		public string ClickedCssClass
		{
			get
			{
				return (string)(this.ViewState["ClickedCssClass"] ?? "rmClicked");
			}
			set
			{
				this.ViewState["ClickedCssClass"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the Cascading Style Sheet (CSS) class applied on the outmost item element (&lt;LI&gt;).
		/// </summary>
		/// <value>
		/// 	The CSS class applied on the wrapping element (&lt;LI&gt;). The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	You can use the <b>OuterCssClass</b> property to specify unique
		/// 	appearance for the item.
		/// </remarks>
		// Token: 0x17003C28 RID: 15400
		// (get) Token: 0x0600BA79 RID: 47737 RVA: 0x00297FF6 File Offset: 0x002961F6
		// (set) Token: 0x0600BA7A RID: 47738 RVA: 0x00298016 File Offset: 0x00296216
		[Description("CSS Class name applied on the outmost item wrapper (<LI>).")]
		[Category("Appearance")]
		[DefaultValue("")]
		public string OuterCssClass
		{
			get
			{
				return (string)(this.ViewState["OuterCssClass"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OuterCssClass"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class
		/// that contains the sprite image for this Item and the positioning for it.
		/// </summary>
		/// <value>
		/// The CSS that is used in sprite image scenarios.
		/// <strong>String.Empty</strong>.
		/// </value>
		/// <remarks>
		/// By default, the image in an Item is defined by the <strong>ImageUrl</strong> property.
		/// You can use <strong>SpriteCssClass</strong> to specify a class that will position a sprite
		/// instead of using image. The CssClasss is applied when EnableImageSprite property is set to true.
		/// </remarks>
		// Token: 0x17003C29 RID: 15401
		// (get) Token: 0x0600BA7B RID: 47739 RVA: 0x00298029 File Offset: 0x00296229
		// (set) Token: 0x0600BA7C RID: 47740 RVA: 0x00298049 File Offset: 0x00296249
		[Category("Appearance")]
		[DefaultValue("")]
		[Description("The CSS that is used in sprite image scenarios.")]
		public string SpriteCssClass
		{
			get
			{
				return (string)(this.ViewState["SpriteCssClass"] ?? string.Empty);
			}
			set
			{
				this.ViewState["SpriteCssClass"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the target window or frame to display the Web page content linked to
		/// when the menu item is clicked.
		/// </summary>
		/// <value>
		/// 	<para>The target window or frame to load the Web page linked to when the Item is
		///     selected. Values must begin with a letter in the range of a through z (case
		///     insensitive), except for the following special values, which begin with an
		///     underscore:</para>
		/// 	<para>
		/// 		<list type="Itemle">
		/// 			<item>
		/// 				<term>_blank</term>
		/// 				<description>Renders the content in a new window without
		///                 frames.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_parent</term>
		/// 				<description>Renders the content in the immediate frameset
		///                 parent.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_self</term>
		/// 				<description>Renders the content in the frame with focus.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_top</term>
		/// 				<description>Renders the content in the full window without
		///                 frames.</description>
		/// 			</item>
		/// 		</list>
		/// 	</para>The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Use the <b>Target</b> property to specify the frame or window that displays the
		///         Web page linked to when the menu item is clicked. The Web page is specified by
		///         setting the <see cref="P:Telerik.Web.UI.RadMenuItem.NavigateUrl">NavigateUrl</see> property.
		///     </para>
		/// 	<para>If this property is not set, the Web page specified by the
		///     <strong>NavigateUrl</strong> property is loaded in the current window.</para>
		/// </remarks>
		/// <example>
		/// 	<para>The following example demonstrates how to use the <strong>Target</strong>
		///     property</para>
		/// 	<para>ASPX:</para>
		/// 	<para>&lt;telerik:RadMenu runat="server" ID="RadMenu1"&gt;</para>
		/// 	<para>&lt;Items&gt;</para>
		/// 	<para>&lt;telerik:RadMenuItem <strong>Target="_blank"</strong>
		///     NavigateUrl="http://www.google.com" /&gt;</para>
		/// 	<para>&lt;/Items&gt;</para>
		/// 	<para>&lt;/telerik:RadMenu&gt;</para>
		/// </example>
		// Token: 0x17003C2A RID: 15402
		// (get) Token: 0x0600BA7D RID: 47741 RVA: 0x0029805C File Offset: 0x0029625C
		// (set) Token: 0x0600BA7E RID: 47742 RVA: 0x00298064 File Offset: 0x00296264
		[Description("The navigation target used when the menu item is selected.")]
		[DefaultValue("")]
		[Category("Navigation")]
		[TypeConverter(typeof(TargetConverter))]
		public override string Target
		{
			get
			{
				return base.Target;
			}
			set
			{
				base.Target = value;
			}
		}

		/// <summary>
		/// Manages the item level of a particular Item instance. This property allows easy
		/// implementation/separation of the menu items in levels.
		/// </summary>
		// Token: 0x17003C2B RID: 15403
		// (get) Token: 0x0600BA7F RID: 47743 RVA: 0x0029806D File Offset: 0x0029626D
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int Level
		{
			get
			{
				if (this.Owner is RadContextMenu)
				{
					return 1;
				}
				if (this.Owner is RadMenu || this.Owner == null)
				{
					return 0;
				}
				return ((RadMenuItem)this.Owner).Level + 1;
			}
		}

		/// <summary>Gets or sets the path to an image to display for the item.</summary>
		/// <value>
		/// The path to the image to display for the item. The default value is empty
		/// string.
		/// </value>
		/// <remarks>
		/// Use the <strong>ImageUrl</strong> property to specify the image for the item. If
		/// the <strong>ImageUrl</strong> property is set to empty string no image will be
		/// rendered. Use "~" (tilde) when referring to images within the current ASP.NET
		/// application.
		/// </remarks>
		/// <example>
		/// 	<para>The following example demonstrates how to specify the image to display for
		///     the item using the <strong>ImageUrl</strong> property.</para>
		/// 	<para>
		/// 		<para class="sourcecode">&lt;telerik:RadMenu id="RadMenu1"
		///         runat="server"&gt;<br />
		///         &lt;Items&gt;<br />
		///         &lt;telerik:RadMenuItem <strong>ImageUrl="~/Img/inbox.gif"</strong> Text="Index"
		///         /&gt;<br />
		///         &lt;telerik:RadMenuItem <strong>ImageUrl="~/Img/outbox.gif"</strong> Text="Outbox"
		///         /&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadMenu&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17003C2C RID: 15404
		// (get) Token: 0x0600BA80 RID: 47744 RVA: 0x002980A7 File Offset: 0x002962A7
		// (set) Token: 0x0600BA81 RID: 47745 RVA: 0x002980AF File Offset: 0x002962AF
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Category("Appearance")]
		[UrlProperty]
		[Description("The URL for the image for the Item.")]
		[DefaultValue("")]
		public override string ImageUrl
		{
			get
			{
				return base.ImageUrl;
			}
			set
			{
				base.ImageUrl = value;
			}
		}

		/// <summary>
		/// Gets or sets the path to an image to display for the item when the user moves the
		/// mouse over the item.
		/// </summary>
		/// <value>
		/// The path to the image to display when the user moves the mouse over the item. The
		/// default value is empty string.
		/// </value>
		/// <example>
		/// 	<para class="sourcecode">&lt;telerik:RadMenu id="RadMenu1" runat="server"&gt;<br />
		///     &lt;Items&gt;<br />
		///     &lt;telerik:RadMenuItem ImageUrl="~/Img/inbox.gif"
		///     <strong>HoveredImageUrl="~/Img/inboxOver.gif"</strong> Text="Index" /&gt;<br />
		///     &lt;telerik:RadMenuItem ImageUrl="~/Img/outbox.gif"
		///     <strong>HoveredImageUrl="~/Img/outboxOver.gif"</strong> Text="Outbox" /&gt;<br />
		///     &lt;/Items&gt;<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// Use the <strong>HoveredImageUrl</strong> property to specify the image that will be
		/// used when the user moves the mouse over the item. If the <strong>HoveredImageUrl</strong>
		/// property is set to empty string the image specified by the <strong>ImageUrl</strong>
		/// property will be used. Use "~" (tilde) when referring to images within the current
		/// ASP.NET application.
		/// </remarks>
		// Token: 0x17003C2D RID: 15405
		// (get) Token: 0x0600BA82 RID: 47746 RVA: 0x002980B8 File Offset: 0x002962B8
		// (set) Token: 0x0600BA83 RID: 47747 RVA: 0x002980C0 File Offset: 0x002962C0
		[Category("Appearance")]
		[Description("The URL for the image when the mouse moves over the item.")]
		[DefaultValue("")]
		[UrlProperty]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		public override string HoveredImageUrl
		{
			get
			{
				return base.HoveredImageUrl;
			}
			set
			{
				base.HoveredImageUrl = value;
			}
		}

		/// <summary>
		/// Gets or sets the path to an image to display for the item when the user clicks the
		/// item.
		/// </summary>
		/// <value>
		/// The path to the image to display when the user clicks the item. The default value
		/// is empty string.
		/// </value>
		/// <example>
		/// 	<para class="sourcecode">&lt;telerik:RadMenu id="RadMenu1" runat="server"&gt;<br />
		///     &lt;Items&gt;<br />
		///     &lt;telerik:RadMenuItem ImageUrl="~/Img/inbox.gif"
		///     <strong>ClickedImageUrl="~/Img/inboxClicked.gif"</strong> Text="Index" /&gt;<br />
		///     &lt;telerik:RadMenuItem ImageUrl="~/Img/outbox.gif"
		///     <strong>ClickedImageUrl="~/Img/outboxClicked.gif"</strong> Text="Outbox"
		///     /&gt;<br />
		///     &lt;/Items&gt;<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// Use the <strong>ClickedImageUrl</strong> property to specify the image that will be
		/// used when the user clicks the item. If the <strong>ClickedImageUrl</strong>
		/// property is set to empty string the image specified by the <strong>ImageUrl</strong>
		/// property will be used. Use "~" (tilde) when referring to images within the current
		/// ASP.NET application.
		/// </remarks>
		// Token: 0x17003C2E RID: 15406
		// (get) Token: 0x0600BA84 RID: 47748 RVA: 0x002980C9 File Offset: 0x002962C9
		// (set) Token: 0x0600BA85 RID: 47749 RVA: 0x002980E9 File Offset: 0x002962E9
		[UrlProperty]
		[Category("Appearance")]
		[Description("The URL for the image when the item is clicked.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		public string ClickedImageUrl
		{
			get
			{
				return (string)(this.ViewState["ClickedImageUrl"] ?? string.Empty);
			}
			set
			{
				this.ViewState["ClickedImageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the path to an image to display when the items is disabled.</summary>
		/// <value>
		/// The path to the image to display when the item is disabled. The default value is
		/// empty string.
		/// </value>
		/// <remarks>
		/// Use the <strong>DisabledImageUrl</strong> property to specify the image that will
		/// be used when the item is disabled. If the <strong>DisabledImageUrl</strong> property is
		/// set to empty string the image specified by the <strong>ImageUrl</strong> property will
		/// be used. Use "~" (tilde) when referring to images within the current ASP.NET
		/// application.
		/// </remarks>
		/// <example>
		/// 	<para class="sourcecode">&lt;telerik:RadMenu id="RadMenu1" runat="server"&gt;<br />
		///     &lt;Items&gt;<br />
		///     &lt;telerik:RadMenuItem ImageUrl="~/Img/inbox.gif"
		///     <strong>DisabledImageUrl="~/Img/inboxDisabled.gif"</strong> Text="Index"
		///     /&gt;<br />
		///     &lt;telerik:RadMenuItem ImageUrl="~/Img/outbox.gif"
		///     <strong>DisabledImageUrl="~/Img/outboxDisabled.gif"</strong> Text="Outbox"
		///     /&gt;<br />
		///     &lt;/Items&gt;<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		// Token: 0x17003C2F RID: 15407
		// (get) Token: 0x0600BA86 RID: 47750 RVA: 0x002980FC File Offset: 0x002962FC
		// (set) Token: 0x0600BA87 RID: 47751 RVA: 0x0029811C File Offset: 0x0029631C
		[Category("Appearance")]
		[UrlProperty]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		public string DisabledImageUrl
		{
			get
			{
				return (string)(this.ViewState["DisabledImageUrl"] ?? string.Empty);
			}
			set
			{
				this.ViewState["DisabledImageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the path to an image to display when the items is expanded.</summary>
		/// <value>
		/// The path to the image to display when the item is expanded. The default value is
		/// empty string.
		/// </value>
		/// <example>
		/// 	<para class="sourcecode">&lt;telerik:RadMenu id="RadMenu1" runat="server"&gt;<br />
		///     &lt;Items&gt;<br />
		///     &lt;telerik:RadMenuItem ImageUrl="~/Img/inbox.gif"
		///     <strong>ExpandedImageUrl="~/Img/inboxExpanded.gif"</strong> Text="Index"
		///     /&gt;<br />
		///     &lt;telerik:RadMenuItem ImageUrl="~/Img/outbox.gif"
		///     <strong>ExpandedImageUrl="~/Img/outboxExpanded.gif"</strong> Text="Outbox"
		///     /&gt;<br />
		///     &lt;/Items&gt;<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// Use the <strong>ExpandedImageUrl</strong> property to specify the image that will
		/// be used when the item is expanded. If the <strong>ExpandedImageUrl</strong> property is
		/// set to empty string the image specified by the <strong>ImageUrl</strong> property will
		/// be used. Use "~" (tilde) when referring to images within the current ASP.NET
		/// application.
		/// </remarks>
		// Token: 0x17003C30 RID: 15408
		// (get) Token: 0x0600BA88 RID: 47752 RVA: 0x0029812F File Offset: 0x0029632F
		// (set) Token: 0x0600BA89 RID: 47753 RVA: 0x0029814F File Offset: 0x0029634F
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[UrlProperty]
		[Category("Appearance")]
		[DefaultValue("")]
		public string ExpandedImageUrl
		{
			get
			{
				return (string)(this.ViewState["ExpandedImageUrl"] ?? string.Empty);
			}
			set
			{
				this.ViewState["ExpandedImageUrl"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value specifying the URL of the image rendered when the item is selected.
		/// </summary>
		/// <remarks>
		/// If the <c>SelectedImageUrl</c> property is not set the <see cref="P:Telerik.Web.UI.RadMenuItem.ImageUrl">ImageUrl</see>
		/// property will be used when the node is selected.
		/// </remarks>
		// Token: 0x17003C31 RID: 15409
		// (get) Token: 0x0600BA8A RID: 47754 RVA: 0x00298162 File Offset: 0x00296362
		// (set) Token: 0x0600BA8B RID: 47755 RVA: 0x00298182 File Offset: 0x00296382
		[Category("Appearance")]
		[DefaultValue("")]
		[Description("The image used when the item is selected.")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[UrlProperty]
		public string SelectedImageUrl
		{
			get
			{
				return (string)(this.ViewState["SelectedImageUrl"] ?? string.Empty);
			}
			set
			{
				this.ViewState["SelectedImageUrl"] = value;
			}
		}

		/// <summary>
		/// Instantiates the ContentTemplate inside the Content. 
		/// Clears all existing controls in the Content before that.
		/// </summary>
		// Token: 0x0600BA8C RID: 47756 RVA: 0x00298198 File Offset: 0x00296398
		public void ApplyContentTemplate()
		{
			if (this._contentTemplate != null)
			{
				if (this._content == null)
				{
					this._content = new MenuItemContentTemplateContainer(this);
					this.Controls.Add(this._content);
				}
				this._content.Controls.Clear();
				this._contentTemplate.InstantiateIn(this._content);
			}
		}

		/// <summary>
		/// Highlights the path from the item to the top of the menu.
		/// </summary>
		/// <remarks>
		/// The <c>HighlightPath</c> method applies the "rmFocused" CSS class to the item and
		/// his ancestor items. As a results the "path" from the top level to that specific item
		/// is highlighted.
		/// </remarks>
		// Token: 0x0600BA8D RID: 47757 RVA: 0x002981F4 File Offset: 0x002963F4
		public void HighlightPath()
		{
			for (RadMenuItem radMenuItem = this; radMenuItem != null; radMenuItem = radMenuItem.Owner as RadMenuItem)
			{
				if (!radMenuItem.CssClass.Contains("rmSelected"))
				{
					radMenuItem.CssClass = (radMenuItem.CssClass + " rmSelected").Trim();
				}
			}
		}

		/// <summary>
		/// Removes the item from its container
		/// </summary>
		// Token: 0x0600BA8E RID: 47758 RVA: 0x00298241 File Offset: 0x00296441
		public void Remove()
		{
			if (this.Owner == null)
			{
				return;
			}
			this.Owner.Items.Remove(this);
		}

		/// <summary>Creates a copy of the current <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> object.</summary>
		/// <returns>A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> which is a copy of the current one.</returns>
		/// <remarks>
		/// Use the <strong>Clone</strong> method to create a copy of the current item. All
		/// properties of the clone are set to the same values as the current ones. Child items are
		/// not cloned.
		/// </remarks>
		// Token: 0x0600BA8F RID: 47759 RVA: 0x00298260 File Offset: 0x00296460
		public RadMenuItem Clone()
		{
			RadMenuItem radMenuItem = new RadMenuItem
			{
				Enabled = this.Enabled,
				ImageUrl = this.ImageUrl,
				HoveredImageUrl = this.HoveredImageUrl,
				NavigateUrl = this.NavigateUrl,
				Target = this.Target,
				Text = this.Text,
				ToolTip = this.ToolTip,
				Value = this.Value,
				Visible = this.Visible
			};
			foreach (object obj in base.Attributes.Keys)
			{
				string text = (string)obj;
				radMenuItem.Attributes[text] = base.Attributes[text];
			}
			return radMenuItem;
		}

		// Token: 0x0600BA90 RID: 47760 RVA: 0x00298348 File Offset: 0x00296548
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		// Token: 0x17003C32 RID: 15410
		// (get) Token: 0x0600BA91 RID: 47761 RVA: 0x00298350 File Offset: 0x00296550
		protected internal override IDictionary<string, string> PropertyMappings
		{
			get
			{
				return new Dictionary<string, string>
				{
					{ "CssClassClicked", "ClickedCssClass" },
					{ "CssClassDisabled", "DisabledCssClass" },
					{ "Href", "NavigateUrl" },
					{ "Image", "ImageUrl" },
					{ "ImageOver", "HoveredImageUrl" },
					{ "Key", "AccessKey" },
					{ "LeftLogo", "ImageUrl" },
					{ "LeftLogoOver", "HoveredImageUrl" }
				};
			}
		}

		// Token: 0x17003C33 RID: 15411
		// (get) Token: 0x0600BA92 RID: 47762 RVA: 0x002983E8 File Offset: 0x002965E8
		internal override bool Templated
		{
			get
			{
				if (base.TemplateInstantiated)
				{
					return true;
				}
				if (!this._controlsTraversed)
				{
					this._controlsTraversed = true;
					foreach (object obj in this.Controls)
					{
						Control control = (Control)obj;
						if (!this.IsChildControl(control) && !control.Equals(this.ContentTemplateContainer))
						{
							this._templated = true;
							break;
						}
					}
				}
				return this._templated;
			}
		}

		// Token: 0x17003C34 RID: 15412
		// (get) Token: 0x0600BA93 RID: 47763 RVA: 0x0029847C File Offset: 0x0029667C
		protected virtual IRenderer Renderer
		{
			get
			{
				if (this._renderer == null)
				{
					this._renderer = this.CreateItemRenderer();
				}
				return this._renderer;
			}
		}

		// Token: 0x17003C35 RID: 15413
		// (get) Token: 0x0600BA94 RID: 47764 RVA: 0x00298498 File Offset: 0x00296698
		protected internal virtual bool HasContentTemplate
		{
			get
			{
				return this._contentTemplate != null || (this._content != null && this._content.Controls.Count > 0);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> class.</summary>
		/// <remarks>
		///     Use this constructor to create and initialize a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> class using default values.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to add items to
		///     <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> controls. 
		///     <code lang="CS" title="[New Example]">
		/// RadMenuItem item = new RadMenuItem();
		/// item.Text = "News";
		/// item.NavigateUrl = "~/News.aspx";
		///
		/// RadMenu1.Items.Add(item);
		///     </code>
		/// 	<code lang="VB" title="[New Example]">
		/// Dim item As New RadMenuItem()
		/// item.Text = "News"
		/// item.NavigateUrl = "~/News.aspx"
		///
		/// RadMenu1.Items.Add(item)
		///     </code>
		/// </example>
		// Token: 0x0600BA95 RID: 47765 RVA: 0x002984C1 File Offset: 0x002966C1
		public RadMenuItem()
		{
			this._groupSettings = new RadMenuItemGroupSettings(this.ViewState, this);
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> class with the
		///     specified text data.
		/// </summary>
		/// <remarks>
		/// 	<para>
		///         Use this constructor to create and initialize a new instance of the
		///         <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> class using the specified text.
		///     </para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to add items to
		///     <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> controls. 
		///     <code lang="CS" title="[New Example]">
		/// RadMenuItem item = new RadMenuItem("News");
		///
		/// RadMenu1.Items.Add(item);
		///     </code>
		/// 	<code lang="VB" title="[New Example]">
		/// Dim item As New RadMenuItem("News")
		///
		/// RadMenu1.Items.Add(item)
		///     </code>
		/// </example>
		/// <param name="text">
		///     The text of the item. The <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property is set to the value
		///     of this parameter.
		/// </param>
		// Token: 0x0600BA96 RID: 47766 RVA: 0x002984DB File Offset: 0x002966DB
		public RadMenuItem(string text)
			: this()
		{
			this.Text = text;
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> class with the
		///     specified text and URL to navigate to.
		/// </summary>
		/// <remarks>
		/// 	<para>
		///         Use this constructor to create and initialize a new instance of the
		///         <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> class using the specified text and URL.
		///     </para>
		/// </remarks>
		/// <example>
		///     This example demonstrates how to add items to <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see>
		///     controls. 
		///     <code lang="CS" title="[New Example]">
		/// RadMenuItem item = new RadMenuItem("News", "~/News.aspx");
		///
		/// RadMenu1.Items.Add(item);
		///     </code>
		/// 	<code lang="VB" title="[New Example]">
		/// Dim item As New RadMenuItem("News", "~/News.aspx")
		///
		/// RadMenu1.Items.Add(item)
		///     </code>
		/// </example>
		/// <param name="text">
		///     The text of the item. The <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property is set to the value
		///     of this parameter.
		/// </param>
		/// <param name="navigateUrl">
		///     The url which the item will navigate to. The
		///     <see cref="P:Telerik.Web.UI.RadMenuItem.NavigateUrl">NavigateUrl</see> property is set to the value of this
		///     parameter.
		/// </param>
		// Token: 0x0600BA97 RID: 47767 RVA: 0x002984EA File Offset: 0x002966EA
		public RadMenuItem(string text, string navigateUrl)
			: this(text)
		{
			this.NavigateUrl = navigateUrl;
		}

		// Token: 0x0600BA98 RID: 47768 RVA: 0x002984FA File Offset: 0x002966FA
		protected internal virtual IRenderer CreateItemRenderer()
		{
			return RendererFactory.CreateItemRenderer(this);
		}

		// Token: 0x0600BA99 RID: 47769 RVA: 0x00298502 File Offset: 0x00296702
		protected override ControlItemCollection CreateChildItemCollection()
		{
			return new RadMenuItemCollection(this);
		}

		// Token: 0x0600BA9A RID: 47770 RVA: 0x0029850A File Offset: 0x0029670A
		protected internal override void SetItemContainer(ControlItemContainer itemContainer)
		{
			base.SetItemContainer(itemContainer);
			if (this._selected)
			{
				this.Selected = true;
				this._selected = false;
			}
		}

		// Token: 0x0600BA9B RID: 47771 RVA: 0x00298529 File Offset: 0x00296729
		protected override void ReadXmlForChildren(XmlReader reader)
		{
			do
			{
				reader.Read();
			}
			while (reader.NodeType == XmlNodeType.Comment);
			XmlPersister.Deserialize(this.GroupSettings, null, null, reader, false);
			base.ReadXmlForChildren(reader);
		}

		// Token: 0x0600BA9C RID: 47772 RVA: 0x00298554 File Offset: 0x00296754
		protected override void WriteXmlForChildren(XmlWriter writer)
		{
			if (this.GroupSettings.ShouldSerialize() || this.Items.Count > 0)
			{
				writer.WriteStartElement("Group");
				this.GroupSettings.SerializeTo(writer);
			}
			base.WriteXmlForChildren(writer);
			if (this.GroupSettings.ShouldSerialize() || this.Items.Count > 0)
			{
				writer.WriteEndElement();
			}
		}

		// Token: 0x0600BA9D RID: 47773 RVA: 0x002985BC File Offset: 0x002967BC
		protected internal override void LoadFromDictionary(IDictionary<string, object> dictionary)
		{
			base.LoadFromDictionary(dictionary);
			if (dictionary.ContainsKey("expandMode"))
			{
				this.ExpandMode = (MenuItemExpandMode)dictionary["expandMode"];
			}
			if (dictionary.ContainsKey("selected"))
			{
				this.Selected = (bool)dictionary["selected"];
			}
			if (dictionary.ContainsKey("navigateUrl"))
			{
				this.NavigateUrl = (string)dictionary["navigateUrl"];
			}
			if (dictionary.ContainsKey("postBack"))
			{
				this.PostBack = Convert.ToBoolean(dictionary["postBack"]);
			}
			if (dictionary.ContainsKey("target"))
			{
				this.Target = (string)dictionary["target"];
			}
			if (dictionary.ContainsKey("isSeparator"))
			{
				this.IsSeparator = Convert.ToBoolean(dictionary["isSeparator"]);
			}
			if (dictionary.ContainsKey("cssClass"))
			{
				this.CssClass = dictionary["cssClass"].ToString();
			}
			if (dictionary.ContainsKey("disabledCssClass"))
			{
				this.DisabledCssClass = (string)dictionary["disabledCssClass"];
			}
			if (dictionary.ContainsKey("expandedCssClass"))
			{
				this.ExpandedCssClass = (string)dictionary["expandedCssClass"];
			}
			if (dictionary.ContainsKey("focusedCssClass"))
			{
				this.FocusedCssClass = (string)dictionary["focusedCssClass"];
			}
			if (dictionary.ContainsKey("clickedCssClass"))
			{
				this.ClickedCssClass = (string)dictionary["clickedCssClass"];
			}
			if (dictionary.ContainsKey("imageUrl"))
			{
				this.ImageUrl = (string)dictionary["imageUrl"];
			}
			if (dictionary.ContainsKey("hoveredImageUrl"))
			{
				this.HoveredImageUrl = (string)dictionary["hoveredImageUrl"];
			}
			if (dictionary.ContainsKey("clickedImageUrl"))
			{
				this.ClickedImageUrl = (string)dictionary["clickedImageUrl"];
			}
			if (dictionary.ContainsKey("disabledImageUrl"))
			{
				this.DisabledImageUrl = (string)dictionary["disabledImageUrl"];
			}
			if (dictionary.ContainsKey("expandedImageUrl"))
			{
				this.ExpandedImageUrl = (string)dictionary["expandedImageUrl"];
			}
		}

		// Token: 0x0600BA9E RID: 47774 RVA: 0x00298800 File Offset: 0x00296A00
		internal override void PopulateFromDataItem(PropertyDescriptorCache properties, object dataItem, string dataMember, int depth)
		{
			base.PopulateFromDataItem(properties, dataItem, dataMember, depth);
			if (dataItem is INavigateUIData)
			{
				IHierarchyData hierarchyData = dataItem as IHierarchyData;
				if (string.Equals(hierarchyData.Path, this.Menu.CurrentSiteMapUrl, StringComparison.OrdinalIgnoreCase))
				{
					this.HighlightPath();
				}
			}
		}

		// Token: 0x0600BA9F RID: 47775 RVA: 0x00298846 File Offset: 0x00296A46
		protected override void CreateChildControls()
		{
			if (this._content != null)
			{
				this.Controls.Add(this._content);
			}
			base.CreateChildControls();
		}

		// Token: 0x0600BAA0 RID: 47776 RVA: 0x00298867 File Offset: 0x00296A67
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.HasContentTemplate && this.Items.Count > 0)
			{
				throw new MenuItemTemplateException("Cannot set ContentTemplate on a RadMenuItem, which has child Items.");
			}
		}

		// Token: 0x17003C36 RID: 15414
		// (get) Token: 0x0600BAA1 RID: 47777 RVA: 0x00298891 File Offset: 0x00296A91
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return this.Renderer.TagKey;
			}
		}

		// Token: 0x17003C37 RID: 15415
		// (get) Token: 0x0600BAA2 RID: 47778 RVA: 0x0029889E File Offset: 0x00296A9E
		internal string CurrentImageUrl
		{
			get
			{
				if (!this.Enabled && !string.IsNullOrEmpty(this.DisabledImageUrl))
				{
					return this.DisabledImageUrl;
				}
				if (this.Selected && !string.IsNullOrEmpty(this.SelectedImageUrl))
				{
					return this.SelectedImageUrl;
				}
				return this.ImageUrl;
			}
		}

		// Token: 0x17003C38 RID: 15416
		// (get) Token: 0x0600BAA3 RID: 47779 RVA: 0x002988DE File Offset: 0x00296ADE
		internal bool ShouldRenderLink
		{
			get
			{
				return !this.IsSeparator && !this.Templated;
			}
		}

		// Token: 0x17003C39 RID: 15417
		// (get) Token: 0x0600BAA4 RID: 47780 RVA: 0x002988F4 File Offset: 0x00296AF4
		internal bool IsFirstVisibleItem
		{
			get
			{
				if (base.Index == 0 && this.Visible)
				{
					return true;
				}
				for (int i = base.Index - 1; i > -1; i--)
				{
					if (this.Owner.Items[i].Visible)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17003C3A RID: 15418
		// (get) Token: 0x0600BAA5 RID: 47781 RVA: 0x00298941 File Offset: 0x00296B41
		internal bool HasMultipleColumns
		{
			get
			{
				return this.GroupSettings.RepeatColumnsResolved > 1;
			}
		}

		// Token: 0x17003C3B RID: 15419
		// (get) Token: 0x0600BAA6 RID: 47782 RVA: 0x00298954 File Offset: 0x00296B54
		internal bool ShouldRenderScrollWrap
		{
			get
			{
				return !this.HasMultipleColumns && (!this.GroupSettings.WidthResolved.IsEmpty || !this.GroupSettings.HeightResolved.IsEmpty);
			}
		}

		// Token: 0x17003C3C RID: 15420
		// (get) Token: 0x0600BAA7 RID: 47783 RVA: 0x00298998 File Offset: 0x00296B98
		internal bool ShouldRenderToggleButton
		{
			get
			{
				return !this.Templated && this.Menu.ShowToggleHandle && (this.Items.Count > 0 || this.ExpandMode == MenuItemExpandMode.WebService);
			}
		}

		// Token: 0x17003C3D RID: 15421
		// (get) Token: 0x0600BAA8 RID: 47784 RVA: 0x002989CA File Offset: 0x00296BCA
		internal string GroupLevelCssClass
		{
			get
			{
				return "rmLevel" + (this.Level + 1);
			}
		}

		// Token: 0x17003C3E RID: 15422
		// (get) Token: 0x0600BAA9 RID: 47785 RVA: 0x002989E3 File Offset: 0x00296BE3
		internal bool ShouldRenderImagePlaceholder
		{
			get
			{
				return this.EnableImageSpriteResolved && this.ShouldRenderLink;
			}
		}

		// Token: 0x17003C3F RID: 15423
		// (get) Token: 0x0600BAAA RID: 47786 RVA: 0x002989F5 File Offset: 0x00296BF5
		// (set) Token: 0x0600BAAB RID: 47787 RVA: 0x002989FD File Offset: 0x00296BFD
		internal string PositionCssClass { get; set; }

		// Token: 0x0600BAAC RID: 47788 RVA: 0x00298A06 File Offset: 0x00296C06
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			this.Renderer.AddAttributesToRender(writer);
		}

		// Token: 0x0600BAAD RID: 47789 RVA: 0x00298A14 File Offset: 0x00296C14
		protected override void RenderContents(HtmlTextWriter writer)
		{
			this.Renderer.RenderContents(writer);
		}

		// Token: 0x0600BAAE RID: 47790 RVA: 0x00298A24 File Offset: 0x00296C24
		internal int GetLastVisibleItemIndex()
		{
			for (int i = this.Owner.Items.Count - 1; i > -1; i--)
			{
				if (this.Owner.Items[i].Visible)
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x0600BAAF RID: 47791 RVA: 0x00298A6C File Offset: 0x00296C6C
		internal string GetGroupCssClass()
		{
			List<string> list = new List<string> { RadMenu.GetFlowCssClass(this.GroupSettings.FlowResolved) };
			if (!this.ShouldRenderScrollWrap)
			{
				list.AddRange(new string[] { "rmGroup", this.GroupLevelCssClass });
			}
			return string.Join(" ", list.ToArray());
		}

		// Token: 0x0600BAB0 RID: 47792 RVA: 0x00298ACE File Offset: 0x00296CCE
		internal void CallBaseRenderChildren(HtmlTextWriter writer)
		{
			base.RenderChildren(writer);
		}

		// Token: 0x0600BAB1 RID: 47793 RVA: 0x00298AD8 File Offset: 0x00296CD8
		internal static void UpdatePositionCssClass(IList<RadMenuItem> items)
		{
			List<RadMenuItem> list = new List<RadMenuItem>();
			foreach (RadMenuItem radMenuItem in items)
			{
				if (radMenuItem.Visible)
				{
					list.Add(radMenuItem);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			RadMenuItem radMenuItem2 = list[0];
			RadMenuItem radMenuItem3 = list[list.Count - 1];
			radMenuItem2.PositionCssClass = "rmFirst";
			radMenuItem3.PositionCssClass = (radMenuItem3.PositionCssClass + " rmLast").Trim();
		}

		// Token: 0x04003144 RID: 12612
		private const string TemplateExceptionMessage = "Cannot set ContentTemplate on a RadMenuItem, which has child Items.";

		// Token: 0x04003145 RID: 12613
		private readonly RadMenuItemGroupSettings _groupSettings;

		// Token: 0x04003146 RID: 12614
		private bool _selected;

		// Token: 0x04003147 RID: 12615
		private bool _controlsTraversed;

		// Token: 0x04003148 RID: 12616
		private bool _templated;

		// Token: 0x04003149 RID: 12617
		private IRenderer _renderer;

		// Token: 0x0400314A RID: 12618
		private MenuItemContentTemplateContainer _content;

		// Token: 0x0400314B RID: 12619
		private ITemplate _contentTemplate;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Telerik.Licensing;
using Telerik.Web.UI.Menu.Renderers;

namespace Telerik.Web.UI
{
	/// <summary>
	///
	/// </summary>
	/// <summary>
	/// This Class defines all the styles ussed in RadMenu.
	/// </summary>
	/// <summary>A navigation control used to display a menu in a web page.</summary>
	/// <remarks>
	/// 	<para>
	///         The <b>RadMenu</b> control is used to display a list of menu items in a Web Forms
	///         page. The <b>RadMenu</b> control supports the following features:
	///     </para>
	/// 	<list type="bullet">
	/// 		<item>
	/// 			Databinding that allows the control to be populated from various
	/// 			datasources.
	/// 		</item>
	/// 		<item>
	/// 			Programmatic access to the <strong>RadMenu</strong> object model
	/// 			which allows dynamic creation of menus, populating with items and customizing the behavior 
	/// 			by various properties.
	/// 		</item>
	/// 		<item>
	/// 			Customizable appearance through built-in or user-defined skins.
	/// 		</item>
	/// 	</list>
	/// 	<h3>Items</h3>
	/// 	<para>
	///         The <strong>RadMenu</strong> control is made up of tree of items represented
	///         by <see cref="T:Telerik.Web.UI.RadMenuItem" /> objects. Items at the top level (level 0) are
	///         called root items. An item that has a parent item is called a child item. All root
	///         items are stored in the <see cref="P:Telerik.Web.UI.RadMenu.Items" /> property of the RadMenu control. Child items are
	///         stored in the <see cref="P:Telerik.Web.UI.RadMenuItem.Items">Items</see> property of their parent <see cref="T:Telerik.Web.UI.RadMenuItem" />.
	///     </para>
	/// 	<para>
	///         Each menu item has a <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> and a <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property. 
	/// 		The value of the <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property is displayed in the <b>RadMenu</b> control, 
	/// 		while the <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property is used to store any additional data about the item, 
	/// 		such as data passed to the postback event associated with the item. When clicked, an item can
	///         navigate to another Web page indicated by the <see cref="P:Telerik.Web.UI.RadMenuItem.NavigateUrl">NavigateUrl</see> property.
	///     </para>
	///     <para>You can find information on the Server-side API of RadMenu at <a href="https://docs.telerik.com/devtools/aspnet-ajax/controls/menu/server-side-programming/events"></a>.</para>
	/// </remarks>
	/// <summary>
	/// This Class defines the Telerik RadMenu for ASP.NET AJAX is a flexible
	/// navigation component for use in ASP.NET applications.
	/// </summary>
	// Token: 0x020005D5 RID: 1493
	[ControlValueProperty("SelectedValue")]
	[ClientScriptResource("Telerik.Web.UI.RadMenu", "Telerik.Web.UI.Menu.RadMenuScripts.js", LoadOrder = 6)]
	[RequiredCss("Telerik.Web.UI.Skins.Common.fonticons.css", RenderMode.Mobile, typeof(RadMenu))]
	[RequiredCss("Telerik.Web.UI.Skins.Common.MaterialRipple.css", RenderMode.Lightweight, typeof(RadButton))]
	[RequiredCss("Telerik.Web.UI.Skins.Common.MaterialRipple.css", RenderMode.Mobile, typeof(RadButton))]
	[DefaultProperty("Items")]
	[RequiredScript(typeof(ScrollingScripts), 3)]
	[EmbeddedSkin("Menu", "Default", typeof(RadMenu))]
	[DefaultEvent("ItemClick")]
	[TelerikToolboxCategory("Navigation")]
	[ToolboxBitmap(typeof(RadMenu), "Telerik.Web.UI.Menu.png")]
	[Designer("Telerik.Web.Design.RadMenuDesigner, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4")]
	[ToolboxData("<{0}:RadMenu Runat=\"server\"></{0}:RadMenu>")]
	[AdaptiveRendering]
	[LightweightRendering]
	[LicenseProvider(typeof(TelerikLicenseProvider))]
	[ValidationProperty("SelectedValue")]
	[XmlRoot("Menu")]
	[EmbeddedSkin("Menu", typeof(RadMenu))]
	[RequiredCss("Telerik.Web.UI.Skins.Common.fonticons.css", RenderMode.Lightweight, typeof(RadMenu))]
	[RequiredScript(typeof(Core), 1)]
	[RequiredScript(typeof(jQueryPlugins), 2)]
	[RequiredScript(typeof(OData), 4)]
	[RequiredScript(typeof(MaterialRipple))]
	[RequiredScript(typeof(AnimationFramework), 5)]
	public class RadMenu : HierarchicalControlItemContainer, IRadMenuItemContainer, IPostBackEventHandler
	{
		/// <summary>
		///             		Gets a list of all client-side changes (adding an item, removing an item, changing an item's property) which have occurred.
		/// </summary>
		/// <value>
		///             		A list of <see cref="T:Telerik.Web.UI.ClientOperation`1" /> objects which represent all client-side changes the user has performed. 
		///             		By default the ClientChanges property returns empty list. Client-changes are recorded if and only if the client-side
		///             		methods trackChanges()/commitChanges() have been invoked.
		/// </value>
		/// <remarks>
		///             		You can use the ClientChanges property to respond to client-side modifications such as
		///             		<list type="bullet">
		///             			<item>adding a new item</item>
		///             			<item>removing existing item</item>
		///             			<item>clearing the children of an item or the control itself</item>
		///             			<item>changing a property of the item</item>
		///             		</list>
		///             		The ClientChanges property is available in the first postback (ajax) request after the client-side modifications
		///             		have taken place. After this moment the property will return empty list.
		/// </remarks>
		/// <example>
		///             		The following example demonstrates how to use the ClientChanges property
		///             		<code lang="CS">
		///             		foreach (ClientOperation&lt;RadMenuItem&gt; operation in RadToolBar1.ClientChanges)
		///             		{
		///             			RadMenuItem item = operation.Item;
		///
		///             			switch (operation.Type)
		///             			{
		///             				case ClientOperationType.Insert:
		///             					//An item has been inserted - operation.Item contains the inserted item
		///             				break;
		///             				case ClientOperationType.Remove:
		///             					//An item has been inserted - operation.Item contains the removed item. 
		///                 //Keep in mind the item has been removed from the menu.
		///             				break;
		///             				case ClientOperationType.Update:
		///             					UpdateClientOperation&lt;RadMenuItem&gt; update = operation as UpdateClientOperation&lt;RadMenuItem&gt;
		///             					//The "UpdateOperation" provides an additional property "PropertyName". This is the property whose value was changed from the client side.
		///             				break;
		///             				case ClientOperationType.Clear:
		///             					//All children of have been removed - operation.Item contains the parent item whose children have been removed. If operation.Item is null then the root items have been removed.
		///             				break;
		///             			}
		///             		}
		///             		</code>
		///             		<code lang="VB">
		///             			For Each operation As ClientOperation(Of RadMenuItem) In RadToolBar1.ClientChanges
		///             				Dim item As RadMenuItem = operation.Item
		///             				Select Case operation.Type
		///             					Case ClientOperationType.Insert
		///             						'An item has been inserted - operation.Item contains the inserted item
		///             					Exit Select
		///             					Case ClientOperationType.Remove
		///             						'An item has been inserted - operation.Item contains the removed item. 
		///             						'Keep in mind the item has been removed from the menu.
		///             					Exit Select
		///             					Case ClientOperationType.Update
		///             						Dim update As UpdateClientOperation(Of RadMenuItem) = TryCast(operation, UpdateClientOperation(Of RadMenuItem))
		///             						'The "UpdateOperation" provides an additional property "PropertyName". This is the property whose value was changed from the client side.
		///             					Exit Select
		///             					Case ClientOperationType.Clear
		///             						'All children of have been removed - operation.Item contains the parent item whose children have been removed. If operation.Item is Nothing then the root items have been removed.
		///             					Exist Select
		///             				End Select
		///             			Next
		///             		</code>
		/// </example>
		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x060035C3 RID: 13763 RVA: 0x000B2508 File Offset: 0x000B0708
		[Browsable(false)]
		public IList<ClientOperation<RadMenuItem>> ClientChanges
		{
			get
			{
				return this._clientChanges;
			}
		}

		/// <summary>
		/// 	Gets a <see cref="T:Telerik.Web.UI.RadMenuItemCollection" /> object that contains the root items of the current RadMenu control.
		/// </summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItemCollection" /> that contains the root items of the current RadMenu control. By default
		/// 	the collection is empty (RadMenu has no children).
		/// </value>
		/// <remarks>
		/// 	Use the <b>Items</b> property to access the root items of the RadMenu control. You can also use the <b>Items</b> property to
		/// 	manage the root items - you can add, remove or modify items.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically modify the properties of a root item.
		///     <code lang="CS">
		/// 		RadMenu1.Items[0].Text = "Example";
		/// 		RadMenu1.Items[0].NavigateUrl = "http://www.example.com";
		///     </code>
		/// 	<code lang="VB">
		/// 		RadMenu1.Items(0).Text = "Example"
		/// 		RadMenu1.Items(0).NavigateUrl = "http://www.example.com"
		///     </code>
		/// </example>
		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x060035C4 RID: 13764 RVA: 0x000B2510 File Offset: 0x000B0710
		[Editor("Telerik.Web.Design.ControlItemCollectionEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue(null)]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public RadMenuItemCollection Items
		{
			get
			{
				return (RadMenuItemCollection)base.Children;
			}
		}

		/// <summary>
		/// When set to true enables support for WAI-ARIA.
		/// </summary>
		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x060035C5 RID: 13765 RVA: 0x000B251D File Offset: 0x000B071D
		// (set) Token: 0x060035C6 RID: 13766 RVA: 0x000B253E File Offset: 0x000B073E
		[DefaultValue(false)]
		[Category("Behavior")]
		[Description("When set to true enables support for WAI-ARIA.")]
		[ClientControlProperty]
		[ClientPropertyName("enableAriaSupport")]
		public bool EnableAriaSupport
		{
			get
			{
				return (bool)(this.ViewState["EnableAriaSupport"] ?? false);
			}
			set
			{
				this.ViewState["EnableAriaSupport"] = value;
			}
		}

		/// <summary>
		/// Gets the object that controls the Wai-Aria settings applied on the control's input element.
		/// </summary>
		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x060035C7 RID: 13767 RVA: 0x000B2558 File Offset: 0x000B0758
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Description("Gets the object that controls the Wai-Aria settings applied on the control's element.")]
		[MergableProperty(false)]
		public WaiAriaSettings AriaSettings
		{
			get
			{
				WaiAriaSettings waiAriaSettings;
				if ((waiAriaSettings = this._ariaSettings) == null)
				{
					waiAriaSettings = (this._ariaSettings = new WaiAriaSettings());
				}
				return waiAriaSettings;
			}
		}

		/// <summary>
		/// Gets or sets the template for displaying the items in
		/// <strong>RadMenu</strong>.
		/// </summary>
		/// <value>
		/// 	<para>
		/// 	An object which implements the <strong>ITemplate</strong> interface.
		/// 	The default value is a null reference (<b>Nothing</b> in
		///     Visual Basic), which indicates that this property is not set.
		/// 	</para>
		/// 	<para>The <strong>ItemTemplate</strong> property sets a template that will be used
		///     for all menu items.</para>
		/// 	<para>
		///         To specify unique display for individual items use the
		///         <see cref="P:Telerik.Web.UI.RadMenuItem.ItemTemplate">ItemTemplate</see> property of the
		///         <strong>RadMenuItem</strong> class.
		///     </para>
		/// </value>
		/// <example>
		/// 	<para>The following example demonstrates how to use the
		///     <strong>ItemTemplate</strong> property to add a CheckBox for each item.</para>
		/// 	<para>ASPX:</para>
		/// 	<para>&lt;telerik:RadMenu runat="server" ID="RadMenu1"&gt;</para>
		/// 	<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 		<para>&lt;ItemTemplate&gt;</para>
		/// 		<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 			<para>&lt;asp:CheckBox runat="server"
		///             ID="CheckBox"&gt;&lt;/asp:CheckBox&gt;<br />
		///             &lt;asp:Label runat="server" ID="Label1"</para>
		/// 			<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 				<para>Text='&lt;%# DataBinder.Eval(Container, "Text") %&gt;'</para>
		/// 				<para>&gt;&lt;/asp:Label&gt;</para>
		/// 			</blockquote>
		/// 		</blockquote>
		/// 		<para>&lt;/ItemTemplate&gt;</para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 			<para>&lt;telerik:RadMenuItem Text="News" /&gt;</para>
		/// 			<para>&lt;telerik:RadMenuItem Text="Sports" /&gt;</para>
		/// 			<para>&lt;telerik:RadMenuItem Text="Games" /&gt;</para>
		/// 		</blockquote>
		/// 		<para>&lt;/Items&gt;</para>
		/// 	</blockquote>
		/// 	<para>&lt;/telerik:RadMenu&gt;</para>
		/// </example>
		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x060035C8 RID: 13768 RVA: 0x000B257D File Offset: 0x000B077D
		// (set) Token: 0x060035C9 RID: 13769 RVA: 0x000B2585 File Offset: 0x000B0785
		[DefaultValue(null)]
		[TemplateContainer(typeof(RadMenuItem))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Browsable(false)]
		[Bindable(false)]
		public ITemplate ItemTemplate
		{
			get
			{
				return base.Template;
			}
			set
			{
				base.Template = value;
			}
		}

		/// <summary> Gets or sets the template for displaying the items in
		/// <strong>RadMenu</strong>.
		/// </summary>
		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x060035CA RID: 13770 RVA: 0x000B258E File Offset: 0x000B078E
		// (set) Token: 0x060035CB RID: 13771 RVA: 0x000B25AE File Offset: 0x000B07AE
		[Description("Gets or sets the template for displaying the items in Radmenu.")]
		[Browsable(false)]
		[DefaultValue("")]
		[Category("Client")]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual string ClientItemTemplate
		{
			get
			{
				return (this.ViewState["ClientItemTemplate"] as string) ?? string.Empty;
			}
			set
			{
				this.ViewState["ClientItemTemplate"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the template displayed when child items are being loaded.
		/// </summary>
		/// <example>
		/// 	The following example demonstrates how to use the LoadingStatusTemplate to display an image.
		/// 	<para>
		/// 	&lt;telerik:RadMenu runat="server" ID="RadMenu1"&gt;
		/// 		&lt;LoadingStatusTemplate&gt;
		/// 			&lt;asp:Image runat="server" ID="Image1" ImageUrl="~/Img/loading.gif" /&gt;
		/// 		&lt;/LoadingStatusTemplate&gt;
		/// 	&lt;/telerik:RadMenu&gt;	
		/// 	</para>
		/// </example>
		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x060035CC RID: 13772 RVA: 0x000B25C1 File Offset: 0x000B07C1
		// (set) Token: 0x060035CD RID: 13773 RVA: 0x000B25C9 File Offset: 0x000B07C9
		[DefaultValue(null)]
		[Bindable(false)]
		[TemplateContainer(typeof(RadMenuItem))]
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate LoadingStatusTemplate { get; set; }

		/// <summary>Gets the settings for the animation played when an item opens.</summary>
		/// <value>
		///     An <see cref="T:Telerik.Web.UI.AnimationSettings">AnnimationSettings</see> that represents the
		///     expand animation.
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Use the <strong>ExpandAnimation</strong> property to customize the expand
		///         animation of <strong>RadMenu</strong>. You can specify the
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Type">Type</see> and
		///         the <see cref="P:Telerik.Web.UI.AnimationSettings.Duration">Duration</see> of the expand animation.
		///         To disable expand animation effects you should set the
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Type">Type</see> to
		///         <strong>AnimationType.None</strong>.<br />
		///         To customize the collapse animation you can use the
		///         <see cref="P:Telerik.Web.UI.RadMenu.CollapseAnimation">CollapseAnimation</see> property.
		///     </para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to set the <strong>ExpandAnimation</strong>
		///     of RadMenu. 
		///     <para>
		/// 		<para><strong>ASPX:</strong></para>
		/// 	</para>
		/// 	<para>
		/// 		<para>&lt;telerik:RadMenu ID="RadMenu1" runat="server"&gt;</para>
		/// 		<para><strong>&lt;ExpandAnimation Type="OutQuint" Duration="300"
		///         /&gt;</strong></para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="News" &gt;</para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="CNN" NavigateUrl="http://www.cnn.com"
		///         /&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="Google News" NavigateUrl="http://news.google.com"
		///         /&gt;</para>
		/// 		<para>&lt;/Items&gt;</para>
		/// 		<para>&lt;/telerik:RadMenuItem&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="Sport" &gt;</para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="ESPN" NavigateUrl="http://www.espn.com"
		///         /&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="Eurosport" NavigateUrl="http://www.eurosport.com"
		///         /&gt;</para>
		/// 		<para>&lt;/Items&gt;</para>
		/// 		<para>&lt;/telerik:RadMenuItem&gt;</para>
		/// 		<para>&lt;/Items&gt;</para>
		/// 	</para>
		/// 	<para>
		/// 		<para>&lt;/telerik:RadMenu&gt;</para>
		/// 	</para>
		/// 	<code lang="CS">
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadMenu1.ExpandAnimation.Type = AnimationType.Linear;
		///     RadMenu1.ExpandAnimation.Duration = 300;
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		///     RadMenu1.ExpandAnimation.Type = AnimationType.Linear
		///     RadMenu1.ExpandAnimation.Duration = 300
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x060035CE RID: 13774 RVA: 0x000B25D2 File Offset: 0x000B07D2
		[NotifyParentProperty(true)]
		[Category("Behavior")]
		[Description("The animation played when item is opened")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public AnimationSettings ExpandAnimation
		{
			get
			{
				return this._expandAnimation;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the timeout after which a menu item starts to
		/// open.
		/// </summary>
		/// <value>
		/// An integer specifying the timeout measured in milliseconds. The default value is
		/// 100 milliseconds.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>ExpandDelay</strong> property to delay item opening.</para>
		/// 	<para>
		///         To customize the timeout prior to item closing use the
		///         <see cref="P:Telerik.Web.UI.RadMenu.CollapseDelay">CollapseDelay</see> property.
		///     </para>
		/// </remarks>
		/// <example>
		/// 	<para>The following example demonstrates how to specify a half second (500
		///     milliseconds) timeout prior to item opening:</para>
		/// 	<para>ASPX:</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1" runat="server"
		///     <strong>ExpandDelay="500"</strong> /&gt;</para>
		/// </example>
		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x060035CF RID: 13775 RVA: 0x000B25DA File Offset: 0x000B07DA
		// (set) Token: 0x060035D0 RID: 13776 RVA: 0x000B25FC File Offset: 0x000B07FC
		[Description("Delay in milliseconds between the mouse entering a RadMenuItem and its child items starting to expand")]
		[Category("Behavior")]
		[ClientPropertyName("expandDelay")]
		[DefaultValue(100)]
		[ClientControlProperty]
		public int ExpandDelay
		{
			get
			{
				return (int)(this.ViewState["ExpandDelay"] ?? 100);
			}
			set
			{
				this.ViewState["ExpandDelay"] = value;
			}
		}

		/// <summary>Gets the settings for the animation played when an item closes.</summary>
		/// <value>
		///     An <see cref="T:Telerik.Web.UI.AnimationSettings">AnnimationSettings</see> that represents the
		///     collapse animation.
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Use the <strong>CollapseAnimation</strong> property to customize the expand
		///         animation of <strong>RadMenu</strong>. You can specify the
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Type">Type</see>,
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Duration">Duration</see> and the
		///         items are collapsed.<br />
		///         To disable expand animation effects you should set the
		///         <see cref="P:Telerik.Web.UI.AnimationSettings.Type">Type</see> to
		///         <strong>AnimationType.None</strong>. To customize the expand animation you can
		///         use the <see cref="P:Telerik.Web.UI.RadMenu.ExpandAnimation">ExpandAnimation</see> property.
		///     </para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to set the
		///     <strong>CollapseAnimation</strong> of RadMenu. 
		///     <para>
		/// 		<para><strong>ASPX:</strong></para>
		/// 	</para>
		/// 	<para>
		/// 		<para>&lt;telerik:RadMenu ID="RadMenu1" runat="server"&gt;</para>
		/// 		<para><strong>&lt;CollapseAnimation Type="OutQuint" Duration="300"
		///         /&gt;</strong></para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="News" &gt;</para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="CNN" NavigateUrl="http://www.cnn.com"
		///         /&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="Google News" NavigateUrl="http://news.google.com"
		///         /&gt;</para>
		/// 		<para>&lt;/Items&gt;</para>
		/// 		<para>&lt;/telerik:RadMenuItem&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="Sport" &gt;</para>
		/// 		<para>&lt;Items&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="ESPN" NavigateUrl="http://www.espn.com"
		///         /&gt;</para>
		/// 		<para>&lt;telerik:RadMenuItem Text="Eurosport" NavigateUrl="http://www.eurosport.com"
		///         /&gt;</para>
		/// 		<para>&lt;/Items&gt;</para>
		/// 		<para>&lt;/telerik:RadMenuItem&gt;</para>
		/// 		<para>&lt;/Items&gt;</para>
		/// 	</para>
		/// 	<para>
		/// 		<para>&lt;/telerik:RadMenu&gt;</para>
		/// 		<code lang="CS">
		/// 		</code>
		/// 		<code lang="VB">
		/// 		</code>
		/// 	</para>
		/// 	<code lang="CS">
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadMenu1.CollapseAnimation.Type = AnimationType.Linear;
		///     RadMenu1.CollapseAnimation.Duration = 300;
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		///     RadMenu1.CollapseAnimation.Type = AnimationType.Linear
		///     RadMenu1.CollapseAnimation.Duration = 300
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x060035D1 RID: 13777 RVA: 0x000B2614 File Offset: 0x000B0814
		[Category("Behavior")]
		[Description("The animation played when item is closed")]
		[NotifyParentProperty(true)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public AnimationSettings CollapseAnimation
		{
			get
			{
				return this._collapseAnimation;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the timeout after which a menu item starts to
		/// close.
		/// </summary>
		/// <value>
		/// An integer specifying the timeout measured in milliseconds. The default value is
		/// 500 (half a second).
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>CollapseDelay</strong> property to delay item closing. To
		///     cause immediate item closing set this property to 0 (zero).</para>
		/// 	<para>
		///         To customize the timeout prior to item closing use the
		///         <see cref="P:Telerik.Web.UI.RadMenu.ExpandDelay">ExpandDelay</see> property.
		///     </para>
		/// </remarks>
		/// <example>
		/// 	<para>The following example demonstrates how to specify one second (1000
		///     milliseconds) timeout prior to item closing:</para>
		/// 	<para>ASPX:</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1" runat="server"
		///     <strong>ClosingDelay="1000"</strong> /&gt;</para>
		/// </example>
		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x060035D2 RID: 13778 RVA: 0x000B261C File Offset: 0x000B081C
		// (set) Token: 0x060035D3 RID: 13779 RVA: 0x000B2641 File Offset: 0x000B0841
		[DefaultValue(500)]
		[Description("Delay in milliseconds between the mouse leaving the menu and the menu starting to collapse")]
		[ClientControlProperty]
		[ClientPropertyName("collapseDelay")]
		[Category("Behavior")]
		public int CollapseDelay
		{
			get
			{
				return (int)(this.ViewState["CollapseDelay"] ?? 500);
			}
			set
			{
				this.ViewState["CollapseDelay"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the way top level items will flow.</summary>
		/// <value>
		///     One of the <see cref="T:Telerik.Web.UI.ItemFlow">ItemFlow</see> values. The default value for top
		///     level items is <strong>Horizontal</strong>.
		/// </value>
		/// <remarks>
		/// Use the <strong>Flow</strong> property to customize the way top level items are
		/// displayed. If set to <strong>Horizontal</strong> items are positioned one after
		/// another. <strong>Vertical</strong> causes the items to flow one below the other.
		/// </remarks>
		/// <example>
		/// 	<para>The following example demonstrates how to make a vertical menu.</para>
		/// 	<para>ASPX:</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1" runat="server"
		///     <strong>Flow="Vertical"</strong> /&gt;</para>
		/// </example>
		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x060035D4 RID: 13780 RVA: 0x000B2659 File Offset: 0x000B0859
		// (set) Token: 0x060035D5 RID: 13781 RVA: 0x000B267A File Offset: 0x000B087A
		[ClientControlProperty]
		[Description("Orientation of the root items")]
		[DefaultValue(ItemFlow.Horizontal)]
		[Category("Behavior")]
		[ClientPropertyName("_flow")]
		public virtual ItemFlow Flow
		{
			get
			{
				return (ItemFlow)(this.ViewState["Flow"] ?? ItemFlow.Horizontal);
			}
			set
			{
				this.ViewState["Flow"] = value;
			}
		}

		/// <summary>Specifies the default settings for child item behavior.</summary>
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
		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x060035D6 RID: 13782 RVA: 0x000B2692 File Offset: 0x000B0892
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Default child item settings")]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Category("Layout")]
		public RadMenuItemGroupSettings DefaultGroupSettings
		{
			get
			{
				return this._groupSettings;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating if an automatic scroll is applied if the groups are larger then the screen height.		
		/// </summary>
		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x060035D7 RID: 13783 RVA: 0x000B269A File Offset: 0x000B089A
		// (set) Token: 0x060035D8 RID: 13784 RVA: 0x000B26BB File Offset: 0x000B08BB
		[ClientPropertyName("enableAutoScroll")]
		[Description("a value indicating if an automatic scroll is applied if the groups are larger then the screen height")]
		[DefaultValue(false)]
		[ClientControlProperty]
		[Category("Behavior")]
		public bool EnableAutoScroll
		{
			get
			{
				return (bool)(this.ViewState["EnableAutoScroll"] ?? false);
			}
			set
			{
				this.ViewState["EnableAutoScroll"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating if scroll is enabled for the root items.
		/// 	Width must be set for horizontal root group, Height for vertical one.
		/// </summary>
		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x000B26D3 File Offset: 0x000B08D3
		// (set) Token: 0x060035DA RID: 13786 RVA: 0x000B26F4 File Offset: 0x000B08F4
		[DefaultValue(false)]
		[ClientPropertyName("enableRootItemScroll")]
		[ClientControlProperty]
		[Description("a value indicating if scroll is enabled for the root items")]
		[Category("Behavior")]
		public bool EnableRootItemScroll
		{
			get
			{
				return (bool)(this.ViewState["EnableRootItemScroll"] ?? false);
			}
			set
			{
				this.ViewState["EnableRootItemScroll"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating if the currently selected item will be tracked and highlighted.		
		/// </summary>
		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x000B270C File Offset: 0x000B090C
		// (set) Token: 0x060035DC RID: 13788 RVA: 0x000B272D File Offset: 0x000B092D
		[ClientPropertyName("enableSelection")]
		[Description("a value indicating if the currently selected item will be tracked and highlighted")]
		[DefaultValue(true)]
		[Category("Behavior")]
		[ClientControlProperty]
		public virtual bool EnableSelection
		{
			get
			{
				return (bool)(this.ViewState["EnableSelection"] ?? true);
			}
			set
			{
				this.ViewState["EnableSelection"] = value;
			}
		}

		/// <summary>
		/// The minimum available height that is needed to enable the auto-scroll.
		/// </summary>
		/// <remarks>
		/// Enabling the auto-scroll when there is very little available space can
		/// lead to a situation where only the scroll arrows are visible.
		/// <br />
		/// If the available space is lower than the specified value, the menu will
		/// attempt to screen boundary detection first (if enabled).
		/// </remarks>
		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x060035DD RID: 13789 RVA: 0x000B2745 File Offset: 0x000B0945
		// (set) Token: 0x060035DE RID: 13790 RVA: 0x000B2767 File Offset: 0x000B0967
		[ClientControlProperty]
		[Category("Behavior")]
		[ClientPropertyName("autoScrollMinimumHeight")]
		[Description("The minimum available height that is needed to enable the auto-scroll")]
		[DefaultValue(50)]
		public int AutoScrollMinimumHeight
		{
			get
			{
				return (int)(this.ViewState["AutoScrollMinimumHeight"] ?? 50);
			}
			set
			{
				this.ViewState["AutoScrollMinimumHeight"] = value;
			}
		}

		/// <summary>
		/// 	The minimum available width that is needed to enable the auto-scroll.
		/// </summary>
		/// <value>
		/// 	The minimum width measured in pixels. The default value is 50 pixels.
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 		Enabling the auto-scroll when there is very little available space can
		/// 		lead to a situation where only the scroll arrows are visible.
		/// 	</para>
		/// 	<para>
		/// 		If the available space is lower than the specified value, the menu will
		/// 		attempt to screen boundary detection first (if enabled).
		/// 	</para>
		/// </remarks>
		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x060035DF RID: 13791 RVA: 0x000B277F File Offset: 0x000B097F
		// (set) Token: 0x060035E0 RID: 13792 RVA: 0x000B27A1 File Offset: 0x000B09A1
		[DefaultValue(50)]
		[Description("The minimum available width that is needed to enable the auto-scroll")]
		[Category("Behavior")]
		[ClientControlProperty]
		[ClientPropertyName("autoScrollMinimumWidth")]
		public int AutoScrollMinimumWidth
		{
			get
			{
				return (int)(this.ViewState["AutoScrollMinimumWidth"] ?? 50);
			}
			set
			{
				this.ViewState["AutoScrollMinimumWidth"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the screen boundary detection will be applied when menu items are expanded.
		/// </summary>
		/// <remarks>
		/// 	By default RadMenu will check if there is enough space to open a menu item. If there isn't the expand direction of the 
		/// 	item will be inverted - Left to Right, Bottom to Top and vice versa.
		/// </remarks>
		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x060035E1 RID: 13793 RVA: 0x000B27B9 File Offset: 0x000B09B9
		// (set) Token: 0x060035E2 RID: 13794 RVA: 0x000B27DA File Offset: 0x000B09DA
		[Category("Behavior")]
		[DefaultValue(true)]
		[ClientControlProperty]
		[ClientPropertyName("enableScreenBoundaryDetection")]
		[Description("Specifies where screen boundary detection is enabled or not.")]
		public bool EnableScreenBoundaryDetection
		{
			get
			{
				return (bool)(this.ViewState["EnableScreenBoundaryDetection"] ?? true);
			}
			set
			{
				this.ViewState["EnableScreenBoundaryDetection"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether root items should open on mouse
		/// click.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the root items open on mouse click; otherwise
		/// <strong>false</strong>. The default value is <strong>false</strong>.
		/// </value>
		/// <remarks>
		/// Use the <strong>ClickToOpen</strong> property to customize the way root menu
		/// items are opened. By default menu items are opened on mouse hovering.
		/// </remarks>
		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x060035E3 RID: 13795 RVA: 0x000B27F2 File Offset: 0x000B09F2
		// (set) Token: 0x060035E4 RID: 13796 RVA: 0x000B2813 File Offset: 0x000B0A13
		[ClientPropertyName("clickToOpen")]
		[Description("Specifying if child items should open when the user clicks on their parent item, rather than just pointing the mouse over it.")]
		[DefaultValue(false)]
		[Category("Behavior")]
		[ClientControlProperty]
		public bool ClickToOpen
		{
			get
			{
				return (bool)(this.ViewState["ClickToOpen"] ?? false);
			}
			set
			{
				this.ViewState["ClickToOpen"] = value;
			}
		}

		/// <summary>
		/// 	Gets the settings for the web service used to populate items
		/// 	<see cref="P:Telerik.Web.UI.RadMenuItem.ExpandMode">ExpandMode</see> set to
		/// 	<see cref="F:Telerik.Web.UI.MenuItemExpandMode.WebService">MenuItemExpandMode.WebService</see>.
		/// </summary>
		/// <value>
		///     An <see cref="P:Telerik.Web.UI.RadMenu.WebServiceSettings">WebServiceSettings</see> that represents the
		///     web service used for populating items.
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Use the <strong>WebServiceSettings</strong> property to configure the web
		/// 		service used to populate items on demand.
		/// 		You must specify both <see cref="P:Telerik.Web.UI.WebServiceSettings.Path">Path</see> and
		///         <see cref="P:Telerik.Web.UI.WebServiceSettings.Method">Method</see>
		/// 		to fully describe the service.
		///     </para>
		/// 	<para>
		/// 		You can use the <see cref="P:Telerik.Web.UI.RadMenu.LoadingStatusTemplate">LoadingStatusTemplate</see>
		/// 		property to create a loading template.
		/// 	</para>
		/// 	<para>
		/// 		In order to use the integrated support, the web service should have the following signature:
		///
		/// 		<code lang="CS">
		/// 		[ScriptService]
		/// 		public class WebServiceName : WebService
		/// 		{
		/// 			[WebMethod]
		/// 			public RadMenuItemData[] WebServiceMethodName(RadMenuItemData item, object context)
		/// 			{
		/// 				// We cannot use a dictionary as a parameter, because it is only supported by script services.
		/// 				// The context object should be cast to a dictionary at runtime.
		/// 				IDictionary&lt;string, object&gt; contextDictionary = (IDictionary&lt;string, object&gt;) context;
		///
		/// 				//...
		/// 			}
		/// 		}
		/// 		</code>
		/// 	</para>
		/// </remarks>
		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x060035E5 RID: 13797 RVA: 0x000B282B File Offset: 0x000B0A2B
		[NotifyParentProperty(true)]
		[Category("Behavior")]
		[DefaultValue(null)]
		[Description("The web service to be used for populating items with ExpandMode set to WebService.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public NavigationControlWebServiceSettings WebServiceSettings
		{
			get
			{
				return this._webServiceSettings;
			}
		}

		/// <summary>
		/// 	When set to true, the items populated through Load On Demand are persisted on the server.
		/// </summary>
		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x060035E6 RID: 13798 RVA: 0x000B2833 File Offset: 0x000B0A33
		// (set) Token: 0x060035E7 RID: 13799 RVA: 0x000B2854 File Offset: 0x000B0A54
		[DefaultValue(true)]
		[Description("When set to true, the items populated through Load On Demand are persisted on the server")]
		[ClientControlProperty]
		[ClientPropertyName("persistLoadOnDemandItems")]
		[Category("Behavior")]
		public bool PersistLoadOnDemandItems
		{
			get
			{
				return (bool)(this.ViewState["PersistLoadOnDemandItems"] ?? true);
			}
			set
			{
				this.ViewState["PersistLoadOnDemandItems"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating if an overlay should be rendered (only in Internet Explorer).
		/// </summary>
		/// <remarks>
		/// 	The overlay is an iframe element that is used to hide select and other elements from overlapping the menu.
		/// </remarks>
		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x060035E8 RID: 13800 RVA: 0x000B286C File Offset: 0x000B0A6C
		// (set) Token: 0x060035E9 RID: 13801 RVA: 0x000B288D File Offset: 0x000B0A8D
		[Description("A value indicating if an overlay should be rendered (only in Internet Explorer).")]
		[ClientPropertyName("enableOverlay")]
		[DefaultValue(true)]
		[Category("Behavior")]
		[ClientControlProperty]
		public bool EnableOverlay
		{
			get
			{
				return (bool)(this.ViewState["EnableOverlay"] ?? true);
			}
			set
			{
				this.ViewState["EnableOverlay"] = value;
			}
		}

		/// <summary>
		/// 	Gets a collection of <see cref="T:Telerik.Web.UI.RadMenuItemBinding" /> objects that define the relationship 
		/// 	between a data item and the menu item it is binding to. 
		/// </summary>
		/// <returns>
		/// 	A <see cref="T:Telerik.Web.UI.RadMenuItemBindingCollection" /> that represents the relationship between a data item and the menu item it is binding to.
		/// </returns>
		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x060035EA RID: 13802 RVA: 0x000B28A5 File Offset: 0x000B0AA5
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		[Category("Data")]
		[DefaultValue(null)]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public RadMenuItemBindingCollection DataBindings
		{
			get
			{
				return (RadMenuItemBindingCollection)base.NavigationItemBindings;
			}
		}

		/// <summary>
		/// 	Gets or sets the maximum number of levels to bind to the <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> control.
		/// </summary>
		/// <value>
		/// 	The maximum number of levels to bind to the <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> control. The default is -1, 
		/// 	which binds all the levels in the data source to the control.
		/// </value>
		/// <remarks>
		/// 	When binding the <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> control to a data source, use the MaxDataBindDepth 
		/// 	property to limit the number of levels to bind to the control. For example, setting this property to 2 binds only 
		/// 	the root menu items and their immediate children. All remaining records in the data source are ignored.
		/// </remarks>
		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x060035EB RID: 13803 RVA: 0x000B28B2 File Offset: 0x000B0AB2
		// (set) Token: 0x060035EC RID: 13804 RVA: 0x000B28BA File Offset: 0x000B0ABA
		public override int MaxDataBindDepth
		{
			get
			{
				return base.MaxDataBindDepth;
			}
			set
			{
				base.MaxDataBindDepth = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the URL of the page to post to from the current page when a menu item is clicked.
		/// </summary>
		/// <value>
		/// 	The URL of the Web page to post to from the current page when a menu item is clicked.
		/// 	The default value is an empty string (""), which causes the page to post back to itself.
		/// </value>
		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x060035ED RID: 13805 RVA: 0x000B28C3 File Offset: 0x000B0AC3
		// (set) Token: 0x060035EE RID: 13806 RVA: 0x000B28CB File Offset: 0x000B0ACB
		[Category("Behavior")]
		[UrlProperty("*.aspx")]
		[DefaultValue("")]
		[Editor(typeof(UrlEditor), typeof(UITypeEditor))]
		public override string PostBackUrl
		{
			get
			{
				return base.PostBackUrl;
			}
			set
			{
				base.PostBackUrl = value;
			}
		}

		/// <summary>
		/// Gets a RadMenuItem object that represents the selected item in the RadMenu
		/// control.
		/// </summary>
		/// <remarks>
		/// 	<para>The user can select a item by clicking on it.
		/// 	Use the SelectedItem property to determine which node is
		///     selected in the RadMenu control.</para>
		/// 	<para>
		///     An item cannot be selected when it's configured to navigate to a given location.</para>
		/// </remarks>
		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x060035EF RID: 13807 RVA: 0x000B28D4 File Offset: 0x000B0AD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public RadMenuItem SelectedItem
		{
			get
			{
				foreach (RadMenuItem radMenuItem in this.GetAllItems())
				{
					if (radMenuItem.Selected)
					{
						return radMenuItem;
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> of the selected item.
		/// </summary>
		/// <returns>
		/// The <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> of the selected item.
		/// If there is no selected item returns empty string.
		/// </returns>
		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x060035F0 RID: 13808 RVA: 0x000B292C File Offset: 0x000B0B2C
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ClientControlProperty]
		[ClientPropertyName("_selectedValue")]
		[Browsable(false)]
		public string SelectedValue
		{
			get
			{
				RadMenuItem selectedItem = this.SelectedItem;
				if (selectedItem != null)
				{
					string text = selectedItem.Value;
					if (string.IsNullOrEmpty(text))
					{
						text = selectedItem.Text;
					}
					return text;
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether child items should have rounded corners.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the child items should have rounded corners; otherwise
		///     <strong>False</strong>. The default value is <strong>False</strong>.
		/// </value>
		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x060035F1 RID: 13809 RVA: 0x000B2960 File Offset: 0x000B0B60
		// (set) Token: 0x060035F2 RID: 13810 RVA: 0x000B2981 File Offset: 0x000B0B81
		[DefaultValue(false)]
		[Category("Appearance")]
		[ClientControlProperty]
		[Description("Specifying if child items should have rounded corners.")]
		[ClientPropertyName("enableRoundedCorners")]
		public bool EnableRoundedCorners
		{
			get
			{
				return (bool)(this.ViewState["EnableRoundedCorners"] ?? false);
			}
			set
			{
				this.ViewState["EnableRoundedCorners"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether child items should have shadows.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the child items should have shadows; otherwise
		///     <strong>False</strong>. The default value is <strong>False</strong>.
		/// </value>
		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x060035F3 RID: 13811 RVA: 0x000B2999 File Offset: 0x000B0B99
		// (set) Token: 0x060035F4 RID: 13812 RVA: 0x000B29BA File Offset: 0x000B0BBA
		[Description("Specifying if child items should have shadows.")]
		[ClientPropertyName("enableShadows")]
		[DefaultValue(false)]
		[Category("Appearance")]
		[ClientControlProperty]
		public bool EnableShadows
		{
			get
			{
				return (bool)(this.ViewState["EnableShadows"] ?? false);
			}
			set
			{
				this.ViewState["EnableShadows"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating  whether a toggle button is rendered when an item has children..
		/// </summary>
		/// <remarks>
		/// 	By default RadMenu will not render toggle button for the item with children.
		/// </remarks>
		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x060035F5 RID: 13813 RVA: 0x000B29D2 File Offset: 0x000B0BD2
		// (set) Token: 0x060035F6 RID: 13814 RVA: 0x000B29F3 File Offset: 0x000B0BF3
		[Description("Specifies whether a toggle button is rendered when an item has children.")]
		[DefaultValue(false)]
		[ClientPropertyName("showToggleHandle")]
		[ClientControlProperty]
		[Category("Behavior")]
		public bool ShowToggleHandle
		{
			get
			{
				return (bool)(this.ViewState["ShowToggleHandle"] ?? false);
			}
			set
			{
				this.ViewState["ShowToggleHandle"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the html encoding will be applied when the menu items are rendered.
		/// </summary>
		/// <remarks>
		/// 	By default RadMenu will not apply a html encoding when the menu items are rendered.
		/// </remarks>
		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x060035F7 RID: 13815 RVA: 0x000B2A0B File Offset: 0x000B0C0B
		// (set) Token: 0x060035F8 RID: 13816 RVA: 0x000B2A2C File Offset: 0x000B0C2C
		[Category("Behavior")]
		[DefaultValue(false)]
		[Description("Specifies whether the text encoding when rendering menu item is enabled or not.")]
		public bool EnableTextHTMLEncoding
		{
			get
			{
				return (bool)(this.ViewState["EnableTextHTMLEncoding"] ?? false);
			}
			set
			{
				this.ViewState["EnableTextHTMLEncoding"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether item images should have sprite support.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the child items should have sprite support; otherwise
		///     <strong>False</strong>. The default value is <strong>False</strong>.
		/// </value>
		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x060035F9 RID: 13817 RVA: 0x000B2A44 File Offset: 0x000B0C44
		// (set) Token: 0x060035FA RID: 13818 RVA: 0x000B2A65 File Offset: 0x000B0C65
		[Category("Behavior")]
		[ClientControlProperty]
		[ClientPropertyName("enableImageSprites")]
		[DefaultValue(false)]
		[Description("A value indicating if an image sprite containers should be used instead of the default images")]
		public virtual bool EnableImageSprites
		{
			get
			{
				return (bool)(this.ViewState["EnableImageSprites"] ?? false);
			}
			set
			{
				this.ViewState["EnableImageSprites"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether items images should be preloaded.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if items images should be preloaded; otherwise
		/// <strong>false</strong>. The default value is <strong>false</strong>.
		/// </value> 
		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x060035FB RID: 13819 RVA: 0x000B2A7D File Offset: 0x000B0C7D
		// (set) Token: 0x060035FC RID: 13820 RVA: 0x000B2A9E File Offset: 0x000B0C9E
		[DefaultValue(false)]
		[ClientControlProperty]
		[Category("Appearance")]
		[Description("Specifying if items images should be preloaded.")]
		[ClientPropertyName("_enableItemImagesPreloading")]
		public bool EnableImagePreloading
		{
			get
			{
				return (bool)(this.ViewState["EnableImagePreloading"] ?? false);
			}
			set
			{
				this.ViewState["EnableImagePreloading"] = value;
			}
		}

		/// <summary>
		/// Populates the <strong>RadMenu</strong> control from external XML file.
		/// </summary>
		/// <remarks>
		/// The newly added items will be appended after any existing ones.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to populate <strong>RadMenu</strong> control
		///     from XML file. 
		///     <code lang="CS">
		/// private void Page_Load(object sender, EventArgs e)
		/// {
		///     if (!Page.IsPostBack)
		///     {
		///         RadMenu1.LoadContentFile("~/Menu/Examples/Menu.xml");
		///     }
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Private Sub Page_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		///     If Not Page.IsPostBack Then
		///         RadMenu1.LoadContentFile("~/Menu/Examples/Menu.xml")
		///     End If
		/// End Sub
		///     </code>
		/// </example>
		/// <param name="xmlFileName">The name of the XML file.</param>
		// Token: 0x060035FD RID: 13821 RVA: 0x000B2AB6 File Offset: 0x000B0CB6
		public override void LoadContentFile(string xmlFileName)
		{
			base.LoadContentFile(xmlFileName);
		}

		/// <summary>
		/// Gets a linear list of all items in the <strong>RadMenu</strong>
		/// control.
		/// </summary>
		/// <returns>
		/// An <strong>IList&lt;RadMenuItem&gt;</strong> containing all items (from all hierarchy
		/// levels).
		/// </returns>
		/// <remarks>
		/// Use the <strong>GetAllItems</strong> method to obtain a linear collection of all
		/// items regardless their place in the hierarchy.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to disable all items within a
		///     <strong>RadMenu</strong> control. 
		///     <code lang="CS">
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     foreach (RadMenuItem item in RadMenu1.GetAllItems())
		///     {
		///         item.Enabled = false;
		///     }
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		///     For Each childItem As RadMenuItem In RadMenu1.GetAllItems
		///         childItem.Enabled = False
		///     Next
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x060035FE RID: 13822 RVA: 0x000B2ABF File Offset: 0x000B0CBF
		public IList<RadMenuItem> GetAllItems()
		{
			return base.GetAllChildren<RadMenuItem>();
		}

		/// <summary>
		///     Searches the <strong>RadMenu</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property is equal
		///     to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="text">The value to search for.</param>
		// Token: 0x060035FF RID: 13823 RVA: 0x000B2AC7 File Offset: 0x000B0CC7
		public RadMenuItem FindItemByText(string text)
		{
			return base.FindChildByText<RadMenuItem>(text);
		}

		/// <summary>
		///     Searches the <strong>RadMenu</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.Text">Text</see> property is equal
		///     to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="text">The value to search for.</param> 
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06003600 RID: 13824 RVA: 0x000B2AD0 File Offset: 0x000B0CD0
		public RadMenuItem FindItemByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadMenuItem>(text, ignoreCase);
		}

		/// <summary>
		///     Searches the <strong>RadMenu</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property is
		///     equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="value">The value to search for.</param>
		// Token: 0x06003601 RID: 13825 RVA: 0x000B2ADA File Offset: 0x000B0CDA
		public RadMenuItem FindItemByValue(string value)
		{
			return this.FindChildByValue<RadMenuItem>(value);
		}

		/// <summary>
		///     Searches the <strong>RadMenu</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.Value">Value</see> property is
		///     equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first item matching the search criteria. If no item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="value">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x06003602 RID: 13826 RVA: 0x000B2AE3 File Offset: 0x000B0CE3
		public RadMenuItem FindItemByValue(string value, bool ignoreCase)
		{
			return this.FindChildByValue<RadMenuItem>(value, ignoreCase);
		}

		/// <summary>
		///     Searches the <strong>RadMenu</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">Item</see> with a <see cref="P:Telerik.Web.UI.RadMenuItem.NavigateUrl">NavigateUrl</see>
		///     property equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">Item</see> whose <see cref="P:Telerik.Web.UI.RadMenuItem.NavigateUrl">NavigateUrl</see>
		///     property is equal to the specified value.
		/// </returns>
		/// <remarks>
		/// The method returns the first Item matching the search criteria. If no Item is
		/// matching then <strong>null</strong> (<strong>Nothing</strong> in VB.NET) is
		/// returned.
		/// </remarks>
		/// <param name="url">The value to search for.</param>
		// Token: 0x06003603 RID: 13827 RVA: 0x000B2AED File Offset: 0x000B0CED
		public RadMenuItem FindItemByUrl(string url)
		{
			return base.FindChildByUrl<RadMenuItem>(url);
		}

		/// <summary>
		/// Returns  the first <strong>RadMenuItem</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindItem</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadMenu1.FindItem(ItemWithEqualsTextAndValue);
		/// }
		/// private static bool ItemWithEqualsTextAndValue(RadMenuItem item)
		/// {
		///     if (item.Text == item.Value)
		///     {
		///         return true;
		///     }
		///     else
		///     {
		///         return false;
		///     }
		/// }
		/// </code>
		/// <code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs)
		///     RadMenu1.FindItem(ItemWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function ItemWithEqualsTextAndValue(ByVal item As RadMenuItem) As Boolean
		///     If item.Text = item.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x06003604 RID: 13828 RVA: 0x000B2AF6 File Offset: 0x000B0CF6
		public RadMenuItem FindItem(Predicate<RadMenuItem> match)
		{
			return base.FindChild<RadMenuItem>(match);
		}

		/// <summary>
		/// This methods clears the selected item of the current RadMenu instance.
		/// Useful when you need to clear item selection after postback.
		/// </summary>
		// Token: 0x06003605 RID: 13829 RVA: 0x000B2B00 File Offset: 0x000B0D00
		public void ClearSelectedItem()
		{
			foreach (RadMenuItem radMenuItem in this.GetAllItems())
			{
				radMenuItem.Selected = false;
			}
		}

		/// <summary>
		/// Occurs on the server when an item in the <strong>RadMenu</strong> control is
		/// created.
		/// </summary>
		/// <remarks>
		/// 	<para>The <b>ItemCreated</b> event is raised every time a new item is
		///     added.</para>
		/// 	<para>The <b>ItemCreated</b> event is not related to data binding and you
		///     cannot retrieve the <strong>DataItem</strong> of the item in the event
		///     handler.</para>
		/// 	<para>The <b>ItemCreated</b> event is often useful in scenarios where you want
		///     to initialize all items - for example setting the <strong>ToolTip</strong> of each
		///     <strong>RadMenuItem</strong> to be equal to the <strong>Text</strong> property.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>ItemCreated</strong>
		///     event to set the <strong>ToolTip</strong> property of each item.
		///     <code lang="CS">
		/// private void RadMenu1_ItemCreated(object sender, Telerik.WebControls.RadMenuItemEventArgs e)
		/// {
		///     e.Item.ToolTip = e.Item.Text;
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub RadMenu1_ItemCreated(ByVal sender As Object, ByVal e As Telerik.WebControls.RadMenuItemEventArgs) Handles RadMenu1.ItemCreated
		///     e.Item.ToolTip = e.Item.Text
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x14000095 RID: 149
		// (add) Token: 0x06003606 RID: 13830 RVA: 0x000B2B50 File Offset: 0x000B0D50
		// (remove) Token: 0x06003607 RID: 13831 RVA: 0x000B2B63 File Offset: 0x000B0D63
		[Description("Fired after a RadMenuItem is created.")]
		[Category("Behavior")]
		public event RadMenuEventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(RadMenu.ItemCreatedEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadMenu.ItemCreatedEvent, value);
			}
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x000B2B76 File Offset: 0x000B0D76
		protected virtual void OnItemCreated(RadMenuEventArgs e)
		{
			this.RaiseMenuItemEvent(RadMenu.ItemCreatedEvent, e);
		}

		/// <summary>Occurs before template is being applied to the menu item.</summary>
		/// <remarks>
		/// 	The TemplateNeeded event is raised before a template is been applied on the menu item, 
		/// 	both during round-trips (postbacks) and at the time data is bound to the control. The TemplateNeeded event is not raised for menu items
		/// 	which are defined inline in the page or user control.
		/// 	<para>The TemplateNeeded event is commonly used for dynamic templating.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>TemplateNeeded</strong> event
		///     to apply templates with respect to the <strong>Value</strong> property the menu items. 
		///     <code lang="CS">
		/// 		 protected void RadMenu1_TemplateNeeded(object sender, Telerik.Web.UI.RadMenuEventArgs e)
		/// 		 {
		/// 		    string value = e.Item.Value;
		///             if (value != null)
		///             {
		///                // if the value is an even number
		///                if ((Int32.Parse(value) % 2) == 0)
		///                {
		///                   var textBoxTemplate = new TextBoxTemplate();
		///                   textBoxTemplate.InstantiateIn(e.Item);        
		///                }
		///             }
		/// 		 }
		///     </code>
		/// 	<code lang="VB">
		/// 		 Sub RadMenu1_Template(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadMenuEventArgs) Handles RadMenu1.TemplateNeeded
		///              Dim value As String = e.Item.Value
		///              If value IsNot Nothing Then
		///                  ' if the value is an even number
		///                  If ((Int32.Parse(value) Mod 2) = 0) Then
		///                      Dim textBoxTemplate As TextBoxTemplate = New TextBoxTemplate()
		///                      textBoxTemplate.InstantiateIn(e.Item)
		///                  End If
		///              End If
		/// 		 End Sub
		///     </code>
		/// </example>
		// Token: 0x14000096 RID: 150
		// (add) Token: 0x06003609 RID: 13833 RVA: 0x000B2B84 File Offset: 0x000B0D84
		// (remove) Token: 0x0600360A RID: 13834 RVA: 0x000B2B97 File Offset: 0x000B0D97
		public event RadMenuEventHandler TemplateNeeded
		{
			add
			{
				base.Events.AddHandler(RadMenu.TemplateNeededEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadMenu.TemplateNeededEvent, value);
			}
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x000B2BAA File Offset: 0x000B0DAA
		protected virtual void OnTemplateNeeded(RadMenuEventArgs e)
		{
			this.RaiseMenuItemEvent(RadMenu.TemplateNeededEvent, e);
		}

		/// <summary>
		///     Occurs on the server when a menu item in the <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see>
		///     control is clicked.
		/// </summary>
		/// <remarks>
		/// 	<para>
		/// 		The menu will also postback if you navigate to a menu item
		///         using the [menu item] key and then press [enter] on the menu item that is focused. The
		///         instance of the clicked menu item is passed to the <strong>MenuItemClick</strong> event
		///         handler - you can obtain a reference to it using the eventArgs.RadMenuItem property.
		///     </para>
		/// </remarks>
		// Token: 0x14000097 RID: 151
		// (add) Token: 0x0600360C RID: 13836 RVA: 0x000B2BB8 File Offset: 0x000B0DB8
		// (remove) Token: 0x0600360D RID: 13837 RVA: 0x000B2BCB File Offset: 0x000B0DCB
		[Description("Fired after a menu item is clicked.")]
		public virtual event RadMenuEventHandler ItemClick
		{
			add
			{
				base.Events.AddHandler(RadMenu.ItemClickEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadMenu.ItemClickEvent, value);
			}
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x000B2BDE File Offset: 0x000B0DDE
		protected virtual void OnItemClick(RadMenuEventArgs e)
		{
			this.RaiseMenuItemEvent(RadMenu.ItemClickEvent, e);
		}

		/// <summary>Occurs after a menu item is data bound.</summary>
		/// <remarks>
		/// 	<para>
		///         The <strong>ItemDataBound</strong> event is raised for each menu item upon
		///         databinding. You can retrieve the item being bound using the event arguments.
		///         The <strong>DataItem</strong> associated with the item can be retrieved using
		///         the <see cref="P:Telerik.Web.UI.RadMenuItem.DataItem">DataItem</see> property.
		///     </para>
		/// 	<para>The <strong>ItemDataBound</strong> event is often used in scenarios when
		///     you want to perform additional mapping of fields from the <strong>DataItem</strong>
		///     to their respective properties in the <strong>RadMenuItem</strong> class.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to map fields from the data item to
		///     <see cref="T:Telerik.Web.UI.RadMenuItem">item properties using the <strong>ItemDataBound</strong>
		///     event.</see>
		/// 	<code lang="CS">
		/// private void RadMenu1_ItemDataBound(object sender, Telerik.WebControls.RadMenuEventArgs e)
		/// {
		///     RadMenuItem item = e.RadMenuItem;
		///     DataRowView dataRow = (DataRowView) e.Item.DataItem;
		///
		///     item.ImageUrl = "image" + dataRow["ID"].ToString() + ".gif";
		///     item.NavigateUrl = dataRow["URL"].ToString();
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub RadMenu1_ItemDataBound(ByVal sender As Object, ByVal e As RadMenuEventArgs) Handles RadMenu1.ItemDataBound
		///     Dim item As RadMenuItem = e.RadMenuItem
		///     Dim dataRow As DataRowView = CType(e.Item.DataItem, DataRowView)
		///
		///     item.ImageUrl = "image" + dataRow("ID").ToString() + ".gif"
		///     item.NavigateUrl = dataRow("URL").ToString()
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x14000098 RID: 152
		// (add) Token: 0x0600360F RID: 13839 RVA: 0x000B2BEC File Offset: 0x000B0DEC
		// (remove) Token: 0x06003610 RID: 13840 RVA: 0x000B2BFF File Offset: 0x000B0DFF
		[Category("Behavior")]
		[Description("Fired after a RadMenuItem is databound.")]
		public event RadMenuEventHandler ItemDataBound
		{
			add
			{
				base.Events.AddHandler(RadMenu.ItemDataBoundEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadMenu.ItemDataBoundEvent, value);
			}
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x000B2C12 File Offset: 0x000B0E12
		protected virtual void OnItemDataBound(RadMenuEventArgs e)
		{
			this.RaiseMenuItemEvent(RadMenu.ItemDataBoundEvent, e);
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// the mouse moves over a menu item in the <strong>RadMenu</strong> control.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientMouseOver</strong>
		/// 		<font color="black">client-side event handler is called when the mouse moves over a
		///     menu item.</font> Two parameters are passed to the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with two properties, <strong>get_item()</strong> (the
		///         instance of the menu item) and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event cannot be cancelled.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientMouseOver</strong> property. 
		///     <para>
		/// 		<div class="LanguageSpecific" name="Code_VB">
		///             &lt;script type="text/javascript"&gt;<br />
		///              function onClientMouseOverHandler(sender, eventArgs)<br />
		///              {<br />
		///              alert(eventArgs.get_item().get_text());<br />
		///              }<br />
		///             &lt;/script&gt;
		///         </div>
		/// 		<div class="LanguageSpecific" name="Code_VB">
		///             &lt;telerik:RadMenu ID="RadMenu1"<br />
		///              runat= "server"<br />
		/// 			<strong>OnClientMouseOver="onClientMouseOverHandler"</strong>&gt;<br />
		///             ....<br />
		///             &lt;/telerik:RadMenu&gt;
		///         </div>
		/// 	</para>
		/// </example>
		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x000B2C20 File Offset: 0x000B0E20
		// (set) Token: 0x06003613 RID: 13843 RVA: 0x000B2C40 File Offset: 0x000B0E40
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Description("The name of the javascript function called when the mouse hovers a menu item.")]
		[Category("Client-side events")]
		[ClientControlEvent]
		[ClientPropertyName("mouseOver")]
		public string OnClientMouseOver
		{
			get
			{
				return (string)(this.ViewState["OnClientMouseOver"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientMouseOver"] = value;
			}
		}

		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientMouseOut</strong> client-side event handler
		///     is called when the mouse moves out of a menu item. Two parameters are passed to the
		///     handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with two properties, <strong>get_item()</strong> (the
		///         instance of the menu item) and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event cannot be cancelled.</para>
		/// </remarks>
		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// the mouse moves out of a menu item in the <strong>RadMenu</strong> control.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///      function onClientMouseOutHandler(sender, eventArgs)<br />
		///      {<br />
		///      alert(eventArgs.get_item().get_text());<br />
		///      }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///      runat= "server"<br />
		/// 		<strong>OnClientMouseOut="onClientMouseOutHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06003614 RID: 13844 RVA: 0x000B2C53 File Offset: 0x000B0E53
		// (set) Token: 0x06003615 RID: 13845 RVA: 0x000B2C73 File Offset: 0x000B0E73
		[DefaultValue("")]
		[ClientControlEvent]
		[Description("The name of the javascript function called after the mouse leaves a menu item.")]
		[ClientPropertyName("mouseOut")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Category("Client-side events")]
		public string OnClientMouseOut
		{
			get
			{
				return (string)(this.ViewState["OnClientMouseOut"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientMouseOut"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// a menu item gets focus.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemFocusHandler(sender, eventArgs)<br />
		///     {<br />
		///     alert(eventArgs.get_item().get_text());<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemFocus="onClientItemFocusHandler"&gt;</strong><br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientItemFocus</strong> client-side event
		///     handler is called when a menu item is selected using either the keyboard (the [TAB]
		///     or arrow keys) or by clicking it. Two parameters are passed to the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with two properties, <strong>get_item()</strong> (the
		///         instance of the menu item) and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event cannot be cancelled.</para>
		/// </remarks>
		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06003616 RID: 13846 RVA: 0x000B2C86 File Offset: 0x000B0E86
		// (set) Token: 0x06003617 RID: 13847 RVA: 0x000B2CA6 File Offset: 0x000B0EA6
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[Description("The name of the javascript function called after a menu item is checked.")]
		[Category("Client-side events")]
		[DefaultValue("")]
		[ClientPropertyName("itemFocus")]
		public string OnClientItemFocus
		{
			get
			{
				return (string)(this.ViewState["OnClientItemFocus"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemFocus"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called
		/// after an item loses focus.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientItemBlur</strong> client-side event handler
		///     is called when a menu item loses focus as a result of the user pressing a key or
		///     clicking elsewhere on the page. Two parameters are passed to the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with two properties, <strong>get_item()</strong> (the
		///         instance of the menu item) and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event cannot be cancelled.</para>
		/// </remarks>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///      function onClientItemBlurHandler(sender, eventArgs)<br />
		///      {<br />
		///      alert(eventArgs.get_item().get_text());<br />
		///      }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///      runat="server"<br />
		/// 		<strong>OnClientItemBlur="onClientItemBlurHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06003618 RID: 13848 RVA: 0x000B2CB9 File Offset: 0x000B0EB9
		// (set) Token: 0x06003619 RID: 13849 RVA: 0x000B2CD9 File Offset: 0x000B0ED9
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[DefaultValue("")]
		[Category("Client-side events")]
		[Description("The name of the javascript function called after a menu item loses focus.")]
		[ClientPropertyName("itemBlur")]
		public string OnClientItemBlur
		{
			get
			{
				return (string)(this.ViewState["OnClientItemBlur"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemBlur"] = value;
			}
		}

		/// <remarks>
		/// 	<para>This event is similar to <strong>OnClientItemFocus</strong> but fires only on
		///     mouse click.</para>
		/// 	<para>If specified, the <strong>OnClientItemClicking</strong> client-side event
		///     handler is called before a menu item is clicked upon. Two parameters are passed to
		///     the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with three properties, <strong>get_item()</strong> (the
		///         instance of the menu item), <strong>get_cancel()/set_cancel()</strong> - indicating
		/// 		if the event should be cancelled and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>The <strong>OnClientItemClicking</strong> event can be cancelled. To do so,
		///     return <strong>False</strong> from the event handler.</para>
		/// 	<div>
		/// 		<table class="hs-box"></table>
		/// 	</div>
		/// </remarks>
		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// a menu item is clicked.
		/// </summary>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemClickingHandler(sender, eventArgs)<br />
		///     {<br />
		///     if (eventArgs.get_item().get_text() == "News")<br />
		///     {</para>
		/// 	<para>return false;</para>
		/// 	<para>}<br />
		///     }<br />
		///     &lt;/script&gt;<br />
		///     &lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemClicking="onClientItemClickingHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x0600361A RID: 13850 RVA: 0x000B2CEC File Offset: 0x000B0EEC
		// (set) Token: 0x0600361B RID: 13851 RVA: 0x000B2D0C File Offset: 0x000B0F0C
		[ClientControlEvent]
		[DefaultValue("")]
		[ClientPropertyName("itemClicking")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Description("The name of the javascript function called before item clicking.")]
		[Category("Client-side events")]
		public virtual string OnClientItemClicking
		{
			get
			{
				return (string)(this.ViewState["OnClientItemClicking"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemClicking"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called
		/// after a menu item is clicked.
		/// </summary>
		/// <remarks>
		/// 	<para>This event is similar to <strong>OnClientItemFocus</strong> but fires only on
		///     mouse click.</para>
		/// 	<para>If specified, the <strong>OnClientItemClicked</strong> client-side event
		///     handler is called after a menu item is clicked upon. Two parameters are passed to
		///     the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with two properties, <strong>get_item()</strong> (the
		///         instance of the menu item) and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event cannot be cancelled.</para>
		/// </remarks>
		/// <example>
		/// &lt;script type="text/javascript"&gt;<br />
		/// function onClientItemClickedHandler(sender, eventArgs)<br />
		/// {<br />
		/// alert(eventArgs.get_item().get_text());<br />
		/// }<br />
		/// &lt;/script&gt;<br />
		/// &lt;telerik:RadMenu ID="RadMenu1"<br />
		/// runat="server"<br />
		/// 	<strong>OnClientItemClicked="onClientItemClickedHandler"</strong>&gt;<br />
		/// ....<br />
		/// &lt;/telerik:RadMenu&gt;
		/// </example>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x0600361C RID: 13852 RVA: 0x000B2D1F File Offset: 0x000B0F1F
		// (set) Token: 0x0600361D RID: 13853 RVA: 0x000B2D3F File Offset: 0x000B0F3F
		[ClientPropertyName("itemClicked")]
		[Category("Client-side events")]
		[Description("The name of the javascript function called after a menu item is clicked.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		public virtual string OnClientItemClicked
		{
			get
			{
				return (string)(this.ViewState["OnClientItemClicked"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemClicked"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// a group of child items begin to open.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <requirements>
		/// 	<para>If specified, the <strong>OnClientItemOpening</strong> client-side event handler
		///     is called when a group of child items opens. Two parameters are passed to the
		///     handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with three properties, <strong>get_item()</strong> (the
		///         instance of the menu item), <strong>get_cancel()/set_cancel()</strong> - indicating
		/// 		if the event should be cancelled and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event can be cancelled by calling eventArgs.set_cancel(true).</para>
		/// </requirements>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemOpeningHandler(sender, eventArgs)<br />
		///     {<br />
		///     alert(eventArgs.get_item().get_text());<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemOpening="onClientItemOpeningHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x0600361E RID: 13854 RVA: 0x000B2D52 File Offset: 0x000B0F52
		// (set) Token: 0x0600361F RID: 13855 RVA: 0x000B2D72 File Offset: 0x000B0F72
		[ClientControlEvent]
		[Category("Client-side events")]
		[Description("The name of the javascript function called when a menu item is opening.")]
		[DefaultValue("")]
		[ClientPropertyName("itemOpening")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		public string OnClientItemOpening
		{
			get
			{
				return (string)(this.ViewState["OnClientItemOpening"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemOpening"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// a group of child items opens.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <requirements>
		/// 	<para>If specified, the <strong>OnClientItemOpened</strong> client-side event handler
		///     is called when a group of child items opens. Two parameters are passed to the
		///     handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with two properties, <strong>get_item()</strong> (the
		///         instance of the menu item) and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event cannot be cancelled.</para>
		/// </requirements>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemOpenedHandler(sender, eventArgs)<br />
		///     {<br />
		///     alert(eventArgs.get_item().get_text());<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemOpen="onClientItemOpenedHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06003620 RID: 13856 RVA: 0x000B2D85 File Offset: 0x000B0F85
		// (set) Token: 0x06003621 RID: 13857 RVA: 0x000B2DA5 File Offset: 0x000B0FA5
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("itemOpened")]
		[Category("Client-side events")]
		[DefaultValue("")]
		[Description("The name of the javascript function called after a menu item is opened.")]
		public string OnClientItemOpened
		{
			get
			{
				return (string)(this.ViewState["OnClientItemOpened"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemOpened"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// a group of child items is closing.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemClosingHandler(sender, eventArgs)<br />
		///     {<br />
		///     alert(eventArgs.get_item().get_text());<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemClose="onClientItemClosingHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientItemClosing</strong> client-side event
		///     handler is called when a group of child items closes. Two parameters are passed to
		///     the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with three properties, <strong>get_item()</strong> (the
		///         instance of the menu item), <strong>get_cancel()/set_cancel()</strong> - indicating
		/// 		if the event should be cancelled and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event can be cancelled.</para>
		/// </remarks>
		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06003622 RID: 13858 RVA: 0x000B2DB8 File Offset: 0x000B0FB8
		// (set) Token: 0x06003623 RID: 13859 RVA: 0x000B2DD8 File Offset: 0x000B0FD8
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Description("The name of the javascript function called when a menu item is closing.")]
		[ClientControlEvent]
		[ClientPropertyName("itemClosing")]
		[Category("Client-side events")]
		public string OnClientItemClosing
		{
			get
			{
				return (string)(this.ViewState["OnClientItemClosing"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemClosing"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// a group of child items closes.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemClosedHandler(sender, eventArgs)<br />
		///     {<br />
		///     alert(eventArgs.get_item().get_text());<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemClose="onClientItemClosedHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientItemClosed</strong> client-side event
		///     handler is called when a group of child items closes. Two parameters are passed to
		///     the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with two properties, <strong>get_item()</strong> (the
		///         instance of the menu item) and <strong>get_domEvent</strong> (a reference to the browser event).</item>
		/// 	</list>
		/// 	<para>This event cannot be cancelled.</para>
		/// </remarks>
		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x06003624 RID: 13860 RVA: 0x000B2DEB File Offset: 0x000B0FEB
		// (set) Token: 0x06003625 RID: 13861 RVA: 0x000B2E0B File Offset: 0x000B100B
		[Description("The name of the javascript function called after a menu item is closed.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("itemClosed")]
		[Category("Client-side events")]
		public string OnClientItemClosed
		{
			get
			{
				return (string)(this.ViewState["OnClientItemClosed"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemClosed"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// a menu item children are about to be populated (for example from web service).
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemPopulatingHandler(sender, eventArgs)<br />
		///     {<br />
		/// 		var item = eventArgs.get_item();<br />
		/// 		var context = eventArgs.get_context();<br />
		/// 		context["CategoryID"] = item.get_value();<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemPopulating="onClientItemPopulatingHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientItemPopulating</strong> client-side event
		///     handler is called when a menu item children are about to be populated.
		/// 	Two parameters are passed to the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with three properties:
		/// 			<list type="bullet">
		/// 				<item><strong>get_item()</strong>, the instance of the menu item.</item>
		/// 				<item><strong>get_context()</strong>, an user object that will be passed to the web service.</item>
		/// 				<item><strong>set_cancel()</strong>, used to cancel the event.</item>
		/// 			</list>
		/// 		</item>
		/// 	</list>
		/// 	<para>This event can be cancelled.</para>
		/// </remarks>
		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06003626 RID: 13862 RVA: 0x000B2E1E File Offset: 0x000B101E
		// (set) Token: 0x06003627 RID: 13863 RVA: 0x000B2E3E File Offset: 0x000B103E
		[Category("Client-side events")]
		[ClientPropertyName("itemPopulating")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[Description("The name of the javascript function called before the children of a menu item are populated.")]
		public string OnClientItemPopulating
		{
			get
			{
				return (string)(this.ViewState["OnClientItemPopulating"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemPopulating"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// a menu item children were just populated (for example from web service).
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemPopulatedHandler(sender, eventArgs)<br />
		///     {<br />
		/// 		var item = eventArgs.get_item();<br />
		/// 		alert("Loading finished for " + item.get_text());<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemPopulated="onClientItemPopulatedHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientItemPopulated</strong> client-side event
		///     handler is called when a menu item children were just populated.
		/// 	Two parameters are passed to the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with one property:
		/// 			<list type="bullet">
		/// 				<item><strong>get_item()</strong>, the instance of the menu item.</item>
		/// 			</list>
		/// 		</item>
		/// 	</list>
		/// 	<para>This event cannot be cancelled.</para>
		/// </remarks>
		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06003628 RID: 13864 RVA: 0x000B2E51 File Offset: 0x000B1051
		// (set) Token: 0x06003629 RID: 13865 RVA: 0x000B2E71 File Offset: 0x000B1071
		[Category("Client-side events")]
		[Description("The name of the javascript function called after the children of a menu item were populated.")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("itemPopulated")]
		[DefaultValue("")]
		public string OnClientItemPopulated
		{
			get
			{
				return (string)(this.ViewState["OnClientItemPopulated"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemPopulated"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the on OnClientMenuPopulating javascript function called before the children of a menu item are populated..
		/// </summary>
		/// <value>The OnClientMenuPopulating.</value>
		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x0600362A RID: 13866 RVA: 0x000B2E84 File Offset: 0x000B1084
		// (set) Token: 0x0600362B RID: 13867 RVA: 0x000B2EA4 File Offset: 0x000B10A4
		[ClientControlEvent]
		[Description("The name of the javascript function called before the children of a menu item are populated.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientPropertyName("menuPopulating")]
		[Category("Client-side events")]
		public string OnClientMenuPopulating
		{
			get
			{
				return (string)(this.ViewState["OnClientMenuPopulating"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientMenuPopulating"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the OnClientMenuPopulated- the javascript function called before the children of a menu item are populated.
		/// </summary>
		/// <value>The OnClientMenuPopulated.</value>
		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x0600362C RID: 13868 RVA: 0x000B2EB7 File Offset: 0x000B10B7
		// (set) Token: 0x0600362D RID: 13869 RVA: 0x000B2ED7 File Offset: 0x000B10D7
		[Description("The name of the javascript function called before the children of a menu item are populated.")]
		[ClientControlEvent]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientPropertyName("menuPopulated")]
		[Category("Client-side events")]
		public string OnClientMenuPopulated
		{
			get
			{
				return (string)(this.ViewState["OnClientMenuPopulated"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientMenuPopulated"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// the operation for populating the children of a menu item has failed.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientItemPopulationFailedHandler(sender, eventArgs)<br />
		///     {<br />
		/// 		var item = eventArgs.get_item();<br />
		/// 		var errorMessage = eventArgs.get_errorMessage();<br />
		/// 		<br />
		/// 		alert("Error: " + errorMessage);<br />
		/// 		eventArgs.set_cancel(true);<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat="server"<br />
		/// 		<strong>OnClientItemPopulationFailed="onClientItemPopulationFailedHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <remarks>
		/// 	<para>If specified, the <strong>OnClientItemPopulationFailed</strong> client-side event
		///     handler is called when the operation to populate the children of a menu item has failed.
		/// 	Two parameters are passed to the handler:</para>
		/// 	<list type="bullet">
		/// 		<item><strong>sender</strong>, the menu client object;</item>
		/// 		<item><strong>eventArgs</strong> with two properties:
		/// 			<list type="bullet">
		/// 				<item><strong>get_item()</strong>, the instance of the menu item.</item>
		/// 				<item><strong>set_cancel()</strong>, set to true to suppress the default action (alert message).</item>
		/// 			</list>
		/// 		</item>
		/// 	</list>
		/// 	<para>This event can be cancelled.</para>
		/// </remarks>
		// Token: 0x170011D0 RID: 4560
		// (get) Token: 0x0600362E RID: 13870 RVA: 0x000B2EEA File Offset: 0x000B10EA
		// (set) Token: 0x0600362F RID: 13871 RVA: 0x000B2F0A File Offset: 0x000B110A
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[Category("Client-side events")]
		[Description("The name of the javascript function called when the operation to populate the children of a menu item has failed.")]
		[ClientControlEvent]
		[ClientPropertyName("itemPopulationFailed")]
		public string OnClientItemPopulationFailed
		{
			get
			{
				return (string)(this.ViewState["OnClientItemPopulationFailed"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientItemPopulationFailed"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the JavaScript function called when the client template for an item is evaluated
		/// </summary>
		// Token: 0x170011D1 RID: 4561
		// (get) Token: 0x06003630 RID: 13872 RVA: 0x000B2F1D File Offset: 0x000B111D
		// (set) Token: 0x06003631 RID: 13873 RVA: 0x000B2F3D File Offset: 0x000B113D
		[Category("Client-side events")]
		[Description("The name of the JavaScript function called when the client template for a item is evaluated")]
		[ClientControlEvent]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientPropertyName("templateDataBound")]
		[DefaultValue("")]
		public string OnClientTemplateDataBound
		{
			get
			{
				return (string)(this.ViewState["OnClientTemplateDataBound"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientTemplateDataBound"] = value;
			}
		}

		/// <remarks>
		/// 	<para>If specified, the <strong>OnClienLoad</strong> client-side event handler is
		///     called after the menu is fully initialized on the client.</para>
		/// 	<para>A single parameter - the menu client object - is passed to the
		///     handler.</para>
		/// 	<para>This event cannot be cancelled.</para>
		/// </remarks>
		/// <example>
		/// 	<para>&lt;script type="text/javascript"&gt;<br />
		///     function onClientLoadHandler(sender)<br />
		///     {<br />
		/// 		alert(sender.get_id());<br />
		///     }<br />
		///     &lt;/script&gt;</para>
		/// 	<para>&lt;telerik:RadMenu ID="RadMenu1"<br />
		///     runat= "server"<br />
		/// 		<strong>OnClientLoad="onClientLoadHandler"</strong>&gt;<br />
		///     ....<br />
		///     &lt;/telerik:RadMenu&gt;</para>
		/// </example>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called
		/// after the <strong>RadMenu</strong> client-side object is initialized.
		/// </summary>
		// Token: 0x170011D2 RID: 4562
		// (get) Token: 0x06003632 RID: 13874 RVA: 0x000B2F50 File Offset: 0x000B1150
		// (set) Token: 0x06003633 RID: 13875 RVA: 0x000B2F70 File Offset: 0x000B1170
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[ClientControlEvent]
		[Category("Client-side events")]
		[Description("The name of the javascript function called after a menu is loaded.")]
		[ClientPropertyName("load")]
		public string OnClientLoad
		{
			get
			{
				return (string)(this.ViewState["OnClientLoad"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientLoad"] = value;
			}
		}

		// Token: 0x170011D3 RID: 4563
		// (get) Token: 0x06003634 RID: 13876 RVA: 0x000B2F83 File Offset: 0x000B1183
		protected override string CssClassFormatString
		{
			get
			{
				return this.Renderer.CssClassFormatString;
			}
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06003635 RID: 13877 RVA: 0x000B2F90 File Offset: 0x000B1190
		IRadMenuItemContainer IRadMenuItemContainer.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06003636 RID: 13878 RVA: 0x000B2F93 File Offset: 0x000B1193
		internal override bool SupportsOData
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06003637 RID: 13879 RVA: 0x000B2F96 File Offset: 0x000B1196
		protected internal override bool SupportsRenderingMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06003638 RID: 13880 RVA: 0x000B2F9C File Offset: 0x000B119C
		internal bool AutoPostBack
		{
			get
			{
				return (RadMenuEventHandler)base.Events[RadMenu.ItemClickEvent] != null || !string.IsNullOrEmpty(this.PostBackUrl);
			}
		}

		/// <summary>
		/// Will be serialized to the client, so it can render
		/// the UL element with of the root group with the appropriate class.
		/// </summary>
		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x06003639 RID: 13881 RVA: 0x000B2FD2 File Offset: 0x000B11D2
		// (set) Token: 0x0600363A RID: 13882 RVA: 0x000B2FDA File Offset: 0x000B11DA
		[DefaultValue("")]
		[ClientControlProperty]
		[ClientPropertyName("_childListElementCssClass")]
		protected internal string ChildListElementCssClass { get; set; }

		// Token: 0x0600363B RID: 13883 RVA: 0x000B2FE4 File Offset: 0x000B11E4
		internal static string GetFlowCssClass(ItemFlow flow)
		{
			switch (flow)
			{
			case ItemFlow.Vertical:
				return "rmVertical";
			case ItemFlow.Horizontal:
				return "rmHorizontal";
			default:
				return string.Empty;
			}
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x000B3014 File Offset: 0x000B1214
		public RadMenu()
		{
			this._webServiceSettings = new NavigationControlWebServiceSettings(this.ViewState);
			this._groupSettings = new RadMenuItemGroupSettings(this.ViewState);
			this._expandAnimation = new MenuAnimationSettings("Expand", this.ViewState);
			this._collapseAnimation = new MenuAnimationSettings("Collapse", this.ViewState);
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x000B308B File Offset: 0x000B128B
		protected override NavigationItemBindingCollection CreateDataBindings()
		{
			return new RadMenuItemBindingCollection();
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x000B3092 File Offset: 0x000B1292
		protected internal override ControlItem CreateItem()
		{
			return new RadMenuItem();
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000B3099 File Offset: 0x000B1299
		protected override ControlItemCollection CreateChildItemCollection()
		{
			return new RadMenuItemCollection(this);
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x000B30A4 File Offset: 0x000B12A4
		protected internal override void InitializeItem(ControlItem item)
		{
			RadMenuItem radMenuItem = item as RadMenuItem;
			radMenuItem.ApplyContentTemplate();
			base.InitializeItem(item);
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000B30C8 File Offset: 0x000B12C8
		protected override void DescribeComponent(IScriptDescriptor descriptor)
		{
			List<JavaScriptConverter> list = new List<JavaScriptConverter>
			{
				new RadMenuItemConverter(),
				new RadMenuItemGroupSettingsConverter(),
				new AttributeCollectionConverter()
			};
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(list);
			descriptor.AddScriptProperty("itemData", javaScriptSerializer.Serialize(this.Items.VisibleItems));
			if (base.Attributes.Count > 0)
			{
				descriptor.AddScriptProperty("attributes", javaScriptSerializer.Serialize(base.Attributes));
			}
			if (this.AutoPostBack)
			{
				descriptor.AddProperty("_postBackReference", this.GetPostbackEventReference());
			}
			if (this.SelectedItem != null && this.SelectedItem.Visible)
			{
				descriptor.AddProperty("_selectedItemIndex", this.SelectedItem.HierarchicalIndex);
			}
			if (!string.IsNullOrEmpty(this.ClientItemTemplate))
			{
				descriptor.AddProperty("clientTemplate", this.ClientItemTemplate);
			}
			if (!string.IsNullOrEmpty(this._cachedClickedIndex))
			{
				descriptor.AddProperty("_cachedClickedIndex", this._cachedClickedIndex);
			}
			if (this.IsBoundUsingOData && this.DataBindings.Count > 0)
			{
				descriptor.AddScriptProperty("dataBindings", javaScriptSerializer.Serialize(DataBindingsCollection.FromStateManagedCollection(this.DataBindings)));
			}
			ControlItemContainer.AddProperty(descriptor, "_skin", base.RuntimeSkin, string.Empty);
			if (this.ResolvedRenderMode == RenderMode.Mobile && !this.Height.IsEmpty)
			{
				descriptor.AddProperty("_popUpHeight", this.Height.Value);
			}
			if (!string.IsNullOrEmpty(this.ClientDataSourceID))
			{
				descriptor.AddProperty("_dataFieldParentID", this.DataFieldParentID);
				descriptor.AddProperty("_dataFieldID", this.DataFieldID);
				descriptor.AddProperty("_dataNavigateUrlField", this.DataNavigateUrlField);
			}
			base.DescribeRenderingMode(descriptor);
			this.DescribeDefaultGroupSettings(javaScriptSerializer, descriptor);
			this.DescribeLoadingTemplate(descriptor);
			this.AriaSettings.Describe(descriptor);
			this.ExpandAnimation.Describe("expandAnimation", javaScriptSerializer, descriptor);
			this.CollapseAnimation.Describe("collapseAnimation", javaScriptSerializer, descriptor);
			this.WebServiceSettings.Describe("webServiceSettings", javaScriptSerializer, descriptor);
			base.DescribeComponent(descriptor);
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000B32EC File Offset: 0x000B14EC
		private void DescribeDefaultGroupSettings(JavaScriptSerializer serializer, IScriptDescriptor descriptor)
		{
			RadMenuItemGroupSettingsConverter radMenuItemGroupSettingsConverter = new RadMenuItemGroupSettingsConverter();
			IDictionary<string, object> dictionary = radMenuItemGroupSettingsConverter.Serialize(this.DefaultGroupSettings, serializer);
			if (dictionary.Count > 0)
			{
				descriptor.AddProperty("defaultGroupSettings", serializer.Serialize(this.DefaultGroupSettings));
			}
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000B3330 File Offset: 0x000B1530
		private void DescribeLoadingTemplate(IScriptDescriptor descriptor)
		{
			if (this.LoadingStatusTemplate != null)
			{
				Control control = new Control();
				this.Controls.Add(control);
				this.LoadingStatusTemplate.InstantiateIn(control);
				StringWriter stringWriter = new StringWriter();
				control.RenderControl(new HtmlTextWriter(stringWriter));
				descriptor.AddProperty("loadingTemplate", stringWriter.ToString());
				this.Controls.Remove(control);
			}
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x000B3394 File Offset: 0x000B1594
		protected void RaiseMenuItemEvent(object eventKey, RadMenuEventArgs e)
		{
			RadMenuEventHandler radMenuEventHandler = (RadMenuEventHandler)base.Events[eventKey];
			if (radMenuEventHandler != null)
			{
				radMenuEventHandler(this, e);
			}
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x000B33BE File Offset: 0x000B15BE
		protected override void RaiseItemCreated(ControlItem item)
		{
			this.OnItemCreated(new RadMenuEventArgs((RadMenuItem)item));
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000B33D1 File Offset: 0x000B15D1
		protected override void RaiseTemplateNeeded(ControlItem item)
		{
			this.OnTemplateNeeded(new RadMenuEventArgs((RadMenuItem)item));
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x000B33E4 File Offset: 0x000B15E4
		protected virtual void RaiseItemClick(ControlItem item)
		{
			this.OnItemClick(new RadMenuEventArgs((RadMenuItem)item));
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x000B33F7 File Offset: 0x000B15F7
		protected internal override void RaiseItemDataBound(ControlItem item)
		{
			this.OnItemDataBound(new RadMenuEventArgs((RadMenuItem)item));
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000B340A File Offset: 0x000B160A
		protected internal override IRenderer CreateControlRenderer()
		{
			return RendererFactory.CreateMenuRenderer(this);
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000B3414 File Offset: 0x000B1614
		internal void CallBaseAddAttributesToRender(HtmlTextWriter writer)
		{
			short tabIndex = this.TabIndex;
			this.TabIndex = 0;
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, tabIndex.ToString());
			base.AddAttributesToRender(writer);
			this.TabIndex = tabIndex;
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000B344C File Offset: 0x000B164C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			this.Renderer.AddAttributesToRender(writer);
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000B345A File Offset: 0x000B165A
		protected override void RenderContents(HtmlTextWriter writer)
		{
			this.EnsureChildControls();
			this.Renderer.RenderContents(writer);
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x000B3470 File Offset: 0x000B1670
		protected override void ReadXmlForChildren(XmlReader reader)
		{
			do
			{
				reader.Read();
			}
			while (reader.NodeType == XmlNodeType.Comment);
			if (reader.NodeType == XmlNodeType.EndElement)
			{
				return;
			}
			RadMenuItemGroupSettings radMenuItemGroupSettings = new RadMenuItemGroupSettings();
			XmlPersister.Deserialize(radMenuItemGroupSettings, null, null, reader);
			this.DefaultGroupSettings.ExpandDirection = radMenuItemGroupSettings.ExpandDirection;
			this.DefaultGroupSettings.OffsetX = radMenuItemGroupSettings.OffsetX;
			this.DefaultGroupSettings.OffsetY = radMenuItemGroupSettings.OffsetY;
			this.DefaultGroupSettings.Flow = radMenuItemGroupSettings.Flow;
			if (radMenuItemGroupSettings.Width != Unit.Empty)
			{
				this.Width = radMenuItemGroupSettings.Width;
			}
			if (radMenuItemGroupSettings.Height != Unit.Empty)
			{
				this.Height = radMenuItemGroupSettings.Height;
			}
			base.ReadXmlForChildren(reader);
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x000B352E File Offset: 0x000B172E
		protected override void LoadXml(ControlItemContainer deserialized)
		{
			base.LoadXml(deserialized);
			XmlPersister.MergeObjects(((RadMenu)deserialized).DefaultGroupSettings, this.DefaultGroupSettings);
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x000B354D File Offset: 0x000B174D
		protected override void WriteXmlForChildren(XmlWriter writer)
		{
			writer.WriteStartElement("Group");
			this.DefaultGroupSettings.SerializeTo(writer);
			base.WriteXmlForChildren(writer);
			writer.WriteEndElement();
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x000B3574 File Offset: 0x000B1774
		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[base.ClientStateFieldID];
			if (string.IsNullOrEmpty(text) || text == "null")
			{
				return false;
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			try
			{
				this.LoadClientState(javaScriptSerializer.Deserialize<RadMenuClientState>(text));
			}
			catch (Exception)
			{
			}
			return false;
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x000B35D0 File Offset: 0x000B17D0
		private void LoadClientState(RadMenuClientState clientState)
		{
			if (clientState.LogEntries != null)
			{
				ClientStateLogPlayer<RadMenuItem> clientStateLogPlayer = new ClientStateLogPlayer<RadMenuItem>(this);
				this._clientChanges = clientStateLogPlayer.Play(clientState.LogEntries);
			}
			if (!string.IsNullOrEmpty(clientState.SelectedItemIndex))
			{
				RadMenuItem radMenuItem = (RadMenuItem)this.FindItemByHierarchicalIndex(clientState.SelectedItemIndex);
				if (radMenuItem != null)
				{
					radMenuItem.Selected = true;
				}
			}
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x000B3627 File Offset: 0x000B1827
		void IPostBackEventHandler.RaisePostBackEvent(string nodeIndex)
		{
			this.RaisePostBackEvent(nodeIndex);
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x000B3630 File Offset: 0x000B1830
		protected virtual void RaisePostBackEvent(string nodeIndex)
		{
			ControlItem controlItem = this.FindItemByHierarchicalIndex(nodeIndex);
			if (controlItem != null)
			{
				this._cachedClickedIndex = nodeIndex;
				this.RaiseItemClick(controlItem);
			}
		}

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06003654 RID: 13908 RVA: 0x000B3656 File Offset: 0x000B1856
		// (set) Token: 0x06003655 RID: 13909 RVA: 0x000B3674 File Offset: 0x000B1874
		[SimplePersistenceSetting]
		internal string SelectedIndex
		{
			get
			{
				if (this.SelectedItem != null)
				{
					return this.SelectedItem.GetHierarchicalIndex();
				}
				return string.Empty;
			}
			set
			{
				RadMenuItem radMenuItem = this.FindItemByHierarchicalIndex(value) as RadMenuItem;
				if (radMenuItem != null)
				{
					radMenuItem.Selected = true;
				}
			}
		}

		/// <exclude /> 
		/// <excludetoc />
		// Token: 0x06003656 RID: 13910 RVA: 0x000B3698 File Offset: 0x000B1898
		protected internal override void DescribeClientProperties(IScriptDescriptor descriptor)
		{
			base.DescribeProperty<int>(descriptor, "autoScrollMinimumHeight", this.AutoScrollMinimumHeight, 50);
			base.DescribeProperty<int>(descriptor, "autoScrollMinimumWidth", this.AutoScrollMinimumWidth, 50);
			base.DescribeProperty<string>(descriptor, "_childListElementCssClass", this.ChildListElementCssClass, "");
			base.DescribeProperty<bool>(descriptor, "clickToOpen", this.ClickToOpen, false);
			base.DescribeProperty<int>(descriptor, "collapseDelay", this.CollapseDelay, 500);
			base.DescribeProperty<bool>(descriptor, "enableAriaSupport", this.EnableAriaSupport, false);
			base.DescribeProperty<bool>(descriptor, "enableAutoScroll", this.EnableAutoScroll, false);
			base.DescribeProperty<bool>(descriptor, "_enableItemImagesPreloading", this.EnableImagePreloading, false);
			base.DescribeProperty<bool>(descriptor, "enableImageSprites", this.EnableImageSprites, false);
			base.DescribeProperty<bool>(descriptor, "enableOverlay", this.EnableOverlay, true);
			base.DescribeProperty<bool>(descriptor, "enableRootItemScroll", this.EnableRootItemScroll, false);
			base.DescribeProperty<bool>(descriptor, "enableRoundedCorners", this.EnableRoundedCorners, false);
			base.DescribeProperty<bool>(descriptor, "enableScreenBoundaryDetection", this.EnableScreenBoundaryDetection, true);
			base.DescribeProperty<bool>(descriptor, "enableSelection", this.EnableSelection, true);
			base.DescribeProperty<bool>(descriptor, "enableShadows", this.EnableShadows, false);
			base.DescribeProperty<int>(descriptor, "expandDelay", this.ExpandDelay, 100);
			base.DescribeProperty<ItemFlow>(descriptor, "_flow", this.Flow, ItemFlow.Horizontal);
			base.DescribeProperty<bool>(descriptor, "persistLoadOnDemandItems", this.PersistLoadOnDemandItems, true);
			base.DescribeProperty<string>(descriptor, "_selectedValue", this.SelectedValue, "");
			base.DescribeProperty<bool>(descriptor, "showToggleHandle", this.ShowToggleHandle, false);
			base.DescribeClientProperties(descriptor);
		}

		/// <exclude /> 
		/// <excludetoc />
		// Token: 0x06003657 RID: 13911 RVA: 0x000B3838 File Offset: 0x000B1A38
		protected internal override void DescribeClientEvents(IScriptDescriptor descriptor)
		{
			RadDataBoundControl.DescribeEvent(descriptor, "itemBlur", this.OnClientItemBlur);
			RadDataBoundControl.DescribeEvent(descriptor, "itemClicked", this.OnClientItemClicked);
			RadDataBoundControl.DescribeEvent(descriptor, "itemClicking", this.OnClientItemClicking);
			RadDataBoundControl.DescribeEvent(descriptor, "itemClosed", this.OnClientItemClosed);
			RadDataBoundControl.DescribeEvent(descriptor, "itemClosing", this.OnClientItemClosing);
			RadDataBoundControl.DescribeEvent(descriptor, "itemFocus", this.OnClientItemFocus);
			RadDataBoundControl.DescribeEvent(descriptor, "itemOpened", this.OnClientItemOpened);
			RadDataBoundControl.DescribeEvent(descriptor, "itemOpening", this.OnClientItemOpening);
			RadDataBoundControl.DescribeEvent(descriptor, "itemPopulated", this.OnClientItemPopulated);
			RadDataBoundControl.DescribeEvent(descriptor, "itemPopulating", this.OnClientItemPopulating);
			RadDataBoundControl.DescribeEvent(descriptor, "itemPopulationFailed", this.OnClientItemPopulationFailed);
			RadDataBoundControl.DescribeEvent(descriptor, "load", this.OnClientLoad);
			RadDataBoundControl.DescribeEvent(descriptor, "menuPopulated", this.OnClientMenuPopulated);
			RadDataBoundControl.DescribeEvent(descriptor, "menuPopulating", this.OnClientMenuPopulating);
			RadDataBoundControl.DescribeEvent(descriptor, "mouseOut", this.OnClientMouseOut);
			RadDataBoundControl.DescribeEvent(descriptor, "mouseOver", this.OnClientMouseOver);
			RadDataBoundControl.DescribeEvent(descriptor, "templateDataBound", this.OnClientTemplateDataBound);
			base.DescribeClientEvents(descriptor);
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x000B396D File Offset: 0x000B1B6D
		// Note: this type is marked as 'beforefieldinit'.
		static RadMenu()
		{
			RadMenu.TemplateNeededEvent = new object();
			RadMenu.ItemDataBoundEvent = new object();
			RadMenu.ItemClickEvent = new object();
			RadMenu.ItemCreatedEvent = new object();
		}

		// Token: 0x04000E85 RID: 3717
		private IList<ClientOperation<RadMenuItem>> _clientChanges = new List<ClientOperation<RadMenuItem>>();

		// Token: 0x04000E86 RID: 3718
		private WaiAriaSettings _ariaSettings;

		// Token: 0x04000E8B RID: 3723
		internal string _cachedClickedIndex = string.Empty;

		// Token: 0x04000E8C RID: 3724
		private readonly RadMenuItemGroupSettings _groupSettings;

		// Token: 0x04000E8D RID: 3725
		private readonly AnimationSettings _expandAnimation;

		// Token: 0x04000E8E RID: 3726
		private readonly AnimationSettings _collapseAnimation;

		// Token: 0x04000E8F RID: 3727
		private readonly NavigationControlWebServiceSettings _webServiceSettings;

		// Token: 0x020005D6 RID: 1494
		internal static class Styles
		{
			// Token: 0x04000E92 RID: 3730
			public const string RoundedCorners = "rmRoundedCorners";

			// Token: 0x04000E93 RID: 3731
			public const string Shadows = "rmShadows";

			// Token: 0x04000E94 RID: 3732
			public const string Popup = "rmPopup";

			// Token: 0x04000E95 RID: 3733
			public const string RootGroup = "rmRootGroup";

			// Token: 0x04000E96 RID: 3734
			public const string ToggleHandles = "rmToggleHandles";

			// Token: 0x04000E97 RID: 3735
			public const string RootScrollGroup = "rmRootScrollGroup";

			// Token: 0x04000E98 RID: 3736
			public const string Disabled = "rmDisabled";

			// Token: 0x04000E99 RID: 3737
			public const string Clicked = "rmClicked";

			// Token: 0x04000E9A RID: 3738
			public const string Expanded = "rmExpanded";

			// Token: 0x04000E9B RID: 3739
			public const string First = "rmFirst";

			// Token: 0x04000E9C RID: 3740
			public const string Focused = "rmFocused";

			// Token: 0x04000E9D RID: 3741
			public const string Selected = "rmSelected";

			// Token: 0x04000E9E RID: 3742
			public const string HorizontalFlow = "rmHorizontal";

			// Token: 0x04000E9F RID: 3743
			public const string Group = "rmGroup";

			// Token: 0x04000EA0 RID: 3744
			public const string Item = "rmItem";

			// Token: 0x04000EA1 RID: 3745
			public const string ParentItem = "rmParentItem";

			// Token: 0x04000EA2 RID: 3746
			public const string Last = "rmLast";

			// Token: 0x04000EA3 RID: 3747
			public const string LeftImage = "rmLeftImage";

			// Token: 0x04000EA4 RID: 3748
			public const string Level = "rmLevel";

			// Token: 0x04000EA5 RID: 3749
			public const string Link = "rmLink";

			// Token: 0x04000EA6 RID: 3750
			public const string ToggleButton = "rmToggle";

			// Token: 0x04000EA7 RID: 3751
			public const string ImageOnly = "rmImageOnly";

			// Token: 0x04000EA8 RID: 3752
			public const string RootLink = "rmRootLink";

			// Token: 0x04000EA9 RID: 3753
			public const string Separator = "rmSeparator";

			// Token: 0x04000EAA RID: 3754
			public const string ScrollWrap = "rmScrollWrap";

			// Token: 0x04000EAB RID: 3755
			public const string Slide = "rmSlide";

			// Token: 0x04000EAC RID: 3756
			public const string Templated = "rmTemplate";

			// Token: 0x04000EAD RID: 3757
			public const string Content = "rmContent";

			// Token: 0x04000EAE RID: 3758
			public const string ContentTemplate = "rmContentTemplate";

			// Token: 0x04000EAF RID: 3759
			public const string Text = "rmText";

			// Token: 0x04000EB0 RID: 3760
			public const string Icon = "rmIcon";

			// Token: 0x04000EB1 RID: 3761
			public const string VerticalFlow = "rmVertical";

			// Token: 0x04000EB2 RID: 3762
			public const string MultiColumn = "rmMultiColumn";

			// Token: 0x04000EB3 RID: 3763
			public const string GroupColumn = "rmGroupColumn";

			// Token: 0x04000EB4 RID: 3764
			public const string MultiGroup = "rmMultiGroup";

			// Token: 0x04000EB5 RID: 3765
			public const string FirstGroupColumn = "rmFirstGroupColumn";

			// Token: 0x04000EB6 RID: 3766
			public const string PopUpWrapper = "RadMenuPopup";

			// Token: 0x04000EB7 RID: 3767
			public const string RootToggleButton = "rmRootToggle";
		}
	}
}

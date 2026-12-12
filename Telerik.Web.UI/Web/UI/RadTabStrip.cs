using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.Design;
using System.Xml.Serialization;
using Telerik.Licensing;
using Telerik.Web.UI.TabStrip.Rendering;

namespace Telerik.Web.UI
{
	/// <summary>
	///
	/// </summary>
	/// <summary>A navigation control used to create tabbed interfaces.</summary>
	/// <remarks>
	/// 	<para>
	///         The <b>RadTabStrip</b> control is used to display a list of tabs in a Web Forms
	///         page and is often used in combination with a
	///         <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control for building tabbed
	///         interfaces. The <b>RadTabStrip</b> control supports the following features:
	///     </para>
	/// 	<list type="bullet">
	/// 		<item>Databinding that allows the control to be populated from various
	///         datasources</item>
	/// 		<item>Programmatic access to the <strong>RadTabStrip</strong> object model
	///         which allows to dynamic creation of tabstrips, populate h tabs, set
	///         properties.</item>
	/// 		<item>Customizable appearance through built-in or user-defined skins.</item>
	/// 	</list>
	/// 	<h3>Tabs</h3>
	/// 	<para>
	///         The <strong>RadTabStrip</strong> control is made up of tree of tabs represented
	///         by <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> objects. Tabs at the top level (level 0) are
	///         called root tabs. A tab that has a parent tab is called a child tab. All root
	///         tabs are stored in the <see cref="P:Telerik.Web.UI.RadTabStrip.Tabs">Tabs</see> collection. Child tabs are
	///         stored in a parent tab's <see cref="P:Telerik.Web.UI.RadTab.Tabs">Tabs</see> collection.
	///     </para>
	/// 	<para>
	///         Each tab has a <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> and a <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property. 
	/// 		The value of the <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is displayed in the <b>RadTabStrip</b> control, 
	/// 		while the <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is used to store any additional data about the tab, 
	/// 		such as data passed to the postback event associated with the tab. When clicked, a tab can
	///         navigate to another Web page indicated by the <see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see> property.
	///     </para>
	///     <para>
	/// 		You can find information on the Server-side API of RadTabStrip at <a href="https://docs.telerik.com/devtools/aspnet-ajax/controls/tabstrip/server-side-programming/events"></a>.
	/// 	</para>
	/// </remarks>
	/// <summary>
	/// Telerik RadTabStrip is a flexible navigation component for use in ASP.NET applications.
	/// Telerik RadMultiPage is a related control that you can use with RadTabStrip to manage
	/// the content of pages that are selected using RadTabStrip.
	/// </summary>
	// Token: 0x02000F15 RID: 3861
	[RequiredScript(typeof(ScrollingScripts))]
	[ToolboxData("<{0}:RadTabStrip runat=server></{0}:RadTabStrip>")]
	[TelerikToolboxCategory("Navigation")]
	[ToolboxBitmap(typeof(RadTabStrip), "Telerik.Web.UI.TabStrip.png")]
	[Designer("Telerik.Web.Design.RadTabStripDesigner, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4")]
	[LightweightRendering]
	[LicenseProvider(typeof(TelerikLicenseProvider))]
	[RequiredScript(typeof(jQueryPlugins))]
	[DefaultEvent("TabClick")]
	[RequiredCss("Telerik.Web.UI.Skins.Common.fonticons.css", RenderMode.Lightweight, typeof(RadTabStrip))]
	[RequiredCss("Telerik.Web.UI.Skins.Common.MaterialRipple.css", RenderMode.Lightweight, typeof(RadButton))]
	[EmbeddedSkin("TabStrip", typeof(RadTabStrip))]
	[EmbeddedSkin("TabStrip", "Default", typeof(RadTabStrip))]
	[RequiredScript(typeof(MaterialRipple))]
	[ClientScriptResource("Telerik.Web.UI.RadTabStrip", "Telerik.Web.UI.TabStrip.RadTabStripScripts.js")]
	[XmlRoot("TabStrip")]
	[DefaultProperty("Tabs")]
	public class RadTabStrip : HierarchicalControlItemContainer, IRadTabContainer, IPostBackEventHandler
	{
		/// <summary>
		///             		Gets a list of all client-side changes (adding a tab, removing a tab, changing a tab's property) which have occurred.
		/// </summary>
		/// <value>
		///             		A list of <see cref="T:Telerik.Web.UI.ClientOperation`1" /> objects which represent all client-side changes the user has performed. 
		///             		By default the ClientChanges property returns empty list. Client-changes are recorded if and only if the client-side
		///             		methods trackChanges()/commitChanges() have been invoked.
		/// </value>
		/// <remarks>
		///             		You can use the ClientChanges property to respond to client-side modifications such as
		///             		<list type="bullet">
		///             			<tab>adding a new tab</tab>
		///             			<tab>removing existing tab</tab>
		///             			<tab>clearing the children of a tab or the control itself</tab>
		///             			<tab>changing a property of the tab</tab>
		///             		</list>
		///             		The ClientChanges property is available in the first postback (ajax) request after the client-side modifications
		///             		have taken place. After this moment the property will return empty list.
		/// </remarks>
		/// <example>
		///             		The following example demonstrates how to use the ClientChanges property
		///             		<code lang="CS">
		///             		foreach (ClientOperation&lt;RadTab&gt; operation in RadTabStrip1.ClientChanges)
		///             		{
		///             			RadTab tab = operation.Item;
		///
		///             			switch (operation.Type)
		///             			{
		///             				case ClientOperationType.Insert:
		///             					//An tab has been inserted - operation.Item contains the inserted tab
		///             				break;
		///             				case ClientOperationType.Remove:
		///             					//An tab has been inserted - operation.Item contains the removed tab. 
		///                 //Keep in mind the tab has been removed from the tabstrip.
		///             				break;
		///             				case ClientOperationType.Update:
		///             					UpdateClientOperation&lt;RadTab&gt; update = operation as UpdateClientOperation&lt;RadTab&gt;
		///             					//The "UpdateOperation" provides an additional property "PropertyName". This is the property whose value was changed from the client side.
		///             				break;
		///             				case ClientOperationType.Clear:
		///             					//All children of have been removed - operation.Item contains the parent tab whose children have been removed. If operation.Item is null then the root tabs have been removed.
		///             				break;
		///             			}
		///             		}
		///             		</code>
		///             		<code lang="VB">
		///             			For Each operation As ClientOperation(Of RadTab) In RadTabStrip1.ClientChanges
		///             				Dim tab As RadTab = operation.Item
		///             				Select Case operation.Type
		///             					Case ClientOperationType.Insert
		///             						'A tab has been inserted - operation.Item contains the inserted tab
		///             					Exit Select
		///             					Case ClientOperationType.Remove
		///             						'A tab has been inserted - operation.Item contains the removed tab. 
		///             						'Keep in mind the tab has been removed from the tabstrip.
		///             					Exit Select
		///             					Case ClientOperationType.Update
		///             						Dim update As UpdateClientOperation(Of RadTab) = TryCast(operation, UpdateClientOperation(Of RadTab))
		///             						'The "UpdateOperation" provides an additional property "PropertyName". This is the property whose value was changed from the client side.
		///             					Exit Select
		///             					Case ClientOperationType.Clear
		///             						'All children of have been removed - operation.Item contains the parent tab whose children have been removed. If operation.Item is Nothing then the root tabs have been removed.
		///             					Exist Select
		///             				End Select
		///             			Next
		///             		</code>
		/// </example>
		// Token: 0x17002E42 RID: 11842
		// (get) Token: 0x0600925B RID: 37467 RVA: 0x0020F2B3 File Offset: 0x0020D4B3
		[Browsable(false)]
		public IList<ClientOperation<RadTab>> ClientChanges
		{
			get
			{
				return this._clientChanges;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the immediate children of the <b>RadTabStrip</b> control will be
		/// 	scrollable.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the child tabs will be scrollable; otherwise <c>false</c>. The default value is <c>false</c>.
		/// </value>
		// Token: 0x17002E43 RID: 11843
		// (get) Token: 0x0600925C RID: 37468 RVA: 0x0020F2BB File Offset: 0x0020D4BB
		// (set) Token: 0x0600925D RID: 37469 RVA: 0x0020F2DC File Offset: 0x0020D4DC
		[Description("Whether child tabs are scrolled.")]
		[Category("Scrolling")]
		[ClientPropertyName("_scrollChildren")]
		[DefaultValue(false)]
		[ClientControlProperty]
		public bool ScrollChildren
		{
			get
			{
				return (bool)(this.ViewState["ScrollChildren"] ?? false);
			}
			set
			{
				this.ViewState["ScrollChildren"] = value;
			}
		}

		/// <summary>The position of the scroll buttons with regards to the tab band.</summary>
		/// <remarks>
		///     This property is applicable when the
		///     <see cref="P:Telerik.Web.UI.RadTabStrip.ScrollChildren">ScrollChildren</see> property is set to
		///     <c>true</c>; otherwise it is ignored.
		/// </remarks>
		/// <value>
		///     One of the <see cref="T:Telerik.Web.UI.TabStripScrollButtonsPosition">TabStripScrollButtonsPosition</see>
		///     enumeration values. The default value is <c>Right</c>.
		/// </value>
		// Token: 0x17002E44 RID: 11844
		// (get) Token: 0x0600925E RID: 37470 RVA: 0x0020F2F4 File Offset: 0x0020D4F4
		// (set) Token: 0x0600925F RID: 37471 RVA: 0x0020F315 File Offset: 0x0020D515
		[Description("The position of the scroll buttons.")]
		[ClientControlProperty]
		[ClientPropertyName("_scrollButtonsPosition")]
		[DefaultValue(TabStripScrollButtonsPosition.Right)]
		[Category("Scrolling")]
		public TabStripScrollButtonsPosition ScrollButtonsPosition
		{
			get
			{
				return (TabStripScrollButtonsPosition)(this.ViewState["ScrollButtonsPosition"] ?? TabStripScrollButtonsPosition.Right);
			}
			set
			{
				this.ViewState["ScrollButtonsPosition"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the position of the scrollable band of tabs relative to the
		/// 	beginning of the scrolling area.
		/// </summary>
		/// <remarks>
		///     This property is applicable when the <see cref="P:Telerik.Web.UI.RadTabStrip.ScrollChildren">ScrollChildren</see> property is set to
		///     <c>true</c>; otherwise it is ignored.
		/// </remarks>
		/// <value>
		/// 	An integer specifying the initial scrolling position (measured in pixels). The default value is 0
		///     (no offset from the default scrolling position). Use negative values to move the tabs to the left.
		/// </value>
		// Token: 0x17002E45 RID: 11845
		// (get) Token: 0x06009260 RID: 37472 RVA: 0x0020F32D File Offset: 0x0020D52D
		// (set) Token: 0x06009261 RID: 37473 RVA: 0x0020F34E File Offset: 0x0020D54E
		[Category("Scrolling")]
		[Description("Gets or sets the position of the scrollable band of tabs relative to the beginning of the scrolling area.")]
		[Bindable(true)]
		[DefaultValue(0)]
		public int ScrollPosition
		{
			get
			{
				return (int)(this.ViewState["ScrollPosition"] ?? 0);
			}
			set
			{
				this.ViewState["ScrollPosition"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the tabstrip should scroll directly to
		/// 	the next tab.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the tabstrip should scroll to the next (or previous) tab; otherwise <c>false</c>. 
		/// 	The default value is <c>false</c>.
		/// </value>
		/// <remarks>
		///     By default tabs are scrolled smoothly. If you want the tabstrip to scroll directly
		///     to the next (or previous) tab set this property to <c>true</c>. This
		///     property is applicable when the <see cref="P:Telerik.Web.UI.RadTabStrip.ScrollChildren">ScrollChildren</see>
		///     property is set to <c>true</c>; otherwise it is ignored.
		/// </remarks>
		// Token: 0x17002E46 RID: 11846
		// (get) Token: 0x06009262 RID: 37474 RVA: 0x0020F366 File Offset: 0x0020D566
		// (set) Token: 0x06009263 RID: 37475 RVA: 0x0020F387 File Offset: 0x0020D587
		[ClientPropertyName("_perTabScrolling")]
		[ClientControlProperty]
		[Category("Scrolling")]
		[DefaultValue(false)]
		[Description("Whether to scroll directly to the next tab.")]
		public bool PerTabScrolling
		{
			get
			{
				return (bool)(this.ViewState["PerTabScrolling"] ?? false);
			}
			set
			{
				this.ViewState["PerTabScrolling"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the index of the selected child tab.
		/// </summary>
		/// <value>
		/// 	The zero based index of the selected tab. The default value is -1 (no child tab is selected).
		/// </value>
		/// <remarks>
		/// 	Use the <b>SelectedIndex</b> property to programmatically specify the selected
		/// 	child tab in a <b>IRadTabContainer</b> (<b>RadTabStrip</b> or <b>RadTab</b>). 
		/// 	To clear the selection set the <b>SelectedIndex</b> property to <c>-1</c>.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically select a tab by using
		///     the <b>SelectedIndex</b> property.
		///     <code lang="CS">
		/// 		void Page_Load(object sender, EventArgs e)
		/// 		{
		/// 			if (!Page.IsPostBack)
		/// 			{
		/// 				RadTab newsTab = new RadTab("News");
		/// 				RadTabStrip1.Tabs.Add(newsTab);
		///
		/// 				RadTabStrip1.SelectedIndex = 0; //This will select the "News" tab
		///
		/// 				RadTab cnnTab = new RadTab("CNN");
		/// 				newsTab.Tabs.Add(cnnTab);
		///
		/// 				RadTab nbcTab = new RadTab("NBC");
		/// 				newsTab.Tabs.Add(nbcTab);
		///
		/// 				newsTab.SelectedIndex = 1; //This will select the "NBC" child tab of the "News" tab
		/// 			}
		/// 		}
		///     </code>
		/// 	<code lang="VB">
		/// 		 Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		/// 		     If Not Page.IsPostBack Then
		/// 		         Dim newsTab As RadTab = New RadTab("News")
		/// 		         RadTabStrip1.Tabs.Add(newsTab)
		///
		/// 		         RadTabStrip1.SelectedIndex = 0 'This will select the "News" tab
		///
		/// 		         Dim cnnTab As RadTab = New RadTab("CNN")
		/// 		         newsTab.Tabs.Add(cnnTab)
		///
		/// 		         Dim nbcTab As RadTab = New RadTab("NBC")
		/// 		         newsTab.Tabs.Add(nbcTab)
		///
		/// 		         newsTab.SelectedIndex = 1 'This will select the "NBC" child tab of the "News" tab
		/// 		     End If
		/// 		 End Sub
		///     </code>
		/// </example>
		// Token: 0x17002E47 RID: 11847
		// (get) Token: 0x06009264 RID: 37476 RVA: 0x0020F39F File Offset: 0x0020D59F
		// (set) Token: 0x06009265 RID: 37477 RVA: 0x0020F3C0 File Offset: 0x0020D5C0
		[Category("Behavior")]
		[DefaultValue(-1)]
		[Description("The index of the selected child tab")]
		public int SelectedIndex
		{
			get
			{
				return (int)(this.ViewState["SelectedIndex"] ?? (-1));
			}
			set
			{
				this.ViewState["SelectedIndex"] = value;
			}
		}

		/// <summary>
		/// 	Gets the selected child tab.
		/// </summary>
		/// <value>
		/// 	Returns the child tab which is currently selected. If no tab is selected
		/// 	(the <see cref="P:Telerik.Web.UI.RadTabStrip.SelectedIndex">SelectedIndex</see> property is <c>-1</c>) the <b>SelectedTab</b> 
		/// 	property will return <c>null</c> (<c>Nothing</c> in VB.NET).
		/// </value>
		// Token: 0x17002E48 RID: 11848
		// (get) Token: 0x06009266 RID: 37478 RVA: 0x0020F3D8 File Offset: 0x0020D5D8
		[Browsable(false)]
		public RadTab SelectedTab
		{
			get
			{
				if (this.SelectedIndex == -1 || this.SelectedIndex >= this.Tabs.Count)
				{
					return null;
				}
				return this.Tabs[this.SelectedIndex];
			}
		}

		/// <summary>
		/// 	Gets a <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see> object that contains the root tabs of the current RadTabStrip control.
		/// </summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see> that contains the root tabs of the current RadTabStrip control. By default
		/// 	the collection is empty (RadTabStrip has no children).
		/// </value>
		/// <remarks>
		/// 	Use the <b>Tabs</b> property to access the child tabs of RadTabStrip. You can also use the <b>Tabs</b> property to
		/// 	manage the root tabs. You can add, remove or modify tabs from the <b>Tabs</b> collection.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically modify the properties of root tabs.
		///     <code lang="CS">
		/// 		RadTabStrip1.Tabs[0].Text = "Example";
		/// 		RadTabStrip1.Tabs[0].NavigateUrl = "http://www.example.com";
		///     </code>
		/// 	<code lang="VB">
		/// 		RadTabStrip1.Tabs(0).Text = "Example"
		/// 		RadTabStrip1.Tabs(0).NavigateUrl = "http://www.example.com"
		///     </code>
		/// </example>
		// Token: 0x17002E49 RID: 11849
		// (get) Token: 0x06009267 RID: 37479 RVA: 0x0020F409 File Offset: 0x0020D609
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Editor("Telerik.Web.Design.ControlItemCollectionEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[MergableProperty(false)]
		public RadTabCollection Tabs
		{
			get
			{
				return (RadTabCollection)base.Children;
			}
		}

		/// <summary>Gets or sets the template for displaying all tabs in the <see cref="T:Telerik.Web.UI.RadTabStrip" /> control.</summary>
		/// <value>
		/// 	<para>An object implementing the <strong>ITemplate</strong>The default value is a null reference (<strong>Nothing</strong> in
		///     Visual Basic), which indicates that this property is not set.</para>
		/// 	<para>
		///         To specify unique display for specific tabs use the
		///         <see cref="P:Telerik.Web.UI.RadTab.TabTemplate" /> property of the <see cref="T:Telerik.Web.UI.RadTab" /> class.
		///     </para>
		/// </value>
		/// <example>
		/// 	The following example demonstrates how to customize the appearance of all tabs
		/// 	<code lang="html">
		/// 		&lt;telerik:RadTabStrip runat="server" ID="RadTabStrip1"&gt;
		/// 			&lt;TabTemplate&gt;
		/// 				&lt;%# DataBinder.Eval(Container, "Text") %&gt;
		/// 				&lt;img style="margin-left: 10px" src="Images/delete.gif" alt="delete"/&gt;
		/// 			&lt;/TabTemplate&gt;
		/// 		&lt;Tabs&gt;
		/// 			&lt;telerik:RadTab Text="Products"&gt;
		/// 			&lt;/telerik:RadTab&gt;
		/// 			&lt;telerik:RadTab Text="Services"&gt;
		/// 			&lt;/telerik:RadTab&gt;
		/// 			&lt;telerik:RadTab Text="Corporate"&gt;
		/// 			&lt;/telerik:RadTab&gt;
		/// 		&lt;/Tabs&gt;
		/// 		&lt;/telerik:RadTabStrip&gt;
		/// 	</code>
		/// 	<code lang="CS">
		/// 	protected void Page_Load(object sender, System.EventArgs e)
		/// 	{
		/// 		if (!Page.IsPostBack)
		/// 		{
		/// 			//Required to evaluate the databinding expressions inside the template (&lt;%# DataBinder.Eval)%&gt;
		/// 			RadTabStrip1.DataBind();
		/// 		}
		/// 	}
		/// 	</code>
		/// 	<code lang="VB">
		/// 	Private Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
		/// 		If Not Page.IsPostBack Then
		/// 			RadTabStrip1.DataBind()
		/// 		End If
		/// 	End Sub
		/// 	</code>
		/// </example>
		// Token: 0x17002E4A RID: 11850
		// (get) Token: 0x06009268 RID: 37480 RVA: 0x0020F416 File Offset: 0x0020D616
		// (set) Token: 0x06009269 RID: 37481 RVA: 0x0020F41E File Offset: 0x0020D61E
		[TemplateContainer(typeof(RadTab))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Bindable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Browsable(false)]
		public virtual ITemplate TabTemplate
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

		/// <summary>
		/// 	Gets or sets a value indicating whether tabs should postback when clicked.
		/// </summary>
		/// <value>
		/// 	<c>True</c> if tabs should postback; otherwise <c>false</c>. The default value is <strong>false</strong>.
		/// </value>
		/// <remarks>
		/// 	RadTabStrip will postback provided one of the following conditions is met:
		/// 	<list type="bullet">
		/// 		<item>
		/// 			The <see cref="P:Telerik.Web.UI.RadTabStrip.AutoPostBack">AutoPostBack</see> property is set to <c>true</c>.
		/// 		</item>
		/// 		<item>
		/// 			The user has subscribed to the <see cref="E:Telerik.Web.UI.RadTabStrip.TabClick">TabClick</see> event.
		/// 		</item>
		/// 	</list>
		/// </remarks>
		// Token: 0x17002E4B RID: 11851
		// (get) Token: 0x0600926A RID: 37482 RVA: 0x0020F427 File Offset: 0x0020D627
		// (set) Token: 0x0600926B RID: 37483 RVA: 0x0020F448 File Offset: 0x0020D648
		[ClientControlProperty]
		[Description("Postback to the server when tabs are clicked.")]
		[Category("Behavior")]
		[ClientPropertyName("_autoPostBack")]
		[DefaultValue(false)]
		public bool AutoPostBack
		{
			get
			{
				return (bool)(this.ViewState["AutoPostBack"] ?? false);
			}
			set
			{
				this.ViewState["AutoPostBack"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether reording with dragging should be enabled.
		/// </summary>
		/// <value>
		/// 	<c>true</c> reordering is enabled; otherwise <c>false</c>. 
		/// 	The default value is <c>false</c>.
		/// </value>
		// Token: 0x17002E4C RID: 11852
		// (get) Token: 0x0600926C RID: 37484 RVA: 0x0020F460 File Offset: 0x0020D660
		// (set) Token: 0x0600926D RID: 37485 RVA: 0x0020F481 File Offset: 0x0020D681
		[ClientPropertyName("_enableDragToReorder")]
		[DefaultValue(false)]
		[Category("Behavior")]
		[Description("Whether drag-to-reorder is enabled.")]
		[ClientControlProperty]
		public bool EnableDragToReorder
		{
			get
			{
				return (bool)(this.ViewState["EnbaleDragToReorder"] ?? false);
			}
			set
			{
				this.ViewState["EnbaleDragToReorder"] = value;
			}
		}

		/// <summary>
		/// When set to true enables support for WAI-ARIA
		/// </summary>
		// Token: 0x17002E4D RID: 11853
		// (get) Token: 0x0600926E RID: 37486 RVA: 0x0020F499 File Offset: 0x0020D699
		// (set) Token: 0x0600926F RID: 37487 RVA: 0x0020F4BA File Offset: 0x0020D6BA
		[ClientPropertyName("enableAriaSupport")]
		[Description("When set to true enables support for WAI-ARIA")]
		[ClientControlProperty]
		[Category("Behavior")]
		[DefaultValue(false)]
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
		/// 	Gets a collection of <see cref="T:Telerik.Web.UI.RadTabBindingCollection" /> objects that define the relationship 
		/// 	between a data item and the tab it is binding to. 
		/// </summary>
		// Token: 0x17002E4E RID: 11854
		// (get) Token: 0x06009270 RID: 37488 RVA: 0x0020F4D2 File Offset: 0x0020D6D2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		[Category("Data")]
		[MergableProperty(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public RadTabBindingCollection DataBindings
		{
			get
			{
				return (RadTabBindingCollection)base.NavigationItemBindings;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets a value that indicates whether child tabs are cleared before
		///     data binding.</para>
		/// </summary>
		/// <remarks>
		/// 	<para>The <strong>AppendDataBoundTabs</strong> property allows you to add items to
		///     the RadTabStrp control before data binding occurs. After data binding, the items
		///     collection contains both the items from the data source and the previously added
		///     items.</para>
		/// 	<para>The value of this property is stored in view state.</para>
		/// </remarks>
		/// <value>
		/// 	<strong>True</strong> if child tabs should not be cleared before databinding;
		/// otherwise <strong>false</strong>. The default value is <strong>false</strong> (child
		/// items will be cleared before databinding).
		/// </value>
		// Token: 0x17002E4F RID: 11855
		// (get) Token: 0x06009271 RID: 37489 RVA: 0x0020F4DF File Offset: 0x0020D6DF
		// (set) Token: 0x06009272 RID: 37490 RVA: 0x0020F4E7 File Offset: 0x0020D6E7
		[DefaultValue(false)]
		[Description("Whether tabs are cleared before databinding.")]
		[Category("Data")]
		[Bindable(false)]
		public override bool AppendDataBoundItems
		{
			get
			{
				return base.AppendDataBoundItems;
			}
			set
			{
				base.AppendDataBoundItems = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the maximum number of levels to bind to the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.
		/// </summary>
		/// <value>
		/// 	The maximum number of levels to bind to the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control. The default is -1, which binds all the levels in the data source to the control.
		/// </value>
		/// <remarks>
		/// 	When binding the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control to a data source, use the MaxDataBindDepth 
		/// 	property to limit the number of levels to bind to the control. For example, setting this property to 2 binds only 
		/// 	the root tabs and their immediate children. All remaining records in the data source are ignored.
		/// </remarks>
		// Token: 0x17002E50 RID: 11856
		// (get) Token: 0x06009273 RID: 37491 RVA: 0x0020F4F0 File Offset: 0x0020D6F0
		// (set) Token: 0x06009274 RID: 37492 RVA: 0x0020F4F8 File Offset: 0x0020D6F8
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
		/// 	Gets or sets the field of the data source that provides the text content of the tabs.
		/// </summary>
		/// <value>
		/// 	A string that specifies the field of the data source that provides the text content of the tabs. 
		/// 	The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	Use the DataTextField property to specify the field of the data source (in most cases the name of the database column) 
		/// 	which provides values for the <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property of databound tabs. The DataTextField property is 
		/// 	taken into account only during data binding.
		/// </remarks>
		/// <example>
		/// 	The following example demonstrates how to use the DataTextField.
		/// 	<code lang="CS">
		/// 		DataTable data = new DataTable();
		/// 		data.Columns.Add("MyText");
		///
		/// 		data.Rows.Add(new object[] {"Tab Text 1"});
		/// 		data.Rows.Add(new object[] {"Tab Text 2"});
		///
		/// 		RadTabStrip1.DataSource = data;
		/// 		RadTabStrip1.DataTextField = "MyText";		//"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataBind();
		/// 	</code>
		/// 	<code lang="VB">
		/// 		Dim data As new DataTable();
		/// 		data.Columns.Add("MyText")
		///
		/// 		data.Rows.Add(New Object() {"Tab Text 1"})
		/// 		data.Rows.Add(New Object() {"Tab Text 2"})
		///
		/// 		RadTabStrip1.DataSource = data
		/// 		RadTabStrip1.DataTextField = "MyText"		'"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataBind()
		/// 	</code>
		/// </example>
		// Token: 0x17002E51 RID: 11857
		// (get) Token: 0x06009275 RID: 37493 RVA: 0x0020F501 File Offset: 0x0020D701
		// (set) Token: 0x06009276 RID: 37494 RVA: 0x0020F509 File Offset: 0x0020D709
		[Description("The field in the data source which provides the tab text.")]
		[Category("Data")]
		[DefaultValue("")]
		public override string DataTextField
		{
			get
			{
				return base.DataTextField;
			}
			set
			{
				base.DataTextField = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the field of the data source that provides the value of the tabs.
		/// </summary>
		/// <value>
		/// 	A string that specifies the field of the data source that provides the value of the tabs. 
		/// 	The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	Use the DataValueField property to specify the field of the data source (in most cases the name of the database column) 
		/// 	which provides the values for the <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property of databound tabs. The DataValueField property is 
		/// 	taken into account only during data binding. If the DataValueField property is not set the <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> 
		/// 	property of databound tabs will have its default value - empty string.
		/// </remarks>
		/// <example>
		/// 	The following example demonstrates how to use the DataValueField.
		/// 	<code lang="CS">
		/// 		DataTable data = new DataTable();
		/// 		data.Columns.Add("MyText");
		/// 		data.Columns.Add("MyValue");
		///
		/// 		data.Rows.Add(new object[] {"Tab Text 1", "Tab Value 1"});
		/// 		data.Rows.Add(new object[] {"Tab Text 2", "Tab Value 2"});
		///
		/// 		RadTabStrip1.DataSource = data;
		/// 		RadTabStrip1.DataTextField = "MyText";		//"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataValueField = "MyValue";	//"MyValue" column provides values for the Value property of databound tabs
		/// 		RadTabStrip1.DataBind();
		/// 	</code>
		/// 	<code lang="VB">
		/// 		Dim data As new DataTable();
		/// 		data.Columns.Add("MyText")
		/// 		data.Columns.Add("MyValue")
		///
		/// 		data.Rows.Add(New Object() {"Tab Text 1", "Tab Value 1"})
		/// 		data.Rows.Add(New Object() {"Tab Text 2", "Tab Value 2"})
		///
		/// 		RadTabStrip1.DataSource = data
		/// 		RadTabStrip1.DataTextField = "MyText"		'"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataValueField = "MyValue"		'"MyValue" column provides values for the Value property of databound tabs
		/// 		RadTabStrip1.DataBind()
		/// 	</code>
		/// </example>
		// Token: 0x17002E52 RID: 11858
		// (get) Token: 0x06009277 RID: 37495 RVA: 0x0020F512 File Offset: 0x0020D712
		// (set) Token: 0x06009278 RID: 37496 RVA: 0x0020F51A File Offset: 0x0020D71A
		[Category("Data")]
		[Description("The field in the data source which provides the tab value.")]
		[DefaultValue("")]
		public override string DataValueField
		{
			get
			{
				return base.DataValueField;
			}
			set
			{
				base.DataValueField = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the field of the data source that provides the URL to which tabs navigate.
		/// </summary>
		/// <value>
		/// 	A string that specifies the field of the data source that provides the URL to which tabs will navigate. 
		/// 	The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	Use the DataNavigateUrlField property to specify the field of the data source (in most cases the name of the database column) 
		/// 	which provides the values for the <see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see> property of databound tabs. 
		/// 	The DataNavigateUrlField property is taken into account only during data binding. If the DataNavigateUrlField property 
		/// 	is not set the <see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see> property of databound tabs will have its default value - empty string.
		/// </remarks>
		/// <example>
		/// 	The following example demonstrates how to use the DataNavigateUrlField.
		/// 	<code lang="CS">
		/// 		DataTable data = new DataTable();
		/// 		data.Columns.Add("MyText");
		/// 		data.Columns.Add("MyUrl");
		///
		/// 		data.Rows.Add(new object[] {"Tab Text 1", "http://www.example.com/page1.aspx"});
		/// 		data.Rows.Add(new object[] {"Tab Text 2", "http://www.example.com/page2.aspx"});
		///
		/// 		RadTabStrip1.DataSource = data;
		/// 		RadTabStrip1.DataTextField = "MyText";			//"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataNavigateUrlField = "MyUrl";	//"MyUrl" column provides values for the NavigateUrl property of databound tabs
		/// 		RadTabStrip1.DataBind();
		/// 	</code>
		/// 	<code lang="VB">
		/// 		Dim data As new DataTable();
		/// 		data.Columns.Add("MyText")
		/// 		data.Columns.Add("MyUrl")
		///
		/// 		data.Rows.Add(New Object() {"Tab Text 1", "http://www.example.com/page1.aspx"})
		/// 		data.Rows.Add(New Object() {"Tab Text 2", "http://www.example.com/page2.aspx"})
		///
		/// 		RadTabStrip1.DataSource = data
		/// 		RadTabStrip1.DataTextField = "MyText"		'"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataValueField = "MyUrl"		'"MyUrl" column provides values for the NavigateUrl property of databound tabs
		/// 		RadTabStrip1.DataBind()
		/// 	</code>
		/// </example>
		// Token: 0x17002E53 RID: 11859
		// (get) Token: 0x06009279 RID: 37497 RVA: 0x0020F523 File Offset: 0x0020D723
		// (set) Token: 0x0600927A RID: 37498 RVA: 0x0020F52B File Offset: 0x0020D72B
		[Description("The field in the data source which provides the NavigateUrl of tabs")]
		[Category("Data")]
		[DefaultValue("")]
		public override string DataNavigateUrlField
		{
			get
			{
				return base.DataNavigateUrlField;
			}
			set
			{
				base.DataNavigateUrlField = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the field from the data source which is the "child" column in the
		/// 	"parent-child" relationship used to databind the <b>RadTabStrip</b>
		/// 	control.
		/// </summary>
		/// <value>
		/// 	A string that specifies the field of the data source that will be the "child"
		/// 	column during databinding. The default is empty string.
		/// </value>
		/// <remarks>
		/// 	<b>RadTabStrip</b> requires both <see cref="P:Telerik.Web.UI.RadTabStrip.DataFieldID">DataFieldID</see> and
		/// 	<see cref="P:Telerik.Web.UI.RadTabStrip.DataFieldParentID">DataFieldParentID</see> properties to be set in order to be hierarchically databound.
		/// </remarks>
		/// <example>
		/// 	The following example demonstrates how to use DataFieldID and DataFieldParentID.
		/// 	<code lang="CS">
		/// 		DataTable data = new DataTable();
		/// 		data.Columns.Add("MyText");
		/// 		data.Columns.Add("MyID", typeof(int));
		/// 		data.Columns.Add("MyParentID", typeof(int));
		///
		/// 		data.Rows.Add(new object[] {"Root Tab 1", 1, null});
		/// 		data.Rows.Add(new object[] {"Child Tab 1.1", 3, 1});
		/// 		data.Rows.Add(new object[] {"Root Tab 2", 2, null});
		/// 		data.Rows.Add(new object[] {"Child Tab 2.1", 4, 2});
		///
		/// 		RadTabStrip1.DataSource = data;
		/// 		RadTabStrip1.DataTextField = "MyText";			//"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataFieldID = "MyID";				//"MyID" column provides values for the "child" column in the relation.
		/// 		RadTabStrip1.DataFieldParentID = "MyParentID";	//"MyParentID" column provides values for the "parent" column in the relation.
		/// 		RadTabStrip1.DataBind();
		/// 	</code>
		/// 	<code lang="VB">
		/// 		Dim data As New DataTable()
		/// 		data.Columns.Add("MyText")
		/// 		data.Columns.Add("MyID", GetType(Integer))
		/// 		data.Columns.Add("MyParentID", GetType(Integer))
		///
		/// 		data.Rows.Add(New Object() {"Root Tab 1", 1, Nothing})
		/// 		data.Rows.Add(New Object() {"Child Tab 1.1", 3, 1})
		/// 		data.Rows.Add(New Object() {"Root Tab 2", 2, Nothing})
		/// 		data.Rows.Add(New Object() {"Child Tab 2.1", 4, 2})
		///
		/// 		RadTabStrip1.DataSource = data
		/// 		RadTabStrip1.DataTextField = "MyText"			'"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataFieldID = "MyID"				'"MyID" column provides values for the "child" column in the relation.
		/// 		RadTabStrip1.DataFieldParentID = "MyParentID"	'"MyParentID" column provides values for the "parent" column in the relation.
		/// 		RadTabStrip1.DataBind()
		/// 	</code>
		/// </example>
		// Token: 0x17002E54 RID: 11860
		// (get) Token: 0x0600927B RID: 37499 RVA: 0x0020F534 File Offset: 0x0020D734
		// (set) Token: 0x0600927C RID: 37500 RVA: 0x0020F53C File Offset: 0x0020D73C
		[Description("The field of the data source that will be used as the child column in hierarchical databinding.")]
		[Category("Data")]
		[DefaultValue("")]
		public override string DataFieldID
		{
			get
			{
				return base.DataFieldID;
			}
			set
			{
				base.DataFieldID = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the field from the data source which is the "parent" column in the
		/// 	"parent-child" relationship used to databind the <b>RadTabStrip</b>
		/// 	control.
		/// </summary>
		/// <value>
		/// 	A string that specifies the field of the data source that will be the "parent"
		/// 	column during databinding. The default is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 		<b>RadTabStrip</b> requires both <see cref="P:Telerik.Web.UI.RadTabStrip.DataFieldID">DataFieldID</see> and
		/// 		<see cref="P:Telerik.Web.UI.RadTabStrip.DataFieldParentID">DataFieldParentID</see> properties to be set in order to be hierarchically databound.
		/// 	</para>
		/// 	<para>
		/// 		The value of the column specified by DataFieldParentID must be null (Nothing) for root tabs. This is a requirement 
		/// 		for databinding RadTabStrip.
		/// 	</para>
		/// </remarks>
		/// <example>
		/// 	The following example demonstrates how to use DataFieldID and DataFieldParentID.
		/// 	<code lang="CS">
		/// 		DataTable data = new DataTable();
		/// 		data.Columns.Add("MyText");
		/// 		data.Columns.Add("MyID", typeof(int));
		/// 		data.Columns.Add("MyParentID", typeof(int));
		///
		/// 		data.Rows.Add(new object[] {"Root Tab 1", 1, null});
		/// 		data.Rows.Add(new object[] {"Child Tab 1.1", 3, 1});
		/// 		data.Rows.Add(new object[] {"Root Tab 2", 2, null});
		/// 		data.Rows.Add(new object[] {"Child Tab 2.1", 4, 2});
		///
		/// 		RadTabStrip1.DataSource = data;
		/// 		RadTabStrip1.DataTextField = "MyText";			//"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataFieldID = "MyID";				//"MyID" column provides values for the "child" column in the relation.
		/// 		RadTabStrip1.DataFieldParentID = "MyParentID";	//"MyParentID" column provides values for the "parent" column in the relation.
		/// 		RadTabStrip1.DataBind();
		/// 	</code>
		/// 	<code lang="VB">
		/// 		Dim data As New DataTable()
		/// 		data.Columns.Add("MyText")
		/// 		data.Columns.Add("MyID", GetType(Integer))
		/// 		data.Columns.Add("MyParentID", GetType(Integer))
		///
		/// 		data.Rows.Add(New Object() {"Root Tab 1", 1, Nothing})
		/// 		data.Rows.Add(New Object() {"Child Tab 1.1", 3, 1})
		/// 		data.Rows.Add(New Object() {"Root Tab 2", 2, Nothing})
		/// 		data.Rows.Add(New Object() {"Child Tab 2.1", 4, 2})
		///
		/// 		RadTabStrip1.DataSource = data
		/// 		RadTabStrip1.DataTextField = "MyText"			'"MyText" column provides values for the Text property of databound tabs
		/// 		RadTabStrip1.DataFieldID = "MyID"				'"MyID" column provides values for the "child" column in the relation.
		/// 		RadTabStrip1.DataFieldParentID = "MyParentID"	'"MyParentID" column provides values for the "parent" column in the relation.
		/// 		RadTabStrip1.DataBind()
		/// 	</code>
		/// </example>
		// Token: 0x17002E55 RID: 11861
		// (get) Token: 0x0600927D RID: 37501 RVA: 0x0020F545 File Offset: 0x0020D745
		// (set) Token: 0x0600927E RID: 37502 RVA: 0x0020F54D File Offset: 0x0020D74D
		[Category("Data")]
		[Description("The field of the data source that will be used as the parent column in hierarchical databinding.")]
		[DefaultValue("")]
		public override string DataFieldParentID
		{
			get
			{
				return base.DataFieldParentID;
			}
			set
			{
				base.DataFieldParentID = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the formatting string used to control how text to the tabstrip
		/// 	control is displayed.
		/// </summary>
		/// <remarks>
		/// 	<para>
		/// 		Use the DataTextFormatString property to provide a custom display format for text of the tabs.
		/// 		The data format string consists of two parts, separated by a colon, in the form { A: Bxx }. 
		/// 		For example, the formatting string {0:F2} would display a fixed point number with two decimal places.
		/// 	</para>
		/// 	<para>
		/// 		The entire string must be enclosed in braces to indicate that it is a format string and not a literal string. 
		/// 		Any text outside the braces is displayed as literal text.
		/// 	</para>
		/// 	<para>
		/// 		The value before the colon (A in the general example) specifies the parameter index in a zero-based list of parameters.
		/// 		This value can only be set to 0.
		/// 	</para>
		///  </remarks>
		// Token: 0x17002E56 RID: 11862
		// (get) Token: 0x0600927F RID: 37503 RVA: 0x0020F556 File Offset: 0x0020D756
		// (set) Token: 0x06009280 RID: 37504 RVA: 0x0020F55E File Offset: 0x0020D75E
		[Category("Data")]
		[Description("The formatting applied to the text field.")]
		[DefaultValue("")]
		public override string DataTextFormatString
		{
			get
			{
				return base.DataTextFormatString;
			}
			set
			{
				base.DataTextFormatString = value;
			}
		}

		/// <summary>
		/// 	Gets the innermost selected tab in a hierarchical RadTabStrip control.
		/// </summary>
		/// <remarks>
		/// 	In hierarchical tabstrips this property returns the innermost selected
		///     tab.
		/// </remarks>
		/// <value>
		/// 	Returns the inner most selected child tab in hierarchical tabstrip scenarios. 
		/// 	Null (Nothing in VB.NET) if no tab is selected.
		/// </value>
		// Token: 0x17002E57 RID: 11863
		// (get) Token: 0x06009281 RID: 37505 RVA: 0x0020F568 File Offset: 0x0020D768
		[Browsable(false)]
		public RadTab InnermostSelectedTab
		{
			get
			{
				RadTab radTab = this.SelectedTab;
				if (radTab == null)
				{
					return null;
				}
				while (radTab.SelectedTab != null)
				{
					radTab = radTab.SelectedTab;
				}
				return radTab;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the name of the validation group to which this validation
		///     control belongs.</para>
		/// </summary>
		/// <value>
		/// The name of the validation group to which this validation control belongs. The
		/// default is an empty string (""), which indicates that this property is not set.
		/// </value>
		/// <remarks>
		///     This property works only when <see cref="P:Telerik.Web.UI.RadTabStrip.CausesValidation">CausesValidation</see>
		///     is set to true.
		/// </remarks>
		// Token: 0x17002E58 RID: 11864
		// (get) Token: 0x06009282 RID: 37506 RVA: 0x0020F591 File Offset: 0x0020D791
		// (set) Token: 0x06009283 RID: 37507 RVA: 0x0020F599 File Offset: 0x0020D799
		[ClientControlProperty]
		[ClientPropertyName("validationGroup")]
		[Category("Behavior")]
		[DefaultValue("")]
		[Description("Gets or sets the name of the validation group to which this validation control belongs.")]
		public override string ValidationGroup
		{
			get
			{
				return base.ValidationGroup;
			}
			set
			{
				base.ValidationGroup = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the URL of the page to post to from the current page when a tab
		///     from the tabstrip is clicked.
		/// </summary>
		/// <value>
		/// 	The URL of the Web page to post to from the current page when a tab from the
		/// 	tabstrip control is clicked. The default value is an empty string (""), which causes
		/// 	the page to post back to itself.
		/// </value>
		// Token: 0x17002E59 RID: 11865
		// (get) Token: 0x06009284 RID: 37508 RVA: 0x0020F5A2 File Offset: 0x0020D7A2
		// (set) Token: 0x06009285 RID: 37509 RVA: 0x0020F5AA File Offset: 0x0020D7AA
		[DefaultValue("")]
		[Editor(typeof(UrlEditor), typeof(UITypeEditor))]
		[Category("Behavior")]
		[UrlProperty("*.aspx")]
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
		///     Gets or sets the ID of the <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control that
		///     will be controlled by the current <strong>RadTabStrip</strong> control.
		/// </summary>
		/// <remarks>
		/// 	You should use different value depending on the following conditions:
		/// 	<list type="list">
		/// 		<item>
		/// 			Use the <see cref="P:System.Web.UI.Control.ID">ID</see> property of the RadMuitiPage control if the RadMultiPage control is in 
		/// 			the same INamingContainer (user control, page, content page, master page) as the current RadTabStrip control.
		/// 		</item>
		/// 		<item>
		/// 			Use the <see cref="P:System.Web.UI.Control.UniqueID">UniqueID</see> property of the RadMuitiPage control if the RadMultiPage 
		/// 			control is in a different INamingContainer (user control, page, content page, master page) than 
		/// 			the current RadTabStrip control.
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <value>
		/// 	The <strong>ID</strong> of the associated RadMultiPage. The default value is empty string.
		/// </value>
		/// <example>
		///     The following example demonstrates how to associate a <strong>RadMultiPage</strong>
		///     control with a <strong>RadTabStrip</strong> control through the
		///     <strong>MultiPageID</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>MultiPageID="RadMultiPage1"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadMultiPage <strong>id="RadMultiPage1"</strong>
		///         runat="server"&gt;<br />
		///         .....<br />
		///         &lt;/telerik:RadMultiPage&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E5A RID: 11866
		// (get) Token: 0x06009286 RID: 37510 RVA: 0x0020F5B3 File Offset: 0x0020D7B3
		// (set) Token: 0x06009287 RID: 37511 RVA: 0x0020F5D3 File Offset: 0x0020D7D3
		[DefaultValue("")]
		[Description("Gets or sets the ID of the RadMultiPage control that will be controlled by this RadTabStrip.")]
		[TypeConverter("Telerik.Web.Design.MultiPageIDTypeConverter, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4")]
		public string MultiPageID
		{
			get
			{
				return (string)(this.ViewState["MultiPageID"] ?? string.Empty);
			}
			set
			{
				this.ViewState["MultiPageID"] = value;
			}
		}

		/// <summary>
		///     Gets the associated <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control if the
		///     <see cref="P:Telerik.Web.UI.RadTabStrip.MultiPageID">MultiPageID</see> property is set.
		/// </summary>
		/// <value>
		/// 	The <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control associated with the
		/// 	current <b>RadTabStrip</b> control. Will return null (Nothing in VB.NET) if the <see cref="P:Telerik.Web.UI.RadTabStrip.MultiPageID">MultiPageID</see> 
		/// 	is not set or a corresponding <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> control cannot be found
		/// </value>
		// Token: 0x17002E5B RID: 11867
		// (get) Token: 0x06009288 RID: 37512 RVA: 0x0020F5E8 File Offset: 0x0020D7E8
		[Browsable(false)]
		public RadMultiPage MultiPage
		{
			get
			{
				if (string.IsNullOrEmpty(this.MultiPageID))
				{
					return null;
				}
				RadMultiPage radMultiPage = (RadMultiPage)this.NamingContainer.FindControl(this.MultiPageID);
				if (radMultiPage == null)
				{
					radMultiPage = (RadMultiPage)this.Page.FindControl(this.MultiPageID);
				}
				return radMultiPage;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the tabstrip should postback when the user clicks the currently selected tab.
		/// </summary>
		/// <value>
		///     <c>True</c> if the tabstrip should postback when the user clicks the currently selected tab; otherwise <c>false</c>. 
		/// 	The default value is <c>false</c>.
		/// </value>
		// Token: 0x17002E5C RID: 11868
		// (get) Token: 0x06009289 RID: 37513 RVA: 0x0020F636 File Offset: 0x0020D836
		// (set) Token: 0x0600928A RID: 37514 RVA: 0x0020F657 File Offset: 0x0020D857
		[Category("Behavior")]
		[Description("Whether the selected tab will fire the client-side events and postback on click")]
		[ClientControlProperty]
		[ClientPropertyName("clickSelectedTab")]
		[DefaultValue(false)]
		public bool ClickSelectedTab
		{
			get
			{
				return (bool)(this.ViewState["ClickSelectedTab"] ?? false);
			}
			set
			{
				this.ViewState["ClickSelectedTab"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating the orientation of child tabs within the
		/// 	<b>RadTabStrip</b> control.
		/// </summary>
		/// <value>
		///     One of the <see cref="T:Telerik.Web.UI.TabStripOrientation">TabStripOrientation</see> values.
		///     The default value is <b>HorizontalTopToBottom</b>.
		/// </value>
		// Token: 0x17002E5D RID: 11869
		// (get) Token: 0x0600928B RID: 37515 RVA: 0x0020F66F File Offset: 0x0020D86F
		// (set) Token: 0x0600928C RID: 37516 RVA: 0x0020F690 File Offset: 0x0020D890
		[ClientPropertyName("_orientation")]
		[DefaultValue(TabStripOrientation.HorizontalTop)]
		[Category("Layout")]
		[Description("Orientation of the tabs.")]
		[ClientControlProperty]
		public TabStripOrientation Orientation
		{
			get
			{
				return (TabStripOrientation)(this.ViewState["Orientation"] ?? TabStripOrientation.HorizontalTop);
			}
			set
			{
				this.ViewState["Orientation"] = value;
			}
		}

		/// <summary>Gets or sets the alignment of the tabs in the RadTabStrip control.</summary>
		/// <value>
		///     One of the <see cref="T:Telerik.Web.UI.TabStripAlign">TabStripAlign</see> enumeration values. The
		///     default value is <strong>Left</strong>.
		/// </value>
		// Token: 0x17002E5E RID: 11870
		// (get) Token: 0x0600928D RID: 37517 RVA: 0x0020F6A8 File Offset: 0x0020D8A8
		// (set) Token: 0x0600928E RID: 37518 RVA: 0x0020F6C9 File Offset: 0x0020D8C9
		[ClientControlProperty]
		[ClientPropertyName("_align")]
		[Bindable(true)]
		[Category("Layout")]
		[DefaultValue(TabStripAlign.Left)]
		[Description("Gets or sets the alignment of the RadTabStrip Tabs.")]
		public TabStripAlign Align
		{
			get
			{
				return (TabStripAlign)(this.ViewState["TabStripAlign"] ?? TabStripAlign.Left);
			}
			set
			{
				this.ViewState["TabStripAlign"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the row of the selected tab should move
		/// 	to the bottom.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if the row containing the selected tab should be moved to
		/// 	the bottom; otherwise <strong>false</strong>. The default value is
		/// <strong>false</strong>.
		/// </value>
		/// <remarks>
		/// 	Use the <strong>ReorderTabsOnSelect</strong> property to mimic the behavior of the
		/// 	Windows tabstrip control.
		/// </remarks>
		// Token: 0x17002E5F RID: 11871
		// (get) Token: 0x0600928F RID: 37519 RVA: 0x0020F6E1 File Offset: 0x0020D8E1
		// (set) Token: 0x06009290 RID: 37520 RVA: 0x0020F702 File Offset: 0x0020D902
		[ClientControlProperty]
		[Description("Whether or not to move the selected tab row to the bottom in a multirow tabstrip.")]
		[Category("Layout")]
		[DefaultValue(false)]
		[ClientPropertyName("_reorderTabsOnSelect")]
		public bool ReorderTabsOnSelect
		{
			get
			{
				return (bool)(this.ViewState["ReorderTabsOnSelect"] ?? false);
			}
			set
			{
				this.ViewState["ReorderTabsOnSelect"] = value;
			}
		}

		/// <summary>
		/// 	Shows or hides the image at the base of the first level of tabs.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if line is visible;
		/// otherwise, <b>false</b>. The default value is <b>false</b>.
		/// </value>
		// Token: 0x17002E60 RID: 11872
		// (get) Token: 0x06009291 RID: 37521 RVA: 0x0020F71A File Offset: 0x0020D91A
		// (set) Token: 0x06009292 RID: 37522 RVA: 0x0020F73B File Offset: 0x0020D93B
		[Category("Layout")]
		[Description("Whether there will be a line on the whole length of the tabstrip.")]
		[DefaultValue(false)]
		public bool ShowBaseLine
		{
			get
			{
				return (bool)(this.ViewState["ShowBaseLine"] ?? false);
			}
			set
			{
				this.ViewState["ShowBaseLine"] = value;
			}
		}

		/// <summary>
		/// 	Controls whether the subitems of the tabstrip will have different styles than the main items.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if styling should be different;
		/// otherwise, <b>false</b>. The default value is <b>false</b>.
		/// </value>
		// Token: 0x17002E61 RID: 11873
		// (get) Token: 0x06009293 RID: 37523 RVA: 0x0020F753 File Offset: 0x0020D953
		// (set) Token: 0x06009294 RID: 37524 RVA: 0x0020F774 File Offset: 0x0020D974
		[Category("Layout")]
		[DefaultValue(false)]
		[Description("Whether there will be different styles for sub-items.")]
		public bool EnableSubLevelStyles
		{
			get
			{
				return (bool)(this.ViewState["EnableSubLevelStyles"] ?? false);
			}
			set
			{
				this.ViewState["EnableSubLevelStyles"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value determining whether child tabs are unselected when a parent
		/// 	tab is unselected.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if child tabs are unselected when a parent tab is
		/// 	unselected. <strong>false</strong> if the tabs persist their state even when hidden.
		/// 	The default value is <strong>false</strong>.
		/// </value>
		// Token: 0x17002E62 RID: 11874
		// (get) Token: 0x06009295 RID: 37525 RVA: 0x0020F78C File Offset: 0x0020D98C
		// (set) Token: 0x06009296 RID: 37526 RVA: 0x0020F7AD File Offset: 0x0020D9AD
		[DefaultValue(false)]
		[Description("Whether child tabs are unselected also when their parent is unselected.")]
		[ClientPropertyName("unselectChildren")]
		[Bindable(false)]
		[Category("Behavior")]
		[ClientControlProperty]
		public bool UnSelectChildren
		{
			get
			{
				return (bool)(this.ViewState["UnSelectChildren"] ?? false);
			}
			set
			{
				this.ViewState["UnSelectChildren"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether validation is performed when a tab within
		/// the <strong>RadTabStrip</strong> control is selected.
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if validation is performed when a tab is selected;
		/// otherwise, <b>false</b>. The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// 	<para>By default, page validation is performed when a tab is selected. Page
		///     validation determines whether the input controls associated with a validation
		///     control on the page all pass the validation rules specified by the validation
		///     control. You can specify or determine whether validation is performed on both the
		///     client and the server when a tab is clicked by using the <b>CausesValidation</b>
		///     property. To prevent validation from being performed, set the
		///     <b>CausesValidation</b> property to <b>false</b>.</para>
		/// </remarks>
		// Token: 0x17002E63 RID: 11875
		// (get) Token: 0x06009297 RID: 37527 RVA: 0x0020F7C5 File Offset: 0x0020D9C5
		// (set) Token: 0x06009298 RID: 37528 RVA: 0x0020F7CD File Offset: 0x0020D9CD
		[DefaultValue(true)]
		[ClientPropertyName("causesValidation")]
		[ClientControlProperty]
		public override bool CausesValidation
		{
			get
			{
				return base.CausesValidation;
			}
			set
			{
				base.CausesValidation = value;
			}
		}

		/// <summary>
		/// Gets the object that controls the Wai-Aria settings applied on the control's element.
		/// </summary>
		// Token: 0x17002E64 RID: 11876
		// (get) Token: 0x06009299 RID: 37529 RVA: 0x0020F7D8 File Offset: 0x0020D9D8
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[MergableProperty(false)]
		[Description("Gets the object that controls the Wai-Aria settings applied on the control's element.")]
		[DefaultValue(null)]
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
		/// 	Gets or sets a value indicating the client-side event handler that is called
		///     after selecting a tab.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientTabSelected</strong> property to specify a JavaScript
		///     function that will be executed after a tab is selected - either by left-clicking it
		///     with a mouse or hitting enter after tabbing to that tab.</para>
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadTabStrip object)</item>
		/// 		<item>
		///             eventArgs with one property 
		///             <ul>
		/// 				<li>tab - the instance of the selected tab</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientTabSelected</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>ClientTabSelectedHandler</strong>(sender, eventArgs)<br />
		///         {<br />
		///         var tabStrip = sender;<br />
		///         var tab = eventArgs.get_tab();<br />
		/// 			<br />
		///         alert("You have selected the " + tab.get_text() + " tab in the " + tabStrip.get_id() +
		///         "tabstrip.");<br />
		///         }<br />
		///         &lt;/script&gt;</para>
		/// 		<para class="sourcecode">&lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>OnClientTabSelected="ClientTabSelectedHandler"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E65 RID: 11877
		// (get) Token: 0x0600929A RID: 37530 RVA: 0x0020F7FD File Offset: 0x0020D9FD
		// (set) Token: 0x0600929B RID: 37531 RVA: 0x0020F81D File Offset: 0x0020DA1D
		[Category("Client-side events")]
		[DefaultValue("")]
		[Description("The name of the javascript function called after a tab has been selected.")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("tabSelected")]
		public string OnClientTabSelected
		{
			get
			{
				return (string)(this.ViewState["OnClientTabSelected"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientTabSelected"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called
		/// before the browser context menu shows (after right-clicking an item).
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientContextMenu</strong> property to specify a JavaScript
		///     function that will be executed before the context menu shows after right clicking a
		///     tab.</para>
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadTabStrip object)</item>
		/// 		<item>
		///             eventArgs with two properties 
		///             <ul>
		/// 				<li>tab - the instance of the selected tab</li>
		/// 				<li>domEvent - the browser DOM event</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientContextMenu</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>OnContextMenuHandler</strong>(sender, eventArgs)<br />
		///         {<br />
		///         var tabStrip = sender;<br />
		///         var tab = eventArgs.get_tab();<br />
		/// 			<br />
		///         alert("You have right-clicked the " + tab.get_text() + " tab in the " + tabStrip.get_id() +
		///         "tabstrip.");<br />
		///         }<br />
		///         &lt;/script&gt;</para>
		/// 		<para class="sourcecode">&lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>OnClientContextMenu="OnContextMenuHandler"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E66 RID: 11878
		// (get) Token: 0x0600929C RID: 37532 RVA: 0x0020F830 File Offset: 0x0020DA30
		// (set) Token: 0x0600929D RID: 37533 RVA: 0x0020F850 File Offset: 0x0020DA50
		[Description("The name of the javascript function called before context menu shows.")]
		[ClientPropertyName("contextMenu")]
		[ClientControlEvent]
		[Category("Client-side events")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		public string OnClientContextMenu
		{
			get
			{
				return (string)(this.ViewState["OnClientContextMenu"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientContextMenu"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called
		/// when the user double-clicks a tab.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientDoubleClick</strong> property to specify a JavaScript
		///     function that will be executed when the user double-clicks a tab.
		/// </para>
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadTabStrip object)</item>
		/// 		<item>
		///             eventArgs with two properties 
		///             <ul>
		/// 				<li>tab - the instance of the selected tab</li>
		/// 				<li>domEvent - the browser DOM event</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientDoubleClick</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>OnDoubleClickHandler</strong>(sender, eventArgs)<br />
		///         {<br />
		///         var tabStrip = sender;<br />
		///         var tab = eventArgs.get_tab();<br />
		/// 			<br />
		///         alert("You have double-clicked the " + tab.get_text() + " tab in the " + tabStrip.get_id() +
		///         "tabstrip.");<br />
		///         }<br />
		///         &lt;/script&gt;</para>
		/// 		<para class="sourcecode">&lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>OnClientDoubleClick="OnDoubleClickHandler"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>		
		// Token: 0x17002E67 RID: 11879
		// (get) Token: 0x0600929E RID: 37534 RVA: 0x0020F863 File Offset: 0x0020DA63
		// (set) Token: 0x0600929F RID: 37535 RVA: 0x0020F883 File Offset: 0x0020DA83
		[ClientControlEvent]
		[Description("The name of the javascript function called when the user double-clicks a tab.")]
		[Category("Client-side events")]
		[ClientPropertyName("doubleClick")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		public string OnClientDoubleClick
		{
			get
			{
				return (string)(this.ViewState["OnClientDoubleClick"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientDoubleClick"] = value;
			}
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x17002E68 RID: 11880
		// (get) Token: 0x060092A0 RID: 37536 RVA: 0x0020F896 File Offset: 0x0020DA96
		// (set) Token: 0x060092A1 RID: 37537 RVA: 0x0020F8B6 File Offset: 0x0020DAB6
		[ClientPropertyName("reordering")]
		[ClientControlEvent]
		[Category("Client-side events")]
		[Description("The name of the javascript function called when the dragged tab is about to be placed at a new position.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		public string OnClientReordering
		{
			get
			{
				return (string)(this.ViewState["OnClientReordering"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientReordering"] = value;
			}
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x17002E69 RID: 11881
		// (get) Token: 0x060092A2 RID: 37538 RVA: 0x0020F8C9 File Offset: 0x0020DAC9
		// (set) Token: 0x060092A3 RID: 37539 RVA: 0x0020F8E9 File Offset: 0x0020DAE9
		[ClientPropertyName("reordered")]
		[ClientControlEvent]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Description("The name of the javascript function called when the dragged tab is placed at a new positon and the tabstrip is reordered.")]
		[Category("Client-side events")]
		[DefaultValue("")]
		public string OnClientReordered
		{
			get
			{
				return (string)(this.ViewState["OnClientReordered"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientReordered"] = value;
			}
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x17002E6A RID: 11882
		// (get) Token: 0x060092A4 RID: 37540 RVA: 0x0020F8FC File Offset: 0x0020DAFC
		// (set) Token: 0x060092A5 RID: 37541 RVA: 0x0020F91C File Offset: 0x0020DB1C
		[Category("Client-side events")]
		[Description("The name of the javascript function called when the user starts draggin a tab which could be cancelled.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("tabDragStart")]
		public string OnClientTabDragStart
		{
			get
			{
				return (string)(this.ViewState["OnClientTabDragStart"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientTabDragStart"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called just
		/// prior to selecting a tab.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientTabSelecting</strong> property to specify a
		///     JavaScript function that will be executed prior to tab selecting - either by
		///     left-clicking it with a mouse or hitting enter after tabbing to that tab. You can
		///     cancel that event (prevent tab selecting) by seting the cancel property of the event argument to <c>true</c>.
		/// 	<para>Two parameters are passed to the handler</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadTabStrip object)</item>
		/// 		<item>
		///             eventArgs with one property 
		///             <ul>
		/// 				<li>tab - the instance of the selected tab</li>
		/// 				<li>cancel - whether to cancel the event</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientTabSelecting</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>ClientTabSelectingHandler</strong>(sender, eventArgs)<br />
		///         {<br />
		///         var tabStrip = sender;<br />
		///         var tab = eventArgs.get_tab();<br />
		/// 			<br />
		///         alert("You will be selecting the " + tab.get_text() + " tab in the " + tabStrip.get_id() +
		///         " tabstrip.");<br />
		/// 			<br />
		///         if (tab.Text == "Education")<br />
		///         {<br />
		///         alert("Education cannot be selected");<br />
		/// 			<strong>eventArgs.set_cancel(true);</strong><br />
		///         }<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>OnClientTabSelecting="ClientTabSelectedHandler"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E6B RID: 11883
		// (get) Token: 0x060092A6 RID: 37542 RVA: 0x0020F92F File Offset: 0x0020DB2F
		// (set) Token: 0x060092A7 RID: 37543 RVA: 0x0020F94F File Offset: 0x0020DB4F
		[ClientPropertyName("tabSelecting")]
		[Description("The name of the javascript function called before a tab is selected.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[Category("Client-side events")]
		public string OnClientTabSelecting
		{
			get
			{
				return (string)(this.ViewState["OnClientTabSelecting"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientTabSelecting"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// the mouse hovers a tab in the <strong>RadTabStrip</strong> control.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientMouseOver</strong> property to specify a JavaScript
		///     function that is called when the user hovers a tab with the mouse.</para>
		/// 	<para>Two parameters are passed to the handler:</para>
		/// 	<list type="bullet">
		/// 		<item>sender (the client-side RadTabStrip object);</item>
		/// 		<item>
		///             eventArgs with two properties 
		///             <ul>
		/// 				<li>tab - the instance of the tab that is being hovered</li>
		/// 				<li>domEvent - the instance of the browser event.</li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the
		///     <strong>OnClientMouseOver</strong> property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>ClientMouseOverHandler</strong>(sender, eventArgs)<br />
		///         {<br />
		///         var tabStrip = sender;<br />
		///         var tab = eventArgs.get_tab();<br />
		///         var domEvent = eventArgs.get_domEvent();<br />
		/// 			<br />
		///         alert("You have just moved over the " + tab.get_text() + " tabs in the " +
		///         tabStrip.get_id() + " tabstrip");<br />
		///         alert("Mouse coordinates: " + domEvent.clientX + ":" +
		///         domEvent.clientY);<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>OnClientMouseOver="ClientMouseOverHandler"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E6C RID: 11884
		// (get) Token: 0x060092A8 RID: 37544 RVA: 0x0020F962 File Offset: 0x0020DB62
		// (set) Token: 0x060092A9 RID: 37545 RVA: 0x0020F982 File Offset: 0x0020DB82
		[Description("The name of the javascript function called after the mouse has hovered a tab.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
		[ClientPropertyName("mouseOver")]
		[Category("Client-side events")]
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

		/// <summary>
		/// Gets or sets a value indicating the client-side event handler that is called when
		/// the mouse leaves a tab in the <strong>RadTabStrip</strong> control.
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientMouseOut</strong> property to specify a JavaScript
		///     function that is executed <font color="black">whenever the user moves the mouse
		///     away from a particular tab in the RadTabStrip control.</font></para>
		/// 	<para><font color="black">Two parameters are passed to the handler:</font></para>
		/// 	<list type="bullet">
		/// 		<item><font color="black">sender (the client-side RadTabStrip
		///         object);</font></item>
		/// 		<item>
		///             eventArgs <font color="black">with two properties:</font>
		/// 			<ul>
		/// 				<li><font color="black">tab - the instance of the tab we are moving
		///                 away from;</font></li>
		/// 				<li><font color="black">domEvent - the instance of the browser
		///                 event.</font></li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>OnClientMouseOut</strong>
		///     property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>ClientMouseOutHandler</strong>(sender, eventArgs)<br />
		///         {<br />
		///         var tabStrip = sender;<br />
		///         var tab = eventArgs.Tab;<br />
		///         var domEvent = eventArgs.get_domEvent();</para>
		/// 		<para class="sourcecode">alert("You have just moved out of " + tab.get_text() + " in
		///         the " + tabStrip.get_id() + " tabstrip.");<br />
		///         alert("Mouse coordinates: " + domEvent.clientX + ":" +
		///         domEvent.clientY);<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>OnClientMouseOut="ClientMouseOutHandler"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E6D RID: 11885
		// (get) Token: 0x060092AA RID: 37546 RVA: 0x0020F995 File Offset: 0x0020DB95
		// (set) Token: 0x060092AB RID: 37547 RVA: 0x0020F9B5 File Offset: 0x0020DBB5
		[ClientControlEvent]
		[DefaultValue("")]
		[ClientPropertyName("mouseOut")]
		[Category("Client-side events")]
		[Description("The name of the javascript function called after the mouse has left a tab.")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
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
		/// Gets or sets a value indicating the client-side event handler that is called
		/// after a tab is unselected (i.e. the user has selected another tab).
		/// </summary>
		/// <value>
		/// A string specifying the name of the JavaScript function that will handle the
		/// event. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientTabUnSelected</strong> property to specify a
		///     JavaScript function that is executed <font color="black">after a tab is
		///     unselected.</font></para>
		/// 	<para><font color="black">Two parameters are passed to the handler:</font></para>
		/// 	<list type="bullet">
		/// 		<item><font color="black">sender (the client-side RadTabStrip
		///         object);</font></item>
		/// 		<item>
		///             eventArgs <font color="black">with one property:</font>
		/// 			<ul>
		/// 				<li><font color="black">tab - the instance of the tab which is
		///                 unselected;</font></li>
		/// 			</ul>
		/// 		</item>
		/// 	</list>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>OnClientMouseOut</strong>
		///     property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>ClientTabUnSelectedHandler</strong>(sender, eventArgs)<br />
		///         {<br />
		///         var tabStrip = sender;<br />
		///         var tab = eventArgs.get_tab();<br />
		/// 			<br />
		///         alert("You have unselected the " + tab.get_text() + " tab in the " + tabStrip.get_id() +
		///         "tabstrip.");<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>OnClientTabUnSelected="ClientTabUnSelectedHandler"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E6E RID: 11886
		// (get) Token: 0x060092AC RID: 37548 RVA: 0x0020F9C8 File Offset: 0x0020DBC8
		// (set) Token: 0x060092AD RID: 37549 RVA: 0x0020F9E8 File Offset: 0x0020DBE8
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Category("Client-side events")]
		[Description("The name of the javascript function called when a tab is unselected.")]
		[ClientPropertyName("tabUnSelected")]
		[DefaultValue("")]
		[ClientControlEvent]
		public string OnClientTabUnSelected
		{
			get
			{
				return (string)(this.ViewState["OnClientTabUnSelected"] ?? string.Empty);
			}
			set
			{
				this.ViewState["OnClientTabUnSelected"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the javascript function called when the control is fully
		/// initialized on the client side.
		/// </summary>
		/// <value>
		/// A string specifying the name of the javascript function called when the control
		/// is fully initialized on the client side. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>OnClientLoad</strong> property to specify a JavaScript
		///     function that is executed after the control is initialized on the client side.
		///     <font color="black">A single parameter is passed to the handler, which is the
		///     client-side RadTabStrip object.</font></para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>OnClientLoad</strong>
		///     property. 
		///     <para>
		/// 		<para class="sourcecode">&lt;script language="javascript"&gt;<br />
		///         function <strong>ClientTabstripLoad</strong>(tabstrip, eventArgs)<br />
		///         {<br />
		///         alert(tabstrip.get_id() + " is loaded.");<br />
		///         }<br />
		///         &lt;/script&gt;<br />
		/// 			<br />
		///         &lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"
		///         <strong>OnClientLoad="ClientTabstripLoad"</strong>&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="Personal Details"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Education"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;telerik:RadTab Text="Computing Skills"&gt;&lt;/telerik:RadTab&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17002E6F RID: 11887
		// (get) Token: 0x060092AE RID: 37550 RVA: 0x0020F9FB File Offset: 0x0020DBFB
		// (set) Token: 0x060092AF RID: 37551 RVA: 0x0020FA1B File Offset: 0x0020DC1B
		[Category("Client-side events")]
		[Description("The name of the javascript function called when the control is fully initialized on the client side.")]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.Common.ClientSideEventUIEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientControlEvent]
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

		/// <summary>Occurs when a tab is created.</summary>
		/// <remarks>
		/// 	The TabCreated event is raised when an tab in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control is created, 
		/// 	both during round-trips and at the time data is bound to the control. The TabCreated event is not raised for tabs
		/// 	which are defined inline in the page or user control.
		/// 	<para>The TabCreated event is commonly used to initialize tab properties.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>TabCreated</strong> event
		///     to set the <strong>ToolTip</strong> property of each tab. 
		///     <code lang="CS">
		/// 		 protected void RadTabStrip1_TabCreated(object sender, Telerik.Web.UI.RadTabStripEventArgs e)
		/// 		 {
		/// 		     e.Tab.ToolTip = e.Tab.Text;
		/// 		 }
		///     </code>
		/// 	<code lang="VB">
		/// 		 Sub RadTabStrip1_TabCreated(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadTabStripEventArgs) Handles RadTabStrip1.TabCreated
		/// 		     e.Tab.ToolTip = e.Tab.Text
		/// 		 End Sub
		///     </code>
		/// </example>		
		// Token: 0x14000160 RID: 352
		// (add) Token: 0x060092B0 RID: 37552 RVA: 0x0020FA2E File Offset: 0x0020DC2E
		// (remove) Token: 0x060092B1 RID: 37553 RVA: 0x0020FA41 File Offset: 0x0020DC41
		public event RadTabStripEventHandler TabCreated
		{
			add
			{
				base.Events.AddHandler(RadTabStrip.TabCreatedEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadTabStrip.TabCreatedEvent, value);
			}
		}

		// Token: 0x060092B2 RID: 37554 RVA: 0x0020FA54 File Offset: 0x0020DC54
		protected virtual void OnTabCreated(RadTabStripEventArgs e)
		{
			this.RaiseEvent(RadTabStrip.TabCreatedEvent, e);
		}

		/// <summary>Occurs before template is being applied to the tab.</summary>
		/// <remarks>
		/// 	The TemplateNeeded event is raised before a template is been applied on the tab, 
		/// 	both during round-trips (postbacks) and at the time data is bound to the control. The TemplateNeeded event is not raised for tabs
		/// 	which are defined inline in the page or user control.
		/// 	<para>The TemplateNeeded event is commonly used for dynamic templating.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>TemplateNeeded</strong> event
		///     to apply templates with respect to the <strong>Value</strong> property the tabs. 
		///     <code lang="CS">
		/// 		 protected void RadTabStrip_TemplateNeeded(object sender, Telerik.Web.UI.RadTabStripArgs e)
		/// 		 {
		/// 		    string value = e.Tab.Value;
		///             if (value != null)
		///             {
		///                // if the value is an even number
		///                if ((Int32.Parse(value) % 2) == 0)
		///                {
		///                   var textBoxTemplate = new TextBoxTemplate();
		///                   e.Tab.TabTemplate = textBoxTemplate;
		///                }
		///             }
		/// 		 }
		///     </code>
		/// 	<code lang="VB">
		/// 		 Sub RadTabStrip1_Template(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadTabStripEventArgs) Handles RadTabStrip1.TemplateNeeded
		///              Dim value As String = e.Tab.Value
		///              If value IsNot Nothing Then
		///                  ' if the value is an even number
		///                  If ((Int32.Parse(value) Mod 2) = 0) Then
		///                      Dim textBoxTemplate As TextBoxTemplate = New TextBoxTemplate()
		///                      e.Tab.TabTemplate = textBoxTemplate
		///                  End If
		///              End If
		/// 		 End Sub
		///     </code>
		/// </example>
		// Token: 0x14000161 RID: 353
		// (add) Token: 0x060092B3 RID: 37555 RVA: 0x0020FA62 File Offset: 0x0020DC62
		// (remove) Token: 0x060092B4 RID: 37556 RVA: 0x0020FA75 File Offset: 0x0020DC75
		public event RadTabStripEventHandler TemplateNeeded
		{
			add
			{
				base.Events.AddHandler(RadTabStrip.TemplateNeededEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadTabStrip.TemplateNeededEvent, value);
			}
		}

		// Token: 0x060092B5 RID: 37557 RVA: 0x0020FA88 File Offset: 0x0020DC88
		protected virtual void OnTemplateNeeded(RadTabStripEventArgs e)
		{
			this.RaiseEvent(RadTabStrip.TemplateNeededEvent, e);
		}

		/// <summary>Occurs when a tab is data bound.</summary>
		/// <remarks>
		/// 	<para>
		///         The <strong>TabDataBound</strong> event is raised for each tab upon
		///         databinding. You can retrieve the tab being bound using the event arguments.
		///         The <strong>DataItem</strong> associated with the tab can be retrieved using
		///         the <see cref="P:Telerik.Web.UI.RadTab.DataItem">DataItem</see> property.
		///     </para>
		/// 	<para>The <strong>TabDataBound</strong> event is often used in scenarios when you
		///     want to perform additional mapping of fields from the DataItem to their respective
		///     properties in the Tab class.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to map fields from the data item to
		///     <see cref="T:Telerik.Web.UI.RadTab">tab</see> properties using the <strong>TabDataBound</strong> event.
		/// 	<code lang="CS">
		/// 		protected void RadTabStrip1_TabDataBound(object sender, Telerik.Web.UI.RadTabStripEventArgs e)
		/// 		{
		/// 			e.Tab.ImageUrl = "image" + (string)DataBinder.Eval(e.Tab.DataItem, "ID") + ".gif";
		/// 			e.Tab.NavigateUrl = (string)DataBinder.Eval(e.Tab.DataItem, "URL");
		/// 		}
		///     </code>
		/// 	<code lang="VB">
		/// 		Sub RadTabStrip1_TabDataBound(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadTabStripEventArgs) Handles RadTabStrip1.TabDataBound
		/// 			e.Tab.ImageUrl = "image" &amp; DataBinder.Eval(e.Tab.DataItem, "ID") &amp; ".gif"
		/// 			e.Tab.NavigateUrl = CStr(DataBinder.Eval(e.Tab.DataItem, "URL"))
		/// 		End Sub
		///     </code>
		/// </example>
		// Token: 0x14000162 RID: 354
		// (add) Token: 0x060092B6 RID: 37558 RVA: 0x0020FA96 File Offset: 0x0020DC96
		// (remove) Token: 0x060092B7 RID: 37559 RVA: 0x0020FAA9 File Offset: 0x0020DCA9
		public event RadTabStripEventHandler TabDataBound
		{
			add
			{
				base.Events.AddHandler(RadTabStrip.TabDataBoundEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadTabStrip.TabDataBoundEvent, value);
			}
		}

		// Token: 0x060092B8 RID: 37560 RVA: 0x0020FABC File Offset: 0x0020DCBC
		protected virtual void OnTabDataBound(RadTabStripEventArgs e)
		{
			this.RaiseEvent(RadTabStrip.TabDataBoundEvent, e);
		}

		/// <summary>
		///     Occurs on the server when a tab in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see>
		///     control is clicked.
		/// </summary>
		/// <example>
		/// 	The following example demonstrates how to use the <b>TabClick</b> event to determine the clicked tab.
		/// 	<code lang="CS">
		/// 		protected void RadTabStrip1_TabClick(object sender, Telerik.Web.UI.RadTabStripEventArgs e)
		/// 		{
		/// 			Response.Write("Clicked tab is " + e.Tab.Text);
		/// 		}
		/// 	</code>
		/// 	<code lang="VB">
		/// 		Sub RadTabStrip1_TabClick(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadTabStripEventArgs) Handles RadTabStrip1.TabClick
		/// 			Response.Write("Clicked tab is " &amp; e.Tab.Text)
		/// 		End Sub		
		/// 	</code>
		/// </example>
		// Token: 0x14000163 RID: 355
		// (add) Token: 0x060092B9 RID: 37561 RVA: 0x0020FACA File Offset: 0x0020DCCA
		// (remove) Token: 0x060092BA RID: 37562 RVA: 0x0020FADD File Offset: 0x0020DCDD
		public event RadTabStripEventHandler TabClick
		{
			add
			{
				base.Events.AddHandler(RadTabStrip.TabClickEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadTabStrip.TabClickEvent, value);
			}
		}

		// Token: 0x060092BB RID: 37563 RVA: 0x0020FAF0 File Offset: 0x0020DCF0
		protected virtual void OnTabClick(RadTabStripEventArgs e)
		{
			this.RaiseEvent(RadTabStrip.TabClickEvent, e);
		}

		/// <summary>
		///     Occurs on the server when a tab in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see>
		///     control is reordered.
		/// </summary>        
		// Token: 0x14000164 RID: 356
		// (add) Token: 0x060092BC RID: 37564 RVA: 0x0020FAFE File Offset: 0x0020DCFE
		// (remove) Token: 0x060092BD RID: 37565 RVA: 0x0020FB11 File Offset: 0x0020DD11
		public event RadTabStripReorderedEventHandler Reordered
		{
			add
			{
				base.Events.AddHandler(RadTabStrip.ReorderedEvent, value);
			}
			remove
			{
				base.Events.RemoveHandler(RadTabStrip.ReorderedEvent, value);
			}
		}

		// Token: 0x060092BE RID: 37566 RVA: 0x0020FB24 File Offset: 0x0020DD24
		protected virtual void OnReordered(RadTabStripReorderedEventArgs e)
		{
			this.RaiseEvent(RadTabStrip.ReorderedEvent, e);
		}

		/// <summary>
		/// Populates the <strong>RadTabStrip</strong> control from external XML file.
		/// </summary>
		/// <remarks>
		/// The newly added items will be appended after any existing ones.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to populate <strong>RadTabStrip</strong> control
		///     from XML file. 
		///     <code lang="CS">
		/// private void Page_Load(object sender, EventArgs e)
		/// {
		///     if (!Page.IsPostBack)
		///     {
		///         RadTabStrip1.LoadContentFile("~/Data.xml");
		///     }
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Private Sub Page_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		///     If Not Page.IsPostBack Then
		///         RadTabStrip1.LoadContentFile("~/Data.xml")
		///     End If
		/// End Sub
		///     </code>
		/// </example>
		/// <param name="xmlFileName">The name of the XML file.</param>
		// Token: 0x060092BF RID: 37567 RVA: 0x0020FB32 File Offset: 0x0020DD32
		public override void LoadContentFile(string xmlFileName)
		{
			base.LoadContentFile(xmlFileName);
		}

		/// <summary>
		/// 	Gets a linear list of all tabs in the <b>RadTabStrip</b> control.
		/// </summary>
		/// <returns>
		/// 	An <strong>IList</strong> object containing 
		/// 	all tabs in the current RadTabStrip control.
		/// </returns>		
		// Token: 0x060092C0 RID: 37568 RVA: 0x0020FB3B File Offset: 0x0020DD3B
		public IList<RadTab> GetAllTabs()
		{
			return base.GetAllChildren<RadTab>();
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see>
		///     property is equal to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see> property is equal to the specifed 
		/// 	value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="url">
		/// 	The URL to search for.
		/// </param>
		// Token: 0x060092C1 RID: 37569 RVA: 0x0020FB43 File Offset: 0x0020DD43
		public RadTab FindTabByUrl(string url)
		{
			return base.FindChildByUrl<RadTab>(url);
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is equal to the specifed 
		/// 	value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">
		/// 	The value to search for.
		/// </param>
		// Token: 0x060092C2 RID: 37570 RVA: 0x0020FB4C File Offset: 0x0020DD4C
		public RadTab FindTabByValue(string value)
		{
			return this.FindChildByValue<RadTab>(value);
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is equal
		///     to the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is equal to the specifed 
		/// 	value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="value">
		/// 	The value to search for.
		/// </param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x060092C3 RID: 37571 RVA: 0x0020FB55 File Offset: 0x0020DD55
		public RadTab FindTabByValue(string value, bool ignoreCase)
		{
			return this.FindChildByValue<RadTab>(value, ignoreCase);
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is equal
		///     to the specified value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="text">The value to search for.</param>
		// Token: 0x060092C4 RID: 37572 RVA: 0x0020FB5F File Offset: 0x0020DD5F
		public RadTab FindTabByText(string text)
		{
			return base.FindChildByText<RadTab>(text);
		}

		/// <summary>
		///     Searches the <strong>RadTabStrip</strong> control for the first
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is equal to
		///     the specified value.
		/// </summary>
		/// <returns>
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> whose <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is equal
		///     to the specified value. If a tab is not found, null (Nothing in Visual Basic) is returned.
		/// </returns>
		/// <param name="text">The value to search for.</param>
		/// <param name="ignoreCase">A Boolean indicating a case-sensitive or insensitive comparison (true indicates a case-insensitive comparison).</param>
		// Token: 0x060092C5 RID: 37573 RVA: 0x0020FB68 File Offset: 0x0020DD68
		public RadTab FindTabByText(string text, bool ignoreCase)
		{
			return base.FindChildByText<RadTab>(text, ignoreCase);
		}

		/// <summary>
		/// Returns  the first <strong>RadTab</strong> 
		/// that matches the conditions defined by the specified predicate.
		/// The predicate should returns a boolean value.
		/// </summary>
		/// <example>
		/// The following example demonstrates how to use the <strong>FindTab</strong> method.
		/// <code lang="CS">	
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     RadTabStrip1.FindTab(ItemWithEqualsTextAndValue);
		/// }
		/// private static bool ItemWithEqualsTextAndValue(RadTab tab)
		/// {
		///     if (tab.Text == tab.Value)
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
		///     RadTabStrip1.FindTab(ItemWithEqualsTextAndValue)
		/// End Sub
		/// Private Shared Function ItemWithEqualsTextAndValue(ByVal tab As RadTab) As Boolean
		///     If tab.Text = tab.Value Then
		///         Return True
		///     Else
		///         Return False
		///     End If
		/// End Function
		/// </code>
		/// </example>
		/// <param name="match">The Predicate &lt;&gt; that defines the conditions of the element to search for.</param>
		// Token: 0x060092C6 RID: 37574 RVA: 0x0020FB72 File Offset: 0x0020DD72
		public RadTab FindTab(Predicate<RadTab> match)
		{
			return base.FindChild<RadTab>(match);
		}

		// Token: 0x17002E70 RID: 11888
		// (get) Token: 0x060092C7 RID: 37575 RVA: 0x0020FB7B File Offset: 0x0020DD7B
		private bool ShouldReorder
		{
			get
			{
				return this.ReorderTabsOnSelect && this.SelectedTab != null && this.SelectedTab.VisibleIndex > -1;
			}
		}

		// Token: 0x17002E71 RID: 11889
		// (get) Token: 0x060092C8 RID: 37576 RVA: 0x0020FB9D File Offset: 0x0020DD9D
		private bool PostBackOnClick
		{
			get
			{
				return base.Events[RadTabStrip.TabClickEvent] != null;
			}
		}

		// Token: 0x17002E72 RID: 11890
		// (get) Token: 0x060092C9 RID: 37577 RVA: 0x0020FBB5 File Offset: 0x0020DDB5
		private bool PostBackOnReorder
		{
			get
			{
				return this.EnableDragToReorder && base.Events[RadTabStrip.ReorderedEvent] != null;
			}
		}

		// Token: 0x17002E73 RID: 11891
		// (get) Token: 0x060092CA RID: 37578 RVA: 0x0020FBD7 File Offset: 0x0020DDD7
		protected internal override bool SupportsRenderingMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060092CB RID: 37579 RVA: 0x0020FBDA File Offset: 0x0020DDDA
		protected override NavigationItemBindingCollection CreateDataBindings()
		{
			return new RadTabBindingCollection();
		}

		// Token: 0x060092CC RID: 37580 RVA: 0x0020FBE1 File Offset: 0x0020DDE1
		protected internal override ControlItem CreateItem()
		{
			return new RadTab();
		}

		// Token: 0x060092CD RID: 37581 RVA: 0x0020FBE8 File Offset: 0x0020DDE8
		protected internal override void RaiseItemDataBound(ControlItem item)
		{
			this.OnTabDataBound(new RadTabStripEventArgs((RadTab)item));
		}

		// Token: 0x060092CE RID: 37582 RVA: 0x0020FBFB File Offset: 0x0020DDFB
		protected override void RaiseItemCreated(ControlItem item)
		{
			this.OnTabCreated(new RadTabStripEventArgs((RadTab)item));
		}

		// Token: 0x060092CF RID: 37583 RVA: 0x0020FC0E File Offset: 0x0020DE0E
		protected override void RaiseTemplateNeeded(ControlItem item)
		{
			this.OnTemplateNeeded(new RadTabStripEventArgs((RadTab)item));
		}

		// Token: 0x060092D0 RID: 37584 RVA: 0x0020FC21 File Offset: 0x0020DE21
		protected override ControlItemCollection CreateChildItemCollection()
		{
			return new RadTabCollection(this);
		}

		// Token: 0x17002E74 RID: 11892
		// (get) Token: 0x060092D1 RID: 37585 RVA: 0x0020FC29 File Offset: 0x0020DE29
		IRadTabContainer IRadTabContainer.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060092D2 RID: 37586 RVA: 0x0020FC2C File Offset: 0x0020DE2C
		protected internal override IRenderer CreateControlRenderer()
		{
			return RendererFactory.CreateTabStripRenderer(this);
		}

		// Token: 0x17002E75 RID: 11893
		// (get) Token: 0x060092D3 RID: 37587 RVA: 0x0020FC34 File Offset: 0x0020DE34
		protected override string CssClassFormatString
		{
			get
			{
				return this.Renderer.CssClassFormatString;
			}
		}

		// Token: 0x060092D4 RID: 37588 RVA: 0x0020FC41 File Offset: 0x0020DE41
		protected override void RenderContents(HtmlTextWriter writer)
		{
			this.Renderer.RenderContents(writer);
		}

		// Token: 0x060092D5 RID: 37589 RVA: 0x0020FC4F File Offset: 0x0020DE4F
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			this.Renderer.AddAttributesToRender(writer);
		}

		// Token: 0x060092D6 RID: 37590 RVA: 0x0020FC5D File Offset: 0x0020DE5D
		internal void CallBaseAddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
		}

		// Token: 0x060092D7 RID: 37591 RVA: 0x0020FC68 File Offset: 0x0020DE68
		internal IList<IList<IList<RadTab>>> GroupTabsByLevel()
		{
			IList<IList<IList<RadTab>>> list = new List<IList<IList<RadTab>>>();
			IList<IList<RadTab>> list2 = new List<IList<RadTab>>();
			IList<RadTab> list3 = this.Tabs.VisibleChildren<RadTab>();
			if (list3.Count > 0)
			{
				list2.Add(list3);
				list.Add(list2);
			}
			while (list2.Count > 0)
			{
				IList<IList<RadTab>> list4 = RadTabStrip.BuildNextTabLevel(list2);
				if (list4.Count > 0)
				{
					list.Add(list4);
				}
				list2 = list4;
			}
			return list;
		}

		// Token: 0x060092D8 RID: 37592 RVA: 0x0020FCCC File Offset: 0x0020DECC
		internal static IList<IList<RadTab>> BuildNextTabLevel(IEnumerable<IList<RadTab>> currentLevel)
		{
			IList<IList<RadTab>> list = new List<IList<RadTab>>();
			foreach (IList<RadTab> list2 in currentLevel)
			{
				foreach (RadTab radTab in list2)
				{
					IList<RadTab> list3 = radTab.Tabs.VisibleChildren<RadTab>();
					if (list3.Count > 0)
					{
						list.Add(list3);
					}
				}
			}
			return list;
		}

		// Token: 0x060092D9 RID: 37593 RVA: 0x0020FD6C File Offset: 0x0020DF6C
		internal static bool ChildrenShouldBeHidden(RadTab tab)
		{
			RadTab radTab = tab;
			while (radTab != null && radTab.Selected)
			{
				radTab = radTab.Owner as RadTab;
			}
			return radTab != null;
		}

		// Token: 0x060092DA RID: 37594 RVA: 0x0020FD9C File Offset: 0x0020DF9C
		private void RaiseEvent(object eventKey, RadTabStripEventArgs e)
		{
			RadTabStripEventHandler radTabStripEventHandler = base.Events[eventKey] as RadTabStripEventHandler;
			if (radTabStripEventHandler != null)
			{
				radTabStripEventHandler(this, e);
			}
		}

		// Token: 0x060092DB RID: 37595 RVA: 0x0020FDC8 File Offset: 0x0020DFC8
		private void RaiseEvent(object eventKey, RadTabStripReorderedEventArgs e)
		{
			RadTabStripReorderedEventHandler radTabStripReorderedEventHandler = base.Events[eventKey] as RadTabStripReorderedEventHandler;
			if (radTabStripReorderedEventHandler != null)
			{
				radTabStripReorderedEventHandler(this, e);
			}
		}

		// Token: 0x060092DC RID: 37596 RVA: 0x0020FDF4 File Offset: 0x0020DFF4
		protected override void DescribeComponent(IScriptDescriptor descriptor)
		{
			base.DescribeComponent(descriptor);
			IList<JavaScriptConverter> list = new JavaScriptConverter[]
			{
				new TabJavaScriptConverter(),
				new AttributeCollectionConverter()
			};
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(list);
			IList<RadTab> list2 = this.Tabs.VisibleChildren<RadTab>();
			if (list2.Count > 0)
			{
				descriptor.AddScriptProperty("tabData", javaScriptSerializer.Serialize(list2));
			}
			if (base.Attributes.Count > 0)
			{
				descriptor.AddScriptProperty("attributes", javaScriptSerializer.Serialize(base.Attributes));
			}
			if (this.AutoPostBack || this.PostBackOnClick || this.PostBackOnReorder)
			{
				descriptor.AddProperty("_postBackReference", this.GetPostbackEventReference());
			}
			if (this.PostBackOnClick)
			{
				descriptor.AddProperty("_postBackOnClick", true);
			}
			if (this.PostBackOnReorder)
			{
				descriptor.AddProperty("_postBackOnReorder", true);
			}
			descriptor.AddProperty("_skin", base.RuntimeSkin);
			if (this.MultiPage != null)
			{
				descriptor.AddProperty("multiPageID", this.MultiPage.ClientID);
			}
			if (this.ShouldReorder)
			{
				descriptor.AddProperty("_shouldReorder", true);
			}
			if (this.ScrollChildren && this.ResolvedRenderMode == RenderMode.Lightweight)
			{
				descriptor.AddProperty("_scrollPosition", this.ScrollPosition);
			}
			base.DescribeRenderingMode(descriptor);
			this.AriaSettings.Describe(descriptor);
			this.SerializeSelectedIndexes(descriptor, javaScriptSerializer);
		}

		// Token: 0x060092DD RID: 37597 RVA: 0x0020FF60 File Offset: 0x0020E160
		private void SerializeSelectedIndexes(IScriptDescriptor descriptor, JavaScriptSerializer serializer)
		{
			if (this.SelectedTab != null)
			{
				descriptor.AddProperty("_selectedIndex", this.Tabs.VisibleItems.IndexOf(this.SelectedTab));
			}
			IList<string> list = new List<string>();
			foreach (RadTab radTab in this.GetAllTabs())
			{
				if (radTab.Selected && radTab.Visible)
				{
					list.Add(radTab.HierarchicalIndex);
				}
			}
			if (list.Count > 0)
			{
				descriptor.AddScriptProperty("selectedIndexes", serializer.Serialize(list));
			}
		}

		// Token: 0x060092DE RID: 37598 RVA: 0x00210014 File Offset: 0x0020E214
		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			this._lastSelectedTab = this.InnermostSelectedTab;
			if (string.IsNullOrEmpty(postCollection[base.ClientStateFieldID]))
			{
				return false;
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			try
			{
				this.LoadClientState(javaScriptSerializer.Deserialize<TabStripClientState>(postCollection[base.ClientStateFieldID]));
			}
			catch (InvalidOperationException)
			{
			}
			catch (ArgumentException)
			{
			}
			return false;
		}

		// Token: 0x060092DF RID: 37599 RVA: 0x00210088 File Offset: 0x0020E288
		internal void LoadClientState(TabStripClientState state)
		{
			if (state.LogEntries != null)
			{
				this.LoadLogEntries(state);
			}
			if (state.SelectedIndexes != null)
			{
				this.LoadSelectedState(state);
			}
			if (state.ScrollState != null)
			{
				this.LoadScrollState(state);
			}
		}

		// Token: 0x060092E0 RID: 37600 RVA: 0x002100B8 File Offset: 0x0020E2B8
		private void LoadScrollState(TabStripClientState state)
		{
			foreach (KeyValuePair<string, int> keyValuePair in state.ScrollState)
			{
				if (keyValuePair.Key == "-1")
				{
					this.ScrollPosition = keyValuePair.Value;
				}
				else
				{
					RadTab radTab = (RadTab)this.FindItemByHierarchicalIndex(keyValuePair.Key);
					if (radTab != null)
					{
						radTab.ScrollPosition = keyValuePair.Value;
					}
				}
			}
		}

		// Token: 0x060092E1 RID: 37601 RVA: 0x00210144 File Offset: 0x0020E344
		private void LoadLogEntries(TabStripClientState state)
		{
			ClientStateLogPlayer<RadTab> clientStateLogPlayer = new ClientStateLogPlayer<RadTab>(this);
			this._clientChanges = clientStateLogPlayer.Play(state.LogEntries);
		}

		// Token: 0x060092E2 RID: 37602 RVA: 0x0021016C File Offset: 0x0020E36C
		internal void LoadSelectedState(TabStripClientState clientState)
		{
			if (!this.Visible)
			{
				return;
			}
			foreach (RadTab radTab in this.GetAllTabs())
			{
				radTab.Selected = false;
			}
			foreach (string text in clientState.SelectedIndexes)
			{
				RadTab radTab2 = (RadTab)this.FindItemByHierarchicalIndex(text);
				if (radTab2 != null)
				{
					radTab2.Selected = true;
				}
			}
		}

		// Token: 0x060092E3 RID: 37603 RVA: 0x002101FC File Offset: 0x0020E3FC
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x060092E4 RID: 37604 RVA: 0x00210208 File Offset: 0x0020E408
		protected internal virtual void RaisePostBackEvent(string eventArgument)
		{
			TabStripPostBackCommand tabStripPostBackCommand = null;
			try
			{
				tabStripPostBackCommand = new JavaScriptSerializer().Deserialize<TabStripPostBackCommand>(eventArgument);
			}
			catch (InvalidOperationException)
			{
			}
			catch (ArgumentException)
			{
			}
			if (tabStripPostBackCommand == null)
			{
				return;
			}
			RadTab radTab = (RadTab)this.FindItemByHierarchicalIndex(tabStripPostBackCommand.Index);
			if (radTab != null)
			{
				switch (tabStripPostBackCommand.Type)
				{
				case TabStripCommand.TabClick:
					this.PerformValidation(radTab);
					this.OnTabClick(new RadTabStripEventArgs(radTab));
					return;
				case TabStripCommand.Reorder:
					this.OnReordered(new RadTabStripReorderedEventArgs(radTab, tabStripPostBackCommand.Offset));
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060092E5 RID: 37605 RVA: 0x0021029C File Offset: 0x0020E49C
		private void PerformValidation(RadTab tab)
		{
			if (!this.CausesValidation)
			{
				return;
			}
			if (this.MultiPage == null)
			{
				this.Page.Validate(this.ValidationGroup);
				if (!this.Page.IsValid && this._lastSelectedTab != null)
				{
					this._lastSelectedTab.SelectParents();
				}
				return;
			}
			int num = this.MultiPage.SelectedIndex;
			int num2 = this.MultiPage.SelectedIndex;
			if (this.UnSelectChildren && tab.PageView != null)
			{
				num = tab.PageView.Index;
			}
			else
			{
				num = this.GetSelectedChild(tab);
			}
			if (this._lastSelectedTab == null)
			{
				this.MultiPage.SelectedIndex = -1;
			}
			else if (this._lastSelectedTab.PageView != null)
			{
				this.MultiPage.SelectedIndex = this._lastSelectedTab.PageView.Index;
				num2 = this._lastSelectedTab.PageView.Index;
			}
			this.Page.Validate(this.ValidationGroup);
			if (!this.Page.IsValid)
			{
				if (this._lastSelectedTab != null)
				{
					this._lastSelectedTab.SelectParents();
				}
				this.MultiPage.SelectedIndex = num2;
				return;
			}
			if (num > -1)
			{
				this.MultiPage.SelectedIndex = num;
			}
		}

		// Token: 0x060092E6 RID: 37606 RVA: 0x002103C8 File Offset: 0x0020E5C8
		private int GetSelectedChild(RadTab tab)
		{
			if (tab.PageView != null && tab.SelectedTab == null)
			{
				return tab.PageView.Index;
			}
			if (tab.SelectedTab != null)
			{
				return this.GetSelectedChild(tab.SelectedTab);
			}
			if (tab.PageView == null)
			{
				return -1;
			}
			return tab.PageView.Index;
		}

		// Token: 0x060092E7 RID: 37607 RVA: 0x0021041B File Offset: 0x0020E61B
		protected override void OnPreRender(EventArgs e)
		{
			if (this.MultiPage != null)
			{
				this.InitializeImplicitPageViewIDs();
			}
			base.OnPreRender(e);
		}

		// Token: 0x060092E8 RID: 37608 RVA: 0x00210434 File Offset: 0x0020E634
		private void InitializeImplicitPageViewIDs()
		{
			foreach (RadTab radTab in this.GetAllTabs())
			{
				int num = this.GetAllTabs().IndexOf(radTab);
				if (this.MultiPage.PageViews.Count > num && string.IsNullOrEmpty(radTab.ImplicitPageViewID))
				{
					radTab.ImplicitPageViewID = this.MultiPage.PageViews[num].ID;
				}
			}
		}

		// Token: 0x17002E76 RID: 11894
		// (get) Token: 0x060092E9 RID: 37609 RVA: 0x002104C4 File Offset: 0x0020E6C4
		// (set) Token: 0x060092EA RID: 37610 RVA: 0x002104CC File Offset: 0x0020E6CC
		[SimplePersistenceSetting]
		internal List<string> SelectedIndices
		{
			get
			{
				return this.GetSelectedItemsIndices();
			}
			set
			{
				foreach (string text in value)
				{
					RadTab radTab = this.FindItemByHierarchicalIndex(text) as RadTab;
					if (radTab != null)
					{
						radTab.Selected = true;
					}
				}
			}
		}

		// Token: 0x060092EB RID: 37611 RVA: 0x0021052C File Offset: 0x0020E72C
		private List<string> GetSelectedItemsIndices()
		{
			List<string> list = new List<string>();
			IList<RadTab> allTabs = this.GetAllTabs();
			foreach (RadTab radTab in allTabs)
			{
				if (radTab.Selected)
				{
					list.Add(radTab.GetHierarchicalIndex());
				}
			}
			return list;
		}

		/// <exclude /> 
		/// <excludetoc />
		// Token: 0x060092EC RID: 37612 RVA: 0x00210590 File Offset: 0x0020E790
		protected internal override void DescribeClientProperties(IScriptDescriptor descriptor)
		{
			base.DescribeProperty<TabStripAlign>(descriptor, "_align", this.Align, TabStripAlign.Left);
			base.DescribeProperty<bool>(descriptor, "_autoPostBack", this.AutoPostBack, false);
			base.DescribeProperty<bool>(descriptor, "causesValidation", this.CausesValidation, true);
			base.DescribeProperty<bool>(descriptor, "clickSelectedTab", this.ClickSelectedTab, false);
			base.DescribeProperty<bool>(descriptor, "enableAriaSupport", this.EnableAriaSupport, false);
			base.DescribeProperty<bool>(descriptor, "_enableDragToReorder", this.EnableDragToReorder, false);
			base.DescribeProperty<TabStripOrientation>(descriptor, "_orientation", this.Orientation, TabStripOrientation.HorizontalTop);
			base.DescribeProperty<bool>(descriptor, "_perTabScrolling", this.PerTabScrolling, false);
			base.DescribeProperty<bool>(descriptor, "_reorderTabsOnSelect", this.ReorderTabsOnSelect, false);
			base.DescribeProperty<TabStripScrollButtonsPosition>(descriptor, "_scrollButtonsPosition", this.ScrollButtonsPosition, TabStripScrollButtonsPosition.Right);
			base.DescribeProperty<bool>(descriptor, "_scrollChildren", this.ScrollChildren, false);
			base.DescribeProperty<bool>(descriptor, "unselectChildren", this.UnSelectChildren, false);
			base.DescribeProperty<string>(descriptor, "validationGroup", this.ValidationGroup, "");
			base.DescribeClientProperties(descriptor);
		}

		/// <exclude /> 
		/// <excludetoc />
		// Token: 0x060092ED RID: 37613 RVA: 0x002106A0 File Offset: 0x0020E8A0
		protected internal override void DescribeClientEvents(IScriptDescriptor descriptor)
		{
			RadDataBoundControl.DescribeEvent(descriptor, "contextMenu", this.OnClientContextMenu);
			RadDataBoundControl.DescribeEvent(descriptor, "doubleClick", this.OnClientDoubleClick);
			RadDataBoundControl.DescribeEvent(descriptor, "load", this.OnClientLoad);
			RadDataBoundControl.DescribeEvent(descriptor, "mouseOut", this.OnClientMouseOut);
			RadDataBoundControl.DescribeEvent(descriptor, "mouseOver", this.OnClientMouseOver);
			RadDataBoundControl.DescribeEvent(descriptor, "reordered", this.OnClientReordered);
			RadDataBoundControl.DescribeEvent(descriptor, "reordering", this.OnClientReordering);
			RadDataBoundControl.DescribeEvent(descriptor, "tabDragStart", this.OnClientTabDragStart);
			RadDataBoundControl.DescribeEvent(descriptor, "tabSelected", this.OnClientTabSelected);
			RadDataBoundControl.DescribeEvent(descriptor, "tabSelecting", this.OnClientTabSelecting);
			RadDataBoundControl.DescribeEvent(descriptor, "tabUnSelected", this.OnClientTabUnSelected);
			base.DescribeClientEvents(descriptor);
		}

		// Token: 0x060092EE RID: 37614 RVA: 0x0021076F File Offset: 0x0020E96F
		// Note: this type is marked as 'beforefieldinit'.
		static RadTabStrip()
		{
			RadTabStrip.TabCreatedEvent = new object();
			RadTabStrip.TemplateNeededEvent = new object();
			RadTabStrip.TabDataBoundEvent = new object();
			RadTabStrip.TabClickEvent = new object();
			RadTabStrip.ReorderedEvent = new object();
		}

		// Token: 0x04002A3A RID: 10810
		private IList<ClientOperation<RadTab>> _clientChanges = new List<ClientOperation<RadTab>>();

		// Token: 0x04002A3B RID: 10811
		private WaiAriaSettings _ariaSettings;

		// Token: 0x04002A41 RID: 10817
		private RadTab _lastSelectedTab;
	}
}

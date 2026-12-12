using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Telerik.Web.UI.TabStrip.Rendering;

namespace Telerik.Web.UI
{
	/// <summary>Represents a tab in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.</summary>
	/// <remarks>
	/// 	<para>
	/// 		The <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control is made up of tabs. Tabs which are immediate children
	/// 		of the tabstrip are root tabs. tabs which are children of root tabs are child tabs.
	/// 	</para>
	/// 	<para>
	/// 		A tab usually stores data in two properties, the <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property and
	/// 		the <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property. The value of the <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is displayed
	/// 		in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control, and the <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see>
	/// 		property is used to store additional data.
	/// 	</para>
	/// 	<para>To create tabs, use one of the following methods:</para>
	/// 	<list type="bullet">
	/// 		<item>
	/// 			Use declarative syntax to define tabs inline in your page or user control.
	/// 		</item>
	/// 		<item>
	/// 			Use one of the constructors to dynamically create new instances of the
	/// 			<see cref="T:Telerik.Web.UI.RadTab">RadTab</see> class. These tabs can then be added to the
	/// 			<b>Tabs</b> collection of another tab or tabstrip.
	/// 		</item>
	/// 		<item>
	/// 			Data bind the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control to a data source.
	/// 		</item>
	/// 	</list>
	/// 	<para>
	///         When the user clicks a tab, the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control can navigate
	///         to a linked Web page, post back to the server or select that tab. If the
	///         <see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see> property of a tab is set, the
	///         <b>RadTabStrip</b> control navigates to the linked page. By default, a linked page
	///         is displayed in the same window or frame. To display the linked content in a different
	/// 		window or frame, use the <see cref="P:Telerik.Web.UI.RadTab.Target">Target</see> property.
	///     </para>
	/// </remarks>
	/// <summary>
	/// This partitial Class defines the RadTab object.
	/// </summary>
	// Token: 0x02001ADB RID: 6875
	[DefaultProperty("Text")]
	[XmlRoot("Tab")]
	[ToolboxItem(false)]
	public class RadTab : NavigationItem, IRadTabContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> class.</summary>
		/// <remarks>
		///     Use this constructor to create and initialize a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> class using default values.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to add tabs to the
		///     <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.
		///     <code lang="CS">
		///             			RadTab tab = new RadTab();
		///             			tab.Text = "News";
		///             			tab.NavigateUrl = "~/News.aspx";
		///
		///             			RadTabStrip1.Tabs.Add(tab);
		///     </code>
		/// 	<code lang="VB">
		///             			Dim tab As New RadTab()
		///             			tab.Text = "News"
		///             			tab.NavigateUrl = "~/News.aspx"
		///
		///             			RadTabStrip1.Tabs.Add(tab)
		///     </code>
		/// </example>
		// Token: 0x06010A5E RID: 68190 RVA: 0x003B6424 File Offset: 0x003B4624
		public RadTab()
		{
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> class with the
		///     specified text data.
		/// </summary>
		/// <remarks>
		///     Use this constructor to create and initialize a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> class using the specified text.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to add tabs to the
		///     <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.
		///     <code lang="CS">
		///             			RadTab tab = new RadTab("News");
		///
		///             			RadTabStrip1.Tabs.Add(tab);
		///     </code>
		/// 	<code lang="VB">
		///             			Dim tab As New RadTab("News")
		///
		///             			RadTabStrip1.Tabs.Add(tab)
		///     </code>
		/// </example>
		/// <param name="text">
		///     The text displayed for the tab. The <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is initialized with the value
		///             		of this parameter.
		/// </param>
		// Token: 0x06010A5F RID: 68191 RVA: 0x003B642C File Offset: 0x003B462C
		public RadTab(string text)
		{
			this.Text = text;
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> class with the
		///     specified text and value data.
		/// </summary>
		/// <remarks>
		/// 	<para>
		///         Use this constructor to create and initialize a new instance of the
		///         <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> class using the specified text and value.
		///     </para>
		/// </remarks>
		/// <example>
		///     This example demonstrates how to add tabs to the
		///     <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.
		///     <code lang="CS">
		///             			RadTab tab = new RadTab("News", "NewsTabValue");
		///
		///             			RadTabStrip1.Tabs.Add(tab);
		///     </code>
		/// 	<code lang="VB">
		///             			Dim tab As New RadTab("News", "NewsTabValue")
		///
		///             			RadTabStrip1.Tabs.Add(tab)
		///     </code>
		/// </example>
		/// <param name="text">
		///     The text displayed for the tab. The <see cref="P:Telerik.Web.UI.RadTab.Text">Text</see> property is initialized with the value
		///             		of this argument.
		/// </param>
		/// <param name="value">
		///     The value associated with the tab. The <see cref="P:Telerik.Web.UI.RadTab.Value">Value</see> property is initialized with the value
		///             		of this parameter.
		/// </param>
		// Token: 0x06010A60 RID: 68192 RVA: 0x003B643B File Offset: 0x003B463B
		public RadTab(string text, string value)
			: this(text)
		{
			this.Value = value;
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the tab will behave as separator.</summary>
		/// <value>
		/// 	<c>true</c> if the tab is separator; otherwise <c>false</c>. The default value is <c>false</c>.
		/// </value>
		/// <remarks>
		/// 	Use separators to visually separate the tabs. You also need to specify the width
		/// 	of the separator tab through the <strong>Width</strong> property.
		/// </remarks>
		// Token: 0x170050FA RID: 20730
		// (get) Token: 0x06010A61 RID: 68193 RVA: 0x003B644B File Offset: 0x003B464B
		// (set) Token: 0x06010A62 RID: 68194 RVA: 0x003B646C File Offset: 0x003B466C
		[DefaultValue(false)]
		[Description("Whether the tab will be displayed as separator.")]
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

		/// <summary>Gets or sets the template for displaying the tab.</summary>
		/// <value>
		/// 	<para>An object implementing the <strong>ITemplate</strong>The default value is a null reference (<strong>Nothing</strong> in
		///     Visual Basic), which indicates that this property is not set.</para>
		/// 	<para>
		///         To specify common display for all tabs use the
		///         <see cref="P:Telerik.Web.UI.RadTabStrip.TabTemplate" /> property of the <see cref="T:Telerik.Web.UI.RadTabStrip" /> control.
		///     </para>
		/// </value>
		/// <example>
		/// 	The following example demonstrates how to customize the appearance of a specific tab using the
		/// 	<b>TabTemplate</b> property
		/// 	<code lang="html">
		/// 	&lt;telerik:RadTabStrip ID="RadTabStrip1" runat="server"&gt;
		/// 		&lt;Tabs&gt;
		/// 			&lt;telerik:RadTab&gt;
		/// 				&lt;TabTemplate&gt;
		/// 					Tab 1 &lt;img src="Images/tabIcon.gif" alt="" /&gt;
		/// 				&lt;/TabTemplate&gt;
		/// 			&lt;/telerik:RadTab&gt;
		/// 		&lt;/Tabs&gt;
		/// 	&lt;/telerik:RadTabStrip&gt;
		/// 	</code>
		/// </example>
		// Token: 0x170050FB RID: 20731
		// (get) Token: 0x06010A63 RID: 68195 RVA: 0x003B6484 File Offset: 0x003B4684
		// (set) Token: 0x06010A64 RID: 68196 RVA: 0x003B648C File Offset: 0x003B468C
		[Bindable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		[TemplateContainer(typeof(RadTab))]
		public virtual ITemplate TabTemplate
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
		/// 	Gets the level of the current tab.
		/// </summary>
		/// <value>
		/// 	An integer representing the level of the tab. Root tabs are level 0 (zero).
		/// </value>
		// Token: 0x170050FC RID: 20732
		// (get) Token: 0x06010A65 RID: 68197 RVA: 0x003B6495 File Offset: 0x003B4695
		[Browsable(false)]
		public int Level
		{
			get
			{
				if (this.Owner is RadTabStrip)
				{
					return 0;
				}
				return ((RadTab)this.Owner).Level + 1;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the tab is selected.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the tab is selected; otherwise <c>false</c>.
		/// 	The default value is <c>false</c>.
		/// </value>
		/// <remarks>
		///     Use the <b>Selected</b> property to determine whether the tab is currently selected
		///     within its parent <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see>. Setting the <b>Selected</b>
		///     property to <c>true</c> will deselect the previously selected tab.
		/// </remarks>
		// Token: 0x170050FD RID: 20733
		// (get) Token: 0x06010A66 RID: 68198 RVA: 0x003B64B8 File Offset: 0x003B46B8
		// (set) Token: 0x06010A67 RID: 68199 RVA: 0x003B64E6 File Offset: 0x003B46E6
		[DefaultValue(false)]
		[Category("Behavior")]
		[Description("Specifies whether the tab is selected.")]
		public bool Selected
		{
			get
			{
				if (this.Owner == null)
				{
					return this._cachedSelected;
				}
				return this.Enabled && this.Owner.SelectedIndex == base.Index;
			}
			set
			{
				if (this.Owner == null)
				{
					this._cachedSelected = value;
					return;
				}
				this.Owner.SelectedIndex = (value ? base.Index : (-1));
			}
		}

		/// <summary>
		/// 	Gets the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> instance which contains the current tab.
		/// </summary>
		// Token: 0x170050FE RID: 20734
		// (get) Token: 0x06010A68 RID: 68200 RVA: 0x003B650F File Offset: 0x003B470F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public RadTabStrip TabStrip
		{
			get
			{
				return (RadTabStrip)base.Container;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether clicking on the tab will postback.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the node should postback; otherwise <c>false</c>.
		/// </value>
		/// <remarks>
		///     If you subscribe to the <see cref="E:Telerik.Web.UI.RadTabStrip.TabClick">TabClick</see> event all tabs
		///     will postback. To prevent the current tab from initiating postback you can set the <b>PostBack</b>
		/// 	property to <c>false</c>.
		/// </remarks>
		// Token: 0x170050FF RID: 20735
		// (get) Token: 0x06010A69 RID: 68201 RVA: 0x003B651C File Offset: 0x003B471C
		// (set) Token: 0x06010A6A RID: 68202 RVA: 0x003B653D File Offset: 0x003B473D
		[Description("Whether the tab should postback")]
		[DefaultValue(true)]
		[Category("Behavior")]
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

		/// <summary>Gets the data item that is bound to the tab</summary>
		/// <value>
		/// 	An Object that represents the data item that is bound to the tab. The default value is null (Nothing in Visual Basic),
		/// 	which indicates that the tab is not bound to any data item. The return value will always be null unless accessed within
		/// 	a <see cref="E:Telerik.Web.UI.RadTabStrip.TabDataBound">TabDataBound</see> event handler.
		/// </value>
		/// <remarks>
		///     This property is applicable only during data binding. Use it along with the
		///     <see cref="E:Telerik.Web.UI.RadTabStrip.TabDataBound">TabDataBound</see> event to perform additional
		///     mapping of fields from the data item to <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> properties.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to map fields from the data item to
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> properties. It assumes the user has subscribed to the
		///     <see cref="E:Telerik.Web.UI.RadTabStrip.TabDataBound">TabDataBound</see> event.
		///     <code lang="CS">
		/// 		private void RadTabStrip1_TabDataBound(object sender, Telerik.Web.UI.RadTabStripEventArgs e)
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
		// Token: 0x17005100 RID: 20736
		// (get) Token: 0x06010A6B RID: 68203 RVA: 0x003B6555 File Offset: 0x003B4755
		// (set) Token: 0x06010A6C RID: 68204 RVA: 0x003B655D File Offset: 0x003B475D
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

		/// <summary>
		/// 	Gets or sets a value indicating whether the children of the tab will be
		/// 	scrollable.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the child tabs will be scrollable; otherwise <c>false</c>. The default value is <c>false</c>.
		/// </value>
		/// <remarks>
		/// 	To enable scrolling of the child tabs the <see cref="P:Telerik.Web.UI.RadTabStrip.ScrollChildren">ScrollChildren</see> property
		/// 	must also be set to <c>true</c>.
		/// </remarks>
		// Token: 0x17005101 RID: 20737
		// (get) Token: 0x06010A6D RID: 68205 RVA: 0x003B6566 File Offset: 0x003B4766
		// (set) Token: 0x06010A6E RID: 68206 RVA: 0x003B6587 File Offset: 0x003B4787
		[DefaultValue(false)]
		[Category("Scrolling")]
		[Description("Whether child tabs are scrolled.")]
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
		///     <see cref="P:Telerik.Web.UI.RadTab.ScrollChildren">ScrollChildren</see> property is set to
		///     <c>true</c>; otherwise it is ignored.
		/// </remarks>
		/// <value>
		///     One of the <see cref="T:Telerik.Web.UI.TabStripScrollButtonsPosition">TabStripScrollButtonsPosition</see>
		///     enumeration values. The default value is <c>Right</c>.
		/// </value>
		// Token: 0x17005102 RID: 20738
		// (get) Token: 0x06010A6F RID: 68207 RVA: 0x003B659F File Offset: 0x003B479F
		// (set) Token: 0x06010A70 RID: 68208 RVA: 0x003B65C0 File Offset: 0x003B47C0
		[Category("Scrolling")]
		[DefaultValue(TabStripScrollButtonsPosition.Right)]
		[Description("The position of the scroll buttons.")]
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
		///     This property is applicable when the
		///     <see cref="P:Telerik.Web.UI.RadTab.ScrollChildren">ScrollChildren</see> property is set to
		///     <strong>true</strong>; otherwise it is ignored.
		/// </remarks>
		/// <value>
		/// 	An integer specifying the initial scrolling position (measured in pixels). The default value is 0
		///     (no offset from the default scrolling position). Use negative values to move the tabs to the left.
		/// </value>
		// Token: 0x17005103 RID: 20739
		// (get) Token: 0x06010A71 RID: 68209 RVA: 0x003B65D8 File Offset: 0x003B47D8
		// (set) Token: 0x06010A72 RID: 68210 RVA: 0x003B65F9 File Offset: 0x003B47F9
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
		///     property is applicable when the <see cref="P:Telerik.Web.UI.RadTab.ScrollChildren">ScrollChildren</see>
		///     property is set to <c>true</c>; otherwise it is ignored.
		/// </remarks>
		// Token: 0x17005104 RID: 20740
		// (get) Token: 0x06010A73 RID: 68211 RVA: 0x003B6611 File Offset: 0x003B4811
		// (set) Token: 0x06010A74 RID: 68212 RVA: 0x003B6632 File Offset: 0x003B4832
		[DefaultValue(false)]
		[Category("Scrolling")]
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
		///             		Gets or sets the index of the selected child tab.
		/// </summary>
		/// <value>
		///             		The zero based index of the selected tab. The default value is -1 (no child tab is selected).
		/// </value>
		/// <remarks>
		///             		Use the <b>SelectedIndex</b> property to programmatically specify the selected
		///             		child tab in a <b>IRadTabContainer</b> (<b>RadTabStrip</b> or <b>RadTab</b>).
		///             		To clear the selection set the <b>SelectedIndex</b> property to <c>-1</c>.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically select a tab by using
		///     the <b>SelectedIndex</b> property.
		///     <code lang="CS">
		///             			void Page_Load(object sender, EventArgs e)
		///             			{
		///             				if (!Page.IsPostBack)
		///             				{
		///             					RadTab newsTab = new RadTab("News");
		///             					RadTabStrip1.Tabs.Add(newsTab);
		///
		///             					RadTabStrip1.SelectedIndex = 0; //This will select the "News" tab
		///
		///             					RadTab cnnTab = new RadTab("CNN");
		///             					newsTab.Tabs.Add(cnnTab);
		///
		///             					RadTab nbcTab = new RadTab("NBC");
		///             					newsTab.Tabs.Add(nbcTab);
		///
		///             					newsTab.SelectedIndex = 1; //This will select the "NBC" child tab of the "News" tab
		///             				}
		///             			}
		///     </code>
		/// 	<code lang="VB">
		///             			 Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		///             			     If Not Page.IsPostBack Then
		///             			         Dim newsTab As RadTab = New RadTab("News")
		///             			         RadTabStrip1.Tabs.Add(newsTab)
		///
		///             			         RadTabStrip1.SelectedIndex = 0 'This will select the "News" tab
		///
		///             			         Dim cnnTab As RadTab = New RadTab("CNN")
		///             			         newsTab.Tabs.Add(cnnTab)
		///
		///             			         Dim nbcTab As RadTab = New RadTab("NBC")
		///             			         newsTab.Tabs.Add(nbcTab)
		///
		///             			         newsTab.SelectedIndex = 1 'This will select the "NBC" child tab of the "News" tab
		///             			     End If
		///             			 End Sub
		///     </code>
		/// </example>
		// Token: 0x17005105 RID: 20741
		// (get) Token: 0x06010A75 RID: 68213 RVA: 0x003B664A File Offset: 0x003B484A
		// (set) Token: 0x06010A76 RID: 68214 RVA: 0x003B666B File Offset: 0x003B486B
		[DefaultValue(-1)]
		[Category("Behavior")]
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
		/// 	(the <see cref="P:Telerik.Web.UI.RadTab.SelectedIndex">SelectedIndex</see> property is <c>-1</c>) the <b>SelectedTab</b>
		/// 	property will return <c>null</c> (<c>Nothing</c> in VB.NET).
		/// </value>
		// Token: 0x17005106 RID: 20742
		// (get) Token: 0x06010A77 RID: 68215 RVA: 0x003B6683 File Offset: 0x003B4883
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
		/// 	Gets the <see cref="T:Telerik.Web.UI.IRadTabContainer">IRadTabContainer</see> instance which contains the current tab.
		/// </summary>
		/// <value>
		///     The object which contains the tab. It might be an instance of the
		///     <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> class or the <see cref="T:Telerik.Web.UI.RadTab">RadTab</see>
		///     class depending on the hierarchy level.
		/// </value>
		/// <remarks>
		///     The value is of the <see cref="T:Telerik.Web.UI.IRadTabContainer">IRadTabContainer</see> type which is
		///     implemented by the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> class and the
		///     <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> class. Use the <b>Owner</b> property when
		///     recursively traversing tabs in the <b>RadTabStrip</b> control.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to make a bread crumb trail out of
		///     hierarchical RadTabStrip.
		///     <code lang="CS">
		/// 	void Page_Load(object sender, EventArgs e)
		/// 	{
		/// 		if (RadTabStrip1.SelectedIndex &gt;= 0)
		/// 		{
		/// 			RadTab selected = RadTabStrip1.InnermostSelectedTab;
		/// 			IRadTabContainer owner = selected.Owner;
		/// 			string breadCrumbTrail = string.Empty;
		/// 			while (owner != null)
		/// 			{
		/// 				breadCrumbTrail =  " &gt; " +  owner.SelectedTab.Text + breadCrumbTrail;
		/// 				owner = owner.Owner;
		/// 			}
		/// 			Label1.Text = breadCrumbTrail;
		/// 		}
		/// 	}
		///     </code>
		/// 	<code lang="VB">
		/// 		Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		/// 			If RadTabStrip1.SelectedIndex &gt;= 0 Then
		/// 				Dim selected As RadTab = RadTabStrip1.InnermostSelectedTab
		/// 				Dim owner As IRadTabContainer = selected.Owner
		/// 				Dim breadCrumbTrail As String = String.Empty
		/// 				While Not owner Is Nothing
		/// 					breadCrumbTrail = " &gt; " &amp; owner.SelectedTab.Text &amp; breadCrumbTrail
		/// 					owner = owner.Owner
		/// 				End While
		/// 				Label1.Text = breadCrumbTrail
		/// 			End If
		/// 		End Sub
		///     </code>
		/// </example>
		// Token: 0x17005107 RID: 20743
		// (get) Token: 0x06010A78 RID: 68216 RVA: 0x003B66B4 File Offset: 0x003B48B4
		// (set) Token: 0x06010A79 RID: 68217 RVA: 0x003B66BC File Offset: 0x003B48BC
		[Browsable(false)]
		public IRadTabContainer Owner
		{
			get
			{
				return this._owner;
			}
			internal set
			{
				this._owner = value;
			}
		}

		/// <summary>
		/// 	Gets a <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see> object that contains the child tabs of the current tab.
		/// </summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadTabCollection">RadTabCollection</see> that contains the child tabs of the current tab. By default
		/// 	the collection is empty (the tab has no children).
		/// </value>
		/// <remarks>
		/// 	Use the <b>Tabs</b> property to access the child tabs of the current tab. You can also use the <b>Tabs</b> property to
		/// 	manage the children of the current tab. You can add, remove or modify tabs from the <b>Tabs</b> collection.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically modify the properties of child tabs.
		///     <code lang="CS">
		/// 		RadTabStrip1.Tabs[0].Tabs[0].Text = "Example";
		/// 		RadTabStrip1.Tabs[0].Tabs[0].NavigateUrl = "http://www.example.com";
		///     </code>
		/// 	<code lang="VB">
		/// 		RadTabStrip1.Tabs(0).Tabs(0).Text = "Example"
		/// 		RadTabStrip1.Tabs(0).Tabs(0).NavigateUrl = "http://www.example.com"
		///     </code>
		/// </example>
		// Token: 0x17005108 RID: 20744
		// (get) Token: 0x06010A7A RID: 68218 RVA: 0x003B66C5 File Offset: 0x003B48C5
		[MergableProperty(false)]
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public RadTabCollection Tabs
		{
			get
			{
				return (RadTabCollection)base.Children;
			}
		}

		/// <summary>
		/// 	Gets or sets the Cascading Style Sheet (CSS) class applied when the tab is selected.
		/// </summary>
		/// <value>
		/// 	The CSS class applied when the tab is selected. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	By default the visual appearance of selected tabs is defined in the skin CSS
		/// 	file. You can use the <b>SelectedCssClass</b> property to specify unique
		/// 	appearance for the current tab when it is selected.
		/// </remarks>
		// Token: 0x17005109 RID: 20745
		// (get) Token: 0x06010A7B RID: 68219 RVA: 0x003B66D2 File Offset: 0x003B48D2
		// (set) Token: 0x06010A7C RID: 68220 RVA: 0x003B66F2 File Offset: 0x003B48F2
		[DefaultValue("")]
		[Category("Appearance")]
		[Description("CSS Class name applied when the tab is selected.")]
		public string SelectedCssClass
		{
			get
			{
				return (string)(this.ViewState["SelectedCssClass"] ?? string.Empty);
			}
			set
			{
				this.ViewState["SelectedCssClass"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the Cascading Style Sheet (CSS) class applied when the tab is disabled.
		/// </summary>
		/// <value>
		/// 	The CSS class applied when the tab is disabled. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	By default the visual appearance of disabled tabs is defined in the skin CSS
		/// 	file. You can use the <b>DisabledCssClass</b> property to specify unique
		/// 	appearance for the tab when it is disabled.
		/// </remarks>
		// Token: 0x1700510A RID: 20746
		// (get) Token: 0x06010A7D RID: 68221 RVA: 0x003B6705 File Offset: 0x003B4905
		// (set) Token: 0x06010A7E RID: 68222 RVA: 0x003B6725 File Offset: 0x003B4925
		[Category("Appearance")]
		[DefaultValue("")]
		[Description("CSS Class name applied when the tab is disabled.")]
		public new string DisabledCssClass
		{
			get
			{
				return (string)(this.ViewState["DisabledCssClass"] ?? string.Empty);
			}
			set
			{
				this.ViewState["DisabledCssClass"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the Cascading Style Sheet (CSS) class applied when the tab is hovered with the mouse.
		/// </summary>
		/// <value>
		/// 	The CSS class applied when the tab is hovered. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	By default the visual appearance of hovered tabs is defined in the skin CSS
		/// 	file. You can use the <b>HoveredCssClass</b> property to specify unique
		/// 	appearance for the tab when it is hovered.
		/// </remarks>
		// Token: 0x1700510B RID: 20747
		// (get) Token: 0x06010A7F RID: 68223 RVA: 0x003B6738 File Offset: 0x003B4938
		// (set) Token: 0x06010A80 RID: 68224 RVA: 0x003B6758 File Offset: 0x003B4958
		[Description("CSS Class name applied when the tab is hovered.")]
		[DefaultValue("")]
		[Category("Appearance")]
		public string HoveredCssClass
		{
			get
			{
				return (string)(this.ViewState["HoveredCssClass"] ?? string.Empty);
			}
			set
			{
				this.ViewState["HoveredCssClass"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the Cascading Style Sheet (CSS) class applied on the outmost tab element (&lt;LI&gt;).
		/// </summary>
		/// <value>
		/// 	The CSS class applied on the wrapping element (&lt;LI&gt;). The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	You can use the <b>OuterCssClass</b> property to specify unique
		/// 	appearance for the tab, or to insert elements that are before/after the link element.
		/// </remarks>
		// Token: 0x1700510C RID: 20748
		// (get) Token: 0x06010A81 RID: 68225 RVA: 0x003B676B File Offset: 0x003B496B
		// (set) Token: 0x06010A82 RID: 68226 RVA: 0x003B678B File Offset: 0x003B498B
		[DefaultValue("")]
		[Description("CSS Class name applied on the outmost tab wrapper (<LI>).")]
		[Category("Appearance")]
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
		/// 	Gets or sets the Cascading Style Sheet (CSS) class applied to the HTML element
		/// 	containing the child tabs.
		/// </summary>
		/// <value>
		/// 	The CSS class applied to the child tabs container. The default value is empty
		/// 	string.
		/// </value>
		/// <remarks>
		/// 	Tabs are rendered as <b>LI</b> (list item) HTML elements inside a
		///     <b>UL</b> (unordered list). The CSS class specified by the
		///     <b>ChildGroupCssClass</b> property is applied to the <b>UL</b>
		///     tag.
		/// </remarks>
		/// <example>
		/// 	<h3>ASPX:</h3>&lt;telerik:RadTabStrip ID="RadTabStrip1" runat="server"&gt;<br />
		///      &lt;Tabs&gt;<br />
		///      &lt;telerik:RadTab Text="News" <strong>ChildGroupCssClass="news"</strong>&gt;<br />
		///      &lt;Tabs&gt;<br />
		///      &lt;telerik:RadTab Text="CNN" /&gt;<br />
		///      &lt;telerik:RadTab Text="NBC" /&gt;<br />
		///      &lt;/Tabs&gt;<br />
		///      &lt;/telerik:RadTab&gt;<br />
		///      &lt;/Tabs&gt;<br />
		///     &lt;/telerik:RadTabStrip&gt;
		///     <h3>HTML:</h3>
		/// 	<para class="sourcecode">
		/// 		&lt;li&gt;News<br />
		/// 		&lt;ul <strong>class="news"</strong>&gt;<br />
		/// 		&lt;li&gt;CNN&lt;/li&gt;<br />
		/// 		&lt;li&gt;NBC&lt;/li&gt;<br />
		/// 		&lt;/ul&gt;<br />
		/// 		&lt;/li&gt;
		/// 	</para>
		/// </example>
		// Token: 0x1700510D RID: 20749
		// (get) Token: 0x06010A83 RID: 68227 RVA: 0x003B679E File Offset: 0x003B499E
		// (set) Token: 0x06010A84 RID: 68228 RVA: 0x003B67BE File Offset: 0x003B49BE
		[Description("CSS Class name applied to child tab strip.")]
		[DefaultValue("")]
		[Category("Appearance")]
		public string ChildGroupCssClass
		{
			get
			{
				return (string)(this.ViewState["ChildGroupCssClass"] ?? string.Empty);
			}
			set
			{
				this.ViewState["ChildGroupCssClass"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether next tab will be displayed on a new
		/// line.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the next tab should be displayed on a new line; otherwise <c>false</c>.
		/// 	The default value is <c>false</c>.
		/// </value>
		/// <remarks>
		/// 	Use the <b>IsBreak</b> property to create multi-row tabstrip. All tabs after the "break"
		/// 	tab will be displayed on a new line.
		/// </remarks>
		// Token: 0x1700510E RID: 20750
		// (get) Token: 0x06010A85 RID: 68229 RVA: 0x003B67D1 File Offset: 0x003B49D1
		// (set) Token: 0x06010A86 RID: 68230 RVA: 0x003B67F2 File Offset: 0x003B49F2
		[Description("Whether the next tab will displayed one a new line.")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool IsBreak
		{
			get
			{
				return (bool)(this.ViewState["IsBreak"] ?? false);
			}
			set
			{
				this.ViewState["IsBreak"] = value;
			}
		}

		/// <summary>
		///     Gets or sets the <strong>ID</strong> of the <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> in
		///     a <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> that will be switched when the tab is
		///     selected.
		/// </summary>
		/// <remarks>
		///     This property overrides the default relation between the page views within a
		///     <see cref="T:Telerik.Web.UI.RadMultiPage">RadMultiPage</see> and the tabs in a
		///     <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see>. By default a tab activates the page view
		///     with the same index.
		/// </remarks>
		/// <value>
		///     The <strong>ID</strong> of the <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> that will be
		///     activated when the tab is selected. The default value is empty string.
		/// </value>
		// Token: 0x1700510F RID: 20751
		// (get) Token: 0x06010A87 RID: 68231 RVA: 0x003B680A File Offset: 0x003B4A0A
		// (set) Token: 0x06010A88 RID: 68232 RVA: 0x003B682A File Offset: 0x003B4A2A
		[Bindable(true)]
		[Description("Gets or sets the ID of the PageView in a RadMultiPage that will be switched when this Tab is pressed.")]
		[Category("Setup")]
		[DefaultValue("")]
		public string PageViewID
		{
			get
			{
				return (string)(this.ViewState["PageViewID"] ?? string.Empty);
			}
			set
			{
				this.ViewState["PageViewID"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the text displayed for the current tab.
		/// </summary>
		/// <value>
		/// 	The text displayed for the tab in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control. The default is empty string.
		/// </value>
		/// <remarks>
		/// 	Use the <b>Text</b> property to specify or determine the text that is displayed for the tab
		/// 	in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.
		/// </remarks>
		// Token: 0x17005110 RID: 20752
		// (get) Token: 0x06010A89 RID: 68233 RVA: 0x003B683D File Offset: 0x003B4A3D
		// (set) Token: 0x06010A8A RID: 68234 RVA: 0x003B6845 File Offset: 0x003B4A45
		[DefaultValue("")]
		[Description("The text of the tab")]
		[Localizable(true)]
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

		/// <summary>
		/// 	Gets or sets custom (user-defined) data associated with the current tab.
		/// </summary>
		/// <value>
		/// 	A string representing the user-defined data. The default value is emptry string.
		/// </value>
		/// <remarks>
		/// 	Use the <b>Value</b> property to associate custom data with a <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> object.
		/// </remarks>
		// Token: 0x17005111 RID: 20753
		// (get) Token: 0x06010A8B RID: 68235 RVA: 0x003B684E File Offset: 0x003B4A4E
		// (set) Token: 0x06010A8C RID: 68236 RVA: 0x003B6856 File Offset: 0x003B4A56
		[Localizable(true)]
		[DefaultValue("")]
		[Description("Custom data associated with the tab")]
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

		/// <summary>
		/// 	Gets or sets the URL to navigate to when the current tab is clicked.
		/// </summary>
		/// <value>
		/// 	The URL to navigate to when the tab is clicked. The default value is empty string which means that
		/// 	clicking the current tab will not navigate.
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 		By default clicking a tab will select it. If the tab has any child tabs they will be displayed. To make a tab
		/// 		navigate to some designated URL you can use the <b>NavigateUrl</b> property. You can optionally set the
		/// 		<see cref="P:Telerik.Web.UI.RadTab.Target">Target</see> property to specify the window or frame in which to display the linked content.
		/// 	</para>
		/// 	<para>
		/// 		Setting the <b>NavigateUrl</b> property will disable tab selection and as a result the
		/// 		<see cref="E:Telerik.Web.UI.RadTabStrip.TabClick">TabClick</see> event won't be raised for the current tab.
		/// 	</para>
		/// </remarks>
		// Token: 0x17005112 RID: 20754
		// (get) Token: 0x06010A8D RID: 68237 RVA: 0x003B685F File Offset: 0x003B4A5F
		// (set) Token: 0x06010A8E RID: 68238 RVA: 0x003B6867 File Offset: 0x003B4A67
		[Editor("Telerik.Web.Design.ControlItemUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Localizable(true)]
		[UrlProperty]
		[DefaultValue("")]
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
		/// 	Gets or sets the URL to an image which is displayed next to the text of a tab.
		/// </summary>
		/// <value>
		/// 	The URL to the image to display for the tab. The default value is empty
		/// 	string which means by default no image is displayed.
		/// </value>
		/// <remarks>
		/// 	Use the <b>ImageUrl</b> property to specify a custom image that will be
		/// 	displayed before the text of the current tab.
		/// </remarks>
		/// <example>
		/// 	<para>
		/// 		The following example demonstrates how to specify the image to display for
		/// 		the tab using the <b>ImageUrl</b> property.
		/// 	</para>
		///     <para class="sourcecode">
		///    		 &lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"&gt;<br />
		///    		  &lt;Tabs&gt;<br />
		///    		  &lt;telerik:RadTab<strong>ImageUrl="~/Img/inbox.gif"</strong>
		///    		 Text="Index"&gt;&lt;/telerik:RadTab&gt;<br />
		///    		  &lt;telerik:RadTab<strong>ImageUrl="~/Img/outbox.gif"</strong>
		///    		 Text="Outbox"&gt;&lt;/telerik:RadTab&gt;<br />
		///    		  &lt;telerik:RadTab<strong>ImageUrl="~/Img/trash.gif"</strong>
		///    		 Text="Trash"&gt;&lt;/telerik:RadTab&gt;<br />
		///    		  &lt;telerik:RadTab<strong>ImageUrl="~/Img/meetings.gif"</strong>
		///    		 Text="Meetings"&gt;&lt;/telerik:RadTab&gt;<br />
		///    		  &lt;/Tabs&gt;<br />
		///    		 &lt;/telerik:RadTabStrip&gt;
		///     </para>
		/// </example>
		// Token: 0x17005113 RID: 20755
		// (get) Token: 0x06010A8F RID: 68239 RVA: 0x003B6870 File Offset: 0x003B4A70
		// (set) Token: 0x06010A90 RID: 68240 RVA: 0x003B6890 File Offset: 0x003B4A90
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[UrlProperty]
		[Category("Appearance")]
		[Localizable(true)]
		[Description("The URL of the image displayed for the tab.")]
		public override string ImageUrl
		{
			get
			{
				return (string)(this.ViewState["ImageUrl"] ?? string.Empty);
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the URL to an image which is displayed when the
		/// 	user hovers the current tab with the mouse.
		/// </summary>
		/// <value>
		/// 	The URL to the image to display for the tab when the user hovers it with the mouse. The default value is empty
		/// 	string which means the image specified via <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see> will be used.
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 		Use the <b>HoveredImageUrl</b> property to specify a custom image that will be
		/// 		displayed when the user hovers the tab with the mouse. Setting the <b>HoveredImageUrl</b>
		/// 		property required the <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see> property to be set beforehand.
		/// 	</para>
		/// 	<para>
		/// 		If the <b>HoveredImageUrl</b> property is not set the value of the <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see>
		/// 		will be used instead.
		/// 	</para>
		/// </remarks>
		// Token: 0x17005114 RID: 20756
		// (get) Token: 0x06010A91 RID: 68241 RVA: 0x003B68A3 File Offset: 0x003B4AA3
		// (set) Token: 0x06010A92 RID: 68242 RVA: 0x003B68C3 File Offset: 0x003B4AC3
		[Localizable(true)]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[UrlProperty]
		[Category("Appearance")]
		[Description("The URL of the image displayed for the tab when it is hovered.")]
		public override string HoveredImageUrl
		{
			get
			{
				return (string)(this.ViewState["HoveredImageUrl"] ?? string.Empty);
			}
			set
			{
				this.ViewState["HoveredImageUrl"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the URL to an image which is displayed when the tab is selected.
		/// </summary>
		/// <value>
		/// 	The URL to the image to display when the tab is selected. The default value is empty
		/// 	string which means the image specified via <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see> will be used.
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 		Use the <b>SelectedImageUrl</b> property to specify a custom image that will be
		/// 		displayed when the current tab is selected. Setting the <b>SelectedImageUrl</b>
		/// 		property required the <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see> property to be set beforehand.
		/// 	</para>
		/// 	<para>
		/// 		If the <b>SelectedImageUrl</b> property is not set the value of the <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see>
		/// 		will be used instead.
		/// 	</para>
		/// </remarks>
		// Token: 0x17005115 RID: 20757
		// (get) Token: 0x06010A93 RID: 68243 RVA: 0x003B68D6 File Offset: 0x003B4AD6
		// (set) Token: 0x06010A94 RID: 68244 RVA: 0x003B68F6 File Offset: 0x003B4AF6
		[DefaultValue("")]
		[Localizable(true)]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[UrlProperty]
		[Category("Appearance")]
		[Description("The URL of the image displayed for the tab when it is selected.")]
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
		/// 	Gets or sets the URL to an image which is displayed when the tab is disabled
		/// 	(its <strong>Enabled</strong> property is set to <c>false</c>).
		/// </summary>
		/// <value>
		/// 	The URL to the image to display when the tab is disabled. The default value is empty
		/// 	string which means the image specified via <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see> will be used.
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 		Use the <b>DisabledImageUrl</b> property to specify a custom image that will be
		/// 		displayed when the current tab is disabled. Setting the <b>DisabledImageUrl</b>
		/// 		property required the <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see> property to be set beforehand.
		/// 	</para>
		/// 	<para>
		/// 		If the <b>DisabledImageUrl</b> property is not set the value of the <see cref="P:Telerik.Web.UI.RadTab.ImageUrl">ImageUrl</see>
		/// 		will be used instead.
		/// 	</para>
		/// </remarks>
		// Token: 0x17005116 RID: 20758
		// (get) Token: 0x06010A95 RID: 68245 RVA: 0x003B6909 File Offset: 0x003B4B09
		// (set) Token: 0x06010A96 RID: 68246 RVA: 0x003B6929 File Offset: 0x003B4B29
		[DefaultValue("")]
		[Category("Appearance")]
		[Localizable(true)]
		[Description("The URL of the image displayed for the tab when it is disabled.")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[UrlProperty]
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

		/// <summary>
		/// 	Gets or sets the target window or frame in which to display the Web page content associated with the current tab.
		/// </summary>
		/// <value>
		/// 	<para>The target window or frame to load the Web page linked to when the tab is
		///     selected. Values must begin with a letter in the range of a through z (case
		///     insensitive), except for the following special values, which begin with an
		///     underscore:</para>
		/// 	<para>
		/// 		<list type="table">
		/// 			<item>
		/// 				<term>_blank</term>
		/// 				<description>Renders the content in a new window without frames.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_parent</term>
		/// 				<description>Renders the content in the immediate frameset parent.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_self</term>
		/// 				<description>Renders the content in the frame with focus.</description>
		/// 			</item>
		/// 			<item>
		/// 				<term>_top</term>
		/// 				<description>Renders the content in the full window without frames.</description>
		/// 			</item>
		/// 		</list>
		/// 	</para>
		/// 	The default value is empty string which means the linked resource will be loaded in the current window.
		/// </value>
		/// <remarks>
		/// 	<para>
		///         Use the <b>Target</b> property to target window or frame in which to display the
		/// 		Web page content associated with the current tab. The Web page is specified by
		///         the <see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see> property.
		///     </para>
		/// 	<para>
		/// 		If this property is not set, the Web page specified by the
		/// 		<see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see> property is loaded in the current window.
		/// 	</para>
		/// 	<para>
		/// 		The <b>Target</b> property is taken into consideration only when the <see cref="P:Telerik.Web.UI.RadTab.NavigateUrl">NavigateUrl</see>
		/// 		property is set.
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <b>Target</b> property
		///     <para>
		/// 		<para class="sourcecode">
		/// 		&lt;telerik:RadTabStrip id="RadTabStrip1" runat="server"&gt;<br />
		///         &lt;Tabs&gt;<br />
		///         &lt;telerik:RadTab Text="News" NavigateUrl="~/News.aspx"
		///         <strong>Target="_self"</strong> /&gt;<br />
		///         &lt;telerik:RadTab Text="External URL" NavigateUrl="http://www.example.com"
		///         <strong>Target="_blank"</strong> /&gt;<br />
		///         &lt;/Tabs&gt;<br />
		///         &lt;/telerik:RadTabStrip&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17005117 RID: 20759
		// (get) Token: 0x06010A97 RID: 68247 RVA: 0x003B693C File Offset: 0x003B4B3C
		// (set) Token: 0x06010A98 RID: 68248 RVA: 0x003B6944 File Offset: 0x003B4B44
		[Description("The target window or frame")]
		[DefaultValue("")]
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

		/// <summary>Gets the <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> activated when the tab is selected.</summary>
		/// <value>
		///     The <see cref="T:Telerik.Web.UI.RadPageView">RadPageView</see> that is activated when the tab is selected.
		///     The default value is <strong>null</strong> (<strong>Nothing</strong> in VB.NET).
		/// </value>
		// Token: 0x17005118 RID: 20760
		// (get) Token: 0x06010A99 RID: 68249 RVA: 0x003B6950 File Offset: 0x003B4B50
		[Browsable(false)]
		public RadPageView PageView
		{
			get
			{
				if (this.TabStrip.MultiPage == null)
				{
					return null;
				}
				if (string.IsNullOrEmpty(this.PageViewID))
				{
					if (!string.IsNullOrEmpty(this.ImplicitPageViewID))
					{
						return (RadPageView)this.TabStrip.MultiPage.FindControl(this.ImplicitPageViewID);
					}
					int num = this.TabStrip.GetAllTabs().IndexOf(this);
					if (this.TabStrip.MultiPage.PageViews.Count > num)
					{
						return this.TabStrip.MultiPage.PageViews[num];
					}
				}
				return (RadPageView)this.TabStrip.MultiPage.FindControl(this.PageViewID);
			}
		}

		/// <summary>
		///             		Selects recursively all parent tabs in the hierarchy.
		/// </summary>
		/// <remarks>
		///             		Use this method to programmatically select all parents of the tab. Selected tabs
		///             		will be visible in the browser.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to select the parents of the tab which
		///     corresponds to the current URL.
		///     <code lang="CS">
		///             			RadTab currentTab = RadTabStrip1.FindTabByUrl(Request.Url.PathAndQuery);
		///             			if (currentTab != null)
		///             			{
		///             				currentTab.SelectParents();
		///             			}
		///     </code>
		/// 	<code lang="VB">
		///             			Dim currentTab as RadTab = RadTabStrip1.FindTabByUrl(Request.Url.PathAndQuery)
		///
		///             			If Not currentTab Is Nothing Then
		///             				currentTab.SelectParents()
		///             			End If
		///     </code>
		/// </example>
		// Token: 0x06010A9A RID: 68250 RVA: 0x003B6A00 File Offset: 0x003B4C00
		[Description("Selects recursively all parent tabs in the hierarchy")]
		public void SelectParents()
		{
			for (RadTab radTab = this; radTab != null; radTab = radTab.Owner as RadTab)
			{
				radTab.Selected = true;
			}
		}

		// Token: 0x06010A9B RID: 68251 RVA: 0x003B6A27 File Offset: 0x003B4C27
		internal void ApplySelection()
		{
			if (this._cachedSelected)
			{
				this.Selected = true;
				this._cachedSelected = false;
			}
		}

		// Token: 0x06010A9C RID: 68252 RVA: 0x003B6A3F File Offset: 0x003B4C3F
		protected override ControlItemCollection CreateChildItemCollection()
		{
			return new RadTabCollection(this);
		}

		// Token: 0x06010A9D RID: 68253 RVA: 0x003B6A48 File Offset: 0x003B4C48
		protected internal override void LoadFromDictionary(IDictionary<string, object> dictionary)
		{
			base.LoadFromDictionary(dictionary);
			if (dictionary.ContainsKey("navigateUrl"))
			{
				this.NavigateUrl = dictionary["navigateUrl"].ToString();
			}
			if (dictionary.ContainsKey("cssClass"))
			{
				this.CssClass = dictionary["cssClass"].ToString();
			}
			if (dictionary.ContainsKey("outerCssClass"))
			{
				this.OuterCssClass = dictionary["outerCssClass"].ToString();
			}
			if (dictionary.ContainsKey("hoveredCssClass"))
			{
				this.HoveredCssClass = dictionary["hoveredCssClass"].ToString();
			}
			if (dictionary.ContainsKey("selectedCssClass"))
			{
				this.SelectedCssClass = dictionary["selectedCssClass"].ToString();
			}
			if (dictionary.ContainsKey("disabledCssClass"))
			{
				this.DisabledCssClass = dictionary["disabledCssClass"].ToString();
			}
			if (dictionary.ContainsKey("target"))
			{
				this.Target = dictionary["target"].ToString();
			}
			if (dictionary.ContainsKey("isBreak"))
			{
				this.IsBreak = (bool)dictionary["isBreak"];
			}
			if (dictionary.ContainsKey("disabledImageUrl"))
			{
				this.DisabledImageUrl = dictionary["disabledImageUrl"].ToString();
			}
			if (dictionary.ContainsKey("selectedImageUrl"))
			{
				this.SelectedImageUrl = dictionary["selectedImageUrl"].ToString();
			}
		}

		// Token: 0x06010A9E RID: 68254 RVA: 0x003B6BBC File Offset: 0x003B4DBC
		internal override void PopulateFromDataItem(PropertyDescriptorCache properties, object dataItem, string dataMember, int depth)
		{
			base.PopulateFromDataItem(properties, dataItem, dataMember, depth);
			IHierarchyData hierarchyData = dataItem as IHierarchyData;
			if (hierarchyData != null && string.Equals(hierarchyData.Path, this.TabStrip.CurrentSiteMapUrl, StringComparison.OrdinalIgnoreCase))
			{
				this.SelectParents();
				this.Selected = true;
			}
		}

		// Token: 0x17005119 RID: 20761
		// (get) Token: 0x06010A9F RID: 68255 RVA: 0x003B6C04 File Offset: 0x003B4E04
		private IRenderer Renderer
		{
			get
			{
				if (this._renderer == null)
				{
					this._renderer = RendererFactory.CreateTabRenderer(this);
				}
				return this._renderer;
			}
		}

		// Token: 0x1700511A RID: 20762
		// (get) Token: 0x06010AA0 RID: 68256 RVA: 0x003B6C20 File Offset: 0x003B4E20
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return this.Renderer.TagKey;
			}
		}

		// Token: 0x06010AA1 RID: 68257 RVA: 0x003B6C2D File Offset: 0x003B4E2D
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			this.Renderer.AddAttributesToRender(writer);
		}

		// Token: 0x06010AA2 RID: 68258 RVA: 0x003B6C3B File Offset: 0x003B4E3B
		protected override void RenderContents(HtmlTextWriter writer)
		{
			this.Renderer.RenderContents(writer);
		}

		/// <summary>
		/// Renders the HTML closing tag of the control into the specified writer.
		/// This method is used primarily by control developers.
		/// </summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents
		/// the output stream to render HTML content on the client.</param>
		// Token: 0x06010AA3 RID: 68259 RVA: 0x003B6C49 File Offset: 0x003B4E49
		public override void RenderEndTag(HtmlTextWriter writer)
		{
			base.RenderEndTag(writer);
			if (this.IsBreak)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "rtsBreak");
				writer.RenderBeginTag(HtmlTextWriterTag.Li);
				writer.RenderEndTag();
			}
		}

		// Token: 0x1700511B RID: 20763
		// (get) Token: 0x06010AA4 RID: 68260 RVA: 0x003B6C78 File Offset: 0x003B4E78
		internal int VisibleIndex
		{
			get
			{
				if (!this.Visible)
				{
					return -1;
				}
				int num = 0;
				for (int i = 0; i < base.Index; i++)
				{
					if (!this.Owner.Tabs[i].Visible)
					{
						num++;
					}
				}
				return base.Index - num;
			}
		}

		// Token: 0x1700511C RID: 20764
		// (get) Token: 0x06010AA5 RID: 68261 RVA: 0x003B6CC8 File Offset: 0x003B4EC8
		internal string CurrentImageUrl
		{
			get
			{
				if (!this.Enabled && !string.IsNullOrEmpty(this.DisabledImageUrl))
				{
					return base.ResolveClientUrl(this.DisabledImageUrl);
				}
				if (this.Selected && !string.IsNullOrEmpty(this.SelectedImageUrl))
				{
					return base.ResolveClientUrl(this.SelectedImageUrl);
				}
				if (!string.IsNullOrEmpty(this.ImageUrl))
				{
					return base.ResolveClientUrl(this.ImageUrl);
				}
				return null;
			}
		}

		// Token: 0x1700511D RID: 20765
		// (get) Token: 0x06010AA6 RID: 68262 RVA: 0x003B6D34 File Offset: 0x003B4F34
		internal int ReorderedIndex
		{
			get
			{
				IList<IList<RadTab>> list = RadTab.ReorderTabs(this.Owner);
				IList<RadTab> list2 = this.FindGroupWhichContainsTab(list);
				int num = list2.IndexOf(this);
				for (int i = 0; i < list.IndexOf(list2); i++)
				{
					num += list[i].Count;
				}
				return num;
			}
		}

		// Token: 0x06010AA7 RID: 68263 RVA: 0x003B6D80 File Offset: 0x003B4F80
		internal IList<RadTab> FindGroupWhichContainsTab(IList<IList<RadTab>> groups)
		{
			foreach (IList<RadTab> list in groups)
			{
				if (list.Contains(this))
				{
					return list;
				}
			}
			return null;
		}

		// Token: 0x06010AA8 RID: 68264 RVA: 0x003B6DD4 File Offset: 0x003B4FD4
		internal static IList<IList<RadTab>> ReorderTabs(IRadTabContainer container)
		{
			IList<IList<RadTab>> list = new List<IList<RadTab>>();
			IList<RadTab> list2 = new List<RadTab>();
			list.Add(list2);
			IList<RadTab> list3 = null;
			foreach (ControlItem controlItem in container.Tabs.VisibleItems)
			{
				RadTab radTab = (RadTab)controlItem;
				list2.Add(radTab);
				if (radTab.Selected)
				{
					list3 = list2;
				}
				if (radTab.IsBreak)
				{
					list2 = new List<RadTab>();
					list.Add(list2);
				}
			}
			if (list3 != null)
			{
				int num = list.IndexOf(list3);
				IList<RadTab> list4 = list[list.Count - 1];
				list.Remove(list4);
				list.Insert(num, list4);
				list.Remove(list3);
				list.Add(list3);
			}
			return list;
		}

		// Token: 0x06010AA9 RID: 68265 RVA: 0x003B6EA4 File Offset: 0x003B50A4
		internal void RenderChildControls(HtmlTextWriter writer)
		{
			base.RenderChildren(writer);
		}

		// Token: 0x1700511E RID: 20766
		// (get) Token: 0x06010AAA RID: 68266 RVA: 0x003B6EAD File Offset: 0x003B50AD
		// (set) Token: 0x06010AAB RID: 68267 RVA: 0x003B6ECD File Offset: 0x003B50CD
		internal string ImplicitPageViewID
		{
			get
			{
				return ((string)this.ViewState["ImplicitPageViewID"]) ?? string.Empty;
			}
			set
			{
				this.ViewState["ImplicitPageViewID"] = value;
			}
		}

		// Token: 0x04004A5E RID: 19038
		private IRadTabContainer _owner;

		// Token: 0x04004A5F RID: 19039
		private bool _cachedSelected;

		// Token: 0x04004A60 RID: 19040
		private IRenderer _renderer;
	}
}

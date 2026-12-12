using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This Class specifies the rendering of RadToolBarSplitButton.
	/// </summary>
	/// <summary>
	/// This partial class defines the RadToolBarSplitButton object.
	/// </summary>
	/// <summary>
	/// This Class specifies the rendering of RadToolBarSplitButton.
	/// </summary>
	/// <summary>
	/// This partial class defines the RadToolBarSplitButton object.
	/// </summary>
	/// <summary>
	/// This partial class defines the RadToolBarSplitButton.
	/// </summary>
	/// <summary>Represents a splitbutton in the RadToolBar class.</summary>
	// Token: 0x0200094D RID: 2381
	[DefaultProperty("Text")]
	[XmlRoot("SplitButton")]
	[ToolboxItem(false)]
	public class RadToolBarSplitButton : RadToolBarItem, IRadToolBarButtonContainer, IRadToolBarItemContainer, IControlItemContainer, IRadToolBarButton
	{
		// Token: 0x17001DF8 RID: 7672
		// (get) Token: 0x06005AC8 RID: 23240 RVA: 0x00113F4B File Offset: 0x0011214B
		internal override RadToolBarItemType ItemType
		{
			get
			{
				return RadToolBarItemType.SplitButton;
			}
		}

		// Token: 0x06005AC9 RID: 23241 RVA: 0x00113F4E File Offset: 0x0011214E
		protected override ControlItemCollection CreateChildItemCollection()
		{
			return new RadToolBarButtonCollection(this);
		}

		// Token: 0x06005ACA RID: 23242 RVA: 0x00113F56 File Offset: 0x00112156
		protected internal override void SetItemContainer(ControlItemContainer itemContainer)
		{
			base.SetItemContainer(itemContainer);
			this.Buttons.SetItemContainer(itemContainer);
		}

		// Token: 0x06005ACB RID: 23243 RVA: 0x00113F6C File Offset: 0x0011216C
		protected internal override void LoadFromDictionary(IDictionary<string, object> dictionary)
		{
			base.LoadFromDictionary(dictionary);
			if (dictionary.ContainsKey("navigateUrl"))
			{
				this.NavigateUrl = dictionary["navigateUrl"].ToString();
			}
			if (dictionary.ContainsKey("target"))
			{
				this.Target = dictionary["target"].ToString();
			}
			if (dictionary.ContainsKey("commandName"))
			{
				this.CommandName = dictionary["commandName"].ToString();
			}
			if (dictionary.ContainsKey("commandArgument"))
			{
				this.CommandArgument = dictionary["commandArgument"].ToString();
			}
			if (dictionary.ContainsKey("enableDefaultButton"))
			{
				this.EnableDefaultButton = (bool)dictionary["enableDefaultButton"];
			}
			if (dictionary.ContainsKey("defaultButtonIndex"))
			{
				this.DefaultButtonIndex = (int)dictionary["defaultButtonIndex"];
			}
		}

		// Token: 0x06005ACC RID: 23244 RVA: 0x00114052 File Offset: 0x00112252
		protected override void ReadXml(XmlReader reader)
		{
			base.ReadXml(reader);
			base.ReadXmlForChildren(reader);
		}

		// Token: 0x06005ACD RID: 23245 RVA: 0x00114062 File Offset: 0x00112262
		protected override void WriteXml(XmlWriter writer)
		{
			base.WriteXml(writer);
			RadToolBarItem.WriteXmlForChildren(writer, this.Buttons);
		}

		// Token: 0x06005ACE RID: 23246 RVA: 0x00114078 File Offset: 0x00112278
		protected override string GetCurrentImageUrl()
		{
			if (string.IsNullOrEmpty(this.ImageUrl))
			{
				return null;
			}
			if (!this.Enabled && !string.IsNullOrEmpty(this.DisabledImageUrl))
			{
				return base.ResolveClientUrl(this.DisabledImageUrl);
			}
			if (!string.IsNullOrEmpty(this.ImageUrl))
			{
				return base.ResolveClientUrl(this.ImageUrl);
			}
			return null;
		}

		// Token: 0x06005ACF RID: 23247 RVA: 0x001140D1 File Offset: 0x001122D1
		protected override RadToolBarItem.RendererBase CreateRenderer()
		{
			if (base.ToolBar.ResolvedRenderMode == RenderMode.Lightweight)
			{
				if (this.Templated)
				{
					return new RadToolBarSplitButton.LiteTemplatedSplitButtonRenderer(this);
				}
				return new RadToolBarSplitButton.LiteSplitButtonRenderer(this);
			}
			else
			{
				if (this.Templated)
				{
					return new RadToolBarSplitButton.TemplatedSplitButtonRenderer(this);
				}
				return new RadToolBarSplitButton.SplitButtonRenderer(this);
			}
		}

		// Token: 0x06005AD0 RID: 23248 RVA: 0x0011410C File Offset: 0x0011230C
		private RadToolBarButton GetDefaultButton()
		{
			int num = 0;
			if (this.DefaultButtonIndex < this.Buttons.Count && this.DefaultButtonIndex >= 0)
			{
				num = this.DefaultButtonIndex;
			}
			if (this.Buttons.Count > 0)
			{
				return this.Buttons[num];
			}
			return null;
		}

		// Token: 0x06005AD1 RID: 23249 RVA: 0x0011415A File Offset: 0x0011235A
		internal void RenderChildControls(HtmlTextWriter writer)
		{
			base.RenderChildren(writer);
		}

		// Token: 0x06005AD2 RID: 23250 RVA: 0x00114163 File Offset: 0x00112363
		protected override void LoadChildViewState(object viewState)
		{
			if (viewState == null)
			{
				base.Children.Clear();
				return;
			}
			((IStateManager)base.Children).LoadViewState(viewState);
		}

		// Token: 0x06005AD3 RID: 23251 RVA: 0x00114180 File Offset: 0x00112380
		protected override object SaveChildViewState()
		{
			return ((IStateManager)base.Children).SaveViewState();
		}

		// Token: 0x06005AD4 RID: 23252 RVA: 0x0011418D File Offset: 0x0011238D
		protected override void TrackChildViewState()
		{
			((IStateManager)base.Children).TrackViewState();
		}

		// Token: 0x06005AD5 RID: 23253 RVA: 0x0011419A File Offset: 0x0011239A
		protected override void SetChildrenDirty()
		{
			base.Children.SetDirty();
		}

		/// <summary>Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> class.</summary>
		/// <remarks>
		///     Use this constructor to create and initialize a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> class using default values.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to add items to
		///     <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> controls. 
		///     <code lang="CS" title="[New Example]">
		/// RadToolBarSplitButton splitButton = new RadToolBarSplitButton();
		/// splitButton.Text = "News";
		/// splitButton.ImageUrl = "~/News.gif";
		///
		/// RadToolBar1.Items.Add(splitButton);
		///     </code>
		/// 	<code lang="VB" title="[New Example]">
		/// Dim splitButton As New RadToolBarSplitButton()
		/// splitButton.Text = "News"
		/// splitButton.ImageUrl = "~/News.gif"
		///
		/// RadToolBar1.Items.Add(splitButton)
		///     </code>
		/// </example>
		// Token: 0x06005AD6 RID: 23254 RVA: 0x001141A7 File Offset: 0x001123A7
		public RadToolBarSplitButton()
		{
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> class with the
		///     specified text data.
		/// </summary>
		/// <remarks>
		/// 	<para>
		///         Use this constructor to create and initialize a new instance of the
		///         <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> class using the specified text.
		///     </para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to add items to
		///     <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> controls. 
		///     <code lang="CS" title="[New Example]">
		/// RadToolBarSplitButton splitButton = new RadToolBarSplitButton("News");
		///
		/// RadToolBar1.Items.Add(splitButton);
		///     </code>
		/// 	<code lang="VB" title="[New Example]">
		/// Dim splitButton As New RadToolBarSplitButton("News")
		///
		/// RadToolBar1.Items.Add(splitButton)
		///     </code>
		/// </example>
		/// <param name="text">
		///     The text of the split button. The <see cref="P:Telerik.Web.UI.RadToolBarItem.Text">Text</see> property is set to the value
		///     of this parameter.
		/// </param>
		// Token: 0x06005AD7 RID: 23255 RVA: 0x001141AF File Offset: 0x001123AF
		public RadToolBarSplitButton(string text)
			: this()
		{
			this.Text = text;
		}

		// Token: 0x17001DF9 RID: 7673
		// (get) Token: 0x06005AD8 RID: 23256 RVA: 0x001141BE File Offset: 0x001123BE
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		RadToolBarItemCollection IRadToolBarItemContainer.Items
		{
			get
			{
				throw new InvalidOperationException("The Items property of the RadToolBarSplitButton is not available. User Buttons instead.");
			}
		}

		/// <summary>
		/// 	Gets a <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see> object that
		/// 	contains the child buttons of the split button.
		/// </summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadToolBarButtonCollection">RadToolBarButtonCollection</see> that contains the
		/// 	child buttons of the split button. By default the collection is empty (the split button has
		/// 	no buttons).
		/// </value>
		/// <remarks>
		/// 	Use the <strong>Buttons</strong> property to access the child buttons of the split button.
		/// 	You can also use the <strong>Buttons</strong> property to manage the children of the
		/// 	current tab. You can add, remove or modify buttons from the <strong>Buttons</strong> collection.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically modify the properties of child buttons.
		///     <code lang="CS">
		/// 		registerPurchaseSplitButton.Buttons[0].Text = "Cache Purchase";
		/// 		registerPurchaseSplitButton.Buttons[0].ImageUrl = "~/ToolBarImages/RegisterCachePurchase.gif";
		///
		/// 		registerPurchaseSplitButton.Buttons[1].Text = "Check Purchase";
		/// 		registerPurchaseSplitButton.Buttons[1].ImageUrl = "~/ToolBarImages/RegisterCheckPurchase.gif";
		///     </code>
		/// 	<code lang="VB">
		/// 		registerPurchaseSplitButton.Buttons[0].Text = "Cache Purchase"
		/// 		registerPurchaseSplitButton.Buttons[0].ImageUrl = "~/ToolBarImages/RegisterCachePurchase.gif"
		///
		/// 		registerPurchaseSplitButton.Buttons[1].Text = "Check Purchase"
		/// 		registerPurchaseSplitButton.Buttons[1].ImageUrl = "~/ToolBarImages/RegisterCheckPurchase.gif"
		///     </code>
		/// </example>
		// Token: 0x17001DFA RID: 7674
		// (get) Token: 0x06005AD9 RID: 23257 RVA: 0x001141CA File Offset: 0x001123CA
		[DefaultValue(null)]
		[MergableProperty(false)]
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public RadToolBarButtonCollection Buttons
		{
			get
			{
				return (RadToolBarButtonCollection)base.Children;
			}
		}

		/// <summary>
		/// Gets or sets the expand direction of the drop down.
		/// </summary>
		/// <value>
		/// The expand direction of the drop down. The
		/// default value is <strong>ToolBarDropDownExpandDirection.Down</strong>.
		/// </value>
		/// <example>
		/// 	<para class="sourcecode">&lt;telerik:RadToolBar id="RadToolBar1" runat="server"&gt;<br />
		///     &lt;Items&gt;<br />
		///     &lt;telerik:RadToolBarDropDown ImageUrl="~/Img/bold.gif"
		///     <strong>ExpandDirection="Up"</strong> Text="Bold" /&gt;<br />
		///     &lt;/Items&gt;<br />
		///     &lt;/telerik:RadToolBar&gt;</para>
		/// </example>
		// Token: 0x17001DFB RID: 7675
		// (get) Token: 0x06005ADA RID: 23258 RVA: 0x001141D7 File Offset: 0x001123D7
		// (set) Token: 0x06005ADB RID: 23259 RVA: 0x001141F8 File Offset: 0x001123F8
		[DefaultValue(ToolBarDropDownExpandDirection.Down)]
		[Description("The expand direction of the drop down.")]
		[Category("Layout")]
		public ToolBarDropDownExpandDirection ExpandDirection
		{
			get
			{
				return (ToolBarDropDownExpandDirection)(this.ViewState["ExpandDirection"] ?? ToolBarDropDownExpandDirection.Down);
			}
			set
			{
				this.ViewState["ExpandDirection"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the width of the dropdown in pixels.
		/// </summary>
		// Token: 0x17001DFC RID: 7676
		// (get) Token: 0x06005ADC RID: 23260 RVA: 0x00114210 File Offset: 0x00112410
		// (set) Token: 0x06005ADD RID: 23261 RVA: 0x00114235 File Offset: 0x00112435
		[DefaultValue(typeof(Unit), "")]
		[Category("Layout")]
		[Bindable(true)]
		public Unit DropDownWidth
		{
			get
			{
				return (Unit)(this.ViewState["DropDownWidth"] ?? Unit.Empty);
			}
			set
			{
				if (value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["DropDownWidth"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the height of the dropdown in pixels.
		/// </summary>
		// Token: 0x17001DFD RID: 7677
		// (get) Token: 0x06005ADE RID: 23262 RVA: 0x0011426A File Offset: 0x0011246A
		// (set) Token: 0x06005ADF RID: 23263 RVA: 0x0011428F File Offset: 0x0011248F
		[DefaultValue(typeof(Unit), "")]
		[Bindable(true)]
		[Category("Layout")]
		public Unit DropDownHeight
		{
			get
			{
				return (Unit)(this.ViewState["DropDownHeight"] ?? Unit.Empty);
			}
			set
			{
				if (value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["DropDownHeight"] = value;
			}
		}

		/// <summary>Gets or sets a value, indicating if the <strong>RadToolBarSplitButton</strong> will
		/// 	use the <strong>DefaultButton</strong> behavior.</summary>
		/// <value>
		/// 	A value, indicating if the <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> wll
		/// 	use the <strong>DefaultButton</strong> behavior. The default value is <strong>true</strong>
		/// </value>
		/// <remarks>
		/// 	<para>Use the <strong>EnableDefaultButton</strong> property to set if
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> will use the <strong>DefaultButton</strong>
		/// 	behavior or not. When the <strong>DefaultButton</strong> behavior is used, the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> properties are ignored and the
		/// 	properties of the last selected button are used instead. Use the <strong>EnableDefaultButton</strong>
		/// 	property in conjunction with the <see cref="P:Telerik.Web.UI.RadToolBarSplitButton.DefaultButtonIndex">DefaultButtonIndex</see> property to
		/// 	specify which of the <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> child buttons will
		/// 	be used when the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> is initially displayed.</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>EnableDefaultButton</strong>
		///     property 
		///     <para>
		/// 		<para class="sourcecode">&lt;telerik:RadToolBar id="RadToolBar1"
		///         runat="server"&gt;<br />
		///         &lt;Items&gt;<br />
		///             &lt;telerik:RadToolBarSplitButton <strong>EnableDefaultButton="true"
		/// 			DefaultButtonIndex="1"&gt;</strong>
		///                 &lt;Buttons&gt;<br />
		/// 	        		&lt;telerik:RadToolBarButton ImageUrl="~/images/red.gif" Text="Red" /&gt;
		/// 	        		&lt;telerik:RadToolBarButton ImageUrl="~/images/green.gif" Text="Green" /&gt;
		/// 	        		&lt;telerik:RadToolBarButton ImageUrl="~/images/blue.gif" Text="Blue" /&gt;
		///                 &lt;/Buttons&gt;<br />
		/// 	        &lt;/telerik:RadToolBarSplitButton&gt;/<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17001DFE RID: 7678
		// (get) Token: 0x06005AE0 RID: 23264 RVA: 0x001142C4 File Offset: 0x001124C4
		// (set) Token: 0x06005AE1 RID: 23265 RVA: 0x001142E5 File Offset: 0x001124E5
		[Description("Gets or sets a value, indicating if the RadToolBarSplitButton will use the DefaultButton behavior.")]
		[Bindable(true)]
		[DefaultValue(true)]
		[Category("Behavior")]
		public bool EnableDefaultButton
		{
			get
			{
				return (bool)(this.ViewState["EnableDefaultButton"] ?? true);
			}
			set
			{
				this.ViewState["EnableDefaultButton"] = value;
			}
		}

		/// <summary>Gets or sets the index of the button which properties will be used by default when the
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarSplitButton.EnableDefaultButton">EnableDefaultButton</see> property set to true.</summary>
		/// <value>
		/// 	The index of the button which properties will be used by default when the
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarSplitButton.EnableDefaultButton">EnableDefaultButton</see> property set to true.
		/// 	The default value is <strong>0</strong>
		/// </value>
		/// <remarks>
		/// 	Use the <strong>DefaultButtonIndex</strong> property to specify the button
		/// which properties <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> will use
		/// when the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> is initially displayed.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <strong>DefaultButtonIndex</strong>
		///     property 
		///     <para>
		/// 		<para class="sourcecode">&lt;telerik:RadToolBar id="RadToolBar1"
		///         runat="server"&gt;<br />
		///         &lt;Items&gt;<br />
		///             &lt;telerik:RadToolBarSplitButton <strong>EnableDefaultButton="true"
		/// 			DefaultButtonIndex="1"&gt;</strong>
		///                 &lt;Buttons&gt;<br />
		/// 	        		&lt;telerik:RadToolBarButton ImageUrl="~/images/red.gif" Text="Red" /&gt;
		/// 	        		&lt;telerik:RadToolBarButton ImageUrl="~/images/green.gif" Text="Green" /&gt;
		/// 	        		&lt;telerik:RadToolBarButton ImageUrl="~/images/blue.gif" Text="Blue" /&gt;
		///                 &lt;/Buttons&gt;<br />
		/// 	        &lt;/telerik:RadToolBarSplitButton&gt;/<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17001DFF RID: 7679
		// (get) Token: 0x06005AE2 RID: 23266 RVA: 0x001142FD File Offset: 0x001124FD
		// (set) Token: 0x06005AE3 RID: 23267 RVA: 0x0011431E File Offset: 0x0011251E
		[DefaultValue(0)]
		[Description("The index of the button which properties will be used by default when the EnableDefaultButton property set to true.")]
		[Bindable(true)]
		[Category("Behavior")]
		public int DefaultButtonIndex
		{
			get
			{
				return (int)(this.ViewState["DefaultButtonIndex"] ?? 0);
			}
			set
			{
				this.ViewState["DefaultButtonIndex"] = value;
			}
		}

		/// <summary>Gets or sets the template for displaying the button.</summary>
		/// <value>
		/// 	<para>A <strong>ITemplate</strong> implemented object that contains the template
		///     for displaying the button. The default value is a null reference (<strong>Nothing</strong> in
		///     Visual Basic), which indicates that this property is not set.</para>
		/// </value>
		/// <example>
		/// 	<para>The following template demonstrates how to add a Calendar control in a certain
		///     ToolBar button.</para>
		/// 	<para>ASPX:</para>
		/// 	<para>&lt;telerik:RadToolBar runat="server" ID="RadToolBar1"&gt;</para>
		/// 	<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 		<para>&lt;Items&gt;</para>
		/// 		<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 			<para>&lt;telerik:RadToolBarDropDown Text="Date"&gt;</para>
		/// 			<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 				<para>&lt;Items&gt;</para>
		/// 				<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 					<para>&lt;ItemTemplate&gt;</para>
		/// 					<blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		/// 						<para>&lt;asp:Calendar runat="server" ID="Calendar1"
		///                            /&gt;</para>
		/// 					</blockquote>
		/// 					<para>&lt;/ItemTemplate&gt;</para>
		/// 				</blockquote>
		/// 				<para>&lt;/Items&gt;</para>
		/// 			</blockquote>
		/// 			<para>&lt;/telerik:RadToolBarDropDown&gt;</para>
		/// 		</blockquote>
		/// 		<para>&lt;/Items&gt;</para>
		/// 	</blockquote>
		/// 	<para>&lt;/telerik:RadToolBar&gt;</para>
		/// </example>
		// Token: 0x17001E00 RID: 7680
		// (get) Token: 0x06005AE4 RID: 23268 RVA: 0x00114336 File Offset: 0x00112536
		// (set) Token: 0x06005AE5 RID: 23269 RVA: 0x0011433E File Offset: 0x0011253E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TemplateContainer(typeof(RadToolBarButton))]
		[Bindable(false)]
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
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

		/// <summary>
		/// Gets or sets a value indicating whether clicking on the button will
		/// postback.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the toolbar split button should postback; otherwise
		///     <strong>false</strong>. By default all the items will postback provided the user
		///     has subscribed to the <see cref="E:Telerik.Web.UI.RadToolBar.ButtonClick">ButtonClick</see> event.
		/// </value>
		/// <remarks>
		///     If you subscribe to the <see cref="E:Telerik.Web.UI.RadToolBar.ButtonClick">ButtonClick</see> all toolbar
		///     buttons will postback. To turn off that behavior you should set the
		///     <strong>PostBack</strong> property to <strong>false</strong>.
		/// </remarks>
		// Token: 0x17001E01 RID: 7681
		// (get) Token: 0x06005AE6 RID: 23270 RVA: 0x00114347 File Offset: 0x00112547
		// (set) Token: 0x06005AE7 RID: 23271 RVA: 0x00114368 File Offset: 0x00112568
		[DefaultValue(true)]
		[Description("Whether the button should postback")]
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

		/// <summary>Gets or sets the value associated with the toolbar split button.</summary>
		/// <value>The value associated with the button. The default value is empty string.</value>
		/// <remarks>
		/// 	<para>Use the <b>Value</b> property to specify or determine the value associated
		///     with the button.</para>
		/// </remarks>
		// Token: 0x17001E02 RID: 7682
		// (get) Token: 0x06005AE8 RID: 23272 RVA: 0x00114380 File Offset: 0x00112580
		// (set) Token: 0x06005AE9 RID: 23273 RVA: 0x00114388 File Offset: 0x00112588
		[Description("The value of the toolbar button")]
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

		/// <summary>Gets or sets the URL to link to when the button is clicked.</summary>
		/// <value>
		/// The URL to link to when the button is clicked. The default value is empty
		/// string.
		/// </value>
		/// <example>
		///     The following example demonstrates how to use the <strong>NavigateUrl</strong>
		///     property 
		///     <para>
		/// 		<para class="sourcecode">&lt;telerik:RadToolBar id="RadToolBar1"
		///         runat="server"&gt;<br />
		///         &lt;Items&gt;<br />
		///             &lt;telerik:RadToolBarSplitButton Text="News" <strong>NavigateUrl="~/News.aspx"</strong>
		///             ImageUrl="~/Img/News.gif"&gt;
		///                 &lt;Buttons&gt;<br />
		/// 	        		&lt;telerik:RadToolBarButton Text="Button1" /&gt;
		///                 &lt;/Buttons&gt;<br />
		/// 	        &lt;/telerik:RadToolBarSplitButton&gt;/<br />
		///             &lt;telerik:RadToolBarButton Text="News" <strong>NavigateUrl="~/News.aspx"</strong>
		///             /&gt;<br />
		///         &lt;telerik:RadToolBarButton Text="External URL"
		///         <strong>NavigateUrl="http://www.example.com"</strong> /&gt;<br />
		///         &lt;/Items&gt;<br />
		///         &lt;/telerik:RadToolBar&gt;</para>
		/// 	</para>
		/// </example>
		/// <remarks>
		/// Use the <strong>NavigateUrl</strong> property to specify the URL to link to when
		/// the button is clicked. Use "~" (tilde) in front of an URL within the same ASP.NET
		/// application. When specifying external URL do not forget the protocol (e.g.
		/// "http://").
		/// </remarks>
		// Token: 0x17001E03 RID: 7683
		// (get) Token: 0x06005AEA RID: 23274 RVA: 0x00114391 File Offset: 0x00112591
		// (set) Token: 0x06005AEB RID: 23275 RVA: 0x001143B1 File Offset: 0x001125B1
		[Category("Navigation")]
		[Editor("Telerik.Web.Design.ControlItemUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[UrlProperty]
		[Description("The URL to which the toolbar button navigates when selected.")]
		[Bindable(true)]
		[DefaultValue("")]
		public string NavigateUrl
		{
			get
			{
				return (string)(this.ViewState["NavigateUrl"] ?? string.Empty);
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the target window or frame to display the Web page content linked to
		/// when the toolbar button is clicked.
		/// </summary>
		/// <value>
		/// 	<para>The target window or frame to load the Web page linked to when the button is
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
		///         Web page linked to when the toolbar button is clicked. The Web page is specified by
		///         setting the <see cref="P:Telerik.Web.UI.RadToolBarSplitButton.NavigateUrl">NavigateUrl</see> property.
		///     </para>
		/// 	<para>If this property is not set, the Web page specified by the
		///     <strong>NavigateUrl</strong> property is loaded in the current window.</para>
		/// </remarks>
		/// <example>
		/// 	<para>The following example demonstrates how to use the <strong>Target</strong>
		///     property</para>
		/// 	<para>ASPX:</para>
		/// 	<para>&lt;telerik:RadToolBar runat="server" ID="RadToolBar1"&gt;</para>
		/// 	<para>&lt;Items&gt;</para>
		///             &lt;telerik:RadToolBarSplitButton Text="News" NavigateUrl="~/News.aspx"
		///             <strong>Target="_blank"</strong> ImageUrl="~/Img/News.gif"&gt;
		///                 &lt;Buttons&gt;<br />
		/// 	        		&lt;telerik:RadToolBarButton Text="Button1" /&gt;
		///                 &lt;/Buttons&gt;<br />
		/// 	        &lt;/telerik:RadToolBarSplitButton&gt;/<br />
		/// 	<para>&lt;/Items&gt;</para>
		/// 	<para>&lt;/telerik:RadToolBar&gt;</para>
		/// </example>
		// Token: 0x17001E04 RID: 7684
		// (get) Token: 0x06005AEC RID: 23276 RVA: 0x001143C4 File Offset: 0x001125C4
		// (set) Token: 0x06005AED RID: 23277 RVA: 0x001143E4 File Offset: 0x001125E4
		[TypeConverter(typeof(TargetConverter))]
		[DefaultValue("")]
		[Category("Navigation")]
		[Description("The navigation target used when the toolbar button is selected.")]
		public string Target
		{
			get
			{
				return (string)(this.ViewState["Target"] ?? string.Empty);
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the command name associated with the toolbar button that is passed to the
		/// 	ItemCommand event of the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> instance.
		/// </summary>
		/// <value>
		/// 	The command name of the toolbar button. The default value is an empty string.
		/// </value>
		// Token: 0x17001E05 RID: 7685
		// (get) Token: 0x06005AEE RID: 23278 RVA: 0x001143F7 File Offset: 0x001125F7
		// (set) Token: 0x06005AEF RID: 23279 RVA: 0x00114417 File Offset: 0x00112617
		[DefaultValue("")]
		[Category("Behavior")]
		public string CommandName
		{
			get
			{
				return (string)(this.ViewState["CommandName"] ?? string.Empty);
			}
			set
			{
				this.ViewState["CommandName"] = value;
			}
		}

		/// <summary>
		/// Gets or sets an optional parameter passed to the Command event of the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> instance along with the associated
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.CommandName">CommandName</see>
		/// </summary>
		/// <value>
		/// 	An optional parameter passed to the Command event of the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> instance along with the associated
		/// 	<see cref="P:Telerik.Web.UI.RadToolBarButton.CommandName">CommandName</see>. The default value is an empty string.
		/// </value>
		// Token: 0x17001E06 RID: 7686
		// (get) Token: 0x06005AF0 RID: 23280 RVA: 0x0011442A File Offset: 0x0011262A
		// (set) Token: 0x06005AF1 RID: 23281 RVA: 0x0011444A File Offset: 0x0011264A
		[DefaultValue("")]
		[Category("Behavior")]
		public string CommandArgument
		{
			get
			{
				return (string)(this.ViewState["CommandArgument"] ?? string.Empty);
			}
			set
			{
				this.ViewState["CommandArgument"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether validation is performed when
		/// the <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> is clicked
		/// </summary>
		/// <value>
		/// 	<strong>true</strong> if validation is performed when the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> is clicked otherwise, <b>false</b>.
		/// 	The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// 	<para>By default, page validation is performed when the button is clicked. Page
		///     validation determines whether the input controls associated with a validation
		///     control on the page all pass the validation rules specified by the validation
		///     control. You can specify or determine whether validation is performed when the button is clicked
		/// 	on both the client and the server by using the <b>CausesValidation</b>
		///     property. To prevent validation from being performed, set the
		///     <b>CausesValidation</b> property to <b>false</b>.</para>
		/// </remarks>
		// Token: 0x17001E07 RID: 7687
		// (get) Token: 0x06005AF2 RID: 23282 RVA: 0x0011445D File Offset: 0x0011265D
		// (set) Token: 0x06005AF3 RID: 23283 RVA: 0x0011447E File Offset: 0x0011267E
		[DefaultValue(true)]
		[Description("Gets or sets if validation is performed when the RadToolBarSplitButton is clicked.")]
		public bool CausesValidation
		{
			get
			{
				return (bool)(this.ViewState["CausesValidation"] ?? true);
			}
			set
			{
				this.ViewState["CausesValidation"] = value;
			}
		}

		/// <summary>
		/// 	<para>Gets or sets the name of the validation group to which the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> belongs.</para>
		/// </summary>
		/// <value>
		/// The name of the validation group to which this <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see>
		/// belongs. The default is an empty string (""), which indicates that this property is not set.
		/// </value>
		/// <remarks>
		///     This property works only when <see cref="P:Telerik.Web.UI.RadToolBarSplitButton.CausesValidation">CausesValidation</see>
		///     is set to true.
		/// </remarks>
		// Token: 0x17001E08 RID: 7688
		// (get) Token: 0x06005AF4 RID: 23284 RVA: 0x00114496 File Offset: 0x00112696
		// (set) Token: 0x06005AF5 RID: 23285 RVA: 0x001144B6 File Offset: 0x001126B6
		[Description("Gets or sets the name of the validation group to which the RadToolBarSplitButton belongs.")]
		[Category("Behavior")]
		[DefaultValue("")]
		public string ValidationGroup
		{
			get
			{
				return (string)(this.ViewState["ValidationGroup"] ?? string.Empty);
			}
			set
			{
				this.ViewState["ValidationGroup"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets the URL of the page to post to from the current page when the
		///     <see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> is clicked.
		/// </summary>
		/// <value>
		/// 	The URL of the Web page to post to from the current page when the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBarSplitButton">RadToolBarSplitButton</see> is clicked. The default value is an empty
		/// 	string (""), which causes the page to post back to itself.
		/// </value>
		// Token: 0x17001E09 RID: 7689
		// (get) Token: 0x06005AF6 RID: 23286 RVA: 0x001144C9 File Offset: 0x001126C9
		// (set) Token: 0x06005AF7 RID: 23287 RVA: 0x001144E9 File Offset: 0x001126E9
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.ControlItemUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Category("Behavior")]
		[UrlProperty("*.aspx")]
		[Description("Gets or sets the URL of the page to post to from the current page.")]
		public string PostBackUrl
		{
			get
			{
				return (string)(this.ViewState["PostBackUrl"] ?? string.Empty);
			}
			set
			{
				this.ViewState["PostBackUrl"] = value;
			}
		}

		// Token: 0x17001E0A RID: 7690
		// (get) Token: 0x06005AF8 RID: 23288 RVA: 0x001144FC File Offset: 0x001126FC
		ControlItemCollection IControlItemContainer.Items
		{
			get
			{
				return base.Children;
			}
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0200094E RID: 2382
		private class LiteSplitButtonRenderer : RadToolBarItem.LiteRenderer
		{
			// Token: 0x17001E0B RID: 7691
			// (get) Token: 0x06005AF9 RID: 23289 RVA: 0x00114504 File Offset: 0x00112704
			private RadToolBarSplitButton Button
			{
				get
				{
					if (this._button == null)
					{
						this._button = (RadToolBarSplitButton)base.Item;
					}
					return this._button;
				}
			}

			// Token: 0x17001E0C RID: 7692
			// (get) Token: 0x06005AFA RID: 23290 RVA: 0x00114528 File Offset: 0x00112728
			private RadToolBarButton DefaultButton
			{
				get
				{
					if (!this._defaultButtonSet)
					{
						if (this.Button.EnableDefaultButton)
						{
							this._defaultButton = this.Button.GetDefaultButton();
							if (this._defaultButton != null)
							{
								this._defaultButton = this._defaultButton.Clone();
							}
						}
						this._defaultButtonSet = true;
					}
					return this._defaultButton;
				}
			}

			// Token: 0x06005AFB RID: 23291 RVA: 0x00114581 File Offset: 0x00112781
			public LiteSplitButtonRenderer(RadToolBarSplitButton splitButton)
				: base(splitButton)
			{
			}

			// Token: 0x06005AFC RID: 23292 RVA: 0x00114594 File Offset: 0x00112794
			public override void AddAttributesToRender(HtmlTextWriter writer)
			{
				string text = ToolBarStyles.Combine(new string[]
				{
					"rtbLI",
					"rtbItem",
					this.Button.OuterCssClass
				});
				string text2;
				if (this.DefaultButton == null)
				{
					text2 = base.GetDisabledClasses();
				}
				else
				{
					this.DefaultButton.Enabled = (this.Button.ToolBar == null || this.Button.ToolBar.Enabled) && this.Button.Enabled;
					text2 = base.GetDisabledClasses(this.DefaultButton);
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text = ToolBarStyles.Combine(new string[] { text, text2 });
				}
				base.SetClassName(writer, text);
				base.AddAttributesToRender(writer);
			}

			// Token: 0x06005AFD RID: 23293 RVA: 0x00114650 File Offset: 0x00112850
			public override void RenderContents(HtmlTextWriter writer)
			{
				string text;
				if (this.Button.ExpandDirection == ToolBarDropDownExpandDirection.Up)
				{
					text = "rtbExpandUp";
				}
				else
				{
					text = "rtbExpandDown";
				}
				if (!this.Button.Height.IsEmpty && this.Button.Height.Type == UnitType.Pixel)
				{
					this.ButtonHeight = (int)this.Button.Height.Value - 6;
				}
				string text2 = string.Empty;
				if (this.DefaultButton == null)
				{
					if ((string.IsNullOrEmpty(this.Button.Text) || this.Button.ShowText == ToolBarShowPosition.OverFlow) && (!string.IsNullOrEmpty(this.Button.ImageUrl) || this.Button.EnableImageSpriteResolved) && this.Button.ShowImage != ToolBarShowPosition.OverFlow)
					{
						text2 = ToolBarStyles.Combine(new string[] { text2, "rtbIconOnly" });
					}
					if (this.Button.EnableDefaultButton)
					{
						this.Button.CssClass = string.Empty;
					}
					this.Button.CssClass = ToolBarStyles.Combine(new string[]
					{
						this.Button.CssClass,
						"rtbButton",
						"rtbSplitButton",
						text,
						base.GetInnerItemElementClass(),
						text2
					});
					this.Button.AddAttributes(writer);
					base.ApplyLinkAttributes(writer);
				}
				else
				{
					bool flag = this.DefaultButton.EnableImageSprite || (this.Button.ToolBar != null && this.Button.ToolBar.EnableImageSprites);
					if ((string.IsNullOrEmpty(this.DefaultButton.Text) || this.Button.ShowText == ToolBarShowPosition.OverFlow) && (!string.IsNullOrEmpty(this.DefaultButton.ImageUrl) || flag) && this.Button.ShowImage != ToolBarShowPosition.OverFlow)
					{
						text2 = ToolBarStyles.Combine(new string[] { text2, "rtbIconOnly" });
					}
					this.DefaultButton.CssClass = ToolBarStyles.Combine(new string[]
					{
						this.DefaultButton.CssClass,
						"rtbButton",
						"rtbSplitButton",
						text,
						base.GetInnerItemElementClass(),
						text2
					});
					this.DefaultButton.AccessKey = this.Button.AccessKey;
					this.DefaultButton.AddAttributes(writer);
					base.ApplyLinkAttributes(writer, this.DefaultButton);
				}
				if (string.IsNullOrEmpty(this.Button.NavigateUrl))
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				else
				{
					writer.RenderBeginTag(HtmlTextWriterTag.A);
				}
				this.RenderLinkContent(writer);
				writer.RenderEndTag();
				if (!this.Button.DesignMode)
				{
					base.RenderDropDown(writer, this.Button.Buttons);
				}
			}

			// Token: 0x06005AFE RID: 23294 RVA: 0x00114920 File Offset: 0x00112B20
			private void RenderLinkContent(HtmlTextWriter writer)
			{
				if (this.ButtonHeight > 0)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Height, this.ButtonHeight + "px");
					writer.AddStyleAttribute("line-height", this.ButtonHeight + "px");
				}
				if (this.ButtonHeight > 0)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "middle");
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "rtbSplBtnActivator");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				if (this.DefaultButton == null)
				{
					base.RenderImageAndTextElements(writer);
				}
				else
				{
					base.RenderImageAndTextElements(writer, this.DefaultButton);
				}
				writer.RenderEndTag();
				base.RenderChevron(writer);
			}

			// Token: 0x040015E6 RID: 5606
			private RadToolBarSplitButton _button;

			// Token: 0x040015E7 RID: 5607
			private int ButtonHeight = -1;

			// Token: 0x040015E8 RID: 5608
			private RadToolBarButton _defaultButton;

			// Token: 0x040015E9 RID: 5609
			private bool _defaultButtonSet;
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0200094F RID: 2383
		private class LiteTemplatedSplitButtonRenderer : RadToolBarItem.LiteRenderer
		{
			// Token: 0x17001E0D RID: 7693
			// (get) Token: 0x06005AFF RID: 23295 RVA: 0x001149C9 File Offset: 0x00112BC9
			private RadToolBarSplitButton Button
			{
				get
				{
					if (this._button == null)
					{
						this._button = (RadToolBarSplitButton)base.Item;
					}
					return this._button;
				}
			}

			// Token: 0x06005B00 RID: 23296 RVA: 0x001149EA File Offset: 0x00112BEA
			public LiteTemplatedSplitButtonRenderer(RadToolBarSplitButton splitButton)
				: base(splitButton)
			{
			}

			// Token: 0x06005B01 RID: 23297 RVA: 0x001149F4 File Offset: 0x00112BF4
			public override void AddAttributesToRender(HtmlTextWriter writer)
			{
				string text = ToolBarStyles.Combine(new string[]
				{
					"rtbItem",
					"rtbSplBtn",
					"rtbSplBtnTemplate",
					this.Button.OuterCssClass
				});
				base.SetClassName(writer, text);
				base.AddAttributesToRender(writer);
			}

			// Token: 0x06005B02 RID: 23298 RVA: 0x00114A44 File Offset: 0x00112C44
			public override void RenderContents(HtmlTextWriter writer)
			{
				this.RenderButtonPart(writer);
				base.RenderChevron(writer);
				base.RenderDropDown(writer, this.Button.Buttons);
			}

			// Token: 0x06005B03 RID: 23299 RVA: 0x00114A66 File Offset: 0x00112C66
			private void RenderButtonPart(HtmlTextWriter writer)
			{
				base.SetClassName(writer, "rtbButton");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				base.SetClassName(writer, "rtbSplBtnActivator");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				this.RenderChildControls(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}

			// Token: 0x06005B04 RID: 23300 RVA: 0x00114AA4 File Offset: 0x00112CA4
			private void RenderChildControls(HtmlTextWriter writer)
			{
				if (this.Button.Controls.IsReadOnly)
				{
					this.Button.RenderChildControls(writer);
					return;
				}
				foreach (object obj in this.Button.Controls)
				{
					Control control = (Control)obj;
					if (!(control is RadToolBarButton))
					{
						control.RenderControl(writer);
					}
				}
			}

			// Token: 0x040015EA RID: 5610
			private RadToolBarSplitButton _button;
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x02000950 RID: 2384
		private class SplitButtonRenderer : RadToolBarItem.Renderer
		{
			// Token: 0x17001E0E RID: 7694
			// (get) Token: 0x06005B05 RID: 23301 RVA: 0x00114B2C File Offset: 0x00112D2C
			private RadToolBarSplitButton Button
			{
				get
				{
					if (this._button == null)
					{
						this._button = (RadToolBarSplitButton)base.Item;
					}
					return this._button;
				}
			}

			// Token: 0x17001E0F RID: 7695
			// (get) Token: 0x06005B06 RID: 23302 RVA: 0x00114B50 File Offset: 0x00112D50
			private RadToolBarButton DefaultButton
			{
				get
				{
					if (!this._defaultButtonSet)
					{
						if (this.Button.EnableDefaultButton)
						{
							this._defaultButton = this.Button.GetDefaultButton();
							if (this._defaultButton != null)
							{
								this._defaultButton = this._defaultButton.Clone();
							}
						}
						this._defaultButtonSet = true;
					}
					return this._defaultButton;
				}
			}

			// Token: 0x06005B07 RID: 23303 RVA: 0x00114BA9 File Offset: 0x00112DA9
			public SplitButtonRenderer(RadToolBarSplitButton splitButton)
				: base(splitButton)
			{
			}

			// Token: 0x06005B08 RID: 23304 RVA: 0x00114BBC File Offset: 0x00112DBC
			public override void AddAttributesToRender(HtmlTextWriter writer)
			{
				string text = ToolBarStyles.Combine(new string[]
				{
					"rtbItem",
					"rtbSplBtn",
					this.Button.OuterCssClass
				});
				string text2;
				if (this.DefaultButton == null)
				{
					text2 = base.GetDisabledClasses();
				}
				else
				{
					this.DefaultButton.Enabled = (this.Button.ToolBar == null || this.Button.ToolBar.Enabled) && this.Button.Enabled;
					text2 = base.GetDisabledClasses(this.DefaultButton);
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text = ToolBarStyles.Combine(new string[] { text, text2 });
				}
				base.SetClassName(writer, text);
				base.AddAttributesToRender(writer);
			}

			// Token: 0x06005B09 RID: 23305 RVA: 0x00114C78 File Offset: 0x00112E78
			public override void RenderContents(HtmlTextWriter writer)
			{
				string text;
				if (this.Button.ExpandDirection == ToolBarDropDownExpandDirection.Up)
				{
					text = "rtbExpandUp";
				}
				else
				{
					text = "rtbExpandDown";
				}
				if (!this.Button.Height.IsEmpty && this.Button.Height.Type == UnitType.Pixel)
				{
					this.ButtonHeight = (int)this.Button.Height.Value - 6;
				}
				string text2 = string.Empty;
				if (this.DefaultButton == null)
				{
					if ((string.IsNullOrEmpty(this.Button.Text) || this.Button.ShowText == ToolBarShowPosition.OverFlow) && (!string.IsNullOrEmpty(this.Button.ImageUrl) || this.Button.EnableImageSpriteResolved))
					{
						text2 = ToolBarStyles.Combine(new string[] { text2, "rtbIconOnly" });
					}
					if (this.Button.EnableDefaultButton)
					{
						this.Button.CssClass = string.Empty;
					}
					this.Button.CssClass = ToolBarStyles.Combine(new string[]
					{
						this.Button.CssClass,
						"rtbWrap",
						text,
						text2
					});
					this.Button.AddAttributes(writer);
					base.ApplyLinkAttributes(writer);
				}
				else
				{
					bool flag = this.DefaultButton.EnableImageSprite || (this.Button.ToolBar != null && this.Button.ToolBar.EnableImageSprites);
					if ((string.IsNullOrEmpty(this.DefaultButton.Text) || this.Button.ShowText == ToolBarShowPosition.OverFlow) && (!string.IsNullOrEmpty(this.DefaultButton.ImageUrl) || flag))
					{
						text2 = ToolBarStyles.Combine(new string[] { text2, "rtbIconOnly" });
					}
					this.DefaultButton.CssClass = ToolBarStyles.Combine(new string[]
					{
						this.DefaultButton.CssClass,
						"rtbWrap",
						text,
						text2
					});
					this.DefaultButton.AddAttributes(writer);
					base.ApplyLinkAttributes(writer, this.DefaultButton);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				this.RenderLinkContent(writer);
				writer.RenderEndTag();
				if (!this.Button.DesignMode)
				{
					base.RenderDropDown(writer, this.Button.Buttons);
				}
			}

			// Token: 0x06005B0A RID: 23306 RVA: 0x00114ED4 File Offset: 0x001130D4
			private void RenderLinkContent(HtmlTextWriter writer)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "rtbOut");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "rtbMid");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				if (this.ButtonHeight > 0)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Height, this.ButtonHeight + "px");
					writer.AddStyleAttribute("line-height", this.ButtonHeight + "px");
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, base.GetInnerItemElementClass());
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				if (this.ButtonHeight > 0)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "middle");
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "rtbSplBtnActivator");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				if (this.DefaultButton == null)
				{
					base.RenderImageAndTextElements(writer);
				}
				else
				{
					base.RenderImageAndTextElements(writer, this.DefaultButton);
				}
				writer.RenderEndTag();
				base.RenderChevron(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}

			// Token: 0x040015EB RID: 5611
			private RadToolBarSplitButton _button;

			// Token: 0x040015EC RID: 5612
			private int ButtonHeight = -1;

			// Token: 0x040015ED RID: 5613
			private RadToolBarButton _defaultButton;

			// Token: 0x040015EE RID: 5614
			private bool _defaultButtonSet;
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x02000951 RID: 2385
		private class TemplatedSplitButtonRenderer : RadToolBarItem.Renderer
		{
			// Token: 0x17001E10 RID: 7696
			// (get) Token: 0x06005B0B RID: 23307 RVA: 0x00114FCF File Offset: 0x001131CF
			private RadToolBarSplitButton Button
			{
				get
				{
					if (this._button == null)
					{
						this._button = (RadToolBarSplitButton)base.Item;
					}
					return this._button;
				}
			}

			// Token: 0x06005B0C RID: 23308 RVA: 0x00114FF0 File Offset: 0x001131F0
			public TemplatedSplitButtonRenderer(RadToolBarSplitButton splitButton)
				: base(splitButton)
			{
			}

			// Token: 0x06005B0D RID: 23309 RVA: 0x00114FFC File Offset: 0x001131FC
			public override void AddAttributesToRender(HtmlTextWriter writer)
			{
				string text = ToolBarStyles.Combine(new string[]
				{
					"rtbItem",
					"rtbSplBtn",
					"rtbSplBtnTemplate",
					this.Button.OuterCssClass
				});
				base.SetClassName(writer, text);
				base.AddAttributesToRender(writer);
			}

			// Token: 0x06005B0E RID: 23310 RVA: 0x0011504C File Offset: 0x0011324C
			public override void RenderContents(HtmlTextWriter writer)
			{
				this.RenderButtonPart(writer);
				base.RenderChevron(writer);
				base.RenderDropDown(writer, this.Button.Buttons);
			}

			// Token: 0x06005B0F RID: 23311 RVA: 0x00115070 File Offset: 0x00113270
			private void RenderButtonPart(HtmlTextWriter writer)
			{
				base.SetClassName(writer, "rtbWrap");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				base.SetClassName(writer, "rtbOut");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				base.SetClassName(writer, "rtbMiddle");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				base.SetClassName(writer, "rtbIn");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				base.SetClassName(writer, "rtbSplBtnActivator");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				this.RenderChildControls(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}

			// Token: 0x06005B10 RID: 23312 RVA: 0x00115108 File Offset: 0x00113308
			private void RenderChildControls(HtmlTextWriter writer)
			{
				if (this.Button.Controls.IsReadOnly)
				{
					this.Button.RenderChildControls(writer);
					return;
				}
				foreach (object obj in this.Button.Controls)
				{
					Control control = (Control)obj;
					if (!(control is RadToolBarButton))
					{
						control.RenderControl(writer);
					}
				}
			}

			// Token: 0x040015EF RID: 5615
			private RadToolBarSplitButton _button;
		}
	}
}

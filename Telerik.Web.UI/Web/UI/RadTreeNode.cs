using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Telerik.Web.UI.TreeView.Renderers;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This Class defiens the RadTreeNode object.
	/// </summary>
	/// <summary>Represents a node in the <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control.</summary>
	/// <remarks>
	/// 	<para>
	/// 		The <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control is made up of nodes. Nodes which are immediate children
	/// 		of the treeview are root nodes. Nodes which are children of root nodes are child nodes.
	/// 	</para>
	/// 	<para>
	/// 		A node usually stores data in two properties, the <see cref="P:Telerik.Web.UI.RadTreeNode.Text">Text</see> property and 
	/// 		the <see cref="P:Telerik.Web.UI.RadTreeNode.Value">Value</see> property. The value of the <see cref="P:Telerik.Web.UI.RadTreeNode.Text">Text</see> property is displayed 
	/// 		in the <b>RadTreeView</b> control, and the <see cref="P:Telerik.Web.UI.RadTreeNode.Value">Value</see> property is used to store additional data.
	/// 	</para>
	/// 	<para>To create tree nodes, use one of the following methods:</para>
	/// 	<list type="bullet">
	/// 		<item>
	/// 			Use declarative syntax to define nodes inline in your page or user control.
	/// 		</item>
	/// 		<item>
	/// 			Use one of the constructors to dynamically create new instances of the
	/// 			<see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class. These nodes can then be added to the
	/// 			<b>Nodes</b> collection of another node or treeview.
	/// 		</item>
	/// 		<item>
	/// 			Data bind the <b>RadTreeView</b> control to a data source.
	/// 		</item>
	/// 	</list>
	/// 	<para>
	///         When the user clicks a tree node, the <b>RadTreeView</b> control can navigate
	///         to a linked Web page, post back to the server or select that node. If the
	///         <see cref="P:Telerik.Web.UI.RadTreeNode.NavigateUrl">NavigateUrl</see> property of a node is set, the
	///         <b>RadTreeView</b> control navigates to the linked page. By default, a linked page
	///         is displayed in the same window or frame. To display the linked content in a different 
	/// 		window or frame, use the <see cref="P:Telerik.Web.UI.RadTreeNode.Target">Target</see> property.
	///     </para>
	/// </remarks>
	// Token: 0x0200129D RID: 4765
	[DefaultProperty("Text")]
	[ToolboxItem(false)]
	[XmlRoot("Node")]
	public class RadTreeNode : NavigationItem, IRadTreeNodeContainer, ICloneable, ITreeNodeBase
	{
		// Token: 0x1700405F RID: 16479
		// (get) Token: 0x0600C74D RID: 51021 RVA: 0x002C67D8 File Offset: 0x002C49D8
		private IList<PropertyDescriptor> ClientPersistedPropertyCache
		{
			get
			{
				if (RadTreeNode._clientPersistPropertiesCache == null)
				{
					PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(RadTreeNode), new Attribute[]
					{
						new ClientPersistedPropertyAttribute()
					});
					RadTreeNode._clientPersistPropertiesCache = new List<PropertyDescriptor>();
					foreach (object obj in properties)
					{
						PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
						RadTreeNode._clientPersistPropertiesCache.Add(propertyDescriptor);
					}
				}
				return RadTreeNode._clientPersistPropertiesCache;
			}
		}

		// Token: 0x17004060 RID: 16480
		// (get) Token: 0x0600C74E RID: 51022 RVA: 0x002C686C File Offset: 0x002C4A6C
		// (set) Token: 0x0600C74F RID: 51023 RVA: 0x002C6874 File Offset: 0x002C4A74
		internal bool SkipLogging
		{
			get
			{
				return this._skipLogging;
			}
			set
			{
				this._skipLogging = value;
			}
		}

		// Token: 0x17004061 RID: 16481
		// (get) Token: 0x0600C750 RID: 51024 RVA: 0x002C687D File Offset: 0x002C4A7D
		protected virtual IRenderer Renderer
		{
			get
			{
				if (this._renderer == null)
				{
					this._renderer = this.CreateNodeRenderer();
				}
				return this._renderer;
			}
		}

		// Token: 0x0600C751 RID: 51025 RVA: 0x002C6899 File Offset: 0x002C4A99
		protected override ControlItemCollection CreateChildItemCollection()
		{
			return new RadTreeNodeCollection(this);
		}

		// Token: 0x17004062 RID: 16482
		// (get) Token: 0x0600C752 RID: 51026 RVA: 0x002C68A4 File Offset: 0x002C4AA4
		protected internal override IDictionary<string, string> PropertyMappings
		{
			get
			{
				return new Dictionary<string, string>
				{
					{ "Href", "NavigateUrl" },
					{ "Image", "ImageUrl" },
					{ "ImageExpanded", "ExpandedImageUrl" }
				};
			}
		}

		// Token: 0x0600C753 RID: 51027 RVA: 0x002C68E8 File Offset: 0x002C4AE8
		protected internal override void SetItemContainer(ControlItemContainer itemContainer)
		{
			base.SetItemContainer(itemContainer);
			if (this._selected)
			{
				this.Selected = true;
				this._selected = false;
			}
			if (this.TreeView.TriStateCheckBoxes)
			{
				this.UpdateCheckedState();
			}
		}

		// Token: 0x0600C754 RID: 51028 RVA: 0x002C691C File Offset: 0x002C4B1C
		protected internal override void LoadFromDictionary(IDictionary<string, object> dictionary)
		{
			foreach (PropertyDescriptor propertyDescriptor in this.ClientPersistedPropertyCache)
			{
				string text = propertyDescriptor.Name[0].ToString().ToLowerInvariant() + propertyDescriptor.Name.Substring(1);
				object obj;
				if (dictionary.TryGetValue(text, out obj) && obj != null)
				{
					if (propertyDescriptor.Name == "CssClass")
					{
						this.CssClass = (string)obj;
					}
					else if (propertyDescriptor.PropertyType.IsEnum)
					{
						this.ViewState[propertyDescriptor.Name] = Enum.Parse(propertyDescriptor.PropertyType, obj.ToString());
					}
					else if (propertyDescriptor.PropertyType == typeof(bool))
					{
						this.ViewState[propertyDescriptor.Name] = Convert.ToBoolean(obj);
					}
					else
					{
						if (propertyDescriptor.Name == "Text")
						{
							obj = HttpUtility.HtmlDecode(obj.ToString());
							if (this.TreeView != null && this.TreeView.EnableNodeTextHtmlEncoding)
							{
								obj = HttpUtility.HtmlDecode(obj.ToString());
							}
						}
						this.ViewState[propertyDescriptor.Name] = obj.ToString();
					}
				}
			}
			if (dictionary.ContainsKey("attributes"))
			{
				IDictionary<string, object> dictionary2 = (IDictionary<string, object>)dictionary["attributes"];
				foreach (string text2 in dictionary2.Keys)
				{
					object obj2 = dictionary2[text2];
					if (obj2 != null)
					{
						base.Attributes[text2] = obj2.ToString();
					}
				}
			}
		}

		// Token: 0x0600C755 RID: 51029 RVA: 0x002C6B24 File Offset: 0x002C4D24
		internal override void PopulateFromDataItem(PropertyDescriptorCache properties, object dataItem, string dataMember, int depth)
		{
			base.PopulateFromDataItem(properties, dataItem, dataMember, depth);
			IHierarchyData hierarchyData = dataItem as IHierarchyData;
			if (hierarchyData != null && string.Equals(hierarchyData.Path, this.TreeView.CurrentSiteMapUrl, StringComparison.OrdinalIgnoreCase))
			{
				this.ExpandParentNodes();
				this.Selected = true;
				this.Expanded = true;
			}
		}

		// Token: 0x0600C756 RID: 51030 RVA: 0x002C6B73 File Offset: 0x002C4D73
		protected internal virtual IRenderer CreateNodeRenderer()
		{
			return RendererFactory.CreateNodeRenderer(this);
		}

		// Token: 0x17004063 RID: 16483
		// (get) Token: 0x0600C757 RID: 51031 RVA: 0x002C6B7B File Offset: 0x002C4D7B
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Li;
			}
		}

		// Token: 0x0600C758 RID: 51032 RVA: 0x002C6B7F File Offset: 0x002C4D7F
		internal void Render(int index, HtmlTextWriter writer)
		{
			(this.Renderer as TreeNodeRenderBase).Render(index, writer);
		}

		// Token: 0x0600C759 RID: 51033 RVA: 0x002C6B93 File Offset: 0x002C4D93
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			this.Renderer.AddAttributesToRender(writer);
		}

		// Token: 0x0600C75A RID: 51034 RVA: 0x002C6BA1 File Offset: 0x002C4DA1
		protected override void RenderContents(HtmlTextWriter writer)
		{
			this.Renderer.RenderContents(writer);
		}

		// Token: 0x0600C75B RID: 51035 RVA: 0x002C6BAF File Offset: 0x002C4DAF
		internal void CallBaseRenderChildren(HtmlTextWriter writer)
		{
			base.RenderChildren(writer);
		}

		// Token: 0x17004064 RID: 16484
		// (get) Token: 0x0600C75C RID: 51036 RVA: 0x002C6BB8 File Offset: 0x002C4DB8
		internal bool ShouldRenderChildren
		{
			get
			{
				return this.HasVisibleChildren && (this.ExpandMode != TreeNodeExpandMode.ServerSideCallBack || this.Expanded);
			}
		}

		// Token: 0x17004065 RID: 16485
		// (get) Token: 0x0600C75D RID: 51037 RVA: 0x002C6BD5 File Offset: 0x002C4DD5
		internal bool HasVisibleChildren
		{
			get
			{
				return base.Children.VisibleItems.Count > 0;
			}
		}

		// Token: 0x17004066 RID: 16486
		// (get) Token: 0x0600C75E RID: 51038 RVA: 0x002C6BEC File Offset: 0x002C4DEC
		internal string CurrentImageUrl
		{
			get
			{
				if ((!this.Enabled || !this.TreeView.IsControlEnabled) && !string.IsNullOrEmpty(this.DisabledImageUrl))
				{
					return this.DisabledImageUrl;
				}
				if (this.Selected && !string.IsNullOrEmpty(this.SelectedImageUrl))
				{
					return this.SelectedImageUrl;
				}
				if (this.Expanded && this.Nodes.Count > 0 && !string.IsNullOrEmpty(this.ExpandedImageUrl))
				{
					return this.ExpandedImageUrl;
				}
				return this.ImageUrl;
			}
		}

		// Token: 0x0600C75F RID: 51039 RVA: 0x002C6C6E File Offset: 0x002C4E6E
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		/// <summary>
		/// Gets the parent <see cref="T:Telerik.Web.UI.IRadTreeNodeContainer">IRadTreeNodeContainer</see>.
		/// </summary>
		/// <value></value>
		// Token: 0x17004067 RID: 16487
		// (get) Token: 0x0600C760 RID: 51040 RVA: 0x002C6C76 File Offset: 0x002C4E76
		// (set) Token: 0x0600C761 RID: 51041 RVA: 0x002C6C7E File Offset: 0x002C4E7E
		[Browsable(false)]
		public IRadTreeNodeContainer Owner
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

		// Token: 0x0600C762 RID: 51042 RVA: 0x002C6CA4 File Offset: 0x002C4EA4
		private static TreeNodeCheckState CalculateCheckedState(RadTreeNode node)
		{
			int count = node.GetChildren<RadTreeNode>((RadTreeNode child) => child.Checkable).Count;
			if (node.Nodes.Count != 0 && count != 0)
			{
				int count2 = node.GetChildren<RadTreeNode>((RadTreeNode child) => child.Checked && child.Checkable).Count;
				TreeNodeCheckState treeNodeCheckState = TreeNodeCheckState.Unchecked;
				if (count2 == count)
				{
					treeNodeCheckState = TreeNodeCheckState.Checked;
				}
				else if (count2 > 0)
				{
					treeNodeCheckState = TreeNodeCheckState.Indeterminate;
				}
				return treeNodeCheckState;
			}
			if (!node.Checked)
			{
				return TreeNodeCheckState.Unchecked;
			}
			return TreeNodeCheckState.Checked;
		}

		// Token: 0x0600C763 RID: 51043 RVA: 0x002C6D30 File Offset: 0x002C4F30
		private void UpdateCheckedState()
		{
			for (RadTreeNode radTreeNode = this.ParentNode; radTreeNode != null; radTreeNode = radTreeNode.ParentNode)
			{
				TreeNodeCheckState treeNodeCheckState = RadTreeNode.CalculateCheckedState(radTreeNode);
				radTreeNode.SetChecked(treeNodeCheckState != TreeNodeCheckState.Unchecked);
			}
		}

		// Token: 0x0600C764 RID: 51044 RVA: 0x002C6D64 File Offset: 0x002C4F64
		private void SetChecked(bool value)
		{
			this.ViewState["Checked"] = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class.</summary>
		/// <remarks>
		///     Use this constructor to create and initialize a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class using default values.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to add node to
		///     <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> controls. 
		///     <code lang="CS">
		/// 		RadTreeNode node = new RadTreeNode();
		/// 		node.Text = "News";
		/// 		node.NavigateUrl = "~/News.aspx";
		///
		/// 		RadTreeView1.Nodes.Add(node);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim node As New RadTreeNode()
		/// 		node.Text = "News"
		/// 		node.NavigateUrl = "~/News.aspx"
		///
		/// 		RadTreeView1.Nodes.Add(node)
		///     </code>
		/// </example>
		// Token: 0x0600C765 RID: 51045 RVA: 0x002C6D7C File Offset: 0x002C4F7C
		public RadTreeNode()
		{
		}

		/// <summary>
		/// 	Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class with the
		/// 	specified text data.
		/// </summary>
		/// <remarks>
		/// 	Use this constructor to create and initialize a new instance of the
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class using the specified text.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to add nodes to
		///     <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> controls. 
		///     <code lang="CS">
		/// 		RadTreeNode node = new RadTreeNode("News");
		///
		/// 		RadTreeView1.Nodes.Add(node);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim node As New RadTreeNode("News")
		///
		/// 		RadTreeView1.Nodes.Add(node)
		///     </code>
		/// </example>
		/// <param name="text">
		///     The text of the node. The <see cref="P:Telerik.Web.UI.RadTreeNode.Text">Text</see> property is set to the value
		///     of this parameter.
		/// </param>
		// Token: 0x0600C766 RID: 51046 RVA: 0x002C6D84 File Offset: 0x002C4F84
		public RadTreeNode(string text)
		{
			this.Text = text;
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class with the
		///     specified text and value.
		/// </summary>
		/// <remarks>
		/// 	Use this constructor to create and initialize a new instance of the
		/// 	<see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class using the specified text and value.
		/// </remarks>
		/// <example>
		///     This example demonstrates how to add nodes to <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see>
		///     controls. 
		///     <code lang="CS">
		/// 		RadTreeNode node = new RadTreeNode("News", "NewsValue");
		///
		/// 		RadTreeView1.Nodes.Add(node);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim node As New RadTreeNode("News", "NewsValue")
		///
		/// 		RadTreeView1.Nodes.Add(node)
		///     </code>
		/// </example>
		/// <param name="text">
		///     The text of the node. The <see cref="P:Telerik.Web.UI.RadTreeNode.Text">Text</see> property is set to the value
		///     of this parameter.
		/// </param>
		/// <param name="value">
		///     The value of the node. The <see cref="P:Telerik.Web.UI.RadTreeNode.Value">Value</see> property is set to the value of this
		///     parameter.
		/// </param>
		// Token: 0x0600C767 RID: 51047 RVA: 0x002C6D93 File Offset: 0x002C4F93
		public RadTreeNode(string text, string value)
			: this(text)
		{
			this.Value = value;
		}

		/// <summary>
		///     Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class with the
		///     specified text, value and URL.
		/// </summary>
		/// <remarks>
		///     Use this constructor to create and initialize a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> class using the specified text, value and URL.
		/// </remarks>
		/// <example>
		///     This example demonstrates how to add nodes to <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see>
		///     controls. 
		///     <code lang="CS">
		/// 		RadTreeNode node = new RadTreeNode("News", "NewsValue", "~/News.aspx");
		///
		/// 		RadTreeView1.Nodes.Add(node);
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim node As New RadTreeNode("News", "NewsValue", "~/News.aspx")
		///
		/// 		RadTreeView1.Nodes.Add(node)
		///     </code>
		/// </example>
		/// <param name="text">
		///     The text of the node. The <see cref="P:Telerik.Web.UI.RadTreeNode.Text">Text</see> property is set to the value
		///     of this parameter.
		/// </param>
		/// <param name="value">
		///     The value of the node. The <see cref="P:Telerik.Web.UI.RadTreeNode.Value">Value</see> property is set to the value of this
		///     parameter.
		/// </param>
		/// <param name="navigateUrl">
		///     The url which the node will navigate to. The
		///     <see cref="P:Telerik.Web.UI.RadTreeNode.NavigateUrl">NavigateUrl</see> property is set to the value of this
		///     parameter.
		/// </param>
		// Token: 0x0600C768 RID: 51048 RVA: 0x002C6DA3 File Offset: 0x002C4FA3
		public RadTreeNode(string text, string value, string navigateUrl)
			: this(text, value)
		{
			this.NavigateUrl = navigateUrl;
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied by default to the node.
		/// </summary>
		/// <remarks>
		/// By default the visual appearance of hovered nodes is defined in the skin CSS
		/// file. You can use the <strong>CssClass</strong> property to specify unique
		/// appearance for the node.
		/// </remarks>
		// Token: 0x17004068 RID: 16488
		// (get) Token: 0x0600C769 RID: 51049 RVA: 0x002C6DB4 File Offset: 0x002C4FB4
		// (set) Token: 0x0600C76A RID: 51050 RVA: 0x002C6DBC File Offset: 0x002C4FBC
		[ClientPersistedProperty]
		[Description("The CSS class of the node")]
		[DefaultValue("")]
		public override string CssClass
		{
			get
			{
				return base.CssClass;
			}
			set
			{
				base.CssClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the tooltip shown for the node when the user hovers it with the mouse
		/// </summary>
		/// <value>
		/// A string representing the tooltip. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	The ToolTip property is also used as the alt attribute of the node image (in case <see cref="P:Telerik.Web.UI.RadTreeNode.ImageUrl" /> is set)
		/// </remarks>
		// Token: 0x17004069 RID: 16489
		// (get) Token: 0x0600C76B RID: 51051 RVA: 0x002C6DC5 File Offset: 0x002C4FC5
		// (set) Token: 0x0600C76C RID: 51052 RVA: 0x002C6DE5 File Offset: 0x002C4FE5
		[ClientPersistedProperty]
		public override string ToolTip
		{
			get
			{
				return (string)(this.ViewState["ToolTip"] ?? "");
			}
			set
			{
				this.ViewState["ToolTip"] = value;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating whether the node is enabled.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if the node is enabled; otherwise <c>false</c>. The default value is <c>true</c>.
		/// </value>
		/// <remarks>
		/// 	Disabled nodes cannot be clicked, or expanded.
		/// </remarks>
		// Token: 0x1700406A RID: 16490
		// (get) Token: 0x0600C76D RID: 51053 RVA: 0x002C6DF8 File Offset: 0x002C4FF8
		// (set) Token: 0x0600C76E RID: 51054 RVA: 0x002C6E19 File Offset: 0x002C5019
		[ClientPersistedProperty]
		[DefaultValue(true)]
		public override bool Enabled
		{
			get
			{
				return (bool)(this.ViewState["Enabled"] ?? true);
			}
			set
			{
				base.Enabled = value;
				this.ViewState["Enabled"] = value;
			}
		}

		/// <summary>
		/// 	Gets a <see cref="T:Telerik.Web.UI.RadTreeNodeCollection" /> object that contains the child nodes of the current RadTreeNode.
		/// </summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadTreeNodeCollection" /> that contains the child nodes of the current RadTreeNode. By default
		/// 	the collection is empty (the node has no children).
		/// </value>
		/// <remarks>
		/// 	Use the <b>Nodes</b> property to access the child nodes of the RadTreeNode. You can also use the <b>Nodes</b> property to
		/// 	manage the child nodes - you can add, remove or modify nodes.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically modify the properties of a child node.
		///     <code lang="CS">
		/// 		RadTreeNode node = RadTreeView1.FindNodeByText("Test");
		/// 		node.Nodes[0].Text = "Example";
		/// 		node.Nodes[0].NavigateUrl = "http://www.example.com";
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim node As RadTreeNode = RadTreeView1.FindNodeByText("Test")
		/// 		node.Nodes(0).Text = "Example"
		/// 		node.Nodes(0).NavigateUrl = "http://www.example.com"
		///     </code>
		/// </example>
		// Token: 0x1700406B RID: 16491
		// (get) Token: 0x0600C76F RID: 51055 RVA: 0x002C6E38 File Offset: 0x002C5038
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Browsable(false)]
		[DefaultValue(null)]
		[MergableProperty(false)]
		public RadTreeNodeCollection Nodes
		{
			get
			{
				return (RadTreeNodeCollection)base.Children;
			}
		}

		/// <summary>Gets the data item that is bound to the node</summary>
		/// <value>
		/// 	An Object that represents the data item that is bound to the node. The default value is null (Nothing in Visual Basic), 
		/// 	which indicates that the node is not bound to any data item. The return value will always be null unless accessed within
		/// 	a <see cref="E:Telerik.Web.UI.RadTreeView.NodeDataBound">NodeDataBound</see> event handler.
		/// </value>
		/// <remarks>
		///     This property is applicable only during data binding. Use it along with the
		///     <see cref="E:Telerik.Web.UI.RadTreeView.NodeDataBound">NodeDataBound</see> event to perform additional
		///     mapping of fields from the data item to <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> properties.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to map fields from the data item to
		///     <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> properties. It assumes the user has subscribed to the
		///     <see cref="E:Telerik.Web.UI.RadTreeView.NodeDataBound">NodeDataBound</see> event. 
		///     <code lang="CS">
		/// 		private void RadTreeView1_NodeDataBound(object sender, Telerik.Web.UI.RadTreeNodeEventArgs e)
		/// 		{
		/// 			e.Node.ImageUrl = "image" + (string)DataBinder.Eval(e.Node.DataItem, "ID") + ".gif";
		/// 			e.Node.NavigateUrl = (string)DataBinder.Eval(e.Node.DataItem, "URL");
		/// 		}
		///     </code>
		/// 	<code lang="VB">
		/// 		Sub RadTreeView1_NodeDataBound(ByVal sender As Object, ByVal e As Telerik.Web.UI.RadTreeNodeEventArgs ) Handles RadTreeView1.NodeDataBound
		/// 			e.Node.ImageUrl = "image" &amp; DataBinder.Eval(e.Node.DataItem, "ID") &amp; ".gif"
		/// 			e.Node.NavigateUrl = CStr(DataBinder.Eval(e.Node.DataItem, "URL"))
		/// 		End Sub
		///     </code>
		/// </example>
		// Token: 0x1700406C RID: 16492
		// (get) Token: 0x0600C770 RID: 51056 RVA: 0x002C6E45 File Offset: 0x002C5045
		// (set) Token: 0x0600C771 RID: 51057 RVA: 0x002C6E4D File Offset: 0x002C504D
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
		/// 	Gets or sets the text displayed for the current node.
		/// </summary>
		/// <value>
		/// 	The text displayed for the node in the <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control. The default is empty string.
		/// </value>
		/// <remarks>
		/// 	Use the <b>Text</b> property to specify or determine the text that is displayed for the node
		/// 	in the <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> control.
		/// </remarks>
		// Token: 0x1700406D RID: 16493
		// (get) Token: 0x0600C772 RID: 51058 RVA: 0x002C6E56 File Offset: 0x002C5056
		// (set) Token: 0x0600C773 RID: 51059 RVA: 0x002C6E5E File Offset: 0x002C505E
		[ClientPersistedProperty]
		[Description("The text of the node")]
		[Localizable(true)]
		[DefaultValue("")]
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
		/// 	Gets or sets custom (user-defined) data associated with the current node.
		/// </summary>
		/// <value>
		/// 	A string representing the user-defined data. The default value is emptry string.
		/// </value>
		/// <remarks>
		/// 	Use the <b>Value</b> property to associate custom data with a <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see> object. 
		/// </remarks>
		// Token: 0x1700406E RID: 16494
		// (get) Token: 0x0600C774 RID: 51060 RVA: 0x002C6E67 File Offset: 0x002C5067
		// (set) Token: 0x0600C775 RID: 51061 RVA: 0x002C6E6F File Offset: 0x002C506F
		[Description("Custom data associated with the node")]
		[Localizable(true)]
		[DefaultValue("")]
		[ClientPersistedProperty]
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
		/// 	Gets or sets the URL to navigate to when the current node is clicked.
		/// </summary>
		/// <value>
		/// 	The URL to navigate to when the node is clicked. The default value is empty string which means that
		/// 	clicking the current node will not navigate.
		/// </value>
		/// <remarks>
		/// 	<para>
		/// 		Setting the <b>NavigateUrl</b> property will disable node selection and as a result the 
		/// 		<see cref="E:Telerik.Web.UI.RadTreeView.NodeClick">NodeClick</see> event won't be raised for the current node.
		/// 	</para>
		/// </remarks>
		// Token: 0x1700406F RID: 16495
		// (get) Token: 0x0600C776 RID: 51062 RVA: 0x002C6E78 File Offset: 0x002C5078
		// (set) Token: 0x0600C777 RID: 51063 RVA: 0x002C6E80 File Offset: 0x002C5080
		[Editor("Telerik.Web.Design.ControlItemUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[ClientPersistedProperty]
		[Localizable(true)]
		[UrlProperty]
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
		/// 	Gets or sets the target window or frame in which to display the Web page content associated with the current node.
		/// </summary>
		/// <value>
		/// 	<para>The target window or frame to load the Web page linked to when the node is
		///     clicked. Values must begin with a letter in the range of a through z (case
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
		/// 		Web page content associated with the current node. The Web page is specified by
		///         the <see cref="P:Telerik.Web.UI.RadTreeNode.NavigateUrl">NavigateUrl</see> property.
		///     </para>
		/// 	<para>
		/// 		If this property is not set, the Web page specified by the
		/// 		<see cref="P:Telerik.Web.UI.RadTreeNode.NavigateUrl">NavigateUrl</see> property is loaded in the current window.
		/// 	</para>
		/// 	<para>
		/// 		The <b>Target</b> property is taken into consideration only when the <see cref="P:Telerik.Web.UI.RadTreeNode.NavigateUrl">NavigateUrl</see> 
		/// 		property is set.
		/// 	</para>
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to use the <b>Target</b> property 
		///     <para>
		/// 		<para class="sourcecode">
		/// 		&lt;telerik:RadTreeView id="RadTreeView1" runat="server"&gt;<br />
		///         &lt;Nodes&gt;<br />
		///         &lt;telerik:RadTreeNode Text="News" NavigateUrl="~/News.aspx"
		///         <strong>Target="_self"</strong> /&gt;<br />
		///         &lt;telerik:RadTreeNode Text="External URL" NavigateUrl="http://www.example.com"
		///         <strong>Target="_blank"</strong> /&gt;<br />
		///         &lt;/Nodes&gt;<br />
		///         &lt;/telerik:RadTreeView&gt;</para>
		/// 	</para>
		/// </example>
		// Token: 0x17004070 RID: 16496
		// (get) Token: 0x0600C778 RID: 51064 RVA: 0x002C6E89 File Offset: 0x002C5089
		// (set) Token: 0x0600C779 RID: 51065 RVA: 0x002C6E91 File Offset: 0x002C5091
		[TypeConverter(typeof(TargetConverter))]
		[Description("The target window or frame")]
		[ClientPersistedProperty]
		[DefaultValue("")]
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
		/// 	Gets or sets the URL to an image which is displayed next to the text of a node.
		/// </summary>
		/// <value>
		/// 	The URL to the image to display for the node. The default value is empty
		/// 	string which means by default no image is displayed.
		/// </value>
		/// <remarks>
		/// 	Use the <b>ImageUrl</b> property to specify a custom image that will be
		/// 	displayed before the text of the current node.
		/// </remarks>
		/// <example>
		/// 	<para>
		/// 		The following example demonstrates how to specify the image to display for
		/// 		the node using the <b>ImageUrl</b> property.
		/// 	</para>
		///     <para class="sourcecode">
		///    		 &lt;telerik:RadTreeView id="RadTreeView1" runat="server"&gt;<br />
		///    		  &lt;Nodes&gt;<br />
		///    		  &lt;telerik:RadTreeNode<strong>ImageUrl="~/Img/inbox.gif"</strong>
		///    		 Text="Index"&gt;&lt;/telerik:RadTreeNode&gt;<br />
		///    		  &lt;telerik:RadTreeNode<strong>ImageUrl="~/Img/outbox.gif"</strong>
		///    		 Text="Outbox"&gt;&lt;/telerik:RadTreeNode&gt;<br />
		///    		  &lt;telerik:RadTreeNode<strong>ImageUrl="~/Img/trash.gif"</strong>
		///    		 Text="Trash"&gt;&lt;/telerik:RadTreeNode&gt;<br />
		///    		  &lt;telerik:RadTreeNode<strong>ImageUrl="~/Img/meetings.gif"</strong>
		///    		 Text="Meetings"&gt;&lt;/telerik:RadTreeNode&gt;<br />
		///    		  &lt;/Nodes&gt;<br />
		///    		 &lt;/telerik:RadTreeView&gt;
		///     </para>
		/// </example>
		// Token: 0x17004071 RID: 16497
		// (get) Token: 0x0600C77A RID: 51066 RVA: 0x002C6E9A File Offset: 0x002C509A
		// (set) Token: 0x0600C77B RID: 51067 RVA: 0x002C6EBA File Offset: 0x002C50BA
		[UrlProperty]
		[Localizable(true)]
		[Description("The URL of the image displayed for the tab.")]
		[ClientPersistedProperty]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[Category("Appearance")]
		[DefaultValue("")]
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
		/// Gets or sets the category of the node.
		/// </summary>
		/// <remarks>
		/// The <c>Category</c> property is similar to the <see cref="P:Telerik.Web.UI.RadTreeNode.Value">Value</see> property. You
		/// can use it to associate custom data with the node.
		/// </remarks>
		/// <example>
		///  This example illustrates how to use the Category property during the <see cref="E:Telerik.Web.UI.RadTreeView.NodeDataBound">NodeDataBound</see> event.
		/// </example>
		/// <code lang="CS">
		/// protected void RadTreeView1_NodeDataBound(object sender, RadTreeNodeEventArgs e)
		/// {
		/// 	//"NodeCategory" is the database column which provides data for the Category property.
		/// 	e.Node.Category = DataBinder.Eval(e.Node.DataItem, "NodeCategory").ToString();
		/// }
		/// </code>
		/// <code lang="VB">
		/// Protected Sub RadTreeView1_NodeDataBound(ByVal sender As Object, ByVal e As RadTreeNodeEventArgs) Handles RadTreeView1.NodeDataBound
		/// 	' "NodeCategory" is the database column which provides data for the Category property.
		/// 	e.Node.Category = DataBinder.Eval(e.Node.DataItem, "NodeCategory")
		/// End Sub
		/// </code>
		// Token: 0x17004072 RID: 16498
		// (get) Token: 0x0600C77C RID: 51068 RVA: 0x002C6ECD File Offset: 0x002C50CD
		// (set) Token: 0x0600C77D RID: 51069 RVA: 0x002C6EED File Offset: 0x002C50ED
		[DefaultValue("")]
		[Description("Specify custom data associated with the node")]
		[ClientPersistedProperty]
		public string Category
		{
			get
			{
				return (string)(this.ViewState["Category"] ?? string.Empty);
			}
			set
			{
				this.ViewState["Category"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied to the node when the mouse hovers it.
		/// </summary>
		/// <remarks>
		/// By default the visual appearance of hovered nodes is defined in the skin CSS
		/// file. You can use the <strong>HoveredCssClass</strong> property to specify unique
		/// appearance for a node when it is hoevered.
		/// </remarks>
		// Token: 0x17004073 RID: 16499
		// (get) Token: 0x0600C77E RID: 51070 RVA: 0x002C6F00 File Offset: 0x002C5100
		// (set) Token: 0x0600C77F RID: 51071 RVA: 0x002C6F20 File Offset: 0x002C5120
		[Description("Applied when the node is hovered")]
		[ClientPersistedProperty]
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
		/// Gets or sets the Cascading Style Sheet (CSS) class applied to the node when it is disabled.
		/// </summary>
		/// <remarks>
		/// By default the visual appearance of disabled nodes is defined in the skin CSS
		/// file. You can use the <strong>DisabledCssClass</strong> property to specify unique
		/// appearance for a node when it is disabled.
		/// </remarks>
		// Token: 0x17004074 RID: 16500
		// (get) Token: 0x0600C780 RID: 51072 RVA: 0x002C6F33 File Offset: 0x002C5133
		// (set) Token: 0x0600C781 RID: 51073 RVA: 0x002C6F53 File Offset: 0x002C5153
		[Category("Appearance")]
		[DefaultValue("")]
		[Description("Applied when the node is disabled")]
		[ClientPersistedProperty]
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
		/// Gets or sets the Cascading Style Sheet (CSS) class applied to the content
		/// wrapper of the node.
		/// </summary>
		/// <remarks>
		/// You can use the <strong>ContentCssClass</strong> property to specify unique
		/// appearance for a node content area and its children. Useful when using 
		/// CSS sprites.
		/// </remarks>
		// Token: 0x17004075 RID: 16501
		// (get) Token: 0x0600C782 RID: 51074 RVA: 0x002C6F66 File Offset: 0x002C5166
		// (set) Token: 0x0600C783 RID: 51075 RVA: 0x002C6F86 File Offset: 0x002C5186
		[Category("Appearance")]
		[DefaultValue("")]
		[Description("Applied to the content wrapper of the node")]
		[ClientPersistedProperty]
		public string ContentCssClass
		{
			get
			{
				return (string)(this.ViewState["ContentCssClass"] ?? string.Empty);
			}
			set
			{
				this.ViewState["ContentCssClass"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the Cascading Style Sheet (CSS) class applied when node is
		/// selected.
		/// </summary>
		/// <remarks>
		/// By default the visual appearance of selected nodes is defined in the skin CSS
		/// file. You can use the <strong>SelectedCssClass</strong> property to specify unique
		/// appearance for a node when it is selected.
		/// </remarks>
		// Token: 0x17004076 RID: 16502
		// (get) Token: 0x0600C784 RID: 51076 RVA: 0x002C6F99 File Offset: 0x002C5199
		// (set) Token: 0x0600C785 RID: 51077 RVA: 0x002C6FB9 File Offset: 0x002C51B9
		[ClientPersistedProperty]
		[Description("Applied when the node is selected")]
		[Category("Appearance")]
		[DefaultValue("")]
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
		/// Gets or sets a value specifying the URL of the image rendered when the node is expanded.
		/// </summary>
		/// <remarks>
		/// If the <c>ExpandedImageUrl</c> property is not set the <see cref="P:Telerik.Web.UI.RadTreeNode.ImageUrl">ImageUrl</see> property will be 
		/// used when the node is expanded.
		/// </remarks>
		// Token: 0x17004077 RID: 16503
		// (get) Token: 0x0600C786 RID: 51078 RVA: 0x002C6FCC File Offset: 0x002C51CC
		// (set) Token: 0x0600C787 RID: 51079 RVA: 0x002C6FEC File Offset: 0x002C51EC
		[Description("The image used when the node is expanded.")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[UrlProperty]
		[ClientPersistedProperty]
		[DefaultValue("")]
		[Category("Appearance")]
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
		/// Gets or sets a value specifying the URL of the image rendered when the node is selected.
		/// </summary>
		/// <remarks>
		/// If the <c>SelectedImageUrl</c> property is not set the <see cref="P:Telerik.Web.UI.RadTreeNode.ImageUrl">ImageUrl</see> property will be 
		/// used when the node is selected.
		/// </remarks>
		// Token: 0x17004078 RID: 16504
		// (get) Token: 0x0600C788 RID: 51080 RVA: 0x002C6FFF File Offset: 0x002C51FF
		// (set) Token: 0x0600C789 RID: 51081 RVA: 0x002C701F File Offset: 0x002C521F
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientPersistedProperty]
		[UrlProperty]
		[Category("Appearance")]
		[Description("The image used when the node is selected.")]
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
		/// Gets or sets a value specifying the URL of the image rendered when the node is hovered with the mouse.
		/// </summary>
		/// <remarks>
		/// If the <c>HoveredImageUrl</c> property is not set the <see cref="P:Telerik.Web.UI.RadTreeNode.ImageUrl">ImageUrl</see> property will be 
		/// used when the node is hovered.
		/// </remarks>
		// Token: 0x17004079 RID: 16505
		// (get) Token: 0x0600C78A RID: 51082 RVA: 0x002C7032 File Offset: 0x002C5232
		// (set) Token: 0x0600C78B RID: 51083 RVA: 0x002C7052 File Offset: 0x002C5252
		[UrlProperty]
		[DefaultValue("")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[ClientPersistedProperty]
		[Category("Appearance")]
		[Description("The image used when the node is hovered.")]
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
		/// Gets or sets a value specifying the URL of the image rendered when the node is disabled.
		/// </summary>
		/// <remarks>
		/// If the <c>DisabledImageUrl</c> property is not set the <see cref="P:Telerik.Web.UI.RadTreeNode.ImageUrl">ImageUrl</see> property will be 
		/// used when the node is disabled.
		/// </remarks>
		// Token: 0x1700407A RID: 16506
		// (get) Token: 0x0600C78C RID: 51084 RVA: 0x002C7065 File Offset: 0x002C5265
		// (set) Token: 0x0600C78D RID: 51085 RVA: 0x002C7085 File Offset: 0x002C5285
		[Description("The image used when the node is hovered.")]
		[Editor("Telerik.Web.Design.ControlItemImageUrlEditor, Telerik.Web.Design, Version=2021.2.616.45, Culture=neutral, PublicKeyToken=121fae78165ba3d4", typeof(UITypeEditor))]
		[DefaultValue("")]
		[Category("Appearance")]
		[UrlProperty]
		[ClientPersistedProperty]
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
		/// Gets the level of the node.
		/// </summary>
		/// <value>
		/// An integer representing the level of the node. Root nodes are level 0 (zero).
		/// </value>
		// Token: 0x1700407B RID: 16507
		// (get) Token: 0x0600C78E RID: 51086 RVA: 0x002C7098 File Offset: 0x002C5298
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Level
		{
			get
			{
				if (this.Owner is RadTreeView)
				{
					return 0;
				}
				return ((RadTreeNode)this.Owner).Level + 1;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see> which the node is part of.
		/// </summary>
		// Token: 0x1700407C RID: 16508
		// (get) Token: 0x0600C78F RID: 51087 RVA: 0x002C70BB File Offset: 0x002C52BB
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public RadTreeView TreeView
		{
			get
			{
				return (RadTreeView)base.Container;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether clicking on the node will
		/// postback.
		/// </summary>
		/// <value>
		/// 	<strong>True</strong> if the node should postback; otherwise
		///     <strong>false</strong>.
		/// </value>
		/// <remarks>
		///     If you subscribe to the <see cref="E:Telerik.Web.UI.RadTreeView.NodeClick">NodeClick</see> all nodes
		///     will postback. To turn off that behavior you can set the
		///     <strong>PostBack</strong> property to <strong>false</strong>.
		/// </remarks>
		// Token: 0x1700407D RID: 16509
		// (get) Token: 0x0600C790 RID: 51088 RVA: 0x002C70C8 File Offset: 0x002C52C8
		// (set) Token: 0x0600C791 RID: 51089 RVA: 0x002C70E9 File Offset: 0x002C52E9
		[ClientPersistedProperty]
		[DefaultValue(true)]
		[Description("Whether the node should postback")]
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

		/// <summary>Gets or sets a value indicating whether the node is expanded.</summary>
		/// <value>
		/// 	<strong>true</strong> if the node is expanded; otherwise,
		/// <strong>false</strong>. The default is <strong>false</strong>.
		/// </value>
		// Token: 0x1700407E RID: 16510
		// (get) Token: 0x0600C792 RID: 51090 RVA: 0x002C7101 File Offset: 0x002C5301
		// (set) Token: 0x0600C793 RID: 51091 RVA: 0x002C7122 File Offset: 0x002C5322
		[Category("Behavior")]
		[Description("The image used when the node is expanded")]
		[DefaultValue(false)]
		public bool Expanded
		{
			get
			{
				return (bool)(this.ViewState["Expanded"] ?? false);
			}
			set
			{
				this.ViewState["Expanded"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the node is checked or not.
		/// </summary>
		/// <value>
		/// <c>True</c> if the node is checked; otherwise <c>false</c>. The default value
		/// is <c>false</c>
		/// </value>
		// Token: 0x1700407F RID: 16511
		// (get) Token: 0x0600C794 RID: 51092 RVA: 0x002C713A File Offset: 0x002C533A
		// (set) Token: 0x0600C795 RID: 51093 RVA: 0x002C715C File Offset: 0x002C535C
		[DefaultValue(false)]
		[Category("Behavior")]
		[Description("Whether the node is checked or not")]
		public bool Checked
		{
			get
			{
				return (bool)(this.ViewState["Checked"] ?? false);
			}
			set
			{
				this.SetChecked(value);
				if (this.TreeView != null && this.TreeView.TriStateCheckBoxes)
				{
					if (this.TreeView.CheckChildNodes)
					{
						foreach (object obj in this.Nodes)
						{
							RadTreeNode radTreeNode = (RadTreeNode)obj;
							radTreeNode.Checked = value;
						}
					}
					this.UpdateCheckedState();
				}
			}
		}

		/// <summary>
		/// Gets the checked state of the tree node
		/// </summary>
		/// <value>
		/// One of the <see cref="T:Telerik.Web.UI.TreeNodeCheckState">TreeNodeExpandMode</see> values.
		/// </value>
		// Token: 0x17004080 RID: 16512
		// (get) Token: 0x0600C796 RID: 51094 RVA: 0x002C71E4 File Offset: 0x002C53E4
		[Browsable(false)]
		public TreeNodeCheckState CheckState
		{
			get
			{
				return RadTreeNode.CalculateCheckedState(this);
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the node is checkable. A checkbox control is rendered
		/// for checkable nodes.
		/// </summary>
		/// <remarks>
		/// If the <see cref="P:Telerik.Web.UI.RadTreeView.CheckBoxes">CheckBoxes</see> property set to <c>true</c>, RadTreeView automatically displays a checkbox next to each node. 
		/// You can set the <c>Checkable</c> property to <c>false</c> for nodes that do not need to display a checkbox.
		/// </remarks>
		// Token: 0x17004081 RID: 16513
		// (get) Token: 0x0600C797 RID: 51095 RVA: 0x002C71EC File Offset: 0x002C53EC
		// (set) Token: 0x0600C798 RID: 51096 RVA: 0x002C720D File Offset: 0x002C540D
		[DefaultValue(true)]
		[Description("Whether the node is checkable or not")]
		[Category("Behavior")]
		[ClientPersistedProperty]
		public bool Checkable
		{
			get
			{
				return (bool)(this.ViewState["Checkable"] ?? true);
			}
			set
			{
				this.ViewState["Checkable"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the node is selected.
		/// </summary>
		/// <value>
		/// <c>True</c> if the node is selected; otherwise <c>false</c>. The default value is
		/// <c>false</c>.
		/// </value>
		/// <remarks>
		/// By default, only one node can be selected. You can enable multiple node selection by setting the
		/// <see cref="P:Telerik.Web.UI.RadTreeView.MultipleSelect">MultipleSelect</see> property of the 
		/// parent RadTreeView to <c>true</c>
		/// </remarks>
		// Token: 0x17004082 RID: 16514
		// (get) Token: 0x0600C799 RID: 51097 RVA: 0x002C7225 File Offset: 0x002C5425
		// (set) Token: 0x0600C79A RID: 51098 RVA: 0x002C7258 File Offset: 0x002C5458
		[Description("Whether the node is selected or not")]
		[DefaultValue(false)]
		[Category("Behavior")]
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
				if (value && this.TreeView != null && !this.TreeView.MultipleSelect)
				{
					this.TreeView.UnselectAllNodes();
				}
				this.ViewState["Selected"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the node can be dragged and dropped.
		/// </summary>
		/// <value>
		/// <c>True</c> if the user is able drag and drop the node; otherwise <c>false</c>.
		/// The default value is <c>true</c>.
		/// </value>
		// Token: 0x17004083 RID: 16515
		// (get) Token: 0x0600C79B RID: 51099 RVA: 0x002C72AE File Offset: 0x002C54AE
		// (set) Token: 0x0600C79C RID: 51100 RVA: 0x002C72CF File Offset: 0x002C54CF
		[ClientPersistedProperty]
		[DefaultValue(true)]
		[Category("Behavior")]
		[Description("Enable/disable dragging this node")]
		public bool AllowDrag
		{
			get
			{
				return (bool)(this.ViewState["AllowDrag"] ?? true);
			}
			set
			{
				this.ViewState["AllowDrag"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the use can drag and drop nodes over this
		/// node.
		/// </summary>
		/// <value>
		/// <c>True</c> if the user is able to drag and drop nodes over this node; otherwise
		/// <c>false</c>. The default value is <c>true</c>.
		/// </value>
		// Token: 0x17004084 RID: 16516
		// (get) Token: 0x0600C79D RID: 51101 RVA: 0x002C72E7 File Offset: 0x002C54E7
		// (set) Token: 0x0600C79E RID: 51102 RVA: 0x002C7308 File Offset: 0x002C5508
		[Description("Enable/disable dropping nodes over this node")]
		[Category("Behavior")]
		[DefaultValue(true)]
		[ClientPersistedProperty]
		public bool AllowDrop
		{
			get
			{
				return (bool)(this.ViewState["AllowDrop"] ?? true);
			}
			set
			{
				this.ViewState["AllowDrop"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the use can edit the text of the node.
		/// </summary>
		/// <value>
		/// <c>True</c> if the node is editable; otherwise <c>false</c>. The default value
		/// is <c>true</c>.
		/// </value>
		// Token: 0x17004085 RID: 16517
		// (get) Token: 0x0600C79F RID: 51103 RVA: 0x002C7320 File Offset: 0x002C5520
		// (set) Token: 0x0600C7A0 RID: 51104 RVA: 0x002C7341 File Offset: 0x002C5541
		[Description("Enable/disable node editing")]
		[ClientPersistedProperty]
		[DefaultValue(true)]
		[Category("Behavior")]
		public bool AllowEdit
		{
			get
			{
				return (bool)(this.ViewState["AllowEdit"] ?? true);
			}
			set
			{
				this.ViewState["AllowEdit"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the expand behavior of the tree node.
		///
		/// When set to ExpandMode.ServerSide the RadTreeView will fire a server event (NodeExpand) so you can populate the node on demand.
		/// </summary>
		/// <value>
		/// On of the <see cref="T:Telerik.Web.UI.TreeNodeExpandMode">TreeNodeExpandMode</see> values. The default value is
		/// <c>ClientSide</c>.
		/// </value>
		// Token: 0x17004086 RID: 16518
		// (get) Token: 0x0600C7A1 RID: 51105 RVA: 0x002C7359 File Offset: 0x002C5559
		// (set) Token: 0x0600C7A2 RID: 51106 RVA: 0x002C737A File Offset: 0x002C557A
		[ClientPersistedProperty]
		[DefaultValue(TreeNodeExpandMode.ClientSide)]
		[Description("The expand behavior of the node")]
		[Category("Behavior")]
		public TreeNodeExpandMode ExpandMode
		{
			get
			{
				return (TreeNodeExpandMode)(this.ViewState["ExpandMode"] ?? TreeNodeExpandMode.ClientSide);
			}
			set
			{
				this.ViewState["ExpandMode"] = value;
			}
		}

		/// <summary>
		/// A Section 508 element
		/// </summary>
		// Token: 0x17004087 RID: 16519
		// (get) Token: 0x0600C7A3 RID: 51107 RVA: 0x002C7392 File Offset: 0x002C5592
		// (set) Token: 0x0600C7A4 RID: 51108 RVA: 0x002C73B2 File Offset: 0x002C55B2
		[DefaultValue("")]
		public string LongDesc
		{
			get
			{
				return (string)(this.ViewState["LongDesc"] ?? string.Empty);
			}
			set
			{
				this.ViewState["LongDesc"] = value;
			}
		}

		/// <summary>
		/// Gets the previous sibling of the node.
		/// Gets the previous node sibling in the tree structure or returns null if this is the first node in the respective node group.
		/// </summary>
		/// <value>
		/// The previous sibling of the node or null (Nothing) if the node is first in its
		/// parent <see cref="T:Telerik.Web.UI.RadTreeNodeCollection">RadTreeNodeCollection</see>.
		/// </value>
		// Token: 0x17004088 RID: 16520
		// (get) Token: 0x0600C7A5 RID: 51109 RVA: 0x002C73C5 File Offset: 0x002C55C5
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public RadTreeNode Prev
		{
			get
			{
				if (this.Owner == null)
				{
					throw new Exception("In order to use Prev/Next you need to add the node to a valid node hierrarchy bound to a RadTreeView");
				}
				if (base.Index > 0)
				{
					return this.Owner.Nodes[base.Index - 1];
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the next sibling of the node.
		/// </summary>
		/// <value>
		/// The next sibling of the node or null (Nothing) if the node is last in its
		/// parent <see cref="T:Telerik.Web.UI.RadTreeNodeCollection">RadTreeNodeCollection</see>.
		/// </value>
		// Token: 0x17004089 RID: 16521
		// (get) Token: 0x0600C7A6 RID: 51110 RVA: 0x002C7400 File Offset: 0x002C5600
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public RadTreeNode Next
		{
			get
			{
				if (this.Owner == null)
				{
					throw new Exception("In order to use Prev/Next you need to add the node to a valid node hierrarchy bound to a RadTreeView");
				}
				if (base.Index < this.Owner.Nodes.Count - 1)
				{
					return this.Owner.Nodes[base.Index + 1];
				}
				return null;
			}
		}

		/// <summary>Gets or sets the template for displaying the node.</summary>
		/// <value>
		/// 	<para>
		///             		An object implementing the <strong>ITemplate</strong> interface. The default value is a null reference 
		///             		(<b>Nothing</b> in Visual Basic), which indicates that this property is not set.
		///             		</para>
		/// 	<para>
		///         To specify common display for all nodes use the <see cref="P:Telerik.Web.UI.RadTreeView.NodeTemplate" /> property of 
		///             			the <see cref="T:Telerik.Web.UI.RadTreeView" /> control.
		///     </para>
		/// </value>
		/// <example>
		/// 	<para>The following template demonstrates how to add a Calendar control in certain
		///     node.</para>
		/// 	<para>ASPX:</para>
		///             		<para>
		///             &lt;telerik: RadTreeView runat="server" ID="RadTreeView1"&gt;
		///    &lt;Nodes&gt;
		///        &lt;telerik:RadTreeNode Text="Root Node" Expanded="True" &gt;
		///            &lt;Nodes&gt;
		///                &lt;telerik:RadTreeNode&gt;
		///                    &lt;NodeTemplate&gt;
		///                        &lt;asp:Calendar ID="Calendar1" runat="server"&gt;&lt;/asp:Calendar&gt;
		///                    &lt;/NodeTemplate&gt;
		///                &lt;/telerik:RadTreeNode&gt;
		///            &lt;/Nodes&gt;
		///        &lt;/telerik:RadTreeNode&gt;
		///    &lt;/Nodes&gt;
		///             &lt;/telerik:RadTreeView&gt;
		///             		</para>
		/// </example>
		// Token: 0x1700408A RID: 16522
		// (get) Token: 0x0600C7A7 RID: 51111 RVA: 0x002C7454 File Offset: 0x002C5654
		// (set) Token: 0x0600C7A8 RID: 51112 RVA: 0x002C745C File Offset: 0x002C565C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Bindable(false)]
		[TemplateContainer(typeof(RadTreeNode))]
		public ITemplate NodeTemplate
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
		/// Gets the full path (location) of the node.
		/// </summary>
		/// <value>
		/// A slash delimited path of the node. The path is constructed based on the <see cref="P:Telerik.Web.UI.RadTreeNode.Text">Text</see> property
		/// of the node and its parents. For example if the Text of the node it "Houston", its parent node is "Texas" and its parent (root) 
		/// is "U.S.A", FullPath will return "U.S.A/Texas/Houston"
		/// </value>
		// Token: 0x1700408B RID: 16523
		// (get) Token: 0x0600C7A9 RID: 51113 RVA: 0x002C7465 File Offset: 0x002C5665
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string FullPath
		{
			get
			{
				return this.GetFullPath("/");
			}
		}

		/// <summary>
		/// Gets the parent node of the current node.
		/// </summary>
		/// <value>
		/// The parent node. If the the node is a root node null (Nothing) is returned.
		/// </value>
		// Token: 0x1700408C RID: 16524
		// (get) Token: 0x0600C7AA RID: 51114 RVA: 0x002C7472 File Offset: 0x002C5672
		[Browsable(false)]
		public RadTreeNode ParentNode
		{
			get
			{
				return this.Owner as RadTreeNode;
			}
		}

		/// <summary>
		/// 	Gets or sets a value indicating the ID of the <see cref="T:Telerik.Web.UI.RadTreeViewContextMenu" /> displayed for the current node.
		/// </summary>
		/// <value>
		/// 	A string representing the ID of the context menu associated with the current node. The default value is empty string.
		/// </value>
		/// <remarks>
		/// 	If the <b>ContextMenuID</b> property is not set the first context menu from the <see cref="P:Telerik.Web.UI.RadTreeView.ContextMenus" /> collection
		/// 	will be used.
		/// </remarks>
		// Token: 0x1700408D RID: 16525
		// (get) Token: 0x0600C7AB RID: 51115 RVA: 0x002C747F File Offset: 0x002C567F
		// (set) Token: 0x0600C7AC RID: 51116 RVA: 0x002C749F File Offset: 0x002C569F
		[Description("Specifies the ID of the RadTreeViewContextMenu that will be displayed when node right-clicked/")]
		[TypeConverter(typeof(TreeNodeContextMenuIDConverter))]
		[ClientPersistedProperty]
		[DefaultValue("")]
		public string ContextMenuID
		{
			get
			{
				return ((string)this.ViewState["ContextMenuID"]) ?? string.Empty;
			}
			set
			{
				this.ViewState["ContextMenuID"] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether a context menu should be displayed for the current node.
		/// </summary>
		/// <value>
		/// 	<c>True</c> if a context menu should be displayed for the current node; otherwise <c>false</c>. The default
		/// 	value is <c>false</c>.
		/// </value>
		/// <remarks>
		/// 	Use the <b>EnableContextMenu</b> property to disable the context menu for particular nodes.
		/// </remarks>
		// Token: 0x1700408E RID: 16526
		// (get) Token: 0x0600C7AD RID: 51117 RVA: 0x002C74B2 File Offset: 0x002C56B2
		// (set) Token: 0x0600C7AE RID: 51118 RVA: 0x002C74D3 File Offset: 0x002C56D3
		[ClientPersistedProperty]
		[DefaultValue(true)]
		[Description("Specifies if context menu will be displayed when this node right-clicked.")]
		public bool EnableContextMenu
		{
			get
			{
				return (bool)(this.ViewState["EnableContextMenu"] ?? true);
			}
			set
			{
				this.ViewState["EnableContextMenu"] = value;
			}
		}

		/// <summary>
		/// Returns the full path (location) of the node delimited by the specified character.
		/// </summary>
		/// <param name="delimiter">The character to use as a delimiter</param>
		/// <returns>Returns the full path of the node delimited by the specified character.</returns>
		// Token: 0x0600C7AF RID: 51119 RVA: 0x002C74EC File Offset: 0x002C56EC
		public string GetFullPath(string delimiter)
		{
			string text = string.Empty;
			Stack stack = new Stack();
			stack.Push(this.Text);
			for (RadTreeNode radTreeNode = this.ParentNode; radTreeNode != null; radTreeNode = radTreeNode.ParentNode)
			{
				stack.Push(radTreeNode.Text);
			}
			foreach (object obj in stack)
			{
				string text2 = (string)obj;
				text = text + text2 + delimiter;
			}
			return text.Substring(0, text.Length - delimiter.Length);
		}

		/// <summary>
		/// Collapses recursively all child nodes of the node.
		/// </summary>
		// Token: 0x0600C7B0 RID: 51120 RVA: 0x002C7594 File Offset: 0x002C5794
		public void CollapseChildNodes()
		{
			foreach (object obj in this.Nodes)
			{
				RadTreeNode radTreeNode = (RadTreeNode)obj;
				radTreeNode.Expanded = false;
				radTreeNode.CollapseChildNodes();
			}
		}

		/// <summary>
		/// Expands all parent nodes of the node.
		/// </summary>
		// Token: 0x0600C7B1 RID: 51121 RVA: 0x002C75F4 File Offset: 0x002C57F4
		public void CollapseParentNodes()
		{
			for (RadTreeNode radTreeNode = this.ParentNode; radTreeNode != null; radTreeNode = radTreeNode.ParentNode)
			{
				radTreeNode.Expanded = false;
			}
		}

		/// <summary>
		/// Inserts a node before the current node.
		/// </summary>
		/// <param name="node">The node to be inserted.</param>
		// Token: 0x0600C7B2 RID: 51122 RVA: 0x002C761B File Offset: 0x002C581B
		public void InsertBefore(RadTreeNode node)
		{
			this.Owner.Nodes.Insert(this.Owner.Nodes.IndexOf(this), node);
		}

		/// <summary>
		/// Inserts a node after the current node.
		/// </summary>
		/// <param name="node">The node to be inserted.</param>
		// Token: 0x0600C7B3 RID: 51123 RVA: 0x002C763F File Offset: 0x002C583F
		public void InsertAfter(RadTreeNode node)
		{
			this.Owner.Nodes.Insert(this.Owner.Nodes.IndexOf(this) + 1, node);
		}

		/// <summary>
		/// Checks if the current node is ancestor of another node.
		/// </summary>
		/// <param name="node">The node to check for.</param>
		/// <returns>
		/// <c>True</c> if the current node is ancestor of the other node; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x0600C7B4 RID: 51124 RVA: 0x002C7668 File Offset: 0x002C5868
		public bool IsAncestorOf(RadTreeNode node)
		{
			for (RadTreeNode radTreeNode = node.ParentNode; radTreeNode != null; radTreeNode = radTreeNode.ParentNode)
			{
				if (radTreeNode == this)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks if the current node is descendant of another node node.
		/// </summary>
		/// <param name="node">The node to check for.</param>
		/// <returns>
		/// <c>True</c> if the current node is descendant of the other node; otherwise <c>false</c>.
		/// </returns>
		// Token: 0x0600C7B5 RID: 51125 RVA: 0x002C768F File Offset: 0x002C588F
		public bool IsDescendantOf(RadTreeNode node)
		{
			return node.IsAncestorOf(this);
		}

		/// <summary>
		/// Toggles Expand/Collapse state of the node.
		/// </summary>
		// Token: 0x0600C7B6 RID: 51126 RVA: 0x002C7698 File Offset: 0x002C5898
		public void Toggle()
		{
			this.Expanded = !this.Expanded;
		}

		/// <summary>
		/// Expands  all child nodes of the node.
		/// </summary>
		// Token: 0x0600C7B7 RID: 51127 RVA: 0x002C76AC File Offset: 0x002C58AC
		public void ExpandChildNodes()
		{
			foreach (object obj in this.Nodes)
			{
				RadTreeNode radTreeNode = (RadTreeNode)obj;
				radTreeNode.Expanded = true;
				radTreeNode.ExpandChildNodes();
			}
		}

		/// <summary>
		/// Expands  all parent nodes of the node.
		/// </summary>
		// Token: 0x0600C7B8 RID: 51128 RVA: 0x002C770C File Offset: 0x002C590C
		public void ExpandParentNodes()
		{
			for (RadTreeNode radTreeNode = this.ParentNode; radTreeNode != null; radTreeNode = radTreeNode.ParentNode)
			{
				radTreeNode.Expanded = true;
			}
		}

		/// <summary>
		/// Removes the node from the Nodes collection of its parent
		/// </summary>
		/// <example>
		/// The following example demonstrates how to remove a node.
		///     <code lang="CS">
		/// 		RadTreeNode node = RadTreeView1.Nodes[0];
		/// 		node.Remove();
		///     </code>
		/// 	<code lang="VB">
		/// 		Dim node As RadTreeNode = RadTreeView1.Nodes(0)
		/// 		node.Remove()
		///     </code>		
		/// </example>
		// Token: 0x0600C7B9 RID: 51129 RVA: 0x002C7733 File Offset: 0x002C5933
		public void Remove()
		{
			if (this.Owner != null)
			{
				this.Owner.Nodes.Remove(this);
			}
		}

		/// <summary>
		/// 	Creates a copy of the current <see cref="T:Telerik.Web.UI.RadTreeNode" /> object.</summary>
		/// <returns>
		/// 	A <see cref="T:Telerik.Web.UI.RadTreeNode" /> which is a copy of the current one.</returns>
		/// <remarks>
		/// 	Use the <strong>Clone</strong> method to create a copy of the current node. All
		/// 	properties of the clone are set to the same values as the current ones. Child nodes are
		/// 	copied as well.
		/// </remarks>
		// Token: 0x0600C7BA RID: 51130 RVA: 0x002C7750 File Offset: 0x002C5950
		public RadTreeNode Clone()
		{
			RadTreeNode radTreeNode = new RadTreeNode();
			foreach (object obj in TypeDescriptor.GetProperties(this))
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				if (!(propertyDescriptor.Name == "ID"))
				{
					if (propertyDescriptor.Name == "Font")
					{
						radTreeNode.Font.CopyFrom(this.Font);
					}
					else if (!propertyDescriptor.IsReadOnly)
					{
						propertyDescriptor.SetValue(radTreeNode, propertyDescriptor.GetValue(this));
					}
				}
			}
			foreach (object obj2 in base.Attributes.Keys)
			{
				string text = (string)obj2;
				radTreeNode.Attributes[text] = base.Attributes[text];
			}
			foreach (object obj3 in this.Nodes)
			{
				RadTreeNode radTreeNode2 = (RadTreeNode)obj3;
				radTreeNode.Nodes.Add(radTreeNode2.Clone());
			}
			return radTreeNode;
		}

		/// <summary>
		/// Checks all child nodes of the current node.
		/// </summary>
		// Token: 0x0600C7BB RID: 51131 RVA: 0x002C78BC File Offset: 0x002C5ABC
		public void CheckChildNodes()
		{
			foreach (object obj in this.Nodes)
			{
				RadTreeNode radTreeNode = (RadTreeNode)obj;
				if (radTreeNode.Checkable)
				{
					radTreeNode.Checked = true;
				}
				radTreeNode.CheckChildNodes();
			}
		}

		/// <summary>
		/// Unchecks all child nodes of the current node.
		/// </summary>
		// Token: 0x0600C7BC RID: 51132 RVA: 0x002C7924 File Offset: 0x002C5B24
		public void UncheckChildNodes()
		{
			foreach (object obj in this.Nodes)
			{
				RadTreeNode radTreeNode = (RadTreeNode)obj;
				if (radTreeNode.Checkable)
				{
					radTreeNode.Checked = false;
				}
				radTreeNode.UncheckChildNodes();
			}
		}

		/// <summary>
		/// Gets a linear list of all nodes in the <strong>RadTreeNode</strong>.
		/// </summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IList`1">IList&lt;RadTreeNode&gt;</see> containing all nodes (from all hierarchy levels).</returns>
		// Token: 0x0600C7BD RID: 51133 RVA: 0x002C798C File Offset: 0x002C5B8C
		public IList<RadTreeNode> GetAllNodes()
		{
			return base.GetAllChildren<RadTreeNode>();
		}

		// Token: 0x0400348A RID: 13450
		[ThreadStatic]
		private static IList<PropertyDescriptor> _clientPersistPropertiesCache;

		// Token: 0x0400348B RID: 13451
		private bool _skipLogging;

		// Token: 0x0400348C RID: 13452
		private IRenderer _renderer;

		// Token: 0x0400348D RID: 13453
		private bool _selected;

		// Token: 0x0400348E RID: 13454
		private IRadTreeNodeContainer _owner;
	}
}

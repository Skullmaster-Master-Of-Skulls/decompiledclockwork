using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a node in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control.</summary>
	// Token: 0x020004F9 RID: 1273
	[ParseChildren(true, "ChildNodes")]
	public class TreeNode : IStateManager, ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> class without text or a value.</summary>
		// Token: 0x06003F57 RID: 16215 RVA: 0x000CB6D6 File Offset: 0x000C98D6
		public TreeNode()
		{
			this._selectDesired = 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> class using the specified owner.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.WebControls.TreeView" /> that will contain the new <see cref="T:System.Web.UI.WebControls.TreeNode" />.</param>
		/// <param name="isRoot">
		///       <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.TreeNode" /> is a root node; otherwise, <see langword="false" />.</param>
		// Token: 0x06003F58 RID: 16216 RVA: 0x000CB6ED File Offset: 0x000C98ED
		protected internal TreeNode(TreeView owner, bool isRoot)
			: this()
		{
			this._owner = owner;
			this._isRoot = isRoot;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> class using the specified text.</summary>
		/// <param name="text">The text that is displayed in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control for the node. </param>
		// Token: 0x06003F59 RID: 16217 RVA: 0x000CB703 File Offset: 0x000C9903
		public TreeNode(string text)
			: this(text, null, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> class using the specified text and value.</summary>
		/// <param name="text">The text that is displayed in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control for the node. </param>
		/// <param name="value">The supplemental data associated with the node, such as data used for handling postback events. </param>
		// Token: 0x06003F5A RID: 16218 RVA: 0x000CB710 File Offset: 0x000C9910
		public TreeNode(string text, string value)
			: this(text, value, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> class using the specified text, value, and image URL.</summary>
		/// <param name="text">The text that is displayed in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control for the node. </param>
		/// <param name="value">The supplemental data associated with the node, such as data used for handling postback events. </param>
		/// <param name="imageUrl">The URL to an image that is displayed next to the node. </param>
		// Token: 0x06003F5B RID: 16219 RVA: 0x000CB71D File Offset: 0x000C991D
		public TreeNode(string text, string value, string imageUrl)
			: this(text, value, imageUrl, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> class using the specified text, value, image URL, navigation URL, and target.</summary>
		/// <param name="text">The text that is displayed in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control for the node. </param>
		/// <param name="value">The supplemental data associated with the node, such as data used for handling postback events. </param>
		/// <param name="imageUrl">The URL to an image that is displayed next to the node. </param>
		/// <param name="navigateUrl">The URL to link to when the node is clicked. </param>
		/// <param name="target">The target window or frame in which to display the Web page content linked to when the node is clicked. </param>
		// Token: 0x06003F5C RID: 16220 RVA: 0x000CB72C File Offset: 0x000C992C
		public TreeNode(string text, string value, string imageUrl, string navigateUrl, string target)
			: this()
		{
			if (text != null)
			{
				this.Text = text;
			}
			if (value != null)
			{
				this.Value = value;
			}
			if (!string.IsNullOrEmpty(imageUrl))
			{
				this.ImageUrl = imageUrl;
			}
			if (!string.IsNullOrEmpty(navigateUrl))
			{
				this.NavigateUrl = navigateUrl;
			}
			if (!string.IsNullOrEmpty(target))
			{
				this.Target = target;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the node's check box is selected.</summary>
		/// <returns>
		///     <see langword="true" /> if the node's check box is selected; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06003F5D RID: 16221 RVA: 0x000CB784 File Offset: 0x000C9984
		// (set) Token: 0x06003F5E RID: 16222 RVA: 0x000CB7AD File Offset: 0x000C99AD
		[DefaultValue(false)]
		[WebSysDescription("TreeNode_Checked")]
		public bool Checked
		{
			get
			{
				object obj = this.ViewState["Checked"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Checked"] = value;
				this.NotifyOwnerChecked();
			}
		}

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06003F5F RID: 16223 RVA: 0x000CB7CB File Offset: 0x000C99CB
		internal bool CheckedSet
		{
			get
			{
				return this.ViewState["Checked"] != null;
			}
		}

		/// <summary>Gets a value that indicates whether the node was created through data binding.</summary>
		/// <returns>
		///     <see langword="true" /> if the node was created through data binding; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06003F60 RID: 16224 RVA: 0x000CB7E0 File Offset: 0x000C99E0
		[Browsable(false)]
		[DefaultValue(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool DataBound
		{
			get
			{
				object obj = this.ViewState["DataBound"];
				return obj != null && (bool)obj;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> collection that contains the first-level child nodes of the current node.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TreeNodeCollection" /> that contains the first-level child nodes of the current node.</returns>
		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06003F61 RID: 16225 RVA: 0x000CB809 File Offset: 0x000C9A09
		[Browsable(false)]
		[DefaultValue(null)]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public TreeNodeCollection ChildNodes
		{
			get
			{
				if (this._childNodes == null)
				{
					this._childNodes = new TreeNodeCollection(this);
				}
				return this._childNodes;
			}
		}

		/// <summary>Gets the path to the data bound to the node.</summary>
		/// <returns>The path to the data bound to the node. This value comes from the hierarchical data source control to which the <see cref="T:System.Web.UI.WebControls.TreeView" /> control is bound. The default value is an empty string ("").</returns>
		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x06003F62 RID: 16226 RVA: 0x000CB828 File Offset: 0x000C9A28
		[Browsable(false)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DataPath
		{
			get
			{
				string text = (string)this.ViewState["DataPath"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
		}

		/// <summary>Gets the depth of the node.</summary>
		/// <returns>The depth of the node.</returns>
		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x06003F63 RID: 16227 RVA: 0x000CB858 File Offset: 0x000C9A58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Depth
		{
			get
			{
				if (this._depth == -2)
				{
					if (this._isRoot)
					{
						return -1;
					}
					if (this.Parent != null)
					{
						this._depth = this.Parent.Depth + 1;
					}
					else
					{
						if (this._owner == null)
						{
							return 0;
						}
						this._depth = this.InternalValuePath.Split(new char[] { '\\' }).Length - 1;
					}
				}
				return this._depth;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the node is expanded.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is expanded, <see langword="false" /> if the node is not expanded, or <see langword="null" />.</returns>
		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06003F64 RID: 16228 RVA: 0x000CB8C8 File Offset: 0x000C9AC8
		// (set) Token: 0x06003F65 RID: 16229 RVA: 0x000CB8FC File Offset: 0x000C9AFC
		[DefaultValue(typeof(bool?), "")]
		[WebSysDescription("TreeNode_Expanded")]
		public bool? Expanded
		{
			get
			{
				object obj = this.ViewState["Expanded"];
				if (obj == null)
				{
					return null;
				}
				return (bool?)obj;
			}
			set
			{
				bool? expanded = this.Expanded;
				this.ViewState["Expanded"] = value;
				bool? flag = value;
				bool? flag2 = expanded;
				if (!((flag.GetValueOrDefault() == flag2.GetValueOrDefault()) & (flag != null == (flag2 != null))))
				{
					if (this._owner != null && this._owner.DesignMode)
					{
						return;
					}
					flag2 = value;
					bool flag3 = true;
					if ((flag2.GetValueOrDefault() == flag3) & (flag2 != null))
					{
						if (this.PopulateOnDemand)
						{
							if (this._owner == null)
							{
								this._populateDesired = true;
							}
							else if (!this._owner.LoadingNodeState)
							{
								this.Populate();
							}
						}
						if (this._owner != null)
						{
							this._owner.RaiseTreeNodeExpanded(this);
							return;
						}
					}
					else
					{
						flag2 = value;
						flag3 = false;
						if ((flag2.GetValueOrDefault() == flag3) & (flag2 != null))
						{
							flag2 = expanded;
							flag3 = true;
							if (((flag2.GetValueOrDefault() == flag3) & (flag2 != null)) && this.ChildNodes.Count > 0 && this._owner != null)
							{
								this._owner.RaiseTreeNodeCollapsed(this);
							}
						}
					}
				}
			}
		}

		/// <summary>Gets the data item that is bound to the control.</summary>
		/// <returns>A <see cref="T:System.Object" /> that represents the data item that is bound to the control. The default value is <see langword="null" />, which indicates that the node is not bound to any data item.</returns>
		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06003F66 RID: 16230 RVA: 0x000CBA11 File Offset: 0x000C9C11
		[Browsable(false)]
		[DefaultValue(null)]
		public object DataItem
		{
			get
			{
				return this._dataItem;
			}
		}

		/// <summary>Gets or sets the ToolTip text for the image displayed next to a node.</summary>
		/// <returns>The ToolTip text for the image displayed next to a node. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06003F67 RID: 16231 RVA: 0x000CBA1C File Offset: 0x000C9C1C
		// (set) Token: 0x06003F68 RID: 16232 RVA: 0x000CBA49 File Offset: 0x000C9C49
		[DefaultValue("")]
		[Localizable(true)]
		[WebSysDescription("TreeNode_ImageToolTip")]
		public string ImageToolTip
		{
			get
			{
				string text = (string)this.ViewState["ImageToolTip"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ImageToolTip"] = value;
			}
		}

		/// <summary>Gets or sets the URL to an image that is displayed next to the node.</summary>
		/// <returns>The URL to a custom image that is displayed next to the node. The default value is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06003F69 RID: 16233 RVA: 0x000CBA5C File Offset: 0x000C9C5C
		// (set) Token: 0x06003F6A RID: 16234 RVA: 0x000CBA89 File Offset: 0x000C9C89
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("TreeNode_ImageUrl")]
		public string ImageUrl
		{
			get
			{
				string text = (string)this.ViewState["ImageUrl"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06003F6B RID: 16235 RVA: 0x000CBA9C File Offset: 0x000C9C9C
		// (set) Token: 0x06003F6C RID: 16236 RVA: 0x000CBAA4 File Offset: 0x000C9CA4
		internal int Index
		{
			get
			{
				return this._index;
			}
			set
			{
				this._index = value;
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x06003F6D RID: 16237 RVA: 0x000CBAB0 File Offset: 0x000C9CB0
		internal string InternalValuePath
		{
			get
			{
				if (this._internalValuePath != null)
				{
					return this._internalValuePath;
				}
				if (this._parent != null)
				{
					List<string> list = new List<string>();
					list.Add(TreeView.Escape(this.Value));
					TreeNode treeNode = this._parent;
					while (treeNode != null && !treeNode._isRoot)
					{
						if (treeNode._internalValuePath != null)
						{
							list.Add(treeNode._internalValuePath);
							break;
						}
						list.Add(TreeView.Escape(treeNode.Value));
						treeNode = treeNode._parent;
					}
					list.Reverse();
					this._internalValuePath = string.Join('\\'.ToString(), list.ToArray());
					return this._internalValuePath;
				}
				return string.Empty;
			}
		}

		/// <summary>Gets or sets the URL to navigate to when the node is clicked.</summary>
		/// <returns>The URL to navigate to when the node is clicked. The default value is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x06003F6E RID: 16238 RVA: 0x000CBB60 File Offset: 0x000C9D60
		// (set) Token: 0x06003F6F RID: 16239 RVA: 0x000CBB8D File Offset: 0x000C9D8D
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("TreeNode_NavigateUrl")]
		public string NavigateUrl
		{
			get
			{
				string text = (string)this.ViewState["NavigateUrl"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x06003F70 RID: 16240 RVA: 0x000CBBA0 File Offset: 0x000C9DA0
		internal TreeView Owner
		{
			get
			{
				return this._owner;
			}
		}

		/// <summary>Gets the parent node of the current node.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TreeNode" /> that represents the parent node of the current node.</returns>
		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06003F71 RID: 16241 RVA: 0x000CBBA8 File Offset: 0x000C9DA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TreeNode Parent
		{
			get
			{
				if (this._parent == null || this._parent._isRoot)
				{
					return null;
				}
				return this._parent;
			}
		}

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06003F72 RID: 16242 RVA: 0x000CBBC8 File Offset: 0x000C9DC8
		// (set) Token: 0x06003F73 RID: 16243 RVA: 0x000CBBF1 File Offset: 0x000C9DF1
		internal bool Populated
		{
			get
			{
				object obj = this.ViewState["Populated"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["Populated"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the node is populated dynamically.</summary>
		/// <returns>
		///     <see langword="true" /> to populate the node dynamically; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x06003F74 RID: 16244 RVA: 0x000CBC0C File Offset: 0x000C9E0C
		// (set) Token: 0x06003F75 RID: 16245 RVA: 0x000CBC38 File Offset: 0x000C9E38
		[DefaultValue(false)]
		[WebSysDescription("TreeNode_PopulateOnDemand")]
		public bool PopulateOnDemand
		{
			get
			{
				object obj = this.ViewState["PopulateOnDemand"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["PopulateOnDemand"] = value;
				if (value)
				{
					bool? expanded = this.Expanded;
					bool flag = true;
					if ((expanded.GetValueOrDefault() == flag) & (expanded != null))
					{
						this.Expanded = null;
					}
				}
			}
		}

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x06003F76 RID: 16246 RVA: 0x000CBC8C File Offset: 0x000C9E8C
		// (set) Token: 0x06003F77 RID: 16247 RVA: 0x000CBCB5 File Offset: 0x000C9EB5
		[DefaultValue(false)]
		internal bool PreserveChecked
		{
			get
			{
				object obj = this.ViewState["PreserveChecked"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["PreserveChecked"] = value;
			}
		}

		/// <summary>Gets or sets the event or events to raise when a node is selected.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TreeNodeSelectAction" /> values. The default is <see langword="TreeNodeSelectAction.Select" />.</returns>
		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x06003F78 RID: 16248 RVA: 0x000CBCD0 File Offset: 0x000C9ED0
		// (set) Token: 0x06003F79 RID: 16249 RVA: 0x000CBCF9 File Offset: 0x000C9EF9
		[DefaultValue(TreeNodeSelectAction.Select)]
		[WebSysDescription("TreeNode_SelectAction")]
		public TreeNodeSelectAction SelectAction
		{
			get
			{
				object obj = this.ViewState["SelectAction"];
				if (obj == null)
				{
					return TreeNodeSelectAction.Select;
				}
				return (TreeNodeSelectAction)obj;
			}
			set
			{
				this.ViewState["SelectAction"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the node is selected.</summary>
		/// <returns>
		///     <see langword="true" /> if the node is selected; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x06003F7A RID: 16250 RVA: 0x000CBD14 File Offset: 0x000C9F14
		// (set) Token: 0x06003F7B RID: 16251 RVA: 0x000CBD40 File Offset: 0x000C9F40
		[DefaultValue(false)]
		[WebSysDescription("TreeNode_Selected")]
		public bool Selected
		{
			get
			{
				object obj = this.ViewState["Selected"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.SetSelected(value);
				if (this._owner == null)
				{
					this._selectDesired = (value ? 1 : (-1));
					return;
				}
				if (value)
				{
					this._owner.SetSelectedNode(this);
					return;
				}
				if (this == this._owner.SelectedNode)
				{
					this._owner.SetSelectedNode(null);
				}
			}
		}

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06003F7C RID: 16252 RVA: 0x000CBD94 File Offset: 0x000C9F94
		internal string SelectID
		{
			get
			{
				if (this._owner.ShowExpandCollapse)
				{
					return this._owner.CreateNodeTextId(this.Index);
				}
				return this._owner.CreateNodeId(this.Index);
			}
		}

		/// <summary>Gets or sets a value that indicates whether a check box is displayed next to the node.</summary>
		/// <returns>
		///     <see langword="true" /> to display the check box; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06003F7D RID: 16253 RVA: 0x000CBDC8 File Offset: 0x000C9FC8
		// (set) Token: 0x06003F7E RID: 16254 RVA: 0x000CBDF9 File Offset: 0x000C9FF9
		[DefaultValue(typeof(bool?), "")]
		[WebSysDescription("TreeNode_ShowCheckBox")]
		public bool? ShowCheckBox
		{
			get
			{
				object obj = this.ViewState["ShowCheckBox"];
				if (obj == null)
				{
					return null;
				}
				return (bool?)obj;
			}
			set
			{
				this.ViewState["ShowCheckBox"] = value;
			}
		}

		/// <summary>Gets or sets the target window or frame in which to display the Web page content associated with a node.</summary>
		/// <returns>The target window or frame in which to display the linked Web page content. Values must begin with a letter in the range of A through Z (case-insensitive), except for certain special values that begin with an underscore, as shown in the following table.Target value Description 
		///             <see langword="_blank" />
		///           Renders the content in a new window without frames. 
		///             <see langword="_parent" />
		///           Renders the content in the immediate frameset parent. 
		///             <see langword="_search" />
		///           Renders the content in the search pane.
		///             <see langword="_self" />
		///           Renders the content in the frame with focus. 
		///             <see langword="_top" />
		///           Renders the content in the full window without frames. Check your browser documentation to determine whether the <see langword="_search" /> value is supported. For example, Microsoft Internet Explorer 5.0 and later support the <see langword="_search" /> target value.The default value is an empty string (""), which refreshes the window or frame with focus.</returns>
		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06003F7F RID: 16255 RVA: 0x000CBE14 File Offset: 0x000CA014
		// (set) Token: 0x06003F80 RID: 16256 RVA: 0x000CBE41 File Offset: 0x000CA041
		[DefaultValue("")]
		[WebSysDescription("TreeNode_Target")]
		public string Target
		{
			get
			{
				string text = (string)this.ViewState["Target"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		/// <summary>Gets or sets the text displayed for the node in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control.</summary>
		/// <returns>The text displayed for the node in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control. The default is an empty string ("").</returns>
		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x06003F81 RID: 16257 RVA: 0x000CBE54 File Offset: 0x000CA054
		// (set) Token: 0x06003F82 RID: 16258 RVA: 0x000CBE9A File Offset: 0x000CA09A
		[DefaultValue("")]
		[Localizable(true)]
		[WebSysDescription("TreeNode_Text")]
		public string Text
		{
			get
			{
				string text = (string)this.ViewState["Text"];
				if (text == null)
				{
					text = (string)this.ViewState["Value"];
					if (text == null)
					{
						return string.Empty;
					}
				}
				return text;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		/// <summary>Gets or sets the ToolTip text for the node.</summary>
		/// <returns>The ToolTip text for the node. The default is an empty string ("").</returns>
		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x06003F83 RID: 16259 RVA: 0x000CBEB0 File Offset: 0x000CA0B0
		// (set) Token: 0x06003F84 RID: 16260 RVA: 0x000CBEDD File Offset: 0x000CA0DD
		[DefaultValue("")]
		[Localizable(true)]
		[WebSysDescription("TreeNode_ToolTip")]
		public string ToolTip
		{
			get
			{
				string text = (string)this.ViewState["ToolTip"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ToolTip"] = value;
			}
		}

		/// <summary>Gets or sets a non-displayed value used to store any additional data about the node, such as data used for handling postback events.</summary>
		/// <returns>Supplemental data about the node that is not displayed. The default value is an empty string ("").</returns>
		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x06003F85 RID: 16261 RVA: 0x000CBEF0 File Offset: 0x000CA0F0
		// (set) Token: 0x06003F86 RID: 16262 RVA: 0x000CBF36 File Offset: 0x000CA136
		[DefaultValue("")]
		[Localizable(true)]
		[WebSysDescription("TreeNode_Value")]
		public string Value
		{
			get
			{
				string text = (string)this.ViewState["Value"];
				if (text == null)
				{
					text = (string)this.ViewState["Text"];
					if (text == null)
					{
						return string.Empty;
					}
				}
				return text;
			}
			set
			{
				this.ViewState["Value"] = value;
				this.ResetValuePathRecursive();
			}
		}

		/// <summary>Gets the path from the root node to the current node.</summary>
		/// <returns>A delimiter-separated list of node values that form a path from the root node to the current node.</returns>
		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x06003F87 RID: 16263 RVA: 0x000CBF50 File Offset: 0x000CA150
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string ValuePath
		{
			get
			{
				if (this._valuePath != null)
				{
					return this._valuePath;
				}
				if (this._parent != null)
				{
					string valuePath = this._parent.ValuePath;
					this._valuePath = ((valuePath.Length == 0 && this._parent.Depth == -1) ? this.Value : (valuePath + this._owner.PathSeparator.ToString() + this.Value));
					return this._valuePath;
				}
				if (this.Owner != null && !string.IsNullOrEmpty(this.InternalValuePath))
				{
					string[] array = this.InternalValuePath.Split(new char[] { '\\' });
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = TreeView.UnEscape(array[i]);
					}
					this._valuePath = string.Join(this.Owner.PathSeparator.ToString(), array);
					return this._valuePath;
				}
				return string.Empty;
			}
		}

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06003F88 RID: 16264 RVA: 0x000CC03A File Offset: 0x000CA23A
		private StateBag ViewState
		{
			get
			{
				if (this._viewState == null)
				{
					this._viewState = new StateBag();
					if (this._isTrackingViewState)
					{
						((IStateManager)this._viewState).TrackViewState();
					}
				}
				return this._viewState;
			}
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x000CC068 File Offset: 0x000CA268
		private void ApplyAttributeList(HtmlTextWriter writer, ArrayList list)
		{
			for (int i = 0; i < list.Count; i += 2)
			{
				object obj = list[i];
				if (obj is string)
				{
					writer.AddAttribute((string)obj, (string)list[i + 1]);
				}
				else
				{
					writer.AddAttribute((HtmlTextWriterAttribute)obj, (string)list[i + 1]);
				}
			}
		}

		/// <summary>Collapses the current tree node.</summary>
		// Token: 0x06003F8A RID: 16266 RVA: 0x000CC0CC File Offset: 0x000CA2CC
		public void Collapse()
		{
			this.Expanded = new bool?(false);
		}

		/// <summary>Collapses the current node and all its child nodes.</summary>
		// Token: 0x06003F8B RID: 16267 RVA: 0x000CC0DA File Offset: 0x000CA2DA
		public void CollapseAll()
		{
			this.SetExpandedRecursive(false);
		}

		/// <summary>Expands the current tree node.</summary>
		// Token: 0x06003F8C RID: 16268 RVA: 0x000CC0E3 File Offset: 0x000CA2E3
		public void Expand()
		{
			this.Expanded = new bool?(true);
		}

		/// <summary>Expands the current node and all its child nodes.</summary>
		// Token: 0x06003F8D RID: 16269 RVA: 0x000CC0F1 File Offset: 0x000CA2F1
		public void ExpandAll()
		{
			this.SetExpandedRecursive(true);
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x000CC0FA File Offset: 0x000CA2FA
		internal TreeNode GetParentInternal()
		{
			return this._parent;
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x000CC104 File Offset: 0x000CA304
		private string GetPopulateNodeAttribute(HtmlTextWriter writer, string myId, string selectId, string selectImageId, string lineType, int depth, bool[] isLast)
		{
			string text = string.Empty;
			if (this._parentIsLast == null)
			{
				char[] array = new char[depth + 1];
				for (int i = 0; i < depth + 1; i++)
				{
					if (isLast[i])
					{
						array[i] = 't';
					}
					else
					{
						array[i] = 'f';
					}
				}
				this._parentIsLast = new string(array);
			}
			string text2 = this.Index.ToString(CultureInfo.InvariantCulture);
			if (this._owner.IsNotIE)
			{
				text = string.Concat(new string[]
				{
					"javascript:TreeView_PopulateNode(",
					this._owner.ClientDataObjectID,
					",",
					text2,
					",document.getElementById('",
					myId,
					"'),document.getElementById('",
					selectId,
					"'),",
					(selectImageId.Length == 0) ? "null" : ("document.getElementById('" + selectImageId + "')"),
					",'",
					lineType,
					"','",
					Util.QuoteJScriptString(this.Text, true),
					"','",
					Util.QuoteJScriptString(this.InternalValuePath, true),
					"','",
					(this.DataBound ? 't' : 'f').ToString(),
					"','",
					Util.QuoteJScriptString(this.DataPath, true),
					"','",
					this._parentIsLast,
					"')"
				});
			}
			else
			{
				text = string.Concat(new string[]
				{
					"javascript:TreeView_PopulateNode(",
					this._owner.ClientDataObjectID,
					",",
					text2,
					",",
					myId,
					",",
					selectId,
					",",
					(selectImageId.Length == 0) ? "null" : selectImageId,
					",'",
					lineType,
					"','",
					Util.QuoteJScriptString(this.Text, true),
					"','",
					Util.QuoteJScriptString(this.InternalValuePath, true),
					"','",
					(this.DataBound ? 't' : 'f').ToString(),
					"','",
					Util.QuoteJScriptString(this.DataPath, true),
					"','",
					this._parentIsLast,
					"')"
				});
			}
			if (this._owner.Page != null)
			{
				this._owner.Page.ClientScript.RegisterForEventValidation(this._owner.UniqueID, text2 + this.Text + this.InternalValuePath + this.DataPath);
			}
			return text;
		}

		// Token: 0x06003F90 RID: 16272 RVA: 0x000CC3D3 File Offset: 0x000CA5D3
		internal bool GetEffectiveShowCheckBox()
		{
			return this.GetEffectiveShowCheckBox(this.GetTreeNodeType());
		}

		// Token: 0x06003F91 RID: 16273 RVA: 0x000CC3E4 File Offset: 0x000CA5E4
		private bool GetEffectiveShowCheckBox(TreeNodeTypes type)
		{
			bool? flag = this.ShowCheckBox;
			bool flag2 = true;
			if ((flag.GetValueOrDefault() == flag2) & (flag != null))
			{
				return true;
			}
			flag = this.ShowCheckBox;
			flag2 = false;
			return !((flag.GetValueOrDefault() == flag2) & (flag != null)) && (this._owner.ShowCheckBoxes & type) > TreeNodeTypes.None;
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x000CC440 File Offset: 0x000CA640
		private string GetToggleNodeAttributeValue(string myId, string lineType)
		{
			if (this._toggleNodeAttributeValue == null)
			{
				if (this._owner.IsNotIE)
				{
					this._toggleNodeAttributeValue = string.Concat(new string[]
					{
						"javascript:TreeView_ToggleNode(",
						this._owner.ClientDataObjectID,
						",",
						this.Index.ToString(CultureInfo.InvariantCulture),
						",document.getElementById('",
						myId,
						"'),'",
						lineType,
						"',document.getElementById('",
						myId,
						"Nodes'))"
					});
				}
				else
				{
					this._toggleNodeAttributeValue = string.Concat(new string[]
					{
						"javascript:TreeView_ToggleNode(",
						this._owner.ClientDataObjectID,
						",",
						this.Index.ToString(CultureInfo.InvariantCulture),
						",",
						myId,
						",'",
						lineType,
						"',",
						myId,
						"Nodes)"
					});
				}
			}
			return this._toggleNodeAttributeValue;
		}

		// Token: 0x06003F93 RID: 16275 RVA: 0x000CC558 File Offset: 0x000CA758
		private TreeNodeTypes GetTreeNodeType()
		{
			TreeNodeTypes treeNodeTypes = TreeNodeTypes.Leaf;
			if (this.Depth == 0 && this.ChildNodes.Count > 0)
			{
				treeNodeTypes = TreeNodeTypes.Root;
			}
			else if (this.ChildNodes.Count > 0 || this.PopulateOnDemand)
			{
				treeNodeTypes = TreeNodeTypes.Parent;
			}
			return treeNodeTypes;
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x000CC59C File Offset: 0x000CA79C
		private void NotifyOwnerChecked()
		{
			if (this._owner == null)
			{
				this._modifyCheckedNodes = true;
				return;
			}
			object obj = this.ViewState["Checked"];
			if (obj != null && (bool)obj)
			{
				TreeNodeCollection checkedNodes = this._owner.CheckedNodes;
				if (!checkedNodes.Contains(this))
				{
					this._owner.CheckedNodes.Add(this);
					return;
				}
			}
			else
			{
				this._owner.CheckedNodes.Remove(this);
			}
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x000CC60D File Offset: 0x000CA80D
		internal void Populate()
		{
			if (!this.Populated && this.ChildNodes.Count == 0)
			{
				if (this._owner != null)
				{
					this._owner.PopulateNode(this);
					return;
				}
				this._populateDesired = true;
			}
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x000CC640 File Offset: 0x000CA840
		internal void Render(HtmlTextWriter writer, int position, bool[] isLast, bool enabled)
		{
			string text = string.Empty;
			text = this._owner.CreateNodeId(this.Index);
			int depth = this.Depth;
			bool flag = false;
			if (depth > -1)
			{
				flag = isLast[depth];
			}
			bool? expanded = this.Expanded;
			bool flag2 = true;
			bool flag3 = (expanded.GetValueOrDefault() == flag2) & (expanded != null);
			TreeNodeStyle style = this._owner.GetStyle(this);
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (style != null && !style.NodeSpacing.IsEmpty && (depth != 0 || position != 0))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, style.NodeSpacing.ToString(CultureInfo.InvariantCulture));
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (depth > 0)
			{
				for (int i = 0; i < depth; i++)
				{
					if (writer is Html32TextWriter)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.AddStyleAttribute(HtmlTextWriterStyle.Width, this._owner.NodeIndent.ToString(CultureInfo.InvariantCulture) + "px");
						writer.RenderBeginTag(HtmlTextWriterTag.Table);
						writer.RenderBeginTag(HtmlTextWriterTag.Tr);
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						if (this._owner.ShowLines && !isLast[i])
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Src, this._owner.GetImageUrl(6));
							writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
							writer.RenderBeginTag(HtmlTextWriterTag.Img);
							writer.RenderEndTag();
						}
						writer.RenderEndTag();
						writer.RenderEndTag();
						writer.RenderEndTag();
						writer.RenderEndTag();
					}
					else
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.Write("<div style=\"width:" + this._owner.NodeIndent.ToString(CultureInfo.InvariantCulture) + "px;height:1px\">");
						if (this._owner.ShowLines && !isLast[i])
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Src, this._owner.GetImageUrl(6));
							writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
							writer.RenderBeginTag(HtmlTextWriterTag.Img);
							writer.RenderEndTag();
						}
						writer.Write("</div>");
						writer.RenderEndTag();
					}
				}
			}
			bool flag4 = (this.PopulateOnDemand || this.ChildNodes.Count > 0) && this._owner.ShowExpandCollapse;
			string text2 = string.Empty;
			string text3 = " ";
			string text4 = string.Empty;
			if (flag)
			{
				if (flag4)
				{
					if (flag3)
					{
						if (this._owner.ShowLines)
						{
							if (depth == 0)
							{
								if (position == 0)
								{
									text3 = "-";
									text2 = this._owner.GetImageUrl(18);
									text4 = this._owner.CollapseImageToolTip;
								}
								else
								{
									text3 = "l";
									text2 = this._owner.GetImageUrl(15);
									text4 = this._owner.CollapseImageToolTip;
								}
							}
							else
							{
								text3 = "l";
								text2 = this._owner.GetImageUrl(15);
								text4 = this._owner.CollapseImageToolTip;
							}
						}
						else
						{
							text2 = this._owner.GetImageUrl(5);
							text4 = this._owner.CollapseImageToolTip;
						}
					}
					else if (this._owner.ShowLines)
					{
						if (depth == 0)
						{
							if (position == 0)
							{
								text3 = "-";
								text2 = this._owner.GetImageUrl(17);
								text4 = this._owner.ExpandImageToolTip;
							}
							else
							{
								text3 = "l";
								text2 = this._owner.GetImageUrl(14);
								text4 = this._owner.ExpandImageToolTip;
							}
						}
						else
						{
							text3 = "l";
							text2 = this._owner.GetImageUrl(14);
							text4 = this._owner.ExpandImageToolTip;
						}
					}
					else
					{
						text2 = this._owner.GetImageUrl(4);
						text4 = this._owner.ExpandImageToolTip;
					}
				}
				else if (this._owner.ShowLines)
				{
					if (depth == 0)
					{
						if (position == 0)
						{
							text3 = "-";
							text2 = this._owner.GetImageUrl(16);
						}
						else
						{
							text3 = "l";
							text2 = this._owner.GetImageUrl(13);
						}
					}
					else
					{
						text3 = "l";
						text2 = this._owner.GetImageUrl(13);
					}
				}
				else if (this._owner.ShowExpandCollapse)
				{
					text2 = this._owner.GetImageUrl(3);
				}
			}
			else if (flag4)
			{
				if (flag3)
				{
					if (this._owner.ShowLines)
					{
						if (depth == 0)
						{
							if (position == 0)
							{
								text3 = "r";
								text2 = this._owner.GetImageUrl(9);
								text4 = this._owner.CollapseImageToolTip;
							}
							else
							{
								text3 = "t";
								text2 = this._owner.GetImageUrl(12);
								text4 = this._owner.CollapseImageToolTip;
							}
						}
						else
						{
							text3 = "t";
							text2 = this._owner.GetImageUrl(12);
							text4 = this._owner.CollapseImageToolTip;
						}
					}
					else
					{
						text2 = this._owner.GetImageUrl(5);
						text4 = this._owner.CollapseImageToolTip;
					}
				}
				else if (this._owner.ShowLines)
				{
					if (depth == 0)
					{
						if (position == 0)
						{
							text3 = "r";
							text2 = this._owner.GetImageUrl(8);
							text4 = this._owner.ExpandImageToolTip;
						}
						else
						{
							text3 = "t";
							text2 = this._owner.GetImageUrl(11);
							text4 = this._owner.ExpandImageToolTip;
						}
					}
					else
					{
						text3 = "t";
						text2 = this._owner.GetImageUrl(11);
						text4 = this._owner.ExpandImageToolTip;
					}
				}
				else
				{
					text2 = this._owner.GetImageUrl(4);
					text4 = this._owner.ExpandImageToolTip;
				}
			}
			else if (this._owner.ShowLines)
			{
				if (depth == 0)
				{
					if (position == 0)
					{
						text3 = "r";
						text2 = this._owner.GetImageUrl(7);
					}
					else
					{
						text3 = "t";
						text2 = this._owner.GetImageUrl(10);
					}
				}
				else
				{
					text3 = "t";
					text2 = this._owner.GetImageUrl(10);
				}
			}
			else if (this._owner.ShowExpandCollapse)
			{
				text2 = this._owner.GetImageUrl(3);
			}
			TreeNodeTypes treeNodeType = this.GetTreeNodeType();
			string text5 = string.Empty;
			if (this.ImageUrl.Length > 0)
			{
				text5 = this._owner.ResolveClientUrl(this.ImageUrl);
			}
			else if (depth < this._owner.LevelStyles.Count && this._owner.LevelStyles[depth] != null && style.ImageUrl.Length > 0)
			{
				text5 = this._owner.GetLevelImageUrl(depth);
			}
			else
			{
				switch (treeNodeType)
				{
				case TreeNodeTypes.Root:
					text5 = this._owner.GetImageUrl(0);
					break;
				case TreeNodeTypes.Parent:
					text5 = this._owner.GetImageUrl(1);
					break;
				case TreeNodeTypes.Leaf:
					text5 = this._owner.GetImageUrl(2);
					break;
				}
			}
			string text6 = string.Empty;
			if (text5.Length > 0)
			{
				text6 = this.SelectID + "i";
			}
			if (text2.Length > 0)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (flag4)
				{
					if (this._owner.RenderClientScript && !this._owner.CustomExpandCollapseHandlerExists)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
						if (this.PopulateOnDemand)
						{
							if (this._owner.PopulateNodesFromClient)
							{
								if (this.ChildNodes.Count != 0)
								{
									throw new InvalidOperationException(SR.GetString("TreeView_PopulateOnlyEmptyNodes", new object[] { this._owner.ID }));
								}
								writer.AddAttribute(HtmlTextWriterAttribute.Href, this.GetPopulateNodeAttribute(writer, text, this.SelectID, text6, text3, depth, isLast));
							}
							else
							{
								string text7 = "javascript:0";
								if (this._owner.Page != null)
								{
									text7 = this._owner.Page.ClientScript.GetPostBackClientHyperlink(this._owner, "t" + this.InternalValuePath, true, true);
								}
								writer.AddAttribute(HtmlTextWriterAttribute.Href, text7);
							}
						}
						else
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Href, this.GetToggleNodeAttributeValue(text, text3));
						}
					}
					else
					{
						string text8 = "javascript:0";
						if (this._owner.Page != null)
						{
							text8 = this._owner.Page.ClientScript.GetPostBackClientHyperlink(this._owner, "t" + this.InternalValuePath, true);
						}
						writer.AddAttribute(HtmlTextWriterAttribute.Href, text8);
					}
					if (enabled)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.A);
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Src, text2);
					writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0");
					if (text4.Length > 0)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Format(CultureInfo.CurrentCulture, text4, new object[] { this.Text }));
						if (BinaryCompatibility.Current.TargetsAtLeastFramework461)
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Title, string.Format(CultureInfo.CurrentCulture, text4, new object[] { this.Text }));
						}
					}
					else
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
						if (BinaryCompatibility.Current.TargetsAtLeastFramework461)
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Title, string.Empty);
						}
					}
					writer.RenderBeginTag(HtmlTextWriterTag.Img);
					writer.RenderEndTag();
					if (enabled)
					{
						writer.RenderEndTag();
					}
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Src, text2);
					writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
					writer.RenderBeginTag(HtmlTextWriterTag.Img);
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
			}
			ArrayList arrayList = new ArrayList();
			if (this.NavigateUrl.Length > 0)
			{
				arrayList.Add(HtmlTextWriterAttribute.Href);
				arrayList.Add(this._owner.ResolveClientUrl(this.NavigateUrl));
				string text9 = this.ViewState["Target"] as string;
				if (text9 == null)
				{
					text9 = this._owner.Target;
				}
				if (text9.Length > 0)
				{
					arrayList.Add(HtmlTextWriterAttribute.Target);
					arrayList.Add(text9);
					if (this._owner.RenderClientScript)
					{
						string text10 = string.Empty;
						if ((this._owner.Page != null && this._owner.Page.SupportsStyleSheets && this.SelectAction == TreeNodeSelectAction.Select) || this.SelectAction == TreeNodeSelectAction.SelectExpand)
						{
							text10 = Util.MergeScript(text10, string.Concat(new string[]
							{
								"TreeView_SelectNode(",
								this._owner.ClientDataObjectID,
								", this,'",
								this.SelectID,
								"');"
							}));
						}
						if (this.SelectAction == TreeNodeSelectAction.Expand || this.SelectAction == TreeNodeSelectAction.SelectExpand)
						{
							if (this.PopulateOnDemand)
							{
								text10 = Util.MergeScript(text10, this._owner.Page.ClientScript.GetPostBackClientHyperlink(this._owner, "t" + this.InternalValuePath, true, true));
							}
							else if (!this._owner.CustomExpandCollapseHandlerExists && flag4)
							{
								text10 = Util.MergeScript(text10, this.GetToggleNodeAttributeValue(text, text3));
							}
						}
						if (text10.Length != 0)
						{
							arrayList.Add("onclick");
							arrayList.Add(text10);
						}
					}
				}
			}
			else if (this._owner.RenderClientScript && this.SelectAction == TreeNodeSelectAction.Expand && !this._owner.CustomExpandCollapseHandlerExists)
			{
				if (this.PopulateOnDemand)
				{
					if (this._owner.PopulateNodesFromClient)
					{
						arrayList.Add(HtmlTextWriterAttribute.Href);
						arrayList.Add(this.GetPopulateNodeAttribute(writer, text, this.SelectID, text6, text3, depth, isLast));
					}
					else
					{
						arrayList.Add(HtmlTextWriterAttribute.Href);
						string text11 = "javascript:0";
						if (this._owner.Page != null)
						{
							text11 = this._owner.Page.ClientScript.GetPostBackClientHyperlink(this._owner, "t" + this.InternalValuePath, true, true);
						}
						arrayList.Add(text11);
					}
				}
				else if (flag4)
				{
					arrayList.Add(HtmlTextWriterAttribute.Href);
					arrayList.Add(this.GetToggleNodeAttributeValue(text, text3));
				}
			}
			else if (this.SelectAction != TreeNodeSelectAction.None)
			{
				arrayList.Add(HtmlTextWriterAttribute.Href);
				if (this._owner.Page != null)
				{
					string postBackClientHyperlink = this._owner.Page.ClientScript.GetPostBackClientHyperlink(this._owner, "s" + this.InternalValuePath, true, true);
					arrayList.Add(postBackClientHyperlink);
					if (this._owner.RenderClientScript)
					{
						arrayList.Add("onclick");
						arrayList.Add(string.Concat(new string[]
						{
							"TreeView_SelectNode(",
							this._owner.ClientDataObjectID,
							", this,'",
							this.SelectID,
							"');"
						}));
					}
				}
				else
				{
					arrayList.Add("javascript:0");
				}
			}
			if (this.ToolTip.Length > 0)
			{
				arrayList.Add(HtmlTextWriterAttribute.Title);
				arrayList.Add(this.ToolTip);
			}
			if (text5.Length > 0)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.ApplyAttributeList(writer, arrayList);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, text6);
				if (enabled && this.SelectAction != TreeNodeSelectAction.None)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
					writer.RenderBeginTag(HtmlTextWriterTag.A);
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Src, text5);
				writer.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0");
				if (this.ImageToolTip.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Alt, this.ImageToolTip);
					if (BinaryCompatibility.Current.TargetsAtLeastFramework461)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Title, this.ImageToolTip);
					}
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
					if (BinaryCompatibility.Current.TargetsAtLeastFramework461)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Title, string.Empty);
					}
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				if (enabled && this.SelectAction != TreeNodeSelectAction.None)
				{
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
			}
			if (!this._owner.NodeWrap)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
			}
			if (this._owner.Page != null && this._owner.Page.SupportsStyleSheets)
			{
				string cssClassName = this._owner.GetCssClassName(this, false);
				if (cssClassName.Trim().Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, cssClassName);
				}
			}
			else if (style != null)
			{
				style.AddAttributesToRender(writer);
			}
			if (this._owner.EnableHover && this.SelectAction != TreeNodeSelectAction.None)
			{
				writer.AddAttribute("onmouseover", "TreeView_HoverNode(" + this._owner.ClientDataObjectID + ", this)");
				writer.AddAttribute("onmouseout", "TreeView_UnhoverNode(this)");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (this.GetEffectiveShowCheckBox(treeNodeType))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "checkbox");
				string text12 = text + "CheckBox";
				writer.AddAttribute(HtmlTextWriterAttribute.Name, text12);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, text12);
				if (this.Checked)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Checked, "checked");
				}
				if (!enabled)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
					if (!this._owner.Enabled && this._owner.RenderingCompatibility >= VersionUtil.Framework40 && !string.IsNullOrEmpty(WebControl.DisabledCssClass))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, WebControl.DisabledCssClass);
					}
				}
				if (this.ToolTip.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Title, this.ToolTip);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Input);
				writer.RenderEndTag();
			}
			this.RenderPreText(writer);
			if (this._owner.Page != null && this._owner.Page.SupportsStyleSheets)
			{
				bool flag5;
				string cssClassName2 = this._owner.GetCssClassName(this, true, out flag5);
				if (cssClassName2.Trim().Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, cssClassName2);
					if (flag5)
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, "none");
						writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "1em");
					}
				}
			}
			else if (style != null)
			{
				style.HyperLinkStyle.AddAttributesToRender(writer);
			}
			this.ApplyAttributeList(writer, arrayList);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.SelectID);
			if (this.SelectAction == TreeNodeSelectAction.None || !enabled)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(this.Text);
				writer.RenderEndTag();
			}
			else
			{
				if (!this._owner.AccessKeyRendered && this._owner.AccessKey.Length != 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, this._owner.AccessKey, true);
					this._owner.AccessKeyRendered = true;
				}
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(this.Text);
				writer.RenderEndTag();
			}
			this.RenderPostText(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (style != null && !style.NodeSpacing.IsEmpty)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, style.NodeSpacing.ToString(CultureInfo.InvariantCulture));
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			if (this.ChildNodes.Count > 0)
			{
				if (isLast.Length < depth + 2)
				{
					bool[] array = new bool[depth + 5];
					Array.Copy(isLast, 0, array, 0, isLast.Length);
					isLast = array;
				}
				if (this._owner.RenderClientScript)
				{
					if (!flag3)
					{
						writer.AddStyleAttribute("display", "none");
					}
					else
					{
						writer.AddStyleAttribute("display", "block");
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Id, text + "Nodes");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					this.RenderChildNodes(writer, depth, isLast, enabled);
					writer.RenderEndTag();
					return;
				}
				if (flag3)
				{
					this.RenderChildNodes(writer, depth, isLast, enabled);
				}
			}
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x000CD7EC File Offset: 0x000CB9EC
		internal void RenderChildNodes(HtmlTextWriter writer, int depth, bool[] isLast, bool enabled)
		{
			TreeNodeStyle style = this._owner.GetStyle(this);
			if (!style.ChildNodesPadding.IsEmpty)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Height, style.ChildNodesPadding.ToString(CultureInfo.InvariantCulture));
				writer.RenderBeginTag(HtmlTextWriterTag.Table);
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			for (int i = 0; i < this.ChildNodes.Count; i++)
			{
				TreeNode treeNode = this.ChildNodes[i];
				isLast[depth + 1] = i == this.ChildNodes.Count - 1;
				treeNode.Render(writer, i, isLast, enabled);
			}
			if (!isLast[depth] && !style.ChildNodesPadding.IsEmpty)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Height, style.ChildNodesPadding.ToString(CultureInfo.InvariantCulture));
				writer.RenderBeginTag(HtmlTextWriterTag.Table);
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		/// <summary>Allows control developers to add additional rendering to the node.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream used to write content to a Web page. </param>
		// Token: 0x06003F98 RID: 16280 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RenderPostText(HtmlTextWriter writer)
		{
		}

		/// <summary>Allows control developers to add additional rendering to the node.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream used to write content to a Web page.</param>
		// Token: 0x06003F99 RID: 16281 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void RenderPreText(HtmlTextWriter writer)
		{
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x000CD8F8 File Offset: 0x000CBAF8
		internal void ResetValuePathRecursive()
		{
			if (this._valuePath != null)
			{
				this._valuePath = null;
				foreach (object obj in this.ChildNodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					treeNode.ResetValuePathRecursive();
				}
			}
		}

		/// <summary>Selects the current node in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control.</summary>
		// Token: 0x06003F9B RID: 16283 RVA: 0x000CD960 File Offset: 0x000CBB60
		public void Select()
		{
			this.Selected = true;
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x000CD969 File Offset: 0x000CBB69
		internal void SetDataBound(bool dataBound)
		{
			this.ViewState["DataBound"] = dataBound;
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x000CD984 File Offset: 0x000CBB84
		private void SetExpandedRecursive(bool value)
		{
			this.Expanded = new bool?(value);
			if (this.ChildNodes.Count > 0)
			{
				for (int i = 0; i < this.ChildNodes.Count; i++)
				{
					this.ChildNodes[i].SetExpandedRecursive(value);
				}
			}
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x000CD9D3 File Offset: 0x000CBBD3
		internal void SetDataItem(object dataItem)
		{
			this._dataItem = dataItem;
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x000CD9DC File Offset: 0x000CBBDC
		internal void SetDataPath(string dataPath)
		{
			this.ViewState["DataPath"] = dataPath;
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x000CD9EF File Offset: 0x000CBBEF
		internal void SetDirty()
		{
			this.ViewState.SetDirty(true);
			if (this.ChildNodes.Count > 0)
			{
				this.ChildNodes.SetDirty();
			}
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x000CDA18 File Offset: 0x000CBC18
		internal void SetOwner(TreeView owner)
		{
			this._owner = owner;
			if (this._selectDesired == 1)
			{
				this._selectDesired = 0;
				this.Selected = true;
			}
			else if (this._selectDesired == -1)
			{
				this._selectDesired = 0;
				this.Selected = false;
			}
			if (this._populateDesired)
			{
				this._populateDesired = false;
				this.Populate();
			}
			if (this._modifyCheckedNodes && this._owner != null)
			{
				this._modifyCheckedNodes = false;
				if (this.Checked)
				{
					TreeNodeCollection checkedNodes = this._owner.CheckedNodes;
					if (!checkedNodes.Contains(this))
					{
						this._owner.CheckedNodes.Add(this);
					}
				}
				else
				{
					this._owner.CheckedNodes.Remove(this);
				}
			}
			foreach (object obj in this.ChildNodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				treeNode.SetOwner(this._owner);
			}
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x000CDB1C File Offset: 0x000CBD1C
		internal void SetParent(TreeNode parent)
		{
			this._parent = parent;
			this.SetPath(null);
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x000CDB2C File Offset: 0x000CBD2C
		internal void SetPath(string newPath)
		{
			this._internalValuePath = newPath;
			this._depth = -2;
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x000CDB3D File Offset: 0x000CBD3D
		internal void SetSelected(bool value)
		{
			this.ViewState["Selected"] = value;
			if (this._owner == null)
			{
				this._selectDesired = (value ? 1 : (-1));
			}
		}

		/// <summary>Alternates between the expanded and collapsed state of the node.</summary>
		// Token: 0x06003FA5 RID: 16293 RVA: 0x000CDB6C File Offset: 0x000CBD6C
		public void ToggleExpandState()
		{
			bool? expanded = this.Expanded;
			bool flag = true;
			this.Expanded = new bool?(!((expanded.GetValueOrDefault() == flag) & (expanded != null)));
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IStateManager.IsTrackingViewState" />.</summary>
		/// <returns>A value that indicates whether the node is saving changes to its view state. </returns>
		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06003FA6 RID: 16294 RVA: 0x000CDBA2 File Offset: 0x000CBDA2
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		/// <summary>Gets a value that indicates whether the node is saving changes to its view state. </summary>
		/// <returns>
		///     <see langword="true" /> if the control is marked to save its state; otherwise, <see langword="false" />. </returns>
		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06003FA7 RID: 16295 RVA: 0x000CDBAA File Offset: 0x000CBDAA
		protected bool IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		/// <summary>Loads the node's previously saved view state.</summary>
		/// <param name="state">A <see cref="T:System.Object" /> that contains the saved view state values. </param>
		// Token: 0x06003FA8 RID: 16296 RVA: 0x000CDBB2 File Offset: 0x000CBDB2
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		/// <summary>Loads the previously saved view state of the node. </summary>
		/// <param name="state">An <see cref="T:System.Object" /> that represents the state of the node.</param>
		// Token: 0x06003FA9 RID: 16297 RVA: 0x000CDBBC File Offset: 0x000CBDBC
		protected virtual void LoadViewState(object state)
		{
			object[] array = (object[])state;
			if (array != null)
			{
				if (array[0] != null)
				{
					((IStateManager)this.ViewState).LoadViewState(array[0]);
					this.NotifyOwnerChecked();
				}
				if (array[1] != null)
				{
					((IStateManager)this.ChildNodes).LoadViewState(array[1]);
				}
			}
		}

		/// <summary>Saves the view state changes to a <see cref="T:System.Object" />.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the view state changes.</returns>
		// Token: 0x06003FAA RID: 16298 RVA: 0x000CDBFF File Offset: 0x000CBDFF
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		/// <summary>Saves the current view state of the node. </summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved state of the node. </returns>
		// Token: 0x06003FAB RID: 16299 RVA: 0x000CDC08 File Offset: 0x000CBE08
		protected virtual object SaveViewState()
		{
			object[] array = new object[2];
			if (this._viewState != null)
			{
				array[0] = ((IStateManager)this._viewState).SaveViewState();
			}
			if (this._childNodes != null)
			{
				array[1] = ((IStateManager)this._childNodes).SaveViewState();
			}
			if (array[0] == null && array[1] == null)
			{
				return null;
			}
			return array;
		}

		/// <summary>Instructs the <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to track changes to its view state.</summary>
		// Token: 0x06003FAC RID: 16300 RVA: 0x000CDC55 File Offset: 0x000CBE55
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		/// <summary>Marks the starting point at which to begin tracking and saving view state changes to the node. </summary>
		// Token: 0x06003FAD RID: 16301 RVA: 0x000CDC5D File Offset: 0x000CBE5D
		protected void TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
			if (this._childNodes != null)
			{
				((IStateManager)this._childNodes).TrackViewState();
			}
		}

		/// <summary>Creates a copy of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> object.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents a copy of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> object.</returns>
		// Token: 0x06003FAE RID: 16302 RVA: 0x000CDC8C File Offset: 0x000CBE8C
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.WebControls.TreeNode" /> class with the properties of the current <see cref="T:System.Web.UI.WebControls.TreeNode" /> instance.</summary>
		/// <returns>A new instance of <see cref="T:System.Web.UI.WebControls.TreeNode" /> with the properties of the current <see cref="T:System.Web.UI.WebControls.TreeNode" /> instance.</returns>
		// Token: 0x06003FAF RID: 16303 RVA: 0x000CDC94 File Offset: 0x000CBE94
		protected virtual object Clone()
		{
			TreeNode treeNode = new TreeNode();
			treeNode.Checked = this.Checked;
			treeNode.Expanded = this.Expanded;
			treeNode.ImageUrl = this.ImageUrl;
			treeNode.ImageToolTip = this.ImageToolTip;
			treeNode.NavigateUrl = this.NavigateUrl;
			treeNode.PopulateOnDemand = this.PopulateOnDemand;
			treeNode.SelectAction = this.SelectAction;
			treeNode.Selected = this.Selected;
			if (this.ViewState["ShowCheckBox"] != null)
			{
				treeNode.ShowCheckBox = this.ShowCheckBox;
			}
			treeNode.Target = this.Target;
			treeNode.Text = this.Text;
			treeNode.ToolTip = this.ToolTip;
			treeNode.Value = this.Value;
			return treeNode;
		}

		// Token: 0x0400244D RID: 9293
		private bool _isTrackingViewState;

		// Token: 0x0400244E RID: 9294
		private StateBag _viewState;

		// Token: 0x0400244F RID: 9295
		private TreeNodeCollection _childNodes;

		// Token: 0x04002450 RID: 9296
		private TreeView _owner;

		// Token: 0x04002451 RID: 9297
		private TreeNode _parent;

		// Token: 0x04002452 RID: 9298
		private bool _populateDesired;

		// Token: 0x04002453 RID: 9299
		private int _selectDesired;

		// Token: 0x04002454 RID: 9300
		private bool _modifyCheckedNodes;

		// Token: 0x04002455 RID: 9301
		private string _parentIsLast;

		// Token: 0x04002456 RID: 9302
		private string _toggleNodeAttributeValue;

		// Token: 0x04002457 RID: 9303
		private object _dataItem;

		// Token: 0x04002458 RID: 9304
		private int _index;

		// Token: 0x04002459 RID: 9305
		private string _valuePath;

		// Token: 0x0400245A RID: 9306
		private string _internalValuePath;

		// Token: 0x0400245B RID: 9307
		private int _depth = -2;

		// Token: 0x0400245C RID: 9308
		private bool _isRoot;
	}
}

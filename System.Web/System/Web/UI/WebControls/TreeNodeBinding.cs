using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Defines the relationship between a data item and the node it is binding to in a <see cref="T:System.Web.UI.WebControls.TreeView" /> control.</summary>
	// Token: 0x020004FA RID: 1274
	[DefaultProperty("TextField")]
	public sealed class TreeNodeBinding : IStateManager, ICloneable, IDataSourceViewSchemaAccessor
	{
		/// <summary>Gets or sets the value to match against a <see cref="P:System.Web.UI.IHierarchyData.Type" /> property for a data item to determine whether to apply the tree node binding.</summary>
		/// <returns>The value to match against a data item's <see cref="P:System.Web.UI.IHierarchyData.Type" /> property to determine whether to apply the tree node binding. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.DataMember" /> property is not set.</returns>
		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06003FB0 RID: 16304 RVA: 0x000CDD58 File Offset: 0x000CBF58
		// (set) Token: 0x06003FB1 RID: 16305 RVA: 0x000CDD85 File Offset: 0x000CBF85
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("Binding_DataMember")]
		public string DataMember
		{
			get
			{
				string text = (string)this.ViewState["DataMember"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["DataMember"] = value;
			}
		}

		/// <summary>Gets or sets the node depth at which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The node depth at which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is -1, indicating that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.Depth" /> property is not set.</returns>
		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x06003FB2 RID: 16306 RVA: 0x000CDD98 File Offset: 0x000CBF98
		// (set) Token: 0x06003FB3 RID: 16307 RVA: 0x000CDDC1 File Offset: 0x000CBFC1
		[DefaultValue(-1)]
		[TypeConverter("System.Web.UI.Design.WebControls.TreeNodeBindingDepthConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Data")]
		[WebSysDescription("TreeNodeBinding_Depth")]
		public int Depth
		{
			get
			{
				object obj = this.ViewState["Depth"];
				if (obj == null)
				{
					return -1;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["Depth"] = value;
			}
		}

		/// <summary>Gets or sets the string that specifies the display format for the text of a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>A formatting string that specifies the display format for the text of a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.FormatString" /> property is not set.</returns>
		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x06003FB4 RID: 16308 RVA: 0x000CDDDC File Offset: 0x000CBFDC
		// (set) Token: 0x06003FB5 RID: 16309 RVA: 0x000CDE09 File Offset: 0x000CC009
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_FormatString")]
		public string FormatString
		{
			get
			{
				string text = (string)this.ViewState["FormatString"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["FormatString"] = value;
			}
		}

		/// <summary>Gets or sets the ToolTip text for the image that is displayed next to a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The ToolTip text for the image that is displayed next to a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the P:System.Web.UI.WebControls.TreeNodeBinding.ImageToolTip property is not set.</returns>
		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x06003FB6 RID: 16310 RVA: 0x000CDE1C File Offset: 0x000CC01C
		// (set) Token: 0x06003FB7 RID: 16311 RVA: 0x000CDE49 File Offset: 0x000CC049
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_ImageToolTip")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.ImageToolTip" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.ImageToolTip" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.ImageToolTipField" /> property is not set.</returns>
		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06003FB8 RID: 16312 RVA: 0x000CDE5C File Offset: 0x000CC05C
		// (set) Token: 0x06003FB9 RID: 16313 RVA: 0x000CDE89 File Offset: 0x000CC089
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebSysDescription("TreeNodeBinding_ImageToolTipField")]
		[WebCategory("Databindings")]
		public string ImageToolTipField
		{
			get
			{
				string text = (string)this.ViewState["ImageToolTipField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ImageToolTipField"] = value;
			}
		}

		/// <summary>Gets or sets the URL to an image that is displayed next to a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The URL to an image that is displayed next to a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The 
		///     <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.ImageUrl" /> property is not set.</returns>
		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06003FBA RID: 16314 RVA: 0x000CDE9C File Offset: 0x000CC09C
		// (set) Token: 0x06003FBB RID: 16315 RVA: 0x000CDEC9 File Offset: 0x000CC0C9
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_ImageUrl")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.ImageUrl" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.ImageUrl" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.ImageUrlField" /> property is not set.</returns>
		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06003FBC RID: 16316 RVA: 0x000CDEDC File Offset: 0x000CC0DC
		// (set) Token: 0x06003FBD RID: 16317 RVA: 0x000CDF09 File Offset: 0x000CC109
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_ImageUrlField")]
		public string ImageUrlField
		{
			get
			{
				string text = (string)this.ViewState["ImageUrlField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ImageUrlField"] = value;
			}
		}

		/// <summary>Gets or sets the URL to link to when a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied is clicked.</summary>
		/// <returns>The URL to link to when a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied is clicked. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.NavigateUrl" /> property is not set.</returns>
		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06003FBE RID: 16318 RVA: 0x000CDF1C File Offset: 0x000CC11C
		// (set) Token: 0x06003FBF RID: 16319 RVA: 0x000CDF49 File Offset: 0x000CC149
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_NavigateUrl")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.NavigateUrl" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.NavigateUrl" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.NavigateUrlField" /> property is not set.</returns>
		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06003FC0 RID: 16320 RVA: 0x000CDF5C File Offset: 0x000CC15C
		// (set) Token: 0x06003FC1 RID: 16321 RVA: 0x000CDF89 File Offset: 0x000CC189
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_NavigateUrlField")]
		public string NavigateUrlField
		{
			get
			{
				string text = (string)this.ViewState["NavigateUrlField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["NavigateUrlField"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied is populated dynamically.</summary>
		/// <returns>
		///     <see langword="true" /> to populate the node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied dynamically; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170012A4 RID: 4772
		// (get) Token: 0x06003FC2 RID: 16322 RVA: 0x000CDF9C File Offset: 0x000CC19C
		// (set) Token: 0x06003FC3 RID: 16323 RVA: 0x000CDFC5 File Offset: 0x000CC1C5
		[DefaultValue(false)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_PopulateOnDemand")]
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
			}
		}

		/// <summary>Gets or sets the event or events to raise when a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied is selected.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TreeNodeSelectAction" /> values. The default is <see langword="TreeNodeSelectAction.Select" />.</returns>
		// Token: 0x170012A5 RID: 4773
		// (get) Token: 0x06003FC4 RID: 16324 RVA: 0x000CDFE0 File Offset: 0x000CC1E0
		// (set) Token: 0x06003FC5 RID: 16325 RVA: 0x000CE009 File Offset: 0x000CC209
		[DefaultValue(TreeNodeSelectAction.Select)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_SelectAction")]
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

		/// <summary>Gets or sets a value indicating whether a check box is displayed next to a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>
		///     <see langword="true" /> to display a check box next to a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170012A6 RID: 4774
		// (get) Token: 0x06003FC6 RID: 16326 RVA: 0x000CE024 File Offset: 0x000CC224
		// (set) Token: 0x06003FC7 RID: 16327 RVA: 0x000CE055 File Offset: 0x000CC255
		[DefaultValue(typeof(bool?), "")]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_ShowCheckBox")]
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

		/// <summary>Gets or sets the target window or frame in which to display the Web page content that is associated with a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The target window or frame in which to display the linked Web page content. Values must begin with a letter in the range of A through Z (case insensitive), except for certain special values that begin with an underscore, as shown in the following table.Target value Description 
		///             <see langword="_blank" />
		///           Renders the content in a new window without frames. 
		///             <see langword="_parent" />
		///           Renders the content in the immediate frameset parent. 
		///             <see langword="_search" />
		///           Renders the content in the search pane.
		///             <see langword="_self" />
		///           Renders the content in the frame with focus. 
		///             <see langword="_top" />
		///           Renders the content in the full window without frames. Check your browser documentation to determine if the <see langword="_search" /> value is supported.  For example, Microsoft Internet Explorer version 5.0 and later supports the <see langword="_search" /> target value.The default is an empty string (""), which refreshes the window or frame with focus.</returns>
		// Token: 0x170012A7 RID: 4775
		// (get) Token: 0x06003FC8 RID: 16328 RVA: 0x000CE070 File Offset: 0x000CC270
		// (set) Token: 0x06003FC9 RID: 16329 RVA: 0x000CE09D File Offset: 0x000CC29D
		[DefaultValue("")]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_Target")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.Target" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.Target" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.TargetField" /> property is not set.</returns>
		// Token: 0x170012A8 RID: 4776
		// (get) Token: 0x06003FCA RID: 16330 RVA: 0x000CE0B0 File Offset: 0x000CC2B0
		// (set) Token: 0x06003FCB RID: 16331 RVA: 0x000CE0DD File Offset: 0x000CC2DD
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_TargetField")]
		public string TargetField
		{
			get
			{
				string text = (string)this.ViewState["TargetField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["TargetField"] = value;
			}
		}

		/// <summary>Gets or sets the text that is displayed for the node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The text displayed for the node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string ("").</returns>
		// Token: 0x170012A9 RID: 4777
		// (get) Token: 0x06003FCC RID: 16332 RVA: 0x000CE0F0 File Offset: 0x000CC2F0
		// (set) Token: 0x06003FCD RID: 16333 RVA: 0x000CE136 File Offset: 0x000CC336
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_Text")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.Text" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.Text" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.TextField" /> property is not set.</returns>
		// Token: 0x170012AA RID: 4778
		// (get) Token: 0x06003FCE RID: 16334 RVA: 0x000CE14C File Offset: 0x000CC34C
		// (set) Token: 0x06003FCF RID: 16335 RVA: 0x000CE179 File Offset: 0x000CC379
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_TextField")]
		public string TextField
		{
			get
			{
				string text = (string)this.ViewState["TextField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["TextField"] = value;
			}
		}

		/// <summary>Gets or sets the ToolTip text for a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The ToolTip text for a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.ToolTip" /> property is not set.</returns>
		// Token: 0x170012AB RID: 4779
		// (get) Token: 0x06003FD0 RID: 16336 RVA: 0x000CE18C File Offset: 0x000CC38C
		// (set) Token: 0x06003FD1 RID: 16337 RVA: 0x000CE1B9 File Offset: 0x000CC3B9
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_ToolTip")]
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

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.ToolTip" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.ToolTip" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.ToolTipField" /> property is not set.</returns>
		// Token: 0x170012AC RID: 4780
		// (get) Token: 0x06003FD2 RID: 16338 RVA: 0x000CE1CC File Offset: 0x000CC3CC
		// (set) Token: 0x06003FD3 RID: 16339 RVA: 0x000CE1F9 File Offset: 0x000CC3F9
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_ToolTipField")]
		public string ToolTipField
		{
			get
			{
				string text = (string)this.ViewState["ToolTipField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ToolTipField"] = value;
			}
		}

		/// <summary>Gets or sets a displayed value that is not displayed but is used to store any additional data about a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied, such as data used for handling postback events.</summary>
		/// <returns>Supplemental data about a node to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied; this data is not displayed. The default is an empty string ("").</returns>
		// Token: 0x170012AD RID: 4781
		// (get) Token: 0x06003FD4 RID: 16340 RVA: 0x000CE20C File Offset: 0x000CC40C
		// (set) Token: 0x06003FD5 RID: 16341 RVA: 0x000CE252 File Offset: 0x000CC452
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("DefaultProperties")]
		[WebSysDescription("TreeNodeBinding_Value")]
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
			}
		}

		/// <summary>Gets or sets the name of the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.Value" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied.</summary>
		/// <returns>The name of the field to bind to the <see cref="P:System.Web.UI.WebControls.TreeNode.Value" /> property of a <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to which the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is applied. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.ValueField" /> property is not set.</returns>
		// Token: 0x170012AE RID: 4782
		// (get) Token: 0x06003FD6 RID: 16342 RVA: 0x000CE268 File Offset: 0x000CC468
		// (set) Token: 0x06003FD7 RID: 16343 RVA: 0x000CE295 File Offset: 0x000CC495
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataSourceViewSchemaConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Databindings")]
		[WebSysDescription("TreeNodeBinding_ValueField")]
		public string ValueField
		{
			get
			{
				string text = (string)this.ViewState["ValueField"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ValueField"] = value;
			}
		}

		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x06003FD8 RID: 16344 RVA: 0x000CE2A8 File Offset: 0x000CC4A8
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

		// Token: 0x06003FD9 RID: 16345 RVA: 0x000CE2D6 File Offset: 0x000CC4D6
		internal void SetDirty()
		{
			this.ViewState.SetDirty(true);
		}

		/// <summary>Returns the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.DataMember" /> property.</summary>
		/// <returns>Returns the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.DataMember" /> property. If the <see cref="P:System.Web.UI.WebControls.TreeNodeBinding.DataMember" /> property is <see langword="null" /> or an empty string (""), (Empty) is returned.</returns>
		// Token: 0x06003FDA RID: 16346 RVA: 0x000CE2E4 File Offset: 0x000CC4E4
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.DataMember))
			{
				return this.DataMember;
			}
			return SR.GetString("TreeNodeBinding_EmptyBindingText");
		}

		/// <summary>Creates a copy of the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object.</summary>
		/// <returns>An object that represents a copy of the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object.</returns>
		// Token: 0x06003FDB RID: 16347 RVA: 0x000CE304 File Offset: 0x000CC504
		object ICloneable.Clone()
		{
			return new TreeNodeBinding
			{
				DataMember = this.DataMember,
				Depth = this.Depth,
				FormatString = this.FormatString,
				ImageToolTip = this.ImageToolTip,
				ImageToolTipField = this.ImageToolTipField,
				ImageUrl = this.ImageUrl,
				ImageUrlField = this.ImageUrlField,
				NavigateUrl = this.NavigateUrl,
				NavigateUrlField = this.NavigateUrlField,
				PopulateOnDemand = this.PopulateOnDemand,
				SelectAction = this.SelectAction,
				ShowCheckBox = this.ShowCheckBox,
				Target = this.Target,
				TargetField = this.TargetField,
				Text = this.Text,
				TextField = this.TextField,
				ToolTip = this.ToolTip,
				ToolTipField = this.ToolTipField,
				Value = this.Value,
				ValueField = this.ValueField
			};
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IStateManager.IsTrackingViewState" />.</summary>
		/// <returns>
		///     <see langword="true" />, if the control is marked to save its state; otherwise, <see langword="false" />.</returns>
		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x06003FDC RID: 16348 RVA: 0x000CE408 File Offset: 0x000CC608
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		/// <summary>Loads the previously saved view state for the node.</summary>
		/// <param name="state">A <see cref="T:System.Object" /> that contains the saved view state values. </param>
		// Token: 0x06003FDD RID: 16349 RVA: 0x000CE410 File Offset: 0x000CC610
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				((IStateManager)this.ViewState).LoadViewState(state);
			}
		}

		/// <summary>Saves the view state changes to an object.</summary>
		/// <returns>The object that contains the view state changes.</returns>
		// Token: 0x06003FDE RID: 16350 RVA: 0x000CE421 File Offset: 0x000CC621
		object IStateManager.SaveViewState()
		{
			if (this._viewState != null)
			{
				return ((IStateManager)this._viewState).SaveViewState();
			}
			return null;
		}

		/// <summary>Instructs the <see cref="T:System.Web.UI.WebControls.TreeNode" /> object to track changes to its view state.</summary>
		// Token: 0x06003FDF RID: 16351 RVA: 0x000CE438 File Offset: 0x000CC638
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			if (this._viewState != null)
			{
				((IStateManager)this._viewState).TrackViewState();
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataSourceViewSchemaAccessor.DataSourceViewSchema" />.</summary>
		/// <returns>An object that represents the schema that is associated with the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object.</returns>
		// Token: 0x170012B1 RID: 4785
		// (get) Token: 0x06003FE0 RID: 16352 RVA: 0x000CE454 File Offset: 0x000CC654
		// (set) Token: 0x06003FE1 RID: 16353 RVA: 0x000CE466 File Offset: 0x000CC666
		object IDataSourceViewSchemaAccessor.DataSourceViewSchema
		{
			get
			{
				return this.ViewState["IDataSourceViewSchemaAccessor.DataSourceViewSchema"];
			}
			set
			{
				this.ViewState["IDataSourceViewSchemaAccessor.DataSourceViewSchema"] = value;
			}
		}

		// Token: 0x0400245D RID: 9309
		private bool _isTrackingViewState;

		// Token: 0x0400245E RID: 9310
		private StateBag _viewState;
	}
}

using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Design;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.UI.Design.Util;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Xml;

namespace System.Web.UI.Design
{
	/// <summary>Provides a base control designer class for extending the design-mode behavior of a Web server control.</summary>
	// Token: 0x02000017 RID: 23
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ControlDesigner : HtmlControlDesigner
	{
		/// <summary>Gets the action list collection for the control designer.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> object that contains the <see cref="T:System.ComponentModel.Design.DesignerActionList" /> items for the control designer.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000043B4 File Offset: 0x000025B4
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
				designerActionListCollection.AddRange(base.ActionLists);
				designerActionListCollection.Add(new ControlDesigner.ControlDesignerActionList(this));
				return designerActionListCollection;
			}
		}

		/// <summary>Gets a value indicating whether the control can be resized in the design-time environment.</summary>
		/// <returns>
		///   <see langword="true" />, if the control can be resized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000043E1 File Offset: 0x000025E1
		public virtual bool AllowResize
		{
			get
			{
				return this.IsWebControl;
			}
		}

		/// <summary>Gets the collection of predefined automatic formatting schemes to display in the Auto Format dialog box for the associated control at design time.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> object that contains the predefined schemes for the control.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000043E9 File Offset: 0x000025E9
		public virtual DesignerAutoFormatCollection AutoFormats
		{
			get
			{
				return new DesignerAutoFormatCollection();
			}
		}

		/// <summary>Gets a value indicating whether data binding is supported by the containing region for the associated control.</summary>
		/// <returns>
		///   <see langword="true" />, if the container for the control supports data binding; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000058 RID: 88 RVA: 0x000043F0 File Offset: 0x000025F0
		protected virtual bool DataBindingsEnabled
		{
			get
			{
				ControlDesigner designer;
				for (IControlDesignerView controlDesignerView = this.View; controlDesignerView != null; controlDesignerView = designer.View)
				{
					EditableDesignerRegion editableDesignerRegion = (EditableDesignerRegion)controlDesignerView.ContainingRegion;
					if (editableDesignerRegion == null)
					{
						return false;
					}
					if (editableDesignerRegion.SupportsDataBinding)
					{
						return true;
					}
					designer = editableDesignerRegion.Designer;
					if (designer == null)
					{
						return false;
					}
				}
				return false;
			}
		}

		/// <summary>Gets an object that is used to persist data for the associated control at design time.</summary>
		/// <returns>A <see cref="P:System.Web.UI.Design.ControlDesigner.DesignerState" /> property that implements <see cref="T:System.Collections.IDictionary" /> and uses the <see cref="T:System.ComponentModel.Design.IComponentDesignerStateService" /> to persist state data for the associated control at design time.</returns>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000443A File Offset: 0x0000263A
		protected ControlDesignerState DesignerState
		{
			get
			{
				if (this._designerState == null)
				{
					this._designerState = new ControlDesignerState(base.Component);
				}
				return this._designerState;
			}
		}

		/// <summary>Gets a value indicating whether the design host must finish loading before the <see cref="Overload:System.Web.UI.Design.ControlDesigner.GetDesignTimeHtml" /> method can be called.</summary>
		/// <returns>
		///   <see langword="true" />, if loading must be complete before the <see cref="Overload:System.Web.UI.Design.ControlDesigner.GetDesignTimeHtml" /> method can be called; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000445B File Offset: 0x0000265B
		[Obsolete("The recommended alternative is SetViewFlags(ViewFlags.DesignTimeHtmlRequiresLoadComplete, true). http://go.microsoft.com/fwlink/?linkid=14202")]
		public virtual bool DesignTimeHtmlRequiresLoadComplete
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the properties of the associated control are hidden when the control is in template mode.</summary>
		/// <returns>
		///   <see langword="true" />, if the properties of the associated control are hidden when the control is in template mode; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003B0F File Offset: 0x00001D0F
		protected internal virtual bool HidePropertiesInTemplateMode
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets the ID string for the control.</summary>
		/// <returns>The ID string for the control.</returns>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000445E File Offset: 0x0000265E
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00004470 File Offset: 0x00002670
		public virtual string ID
		{
			get
			{
				return ((Control)base.Component).ID;
			}
			set
			{
				if (this.RootDesigner != null)
				{
					this.RootDesigner.SetControlID((Control)base.Component, value);
				}
			}
		}

		/// <summary>Gets a value indicating whether the control is in either template viewing or editing mode in the design host. The <see cref="P:System.Web.UI.Design.ControlDesigner.InTemplateMode" /> property is read-only.</summary>
		/// <returns>
		///   <see langword="true" />, if the control is in either template viewing or editing mode; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00004491 File Offset: 0x00002691
		protected bool InTemplateMode
		{
			get
			{
				return this._inTemplateMode;
			}
		}

		/// <summary>Gets or sets a value indicating whether the Web server control has been marked as changed.</summary>
		/// <returns>
		///   <see langword="true" />, if the Web server control has changed since it was last persisted or loaded; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00004499 File Offset: 0x00002699
		// (set) Token: 0x06000060 RID: 96 RVA: 0x000044A1 File Offset: 0x000026A1
		[Obsolete("The recommended alternative is to use Tag.SetDirty() and Tag.IsDirty. http://go.microsoft.com/fwlink/?linkid=14202")]
		public bool IsDirty
		{
			get
			{
				return this.IsDirtyInternal;
			}
			set
			{
				this.IsDirtyInternal = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000044AA File Offset: 0x000026AA
		// (set) Token: 0x06000062 RID: 98 RVA: 0x000044C6 File Offset: 0x000026C6
		internal bool IsDirtyInternal
		{
			get
			{
				if (this.Tag != null)
				{
					return this.Tag.IsDirty;
				}
				return this.fDirty;
			}
			set
			{
				if (this.Tag != null)
				{
					this.Tag.SetDirty(value);
					return;
				}
				this.fDirty = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000044E4 File Offset: 0x000026E4
		internal bool IsIgnoringComponentChanges
		{
			get
			{
				return this._ignoreComponentChangesCount > 0;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000044EF File Offset: 0x000026EF
		internal bool IsWebControl
		{
			get
			{
				return this.isWebControl;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000044F7 File Offset: 0x000026F7
		internal string LocalizedInnerContent
		{
			get
			{
				return this._localizedInnerContent;
			}
		}

		/// <summary>Gets or sets a value indicating whether a <see langword="View" /> control has been created for display on the design surface.</summary>
		/// <returns>
		///   <see langword="true" />, if a control has been created for viewing on the design surface; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000044FF File Offset: 0x000026FF
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00004507 File Offset: 0x00002707
		public virtual bool ViewControlCreated
		{
			get
			{
				return this._viewControlCreated;
			}
			set
			{
				this._viewControlCreated = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the properties of the control are read-only at design time.</summary>
		/// <returns>
		///   <see langword="true" />, if the properties of the control are read-only at design time; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00004510 File Offset: 0x00002710
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00004518 File Offset: 0x00002718
		[Obsolete("The recommended alternative is to inherit from ContainerControlDesigner instead and to use an EditableDesignerRegion. Regions allow for better control of the content in the designer. http://go.microsoft.com/fwlink/?linkid=14202")]
		public bool ReadOnly
		{
			get
			{
				return this.ReadOnlyInternal;
			}
			set
			{
				this.ReadOnlyInternal = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00004521 File Offset: 0x00002721
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00004529 File Offset: 0x00002729
		internal bool ReadOnlyInternal
		{
			get
			{
				return this.readOnly;
			}
			set
			{
				this.readOnly = value;
			}
		}

		/// <summary>Gets the control designer for the Web Forms page that contains the associated control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.WebFormsRootDesigner" /> object that can be used at design time to access components on the Web Forms page that contains the control.</returns>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00004534 File Offset: 0x00002734
		protected WebFormsRootDesigner RootDesigner
		{
			get
			{
				WebFormsRootDesigner webFormsRootDesigner = null;
				ISite site = base.Component.Site;
				if (site != null)
				{
					IDesignerHost designerHost = (IDesignerHost)site.GetService(typeof(IDesignerHost));
					if (designerHost != null && designerHost.RootComponent != null)
					{
						webFormsRootDesigner = designerHost.GetDesigner(designerHost.RootComponent) as WebFormsRootDesigner;
					}
				}
				return webFormsRootDesigner;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00004588 File Offset: 0x00002788
		private bool SupportsDataBindings
		{
			get
			{
				BindableAttribute bindableAttribute = (BindableAttribute)TypeDescriptor.GetAttributes(base.Component)[typeof(BindableAttribute)];
				return bindableAttribute != null && bindableAttribute.Bindable;
			}
		}

		/// <summary>Gets an object representing the HTML markup element for the associated control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.Design.IControlDesignerTag" /> object that represents the HTML markup element for the associated control.</returns>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000045C0 File Offset: 0x000027C0
		protected IControlDesignerTag Tag
		{
			get
			{
				return this._tag;
			}
		}

		/// <summary>Gets a collection of template groups, each containing one or more template definitions.</summary>
		/// <returns>A collection of <see cref="T:System.Web.UI.Design.TemplateGroup" /> objects. The default is an empty <see cref="T:System.Web.UI.Design.TemplateGroupCollection" />.</returns>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000045C8 File Offset: 0x000027C8
		public virtual TemplateGroupCollection TemplateGroups
		{
			get
			{
				return new TemplateGroupCollection();
			}
		}

		/// <summary>Gets a value indicating whether the control designer uses a temporary preview control to generate the design-time HTML markup.</summary>
		/// <returns>
		///   <see langword="true" />, if the control designer uses a temporary copy of the control for design-time preview; otherwise, <see langword="false" />, if the control designer uses the <see cref="P:System.ComponentModel.Design.ComponentDesigner.Component" /> property for the control contained in the control designer.</returns>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000045D0 File Offset: 0x000027D0
		protected virtual bool UsePreviewControl
		{
			get
			{
				object[] customAttributes = base.GetType().GetCustomAttributes(typeof(SupportsPreviewControlAttribute), false);
				if (customAttributes.Length != 0)
				{
					SupportsPreviewControlAttribute supportsPreviewControlAttribute = (SupportsPreviewControlAttribute)customAttributes[0];
					return supportsPreviewControlAttribute.SupportsPreviewControl;
				}
				return false;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00004609 File Offset: 0x00002809
		internal IControlDesignerView View
		{
			get
			{
				return this._view;
			}
		}

		/// <summary>Gets or sets a Web server control that can be used for previewing the design-time HTML markup.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Control" /> object used by the base class to generate design-time HTML markup.</returns>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00004611 File Offset: 0x00002811
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00004649 File Offset: 0x00002849
		public Control ViewControl
		{
			get
			{
				if (!this.ViewControlCreated)
				{
					this._viewControl = (this.UsePreviewControl ? this.CreateViewControlInternal() : ((Control)base.Component));
					this.ViewControlCreated = true;
				}
				return this._viewControl;
			}
			set
			{
				this._viewControl = value;
				this.ViewControlCreated = true;
			}
		}

		/// <summary>Gets a value that indicates whether the control is visible at design time.</summary>
		/// <returns>
		///   <see langword="true" /> in all cases.</returns>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003B0F File Offset: 0x00001D0F
		protected virtual bool Visible
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the view-control object for the control designer.</summary>
		/// <returns>
		///   <see langword="null" />.</returns>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000465C File Offset: 0x0000285C
		[Obsolete("Error: This property can no longer be referenced, and is included to support existing compiled applications. The design-time element view architecture is no longer used. http://go.microsoft.com/fwlink/?linkid=14202", true)]
		protected object DesignTimeElementView
		{
			get
			{
				IHtmlControlDesignerBehavior behaviorInternal = this.BehaviorInternal;
				if (behaviorInternal != null)
				{
					return ((IControlDesignerBehavior)behaviorInternal).DesignTimeElementView;
				}
				return null;
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004680 File Offset: 0x00002880
		internal static DesignerAutoFormatCollection CreateAutoFormats(string[] schemeNames, Func<string, DesignerAutoFormat> creationDelegate)
		{
			DesignerAutoFormatCollection designerAutoFormatCollection = new DesignerAutoFormatCollection();
			foreach (string text in schemeNames)
			{
				designerAutoFormatCollection.Add(creationDelegate(text));
			}
			return designerAutoFormatCollection;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000046B8 File Offset: 0x000028B8
		private static DataTable GetSchemesTable(string schemes)
		{
			DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			dataSet.ReadXml(new XmlTextReader(new StringReader(schemes))
			{
				DtdProcessing = DtdProcessing.Ignore
			});
			DataTable dataTable = dataSet.Tables[0];
			dataTable.PrimaryKey = new DataColumn[] { dataTable.Columns["SchemeName"] };
			return dataTable;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000471C File Offset: 0x0000291C
		internal static DataRow GetSchemeDataRow(string schemeName, string schemes)
		{
			DataTable schemesTable = ControlDesigner.GetSchemesTable(schemes);
			return schemesTable.Rows.Find(schemeName);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000473C File Offset: 0x0000293C
		internal Control CreateClonedControl(IDesignerHost parseTimeDesignerHost, bool applyTheme)
		{
			string text = null;
			if (this.Tag != null)
			{
				text = this.Tag.GetOuterContent();
			}
			if (string.IsNullOrEmpty(text))
			{
				text = ControlPersister.PersistControl((Control)base.Component);
			}
			return ControlParser.ParseControl(parseTimeDesignerHost, text, applyTheme);
		}

		/// <summary>Provides a simple rectangular placeholder representation that displays the type and ID of the control.</summary>
		/// <returns>A string that contains design-time HTML markup providing basic information about the control.</returns>
		// Token: 0x0600007A RID: 122 RVA: 0x00004782 File Offset: 0x00002982
		protected string CreatePlaceHolderDesignTimeHtml()
		{
			return this.CreatePlaceHolderDesignTimeHtml(null);
		}

		/// <summary>Provides a simple rectangular placeholder representation that displays the type and ID of the control, and also additional specified instructions or information.</summary>
		/// <param name="instruction">A string that contains text and markup to add to the HTML output.</param>
		/// <returns>A string that contains design-time HTML markup providing information about the control.</returns>
		// Token: 0x0600007B RID: 123 RVA: 0x0000478C File Offset: 0x0000298C
		protected string CreatePlaceHolderDesignTimeHtml(string instruction)
		{
			string name = base.Component.GetType().Name;
			string name2 = base.Component.Site.Name;
			if (instruction == null)
			{
				instruction = string.Empty;
			}
			return string.Format(CultureInfo.InvariantCulture, ControlDesigner.PlaceHolderDesignTimeHtmlTemplate, new object[] { name, name2, instruction });
		}

		/// <summary>Creates HTML markup to display a specified error message at design time.</summary>
		/// <param name="errorMessage">The error message to include in the generated HTML markup.</param>
		/// <returns>An HTML markup string that contains the specified error message.</returns>
		// Token: 0x0600007C RID: 124 RVA: 0x000047E6 File Offset: 0x000029E6
		protected string CreateErrorDesignTimeHtml(string errorMessage)
		{
			return this.CreateErrorDesignTimeHtml(errorMessage, null);
		}

		/// <summary>Creates the HTML markup to display a specified exception error message at design time.</summary>
		/// <param name="errorMessage">The error message to include in the generated HTML string.</param>
		/// <param name="e">The exception to include in the generated HTML string.</param>
		/// <returns>HTML markup that contains the specified <paramref name="errorMessage" /> and <paramref name="e" />.</returns>
		// Token: 0x0600007D RID: 125 RVA: 0x000047F0 File Offset: 0x000029F0
		protected string CreateErrorDesignTimeHtml(string errorMessage, Exception e)
		{
			return ControlDesigner.CreateErrorDesignTimeHtml(errorMessage, e, base.Component);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004800 File Offset: 0x00002A00
		internal static string CreateErrorDesignTimeHtml(string errorMessage, Exception e, IComponent component)
		{
			string name = component.Site.Name;
			if (errorMessage == null)
			{
				errorMessage = string.Empty;
			}
			else
			{
				errorMessage = HttpUtility.HtmlEncode(errorMessage);
			}
			if (e != null)
			{
				errorMessage = errorMessage + "<br />" + HttpUtility.HtmlEncode(e.Message);
			}
			return string.Format(CultureInfo.InvariantCulture, ControlDesigner.ErrorDesignTimeHtmlTemplate, new object[]
			{
				SR.GetString("ControlDesigner_DesignTimeHtmlError"),
				HttpUtility.HtmlEncode(name),
				errorMessage
			});
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004877 File Offset: 0x00002A77
		internal string CreateInvalidParentDesignTimeHtml(Type controlType, Type requiredParentType)
		{
			return this.CreateErrorDesignTimeHtml(SR.GetString("Control_CanOnlyBePlacedInside", new object[] { controlType.Name, requiredParentType.Name }));
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000048A4 File Offset: 0x00002AA4
		private Control CreateViewControlInternal()
		{
			Control control = (Control)base.Component;
			Control control2 = this.CreateViewControl();
			control2.RenderingCompatibility = control.RenderingCompatibility;
			((IControlDesignerAccessor)control2).SetOwnerControl(control);
			this.UpdateExpressionValues(control2);
			return control2;
		}

		/// <summary>Returns a copy of the associated control for viewing or rendering on the design surface.</summary>
		/// <returns>A Web server control.</returns>
		// Token: 0x06000081 RID: 129 RVA: 0x000048DF File Offset: 0x00002ADF
		protected virtual Control CreateViewControl()
		{
			return this.CreateClonedControl((IDesignerHost)this.GetService(typeof(IDesignerHost)), true);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004900 File Offset: 0x00002B00
		private object EnsureParsedExpression(TemplateControl templateControl, ExpressionBinding eb, object parsedData)
		{
			if (parsedData == null && templateControl != null)
			{
				string text;
				Type expressionBuilderType = ExpressionEditor.GetExpressionBuilderType(eb.ExpressionPrefix, base.Component.Site, out text);
				if (expressionBuilderType != null)
				{
					try
					{
						global::System.Web.Compilation.ExpressionBuilder expressionBuilder = (global::System.Web.Compilation.ExpressionBuilder)Activator.CreateInstance(expressionBuilderType);
						ExpressionBuilderContext expressionBuilderContext = new ExpressionBuilderContext(templateControl);
						parsedData = expressionBuilder.ParseExpression(eb.Expression, eb.PropertyType, expressionBuilderContext);
					}
					catch (Exception ex)
					{
						IComponentDesignerDebugService componentDesignerDebugService = (IComponentDesignerDebugService)this.GetService(typeof(IComponentDesignerDebugService));
						if (componentDesignerDebugService != null)
						{
							componentDesignerDebugService.Fail(SR.GetString("ControlDesigner_CouldNotGetExpressionBuilder", new object[] { eb.ExpressionPrefix, ex.Message }));
						}
					}
				}
			}
			return parsedData;
		}

		/// <summary>Retrieves the coordinates of the rectangle representing the boundaries for the control as displayed on the design surface.</summary>
		/// <returns>A <see cref="T:System.Drawing.Rectangle" /> object representing the boundaries for the control on the design surface relative to the control, not the document.</returns>
		// Token: 0x06000083 RID: 131 RVA: 0x000049C0 File Offset: 0x00002BC0
		public Rectangle GetBounds()
		{
			if (this.View != null)
			{
				return this.View.GetBounds(null);
			}
			return Rectangle.Empty;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000049DC File Offset: 0x00002BDC
		internal static PropertyDescriptor GetComplexProperty(object target, string propName, out object realTarget)
		{
			realTarget = null;
			string[] array = propName.Split(new char[] { '.' });
			PropertyDescriptor propertyDescriptor = null;
			foreach (string text in array)
			{
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				propertyDescriptor = TypeDescriptor.GetProperties(target)[text];
				if (propertyDescriptor == null)
				{
					return null;
				}
				realTarget = target;
				target = propertyDescriptor.GetValue(target);
			}
			return propertyDescriptor;
		}

		/// <summary>Retrieves the HTML markup that is used to represent the control at design time.</summary>
		/// <returns>The HTML markup used to represent the control at design time.</returns>
		// Token: 0x06000085 RID: 133 RVA: 0x00004A40 File Offset: 0x00002C40
		public virtual string GetDesignTimeHtml()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			DesignTimeHtmlTextWriter designTimeHtmlTextWriter = new DesignTimeHtmlTextWriter(stringWriter);
			string text = null;
			bool flag = false;
			bool flag2 = true;
			Control control = null;
			try
			{
				control = this.ViewControl;
				flag2 = control.Visible;
				if (!flag2)
				{
					control.Visible = true;
					flag = !this.UsePreviewControl;
				}
				control.RenderControl(designTimeHtmlTextWriter);
				text = stringWriter.ToString();
			}
			catch (Exception ex)
			{
				text = this.GetErrorDesignTimeHtml(ex);
			}
			finally
			{
				if (flag)
				{
					control.Visible = flag2;
				}
			}
			if (text == null || text.Length == 0)
			{
				text = this.GetEmptyDesignTimeHtml();
			}
			return text;
		}

		/// <summary>Retrieves the HTML markup to display the control and populates the collection with the current control designer regions.</summary>
		/// <param name="regions">A collection of control designer regions for the associated control.</param>
		/// <returns>The design-time HTML markup for the associated control, including all control designer regions.</returns>
		// Token: 0x06000086 RID: 134 RVA: 0x00004AEC File Offset: 0x00002CEC
		public virtual string GetDesignTimeHtml(DesignerRegionCollection regions)
		{
			return this.GetDesignTimeHtml();
		}

		/// <summary>Returns an appropriate resource provider factory, depending on the globalization settings in the configuration file for the site.</summary>
		/// <param name="serviceProvider">An <see cref="T:System.IServiceProvider" /> object that can retrieve global and local services.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.DesignTimeResourceProviderFactory" /> object, if any are defined in the configuration file; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000087 RID: 135 RVA: 0x00004AF4 File Offset: 0x00002CF4
		public static DesignTimeResourceProviderFactory GetDesignTimeResourceProviderFactory(IServiceProvider serviceProvider)
		{
			DesignTimeResourceProviderFactory designTimeResourceProviderFactory = null;
			IWebApplication webApplication = (IWebApplication)serviceProvider.GetService(typeof(IWebApplication));
			if (webApplication != null)
			{
				Configuration configuration = webApplication.OpenWebConfiguration(true);
				if (configuration != null)
				{
					GlobalizationSection globalizationSection = configuration.GetSection("system.web/globalization") as GlobalizationSection;
					if (globalizationSection != null)
					{
						string resourceProviderFactoryType = globalizationSection.ResourceProviderFactoryType;
						if (!string.IsNullOrEmpty(resourceProviderFactoryType))
						{
							ITypeResolutionService typeResolutionService = (ITypeResolutionService)serviceProvider.GetService(typeof(ITypeResolutionService));
							if (typeResolutionService != null)
							{
								Type type = typeResolutionService.GetType(resourceProviderFactoryType, true, true);
								if (type != null)
								{
									object[] customAttributes = type.GetCustomAttributes(typeof(DesignTimeResourceProviderFactoryAttribute), true);
									if (customAttributes != null && customAttributes.Length != 0)
									{
										DesignTimeResourceProviderFactoryAttribute designTimeResourceProviderFactoryAttribute = customAttributes[0] as DesignTimeResourceProviderFactoryAttribute;
										string factoryTypeName = designTimeResourceProviderFactoryAttribute.FactoryTypeName;
										if (!string.IsNullOrEmpty(factoryTypeName))
										{
											Type type2 = typeResolutionService.GetType(factoryTypeName, true, true);
											if (type2 != null && typeof(DesignTimeResourceProviderFactory).IsAssignableFrom(type2))
											{
												try
												{
													designTimeResourceProviderFactory = (DesignTimeResourceProviderFactory)Activator.CreateInstance(type2);
												}
												catch (Exception ex)
												{
													if (serviceProvider != null)
													{
														IComponentDesignerDebugService componentDesignerDebugService = (IComponentDesignerDebugService)serviceProvider.GetService(typeof(IComponentDesignerDebugService));
														if (componentDesignerDebugService != null)
														{
															componentDesignerDebugService.Fail(SR.GetString("ControlDesigner_CouldNotGetDesignTimeResourceProviderFactory", new object[] { factoryTypeName, ex.Message }));
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			if (designTimeResourceProviderFactory == null)
			{
				IDesignTimeResourceProviderFactoryService designTimeResourceProviderFactoryService = (IDesignTimeResourceProviderFactoryService)serviceProvider.GetService(typeof(IDesignTimeResourceProviderFactoryService));
				if (designTimeResourceProviderFactoryService != null)
				{
					designTimeResourceProviderFactory = designTimeResourceProviderFactoryService.GetFactory();
				}
			}
			return designTimeResourceProviderFactory;
		}

		/// <summary>Returns the content for an editable region of the design-time view of the associated control.</summary>
		/// <param name="region">The <see cref="T:System.Web.UI.Design.EditableDesignerRegion" /> object to get content for.</param>
		/// <returns>The persisted content for the region, if the control designer supports editable regions; otherwise, an empty string ("").</returns>
		// Token: 0x06000088 RID: 136 RVA: 0x00003930 File Offset: 0x00001B30
		public virtual string GetEditableDesignerRegionContent(EditableDesignerRegion region)
		{
			return string.Empty;
		}

		/// <summary>Retrieves the HTML markup to represent a Web server control at design time that will have no visual representation at run time.</summary>
		/// <returns>The HTML markup used to represent a control at design time that would otherwise have no visual representation. The default is a rectangle that contains the type and ID of the component.</returns>
		// Token: 0x06000089 RID: 137 RVA: 0x00004C90 File Offset: 0x00002E90
		protected virtual string GetEmptyDesignTimeHtml()
		{
			string name = base.Component.GetType().Name;
			string name2 = base.Component.Site.Name;
			if (name2 != null && name2.Length > 0)
			{
				return string.Concat(new string[] { "[ ", name, " \"", name2, "\" ]" });
			}
			return "[ " + name + " ]";
		}

		/// <summary>Retrieves the HTML markup that provides information about the specified exception.</summary>
		/// <param name="e">The exception that occurred.</param>
		/// <returns>The design-time HTML markup for the specified exception.</returns>
		// Token: 0x0600008A RID: 138 RVA: 0x00004D07 File Offset: 0x00002F07
		protected virtual string GetErrorDesignTimeHtml(Exception e)
		{
			return this.CreateErrorDesignTimeHtml(SR.GetString("ControlDesigner_UnhandledException"), e);
		}

		/// <summary>Retrieves the persistable inner HTML markup of the control.</summary>
		/// <returns>The persistable inner HTML markup of the control.</returns>
		// Token: 0x0600008B RID: 139 RVA: 0x00004D1A File Offset: 0x00002F1A
		[Obsolete("The recommended alternative is GetPersistenceContent(). http://go.microsoft.com/fwlink/?linkid=14202")]
		public virtual string GetPersistInnerHtml()
		{
			return this.GetPersistInnerHtmlInternal();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004D24 File Offset: 0x00002F24
		internal virtual string GetPersistInnerHtmlInternal()
		{
			if (this._localizedInnerContent != null)
			{
				return this._localizedInnerContent;
			}
			if (!this.IsDirtyInternal)
			{
				return null;
			}
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			this.IsDirtyInternal = false;
			return ControlSerializer.SerializeInnerContents((Control)base.Component, designerHost);
		}

		/// <summary>Retrieves the persistable inner HTML markup of the control at design time.</summary>
		/// <returns>A string representing the persistable inner HTML markup for the associated control. The default is <see langword="null" />.</returns>
		// Token: 0x0600008D RID: 141 RVA: 0x00004D78 File Offset: 0x00002F78
		public virtual string GetPersistenceContent()
		{
			return this.GetPersistInnerHtml();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004D80 File Offset: 0x00002F80
		internal void HideAllPropertiesUnlessExcluded(IDictionary properties, string[] propertiesToExclude)
		{
			ICollection values = properties.Values;
			if (values != null)
			{
				object[] array = new object[values.Count];
				values.CopyTo(array, 0);
				for (int i = 0; i < array.Length; i++)
				{
					PropertyDescriptor prop = (PropertyDescriptor)array[i];
					if (prop != null && !Array.Exists<string>(propertiesToExclude, (string s) => prop.Name.Equals(s, StringComparison.OrdinalIgnoreCase)))
					{
						properties[prop.Name] = TypeDescriptor.CreateProperty(prop.ComponentType, prop, new Attribute[] { BrowsableAttribute.No });
					}
				}
			}
		}

		/// <summary>Uses the provided resource writer to persist the localizable properties of the associated control to a resource in the design host.</summary>
		/// <param name="resourceWriter">An object derived from the <see cref="T:System.Web.UI.Design.IDesignTimeResourceWriter" /> object that is used to write resources into the design-time response stream.</param>
		// Token: 0x0600008F RID: 143 RVA: 0x00004E28 File Offset: 0x00003028
		public void Localize(IDesignTimeResourceWriter resourceWriter)
		{
			this.OnComponentChanging(base.Component, new ComponentChangingEventArgs(base.Component, null));
			string text2;
			string text = ControlLocalizer.LocalizeControl((Control)base.Component, resourceWriter, out text2);
			if (!string.IsNullOrEmpty(text))
			{
				this.SetTagAttribute("meta:resourcekey", text, true);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				this._localizedInnerContent = text2;
			}
			this.OnComponentChanged(base.Component, new ComponentChangedEventArgs(base.Component, null, null, null));
		}

		/// <summary>Retrieves an object that contains the design-time markup for the content and regions of the specified control.</summary>
		/// <param name="control">A <see cref="T:System.Web.UI.Control" /> object.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.ViewRendering" /> object.</returns>
		// Token: 0x06000090 RID: 144 RVA: 0x00004EA0 File Offset: 0x000030A0
		public static ViewRendering GetViewRendering(Control control)
		{
			ControlDesigner controlDesigner = null;
			ISite site = control.Site;
			if (site != null)
			{
				IDesignerHost designerHost = (IDesignerHost)site.GetService(typeof(IDesignerHost));
				controlDesigner = designerHost.GetDesigner(control) as ControlDesigner;
			}
			return ControlDesigner.GetViewRendering(controlDesigner);
		}

		/// <summary>Retrieves an object that contains the design-time markup for the content and regions of the associated control for the specified control designer.</summary>
		/// <param name="designer">A control designer that derives from <see cref="T:System.Web.UI.Design.ControlDesigner" />.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.ViewRendering" /> object.</returns>
		// Token: 0x06000091 RID: 145 RVA: 0x00004EE4 File Offset: 0x000030E4
		public static ViewRendering GetViewRendering(ControlDesigner designer)
		{
			string text = string.Empty;
			DesignerRegionCollection designerRegionCollection = new DesignerRegionCollection();
			bool flag = true;
			if (designer != null)
			{
				bool flag2 = false;
				if (designer.View != null)
				{
					flag2 = designer.View.SupportsRegions;
				}
				try
				{
					designer.ViewControlCreated = false;
					if (flag2)
					{
						text = designer.GetDesignTimeHtml(designerRegionCollection);
					}
					else
					{
						text = designer.GetDesignTimeHtml();
					}
					flag = designer.Visible;
				}
				catch (Exception ex)
				{
					designerRegionCollection.Clear();
					try
					{
						text = designer.GetErrorDesignTimeHtml(ex);
					}
					catch (Exception ex2)
					{
						text = designer.CreateErrorDesignTimeHtml(ex2.Message);
					}
					flag = true;
				}
			}
			return new ViewRendering(text, designerRegionCollection, flag);
		}

		/// <summary>Retrieves an object that contains the design-time markup for the content and regions of the associated control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.ViewRendering" /> object.</returns>
		// Token: 0x06000092 RID: 146 RVA: 0x00004F8C File Offset: 0x0000318C
		public ViewRendering GetViewRendering()
		{
			EditableDesignerRegion editableDesignerRegion = null;
			if (this.View != null)
			{
				editableDesignerRegion = this.View.ContainingRegion as EditableDesignerRegion;
			}
			ViewRendering viewRendering;
			if (editableDesignerRegion != null)
			{
				viewRendering = editableDesignerRegion.GetChildViewRendering((Control)base.Component);
			}
			else
			{
				viewRendering = ControlDesigner.GetViewRendering(this);
			}
			return viewRendering;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004FD5 File Offset: 0x000031D5
		private void IgnoreComponentChanges(bool ignore)
		{
			this._ignoreComponentChangesCount += (ignore ? 1 : (-1));
		}

		/// <summary>Initializes the control designer and loads the specified component.</summary>
		/// <param name="component">The control being designed.</param>
		// Token: 0x06000094 RID: 148 RVA: 0x00004FEC File Offset: 0x000031EC
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(Control));
			base.Initialize(component);
			if (this.RootDesigner != null)
			{
				this.RootDesigner.GetControlViewAndTag((Control)base.Component, out this._view, out this._tag);
				if (this._view != null)
				{
					this._view.ViewEvent += this.OnViewEvent;
				}
			}
			base.Expressions.Changed += this.OnExpressionsChanged;
			this.isWebControl = component is WebControl;
			this.UpdateExpressionValues(component);
			this.SetDesignTimeRenderingCompatibility((Control)base.Component);
		}

		/// <summary>Invalidates the whole area of the control that is displayed on the design surface and signals the control designer to redraw the control.</summary>
		// Token: 0x06000095 RID: 149 RVA: 0x00005097 File Offset: 0x00003297
		public void Invalidate()
		{
			if (this.View != null)
			{
				this.Invalidate(this.View.GetBounds(null));
			}
		}

		/// <summary>Invalidates the specified area of the control that is displayed on the design surface and signals the control designer to redraw the control.</summary>
		/// <param name="rectangle">A <see cref="T:System.Drawing.Rectangle" /> object that represents the area to invalidate, relative to the upper-left corner of the control.</param>
		// Token: 0x06000096 RID: 150 RVA: 0x000050B3 File Offset: 0x000032B3
		public void Invalidate(Rectangle rectangle)
		{
			if (this.View != null)
			{
				this.View.Invalidate(rectangle);
			}
		}

		/// <summary>Wraps a series of changes into a transaction, using the specified parameters that can be rolled back as a unit with the undo functionality of the design host.</summary>
		/// <param name="component">The control associated with the control designer.</param>
		/// <param name="callback">A <see cref="T:System.Web.UI.Design.TransactedChangeCallback" /> object representing a function to call in the control designer as part of the transaction.</param>
		/// <param name="context">An object that contains the argument for callback.</param>
		/// <param name="description">A description of the effect of allowing the transaction to complete, which is used by the design host to give the user an opportunity to cancel the transaction.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="component" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="callback" /> is <see langword="null" />.</exception>
		// Token: 0x06000097 RID: 151 RVA: 0x000050C9 File Offset: 0x000032C9
		public static void InvokeTransactedChange(IComponent component, TransactedChangeCallback callback, object context, string description)
		{
			ControlDesigner.InvokeTransactedChange(component, callback, context, description, null);
		}

		/// <summary>Wraps a series of changes into a transaction, using the specified parameters that can be rolled back as a unit with the undo functionality of the design host.</summary>
		/// <param name="component">The control associated with the control designer.</param>
		/// <param name="callback">A <see cref="T:System.Web.UI.Design.TransactedChangeCallback" /> object representing a function to call in the control designer as part of the transaction.</param>
		/// <param name="context">An object that contains the argument for callback.</param>
		/// <param name="description">A description of the effect of allowing the transaction to complete, which is used by the design host to give the user an opportunity to cancel the transaction.</param>
		/// <param name="member">A <see cref="T:System.ComponentModel.MemberDescriptor" /> object (typically, either an <see cref="T:System.ComponentModel.EventDescriptor" /> or a <see cref="T:System.ComponentModel.PropertyDescriptor" /> object) that describes the member of the associated control that is being invoked as part of the transaction.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="component" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="callback" /> is <see langword="null" />.</exception>
		// Token: 0x06000098 RID: 152 RVA: 0x000050D5 File Offset: 0x000032D5
		public static void InvokeTransactedChange(IComponent component, TransactedChangeCallback callback, object context, string description, MemberDescriptor member)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			ControlDesigner.InvokeTransactedChange(component.Site, component, callback, context, description, member);
		}

		/// <summary>Wraps a series of changes into a transaction, using the specified parameters that can be rolled back as a unit with the undo functionality of the design host.</summary>
		/// <param name="serviceProvider">An <see cref="T:System.IServiceProvider" /> object representing the design host that provides control designer services for the associated control.</param>
		/// <param name="component">The control associated with the control designer.</param>
		/// <param name="callback">A <see cref="T:System.Web.UI.Design.TransactedChangeCallback" /> object representing a function to call in the control designer as part of the transaction.</param>
		/// <param name="context">An object that contains the argument for callback.</param>
		/// <param name="description">A description of the effect of allowing the transaction to complete, which is used by the design host to give the user an opportunity to cancel the transaction.</param>
		/// <param name="member">A <see cref="T:System.ComponentModel.MemberDescriptor" /> object (typically either an <see cref="T:System.ComponentModel.EventDescriptor" /> or a <see cref="T:System.ComponentModel.PropertyDescriptor" /> object) that describes the member of the associated control that is being invoked as part of the transaction.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="component" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="callback" /> is <see langword="null" />.  
		/// -or-  
		/// <paramref name="serviceProvider" /> is <see langword="null" />.</exception>
		// Token: 0x06000099 RID: 153 RVA: 0x000050F8 File Offset: 0x000032F8
		public static void InvokeTransactedChange(IServiceProvider serviceProvider, IComponent component, TransactedChangeCallback callback, object context, string description, MemberDescriptor member)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (serviceProvider == null)
			{
				throw new ArgumentException(SR.GetString("ControlDesigner_TransactedChangeRequiresServiceProvider"), "serviceProvider");
			}
			IDesignerHost designerHost = (IDesignerHost)serviceProvider.GetService(typeof(IDesignerHost));
			using (DesignerTransaction designerTransaction = designerHost.CreateTransaction(description))
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)serviceProvider.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					try
					{
						componentChangeService.OnComponentChanging(component, member);
					}
					catch (CheckoutException ex)
					{
						if (ex == CheckoutException.Canceled)
						{
							return;
						}
						throw ex;
					}
				}
				ControlDesigner controlDesigner = designerHost.GetDesigner(component) as ControlDesigner;
				bool flag = false;
				try
				{
					if (controlDesigner != null)
					{
						controlDesigner.IgnoreComponentChanges(true);
					}
					if (callback(context))
					{
						if (controlDesigner != null)
						{
							flag = true;
							controlDesigner.IgnoreComponentChanges(false);
						}
						if (componentChangeService != null)
						{
							componentChangeService.OnComponentChanged(component, member, null, null);
						}
						TypeDescriptor.Refresh(component);
						designerTransaction.Commit();
					}
				}
				finally
				{
					if (controlDesigner != null && !flag)
					{
						controlDesigner.IgnoreComponentChanges(false);
					}
				}
			}
		}

		/// <summary>Retrieves a value indicating whether the specified property on the associated control is data-bound.</summary>
		/// <param name="propName">The property to test for data binding.</param>
		/// <returns>
		///   <see langword="true" />, if the property is data-bound; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600009A RID: 154 RVA: 0x0000521C File Offset: 0x0000341C
		[Obsolete("The recommended alternative is DataBindings.Contains(string). The DataBindings collection allows more control of the databindings associated with the control. http://go.microsoft.com/fwlink/?linkid=14202")]
		public bool IsPropertyBound(string propName)
		{
			return base.DataBindings[propName] != null;
		}

		/// <summary>Called when a predefined, automatic formatting scheme has been applied to the associated control.</summary>
		/// <param name="appliedAutoFormat">A <see cref="T:System.Web.UI.Design.DesignerAutoFormat" /> object that defines a style.</param>
		// Token: 0x0600009B RID: 155 RVA: 0x00003937 File Offset: 0x00001B37
		public virtual void OnAutoFormatApplied(DesignerAutoFormat appliedAutoFormat)
		{
		}

		/// <summary>Adds properties to or removes properties from the Properties grid in a design host at design time or provides new design-time properties that might correspond to properties on the associated control.</summary>
		/// <param name="properties">The properties for the class of the component.</param>
		// Token: 0x0600009C RID: 156 RVA: 0x00005230 File Offset: 0x00003430
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties["ID"];
			if (propertyDescriptor != null)
			{
				properties["ID"] = TypeDescriptor.CreateProperty(base.GetType(), propertyDescriptor, ControlDesigner.emptyAttrs);
			}
			propertyDescriptor = (PropertyDescriptor)properties["SkinID"];
			if (propertyDescriptor != null)
			{
				properties["SkinID"] = TypeDescriptor.CreateProperty(propertyDescriptor.ComponentType, propertyDescriptor, new Attribute[]
				{
					new TypeConverterAttribute(typeof(SkinIDTypeConverter))
				});
			}
			if (this.InTemplateMode)
			{
				if (this.HidePropertiesInTemplateMode)
				{
					this.HideAllPropertiesUnlessExcluded(properties, this.DefaultEnabledPropertyInGrid);
				}
				propertyDescriptor = (PropertyDescriptor)properties["ID"];
				if (propertyDescriptor != null)
				{
					properties[propertyDescriptor.Name] = TypeDescriptor.CreateProperty(propertyDescriptor.ComponentType, propertyDescriptor, new Attribute[] { ReadOnlyAttribute.Yes });
				}
			}
		}

		/// <summary>Called when the data-binding collection changes.</summary>
		/// <param name="propName">The property to test for changes in its bindings collection.</param>
		// Token: 0x0600009D RID: 157 RVA: 0x00005310 File Offset: 0x00003510
		[Obsolete("The recommended alternative is to handle the Changed event on the DataBindings collection. The DataBindings collection allows more control of the databindings associated with the control. http://go.microsoft.com/fwlink/?linkid=14202")]
		protected override void OnBindingsCollectionChanged(string propName)
		{
			if (this.Tag == null)
			{
				return;
			}
			DataBindingCollection dataBindings = base.DataBindings;
			if (propName != null)
			{
				DataBinding dataBinding = dataBindings[propName];
				string text = propName.Replace('.', '-');
				if (dataBinding == null)
				{
					this.Tag.RemoveAttribute(text);
					return;
				}
				string text2 = "<%# " + dataBinding.Expression + " %>";
				this.Tag.SetAttribute(text, text2);
				if (text.IndexOf('-') < 0)
				{
					this.ResetPropertyValue(text, false);
					return;
				}
			}
			else
			{
				string[] removedBindings = dataBindings.RemovedBindings;
				foreach (string text3 in removedBindings)
				{
					string text4 = text3.Replace('.', '-');
					this.Tag.RemoveAttribute(text4);
				}
				foreach (object obj in dataBindings)
				{
					DataBinding dataBinding2 = (DataBinding)obj;
					string text5 = "<%# " + dataBinding2.Expression + " %>";
					string text6 = dataBinding2.PropertyName.Replace('.', '-');
					this.Tag.SetAttribute(text6, text5);
					if (text6.IndexOf('-') < 0)
					{
						this.ResetPropertyValue(text6, false);
					}
				}
			}
		}

		/// <summary>Called by the design host when the user clicks the associated control at design time.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.Design.DesignerRegionMouseEventArgs" /> object that specifies the location and, possibly, the control designer region that the user clicked.</param>
		// Token: 0x0600009E RID: 158 RVA: 0x00003937 File Offset: 0x00001B37
		protected virtual void OnClick(DesignerRegionMouseEventArgs e)
		{
		}

		/// <summary>Called when the associated control changes.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="ce">A <see cref="T:System.ComponentModel.Design.ComponentChangedEventArgs" /> object that contains the event data.</param>
		// Token: 0x0600009F RID: 159 RVA: 0x00005464 File Offset: 0x00003664
		public virtual void OnComponentChanged(object sender, ComponentChangedEventArgs ce)
		{
			if (this.IsIgnoringComponentChanges)
			{
				return;
			}
			IComponent component = base.Component;
			if (base.DesignTimeElementInternal == null)
			{
				return;
			}
			MemberDescriptor member = ce.Member;
			if (member != null)
			{
				PropertyDescriptor propertyDescriptor = member as PropertyDescriptor;
				BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public;
				if (propertyDescriptor == null || component.GetType().GetProperty(propertyDescriptor.Name, bindingFlags) == null || (ce.NewValue != null && ce.NewValue == ce.OldValue))
				{
					return;
				}
				if (propertyDescriptor.SerializationVisibility != DesignerSerializationVisibility.Hidden)
				{
					this.IsDirtyInternal = true;
					PersistenceModeAttribute persistenceModeAttribute = (PersistenceModeAttribute)member.Attributes[typeof(PersistenceModeAttribute)];
					PersistenceMode mode = persistenceModeAttribute.Mode;
					if (mode == PersistenceMode.Attribute || mode == PersistenceMode.InnerDefaultProperty || mode == PersistenceMode.EncodedInnerDefaultProperty)
					{
						string name = member.Name;
						if (ce.Component == base.Component)
						{
							if (base.DataBindings.Contains(name))
							{
								base.DataBindings.Remove(name, false);
								this.RemoveTagAttribute(name, true);
							}
							if (base.Expressions.Contains(name))
							{
								ExpressionBinding expressionBinding = base.Expressions[name];
								if (!expressionBinding.Generated)
								{
									base.Expressions.Remove(name, false);
									this.RemoveTagAttribute(name, true);
								}
								this._expressionsChanged = true;
							}
						}
						Control control = (Control)ce.Component;
						IDesignerHost designerHost = null;
						if (control.Site != null)
						{
							designerHost = (IDesignerHost)control.Site.GetService(typeof(IDesignerHost));
						}
						if (designerHost != null)
						{
							ArrayList controlPersistedAttribute = ControlSerializer.GetControlPersistedAttribute(control, propertyDescriptor, designerHost);
							this.PersistAttributes(controlPersistedAttribute);
						}
					}
				}
			}
			else
			{
				this.IsDirtyInternal = true;
				Control control2 = (Control)ce.Component;
				IDesignerHost designerHost2 = null;
				if (control2.Site != null)
				{
					designerHost2 = (IDesignerHost)control2.Site.GetService(typeof(IDesignerHost));
				}
				foreach (object obj in base.Expressions.RemovedBindings)
				{
					string text = (string)obj;
					object obj2;
					PropertyDescriptor complexProperty = ControlDesigner.GetComplexProperty(base.Component, text, out obj2);
					if (complexProperty != null)
					{
						this.IgnoreComponentChanges(true);
						try
						{
							complexProperty.ResetValue(obj2);
						}
						finally
						{
							this.IgnoreComponentChanges(false);
						}
					}
				}
				if (designerHost2 != null)
				{
					ArrayList controlPersistedAttributes = ControlSerializer.GetControlPersistedAttributes(control2, designerHost2);
					this.PersistAttributes(controlPersistedAttributes);
				}
				foreach (object obj3 in base.DataBindings)
				{
					DataBinding dataBinding = (DataBinding)obj3;
					if (dataBinding.PropertyName.IndexOf('.') < 0)
					{
						this.ResetPropertyValue(dataBinding.PropertyName, false);
					}
				}
				base.OnBindingsCollectionChangedInternal(null);
				this._expressionsChanged = true;
			}
			if (this._expressionsChanged)
			{
				this.UpdateExpressionValues(base.Component);
			}
			this.UpdateDesignTimeHtml();
		}

		/// <summary>Represents the method that will handle the <see cref="E:System.ComponentModel.Design.IComponentChangeService.ComponentChanging" /> event for the associated control.</summary>
		/// <param name="sender">The object that is the source of the event.</param>
		/// <param name="ce">A <see cref="T:System.ComponentModel.Design.ComponentChangedEventArgs" /> object that contains the event data.</param>
		// Token: 0x060000A0 RID: 160 RVA: 0x00003937 File Offset: 0x00001B37
		public virtual void OnComponentChanging(object sender, ComponentChangingEventArgs ce)
		{
		}

		/// <summary>Called when the associated Web server control has been resized in the design host at design time.</summary>
		// Token: 0x060000A1 RID: 161 RVA: 0x00003937 File Offset: 0x00001B37
		[Obsolete("The recommended alternative is OnComponentChanged(). OnComponentChanged is called when any property of the control is changed. http://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual void OnControlResize()
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000576C File Offset: 0x0000396C
		private void OnExpressionsChanged(object sender, EventArgs e)
		{
			this._expressionsChanged = true;
		}

		/// <summary>Called when the control designer draws the associated control on the design surface, if the <see cref="F:System.Web.UI.Design.ViewFlags.CustomPaint" /> value is <see langword="true" />.</summary>
		/// <param name="e">A <see cref="T:System.Windows.Forms.PaintEventArgs" /> object that specifies the graphics and rectangle boundaries used to draw the control.</param>
		// Token: 0x060000A3 RID: 163 RVA: 0x00003937 File Offset: 0x00001B37
		protected virtual void OnPaint(PaintEventArgs e)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005778 File Offset: 0x00003978
		private void OnViewEvent(object sender, ViewEventArgs e)
		{
			if (e.EventType == ViewEvent.Click)
			{
				this.OnClick((DesignerRegionMouseEventArgs)e.EventArgs);
				return;
			}
			if (e.EventType == ViewEvent.Paint)
			{
				this.OnPaint((PaintEventArgs)e.EventArgs);
				return;
			}
			if (e.EventType == ViewEvent.TemplateModeChanged)
			{
				TemplateModeChangedEventArgs e2 = (TemplateModeChangedEventArgs)e.EventArgs;
				this._inTemplateMode = e2.NewTemplateGroup != null;
				TypeDescriptor.Refresh(base.Component);
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000057F8 File Offset: 0x000039F8
		private void PersistAttributes(ArrayList attributes)
		{
			foreach (object obj in attributes)
			{
				Triplet triplet = (Triplet)obj;
				string text = Convert.ToString(triplet.Second, CultureInfo.InvariantCulture);
				string text2 = triplet.First.ToString();
				if (text2 == null || text2.Length > 0)
				{
					text = text2 + ":" + text;
				}
				if (triplet.Third == null)
				{
					this.RemoveTagAttribute(text, true);
				}
				else
				{
					string text3 = Convert.ToString(triplet.Third, CultureInfo.InvariantCulture);
					this.SetTagAttribute(text, text3, true);
				}
			}
		}

		/// <summary>Raises the <see cref="M:System.Web.UI.Design.ControlDesigner.OnControlResize" /> event.</summary>
		// Token: 0x060000A6 RID: 166 RVA: 0x000058AC File Offset: 0x00003AAC
		[Obsolete("Use of this method is not recommended because resizing is handled by the OnComponentChanged() method. http://go.microsoft.com/fwlink/?linkid=14202")]
		public void RaiseResizeEvent()
		{
			this.OnControlResize();
		}

		/// <summary>Registers internal data in a cloned control.</summary>
		/// <param name="original">The control associated with the control designer.</param>
		/// <param name="clone">The cloned copy of the associated control.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="original" /> is null.  
		/// -or-  
		/// <paramref name="clone" /> is null.</exception>
		// Token: 0x060000A7 RID: 167 RVA: 0x000058B4 File Offset: 0x00003AB4
		public void RegisterClone(object original, object clone)
		{
			if (original == null)
			{
				throw new ArgumentNullException("original");
			}
			if (clone == null)
			{
				throw new ArgumentNullException("clone");
			}
			ControlBuilder controlBuilder = ((IControlBuilderAccessor)base.Component).ControlBuilder;
			if (controlBuilder != null)
			{
				ObjectPersistData objectPersistData = controlBuilder.GetObjectPersistData();
				objectPersistData.BuiltObjects[clone] = objectPersistData.BuiltObjects[original];
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005910 File Offset: 0x00003B10
		private void ResetPropertyValue(string property, bool useInstance)
		{
			PropertyDescriptor propertyDescriptor;
			if (useInstance)
			{
				propertyDescriptor = TypeDescriptor.GetProperties(base.Component)[property];
			}
			else
			{
				propertyDescriptor = TypeDescriptor.GetProperties(base.Component.GetType())[property];
			}
			if (propertyDescriptor != null)
			{
				this.IgnoreComponentChanges(true);
				try
				{
					propertyDescriptor.ResetValue(base.Component);
				}
				finally
				{
					this.IgnoreComponentChanges(false);
				}
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005980 File Offset: 0x00003B80
		private void RemoveTagAttribute(string name, bool ignoreCase)
		{
			if (this.Tag != null)
			{
				this.Tag.RemoveAttribute(name);
				return;
			}
			this.BehaviorInternal.RemoveAttribute(name, ignoreCase);
		}

		/// <summary>Specifies the content for an editable region of the control at design time.</summary>
		/// <param name="region">An editable design region contained within the control.</param>
		/// <param name="content">The content to assign for the editable design region.</param>
		// Token: 0x060000AA RID: 170 RVA: 0x00003937 File Offset: 0x00001B37
		public virtual void SetEditableDesignerRegionContent(EditableDesignerRegion region, string content)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000059A4 File Offset: 0x00003BA4
		private void SetDesignTimeRenderingCompatibility(Control control)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProvider(control).GetTypeDescriptor(control).GetProperties()
				.Find("RenderingCompatibility", false);
			bool flag = propertyDescriptor == null;
			if (flag)
			{
				control.RenderingCompatibility = new Version(3, 5);
				return;
			}
			if (control.Site == null)
			{
				return;
			}
			IWebApplication webApplication = (IWebApplication)control.Site.GetService(typeof(IWebApplication));
			if (webApplication != null)
			{
				Configuration configuration = webApplication.OpenWebConfiguration(true);
				PagesSection pagesSection = (PagesSection)configuration.GetSection("system.web/pages");
				if (pagesSection != null)
				{
					control.RenderingCompatibility = pagesSection.ControlRenderingCompatibilityVersion;
				}
			}
		}

		/// <summary>Specifies the content for an editable region in the design-time view of the control.</summary>
		/// <param name="region">An editable design region contained within the design-time view of the control.</param>
		/// <param name="content">The content to assign for the editable design region.</param>
		// Token: 0x060000AC RID: 172 RVA: 0x00005A36 File Offset: 0x00003C36
		protected void SetRegionContent(EditableDesignerRegion region, string content)
		{
			if (this.View != null)
			{
				this.View.SetRegionContent(region, content);
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005A4D File Offset: 0x00003C4D
		private void SetTagAttribute(string name, object value, bool ignoreCase)
		{
			if (this.Tag != null)
			{
				this.Tag.SetAttribute(name, value.ToString());
				return;
			}
			this.BehaviorInternal.SetAttribute(name, value, ignoreCase);
		}

		/// <summary>Assigns the specified bitwise <see cref="T:System.Web.UI.Design.ViewFlags" /> enumeration to the specified flag value.</summary>
		/// <param name="viewFlags">A <see cref="T:System.Web.UI.Design.ViewFlags" /> value.</param>
		/// <param name="setFlag">
		///   <see langword="true" /> to set the flag, <see langword="false" /> to remove the flag.</param>
		// Token: 0x060000AE RID: 174 RVA: 0x00005A78 File Offset: 0x00003C78
		protected void SetViewFlags(ViewFlags viewFlags, bool setFlag)
		{
			if (this.View != null)
			{
				this.View.SetFlags(viewFlags, setFlag);
			}
		}

		/// <summary>Refreshes the design-time HTML markup for the associated Web server control by calling the <see cref="Overload:System.Web.UI.Design.ControlDesigner.GetDesignTimeHtml" /> method.</summary>
		// Token: 0x060000AF RID: 175 RVA: 0x00005A90 File Offset: 0x00003C90
		public virtual void UpdateDesignTimeHtml()
		{
			if (this.View != null)
			{
				this.View.Update();
				return;
			}
			if (this.ReadOnlyInternal)
			{
				IHtmlControlDesignerBehavior behaviorInternal = this.BehaviorInternal;
				if (behaviorInternal != null)
				{
					((IControlDesignerBehavior)behaviorInternal).DesignTimeHtml = this.GetDesignTimeHtml();
				}
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005AD4 File Offset: 0x00003CD4
		private void UpdateExpressionValues(IComponent target)
		{
			IExpressionsAccessor expressionsAccessor = target as IExpressionsAccessor;
			TemplateControl templateControl = null;
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				templateControl = designerHost.RootComponent as TemplateControl;
			}
			foreach (object obj in expressionsAccessor.Expressions)
			{
				ExpressionBinding expressionBinding = (ExpressionBinding)obj;
				if (!expressionBinding.Generated)
				{
					string propertyName = expressionBinding.PropertyName;
					object obj2;
					PropertyDescriptor complexProperty = ControlDesigner.GetComplexProperty(target, propertyName, out obj2);
					if (complexProperty != null)
					{
						this.IgnoreComponentChanges(true);
						try
						{
							ExpressionEditor expressionEditor = ExpressionEditor.GetExpressionEditor(expressionBinding.ExpressionPrefix, target.Site);
							if (expressionEditor != null)
							{
								object obj3 = this.EnsureParsedExpression(templateControl, expressionBinding, expressionBinding.ParsedExpressionData);
								object obj4 = expressionEditor.EvaluateExpression(expressionBinding.Expression, obj3, complexProperty.PropertyType, target.Site);
								if (obj4 != null)
								{
									if (obj4 is string)
									{
										TypeConverter converter = complexProperty.Converter;
										if (converter != null && converter.CanConvertFrom(typeof(string)))
										{
											obj4 = converter.ConvertFromInvariantString((string)obj4);
										}
									}
									complexProperty.SetValue(obj2, obj4);
								}
								else
								{
									complexProperty.SetValue(obj2, SR.GetString("ExpressionEditor_ExpressionBound", new object[] { expressionBinding.Expression }));
								}
							}
							else
							{
								complexProperty.SetValue(obj2, SR.GetString("ExpressionEditor_ExpressionBound", new object[] { expressionBinding.Expression }));
							}
						}
						catch
						{
						}
						finally
						{
							this.IgnoreComponentChanges(false);
						}
					}
				}
			}
			this._expressionsChanged = false;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005CBC File Offset: 0x00003EBC
		internal bool UseRegions(DesignerRegionCollection regions, ITemplate componentTemplate)
		{
			return this.UseRegionsCore(regions) && componentTemplate != null;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005CDC File Offset: 0x00003EDC
		internal bool UseRegions(DesignerRegionCollection regions, ITemplate componentTemplate, ITemplate viewControlTemplate)
		{
			bool flag = componentTemplate == null && viewControlTemplate != null;
			return this.UseRegionsCore(regions) && !flag;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005D08 File Offset: 0x00003F08
		private bool UseRegionsCore(DesignerRegionCollection regions)
		{
			return regions != null && this.View != null && this.View.SupportsRegions;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005D30 File Offset: 0x00003F30
		internal static void VerifyInitializeArgument(IComponent component, Type expectedType)
		{
			if (!expectedType.IsInstanceOfType(component))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("ControlDesigner_ArgumentMustBeOfType"), new object[] { expectedType.FullName }), "component");
			}
		}

		// Token: 0x040000C5 RID: 197
		internal static readonly string ErrorDesignTimeHtmlTemplate = "<table cellpadding=\"4\" cellspacing=\"0\" style=\"font: messagebox; color: buttontext; background-color: buttonface; border: solid 1px; border-top-color: buttonhighlight; border-left-color: buttonhighlight; border-bottom-color: buttonshadow; border-right-color: buttonshadow\">\r\n                <tr><td nowrap><span style=\"font-weight: bold; color: red\">{0}</span> - {1}</td></tr>\r\n                <tr><td>{2}</td></tr>\r\n              </table>";

		// Token: 0x040000C6 RID: 198
		private static readonly string PlaceHolderDesignTimeHtmlTemplate = "<table cellpadding=4 cellspacing=0 style=\"font:messagebox;color:buttontext;background-color:buttonface;border: solid 1px;border-top-color:buttonhighlight;border-left-color:buttonhighlight;border-bottom-color:buttonshadow;border-right-color:buttonshadow\">\r\n              <tr><td nowrap><span style=\"font-weight:bold\">{0}</span> - {1}</td></tr>\r\n              <tr><td>{2}</td></tr>\r\n            </table>";

		// Token: 0x040000C7 RID: 199
		private readonly string[] DefaultEnabledPropertyInGrid = new string[] { "ID" };

		// Token: 0x040000C8 RID: 200
		private bool isWebControl;

		// Token: 0x040000C9 RID: 201
		private bool readOnly = true;

		// Token: 0x040000CA RID: 202
		private bool fDirty;

		// Token: 0x040000CB RID: 203
		private int _ignoreComponentChangesCount;

		// Token: 0x040000CC RID: 204
		private bool _inTemplateMode;

		// Token: 0x040000CD RID: 205
		private Control _viewControl;

		// Token: 0x040000CE RID: 206
		private bool _viewControlCreated;

		// Token: 0x040000CF RID: 207
		private IControlDesignerTag _tag;

		// Token: 0x040000D0 RID: 208
		private IControlDesignerView _view;

		// Token: 0x040000D1 RID: 209
		private ControlDesignerState _designerState;

		// Token: 0x040000D2 RID: 210
		private bool _expressionsChanged;

		// Token: 0x040000D3 RID: 211
		private string _localizedInnerContent;

		// Token: 0x040000D4 RID: 212
		private static readonly Attribute[] emptyAttrs = new Attribute[0];

		// Token: 0x040000D5 RID: 213
		private static readonly Attribute[] nonBrowsableAttrs = new Attribute[] { BrowsableAttribute.No };

		// Token: 0x020003A2 RID: 930
		internal class ControlDesignerActionList : DesignerActionList
		{
			// Token: 0x060025AE RID: 9646 RVA: 0x000EBC15 File Offset: 0x000E9E15
			public ControlDesignerActionList(ControlDesigner parent)
				: base(parent.Component)
			{
				this._parent = parent;
			}

			// Token: 0x170007EF RID: 2031
			// (get) Token: 0x060025AF RID: 9647 RVA: 0x00003B0F File Offset: 0x00001D0F
			// (set) Token: 0x060025B0 RID: 9648 RVA: 0x00003937 File Offset: 0x00001B37
			public override bool AutoShow
			{
				get
				{
					return true;
				}
				set
				{
				}
			}

			// Token: 0x060025B1 RID: 9649 RVA: 0x000EBC2C File Offset: 0x000E9E2C
			private bool DataBindingsCallback(object context)
			{
				Control control = (Control)this._parent.Component;
				ISite site = control.Site;
				DataBindingsDialog dataBindingsDialog = new DataBindingsDialog(site, control);
				DialogResult dialogResult = UIServiceHelper.ShowDialog(site, dataBindingsDialog);
				return dialogResult == DialogResult.OK;
			}

			// Token: 0x060025B2 RID: 9650 RVA: 0x000EBC68 File Offset: 0x000E9E68
			public void EditDataBindings()
			{
				Control control = (Control)this._parent.Component;
				if (string.IsNullOrEmpty(control.ID))
				{
					UIServiceHelper.ShowMessage(control.Site, SR.GetString("ControlDesigner_EditDataBindingsRequiresID"));
					return;
				}
				ControlDesigner.InvokeTransactedChange(control, new TransactedChangeCallback(this.DataBindingsCallback), null, SR.GetString("Designer_DataBindingsVerb"));
				this._parent.UpdateDesignTimeHtml();
			}

			// Token: 0x060025B3 RID: 9651 RVA: 0x000EBCD4 File Offset: 0x000E9ED4
			public override DesignerActionItemCollection GetSortedActionItems()
			{
				DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
				if (this._parent.SupportsDataBindings && this._parent.DataBindingsEnabled)
				{
					designerActionItemCollection.Add(new DesignerActionMethodItem(this, "EditDataBindings", SR.GetString("Designer_DataBindingsVerb"), string.Empty, SR.GetString("Designer_DataBindingsVerbDesc"), true));
				}
				return designerActionItemCollection;
			}

			// Token: 0x04001B80 RID: 7040
			private ControlDesigner _parent;
		}
	}
}

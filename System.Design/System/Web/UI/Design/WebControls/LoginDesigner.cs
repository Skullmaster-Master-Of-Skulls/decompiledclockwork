using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.Login" /> Web-server control.</summary>
	// Token: 0x020000DE RID: 222
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class LoginDesigner : CompositeControlDesigner
	{
		/// <summary>Gets the designer action-list collection for this designer.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> associated with this designer.</returns>
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x000291CC File Offset: 0x000273CC
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
				designerActionListCollection.AddRange(base.ActionLists);
				designerActionListCollection.Add(new LoginDesigner.LoginDesignerActionList(this));
				return designerActionListCollection;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the <see cref="T:System.Web.UI.Design.WebControls.LoginDesigner" /> control allows resizing.</summary>
		/// <returns>
		///   <see langword="true" /> if the control allows resizing; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x000291F9 File Offset: 0x000273F9
		public override bool AllowResize
		{
			get
			{
				return this.RenderOuterTable && base.AllowResize;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the <see cref="T:System.Web.UI.Design.WebControls.LoginDesigner" /> control uses an outer table container to apply inline CSS style rules.</summary>
		/// <returns>
		///   <see langword="true" /> if the control uses an outer table container to apply inline CSS style rules; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0002920B File Offset: 0x0002740B
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x000187F3 File Offset: 0x000169F3
		public bool RenderOuterTable
		{
			get
			{
				return ((Login)base.Component).RenderOuterTable;
			}
			set
			{
				RenderOuterTableHelper.SetRenderOuterTable(value, this, false);
			}
		}

		/// <summary>Gets the collection of predefined formatting schemes to display in the Auto Format dialog box.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.DesignerAutoFormatCollection" /> that contains the predefined schemes for the <see cref="T:System.Web.UI.WebControls.Login" />.</returns>
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0002921D File Offset: 0x0002741D
		public override DesignerAutoFormatCollection AutoFormats
		{
			get
			{
				if (LoginDesigner._autoFormats == null)
				{
					LoginDesigner._autoFormats = ControlDesigner.CreateAutoFormats(AutoFormatSchemes.LOGIN_SCHEME_NAMES, (string schemeName) => new LoginAutoFormat(schemeName, "<Schemes>\r\n<xsd:schema id=\"Schemes\" xmlns=\"\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:msdata=\"urn:schemas-microsoft-com:xml-msdata\">\r\n  <xsd:element name=\"Scheme\">\r\n     <xsd:complexType>\r\n       <xsd:all>\r\n        <xsd:element name=\"SchemeName\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"BackColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"ForeColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"BorderColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"BorderWidth\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"BorderStyle\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"BorderPadding\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"FontSize\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"FontName\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"TextLayout\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"TitleTextBackColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"TitleTextForeColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"TitleTextFont\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"TitleTextFontSize\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"InstructionTextForeColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"InstructionTextFont\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"TextboxFontSize\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"SubmitButtonBackColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"SubmitButtonForeColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"SubmitButtonFontSize\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"SubmitButtonFontName\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"SubmitButtonBorderColor\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"SubmitButtonBorderWidth\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"SubmitButtonBorderStyle\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n        <xsd:element name=\"RenderOuterTable\" minOccurs=\"0\" type=\"xsd:string\"/>\r\n      </xsd:all>\r\n    </xsd:complexType>\r\n  </xsd:element>\r\n  <xsd:element name=\"Schemes\" msdata:IsDataSet=\"true\">\r\n    <xsd:complexType>\r\n      <xsd:choice maxOccurs=\"unbounded\">\r\n        <xsd:element ref=\"Scheme\"/>\r\n      </xsd:choice>\r\n    </xsd:complexType>\r\n  </xsd:element>\r\n</xsd:schema>\r\n<Scheme>\r\n  <SchemeName>LoginScheme_Empty</SchemeName>\r\n  <RenderOuterTable>True</RenderOuterTable>\r\n</Scheme>\r\n<Scheme>\r\n  <SchemeName>LoginScheme_Elegant</SchemeName>\r\n  <BackColor>#F7F7DE</BackColor>\r\n  <BorderColor>#CCCC99</BorderColor>\r\n  <BorderWidth>1</BorderWidth>\r\n  <BorderStyle>4</BorderStyle>\r\n  <FontSize>10</FontSize>\r\n  <FontName>Verdana</FontName>\r\n  <TitleTextBackColor>#6B696B</TitleTextBackColor>\r\n  <TitleTextForeColor>#FFFFFF</TitleTextForeColor>\r\n  <TitleTextFont>1</TitleTextFont>\r\n  <RenderOuterTable>True</RenderOuterTable>\r\n</Scheme>\r\n<Scheme>\r\n  <SchemeName>LoginScheme_Professional</SchemeName>\r\n  <BackColor>#F7F6F3</BackColor>\r\n  <ForeColor>#333333</ForeColor>\r\n  <BorderColor>#E6E2D8</BorderColor>\r\n  <BorderWidth>1</BorderWidth>\r\n  <BorderStyle>4</BorderStyle>\r\n  <BorderPadding>4</BorderPadding>\r\n  <FontSize>0.8em</FontSize>\r\n  <FontName>Verdana</FontName>\r\n  <TitleTextBackColor>#5D7B9D</TitleTextBackColor>\r\n  <TitleTextForeColor>White</TitleTextForeColor>\r\n  <TitleTextFont>1</TitleTextFont>\r\n  <TitleTextFontSize>0.9em</TitleTextFontSize>\r\n  <InstructionTextForeColor>Black</InstructionTextForeColor>\r\n  <InstructionTextFont>2</InstructionTextFont>\r\n  <TextboxFontSize>0.8em</TextboxFontSize>\r\n  <SubmitButtonBackColor>#FFFBFF</SubmitButtonBackColor>\r\n  <SubmitButtonForeColor>#284775</SubmitButtonForeColor>\r\n  <SubmitButtonFontSize>0.8em</SubmitButtonFontSize>\r\n  <SubmitButtonFontName>Verdana</SubmitButtonFontName>\r\n  <SubmitButtonBorderColor>#CCCCCC</SubmitButtonBorderColor>\r\n  <SubmitButtonBorderWidth>1</SubmitButtonBorderWidth>\r\n  <SubmitButtonBorderStyle>4</SubmitButtonBorderStyle>\r\n  <RenderOuterTable>True</RenderOuterTable>\r\n</Scheme>\r\n<Scheme>\r\n  <SchemeName>LoginScheme_Simple</SchemeName>\r\n  <BackColor>#E3EAEB</BackColor>\r\n  <ForeColor>#333333</ForeColor>\r\n  <BorderColor>#E6E2D8</BorderColor>\r\n  <BorderWidth>1</BorderWidth>\r\n  <BorderStyle>4</BorderStyle>\r\n  <BorderPadding>4</BorderPadding>\r\n  <FontSize>0.8em</FontSize>\r\n  <FontName>Verdana</FontName>\r\n  <TextLayout>1</TextLayout>\r\n  <TitleTextBackColor>#1C5E55</TitleTextBackColor>\r\n  <TitleTextForeColor>White</TitleTextForeColor>\r\n  <TitleTextFont>1</TitleTextFont>\r\n  <TitleTextFontSize>0.9em</TitleTextFontSize>\r\n  <InstructionTextForeColor>Black</InstructionTextForeColor>\r\n  <InstructionTextFont>2</InstructionTextFont>\r\n  <TextboxFontSize>0.8em</TextboxFontSize>\r\n  <SubmitButtonBackColor>White</SubmitButtonBackColor>\r\n  <SubmitButtonForeColor>#1C5E55</SubmitButtonForeColor>\r\n  <SubmitButtonFontSize>0.8em</SubmitButtonFontSize>\r\n  <SubmitButtonFontName>Verdana</SubmitButtonFontName>\r\n  <SubmitButtonBorderColor>#C5BBAF</SubmitButtonBorderColor>\r\n  <SubmitButtonBorderWidth>1</SubmitButtonBorderWidth>\r\n  <SubmitButtonBorderStyle>4</SubmitButtonBorderStyle>\r\n  <RenderOuterTable>True</RenderOuterTable>\r\n</Scheme>\r\n<Scheme>\r\n  <SchemeName>LoginScheme_Classic</SchemeName>\r\n  <BackColor>#EFF3FB</BackColor>\r\n  <ForeColor>#333333</ForeColor>\r\n  <BorderColor>#B5C7DE</BorderColor>\r\n  <BorderWidth>1</BorderWidth>\r\n  <BorderStyle>4</BorderStyle>\r\n  <BorderPadding>4</BorderPadding>\r\n  <FontSize>0.8em</FontSize>\r\n  <FontName>Verdana</FontName>\r\n  <TitleTextBackColor>#507CD1</TitleTextBackColor>\r\n  <TitleTextForeColor>White</TitleTextForeColor>\r\n  <TitleTextFont>1</TitleTextFont>\r\n  <TitleTextFontSize>0.9em</TitleTextFontSize>\r\n  <InstructionTextForeColor>Black</InstructionTextForeColor>\r\n  <InstructionTextFont>2</InstructionTextFont>\r\n  <TextboxFontSize>0.8em</TextboxFontSize>\r\n  <SubmitButtonBackColor>White</SubmitButtonBackColor>\r\n  <SubmitButtonForeColor>#284E98</SubmitButtonForeColor>\r\n  <SubmitButtonFontSize>0.8em</SubmitButtonFontSize>\r\n  <SubmitButtonFontName>Verdana</SubmitButtonFontName>\r\n  <SubmitButtonBorderColor>#507CD1</SubmitButtonBorderColor>\r\n  <SubmitButtonBorderWidth>1</SubmitButtonBorderWidth>\r\n  <SubmitButtonBorderStyle>4</SubmitButtonBorderStyle>\r\n  <RenderOuterTable>True</RenderOuterTable>\r\n</Scheme>\r\n<Scheme>\r\n  <SchemeName>LoginScheme_Colorful</SchemeName>\r\n  <BackColor>#FFFBD6</BackColor>\r\n  <ForeColor>#333333</ForeColor>\r\n  <BorderColor>#FFDFAD</BorderColor>\r\n  <BorderWidth>1</BorderWidth>\r\n  <BorderStyle>4</BorderStyle>\r\n  <BorderPadding>4</BorderPadding>\r\n  <FontSize>0.8em</FontSize>\r\n  <FontName>Verdana</FontName>\r\n  <TextLayout>1</TextLayout>\r\n  <TitleTextBackColor>#990000</TitleTextBackColor>\r\n  <TitleTextForeColor>White</TitleTextForeColor>\r\n  <TitleTextFont>1</TitleTextFont>\r\n  <TitleTextFontSize>0.9em</TitleTextFontSize>\r\n  <InstructionTextForeColor>Black</InstructionTextForeColor>\r\n  <InstructionTextFont>2</InstructionTextFont>\r\n  <TextboxFontSize>0.8em</TextboxFontSize>\r\n  <SubmitButtonBackColor>White</SubmitButtonBackColor>\r\n  <SubmitButtonForeColor>#990000</SubmitButtonForeColor>\r\n  <SubmitButtonFontSize>0.8em</SubmitButtonFontSize>\r\n  <SubmitButtonFontName>Verdana</SubmitButtonFontName>\r\n  <SubmitButtonBorderColor>#CC9966</SubmitButtonBorderColor>\r\n  <SubmitButtonBorderWidth>1</SubmitButtonBorderWidth>\r\n  <SubmitButtonBorderStyle>4</SubmitButtonBorderStyle>\r\n  <RenderOuterTable>True</RenderOuterTable>\r\n</Scheme>\r\n</Schemes>\r\n"));
				}
				return LoginDesigner._autoFormats;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00029259 File Offset: 0x00027459
		private bool Templated
		{
			get
			{
				return this._login.LayoutTemplate != null;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x00029269 File Offset: 0x00027469
		private TemplateDefinition TemplateDefinition
		{
			get
			{
				return new TemplateDefinition(this, "LayoutTemplate", this._login, "LayoutTemplate", ((WebControl)base.ViewControl).ControlStyle);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00029294 File Offset: 0x00027494
		private PropertyDescriptor TemplateDescriptor
		{
			get
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(base.Component);
				return properties.Find("LayoutTemplate", false);
			}
		}

		/// <summary>Gets a collection of template groups for the fields of the associated control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> containing an element for each templated field in the <see cref="T:System.Web.UI.WebControls.Login" />.</returns>
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x000292BC File Offset: 0x000274BC
		public override TemplateGroupCollection TemplateGroups
		{
			get
			{
				TemplateGroupCollection templateGroups = base.TemplateGroups;
				TemplateGroup templateGroup = new TemplateGroup("LayoutTemplate", ((WebControl)base.ViewControl).ControlStyle);
				templateGroup.AddTemplateDefinition(new TemplateDefinition(this, "LayoutTemplate", this._login, "LayoutTemplate", ((WebControl)base.ViewControl).ControlStyle));
				templateGroups.Add(templateGroup);
				return templateGroups;
			}
		}

		/// <summary>Gets a value indicating whether the designer should use a temporary copy rather than the actual control associated with the designer to generate the design-time markup.</summary>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00003B0F File Offset: 0x00001D0F
		protected override bool UsePreviewControl
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00029320 File Offset: 0x00027520
		private void ConvertToTemplate()
		{
			ControlDesigner.InvokeTransactedChange(base.Component, new TransactedChangeCallback(this.ConvertToTemplateChangeCallback), null, SR.GetString("WebControls_ConvertToTemplate"), this.TemplateDescriptor);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0002934C File Offset: 0x0002754C
		private bool ConvertToTemplateChangeCallback(object context)
		{
			bool flag;
			try
			{
				IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
				LoginDesigner.ConvertToTemplateHelper convertToTemplateHelper = new LoginDesigner.ConvertToTemplateHelper(this, designerHost);
				ITemplate template = convertToTemplateHelper.ConvertToTemplate();
				this.TemplateDescriptor.SetValue(this._login, template);
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
			}
			return flag;
		}

		/// <summary>Provides the markup that is used to render the associated control at design time when an error has occurred.</summary>
		/// <param name="e">The <see cref="T:System.Exception" /> that was thrown.</param>
		/// <returns>A string that contains the markup used to render the associated <see cref="T:System.Web.UI.WebControls.Login" /> at design time after an error has occurred.</returns>
		// Token: 0x06000782 RID: 1922 RVA: 0x00018A79 File Offset: 0x00016C79
		protected override string GetErrorDesignTimeHtml(Exception e)
		{
			return base.CreatePlaceHolderDesignTimeHtml(SR.GetString("Control_ErrorRenderingShort") + "<br />" + e.Message);
		}

		/// <summary>Prepares the designer to view, edit, and design the associated control.</summary>
		/// <param name="component">A <see cref="T:System.Web.UI.WebControls.Login" />, that implements an <see cref="T:System.ComponentModel.IComponent" />.</param>
		// Token: 0x06000783 RID: 1923 RVA: 0x000293AC File Offset: 0x000275AC
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(Login));
			this._login = (Login)component;
			base.Initialize(component);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x000293D4 File Offset: 0x000275D4
		private void LaunchWebAdmin()
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			if (designerHost != null)
			{
				IWebAdministrationService webAdministrationService = (IWebAdministrationService)designerHost.GetService(typeof(IWebAdministrationService));
				if (webAdministrationService != null)
				{
					webAdministrationService.Start(null);
				}
			}
		}

		/// <summary>Used by the designer to remove properties from or add additional properties to the display in the Properties grid or to shadow properties of the associated control.</summary>
		/// <param name="properties">A collection implementing the <see cref="T:System.Collections.IDictionary" /> of the added and shadowed properties.</param>
		// Token: 0x06000785 RID: 1925 RVA: 0x0002941C File Offset: 0x0002761C
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			if (this.Templated)
			{
				foreach (string text in LoginDesigner._nonTemplateProperties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[text];
					if (propertyDescriptor != null)
					{
						properties[text] = TypeDescriptor.CreateProperty(propertyDescriptor.ComponentType, propertyDescriptor, new Attribute[] { BrowsableAttribute.No });
					}
				}
			}
			RenderOuterTableHelper.SetupRenderOuterTable(properties, base.Component, false, base.GetType());
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00029494 File Offset: 0x00027694
		private void Reset()
		{
			this.UpdateDesignTimeHtml();
			ControlDesigner.InvokeTransactedChange(base.Component, new TransactedChangeCallback(this.ResetChangeCallback), null, SR.GetString("WebControls_Reset"), this.TemplateDescriptor);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000294C4 File Offset: 0x000276C4
		private bool ResetChangeCallback(object context)
		{
			this.TemplateDescriptor.SetValue(this._login, null);
			return true;
		}

		/// <summary>Gets the markup that is used to render the associated control at design time and populates a collection of designer regions.</summary>
		/// <param name="regions">A <see cref="T:System.Web.UI.Design.DesignerRegionCollection" /> to which definitions of the selectable and clickable regions in the design-time view of the control are added.</param>
		/// <returns>A string containing the markup used to render the <see cref="T:System.Web.UI.WebControls.Login" /> at design time.</returns>
		// Token: 0x06000788 RID: 1928 RVA: 0x000294DC File Offset: 0x000276DC
		public override string GetDesignTimeHtml(DesignerRegionCollection regions)
		{
			bool flag = base.UseRegions(regions, this._login.LayoutTemplate);
			if (flag)
			{
				((WebControl)base.ViewControl).Enabled = true;
				IDictionary dictionary = new HybridDictionary(1);
				dictionary.Add("RegionEditing", true);
				((IControlDesignerAccessor)base.ViewControl).SetDesignModeState(dictionary);
				regions.Add(new TemplatedEditableDesignerRegion(this.TemplateDefinition)
				{
					Description = SR.GetString("ContainerControlDesigner_RegionWatermark")
				});
			}
			return this.GetDesignTimeHtml();
		}

		/// <summary>Returns a serialized copy of the template that is used to render the associated control at design time.</summary>
		/// <param name="region">The <see cref="T:System.Web.UI.Design.EditableDesignerRegion" /> for which to fetch content.</param>
		/// <returns>A string containing a serialized copy of the template used to render the associated <see cref="T:System.Web.UI.WebControls.Login" /> at design time.</returns>
		// Token: 0x06000789 RID: 1929 RVA: 0x00029560 File Offset: 0x00027760
		public override string GetEditableDesignerRegionContent(EditableDesignerRegion region)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			return ControlPersister.PersistTemplate(this._login.LayoutTemplate, designerHost);
		}

		/// <summary>Sets a region of the associated control from a serialized copy of a control template.</summary>
		/// <param name="region">An <see cref="T:System.Web.UI.Design.EditableDesignerRegion" /> that provides the name of the region to update.</param>
		/// <param name="content">A string that contains a serialized template for the associated control.</param>
		// Token: 0x0600078A RID: 1930 RVA: 0x00029594 File Offset: 0x00027794
		public override void SetEditableDesignerRegionContent(EditableDesignerRegion region, string content)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			ITemplate template = ControlParser.ParseTemplate(designerHost, content);
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Component)[region.Name];
			using (DesignerTransaction designerTransaction = designerHost.CreateTransaction("SetEditableDesignerRegionContent"))
			{
				propertyDescriptor.SetValue(base.Component, template);
				designerTransaction.Commit();
			}
		}

		// Token: 0x04000483 RID: 1155
		private Login _login;

		// Token: 0x04000484 RID: 1156
		private static DesignerAutoFormatCollection _autoFormats;

		// Token: 0x04000485 RID: 1157
		private const string _templateName = "LayoutTemplate";

		// Token: 0x04000486 RID: 1158
		private const string _failureTextID = "FailureText";

		// Token: 0x04000487 RID: 1159
		private static readonly string[] _nonTemplateProperties = new string[]
		{
			"BorderPadding", "CheckBoxStyle", "CreateUserIconUrl", "CreateUserText", "CreateUserUrl", "DisplayRememberMe", "FailureTextStyle", "HelpPageIconUrl", "HelpPageText", "HelpPageUrl",
			"HyperLinkStyle", "InstructionText", "InstructionTextStyle", "LabelStyle", "Orientation", "PasswordLabelText", "PasswordRecoveryIconUrl", "PasswordRecoveryText", "PasswordRecoveryUrl", "PasswordRequiredErrorMessage",
			"RememberMeText", "LoginButtonImageUrl", "LoginButtonStyle", "LoginButtonText", "LoginButtonType", "TextBoxStyle", "TextLayout", "TitleText", "TitleTextStyle", "UserNameLabelText",
			"UserNameRequiredErrorMessage", "ValidatorTextStyle"
		};

		// Token: 0x02000405 RID: 1029
		private class LoginDesignerActionList : DesignerActionList
		{
			// Token: 0x060027B7 RID: 10167 RVA: 0x000F4032 File Offset: 0x000F2232
			public LoginDesignerActionList(LoginDesigner parent)
				: base(parent.Component)
			{
				this._parent = parent;
			}

			// Token: 0x1700084A RID: 2122
			// (get) Token: 0x060027B8 RID: 10168 RVA: 0x00003B0F File Offset: 0x00001D0F
			// (set) Token: 0x060027B9 RID: 10169 RVA: 0x00003937 File Offset: 0x00001B37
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

			// Token: 0x060027BA RID: 10170 RVA: 0x000F4048 File Offset: 0x000F2248
			public void ConvertToTemplate()
			{
				Cursor cursor = Cursor.Current;
				try
				{
					Cursor.Current = Cursors.WaitCursor;
					this._parent.ConvertToTemplate();
				}
				finally
				{
					Cursor.Current = cursor;
				}
			}

			// Token: 0x060027BB RID: 10171 RVA: 0x000F408C File Offset: 0x000F228C
			public void LaunchWebAdmin()
			{
				this._parent.LaunchWebAdmin();
			}

			// Token: 0x060027BC RID: 10172 RVA: 0x000F4099 File Offset: 0x000F2299
			public void Reset()
			{
				this._parent.Reset();
			}

			// Token: 0x060027BD RID: 10173 RVA: 0x000F40A8 File Offset: 0x000F22A8
			public override DesignerActionItemCollection GetSortedActionItems()
			{
				if (this._parent.InTemplateMode)
				{
					return new DesignerActionItemCollection();
				}
				DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
				if (!this._parent.Templated)
				{
					designerActionItemCollection.Add(new DesignerActionMethodItem(this, "ConvertToTemplate", SR.GetString("WebControls_ConvertToTemplate"), string.Empty, SR.GetString("WebControls_ConvertToTemplateDescription"), true));
				}
				else
				{
					designerActionItemCollection.Add(new DesignerActionMethodItem(this, "Reset", SR.GetString("WebControls_Reset"), string.Empty, SR.GetString("WebControls_ResetDescription"), true));
				}
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "LaunchWebAdmin", SR.GetString("Login_LaunchWebAdmin"), string.Empty, SR.GetString("Login_LaunchWebAdminDescription"), true));
				return designerActionItemCollection;
			}

			// Token: 0x04001C6A RID: 7274
			private LoginDesigner _parent;
		}

		// Token: 0x02000406 RID: 1030
		private sealed class ConvertToTemplateHelper : LoginDesignerUtil.GenericConvertToTemplateHelper<Login, LoginDesigner>
		{
			// Token: 0x060027BE RID: 10174 RVA: 0x000F4162 File Offset: 0x000F2362
			public ConvertToTemplateHelper(LoginDesigner designer, IDesignerHost designerHost)
				: base(designer, designerHost)
			{
			}

			// Token: 0x1700084B RID: 2123
			// (get) Token: 0x060027BF RID: 10175 RVA: 0x000F416C File Offset: 0x000F236C
			protected override string[] PersistedControlIDs
			{
				get
				{
					return LoginDesigner.ConvertToTemplateHelper._persistedControlIDs;
				}
			}

			// Token: 0x1700084C RID: 2124
			// (get) Token: 0x060027C0 RID: 10176 RVA: 0x000F4173 File Offset: 0x000F2373
			protected override string[] PersistedIfNotVisibleControlIDs
			{
				get
				{
					return LoginDesigner.ConvertToTemplateHelper._persistedIfNotVisibleControlIDs;
				}
			}

			// Token: 0x060027C1 RID: 10177 RVA: 0x000F417A File Offset: 0x000F237A
			protected override Style GetFailureTextStyle(Login control)
			{
				return control.FailureTextStyle;
			}

			// Token: 0x060027C2 RID: 10178 RVA: 0x000F4184 File Offset: 0x000F2384
			protected override Control GetDefaultTemplateContents()
			{
				Control control = base.Designer.ViewControl.Controls[0];
				return (Table)control.Controls[0];
			}

			// Token: 0x060027C3 RID: 10179 RVA: 0x000F41BB File Offset: 0x000F23BB
			protected override ITemplate GetTemplate(Login control)
			{
				return control.LayoutTemplate;
			}

			// Token: 0x04001C6B RID: 7275
			private static readonly string[] _persistedControlIDs = new string[]
			{
				"UserName", "UserNameRequired", "Password", "PasswordRequired", "RememberMe", "LoginButton", "LoginImageButton", "LoginLinkButton", "FailureText", "CreateUserLink",
				"PasswordRecoveryLink", "HelpLink"
			};

			// Token: 0x04001C6C RID: 7276
			private static readonly string[] _persistedIfNotVisibleControlIDs = new string[] { "FailureText" };
		}
	}
}

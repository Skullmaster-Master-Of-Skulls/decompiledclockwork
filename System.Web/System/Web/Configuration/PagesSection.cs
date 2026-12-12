using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Web.Compilation;
using System.Web.UI;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Provides programmatic access to the  section of the configuration file. This class cannot be inherited.</summary>
	// Token: 0x02000723 RID: 1827
	public sealed class PagesSection : ConfigurationSection
	{
		// Token: 0x060057EA RID: 22506 RVA: 0x001337D8 File Offset: 0x001319D8
		static PagesSection()
		{
			PagesSection._properties.Add(PagesSection._propBuffer);
			PagesSection._properties.Add(PagesSection._propControlRenderingCompatibilityVersion);
			PagesSection._properties.Add(PagesSection._propEnableSessionState);
			PagesSection._properties.Add(PagesSection._propEnableViewState);
			PagesSection._properties.Add(PagesSection._propEnableViewStateMac);
			PagesSection._properties.Add(PagesSection._propEnableEventValidation);
			PagesSection._properties.Add(PagesSection._propSmartNavigation);
			PagesSection._properties.Add(PagesSection._propAutoEventWireup);
			PagesSection._properties.Add(PagesSection._propPageBaseType);
			PagesSection._properties.Add(PagesSection._propUserControlBaseType);
			PagesSection._properties.Add(PagesSection._propValidateRequest);
			PagesSection._properties.Add(PagesSection._propMasterPageFile);
			PagesSection._properties.Add(PagesSection._propTheme);
			PagesSection._properties.Add(PagesSection._propStyleSheetTheme);
			PagesSection._properties.Add(PagesSection._propNamespaces);
			PagesSection._properties.Add(PagesSection._propControls);
			PagesSection._properties.Add(PagesSection._propTagMapping);
			PagesSection._properties.Add(PagesSection._propMaxPageStateFieldLength);
			PagesSection._properties.Add(PagesSection._propCompilationMode);
			PagesSection._properties.Add(PagesSection._propPageParserFilterType);
			PagesSection._properties.Add(PagesSection._propViewStateEncryptionMode);
			PagesSection._properties.Add(PagesSection._propMaintainScrollPosition);
			PagesSection._properties.Add(PagesSection._propAsyncTimeout);
			PagesSection._properties.Add(PagesSection._propRenderAllHiddenFieldsAtTopOfForm);
			PagesSection._properties.Add(PagesSection._propClientIDMode);
			PagesSection._properties.Add(PagesSection._propIgnoreDeviceFilters);
		}

		// Token: 0x1700195D RID: 6493
		// (get) Token: 0x060057EC RID: 22508 RVA: 0x00133CD4 File Offset: 0x00131ED4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PagesSection._properties;
			}
		}

		/// <summary>Gets or sets a value that specifies whether .aspx pages and .ascx controls use response buffering.</summary>
		/// <returns>
		///     <see langword="true" /> if .aspx pages and .ascx controls use response buffering; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700195E RID: 6494
		// (get) Token: 0x060057ED RID: 22509 RVA: 0x00133CDB File Offset: 0x00131EDB
		// (set) Token: 0x060057EE RID: 22510 RVA: 0x00133CED File Offset: 0x00131EED
		[ConfigurationProperty("buffer", DefaultValue = true)]
		public bool Buffer
		{
			get
			{
				return (bool)base[PagesSection._propBuffer];
			}
			set
			{
				base[PagesSection._propBuffer] = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the session state is enabled, disabled, or read-only.</summary>
		/// <returns>One of the values for the <see cref="P:System.Web.Configuration.PagesSection.EnableSessionState" /> property, which specifies whether the session state is enabled, disabled, or read-only. The default is <see cref="F:System.Web.Configuration.PagesEnableSessionState.True" />, which indicates that session state is enabled.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The value is not a valid <see cref="T:System.Web.Configuration.PagesEnableSessionState" /> enumeration value.</exception>
		// Token: 0x1700195F RID: 6495
		// (get) Token: 0x060057EF RID: 22511 RVA: 0x00133D00 File Offset: 0x00131F00
		// (set) Token: 0x060057F0 RID: 22512 RVA: 0x00133D88 File Offset: 0x00131F88
		[ConfigurationProperty("enableSessionState", DefaultValue = "true")]
		public PagesEnableSessionState EnableSessionState
		{
			get
			{
				string text = (string)base[PagesSection._propEnableSessionState];
				PagesEnableSessionState pagesEnableSessionState;
				if (!(text == "true"))
				{
					if (!(text == "false"))
					{
						if (!(text == "ReadOnly"))
						{
							string name = PagesSection._propEnableSessionState.Name;
							string text2 = "true, false, ReadOnly";
							throw new ConfigurationErrorsException(SR.GetString("Invalid_enum_attribute", new object[] { name, text2 }));
						}
						pagesEnableSessionState = PagesEnableSessionState.ReadOnly;
					}
					else
					{
						pagesEnableSessionState = PagesEnableSessionState.False;
					}
				}
				else
				{
					pagesEnableSessionState = PagesEnableSessionState.True;
				}
				return pagesEnableSessionState;
			}
			set
			{
				string text;
				switch (value)
				{
				case PagesEnableSessionState.False:
					text = "false";
					break;
				case PagesEnableSessionState.ReadOnly:
					text = "ReadOnly";
					break;
				case PagesEnableSessionState.True:
					text = "true";
					break;
				default:
					text = "true";
					break;
				}
				base[PagesSection._propEnableSessionState] = text;
			}
		}

		/// <summary>Gets or sets a value indicating whether view state is enabled or disabled.</summary>
		/// <returns>
		///     <see langword="true" /> if view state is enabled; <see langword="false" /> if view state is disabled. The default is <see langword="true" />.</returns>
		// Token: 0x17001960 RID: 6496
		// (get) Token: 0x060057F1 RID: 22513 RVA: 0x00133DD9 File Offset: 0x00131FD9
		// (set) Token: 0x060057F2 RID: 22514 RVA: 0x00133DEB File Offset: 0x00131FEB
		[ConfigurationProperty("enableViewState", DefaultValue = true)]
		public bool EnableViewState
		{
			get
			{
				return (bool)base[PagesSection._propEnableViewState];
			}
			set
			{
				base[PagesSection._propEnableViewState] = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether ASP.NET should run a message authentication code (MAC) on the page's view state when the page is posted back from the client.</summary>
		/// <returns>
		///     <see langword="true" /> if ASP.NET should run a message authentication code (MAC) on the page's view state when the page is posted back from the client; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001961 RID: 6497
		// (get) Token: 0x060057F3 RID: 22515 RVA: 0x00133DFE File Offset: 0x00131FFE
		// (set) Token: 0x060057F4 RID: 22516 RVA: 0x00133E10 File Offset: 0x00132010
		[ConfigurationProperty("enableViewStateMac", DefaultValue = true)]
		public bool EnableViewStateMac
		{
			get
			{
				return (bool)base[PagesSection._propEnableViewStateMac];
			}
			set
			{
				base[PagesSection._propEnableViewStateMac] = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether event validation is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if event validation is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001962 RID: 6498
		// (get) Token: 0x060057F5 RID: 22517 RVA: 0x00133E23 File Offset: 0x00132023
		// (set) Token: 0x060057F6 RID: 22518 RVA: 0x00133E35 File Offset: 0x00132035
		[ConfigurationProperty("enableEventValidation", DefaultValue = true)]
		public bool EnableEventValidation
		{
			get
			{
				return (bool)base[PagesSection._propEnableEventValidation];
			}
			set
			{
				base[PagesSection._propEnableEventValidation] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether smart navigation is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if smart navigation is enabled; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17001963 RID: 6499
		// (get) Token: 0x060057F7 RID: 22519 RVA: 0x00133E48 File Offset: 0x00132048
		// (set) Token: 0x060057F8 RID: 22520 RVA: 0x00133E5A File Offset: 0x0013205A
		[ConfigurationProperty("smartNavigation", DefaultValue = false)]
		public bool SmartNavigation
		{
			get
			{
				return (bool)base[PagesSection._propSmartNavigation];
			}
			set
			{
				base[PagesSection._propSmartNavigation] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether events for ASP.NET pages are automatically connected to event-handling functions.</summary>
		/// <returns>
		///     <see langword="true" /> if events for ASP.NET pages are automatically connected to event-handling functions; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001964 RID: 6500
		// (get) Token: 0x060057F9 RID: 22521 RVA: 0x00133E6D File Offset: 0x0013206D
		// (set) Token: 0x060057FA RID: 22522 RVA: 0x00133E7F File Offset: 0x0013207F
		[ConfigurationProperty("autoEventWireup", DefaultValue = true)]
		public bool AutoEventWireup
		{
			get
			{
				return (bool)base[PagesSection._propAutoEventWireup];
			}
			set
			{
				base[PagesSection._propAutoEventWireup] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the page scroll position should be maintained upon returning from a postback from the server.</summary>
		/// <returns>
		///     <see langword="true" /> if the page-scroll position should be maintained after postback; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17001965 RID: 6501
		// (get) Token: 0x060057FB RID: 22523 RVA: 0x00133E92 File Offset: 0x00132092
		// (set) Token: 0x060057FC RID: 22524 RVA: 0x00133EA4 File Offset: 0x001320A4
		[ConfigurationProperty("maintainScrollPositionOnPostBack", DefaultValue = false)]
		public bool MaintainScrollPositionOnPostBack
		{
			get
			{
				return (bool)base[PagesSection._propMaintainScrollPosition];
			}
			set
			{
				base[PagesSection._propMaintainScrollPosition] = value;
			}
		}

		/// <summary>Gets or sets a value that specifies a code-behind class that .aspx pages inherit by default.</summary>
		/// <returns>A string that specifies a code-behind class that .aspx pages inherit by default.</returns>
		// Token: 0x17001966 RID: 6502
		// (get) Token: 0x060057FD RID: 22525 RVA: 0x00133EB7 File Offset: 0x001320B7
		// (set) Token: 0x060057FE RID: 22526 RVA: 0x00133EC9 File Offset: 0x001320C9
		[ConfigurationProperty("pageBaseType", DefaultValue = "System.Web.UI.Page")]
		public string PageBaseType
		{
			get
			{
				return (string)base[PagesSection._propPageBaseType];
			}
			set
			{
				base[PagesSection._propPageBaseType] = value;
			}
		}

		/// <summary>Gets or sets a value that specifies a code-behind class that user controls inherit by default.</summary>
		/// <returns>A string that specifies a code-behind file that user controls inherit by default.</returns>
		// Token: 0x17001967 RID: 6503
		// (get) Token: 0x060057FF RID: 22527 RVA: 0x00133ED7 File Offset: 0x001320D7
		// (set) Token: 0x06005800 RID: 22528 RVA: 0x00133EE9 File Offset: 0x001320E9
		[ConfigurationProperty("userControlBaseType", DefaultValue = "System.Web.UI.UserControl")]
		public string UserControlBaseType
		{
			get
			{
				return (string)base[PagesSection._propUserControlBaseType];
			}
			set
			{
				base[PagesSection._propUserControlBaseType] = value;
			}
		}

		// Token: 0x17001968 RID: 6504
		// (get) Token: 0x06005801 RID: 22529 RVA: 0x00133EF8 File Offset: 0x001320F8
		internal Type PageBaseTypeInternal
		{
			get
			{
				if (this._pageBaseType == null && base.ElementInformation.Properties[PagesSection._propPageBaseType.Name].ValueOrigin != PropertyValueOrigin.Default)
				{
					lock (this)
					{
						if (this._pageBaseType == null)
						{
							Type type = ConfigUtil.GetType(this.PageBaseType, "pageBaseType", this);
							ConfigUtil.CheckBaseType(typeof(Page), type, "pageBaseType", this);
							this._pageBaseType = type;
						}
					}
				}
				return this._pageBaseType;
			}
		}

		// Token: 0x17001969 RID: 6505
		// (get) Token: 0x06005802 RID: 22530 RVA: 0x00133FA0 File Offset: 0x001321A0
		internal Type UserControlBaseTypeInternal
		{
			get
			{
				if (this._userControlBaseType == null && base.ElementInformation.Properties[PagesSection._propUserControlBaseType.Name].ValueOrigin != PropertyValueOrigin.Default)
				{
					lock (this)
					{
						if (this._userControlBaseType == null)
						{
							Type type = ConfigUtil.GetType(this.UserControlBaseType, "userControlBaseType", this);
							ConfigUtil.CheckBaseType(typeof(UserControl), type, "userControlBaseType", this);
							this._userControlBaseType = type;
						}
					}
				}
				return this._userControlBaseType;
			}
		}

		/// <summary>Gets or sets a value that specifies the parser filter type.</summary>
		/// <returns>A string that specifies the parser filter type.</returns>
		// Token: 0x1700196A RID: 6506
		// (get) Token: 0x06005803 RID: 22531 RVA: 0x00134048 File Offset: 0x00132248
		// (set) Token: 0x06005804 RID: 22532 RVA: 0x0013405A File Offset: 0x0013225A
		[ConfigurationProperty("pageParserFilterType", DefaultValue = "")]
		public string PageParserFilterType
		{
			get
			{
				return (string)base[PagesSection._propPageParserFilterType];
			}
			set
			{
				base[PagesSection._propPageParserFilterType] = value;
			}
		}

		// Token: 0x1700196B RID: 6507
		// (get) Token: 0x06005805 RID: 22533 RVA: 0x00134068 File Offset: 0x00132268
		internal Type PageParserFilterTypeInternal
		{
			get
			{
				if (PageParser.DefaultPageParserFilterType != null)
				{
					return PageParser.DefaultPageParserFilterType;
				}
				if (this._pageParserFilterType == null && !string.IsNullOrEmpty(this.PageParserFilterType))
				{
					Type type = ConfigUtil.GetType(this.PageParserFilterType, "pageParserFilterType", this);
					ConfigUtil.CheckBaseType(typeof(PageParserFilter), type, "pageParserFilterType", this);
					this._pageParserFilterType = type;
				}
				return this._pageParserFilterType;
			}
		}

		// Token: 0x06005806 RID: 22534 RVA: 0x001340D8 File Offset: 0x001322D8
		internal PageParserFilter CreateControlTypeFilter()
		{
			Type pageParserFilterTypeInternal = this.PageParserFilterTypeInternal;
			if (pageParserFilterTypeInternal == null)
			{
				return null;
			}
			return (PageParserFilter)HttpRuntime.CreateNonPublicInstance(pageParserFilterTypeInternal);
		}

		/// <summary>Gets or sets a value that determines whether ASP.NET examines input from the browser for dangerous values. For more information, see Script Exploits Overview.</summary>
		/// <returns>
		///     <see langword="true" /> if ASP.NET examines input from the browser for dangerous values; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x1700196C RID: 6508
		// (get) Token: 0x06005807 RID: 22535 RVA: 0x00134102 File Offset: 0x00132302
		// (set) Token: 0x06005808 RID: 22536 RVA: 0x00134114 File Offset: 0x00132314
		[ConfigurationProperty("validateRequest", DefaultValue = true)]
		public bool ValidateRequest
		{
			get
			{
				return (bool)base[PagesSection._propValidateRequest];
			}
			set
			{
				base[PagesSection._propValidateRequest] = value;
			}
		}

		/// <summary>Gets or sets a reference to the master page for the application. </summary>
		/// <returns>A reference to the master page for the application.</returns>
		// Token: 0x1700196D RID: 6509
		// (get) Token: 0x06005809 RID: 22537 RVA: 0x00134127 File Offset: 0x00132327
		// (set) Token: 0x0600580A RID: 22538 RVA: 0x00134139 File Offset: 0x00132339
		[ConfigurationProperty("masterPageFile", DefaultValue = "")]
		public string MasterPageFile
		{
			get
			{
				return (string)base[PagesSection._propMasterPageFile];
			}
			set
			{
				base[PagesSection._propMasterPageFile] = value;
			}
		}

		// Token: 0x1700196E RID: 6510
		// (get) Token: 0x0600580B RID: 22539 RVA: 0x00134148 File Offset: 0x00132348
		internal string MasterPageFileInternal
		{
			get
			{
				if (this._masterPageFile == null)
				{
					string text = this.MasterPageFile;
					if (!string.IsNullOrEmpty(text))
					{
						if (UrlPath.IsAbsolutePhysicalPath(text))
						{
							throw new ConfigurationErrorsException(SR.GetString("Physical_path_not_allowed", new object[] { text }), base.ElementInformation.Properties["masterPageFile"].Source, base.ElementInformation.Properties["masterPageFile"].LineNumber);
						}
						VirtualPath virtualPath;
						try
						{
							virtualPath = VirtualPath.CreateNonRelative(text);
						}
						catch (Exception ex)
						{
							throw new ConfigurationErrorsException(ex.Message, ex, base.ElementInformation.Properties["masterPageFile"].Source, base.ElementInformation.Properties["masterPageFile"].LineNumber);
						}
						if (!Util.VirtualFileExistsWithAssert(virtualPath))
						{
							throw new ConfigurationErrorsException(SR.GetString("FileName_does_not_exist", new object[] { text }), base.ElementInformation.Properties["masterPageFile"].Source, base.ElementInformation.Properties["masterPageFile"].LineNumber);
						}
						string extension = UrlPath.GetExtension(text);
						Type buildProviderTypeFromExtension = CompilationUtil.GetBuildProviderTypeFromExtension(this._virtualPath, extension, BuildProviderAppliesTo.Web, false);
						if (!typeof(MasterPageBuildProvider).IsAssignableFrom(buildProviderTypeFromExtension))
						{
							throw new ConfigurationErrorsException(SR.GetString("Bad_masterPage_ext"), base.ElementInformation.Properties["masterPageFile"].Source, base.ElementInformation.Properties["masterPageFile"].LineNumber);
						}
						text = virtualPath.AppRelativeVirtualPathString;
					}
					else
					{
						text = string.Empty;
					}
					this._masterPageFile = text;
				}
				return this._masterPageFile;
			}
		}

		/// <summary>Gets or sets the name of an ASP.NET page theme.</summary>
		/// <returns>The name of an ASP.NET page theme.</returns>
		// Token: 0x1700196F RID: 6511
		// (get) Token: 0x0600580C RID: 22540 RVA: 0x00134308 File Offset: 0x00132508
		// (set) Token: 0x0600580D RID: 22541 RVA: 0x0013431A File Offset: 0x0013251A
		[ConfigurationProperty("theme", DefaultValue = "")]
		public string Theme
		{
			get
			{
				return (string)base[PagesSection._propTheme];
			}
			set
			{
				base[PagesSection._propTheme] = value;
			}
		}

		// Token: 0x17001970 RID: 6512
		// (get) Token: 0x0600580E RID: 22542 RVA: 0x00134328 File Offset: 0x00132528
		internal string ThemeInternal
		{
			get
			{
				string theme = this.Theme;
				if (!this._themeChecked)
				{
					if (!string.IsNullOrEmpty(theme) && !Util.ThemeExists(theme))
					{
						throw new ConfigurationErrorsException(SR.GetString("Page_theme_not_found", new object[] { theme }), base.ElementInformation.Properties["theme"].Source, base.ElementInformation.Properties["theme"].LineNumber);
					}
					this._themeChecked = true;
				}
				return theme;
			}
		}

		/// <summary>Gets or sets the name of an ASP.NET style sheet theme.</summary>
		/// <returns>The name of an ASP.NET style sheet theme.</returns>
		// Token: 0x17001971 RID: 6513
		// (get) Token: 0x0600580F RID: 22543 RVA: 0x001343AA File Offset: 0x001325AA
		// (set) Token: 0x06005810 RID: 22544 RVA: 0x001343BC File Offset: 0x001325BC
		[ConfigurationProperty("styleSheetTheme", DefaultValue = "")]
		public string StyleSheetTheme
		{
			get
			{
				return (string)base[PagesSection._propStyleSheetTheme];
			}
			set
			{
				base[PagesSection._propStyleSheetTheme] = value;
			}
		}

		// Token: 0x17001972 RID: 6514
		// (get) Token: 0x06005811 RID: 22545 RVA: 0x001343CC File Offset: 0x001325CC
		internal string StyleSheetThemeInternal
		{
			get
			{
				string styleSheetTheme = this.StyleSheetTheme;
				if (!this._styleSheetThemeChecked)
				{
					if (!string.IsNullOrEmpty(styleSheetTheme) && !Util.ThemeExists(styleSheetTheme))
					{
						throw new ConfigurationErrorsException(SR.GetString("Page_theme_not_found", new object[] { styleSheetTheme }), base.ElementInformation.Properties["styleSheetTheme"].Source, base.ElementInformation.Properties["styleSheetTheme"].LineNumber);
					}
					this._styleSheetThemeChecked = true;
				}
				return styleSheetTheme;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.Configuration.NamespaceInfo" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.NamespaceCollection" /> of <see cref="T:System.Web.Configuration.NamespaceInfo" /> objects.</returns>
		// Token: 0x17001973 RID: 6515
		// (get) Token: 0x06005812 RID: 22546 RVA: 0x0013444E File Offset: 0x0013264E
		[ConfigurationProperty("namespaces")]
		public NamespaceCollection Namespaces
		{
			get
			{
				return (NamespaceCollection)base[PagesSection._propNamespaces];
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.Configuration.TagPrefixInfo" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.TagPrefixCollection" /> of <see cref="T:System.Web.Configuration.TagPrefixInfo" /> objects.</returns>
		// Token: 0x17001974 RID: 6516
		// (get) Token: 0x06005813 RID: 22547 RVA: 0x00134460 File Offset: 0x00132660
		[ConfigurationProperty("controls")]
		public TagPrefixCollection Controls
		{
			get
			{
				return (TagPrefixCollection)base[PagesSection._propControls];
			}
		}

		/// <summary>Gets or sets the maximum number of characters that a single view-state field can contain.</summary>
		/// <returns>The maximum number of characters that a single view-state field can contain.</returns>
		// Token: 0x17001975 RID: 6517
		// (get) Token: 0x06005814 RID: 22548 RVA: 0x00134472 File Offset: 0x00132672
		// (set) Token: 0x06005815 RID: 22549 RVA: 0x00134484 File Offset: 0x00132684
		[ConfigurationProperty("maxPageStateFieldLength", DefaultValue = -1)]
		public int MaxPageStateFieldLength
		{
			get
			{
				return (int)base[PagesSection._propMaxPageStateFieldLength];
			}
			set
			{
				base[PagesSection._propMaxPageStateFieldLength] = value;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.Configuration.TagMapInfo" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.TagMapCollection" /> of <see cref="T:System.Web.Configuration.TagMapInfo" /> objects.</returns>
		// Token: 0x17001976 RID: 6518
		// (get) Token: 0x06005816 RID: 22550 RVA: 0x00134497 File Offset: 0x00132697
		[ConfigurationProperty("tagMapping")]
		public TagMapCollection TagMapping
		{
			get
			{
				return (TagMapCollection)base[PagesSection._propTagMapping];
			}
		}

		/// <summary>Gets or sets a value that determines how .aspx pages and .ascx controls are compiled.</summary>
		/// <returns>One of the values for the <see cref="P:System.Web.Configuration.PagesSection.CompilationMode" /> property, which specifies how .aspx pages and .ascx controls are compiled.</returns>
		// Token: 0x17001977 RID: 6519
		// (get) Token: 0x06005817 RID: 22551 RVA: 0x001344A9 File Offset: 0x001326A9
		// (set) Token: 0x06005818 RID: 22552 RVA: 0x001344BB File Offset: 0x001326BB
		[ConfigurationProperty("compilationMode", DefaultValue = CompilationMode.Always)]
		public CompilationMode CompilationMode
		{
			get
			{
				return (CompilationMode)base[PagesSection._propCompilationMode];
			}
			set
			{
				base[PagesSection._propCompilationMode] = value;
			}
		}

		/// <summary>Gets or sets the encryption mode that ASP.NET uses when maintaining <see langword="ViewState" /> values.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ViewStateEncryptionMode" /> enumeration value indicating when the <see langword="ViewState" /> values are encrypted.</returns>
		// Token: 0x17001978 RID: 6520
		// (get) Token: 0x06005819 RID: 22553 RVA: 0x001344CE File Offset: 0x001326CE
		// (set) Token: 0x0600581A RID: 22554 RVA: 0x001344E0 File Offset: 0x001326E0
		[ConfigurationProperty("viewStateEncryptionMode", DefaultValue = ViewStateEncryptionMode.Auto)]
		public ViewStateEncryptionMode ViewStateEncryptionMode
		{
			get
			{
				return (ViewStateEncryptionMode)base[PagesSection._propViewStateEncryptionMode];
			}
			set
			{
				base[PagesSection._propViewStateEncryptionMode] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the number of seconds to wait for an asynchronous handler to complete during asynchronous page processing.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> value indicating the amount of time in seconds to wait for an asynchronous handler to complete during asynchronous page processing.</returns>
		// Token: 0x17001979 RID: 6521
		// (get) Token: 0x0600581B RID: 22555 RVA: 0x001344F3 File Offset: 0x001326F3
		// (set) Token: 0x0600581C RID: 22556 RVA: 0x00134505 File Offset: 0x00132705
		[ConfigurationProperty("asyncTimeout", DefaultValue = "00:00:45")]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(TimeSpanSecondsConverter))]
		public TimeSpan AsyncTimeout
		{
			get
			{
				return (TimeSpan)base[PagesSection._propAsyncTimeout];
			}
			set
			{
				base[PagesSection._propAsyncTimeout] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether all system-generated hidden fields are rendered at the top of the form.</summary>
		/// <returns>
		///     <see langword="true" /> if system-generated hidden fields are rendered at the top of the form; otherwise, <see langword="false" />. The default is <see langword="true." /></returns>
		// Token: 0x1700197A RID: 6522
		// (get) Token: 0x0600581D RID: 22557 RVA: 0x00134518 File Offset: 0x00132718
		// (set) Token: 0x0600581E RID: 22558 RVA: 0x0013452A File Offset: 0x0013272A
		[ConfigurationProperty("renderAllHiddenFieldsAtTopOfForm", DefaultValue = true)]
		public bool RenderAllHiddenFieldsAtTopOfForm
		{
			get
			{
				return (bool)base[PagesSection._propRenderAllHiddenFieldsAtTopOfForm];
			}
			set
			{
				base[PagesSection._propRenderAllHiddenFieldsAtTopOfForm] = value;
			}
		}

		/// <summary>Gets or sets the default algorithm that is used to generate a control's identifier.</summary>
		/// <returns>A value that indicates how the value in the <see cref="P:System.Web.UI.Control.ClientID" /> property is generated. The default value is <see cref="F:System.Web.UI.ClientIDMode.Predictable" />.</returns>
		// Token: 0x1700197B RID: 6523
		// (get) Token: 0x0600581F RID: 22559 RVA: 0x0013453D File Offset: 0x0013273D
		// (set) Token: 0x06005820 RID: 22560 RVA: 0x00134572 File Offset: 0x00132772
		[ConfigurationProperty("clientIDMode", DefaultValue = ClientIDMode.Predictable)]
		public ClientIDMode ClientIDMode
		{
			get
			{
				if (this._clientIDMode == null)
				{
					this._clientIDMode = new ClientIDMode?((ClientIDMode)base[PagesSection._propClientIDMode]);
				}
				return this._clientIDMode.Value;
			}
			set
			{
				base[PagesSection._propClientIDMode] = value;
				this._clientIDMode = new ClientIDMode?(value);
			}
		}

		/// <summary>Gets or sets a value that specifies the ASP.NET version that any rendered HTML will be compatible with.</summary>
		/// <returns>The ASP.NET version that any rendered HTML will be compatible with.</returns>
		/// <exception cref="T:System.ArgumentNullException">An attempt was made to set this property to <see langword="null" />.</exception>
		// Token: 0x1700197C RID: 6524
		// (get) Token: 0x06005821 RID: 22561 RVA: 0x00134591 File Offset: 0x00132791
		// (set) Token: 0x06005822 RID: 22562 RVA: 0x001345BD File Offset: 0x001327BD
		[ConfigurationProperty("controlRenderingCompatibilityVersion", DefaultValue = "4.0")]
		[ConfigurationValidator(typeof(VersionValidator))]
		[TypeConverter(typeof(VersionConverter))]
		public Version ControlRenderingCompatibilityVersion
		{
			get
			{
				if (this._controlRenderingCompatibilityVersion == null)
				{
					this._controlRenderingCompatibilityVersion = (Version)base[PagesSection._propControlRenderingCompatibilityVersion];
				}
				return this._controlRenderingCompatibilityVersion;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base[PagesSection._propControlRenderingCompatibilityVersion] = value;
				this._controlRenderingCompatibilityVersion = value;
			}
		}

		/// <summary>Gets the collection of device tags that ASP.NET should ignore when it renders a page.</summary>
		/// <returns>The collection of device tags that ASP.NET should ignore.</returns>
		// Token: 0x1700197D RID: 6525
		// (get) Token: 0x06005823 RID: 22563 RVA: 0x001345E6 File Offset: 0x001327E6
		[ConfigurationProperty("ignoreDeviceFilters")]
		public IgnoreDeviceFilterElementCollection IgnoreDeviceFilters
		{
			get
			{
				return (IgnoreDeviceFilterElementCollection)base[PagesSection._propIgnoreDeviceFilters];
			}
		}

		// Token: 0x1700197E RID: 6526
		// (get) Token: 0x06005824 RID: 22564 RVA: 0x001345F8 File Offset: 0x001327F8
		internal TagNamespaceRegisterEntryTable TagNamespaceRegisterEntriesInternal
		{
			get
			{
				if (this._tagNamespaceRegisterEntries == null)
				{
					lock (this)
					{
						if (this._tagNamespaceRegisterEntries == null)
						{
							this.FillInRegisterEntries();
						}
					}
				}
				return this._tagNamespaceRegisterEntries;
			}
		}

		// Token: 0x06005825 RID: 22565 RVA: 0x0013464C File Offset: 0x0013284C
		internal void FillInRegisterEntries()
		{
			TagNamespaceRegisterEntryTable tagNamespaceRegisterEntryTable = new TagNamespaceRegisterEntryTable();
			foreach (object obj in PagesSection.DefaultTagNamespaceRegisterEntries)
			{
				TagNamespaceRegisterEntry tagNamespaceRegisterEntry = (TagNamespaceRegisterEntry)obj;
				tagNamespaceRegisterEntryTable[tagNamespaceRegisterEntry.TagPrefix] = new ArrayList(new object[] { tagNamespaceRegisterEntry });
			}
			Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
			foreach (object obj2 in this.Controls)
			{
				TagPrefixInfo tagPrefixInfo = (TagPrefixInfo)obj2;
				if (!string.IsNullOrEmpty(tagPrefixInfo.TagName))
				{
					UserControlRegisterEntry userControlRegisterEntry = new UserControlRegisterEntry(tagPrefixInfo.TagPrefix, tagPrefixInfo.TagName);
					userControlRegisterEntry.ComesFromConfig = true;
					try
					{
						userControlRegisterEntry.UserControlSource = VirtualPath.CreateNonRelative(tagPrefixInfo.Source);
					}
					catch (Exception ex)
					{
						throw new ConfigurationErrorsException(ex.Message, ex, tagPrefixInfo.ElementInformation.Properties["src"].Source, tagPrefixInfo.ElementInformation.Properties["src"].LineNumber);
					}
					hashtable[userControlRegisterEntry.Key] = userControlRegisterEntry;
				}
				else if (!string.IsNullOrEmpty(tagPrefixInfo.Namespace))
				{
					TagNamespaceRegisterEntry tagNamespaceRegisterEntry2 = new TagNamespaceRegisterEntry(tagPrefixInfo.TagPrefix, tagPrefixInfo.Namespace, tagPrefixInfo.Assembly);
					ArrayList arrayList = (ArrayList)tagNamespaceRegisterEntryTable[tagPrefixInfo.TagPrefix];
					if (arrayList == null)
					{
						arrayList = new ArrayList();
						tagNamespaceRegisterEntryTable[tagPrefixInfo.TagPrefix] = arrayList;
					}
					arrayList.Add(tagNamespaceRegisterEntry2);
				}
			}
			this._tagNamespaceRegisterEntries = tagNamespaceRegisterEntryTable;
			this._userControlRegisterEntries = hashtable;
		}

		// Token: 0x1700197F RID: 6527
		// (get) Token: 0x06005826 RID: 22566 RVA: 0x0013485C File Offset: 0x00132A5C
		internal static ICollection DefaultTagNamespaceRegisterEntries
		{
			get
			{
				TagNamespaceRegisterEntry tagNamespaceRegisterEntry = new TagNamespaceRegisterEntry("asp", "System.Web.UI.WebControls", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				TagNamespaceRegisterEntry tagNamespaceRegisterEntry2 = new TagNamespaceRegisterEntry("mobile", "System.Web.UI.MobileControls", "System.Web.Mobile, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				return new TagNamespaceRegisterEntry[] { tagNamespaceRegisterEntry, tagNamespaceRegisterEntry2 };
			}
		}

		// Token: 0x17001980 RID: 6528
		// (get) Token: 0x06005827 RID: 22567 RVA: 0x001348A4 File Offset: 0x00132AA4
		internal Hashtable UserControlRegisterEntriesInternal
		{
			get
			{
				if (this._userControlRegisterEntries == null)
				{
					lock (this)
					{
						if (this._userControlRegisterEntries == null)
						{
							this.FillInRegisterEntries();
						}
					}
				}
				return this._userControlRegisterEntries;
			}
		}

		// Token: 0x06005828 RID: 22568 RVA: 0x001348F8 File Offset: 0x00132AF8
		protected override void DeserializeSection(XmlReader reader)
		{
			base.DeserializeSection(reader);
			WebContext webContext = base.EvaluationContext.HostingContext as WebContext;
			if (webContext != null)
			{
				this._virtualPath = VirtualPath.CreateNonRelativeTrailingSlashAllowNull(webContext.Path);
			}
		}

		// Token: 0x06005829 RID: 22569 RVA: 0x00134931 File Offset: 0x00132B31
		protected override void SetReadOnly()
		{
			ConfigUtil.SetFX45DefaultValue(this, PagesSection._propControlRenderingCompatibilityVersion, VersionUtil.Framework45);
			base.SetReadOnly();
		}

		// Token: 0x04002EB8 RID: 11960
		private static readonly Version _controlRenderingDefaultVersion = VersionUtil.FrameworkDefault;

		// Token: 0x04002EB9 RID: 11961
		private static readonly Version _controlRenderingMinimumVersion = VersionUtil.Framework35;

		// Token: 0x04002EBA RID: 11962
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002EBB RID: 11963
		private static readonly ConfigurationProperty _propBuffer = new ConfigurationProperty("buffer", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EBC RID: 11964
		private static readonly ConfigurationProperty _propControlRenderingCompatibilityVersion = new ConfigurationProperty("controlRenderingCompatibilityVersion", typeof(Version), PagesSection._controlRenderingDefaultVersion, StdValidatorsAndConverters.VersionConverter, new VersionValidator(PagesSection._controlRenderingMinimumVersion), ConfigurationPropertyOptions.None);

		// Token: 0x04002EBD RID: 11965
		private static readonly ConfigurationProperty _propEnableSessionState = new ConfigurationProperty("enableSessionState", typeof(string), "true", ConfigurationPropertyOptions.None);

		// Token: 0x04002EBE RID: 11966
		private static readonly ConfigurationProperty _propEnableViewState = new ConfigurationProperty("enableViewState", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EBF RID: 11967
		private static readonly ConfigurationProperty _propEnableViewStateMac = new ConfigurationProperty("enableViewStateMac", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EC0 RID: 11968
		private static readonly ConfigurationProperty _propEnableEventValidation = new ConfigurationProperty("enableEventValidation", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EC1 RID: 11969
		private static readonly ConfigurationProperty _propSmartNavigation = new ConfigurationProperty("smartNavigation", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002EC2 RID: 11970
		private static readonly ConfigurationProperty _propAutoEventWireup = new ConfigurationProperty("autoEventWireup", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EC3 RID: 11971
		private static readonly ConfigurationProperty _propPageBaseType = new ConfigurationProperty("pageBaseType", typeof(string), "System.Web.UI.Page", ConfigurationPropertyOptions.None);

		// Token: 0x04002EC4 RID: 11972
		private static readonly ConfigurationProperty _propUserControlBaseType = new ConfigurationProperty("userControlBaseType", typeof(string), "System.Web.UI.UserControl", ConfigurationPropertyOptions.None);

		// Token: 0x04002EC5 RID: 11973
		private static readonly ConfigurationProperty _propValidateRequest = new ConfigurationProperty("validateRequest", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EC6 RID: 11974
		private static readonly ConfigurationProperty _propMasterPageFile = new ConfigurationProperty("masterPageFile", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002EC7 RID: 11975
		private static readonly ConfigurationProperty _propTheme = new ConfigurationProperty("theme", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002EC8 RID: 11976
		private static readonly ConfigurationProperty _propNamespaces = new ConfigurationProperty("namespaces", typeof(NamespaceCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002EC9 RID: 11977
		private static readonly ConfigurationProperty _propControls = new ConfigurationProperty("controls", typeof(TagPrefixCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002ECA RID: 11978
		private static readonly ConfigurationProperty _propTagMapping = new ConfigurationProperty("tagMapping", typeof(TagMapCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002ECB RID: 11979
		private static readonly ConfigurationProperty _propMaxPageStateFieldLength = new ConfigurationProperty("maxPageStateFieldLength", typeof(int), Page.DefaultMaxPageStateFieldLength, ConfigurationPropertyOptions.None);

		// Token: 0x04002ECC RID: 11980
		private static readonly ConfigurationProperty _propCompilationMode = new ConfigurationProperty("compilationMode", typeof(CompilationMode), CompilationMode.Always, ConfigurationPropertyOptions.None);

		// Token: 0x04002ECD RID: 11981
		private static readonly ConfigurationProperty _propStyleSheetTheme = new ConfigurationProperty("styleSheetTheme", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002ECE RID: 11982
		private static readonly ConfigurationProperty _propPageParserFilterType = new ConfigurationProperty("pageParserFilterType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002ECF RID: 11983
		private static readonly ConfigurationProperty _propViewStateEncryptionMode = new ConfigurationProperty("viewStateEncryptionMode", typeof(ViewStateEncryptionMode), ViewStateEncryptionMode.Auto, ConfigurationPropertyOptions.None);

		// Token: 0x04002ED0 RID: 11984
		private static readonly ConfigurationProperty _propMaintainScrollPosition = new ConfigurationProperty("maintainScrollPositionOnPostBack", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002ED1 RID: 11985
		private static readonly ConfigurationProperty _propAsyncTimeout = new ConfigurationProperty("asyncTimeout", typeof(TimeSpan), TimeSpan.FromSeconds((double)Page.DefaultAsyncTimeoutSeconds), StdValidatorsAndConverters.TimeSpanSecondsConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002ED2 RID: 11986
		private static readonly ConfigurationProperty _propRenderAllHiddenFieldsAtTopOfForm = new ConfigurationProperty("renderAllHiddenFieldsAtTopOfForm", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002ED3 RID: 11987
		private static readonly ConfigurationProperty _propClientIDMode = new ConfigurationProperty("clientIDMode", typeof(ClientIDMode), ClientIDMode.Predictable, ConfigurationPropertyOptions.None);

		// Token: 0x04002ED4 RID: 11988
		private static readonly ConfigurationProperty _propIgnoreDeviceFilters = new ConfigurationProperty("ignoreDeviceFilters", typeof(IgnoreDeviceFilterElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002ED5 RID: 11989
		private VirtualPath _virtualPath;

		// Token: 0x04002ED6 RID: 11990
		private string _masterPageFile;

		// Token: 0x04002ED7 RID: 11991
		private Type _pageBaseType;

		// Token: 0x04002ED8 RID: 11992
		private Type _userControlBaseType;

		// Token: 0x04002ED9 RID: 11993
		private Type _pageParserFilterType;

		// Token: 0x04002EDA RID: 11994
		private bool _themeChecked;

		// Token: 0x04002EDB RID: 11995
		private bool _styleSheetThemeChecked;

		// Token: 0x04002EDC RID: 11996
		private ClientIDMode? _clientIDMode;

		// Token: 0x04002EDD RID: 11997
		private Version _controlRenderingCompatibilityVersion;

		// Token: 0x04002EDE RID: 11998
		private TagNamespaceRegisterEntryTable _tagNamespaceRegisterEntries;

		// Token: 0x04002EDF RID: 11999
		private Hashtable _userControlRegisterEntries;
	}
}

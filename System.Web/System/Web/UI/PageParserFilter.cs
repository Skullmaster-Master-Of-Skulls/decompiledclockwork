using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Compilation;
using System.Web.Configuration;

namespace System.Web.UI
{
	/// <summary>Provides an abstract base class for a page parser filter that is used by the ASP.NET parser to determine whether an item is allowed in the page at parse time. </summary>
	// Token: 0x020002D9 RID: 729
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Medium)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Medium)]
	public abstract class PageParserFilter
	{
		/// <summary>Gets the virtual path to the page currently being parsed.</summary>
		/// <returns>A virtual path to an ASP.NET page.</returns>
		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002208 RID: 8712 RVA: 0x0006F99A File Offset: 0x0006DB9A
		protected string VirtualPath
		{
			get
			{
				return this._virtualPath.VirtualPathString;
			}
		}

		/// <summary>Gets the line number that is currently being parsed in the file.</summary>
		/// <returns>The integer value representing the line in the file that the parser filter is currently processing.</returns>
		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x0006F9A7 File Offset: 0x0006DBA7
		protected int Line
		{
			get
			{
				return this._parser._lineNumber;
			}
		}

		/// <summary>Gets a value that indicates whether the parser filter was called from the page.</summary>
		/// <returns>
		///     <see langword="true" /> if a parser filter was called from the page; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x0600220A RID: 8714 RVA: 0x0006F9B4 File Offset: 0x0006DBB4
		// (set) Token: 0x0600220B RID: 8715 RVA: 0x0006F9BC File Offset: 0x0006DBBC
		private protected bool CalledFromParseControl { protected get; private set; }

		// Token: 0x0600220C RID: 8716 RVA: 0x0006F9C8 File Offset: 0x0006DBC8
		internal static PageParserFilter Create(PagesSection pagesConfig, VirtualPath virtualPath, TemplateParser parser)
		{
			PageParserFilter pageParserFilter = pagesConfig.CreateControlTypeFilter();
			if (pageParserFilter != null)
			{
				pageParserFilter.InitializeInternal(virtualPath, parser);
			}
			return pageParserFilter;
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x0006F9E8 File Offset: 0x0006DBE8
		internal void InitializeInternal(VirtualPath virtualPath, TemplateParser parser)
		{
			this._parser = parser;
			this._virtualPath = virtualPath;
			this.Initialize();
			this._numberOfControlsAllowed = this.NumberOfControlsAllowed;
			this._dependenciesAllowed = this.TotalNumberOfDependenciesAllowed + 1;
			this._directDependenciesAllowed = this.NumberOfDirectDependenciesAllowed + 1;
			this.CalledFromParseControl = parser.flags[67108864];
		}

		/// <summary>Initializes a filter used for a page.</summary>
		// Token: 0x0600220E RID: 8718 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Initialize()
		{
		}

		/// <summary>Called by an ASP.NET page parser to notify a filter when the parsing of a page is complete.</summary>
		/// <param name="rootBuilder">The <see cref="T:System.Web.UI.ControlBuilder" /> associated with the page parsing.</param>
		// Token: 0x0600220F RID: 8719 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ParseComplete(ControlBuilder rootBuilder)
		{
		}

		/// <summary>Retrieves the current compilation mode for the page.</summary>
		/// <param name="current">The current compilation mode for the page.</param>
		/// <returns>One of the <see cref="T:System.Web.UI.CompilationMode" /> values.</returns>
		// Token: 0x06002210 RID: 8720 RVA: 0x000363DC File Offset: 0x000345DC
		public virtual CompilationMode GetCompilationMode(CompilationMode current)
		{
			return current;
		}

		/// <summary>Gets a value indicating whether an ASP.NET parser filter permits code on the page. </summary>
		/// <returns>
		///     <see langword="true" /> if a parser filter permits code; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool AllowCode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x0006FA47 File Offset: 0x0006DC47
		internal bool AllowControlInternal(Type controlType, ControlBuilder builder)
		{
			this.OnControlAdded();
			return this.AllowControl(controlType, builder);
		}

		/// <summary>Gets a value indicating whether the specified control type is allowed for this page.</summary>
		/// <param name="controlType">A <see cref="T:System.Type" /> that represents the type of control to add.</param>
		/// <param name="builder">A <see cref="T:System.Web.UI.ControlBuilder" /> used to build the specified type of control.</param>
		/// <returns>
		///     <see langword="true" /> if the control can be used with the current page; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x06002213 RID: 8723 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool AllowControl(Type controlType, ControlBuilder builder)
		{
			return false;
		}

		/// <summary>Determines whether the page can be derived from the specified <see cref="T:System.Type" />.</summary>
		/// <param name="baseType">A <see cref="T:System.Type" /> that represents the potential base class of the current page.</param>
		/// <returns>
		///     <see langword="true" /> if the page can inherit from the specified type; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06002214 RID: 8724 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool AllowBaseType(Type baseType)
		{
			return false;
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x0006FA58 File Offset: 0x0006DC58
		internal bool AllowVirtualReference(CompilationSection compConfig, VirtualPath referenceVirtualPath)
		{
			string extension = referenceVirtualPath.Extension;
			Type buildProviderTypeFromExtension = CompilationUtil.GetBuildProviderTypeFromExtension(compConfig, extension, BuildProviderAppliesTo.Web, false);
			if (buildProviderTypeFromExtension == null)
			{
				return false;
			}
			VirtualReferenceType virtualReferenceType;
			if (buildProviderTypeFromExtension == typeof(PageBuildProvider))
			{
				virtualReferenceType = VirtualReferenceType.Page;
			}
			else if (buildProviderTypeFromExtension == typeof(UserControlBuildProvider))
			{
				virtualReferenceType = VirtualReferenceType.UserControl;
			}
			else if (buildProviderTypeFromExtension == typeof(MasterPageBuildProvider))
			{
				virtualReferenceType = VirtualReferenceType.Master;
			}
			else if (buildProviderTypeFromExtension == typeof(SourceFileBuildProvider))
			{
				virtualReferenceType = VirtualReferenceType.SourceFile;
			}
			else
			{
				virtualReferenceType = VirtualReferenceType.Other;
			}
			return this.AllowVirtualReference(referenceVirtualPath.VirtualPathString, virtualReferenceType);
		}

		/// <summary>Determines whether a parser permits a virtual reference to a specific type of resource on a page.</summary>
		/// <param name="referenceVirtualPath">The virtual path to a resource, such as a master page file, ASP.NET page, or user control. </param>
		/// <param name="referenceType">A <see cref="T:System.Web.UI.VirtualReferenceType" /> value that identifies the type of resource.</param>
		/// <returns>
		///     <see langword="true" /> if the parser permits a virtual reference to a specific type of resource; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002216 RID: 8726 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool AllowVirtualReference(string referenceVirtualPath, VirtualReferenceType referenceType)
		{
			return false;
		}

		/// <summary>Determines whether a parser permits a specific server-side include on a page.</summary>
		/// <param name="includeVirtualPath">The virtual path to the included file.</param>
		/// <returns>
		///     <see langword="true" /> if a parser permits the specific server-side include; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06002217 RID: 8727 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool AllowServerSideInclude(string includeVirtualPath)
		{
			return false;
		}

		/// <summary>Allows the page parser filter to preprocess page directives.</summary>
		/// <param name="directiveName">The page directive.</param>
		/// <param name="attributes">A collection of attributes and values parsed from the page.</param>
		// Token: 0x06002218 RID: 8728 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void PreprocessDirective(string directiveName, IDictionary attributes)
		{
		}

		/// <summary>Gets the maximum number of controls that a parser filter can parse for a single page.</summary>
		/// <returns>The maximum number of controls a parser filter can parse for a page. The default value is 0, which indicates that no controls are parsed.</returns>
		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002219 RID: 8729 RVA: 0x00007722 File Offset: 0x00005922
		public virtual int NumberOfControlsAllowed
		{
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the maximum number of direct and indirect file dependencies that the page parser permits for a single page.</summary>
		/// <returns>The maximum number of direct and indirect file dependencies the page parser can parse for a page. The default is 0, which indicates that no dependencies are allowed.</returns>
		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x00007722 File Offset: 0x00005922
		public virtual int TotalNumberOfDependenciesAllowed
		{
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the maximum number of direct file dependencies that the page parser permits for a single page.</summary>
		/// <returns>The maximum number of direct file dependencies the page parser can parse for a page. The default is 0, which that indicates no dependencies are allowed.</returns>
		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x00007722 File Offset: 0x00005922
		public virtual int NumberOfDirectDependenciesAllowed
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x0006FAE8 File Offset: 0x0006DCE8
		private void OnControlAdded()
		{
			if (this._numberOfControlsAllowed < 0)
			{
				return;
			}
			this._currentControlCount++;
			if (this._currentControlCount > this._numberOfControlsAllowed)
			{
				throw new HttpException(SR.GetString("Too_many_controls", new object[] { this._numberOfControlsAllowed.ToString(CultureInfo.CurrentCulture) }));
			}
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x0006FB44 File Offset: 0x0006DD44
		internal void OnDependencyAdded()
		{
			if (this._dependenciesAllowed <= 0)
			{
				return;
			}
			this._currentDependenciesCount++;
			if (this._currentDependenciesCount > this._dependenciesAllowed)
			{
				throw new HttpException(SR.GetString("Too_many_dependencies", new object[]
				{
					this.VirtualPath,
					this._dependenciesAllowed.ToString(CultureInfo.CurrentCulture)
				}));
			}
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x0006FBAC File Offset: 0x0006DDAC
		internal void OnDirectDependencyAdded()
		{
			if (this._directDependenciesAllowed <= 0)
			{
				return;
			}
			this._currentDirectDependenciesCount++;
			if (this._currentDirectDependenciesCount > this._directDependenciesAllowed)
			{
				throw new HttpException(SR.GetString("Too_many_direct_dependencies", new object[]
				{
					this.VirtualPath,
					this._directDependenciesAllowed.ToString(CultureInfo.CurrentCulture)
				}));
			}
		}

		/// <summary>Returns a value that indicates whether a code block should be processed by subsequent parser filters.</summary>
		/// <param name="codeType">One of the <see cref="T:System.Web.UI.CodeConstructType" /> enumeration values that identifies the type of the code construct.</param>
		/// <param name="code">The string literal that contains the code inside the code construct.</param>
		/// <returns>
		///     <see langword="true" /> if the parser should process a code construct further; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x0600221F RID: 8735 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool ProcessCodeConstruct(CodeConstructType codeType, string code)
		{
			return false;
		}

		/// <summary>Returns a value that indicates whether the parser filter processes a data binding expression in an attribute.</summary>
		/// <param name="controlId">The ID of the control that contains the data binding attribute.</param>
		/// <param name="name">The name of the attribute with the data binding expression.</param>
		/// <param name="value">The data binding expression.</param>
		/// <returns>
		///     <see langword="true" /> if the parser filter processes data binding attributes; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06002220 RID: 8736 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool ProcessDataBindingAttribute(string controlId, string name, string value)
		{
			return false;
		}

		/// <summary>Returns a value that indicates whether event handlers should be processed further by the parser filter.</summary>
		/// <param name="controlId">The ID of the control whose event has the event handler to process.</param>
		/// <param name="eventName">The event name of the <paramref name="controlID" /> to filter on.</param>
		/// <param name="handlerName">The handler of the <paramref name="eventName" /> name to filter on.</param>
		/// <returns>
		///     <see langword="true" /> if the parser processes event handlers; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06002221 RID: 8737 RVA: 0x00007722 File Offset: 0x00005922
		public virtual bool ProcessEventHookup(string controlId, string eventName, string handlerName)
		{
			return false;
		}

		/// <summary>Returns a <see cref="T:System.Type" /> that should be used for pages or controls that are not dynamically compiled.</summary>
		/// <returns>The return <see cref="T:System.Type" /> that should be used for pages or controls that are not dynamically compiled. The default is <see langword="null" />.</returns>
		// Token: 0x06002222 RID: 8738 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual Type GetNoCompileUserControlType()
		{
			return null;
		}

		/// <summary>Adds a <see cref="T:System.Web.UI.ControlBuilder" /> object in the page control tree at the current page parser position.</summary>
		/// <param name="type">The control type that the <see cref="T:System.Web.UI.ControlBuilder" /> represents.</param>
		/// <param name="attributes">The <see cref="T:System.Collections.IDictionary" /> object that holds all the specified tag attributes.</param>
		// Token: 0x06002223 RID: 8739 RVA: 0x0006FC11 File Offset: 0x0006DE11
		protected void AddControl(Type type, IDictionary attributes)
		{
			this._parser.AddControl(type, attributes);
		}

		/// <summary>Sets a property on a control derived from the <see cref="T:System.Web.UI.TemplateControl" /> class, which includes the <see cref="T:System.Web.UI.Page" />, <see cref="T:System.Web.UI.UserControl" />, and <see cref="T:System.Web.UI.MasterPage" /> controls.</summary>
		/// <param name="filter">A string containing the value of the filter on an expression. For an example, see <see cref="T:System.Web.UI.PropertyEntry" />.</param>
		/// <param name="name">The name of the property to set a value for.</param>
		/// <param name="value">The value of the property to set.</param>
		// Token: 0x06002224 RID: 8740 RVA: 0x0006FC20 File Offset: 0x0006DE20
		protected void SetPageProperty(string filter, string name, string value)
		{
			if (filter == null)
			{
				filter = string.Empty;
			}
			this._parser.RootBuilder.PreprocessAttribute(filter, name, value, true, 0, 0);
		}

		// Token: 0x04001C0F RID: 7183
		private VirtualPath _virtualPath;

		// Token: 0x04001C10 RID: 7184
		private TemplateParser _parser;

		// Token: 0x04001C12 RID: 7186
		private int _numberOfControlsAllowed;

		// Token: 0x04001C13 RID: 7187
		private int _currentControlCount;

		// Token: 0x04001C14 RID: 7188
		private int _dependenciesAllowed;

		// Token: 0x04001C15 RID: 7189
		private int _currentDependenciesCount;

		// Token: 0x04001C16 RID: 7190
		private int _directDependenciesAllowed;

		// Token: 0x04001C17 RID: 7191
		private int _currentDirectDependenciesCount;
	}
}

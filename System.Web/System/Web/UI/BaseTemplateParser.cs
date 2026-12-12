using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Implements ASP.NET template parsing for template files.</summary>
	// Token: 0x02000240 RID: 576
	public abstract class BaseTemplateParser : TemplateParser
	{
		// Token: 0x06001AD7 RID: 6871 RVA: 0x00054138 File Offset: 0x00052338
		internal Type GetDesignTimeUserControlType(string tagPrefix, string tagName)
		{
			Type type = typeof(UserControl);
			IDesignerHost designerHost = base.DesignerHost;
			if (designerHost != null)
			{
				IUserControlTypeResolutionService userControlTypeResolutionService = (IUserControlTypeResolutionService)designerHost.GetService(typeof(IUserControlTypeResolutionService));
				if (userControlTypeResolutionService != null)
				{
					try
					{
						type = userControlTypeResolutionService.GetType(tagPrefix, tagName);
					}
					catch
					{
					}
				}
			}
			return type;
		}

		/// <summary>Compiles and returns the type of the <see cref="T:System.Web.UI.UserControl" /> object that is specified by the virtual path.</summary>
		/// <param name="virtualPath">The virtual path of the <see cref="T:System.Web.UI.UserControl" />. </param>
		/// <returns>The type of the user control. </returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.UserControl" /> specified by <paramref name="virtualPath" /> is marked as no compile.- or -The parser does not permit a virtual reference to the <see cref="T:System.Web.UI.UserControl" />. </exception>
		// Token: 0x06001AD8 RID: 6872 RVA: 0x00054194 File Offset: 0x00052394
		protected internal Type GetUserControlType(string virtualPath)
		{
			return this.GetUserControlType(VirtualPath.Create(virtualPath));
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x000541A4 File Offset: 0x000523A4
		internal Type GetUserControlType(VirtualPath virtualPath)
		{
			Type type = this.GetReferencedType(virtualPath, false);
			if (type == null)
			{
				if (this._pageParserFilter != null)
				{
					type = this._pageParserFilter.GetNoCompileUserControlType();
				}
				if (type == null)
				{
					base.ProcessError(SR.GetString("Cant_use_nocompile_uc", new object[] { virtualPath }));
				}
			}
			else
			{
				Util.CheckAssignableType(typeof(UserControl), type);
			}
			return type;
		}

		/// <summary>Compiles and returns the type of the <see cref="T:System.Web.UI.Page" /> or <see cref="T:System.Web.UI.UserControl" /> control that is specified by the virtual path.</summary>
		/// <param name="virtualPath">The virtual path of the <see cref="T:System.Web.UI.Page" /> or <see cref="T:System.Web.UI.UserControl" />. </param>
		/// <returns>The type of the page or user control.</returns>
		/// <exception cref="T:System.Web.HttpException">The parser does not permit a virtual reference to the resource specified by <paramref name="virtualPath" />. </exception>
		// Token: 0x06001ADA RID: 6874 RVA: 0x0005420D File Offset: 0x0005240D
		protected Type GetReferencedType(string virtualPath)
		{
			return this.GetReferencedType(VirtualPath.Create(virtualPath));
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x0005421B File Offset: 0x0005241B
		internal Type GetReferencedType(VirtualPath virtualPath)
		{
			return this.GetReferencedType(virtualPath, true);
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x00054228 File Offset: 0x00052428
		internal Type GetReferencedType(VirtualPath virtualPath, bool allowNoCompile)
		{
			virtualPath = base.ResolveVirtualPath(virtualPath);
			if (this._pageParserFilter != null && !this._pageParserFilter.AllowVirtualReference(base.CompConfig, virtualPath))
			{
				base.ProcessError(SR.GetString("Reference_not_allowed", new object[] { virtualPath }));
			}
			BuildResult buildResult = null;
			try
			{
				buildResult = BuildManager.GetVPathBuildResult(virtualPath);
			}
			catch (HttpCompileException ex)
			{
				if (ex.VirtualPathDependencies != null)
				{
					foreach (object obj in ex.VirtualPathDependencies)
					{
						string text = (string)obj;
						base.AddSourceDependency(VirtualPath.Create(text));
					}
				}
				throw;
			}
			catch
			{
				if (this.IgnoreParseErrors)
				{
					base.AddSourceDependency(virtualPath);
				}
				throw;
			}
			BuildResultNoCompileTemplateControl buildResultNoCompileTemplateControl = buildResult as BuildResultNoCompileTemplateControl;
			Type type;
			if (buildResultNoCompileTemplateControl != null)
			{
				if (!allowNoCompile)
				{
					return null;
				}
				type = buildResultNoCompileTemplateControl.BaseType;
			}
			else
			{
				if (!(buildResult is BuildResultCompiledType))
				{
					throw new HttpException(SR.GetString("Invalid_typeless_reference", new object[] { "src" }));
				}
				BuildResultCompiledType buildResultCompiledType = (BuildResultCompiledType)buildResult;
				type = buildResultCompiledType.ResultType;
			}
			base.AddTypeDependency(type);
			base.AddBuildResultDependency(buildResult);
			return type;
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x00054370 File Offset: 0x00052570
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			if (StringUtil.EqualsIgnoreCase(directiveName, "register"))
			{
				string andRemoveNonEmptyIdentifierAttribute = Util.GetAndRemoveNonEmptyIdentifierAttribute(directive, "tagprefix", true);
				string andRemoveNonEmptyIdentifierAttribute2 = Util.GetAndRemoveNonEmptyIdentifierAttribute(directive, "tagname", false);
				VirtualPath andRemoveVirtualPathAttribute = Util.GetAndRemoveVirtualPathAttribute(directive, "src", false);
				string andRemoveNonEmptyNoSpaceAttribute = Util.GetAndRemoveNonEmptyNoSpaceAttribute(directive, "namespace", false);
				string andRemoveNonEmptyAttribute = Util.GetAndRemoveNonEmptyAttribute(directive, "assembly", false);
				RegisterDirectiveEntry registerDirectiveEntry;
				if (andRemoveNonEmptyIdentifierAttribute2 != null)
				{
					if (andRemoveVirtualPathAttribute == null)
					{
						throw new HttpException(SR.GetString("Missing_attr", new object[] { "src" }));
					}
					if (andRemoveNonEmptyNoSpaceAttribute != null)
					{
						throw new HttpException(SR.GetString("Invalid_attr", new object[] { "namespace", "tagname" }));
					}
					if (andRemoveNonEmptyAttribute != null)
					{
						throw new HttpException(SR.GetString("Invalid_attr", new object[] { "assembly", "tagname" }));
					}
					UserControlRegisterEntry userControlRegisterEntry = new UserControlRegisterEntry(andRemoveNonEmptyIdentifierAttribute, andRemoveNonEmptyIdentifierAttribute2);
					userControlRegisterEntry.UserControlSource = andRemoveVirtualPathAttribute;
					registerDirectiveEntry = userControlRegisterEntry;
					base.TypeMapper.ProcessUserControlRegistration(userControlRegisterEntry);
				}
				else
				{
					if (andRemoveVirtualPathAttribute != null)
					{
						throw new HttpException(SR.GetString("Missing_attr", new object[] { "tagname" }));
					}
					if (andRemoveNonEmptyNoSpaceAttribute == null)
					{
						throw new HttpException(SR.GetString("Missing_attr", new object[] { "namespace" }));
					}
					TagNamespaceRegisterEntry tagNamespaceRegisterEntry = new TagNamespaceRegisterEntry(andRemoveNonEmptyIdentifierAttribute, andRemoveNonEmptyNoSpaceAttribute, andRemoveNonEmptyAttribute);
					registerDirectiveEntry = tagNamespaceRegisterEntry;
					base.TypeMapper.ProcessTagNamespaceRegistration(tagNamespaceRegisterEntry);
				}
				registerDirectiveEntry.Line = this._lineNumber;
				registerDirectiveEntry.VirtualPath = base.CurrentVirtualPathString;
				Util.CheckUnknownDirectiveAttributes(directiveName, directive);
				return;
			}
			base.ProcessDirective(directiveName, directive);
		}

		// Token: 0x0400186E RID: 6254
		private const string _sourceString = "src";

		// Token: 0x0400186F RID: 6255
		private const string _namespaceString = "namespace";

		// Token: 0x04001870 RID: 6256
		private const string _tagnameString = "tagname";
	}
}

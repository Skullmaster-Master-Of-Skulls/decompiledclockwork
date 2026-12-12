using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Implements ASP.NET template parsing for template controls.</summary>
	// Token: 0x0200030F RID: 783
	public abstract class TemplateControlParser : BaseTemplateParser
	{
		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x000764E5 File Offset: 0x000746E5
		internal OutputCacheParameters OutputCacheParameters
		{
			get
			{
				return this._outputCacheSettings;
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x0600244B RID: 9291 RVA: 0x000764ED File Offset: 0x000746ED
		internal bool FAutoEventWireup
		{
			get
			{
				return !this.flags[131072];
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x0600244C RID: 9292 RVA: 0x00076502 File Offset: 0x00074702
		internal override bool RequiresCompilation
		{
			get
			{
				return this.flags[16] || base.CompilationMode == CompilationMode.Always;
			}
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x00076520 File Offset: 0x00074720
		internal override void ProcessConfigSettings()
		{
			base.ProcessConfigSettings();
			if (base.PagesConfig != null)
			{
				this.flags[131072] = !base.PagesConfig.AutoEventWireup;
				if (!base.PagesConfig.EnableViewState)
				{
					this._mainDirectiveConfigSettings["enableviewstate"] = Util.GetStringFromBool(base.PagesConfig.EnableViewState);
				}
				base.CompilationMode = base.PagesConfig.CompilationMode;
			}
			if (this._pageParserFilter != null)
			{
				base.CompilationMode = this._pageParserFilter.GetCompilationMode(base.CompilationMode);
			}
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x000765B8 File Offset: 0x000747B8
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			if (StringUtil.EqualsIgnoreCase(directiveName, "outputcache"))
			{
				if (this.FInDesigner)
				{
					return;
				}
				if (this._outputCacheSettings == null)
				{
					this._outputCacheSettings = new OutputCacheParameters();
				}
				if (this._outputCacheDirective != null)
				{
					throw new HttpException(SR.GetString("Only_one_directive_allowed", new object[] { directiveName }));
				}
				this.ProcessOutputCacheDirective(directiveName, directive);
				this._outputCacheDirective = directive;
				return;
			}
			else
			{
				if (!StringUtil.EqualsIgnoreCase(directiveName, "reference"))
				{
					base.ProcessDirective(directiveName, directive);
					return;
				}
				if (this.FInDesigner)
				{
					return;
				}
				VirtualPath virtualPath = Util.GetAndRemoveVirtualPathAttribute(directive, "virtualpath");
				bool flag = false;
				bool flag2 = false;
				VirtualPath virtualPath2 = Util.GetAndRemoveVirtualPathAttribute(directive, "page");
				if (virtualPath2 != null)
				{
					if (virtualPath != null)
					{
						base.ProcessError(SR.GetString("Invalid_reference_directive"));
						return;
					}
					virtualPath = virtualPath2;
					flag = true;
				}
				virtualPath2 = Util.GetAndRemoveVirtualPathAttribute(directive, "control");
				if (virtualPath2 != null)
				{
					if (virtualPath != null)
					{
						base.ProcessError(SR.GetString("Invalid_reference_directive"));
						return;
					}
					virtualPath = virtualPath2;
					flag2 = true;
				}
				if (virtualPath == null)
				{
					base.ProcessError(SR.GetString("Invalid_reference_directive"));
					return;
				}
				Type referencedType = base.GetReferencedType(virtualPath);
				if (referencedType == null)
				{
					base.ProcessError(SR.GetString("Invalid_reference_directive_attrib", new object[] { virtualPath }));
				}
				if (flag && !typeof(Page).IsAssignableFrom(referencedType))
				{
					base.ProcessError(SR.GetString("Invalid_reference_directive_attrib", new object[] { virtualPath }));
				}
				if (flag2 && !typeof(UserControl).IsAssignableFrom(referencedType))
				{
					base.ProcessError(SR.GetString("Invalid_reference_directive_attrib", new object[] { virtualPath }));
				}
				Util.CheckUnknownDirectiveAttributes(directiveName, directive);
				return;
			}
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x00076768 File Offset: 0x00074968
		internal override void ProcessMainDirective(IDictionary mainDirective)
		{
			object obj = null;
			try
			{
				obj = Util.GetAndRemoveEnumAttribute(mainDirective, typeof(CompilationMode), "compilationmode");
			}
			catch (Exception ex)
			{
				base.ProcessError(ex.Message);
			}
			if (obj != null)
			{
				base.CompilationMode = (CompilationMode)obj;
				if (this._pageParserFilter != null)
				{
					base.CompilationMode = this._pageParserFilter.GetCompilationMode(base.CompilationMode);
				}
			}
			base.ProcessMainDirective(mainDirective);
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x000767E4 File Offset: 0x000749E4
		internal override bool ProcessMainDirectiveAttribute(string deviceName, string name, string value, IDictionary parseData)
		{
			if (!(name == "targetschema"))
			{
				if (!(name == "autoeventwireup"))
				{
					if (name == "enabletheming")
					{
						return false;
					}
					if (!(name == "codefilebaseclass"))
					{
						return base.ProcessMainDirectiveAttribute(deviceName, name, value, parseData);
					}
					parseData[name] = Util.GetNonEmptyAttribute(name, value);
				}
				else
				{
					base.OnFoundAttributeRequiringCompilation(name);
					this.flags[131072] = !Util.GetBooleanAttribute(name, value);
				}
			}
			base.ValidateBuiltInAttribute(deviceName, name, value);
			return true;
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x00076874 File Offset: 0x00074A74
		internal override void ProcessUnknownMainDirectiveAttribute(string filter, string attribName, string value)
		{
			if (attribName == "id")
			{
				base.ProcessUnknownMainDirectiveAttribute(filter, attribName, value);
				return;
			}
			try
			{
				base.RootBuilder.PreprocessAttribute(filter, attribName, value, true, 0, 0);
			}
			catch (Exception ex)
			{
				base.ProcessError(SR.GetString("Attrib_parse_error", new object[] { attribName, ex.Message }));
			}
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x000768E4 File Offset: 0x00074AE4
		private void AddStaticObjectAssemblyDependencies(HttpStaticObjectsCollection staticObjects)
		{
			if (staticObjects == null || staticObjects.Objects == null)
			{
				return;
			}
			IDictionaryEnumerator enumerator = staticObjects.Objects.GetEnumerator();
			while (enumerator.MoveNext())
			{
				HttpStaticObjectsEntry httpStaticObjectsEntry = (HttpStaticObjectsEntry)enumerator.Value;
				base.AddTypeDependency(httpStaticObjectsEntry.ObjectType);
			}
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x0007692C File Offset: 0x00074B2C
		internal Type GetDirectiveType(IDictionary directive, string directiveName)
		{
			string andRemoveNonEmptyNoSpaceAttribute = Util.GetAndRemoveNonEmptyNoSpaceAttribute(directive, "typeName");
			VirtualPath andRemoveVirtualPathAttribute = Util.GetAndRemoveVirtualPathAttribute(directive, "virtualPath");
			if (andRemoveNonEmptyNoSpaceAttribute == null == (andRemoveVirtualPathAttribute == null))
			{
				throw new HttpException(SR.GetString("Invalid_typeNameOrVirtualPath_directive", new object[] { directiveName }));
			}
			Type type;
			if (andRemoveNonEmptyNoSpaceAttribute != null)
			{
				type = base.GetType(andRemoveNonEmptyNoSpaceAttribute);
				base.AddTypeDependency(type);
			}
			else
			{
				type = base.GetReferencedType(andRemoveVirtualPathAttribute);
			}
			Util.CheckUnknownDirectiveAttributes(directiveName, directive);
			return type;
		}

		// Token: 0x06002454 RID: 9300 RVA: 0x000769A0 File Offset: 0x00074BA0
		internal override void HandlePostParse()
		{
			base.HandlePostParse();
			if (!this.FInDesigner)
			{
				if (base.ScriptList.Count == 0 && base.BaseType == this.DefaultBaseType && base.CodeFileVirtualPath == null)
				{
					this.flags[131072] = true;
				}
				this._applicationObjects = HttpApplicationFactory.ApplicationState.StaticObjects;
				this.AddStaticObjectAssemblyDependencies(this._applicationObjects);
				this._sessionObjects = HttpApplicationFactory.ApplicationState.SessionStaticObjects;
				this.AddStaticObjectAssemblyDependencies(this._sessionObjects);
			}
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x00076A34 File Offset: 0x00074C34
		internal virtual void ProcessOutputCacheDirective(string directiveName, IDictionary directive)
		{
			int num = 0;
			string text = null;
			bool andRemovePositiveIntegerAttribute = Util.GetAndRemovePositiveIntegerAttribute(directive, "duration", ref num);
			if (andRemovePositiveIntegerAttribute)
			{
				this.OutputCacheParameters.Duration = num;
			}
			if (this is PageParser)
			{
				text = Util.GetAndRemoveNonEmptyAttribute(directive, "cacheProfile");
				if (text != null)
				{
					this.OutputCacheParameters.CacheProfile = text;
				}
			}
			if (!andRemovePositiveIntegerAttribute && (text == null || text.Length == 0) && this.FDurationRequiredOnOutputCache)
			{
				throw new HttpException(SR.GetString("Missing_attr", new object[] { "duration" }));
			}
			string andRemoveNonEmptyAttribute = Util.GetAndRemoveNonEmptyAttribute(directive, "varybycustom");
			if (andRemoveNonEmptyAttribute != null)
			{
				this.OutputCacheParameters.VaryByCustom = andRemoveNonEmptyAttribute;
			}
			string andRemoveNonEmptyAttribute2 = Util.GetAndRemoveNonEmptyAttribute(directive, "varybycontrol");
			if (andRemoveNonEmptyAttribute2 != null)
			{
				this.OutputCacheParameters.VaryByControl = andRemoveNonEmptyAttribute2;
			}
			string andRemoveNonEmptyAttribute3 = Util.GetAndRemoveNonEmptyAttribute(directive, "varybyparam");
			if (andRemoveNonEmptyAttribute3 != null)
			{
				this.OutputCacheParameters.VaryByParam = andRemoveNonEmptyAttribute3;
			}
			if (andRemoveNonEmptyAttribute3 == null && andRemoveNonEmptyAttribute2 == null && (text == null || text.Length == 0) && this.FVaryByParamsRequiredOnOutputCache)
			{
				throw new HttpException(SR.GetString("Missing_varybyparam_attr"));
			}
			if (StringUtil.EqualsIgnoreCase(andRemoveNonEmptyAttribute3, "none"))
			{
				this.OutputCacheParameters.VaryByParam = null;
			}
			if (StringUtil.EqualsIgnoreCase(andRemoveNonEmptyAttribute2, "none"))
			{
				this.OutputCacheParameters.VaryByControl = null;
			}
			Util.CheckUnknownDirectiveAttributes(directiveName, directive, this.UnknownOutputCacheAttributeError);
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06002456 RID: 9302 RVA: 0x000097B7 File Offset: 0x000079B7
		internal virtual bool FDurationRequiredOnOutputCache
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06002457 RID: 9303 RVA: 0x000097B7 File Offset: 0x000079B7
		internal virtual bool FVaryByParamsRequiredOnOutputCache
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06002458 RID: 9304
		internal abstract string UnknownOutputCacheAttributeError { get; }

		// Token: 0x04001CFE RID: 7422
		private IDictionary _outputCacheDirective;

		// Token: 0x04001CFF RID: 7423
		private OutputCacheParameters _outputCacheSettings;
	}
}

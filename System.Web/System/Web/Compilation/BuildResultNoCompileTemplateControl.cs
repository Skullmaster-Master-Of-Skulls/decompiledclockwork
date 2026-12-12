using System;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200081A RID: 2074
	internal abstract class BuildResultNoCompileTemplateControl : BuildResult, ITypedWebObjectFactory, IWebObjectFactory
	{
		// Token: 0x06006350 RID: 25424 RVA: 0x0015BC50 File Offset: 0x00159E50
		internal BuildResultNoCompileTemplateControl(Type baseType, TemplateParser parser)
		{
			this._baseType = baseType;
			this._rootBuilder = parser.RootBuilder;
			this._rootBuilder.PrepareNoCompilePageSupport();
		}

		// Token: 0x06006351 RID: 25425 RVA: 0x0015B1AA File Offset: 0x001593AA
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.Invalid;
		}

		// Token: 0x17001C1F RID: 7199
		// (get) Token: 0x06006352 RID: 25426 RVA: 0x00007722 File Offset: 0x00005922
		internal override bool CacheToDisk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001C20 RID: 7200
		// (get) Token: 0x06006353 RID: 25427 RVA: 0x0015BC76 File Offset: 0x00159E76
		internal override TimeSpan MemoryCacheSlidingExpiration
		{
			get
			{
				return TimeSpan.FromMinutes(5.0);
			}
		}

		// Token: 0x17001C21 RID: 7201
		// (get) Token: 0x06006354 RID: 25428 RVA: 0x0015BC86 File Offset: 0x00159E86
		internal Type BaseType
		{
			get
			{
				return this._baseType;
			}
		}

		// Token: 0x06006355 RID: 25429 RVA: 0x0015BC90 File Offset: 0x00159E90
		public virtual object CreateInstance()
		{
			TemplateControl templateControl = (TemplateControl)HttpRuntime.FastCreatePublicInstance(this._baseType);
			templateControl.TemplateControlVirtualPath = base.VirtualPath;
			templateControl.TemplateControlVirtualDirectory = base.VirtualPath.Parent;
			templateControl.SetNoCompileBuildResult(this);
			return templateControl;
		}

		// Token: 0x17001C22 RID: 7202
		// (get) Token: 0x06006356 RID: 25430 RVA: 0x0015BC86 File Offset: 0x00159E86
		public virtual Type InstantiatedType
		{
			get
			{
				return this._baseType;
			}
		}

		// Token: 0x06006357 RID: 25431 RVA: 0x0015BCD4 File Offset: 0x00159ED4
		internal virtual void FrameworkInitialize(TemplateControl templateControl)
		{
			HttpContext httpContext = HttpContext.Current;
			TemplateControl templateControl2 = httpContext.TemplateControl;
			httpContext.TemplateControl = templateControl;
			try
			{
				if (!this._initialized)
				{
					lock (this)
					{
						this._rootBuilder.InitObject(templateControl);
					}
					this._initialized = true;
				}
				else
				{
					this._rootBuilder.InitObject(templateControl);
				}
			}
			finally
			{
				if (templateControl2 != null)
				{
					httpContext.TemplateControl = templateControl2;
				}
			}
		}

		// Token: 0x04003375 RID: 13173
		protected Type _baseType;

		// Token: 0x04003376 RID: 13174
		protected RootBuilder _rootBuilder;

		// Token: 0x04003377 RID: 13175
		protected bool _initialized;
	}
}

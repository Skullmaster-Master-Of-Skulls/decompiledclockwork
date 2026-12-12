using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Web.UI
{
	// Token: 0x02000398 RID: 920
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TemplateBuilder : ControlBuilder, ITemplate
	{
		// Token: 0x06002CFC RID: 11516 RVA: 0x000CA2CB File Offset: 0x000C92CB
		public TemplateBuilder()
		{
			this._allowMultipleInstances = true;
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000CA2DA File Offset: 0x000C92DA
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
			if (base.InPageTheme && base.ParentBuilder != null && base.ParentBuilder.IsControlSkin)
			{
				((PageThemeParser)base.Parser).CurrentSkinBuilder = parentBuilder;
			}
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x000CA319 File Offset: 0x000C9319
		public override void CloseControl()
		{
			base.CloseControl();
			if (base.InPageTheme && base.ParentBuilder != null && base.ParentBuilder.IsControlSkin)
			{
				((PageThemeParser)base.Parser).CurrentSkinBuilder = null;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06002CFF RID: 11519 RVA: 0x000CA34F File Offset: 0x000C934F
		// (set) Token: 0x06002D00 RID: 11520 RVA: 0x000CA357 File Offset: 0x000C9357
		internal bool AllowMultipleInstances
		{
			get
			{
				return this._allowMultipleInstances;
			}
			set
			{
				this._allowMultipleInstances = value;
			}
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000CA360 File Offset: 0x000C9360
		public override object BuildObject()
		{
			return this;
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000CA363 File Offset: 0x000C9363
		public override bool NeedsTagInnerText()
		{
			return base.InDesigner;
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000CA36B File Offset: 0x000C936B
		internal void SetDesignerHost(IDesignerHost designerHost)
		{
			this._designerHost = designerHost;
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000CA374 File Offset: 0x000C9374
		public override void SetTagInnerText(string text)
		{
			this._tagInnerText = text;
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000CA380 File Offset: 0x000C9380
		public virtual void InstantiateIn(Control container)
		{
			IServiceProvider serviceProvider = null;
			if (this._designerHost != null)
			{
				serviceProvider = this._designerHost;
			}
			else if (!base.IsNoCompile)
			{
				ServiceContainer serviceContainer = new ServiceContainer();
				if (container is IThemeResolutionService)
				{
					serviceContainer.AddService(typeof(IThemeResolutionService), (IThemeResolutionService)container);
				}
				if (container is IFilterResolutionService)
				{
					serviceContainer.AddService(typeof(IFilterResolutionService), (IFilterResolutionService)container);
				}
				serviceProvider = serviceContainer;
			}
			HttpContext httpContext = null;
			TemplateControl templateControl = null;
			TemplateControl templateControl2 = container as TemplateControl;
			if (templateControl2 != null)
			{
				httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					templateControl = httpContext.TemplateControl;
				}
			}
			try
			{
				if (!base.IsNoCompile)
				{
					base.SetServiceProvider(serviceProvider);
				}
				if (httpContext != null)
				{
					httpContext.TemplateControl = templateControl2;
				}
				this.BuildChildren(container);
			}
			finally
			{
				if (!base.IsNoCompile)
				{
					base.SetServiceProvider(null);
				}
				if (httpContext != null)
				{
					httpContext.TemplateControl = templateControl;
				}
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06002D06 RID: 11526 RVA: 0x000CA45C File Offset: 0x000C945C
		// (set) Token: 0x06002D07 RID: 11527 RVA: 0x000CA464 File Offset: 0x000C9464
		public virtual string Text
		{
			get
			{
				return this._tagInnerText;
			}
			set
			{
				this._tagInnerText = value;
			}
		}

		// Token: 0x040020D2 RID: 8402
		internal string _tagInnerText;

		// Token: 0x040020D3 RID: 8403
		private bool _allowMultipleInstances;

		// Token: 0x040020D4 RID: 8404
		private IDesignerHost _designerHost;
	}
}

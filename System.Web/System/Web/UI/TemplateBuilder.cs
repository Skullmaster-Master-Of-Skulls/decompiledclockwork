using System;
using System.Collections;
using System.ComponentModel.Design;

namespace System.Web.UI
{
	/// <summary>Supports the page parser in building a template and the child controls it contains.</summary>
	// Token: 0x0200030B RID: 779
	public class TemplateBuilder : ControlBuilder, ITemplate
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.TemplateBuilder" /> class.</summary>
		// Token: 0x060023F7 RID: 9207 RVA: 0x00075769 File Offset: 0x00073969
		public TemplateBuilder()
		{
			this._allowMultipleInstances = true;
		}

		/// <summary>Initializes the template builder when a Web request is made.</summary>
		/// <param name="parser">The <see cref="T:System.Web.UI.TemplateParser" /> responsible for parsing the control. </param>
		/// <param name="parentBuilder">The <see cref="T:System.Web.UI.ControlBuilder" /> responsible for building the control. </param>
		/// <param name="type">The <see cref="T:System.Type" /> assigned to the control that the builder will create. </param>
		/// <param name="tagName">The name of the tag to build. This allows the builder to support multiple tag types. </param>
		/// <param name="ID">The <see cref="P:System.Web.UI.ControlBuilder.ID" /> assigned to the control. </param>
		/// <param name="attribs">The <see cref="T:System.Collections.IDictionary" /> that holds all the specified tag attributes. </param>
		// Token: 0x060023F8 RID: 9208 RVA: 0x00075778 File Offset: 0x00073978
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
			if (base.InPageTheme && base.ParentBuilder != null && base.ParentBuilder.IsControlSkin)
			{
				((PageThemeParser)base.Parser).CurrentSkinBuilder = parentBuilder;
			}
		}

		/// <summary>Called by the parser to inform the builder that the parsing of the control's opening and closing tags is complete. </summary>
		// Token: 0x060023F9 RID: 9209 RVA: 0x000757B7 File Offset: 0x000739B7
		public override void CloseControl()
		{
			base.CloseControl();
			if (base.InPageTheme && base.ParentBuilder != null && base.ParentBuilder.IsControlSkin)
			{
				((PageThemeParser)base.Parser).CurrentSkinBuilder = null;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060023FA RID: 9210 RVA: 0x000757ED File Offset: 0x000739ED
		// (set) Token: 0x060023FB RID: 9211 RVA: 0x000757F5 File Offset: 0x000739F5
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

		/// <summary>Used during design time to build the template and its child controls. </summary>
		/// <returns>A reference to the instance of the <see cref="T:System.Web.UI.TemplateBuilder" /> class.</returns>
		// Token: 0x060023FC RID: 9212 RVA: 0x00004335 File Offset: 0x00002535
		public override object BuildObject()
		{
			return this;
		}

		/// <summary>Determines if the control builder needs to get its inner text.</summary>
		/// <returns>
		///     <see langword="true" /> if the control builder needs to get its inner text. The default is <see langword="false" />.</returns>
		// Token: 0x060023FD RID: 9213 RVA: 0x000757FE File Offset: 0x000739FE
		public override bool NeedsTagInnerText()
		{
			return base.InDesigner;
		}

		// Token: 0x060023FE RID: 9214 RVA: 0x00075806 File Offset: 0x00073A06
		internal void SetDesignerHost(IDesignerHost designerHost)
		{
			this._designerHost = designerHost;
		}

		/// <summary>Saves the inner text of the template tag.</summary>
		/// <param name="text">The inner text of the template.</param>
		// Token: 0x060023FF RID: 9215 RVA: 0x0007580F File Offset: 0x00073A0F
		public override void SetTagInnerText(string text)
		{
			this._tagInnerText = text;
		}

		/// <summary>Defines the <see cref="T:System.Web.UI.Control" /> object that child controls and templates belong to in design time.</summary>
		/// <param name="container">The <see cref="T:System.Web.UI.Control" /> to contain the instances of controls from the inline template.</param>
		// Token: 0x06002400 RID: 9216 RVA: 0x00075818 File Offset: 0x00073A18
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

		/// <summary>Gets or sets the text between the opening and closing tags of the template.</summary>
		/// <returns>The text that appears between the opening and closing tags of the template.</returns>
		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002401 RID: 9217 RVA: 0x000758F4 File Offset: 0x00073AF4
		// (set) Token: 0x06002402 RID: 9218 RVA: 0x0007580F File Offset: 0x00073A0F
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

		// Token: 0x04001CDD RID: 7389
		internal string _tagInnerText;

		// Token: 0x04001CDE RID: 7390
		private bool _allowMultipleInstances;

		// Token: 0x04001CDF RID: 7391
		private IDesignerHost _designerHost;
	}
}

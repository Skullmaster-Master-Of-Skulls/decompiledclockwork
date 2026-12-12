using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web.WebPages.Resources;
using Microsoft.Internal.Web.Utils;

namespace System.Web.WebPages
{
	/// <summary>Serves as the base class for classes that represent an ASP.NET Razor page.</summary>
	// Token: 0x02000095 RID: 149
	public abstract class WebPageBase : WebPageRenderingBase
	{
		/// <summary>Gets or sets the path of a layout page.</summary>
		/// <returns>The path of the layout page.</returns>
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0000EA10 File Offset: 0x0000CC10
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0000EA18 File Offset: 0x0000CC18
		public override string Layout { get; set; }

		/// <summary>Gets the current <see cref="T:System.IO.TextWriter" /> object for the page.</summary>
		/// <returns>The <see cref="T:System.IO.TextWriter" /> object.</returns>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0000EA21 File Offset: 0x0000CC21
		public TextWriter Output
		{
			get
			{
				return this.OutputStack.Peek();
			}
		}

		/// <summary>Gets the stack of <see cref="T:System.IO.TextWriter" /> objects for the current page context.</summary>
		/// <returns>The <see cref="T:System.IO.TextWriter" /> objects.</returns>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x0000EA2E File Offset: 0x0000CC2E
		public Stack<TextWriter> OutputStack
		{
			get
			{
				return base.PageContext.OutputStack;
			}
		}

		/// <summary>Provides array-like access to page data that is shared between pages, layout pages, and partial pages.</summary>
		/// <returns>A dictionary that contains page data.</returns>
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0000EA3B File Offset: 0x0000CC3B
		[Dynamic(new bool[] { false, false, true })]
		public override IDictionary<object, dynamic> PageData
		{
			[return: Dynamic(new bool[] { false, false, true })]
			get
			{
				return base.PageContext.PageData;
			}
		}

		/// <summary>Provides property-like access to page data that is shared between pages, layout pages, and partial pages.</summary>
		/// <returns>An object that contains page data.</returns>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0000EA48 File Offset: 0x0000CC48
		[Dynamic]
		public override dynamic Page
		{
			[return: Dynamic]
			get
			{
				if (this._dynamicPageData == null)
				{
					this._dynamicPageData = new DynamicPageDataDictionary<object>((PageDataDictionary<object>)this.PageData);
				}
				return this._dynamicPageData;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0000EA70 File Offset: 0x0000CC70
		private Dictionary<string, SectionWriter> PreviousSectionWriters
		{
			get
			{
				Dictionary<string, SectionWriter> dictionary = this.SectionWritersStack.Pop();
				Dictionary<string, SectionWriter> dictionary2 = ((this.SectionWritersStack.Count > 0) ? this.SectionWritersStack.Peek() : null);
				this.SectionWritersStack.Push(dictionary);
				return dictionary2;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0000EAB3 File Offset: 0x0000CCB3
		private Dictionary<string, SectionWriter> SectionWriters
		{
			get
			{
				return this.SectionWritersStack.Peek();
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0000EAC0 File Offset: 0x0000CCC0
		private Stack<Dictionary<string, SectionWriter>> SectionWritersStack
		{
			get
			{
				return base.PageContext.SectionWritersStack;
			}
		}

		/// <summary>When overridden in a derived class, configures the current web page based on the configuration of the parent web page.</summary>
		/// <param name="parentPage">The parent page from which to read configuration information.</param>
		// Token: 0x060004F4 RID: 1268 RVA: 0x0000EACD File Offset: 0x0000CCCD
		protected virtual void ConfigurePage(WebPageBase parentPage)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Web.WebPages.WebPageBase" /> class by using the specified virtual path.</summary>
		/// <returns>The new <see cref="T:System.Web.WebPages.WebPageBase" /> object.</returns>
		/// <param name="virtualPath">The virtual path to use to create the instance.</param>
		// Token: 0x060004F5 RID: 1269 RVA: 0x0000EACF File Offset: 0x0000CCCF
		public static WebPageBase CreateInstanceFromVirtualPath(string virtualPath)
		{
			return WebPageBase.CreateInstanceFromVirtualPath(virtualPath, VirtualPathFactoryManager.Instance);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0000EADC File Offset: 0x0000CCDC
		internal static WebPageBase CreateInstanceFromVirtualPath(string virtualPath, IVirtualPathFactory virtualPathFactory)
		{
			WebPageBase webPageBase2;
			try
			{
				WebPageBase webPageBase = virtualPathFactory.CreateInstance<WebPageBase>(virtualPath);
				webPageBase.VirtualPath = virtualPath;
				webPageBase.VirtualPathFactory = virtualPathFactory;
				webPageBase2 = webPageBase;
			}
			catch (HttpException ex)
			{
				BuildManagerExceptionUtil.ThrowIfUnsupportedExtension(virtualPath, ex);
				throw;
			}
			return webPageBase2;
		}

		/// <summary>Attempts to create a WebPageBase instance from a virtualPath and wraps complex compiler exceptions with simpler messages</summary>
		// Token: 0x060004F7 RID: 1271 RVA: 0x0000EB20 File Offset: 0x0000CD20
		protected virtual WebPageBase CreatePageFromVirtualPath(string virtualPath, HttpContextBase httpContext, Func<string, bool> virtualPathExists, DisplayModeProvider displayModeProvider, IDisplayMode displayMode)
		{
			try
			{
				DisplayInfo displayInfoForVirtualPath = displayModeProvider.GetDisplayInfoForVirtualPath(virtualPath, httpContext, virtualPathExists, displayMode);
				if (displayInfoForVirtualPath != null)
				{
					WebPageBase webPageBase = this.VirtualPathFactory.CreateInstance<WebPageBase>(displayInfoForVirtualPath.FilePath);
					if (webPageBase != null)
					{
						webPageBase.VirtualPath = virtualPath;
						webPageBase.VirtualPathFactory = this.VirtualPathFactory;
						webPageBase.DisplayModeProvider = base.DisplayModeProvider;
						return webPageBase;
					}
				}
			}
			catch (HttpException ex)
			{
				BuildManagerExceptionUtil.ThrowIfUnsupportedExtension(virtualPath, ex);
				BuildManagerExceptionUtil.ThrowIfCodeDomDefinedExtension(virtualPath, ex);
				throw;
			}
			throw new HttpException(string.Format(CultureInfo.CurrentCulture, WebPageResources.WebPage_InvalidPageType, new object[] { virtualPath }));
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0000EBC0 File Offset: 0x0000CDC0
		private WebPageContext CreatePageContextFromParameters(bool isLayoutPage, params object[] data)
		{
			object obj = null;
			if (data != null && data.Length > 0)
			{
				obj = data[0];
			}
			IDictionary<object, object> dictionary = PageDataDictionary<object>.CreatePageDataFromParameters(this.PageData, data);
			return WebPageContext.CreateNestedPageContext<object>(base.PageContext, dictionary, obj, isLayoutPage);
		}

		/// <summary>Called by content pages to create named content sections.</summary>
		/// <param name="name">The name of the section to create.</param>
		/// <param name="action">The type of action to take with the new section.</param>
		// Token: 0x060004F9 RID: 1273 RVA: 0x0000EBF8 File Offset: 0x0000CDF8
		public void DefineSection(string name, SectionWriter action)
		{
			if (this.SectionWriters.ContainsKey(name))
			{
				throw new HttpException(string.Format(CultureInfo.InvariantCulture, WebPageResources.WebPage_SectionAleadyDefined, new object[] { name }));
			}
			this.SectionWriters[name] = action;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0000EC44 File Offset: 0x0000CE44
		internal void EnsurePageCanBeRequestedDirectly(string methodName)
		{
			if (this.PreviousSectionWriters == null)
			{
				throw new HttpException(string.Format(CultureInfo.CurrentCulture, WebPageResources.WebPage_CannotRequestDirectly, new object[] { this.VirtualPath, methodName }));
			}
		}

		/// <summary>Executes the code in a set of dependent web pages by using the specified parameters.</summary>
		/// <param name="pageContext">The context data for the page.</param>
		/// <param name="writer">The writer to use to write the executed HTML.</param>
		// Token: 0x060004FB RID: 1275 RVA: 0x0000EC83 File Offset: 0x0000CE83
		public void ExecutePageHierarchy(WebPageContext pageContext, TextWriter writer)
		{
			this.ExecutePageHierarchy(pageContext, writer, null);
		}

		/// <summary>Executes the code in a set of dependent web pages by using the specified context, writer, and start page.</summary>
		/// <param name="pageContext">The context data for the page.</param>
		/// <param name="writer">The writer to use to write the executed HTML.</param>
		/// <param name="startPage">The page to start execution in the page hierarchy.</param>
		// Token: 0x060004FC RID: 1276 RVA: 0x0000EC90 File Offset: 0x0000CE90
		public void ExecutePageHierarchy(WebPageContext pageContext, TextWriter writer, WebPageRenderingBase startPage)
		{
			this.PushContext(pageContext, writer);
			if (startPage != null)
			{
				if (startPage != this)
				{
					WebPageContext webPageContext = WebPageContext.CreateNestedPageContext<object>(pageContext, null, null, false);
					webPageContext.Page = startPage;
					startPage.PageContext = webPageContext;
				}
				startPage.ExecutePageHierarchy();
			}
			else
			{
				this.ExecutePageHierarchy();
			}
			this.PopContext();
		}

		/// <summary>Executes the code in a set of dependent web pages.</summary>
		// Token: 0x060004FD RID: 1277 RVA: 0x0000ECD8 File Offset: 0x0000CED8
		public override void ExecutePageHierarchy()
		{
			if (WebPageHttpHandler.ShouldGenerateSourceHeader(this.Context))
			{
				try
				{
					string virtualPath = this.VirtualPath;
					if (virtualPath != null)
					{
						string text = this.Context.Request.MapPath(virtualPath);
						if (!text.IsEmpty())
						{
							base.PageContext.SourceFiles.Add(text);
						}
					}
				}
				catch
				{
				}
			}
			TemplateStack.Push(this.Context, this);
			try
			{
				this.Execute();
			}
			finally
			{
				TemplateStack.Pop(this.Context);
			}
		}

		/// <summary>Initializes the current page.</summary>
		// Token: 0x060004FE RID: 1278 RVA: 0x0000ED6C File Offset: 0x0000CF6C
		protected virtual void InitializePage()
		{
		}

		/// <summary>Returns a value that indicates whether the specified section is defined in the page.</summary>
		/// <returns>true if the specified section is defined in the page; otherwise, false.</returns>
		/// <param name="name">The name of the section to search for.</param>
		// Token: 0x060004FF RID: 1279 RVA: 0x0000ED6E File Offset: 0x0000CF6E
		public bool IsSectionDefined(string name)
		{
			this.EnsurePageCanBeRequestedDirectly("IsSectionDefined");
			return this.PreviousSectionWriters.ContainsKey(name);
		}

		/// <summary>Returns and removes the context from the top of the <see cref="P:System.Web.WebPages.WebPageBase.OutputStack" /> instance.</summary>
		// Token: 0x06000500 RID: 1280 RVA: 0x0000ED88 File Offset: 0x0000CF88
		public void PopContext()
		{
			this.OutputStack.Pop();
			if (!string.IsNullOrEmpty(this.Layout))
			{
				string text = this.NormalizeLayoutPagePath(this.Layout);
				this.OutputStack.Push(this._currentWriter);
				this.RenderSurrounding(text, new Action<TextWriter>(this._tempWriter.CopyTo));
				this.OutputStack.Pop();
			}
			else
			{
				this._tempWriter.CopyTo(this._currentWriter);
			}
			this.VerifyRenderedBodyOrSections();
			this.SectionWritersStack.Pop();
		}

		/// <summary>Inserts the specified context at the top of the <see cref="P:System.Web.WebPages.WebPageBase.OutputStack" /> instance.</summary>
		/// <param name="pageContext">The page context to push onto the <see cref="P:System.Web.WebPages.WebPageBase.OutputStack" /> instance.</param>
		/// <param name="writer">The writer for the page context.</param>
		// Token: 0x06000501 RID: 1281 RVA: 0x0000EE18 File Offset: 0x0000D018
		public void PushContext(WebPageContext pageContext, TextWriter writer)
		{
			this._currentWriter = writer;
			base.PageContext = pageContext;
			pageContext.Page = this;
			this.InitializePage();
			this._tempWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.OutputStack.Push(this._tempWriter);
			this.SectionWritersStack.Push(new Dictionary<string, SectionWriter>(StringComparer.OrdinalIgnoreCase));
			if (base.PageContext.BodyAction != null)
			{
				this._body = base.PageContext.BodyAction;
				base.PageContext.BodyAction = null;
			}
		}

		/// <summary>In layout pages, renders the portion of a content page that is not within a named section.</summary>
		/// <returns>The HTML content to render.</returns>
		// Token: 0x06000502 RID: 1282 RVA: 0x0000EEB0 File Offset: 0x0000D0B0
		public HelperResult RenderBody()
		{
			this.EnsurePageCanBeRequestedDirectly("RenderBody");
			if (this._renderedBody)
			{
				throw new HttpException(WebPageResources.WebPage_RenderBodyAlreadyCalled);
			}
			this._renderedBody = true;
			if (this._body != null)
			{
				return new HelperResult(delegate(TextWriter tw)
				{
					this._body(tw);
				});
			}
			throw new HttpException(string.Format(CultureInfo.CurrentCulture, WebPageResources.WebPage_CannotRequestDirectly, new object[] { this.VirtualPath, "RenderBody" }));
		}

		/// <summary>Renders the content of one page within another page.</summary>
		/// <returns>The HTML content to render.</returns>
		/// <param name="path">The path of the page to render.</param>
		/// <param name="data">(Optional) An array of data to pass to the page being rendered. In the rendered page, these parameters can be accessed by using the <see cref="P:System.Web.WebPages.WebPageBase.PageData" /> property.</param>
		// Token: 0x06000503 RID: 1283 RVA: 0x0000EF30 File Offset: 0x0000D130
		public override HelperResult RenderPage(string path, params object[] data)
		{
			return this.RenderPageCore(path, false, data);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0000EFE0 File Offset: 0x0000D1E0
		private HelperResult RenderPageCore(string path, bool isLayoutPage, object[] data)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentException(CommonResources.Argument_Cannot_Be_Null_Or_Empty, "path");
			}
			return new HelperResult(delegate(TextWriter writer)
			{
				path = this.NormalizePath(path);
				WebPageBase webPageBase = this.CreatePageFromVirtualPath(path, this.Context, new Func<string, bool>(this.VirtualPathFactory.Exists), this.DisplayModeProvider, this.DisplayMode);
				WebPageContext webPageContext = this.CreatePageContextFromParameters(isLayoutPage, data);
				webPageBase.ConfigurePage(this);
				webPageBase.ExecutePageHierarchy(webPageContext, writer);
			});
		}

		/// <summary>In layout pages, renders the content of a named section.</summary>
		/// <returns>The HTML content to render.</returns>
		/// <param name="name">The section to render.</param>
		/// <exception cref="T:System.Web.HttpException">The <paramref name="name" /> section was already rendered.-or-The <paramref name="name" /> section was marked as required but was not found.</exception>
		// Token: 0x06000505 RID: 1285 RVA: 0x0000F03D File Offset: 0x0000D23D
		public HelperResult RenderSection(string name)
		{
			return this.RenderSection(name, true);
		}

		/// <summary>In layout pages, renders the content of a named section and specifies whether the section is required.</summary>
		/// <returns>The HTML content to render.</returns>
		/// <param name="name">The section to render.</param>
		/// <param name="required">true to specify that the section is required; otherwise, false.</param>
		// Token: 0x06000506 RID: 1286 RVA: 0x0000F13C File Offset: 0x0000D33C
		public HelperResult RenderSection(string name, bool required)
		{
			this.EnsurePageCanBeRequestedDirectly("RenderSection");
			if (this.PreviousSectionWriters.ContainsKey(name))
			{
				return new HelperResult(delegate(TextWriter tw)
				{
					if (this._renderedSections.Contains(name))
					{
						throw new HttpException(string.Format(CultureInfo.InvariantCulture, WebPageResources.WebPage_SectionAleadyRendered, new object[] { name }));
					}
					SectionWriter sectionWriter = this.PreviousSectionWriters[name];
					Dictionary<string, SectionWriter> dictionary = this.SectionWritersStack.Pop();
					bool flag = false;
					try
					{
						if (this.Output != tw)
						{
							this.OutputStack.Push(tw);
							flag = true;
						}
						sectionWriter();
					}
					finally
					{
						if (flag)
						{
							this.OutputStack.Pop();
						}
					}
					this.SectionWritersStack.Push(dictionary);
					this._renderedSections.Add(name);
				});
			}
			if (required)
			{
				throw new HttpException(string.Format(CultureInfo.InvariantCulture, WebPageResources.WebPage_SectionNotDefined, new object[] { name }));
			}
			return null;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000F1C0 File Offset: 0x0000D3C0
		private void RenderSurrounding(string partialViewName, Action<TextWriter> body)
		{
			Action<TextWriter> bodyAction = base.PageContext.BodyAction;
			base.PageContext.BodyAction = body;
			this.Write(this.RenderPageCore(partialViewName, true, new object[0]));
			base.PageContext.BodyAction = bodyAction;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0000F208 File Offset: 0x0000D408
		private void VerifyRenderedBodyOrSections()
		{
			if (this._body != null)
			{
				if (this.SectionWritersStack.Count > 1 && this.PreviousSectionWriters != null && this.PreviousSectionWriters.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string text in this.PreviousSectionWriters.Keys)
					{
						if (!this._renderedSections.Contains(text))
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append("; ");
							}
							stringBuilder.Append(text);
						}
					}
					if (stringBuilder.Length > 0)
					{
						throw new HttpException(string.Format(CultureInfo.CurrentCulture, WebPageResources.WebPage_SectionsNotRendered, new object[]
						{
							this.VirtualPath,
							stringBuilder.ToString()
						}));
					}
				}
				else if (!this._renderedBody)
				{
					throw new HttpException(string.Format(CultureInfo.CurrentCulture, WebPageResources.WebPage_RenderBodyNotCalled, new object[] { this.VirtualPath }));
				}
			}
		}

		/// <summary>Writes the specified <see cref="T:System.Web.WebPages.HelperResult" /> object as an HTML-encoded string.</summary>
		/// <param name="result">The helper result to encode and write.</param>
		// Token: 0x06000509 RID: 1289 RVA: 0x0000F32C File Offset: 0x0000D52C
		public override void Write(HelperResult result)
		{
			WebPageExecutingBase.WriteTo(this.Output, result);
		}

		/// <summary>Writes the specified object as an HTML-encoded string.</summary>
		/// <param name="value">The object to encode and write.</param>
		// Token: 0x0600050A RID: 1290 RVA: 0x0000F33A File Offset: 0x0000D53A
		public override void Write(object value)
		{
			WebPageExecutingBase.WriteTo(this.Output, value);
		}

		/// <summary>Writes the specified object without HTML-encoding it first.</summary>
		/// <param name="value">The object to write.</param>
		// Token: 0x0600050B RID: 1291 RVA: 0x0000F348 File Offset: 0x0000D548
		public override void WriteLiteral(object value)
		{
			this.Output.Write(value);
		}

		/// <summary>Returns the text writer instance that is used to render the page.</summary>
		/// <returns>The text writer.</returns>
		// Token: 0x0600050C RID: 1292 RVA: 0x0000F356 File Offset: 0x0000D556
		protected internal override TextWriter GetOutputWriter()
		{
			return this.Output;
		}

		// Token: 0x04000147 RID: 327
		private readonly HashSet<string> _renderedSections = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000148 RID: 328
		private bool _renderedBody;

		// Token: 0x04000149 RID: 329
		private Action<TextWriter> _body;

		// Token: 0x0400014A RID: 330
		private StringWriter _tempWriter;

		// Token: 0x0400014B RID: 331
		private TextWriter _currentWriter;

		// Token: 0x0400014C RID: 332
		[Dynamic(new bool[] { false, true })]
		private DynamicPageDataDictionary<dynamic> _dynamicPageData;
	}
}

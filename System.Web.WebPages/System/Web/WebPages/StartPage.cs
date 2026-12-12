using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.Internal.Web.Utils;

namespace System.Web.WebPages
{
	/// <summary>Provides methods and properties that are used to render start pages that use the Razor view engine.</summary>
	// Token: 0x0200006B RID: 107
	public abstract class StartPage : WebPageRenderingBase
	{
		/// <summary>Gets or sets the child page of the current start page.</summary>
		/// <returns>The child page of the current start page.</returns>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000A2E2 File Offset: 0x000084E2
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000A2EA File Offset: 0x000084EA
		public WebPageRenderingBase ChildPage { get; set; }

		/// <summary>Gets or sets the context of the <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page.</summary>
		/// <returns>The context of the <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page.</returns>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000A2F3 File Offset: 0x000084F3
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000A300 File Offset: 0x00008500
		public override HttpContextBase Context
		{
			get
			{
				return this.ChildPage.Context;
			}
			set
			{
				this.ChildPage.Context = value;
			}
		}

		/// <summary>Gets or sets the path of the layout page for the <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page.</summary>
		/// <returns>The path of the layout page for the <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000A30E File Offset: 0x0000850E
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000A31B File Offset: 0x0000851B
		public override string Layout
		{
			get
			{
				return this.ChildPage.Layout;
			}
			set
			{
				if (value == null)
				{
					this.ChildPage.Layout = null;
					return;
				}
				this.ChildPage.Layout = this.NormalizeLayoutPagePath(value);
			}
		}

		/// <summary>Gets array-like access to <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page data that is shared between pages, layout pages, and partial pages.</summary>
		/// <returns>An object that provides array-like access to <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page data.</returns>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000A33F File Offset: 0x0000853F
		[Dynamic(new bool[] { false, false, true })]
		public override IDictionary<object, dynamic> PageData
		{
			[return: Dynamic(new bool[] { false, false, true })]
			get
			{
				return this.ChildPage.PageData;
			}
		}

		/// <summary>Gets property-like access to <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page data that is shared between pages, layout pages, and partial pages.</summary>
		/// <returns>An object that contains <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page data.</returns>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000A34C File Offset: 0x0000854C
		[Dynamic]
		public override dynamic Page
		{
			[return: Dynamic]
			get
			{
				return this.ChildPage.Page;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000A359 File Offset: 0x00008559
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0000A361 File Offset: 0x00008561
		internal bool RunPageCalled { get; set; }

		/// <summary>Calls the methods that are used to execute the developer-written code in the _PageStart start page and in the <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page.</summary>
		// Token: 0x060002BD RID: 701 RVA: 0x0000A36C File Offset: 0x0000856C
		public override void ExecutePageHierarchy()
		{
			TemplateStack.Push(this.Context, this);
			try
			{
				this.Execute();
				if (!this.RunPageCalled)
				{
					this.RunPage();
				}
			}
			finally
			{
				TemplateStack.Pop(this.Context);
			}
		}

		/// <summary>Returns the initialization page for the specified page.</summary>
		/// <returns>The _AppStart page if the _AppStart page exists. If the _AppStart page cannot be found, returns the _PageStart page if a _PageStart page exists. If the _AppStart and _PageStart pages cannot be found, returns <paramref name="page" />.</returns>
		/// <param name="page">The page.</param>
		/// <param name="fileName">The file name of the page.</param>
		/// <param name="supportedExtensions">The collection of file-name extensions that can contain ASP.NET Razor syntax, such as "cshtml" and "vbhtml".</param>
		/// <exception cref="T:System.ArgumentNullException">Either <paramref name="page" /> or <paramref name="fileName" /> are null.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="supportedExtensions" /> is null or empty.</exception>
		// Token: 0x060002BE RID: 702 RVA: 0x0000A3B8 File Offset: 0x000085B8
		public static WebPageRenderingBase GetStartPage(WebPageRenderingBase page, string fileName, IEnumerable<string> supportedExtensions)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			if (string.IsNullOrEmpty(fileName))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, CommonResources.Argument_Cannot_Be_Null_Or_Empty, new object[] { "fileName" }), "fileName");
			}
			if (supportedExtensions == null)
			{
				throw new ArgumentNullException("supportedExtensions");
			}
			return StartPage.GetStartPage(page, page.VirtualPathFactory ?? VirtualPathFactoryManager.Instance, HttpRuntime.AppDomainAppVirtualPath, fileName, supportedExtensions);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000A430 File Offset: 0x00008630
		internal static WebPageRenderingBase GetStartPage(WebPageRenderingBase page, IVirtualPathFactory virtualPathFactory, string appDomainAppVirtualPath, string fileName, IEnumerable<string> supportedExtensions)
		{
			WebPageRenderingBase webPageRenderingBase = page;
			string text = VirtualPathUtility.GetDirectory(page.VirtualPath);
			while (!string.IsNullOrEmpty(text) && text != "/" && PathUtil.IsWithinAppRoot(appDomainAppVirtualPath, text))
			{
				foreach (string text2 in supportedExtensions)
				{
					string text3 = VirtualPathUtility.Combine(text, fileName + "." + text2);
					if (virtualPathFactory.Exists(text3))
					{
						StartPage startPage = virtualPathFactory.CreateInstance<StartPage>(text3);
						startPage.VirtualPath = text3;
						startPage.ChildPage = webPageRenderingBase;
						startPage.VirtualPathFactory = virtualPathFactory;
						webPageRenderingBase = startPage;
						break;
					}
				}
				text = webPageRenderingBase.GetDirectory(text);
			}
			return webPageRenderingBase;
		}

		/// <summary>Renders the <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page.</summary>
		/// <returns>The HTML markup that represents the web page.</returns>
		/// <param name="path">The path of the page to render.</param>
		/// <param name="data">Additional data that is used to render the page.</param>
		// Token: 0x060002C0 RID: 704 RVA: 0x0000A4F4 File Offset: 0x000086F4
		public override HelperResult RenderPage(string path, params object[] data)
		{
			return this.ChildPage.RenderPage(this.NormalizePath(path), data);
		}

		/// <summary>Executes the developer-written code in the <see cref="P:System.Web.WebPages.StartPage.ChildPage" /> page.</summary>
		// Token: 0x060002C1 RID: 705 RVA: 0x0000A509 File Offset: 0x00008709
		public void RunPage()
		{
			this.RunPageCalled = true;
			this.ChildPage.ExecutePageHierarchy();
		}

		/// <summary>Writes the string representation of the specified <see cref="T:System.Web.WebPages.HelperResult" /> object as an HTML-encoded string.</summary>
		/// <param name="result">The helper result to encode and write.</param>
		// Token: 0x060002C2 RID: 706 RVA: 0x0000A51D File Offset: 0x0000871D
		public override void Write(HelperResult result)
		{
			this.ChildPage.Write(result);
		}

		/// <summary>Writes the string representation of the specified object without HTML encoding.</summary>
		/// <param name="value">The object to write.</param>
		// Token: 0x060002C3 RID: 707 RVA: 0x0000A52B File Offset: 0x0000872B
		public override void WriteLiteral(object value)
		{
			this.ChildPage.WriteLiteral(value);
		}

		/// <summary>Writes the string representation of the specified object as an HTML-encoded string.</summary>
		/// <param name="value">The object to encode and write.</param>
		// Token: 0x060002C4 RID: 708 RVA: 0x0000A539 File Offset: 0x00008739
		public override void Write(object value)
		{
			this.ChildPage.Write(value);
		}

		/// <summary>Returns the text writer instance that is used to render the page.</summary>
		/// <returns>The text writer.</returns>
		// Token: 0x060002C5 RID: 709 RVA: 0x0000A547 File Offset: 0x00008747
		protected internal override TextWriter GetOutputWriter()
		{
			return this.ChildPage.GetOutputWriter();
		}
	}
}

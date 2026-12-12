using System;
using System.Security.Permissions;
using System.Web.Compilation;

namespace System.Web.UI
{
	/// <summary>Creates instances of classes that inherit from the <see cref="T:System.Web.UI.Page" /> class and implement the <see cref="T:System.Web.IHttpHandler" /> interface. Instances are created dynamically to handle requests for ASP.NET files. The <see cref="T:System.Web.UI.PageHandlerFactory" /> class is the default handler factory implementation for ASP.NET pages.</summary>
	// Token: 0x020002D7 RID: 727
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class PageHandlerFactory : IHttpHandlerFactory2, IHttpHandlerFactory
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PageHandlerFactory" /> class.</summary>
		// Token: 0x060021D8 RID: 8664 RVA: 0x0006E7BF File Offset: 0x0006C9BF
		protected internal PageHandlerFactory()
		{
			this._isInheritedInstance = base.GetType() != typeof(PageHandlerFactory);
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.IHttpHandler" /> interface to process the requested resource.</summary>
		/// <param name="context">An instance of the <see cref="T:System.Web.HttpContext" /> class that provides references to intrinsic server objects (for example, Request, Response, Session, and Server) used to service HTTP requests. </param>
		/// <param name="requestType">The HTTP data transfer method (GET or POST) that the client uses.</param>
		/// <param name="virtualPath">The virtual path to the requested resource.</param>
		/// <param name="path">The <see cref="P:System.Web.HttpRequest.PhysicalApplicationPath" /> property to the requested resource.</param>
		/// <returns>A new <see cref="T:System.Web.IHttpHandler" /> that processes the request; otherwise, <see langword="null" />.</returns>
		// Token: 0x060021D9 RID: 8665 RVA: 0x0006E7E2 File Offset: 0x0006C9E2
		public virtual IHttpHandler GetHandler(HttpContext context, string requestType, string virtualPath, string path)
		{
			return this.GetHandlerHelper(context, requestType, VirtualPath.CreateNonRelative(virtualPath), path);
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x0006E7F4 File Offset: 0x0006C9F4
		IHttpHandler IHttpHandlerFactory2.GetHandler(HttpContext context, string requestType, VirtualPath virtualPath, string physicalPath)
		{
			if (this._isInheritedInstance)
			{
				return this.GetHandler(context, requestType, virtualPath.VirtualPathString, physicalPath);
			}
			return this.GetHandlerHelper(context, requestType, virtualPath, physicalPath);
		}

		/// <summary>Enables a factory to reuse an existing instance of a handler.</summary>
		/// <param name="handler">The <see cref="T:System.Web.IHttpHandler" /> to reuse.</param>
		// Token: 0x060021DB RID: 8667 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ReleaseHandler(IHttpHandler handler)
		{
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x0006E81C File Offset: 0x0006CA1C
		private IHttpHandler GetHandlerHelper(HttpContext context, string requestType, VirtualPath virtualPath, string physicalPath)
		{
			Page page = BuildManager.CreateInstanceFromVirtualPath(virtualPath, typeof(Page), context, true) as Page;
			if (page == null)
			{
				return null;
			}
			page.TemplateControlVirtualPath = virtualPath;
			return page;
		}

		// Token: 0x04001BF8 RID: 7160
		private bool _isInheritedInstance;
	}
}

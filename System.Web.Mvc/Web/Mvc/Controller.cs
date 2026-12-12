using System;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Text;
using System.Web.Mvc.Async;
using System.Web.Mvc.Filters;
using System.Web.Mvc.Properties;
using System.Web.Mvc.Routing;
using System.Web.Profile;
using System.Web.Routing;
using System.Web.WebPages;

namespace System.Web.Mvc
{
	/// <summary>Provides methods that respond to HTTP requests that are made to an ASP.NET MVC Web site.</summary>
	// Token: 0x02000103 RID: 259
	public abstract class Controller : ControllerBase, IActionFilter, IAuthenticationFilter, IAuthorizationFilter, IDisposable, IExceptionFilter, IResultFilter, IAsyncController, IController, IAsyncManagerContainer
	{
		/// <summary>Represents a replaceable dependency resolver providing services. By default, it uses the <see cref="P:System.Web.Mvc.DependencyResolver.CurrentCache" />.</summary>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00012559 File Offset: 0x00010759
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x0001256A File Offset: 0x0001076A
		public IDependencyResolver Resolver
		{
			get
			{
				return this._resolver ?? DependencyResolver.CurrentCache;
			}
			set
			{
				this._resolver = value;
			}
		}

		/// <summary>Provides asynchronous operations.</summary>
		/// <returns>Returns <see cref="T:System.Web.Mvc.Async.AsyncManager" />.</returns>
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00012573 File Offset: 0x00010773
		public AsyncManager AsyncManager
		{
			get
			{
				return this._asyncManager;
			}
		}

		/// <summary>Gets whether to disable the asynchronous support for the controller.</summary>
		/// <returns>true to disable the asynchronous support for the controller; otherwise, false.</returns>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x0001257B File Offset: 0x0001077B
		protected virtual bool DisableAsyncSupport
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets the action invoker for the controller.</summary>
		/// <returns>The action invoker.</returns>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0001257E File Offset: 0x0001077E
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x0001259A File Offset: 0x0001079A
		public IActionInvoker ActionInvoker
		{
			get
			{
				if (this._actionInvoker == null)
				{
					this._actionInvoker = this.CreateActionInvoker();
				}
				return this._actionInvoker;
			}
			set
			{
				this._actionInvoker = value;
			}
		}

		/// <summary>Gets or sets the binder.</summary>
		/// <returns>The binder.</returns>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x000125A3 File Offset: 0x000107A3
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x000125BE File Offset: 0x000107BE
		protected internal ModelBinderDictionary Binders
		{
			get
			{
				if (this._binders == null)
				{
					this._binders = ModelBinders.Binders;
				}
				return this._binders;
			}
			set
			{
				this._binders = value;
			}
		}

		/// <summary>Gets HTTP-specific information about an individual HTTP request.</summary>
		/// <returns>The HTTP context.</returns>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x000125C7 File Offset: 0x000107C7
		public HttpContextBase HttpContext
		{
			get
			{
				if (base.ControllerContext != null)
				{
					return base.ControllerContext.HttpContext;
				}
				return null;
			}
		}

		/// <summary>Gets the model state dictionary object that contains the state of the model and of model-binding validation.</summary>
		/// <returns>The model state dictionary.</returns>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000125DE File Offset: 0x000107DE
		public ModelStateDictionary ModelState
		{
			get
			{
				return base.ViewData.ModelState;
			}
		}

		/// <summary>Gets the HTTP context profile.</summary>
		/// <returns>The HTTP context profile.</returns>
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x000125EB File Offset: 0x000107EB
		public ProfileBase Profile
		{
			get
			{
				if (this.HttpContext != null)
				{
					return this.HttpContext.Profile;
				}
				return null;
			}
		}

		/// <summary>Gets the HttpRequestBase object for the current HTTP request.</summary>
		/// <returns>The request object.</returns>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00012602 File Offset: 0x00010802
		public HttpRequestBase Request
		{
			get
			{
				if (this.HttpContext != null)
				{
					return this.HttpContext.Request;
				}
				return null;
			}
		}

		/// <summary>Gets the HttpResponseBase object for the current HTTP response.</summary>
		/// <returns>The HttpResponseBase object for the current HTTP response.</returns>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00012619 File Offset: 0x00010819
		public HttpResponseBase Response
		{
			get
			{
				if (this.HttpContext != null)
				{
					return this.HttpContext.Response;
				}
				return null;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00012630 File Offset: 0x00010830
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x0001264B File Offset: 0x0001084B
		internal RouteCollection RouteCollection
		{
			get
			{
				if (this._routeCollection == null)
				{
					this._routeCollection = RouteTable.Routes;
				}
				return this._routeCollection;
			}
			set
			{
				this._routeCollection = value;
			}
		}

		/// <summary>Gets the route data for the current request.</summary>
		/// <returns>The route data.</returns>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00012654 File Offset: 0x00010854
		public RouteData RouteData
		{
			get
			{
				if (base.ControllerContext != null)
				{
					return base.ControllerContext.RouteData;
				}
				return null;
			}
		}

		/// <summary>Gets the HttpServerUtilityBase object that provides methods that are used during Web request processing.</summary>
		/// <returns>The HTTP server object.</returns>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0001266B File Offset: 0x0001086B
		public HttpServerUtilityBase Server
		{
			get
			{
				if (this.HttpContext != null)
				{
					return this.HttpContext.Server;
				}
				return null;
			}
		}

		/// <summary>Gets the HttpSessionStateBase object for the current HTTP request.</summary>
		/// <returns>The HTTP session-state object for the current HTTP request.</returns>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00012682 File Offset: 0x00010882
		public HttpSessionStateBase Session
		{
			get
			{
				if (this.HttpContext != null)
				{
					return this.HttpContext.Session;
				}
				return null;
			}
		}

		/// <summary>Gets the temporary-data provider object that is used to store data for the next request.</summary>
		/// <returns>The temporary-data provider.</returns>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00012699 File Offset: 0x00010899
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x000126B5 File Offset: 0x000108B5
		public ITempDataProvider TempDataProvider
		{
			get
			{
				if (this._tempDataProvider == null)
				{
					this._tempDataProvider = this.CreateTempDataProvider();
				}
				return this._tempDataProvider;
			}
			set
			{
				this._tempDataProvider = value;
			}
		}

		/// <summary>Gets the URL helper object that is used to generate URLs by using routing.</summary>
		/// <returns>The URL helper object.</returns>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x000126BE File Offset: 0x000108BE
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x000126C6 File Offset: 0x000108C6
		public UrlHelper Url { get; set; }

		/// <summary>Gets the user security information for the current HTTP request.</summary>
		/// <returns>The user security information for the current HTTP request.</returns>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x000126CF File Offset: 0x000108CF
		public IPrincipal User
		{
			get
			{
				if (this.HttpContext != null)
				{
					return this.HttpContext.User;
				}
				return null;
			}
		}

		/// <summary>Gets the view engine collection.</summary>
		/// <returns>The view engine collection.</returns>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x000126E6 File Offset: 0x000108E6
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x000126F7 File Offset: 0x000108F7
		public ViewEngineCollection ViewEngineCollection
		{
			get
			{
				return this._viewEngineCollection ?? ViewEngines.Engines;
			}
			set
			{
				this._viewEngineCollection = value;
			}
		}

		/// <summary>Creates a content result object by using a string.</summary>
		/// <returns>The content result instance.</returns>
		/// <param name="content">The content to write to the response.</param>
		// Token: 0x060006AA RID: 1706 RVA: 0x00012700 File Offset: 0x00010900
		protected internal ContentResult Content(string content)
		{
			return this.Content(content, null);
		}

		/// <summary>Creates a content result object by using a string and the content type.</summary>
		/// <returns>The content result instance.</returns>
		/// <param name="content">The content to write to the response.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		// Token: 0x060006AB RID: 1707 RVA: 0x0001270A File Offset: 0x0001090A
		protected internal ContentResult Content(string content, string contentType)
		{
			return this.Content(content, contentType, null);
		}

		/// <summary>Creates a content result object by using a string, the content type, and content encoding.</summary>
		/// <returns>The content result instance.</returns>
		/// <param name="content">The content to write to the response.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		/// <param name="contentEncoding">The content encoding.</param>
		// Token: 0x060006AC RID: 1708 RVA: 0x00012718 File Offset: 0x00010918
		protected internal virtual ContentResult Content(string content, string contentType, Encoding contentEncoding)
		{
			return new ContentResult
			{
				Content = content,
				ContentType = contentType,
				ContentEncoding = contentEncoding
			};
		}

		/// <summary>Creates an action invoker.</summary>
		/// <returns>An action invoker.</returns>
		// Token: 0x060006AD RID: 1709 RVA: 0x00012744 File Offset: 0x00010944
		protected virtual IActionInvoker CreateActionInvoker()
		{
			IAsyncActionInvokerFactory service = this.Resolver.GetService<IAsyncActionInvokerFactory>();
			if (service != null)
			{
				return service.CreateInstance();
			}
			IActionInvokerFactory service2 = this.Resolver.GetService<IActionInvokerFactory>();
			if (service2 != null)
			{
				return service2.CreateInstance();
			}
			IAsyncActionInvoker asyncActionInvoker;
			if ((asyncActionInvoker = this.Resolver.GetService<IAsyncActionInvoker>()) == null)
			{
				asyncActionInvoker = this.Resolver.GetService<IActionInvoker>() ?? new AsyncControllerActionInvoker();
			}
			return asyncActionInvoker;
		}

		/// <summary>Creates a temporary data provider.</summary>
		/// <returns>A temporary data provider.</returns>
		// Token: 0x060006AE RID: 1710 RVA: 0x000127A0 File Offset: 0x000109A0
		protected virtual ITempDataProvider CreateTempDataProvider()
		{
			ITempDataProviderFactory service = this.Resolver.GetService<ITempDataProviderFactory>();
			if (service != null)
			{
				return service.CreateInstance();
			}
			return this.Resolver.GetService<ITempDataProvider>() ?? new SessionStateTempDataProvider();
		}

		/// <summary>Releases all resources that are used by the current instance of the <see cref="T:System.Web.Mvc.Controller" /> class.</summary>
		// Token: 0x060006AF RID: 1711 RVA: 0x000127D7 File Offset: 0x000109D7
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>Releases unmanaged resources and optionally releases managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x060006B0 RID: 1712 RVA: 0x000127E6 File Offset: 0x000109E6
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Invokes the action in the current controller context.</summary>
		// Token: 0x060006B1 RID: 1713 RVA: 0x000127E8 File Offset: 0x000109E8
		protected override void ExecuteCore()
		{
			this.PossiblyLoadTempData();
			try
			{
				string actionName = Controller.GetActionName(this.RouteData);
				if (!this.ActionInvoker.InvokeAction(base.ControllerContext, actionName))
				{
					this.HandleUnknownAction(actionName);
				}
			}
			finally
			{
				this.PossiblySaveTempData();
			}
		}

		/// <summary>Creates a FileContentResult object by using the file contents and file type.</summary>
		/// <returns>The file-content result object.</returns>
		/// <param name="fileContents">The binary content to send to the response.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		// Token: 0x060006B2 RID: 1714 RVA: 0x0001283C File Offset: 0x00010A3C
		protected internal FileContentResult File(byte[] fileContents, string contentType)
		{
			return this.File(fileContents, contentType, null);
		}

		/// <summary>Creates a FileContentResult object by using the file contents, content type, and the destination file name.</summary>
		/// <returns>The file-content result object.</returns>
		/// <param name="fileContents">The binary content to send to the response.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		/// <param name="fileDownloadName">The file name to use in the file-download dialog box that is displayed in the browser.</param>
		// Token: 0x060006B3 RID: 1715 RVA: 0x00012848 File Offset: 0x00010A48
		protected internal virtual FileContentResult File(byte[] fileContents, string contentType, string fileDownloadName)
		{
			return new FileContentResult(fileContents, contentType)
			{
				FileDownloadName = fileDownloadName
			};
		}

		/// <summary>Creates a FileStreamResult object by using the Stream object and content type.</summary>
		/// <returns>The file-content result object.</returns>
		/// <param name="fileStream">The stream to send to the response.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		// Token: 0x060006B4 RID: 1716 RVA: 0x00012865 File Offset: 0x00010A65
		protected internal FileStreamResult File(Stream fileStream, string contentType)
		{
			return this.File(fileStream, contentType, null);
		}

		/// <summary>Creates a FileStreamResult object using the Stream object, the content type, and the target file name.</summary>
		/// <returns>The file-stream result object.</returns>
		/// <param name="fileStream">The stream to send to the response.</param>
		/// <param name="contentType">The content type (MIME type)</param>
		/// <param name="fileDownloadName">The file name to use in the file-download dialog box that is displayed in the browser.</param>
		// Token: 0x060006B5 RID: 1717 RVA: 0x00012870 File Offset: 0x00010A70
		protected internal virtual FileStreamResult File(Stream fileStream, string contentType, string fileDownloadName)
		{
			return new FileStreamResult(fileStream, contentType)
			{
				FileDownloadName = fileDownloadName
			};
		}

		/// <summary>Creates a FilePathResult object by using the file name and the content type.</summary>
		/// <returns>The file-stream result object.</returns>
		/// <param name="fileName">The path of the file to send to the response.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		// Token: 0x060006B6 RID: 1718 RVA: 0x0001288D File Offset: 0x00010A8D
		protected internal FilePathResult File(string fileName, string contentType)
		{
			return this.File(fileName, contentType, null);
		}

		/// <summary>Creates a FilePathResult object by using the file name, the content type, and the file download name.</summary>
		/// <returns>The file-stream result object.</returns>
		/// <param name="fileName">The path of the file to send to the response.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		/// <param name="fileDownloadName">The file name to use in the file-download dialog box that is displayed in the browser.</param>
		// Token: 0x060006B7 RID: 1719 RVA: 0x00012898 File Offset: 0x00010A98
		protected internal virtual FilePathResult File(string fileName, string contentType, string fileDownloadName)
		{
			return new FilePathResult(fileName, contentType)
			{
				FileDownloadName = fileDownloadName
			};
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x000128B5 File Offset: 0x00010AB5
		private static string GetActionName(RouteData routeData)
		{
			if (routeData.HasDirectRouteMatch())
			{
				return null;
			}
			return routeData.GetRequiredString("action");
		}

		/// <summary>Called when a request matches this controller, but no method with the specified action name is found in the controller.</summary>
		/// <param name="actionName">The name of the attempted action.</param>
		// Token: 0x060006B9 RID: 1721 RVA: 0x000128CC File Offset: 0x00010ACC
		protected virtual void HandleUnknownAction(string actionName)
		{
			if (string.IsNullOrEmpty(actionName))
			{
				throw new HttpException(404, string.Format(CultureInfo.CurrentCulture, MvcResources.Controller_UnknownAction_NoActionName, new object[] { base.GetType().FullName }));
			}
			throw new HttpException(404, string.Format(CultureInfo.CurrentCulture, MvcResources.Controller_UnknownAction, new object[]
			{
				actionName,
				base.GetType().FullName
			}));
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.HttpNotFoundResult" /> class.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.HttpNotFoundResult" /> class.</returns>
		// Token: 0x060006BA RID: 1722 RVA: 0x00012944 File Offset: 0x00010B44
		protected internal HttpNotFoundResult HttpNotFound()
		{
			return this.HttpNotFound(null);
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.HttpNotFoundResult" /> class.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.HttpNotFoundResult" /> class.</returns>
		/// <param name="statusDescription">The status description.</param>
		// Token: 0x060006BB RID: 1723 RVA: 0x0001294D File Offset: 0x00010B4D
		protected internal virtual HttpNotFoundResult HttpNotFound(string statusDescription)
		{
			return new HttpNotFoundResult(statusDescription);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.JavaScriptResult" /> object.</summary>
		/// <returns>The <see cref="T:System.Web.Mvc.JavaScriptResult" /> object that writes the script to the response.</returns>
		/// <param name="script">The JavaScript code to run on the client</param>
		// Token: 0x060006BC RID: 1724 RVA: 0x00012958 File Offset: 0x00010B58
		protected internal virtual JavaScriptResult JavaScript(string script)
		{
			return new JavaScriptResult
			{
				Script = script
			};
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.JsonResult" /> object that serializes the specified object to JavaScript Object Notation (JSON).</summary>
		/// <returns>The JSON result object that serializes the specified object to JSON format. The result object that is prepared by this method is written to the response by the ASP.NET MVC framework when the object is executed.</returns>
		/// <param name="data">The JavaScript object graph to serialize.</param>
		// Token: 0x060006BD RID: 1725 RVA: 0x00012973 File Offset: 0x00010B73
		protected internal JsonResult Json(object data)
		{
			return this.Json(data, null, null, JsonRequestBehavior.DenyGet);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.JsonResult" /> object that serializes the specified object to JavaScript Object Notation (JSON) format.</summary>
		/// <returns>The JSON result object that serializes the specified object to JSON format.</returns>
		/// <param name="data">The JavaScript object graph to serialize.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		// Token: 0x060006BE RID: 1726 RVA: 0x0001297F File Offset: 0x00010B7F
		protected internal JsonResult Json(object data, string contentType)
		{
			return this.Json(data, contentType, null, JsonRequestBehavior.DenyGet);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.JsonResult" /> object that serializes the specified object to JavaScript Object Notation (JSON) format.</summary>
		/// <returns>The JSON result object that serializes the specified object to JSON format.</returns>
		/// <param name="data">The JavaScript object graph to serialize.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		/// <param name="contentEncoding">The content encoding.</param>
		// Token: 0x060006BF RID: 1727 RVA: 0x0001298B File Offset: 0x00010B8B
		protected internal virtual JsonResult Json(object data, string contentType, Encoding contentEncoding)
		{
			return this.Json(data, contentType, contentEncoding, JsonRequestBehavior.DenyGet);
		}

		/// <summary>Creates a JsonResult object that serializes the specified object to JavaScript Object Notation (JSON) format using the specified JSON request behavior.</summary>
		/// <returns>The result object that serializes the specified object to JSON format.</returns>
		/// <param name="data">The JavaScript object graph to serialize.</param>
		/// <param name="behavior">The JSON request behavior.</param>
		// Token: 0x060006C0 RID: 1728 RVA: 0x00012997 File Offset: 0x00010B97
		protected internal JsonResult Json(object data, JsonRequestBehavior behavior)
		{
			return this.Json(data, null, null, behavior);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.JsonResult" /> object that serializes the specified object to JavaScript Object Notation (JSON) format using the specified content type and JSON request behavior.</summary>
		/// <returns>The result object that serializes the specified object to JSON format.</returns>
		/// <param name="data">The JavaScript object graph to serialize.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		/// <param name="behavior">The JSON request behavior</param>
		// Token: 0x060006C1 RID: 1729 RVA: 0x000129A3 File Offset: 0x00010BA3
		protected internal JsonResult Json(object data, string contentType, JsonRequestBehavior behavior)
		{
			return this.Json(data, contentType, null, behavior);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.JsonResult" /> object that serializes the specified object to JavaScript Object Notation (JSON) format using the content type, content encoding, and the JSON request behavior.</summary>
		/// <returns>The result object that serializes the specified object to JSON format.</returns>
		/// <param name="data">The JavaScript object graph to serialize.</param>
		/// <param name="contentType">The content type (MIME type).</param>
		/// <param name="contentEncoding">The content encoding.</param>
		/// <param name="behavior">The JSON request behavior</param>
		// Token: 0x060006C2 RID: 1730 RVA: 0x000129B0 File Offset: 0x00010BB0
		protected internal virtual JsonResult Json(object data, string contentType, Encoding contentEncoding, JsonRequestBehavior behavior)
		{
			return new JsonResult
			{
				Data = data,
				ContentType = contentType,
				ContentEncoding = contentEncoding,
				JsonRequestBehavior = behavior
			};
		}

		/// <summary>Initializes data that might not be available when the constructor is called.</summary>
		/// <param name="requestContext">The HTTP context and route data.</param>
		// Token: 0x060006C3 RID: 1731 RVA: 0x000129E1 File Offset: 0x00010BE1
		protected override void Initialize(RequestContext requestContext)
		{
			base.Initialize(requestContext);
			this.Url = new UrlHelper(requestContext);
		}

		/// <summary>Called before the action method is invoked.</summary>
		/// <param name="filterContext">Information about the current request and action.</param>
		// Token: 0x060006C4 RID: 1732 RVA: 0x000129F6 File Offset: 0x00010BF6
		protected virtual void OnActionExecuting(ActionExecutingContext filterContext)
		{
		}

		/// <summary>Called after the action method is invoked.</summary>
		/// <param name="filterContext">Information about the current request and action.</param>
		// Token: 0x060006C5 RID: 1733 RVA: 0x000129F8 File Offset: 0x00010BF8
		protected virtual void OnActionExecuted(ActionExecutedContext filterContext)
		{
		}

		/// <summary>Called when authorization occurs.</summary>
		/// <param name="filterContext">Information about the current request and action.</param>
		// Token: 0x060006C6 RID: 1734 RVA: 0x000129FA File Offset: 0x00010BFA
		protected virtual void OnAuthentication(AuthenticationContext filterContext)
		{
		}

		/// <summary>Called when authorization challenge occurs.</summary>
		/// <param name="filterContext">Information about the current request and action.</param>
		// Token: 0x060006C7 RID: 1735 RVA: 0x000129FC File Offset: 0x00010BFC
		protected virtual void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
		{
		}

		/// <summary>Called when authorization occurs.</summary>
		/// <param name="filterContext">Information about the current request and action.</param>
		// Token: 0x060006C8 RID: 1736 RVA: 0x000129FE File Offset: 0x00010BFE
		protected virtual void OnAuthorization(AuthorizationContext filterContext)
		{
		}

		/// <summary>Called when an unhandled exception occurs in the action.</summary>
		/// <param name="filterContext">Information about the current request and action.</param>
		// Token: 0x060006C9 RID: 1737 RVA: 0x00012A00 File Offset: 0x00010C00
		protected virtual void OnException(ExceptionContext filterContext)
		{
		}

		/// <summary>Called after the action result that is returned by an action method is executed.</summary>
		/// <param name="filterContext">Information about the current request and action result.</param>
		// Token: 0x060006CA RID: 1738 RVA: 0x00012A02 File Offset: 0x00010C02
		protected virtual void OnResultExecuted(ResultExecutedContext filterContext)
		{
		}

		/// <summary>Called before the action result that is returned by an action method is executed.</summary>
		/// <param name="filterContext">Information about the current request and action result.</param>
		// Token: 0x060006CB RID: 1739 RVA: 0x00012A04 File Offset: 0x00010C04
		protected virtual void OnResultExecuting(ResultExecutingContext filterContext)
		{
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.PartialViewResult" /> object that renders a partial view.</summary>
		/// <returns>A partial-view result object.</returns>
		// Token: 0x060006CC RID: 1740 RVA: 0x00012A06 File Offset: 0x00010C06
		protected internal PartialViewResult PartialView()
		{
			return this.PartialView(null, null);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.PartialViewResult" /> object that renders a partial view, by using the specified model.</summary>
		/// <returns>A partial-view result object.</returns>
		/// <param name="model">The model that is rendered by the partial view</param>
		// Token: 0x060006CD RID: 1741 RVA: 0x00012A10 File Offset: 0x00010C10
		protected internal PartialViewResult PartialView(object model)
		{
			return this.PartialView(null, model);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.PartialViewResult" /> object that renders a partial view, by using the specified view name.</summary>
		/// <returns>A partial-view result object.</returns>
		/// <param name="viewName">The name of the view that is rendered to the response.</param>
		// Token: 0x060006CE RID: 1742 RVA: 0x00012A1A File Offset: 0x00010C1A
		protected internal PartialViewResult PartialView(string viewName)
		{
			return this.PartialView(viewName, null);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.PartialViewResult" /> object that renders a partial view, by using the specified view name and model.</summary>
		/// <returns>A partial-view result object.</returns>
		/// <param name="viewName">The name of the view that is rendered to the response.</param>
		/// <param name="model">The model that is rendered by the partial view</param>
		// Token: 0x060006CF RID: 1743 RVA: 0x00012A24 File Offset: 0x00010C24
		protected internal virtual PartialViewResult PartialView(string viewName, object model)
		{
			if (model != null)
			{
				base.ViewData.Model = model;
			}
			return new PartialViewResult
			{
				ViewName = viewName,
				ViewData = base.ViewData,
				TempData = base.TempData,
				ViewEngineCollection = this.ViewEngineCollection
			};
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00012A72 File Offset: 0x00010C72
		internal void PossiblyLoadTempData()
		{
			if (!base.ControllerContext.IsChildAction)
			{
				base.TempData.Load(base.ControllerContext, this.TempDataProvider);
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00012A98 File Offset: 0x00010C98
		internal void PossiblySaveTempData()
		{
			if (!base.ControllerContext.IsChildAction)
			{
				base.TempData.Save(base.ControllerContext, this.TempDataProvider);
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.RedirectResult" /> object that redirects to the specified URL.</summary>
		/// <returns>The redirect result object.</returns>
		/// <param name="url">The URL to redirect to.</param>
		// Token: 0x060006D2 RID: 1746 RVA: 0x00012ABE File Offset: 0x00010CBE
		protected internal virtual RedirectResult Redirect(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "url");
			}
			return new RedirectResult(url);
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true.</returns>
		/// <param name="url">The URL to redirect to.</param>
		// Token: 0x060006D3 RID: 1747 RVA: 0x00012ADE File Offset: 0x00010CDE
		protected internal virtual RedirectResult RedirectPermanent(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "url");
			}
			return new RedirectResult(url, true);
		}

		/// <summary>Redirects to the specified action using the action name.</summary>
		/// <returns>The redirect result object.</returns>
		/// <param name="actionName">The name of the action.</param>
		// Token: 0x060006D4 RID: 1748 RVA: 0x00012AFF File Offset: 0x00010CFF
		protected internal RedirectToRouteResult RedirectToAction(string actionName)
		{
			return this.RedirectToAction(actionName, null);
		}

		/// <summary>Redirects to the specified action using the action name and route values.</summary>
		/// <returns>The redirect result object.</returns>
		/// <param name="actionName">The name of the action.</param>
		/// <param name="routeValues">The parameters for a route.</param>
		// Token: 0x060006D5 RID: 1749 RVA: 0x00012B09 File Offset: 0x00010D09
		protected internal RedirectToRouteResult RedirectToAction(string actionName, object routeValues)
		{
			return this.RedirectToAction(actionName, TypeHelper.ObjectToDictionary(routeValues));
		}

		/// <summary>Redirects to the specified action using the action name and route dictionary.</summary>
		/// <returns>The redirect result object.</returns>
		/// <param name="actionName">The name of the action.</param>
		/// <param name="routeValues">The parameters for a route.</param>
		// Token: 0x060006D6 RID: 1750 RVA: 0x00012B18 File Offset: 0x00010D18
		protected internal RedirectToRouteResult RedirectToAction(string actionName, RouteValueDictionary routeValues)
		{
			return this.RedirectToAction(actionName, null, routeValues);
		}

		/// <summary>Redirects to the specified action using the action name and controller name.</summary>
		/// <returns>The redirect result object.</returns>
		/// <param name="actionName">The name of the action.</param>
		/// <param name="controllerName">The name of the controller.</param>
		// Token: 0x060006D7 RID: 1751 RVA: 0x00012B23 File Offset: 0x00010D23
		protected internal RedirectToRouteResult RedirectToAction(string actionName, string controllerName)
		{
			return this.RedirectToAction(actionName, controllerName, null);
		}

		/// <summary>Redirects to the specified action using the action name, controller name, and route dictionary.</summary>
		/// <returns>The redirect result object.</returns>
		/// <param name="actionName">The name of the action.</param>
		/// <param name="controllerName">The name of the controller.</param>
		/// <param name="routeValues">The parameters for a route.</param>
		// Token: 0x060006D8 RID: 1752 RVA: 0x00012B2E File Offset: 0x00010D2E
		protected internal RedirectToRouteResult RedirectToAction(string actionName, string controllerName, object routeValues)
		{
			return this.RedirectToAction(actionName, controllerName, TypeHelper.ObjectToDictionary(routeValues));
		}

		/// <summary>Redirects to the specified action using the action name, controller name, and route values.</summary>
		/// <returns>The redirect result object.</returns>
		/// <param name="actionName">The name of the action.</param>
		/// <param name="controllerName">The name of the controller.</param>
		/// <param name="routeValues">The parameters for a route.</param>
		// Token: 0x060006D9 RID: 1753 RVA: 0x00012B40 File Offset: 0x00010D40
		protected internal virtual RedirectToRouteResult RedirectToAction(string actionName, string controllerName, RouteValueDictionary routeValues)
		{
			RouteValueDictionary routeValueDictionary;
			if (this.RouteData == null)
			{
				routeValueDictionary = RouteValuesHelpers.MergeRouteValues(actionName, controllerName, null, routeValues, true);
			}
			else
			{
				routeValueDictionary = RouteValuesHelpers.MergeRouteValues(actionName, controllerName, this.RouteData.Values, routeValues, true);
			}
			return new RedirectToRouteResult(routeValueDictionary);
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, controller name, and route values.</returns>
		/// <param name="actionName">The action name.</param>
		// Token: 0x060006DA RID: 1754 RVA: 0x00012B7D File Offset: 0x00010D7D
		protected internal RedirectToRouteResult RedirectToActionPermanent(string actionName)
		{
			return this.RedirectToActionPermanent(actionName, null);
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, and route values.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, and route values.</returns>
		/// <param name="actionName">The action name.</param>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x060006DB RID: 1755 RVA: 0x00012B87 File Offset: 0x00010D87
		protected internal RedirectToRouteResult RedirectToActionPermanent(string actionName, object routeValues)
		{
			return this.RedirectToActionPermanent(actionName, TypeHelper.ObjectToDictionary(routeValues));
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, and route values.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, and route values.</returns>
		/// <param name="actionName">The action name.</param>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x060006DC RID: 1756 RVA: 0x00012B96 File Offset: 0x00010D96
		protected internal RedirectToRouteResult RedirectToActionPermanent(string actionName, RouteValueDictionary routeValues)
		{
			return this.RedirectToActionPermanent(actionName, null, routeValues);
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, and controller name.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, and controller name.</returns>
		/// <param name="actionName">The action name.</param>
		/// <param name="controllerName">The controller name.</param>
		// Token: 0x060006DD RID: 1757 RVA: 0x00012BA1 File Offset: 0x00010DA1
		protected internal RedirectToRouteResult RedirectToActionPermanent(string actionName, string controllerName)
		{
			return this.RedirectToActionPermanent(actionName, controllerName, null);
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, controller name, and route values.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, controller name, and route values.</returns>
		/// <param name="actionName">The action name.</param>
		/// <param name="controllerName">The controller name.</param>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x060006DE RID: 1758 RVA: 0x00012BAC File Offset: 0x00010DAC
		protected internal RedirectToRouteResult RedirectToActionPermanent(string actionName, string controllerName, object routeValues)
		{
			return this.RedirectToActionPermanent(actionName, controllerName, TypeHelper.ObjectToDictionary(routeValues));
		}

		/// <summary>Returns an instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, controller name, and route values.</summary>
		/// <returns>An instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class with the Permanent property set to true using the specified action name, controller name, and route values.</returns>
		/// <param name="actionName">The action name.</param>
		/// <param name="controllerName">The controller name.</param>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x060006DF RID: 1759 RVA: 0x00012BBC File Offset: 0x00010DBC
		protected internal virtual RedirectToRouteResult RedirectToActionPermanent(string actionName, string controllerName, RouteValueDictionary routeValues)
		{
			RouteValueDictionary routeValueDictionary = ((this.RouteData != null) ? this.RouteData.Values : null);
			RouteValueDictionary routeValueDictionary2 = RouteValuesHelpers.MergeRouteValues(actionName, controllerName, routeValueDictionary, routeValues, true);
			return new RedirectToRouteResult(null, routeValueDictionary2, true);
		}

		/// <summary>Redirects to the specified route using the specified route values.</summary>
		/// <returns>The redirect-to-route result object.</returns>
		/// <param name="routeValues">The parameters for a route.</param>
		// Token: 0x060006E0 RID: 1760 RVA: 0x00012BF3 File Offset: 0x00010DF3
		protected internal RedirectToRouteResult RedirectToRoute(object routeValues)
		{
			return this.RedirectToRoute(TypeHelper.ObjectToDictionary(routeValues));
		}

		/// <summary>Redirects to the specified route using the route dictionary.</summary>
		/// <returns>The redirect-to-route result object.</returns>
		/// <param name="routeValues">The parameters for a route.</param>
		// Token: 0x060006E1 RID: 1761 RVA: 0x00012C01 File Offset: 0x00010E01
		protected internal RedirectToRouteResult RedirectToRoute(RouteValueDictionary routeValues)
		{
			return this.RedirectToRoute(null, routeValues);
		}

		/// <summary>Redirects to the specified route using the route name.</summary>
		/// <returns>The redirect-to-route result object.</returns>
		/// <param name="routeName">The name of the route.</param>
		// Token: 0x060006E2 RID: 1762 RVA: 0x00012C0B File Offset: 0x00010E0B
		protected internal RedirectToRouteResult RedirectToRoute(string routeName)
		{
			return this.RedirectToRoute(routeName, null);
		}

		/// <summary>Redirects to the specified route using the route name and route values.</summary>
		/// <returns>The redirect-to-route result object.</returns>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeValues">The parameters for a route.</param>
		// Token: 0x060006E3 RID: 1763 RVA: 0x00012C15 File Offset: 0x00010E15
		protected internal RedirectToRouteResult RedirectToRoute(string routeName, object routeValues)
		{
			return this.RedirectToRoute(routeName, TypeHelper.ObjectToDictionary(routeValues));
		}

		/// <summary>Redirects to the specified route using the route name and route dictionary.</summary>
		/// <returns>The redirect-to-route result object.</returns>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeValues">The parameters for a route.</param>
		// Token: 0x060006E4 RID: 1764 RVA: 0x00012C24 File Offset: 0x00010E24
		protected internal virtual RedirectToRouteResult RedirectToRoute(string routeName, RouteValueDictionary routeValues)
		{
			return new RedirectToRouteResult(routeName, RouteValuesHelpers.GetRouteValues(routeValues));
		}

		/// <summary>Returns an instance of the RedirectResult class with the Permanent property set to true using the specified route values.</summary>
		/// <returns>Returns an instance of the RedirectResult class with the Permanent property set to true.</returns>
		/// <param name="routeValues">The route name.</param>
		// Token: 0x060006E5 RID: 1765 RVA: 0x00012C32 File Offset: 0x00010E32
		protected internal RedirectToRouteResult RedirectToRoutePermanent(object routeValues)
		{
			return this.RedirectToRoutePermanent(TypeHelper.ObjectToDictionary(routeValues));
		}

		/// <summary>Returns an instance of the RedirectResult class with the Permanent property set to true using the specified route values.</summary>
		/// <returns>An instance of the RedirectResult class with the Permanent property set to true using the specified route values.</returns>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x060006E6 RID: 1766 RVA: 0x00012C40 File Offset: 0x00010E40
		protected internal RedirectToRouteResult RedirectToRoutePermanent(RouteValueDictionary routeValues)
		{
			return this.RedirectToRoutePermanent(null, routeValues);
		}

		/// <summary>Returns an instance of the RedirectResult class with the Permanent property set to true using the specified route name.</summary>
		/// <returns>Returns an instance of the RedirectResult class with the Permanent property set to true using the specified route name.</returns>
		/// <param name="routeName">The route name.</param>
		// Token: 0x060006E7 RID: 1767 RVA: 0x00012C4A File Offset: 0x00010E4A
		protected internal RedirectToRouteResult RedirectToRoutePermanent(string routeName)
		{
			return this.RedirectToRoutePermanent(routeName, null);
		}

		/// <summary>Returns an instance of the RedirectResult class with the Permanent property set to true using the specified route name and route values.</summary>
		/// <returns>An instance of the RedirectResult class with the Permanent property set to true using the specified route name and route values.</returns>
		/// <param name="routeName">The route name.</param>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x060006E8 RID: 1768 RVA: 0x00012C54 File Offset: 0x00010E54
		protected internal RedirectToRouteResult RedirectToRoutePermanent(string routeName, object routeValues)
		{
			return this.RedirectToRoutePermanent(routeName, TypeHelper.ObjectToDictionary(routeValues));
		}

		/// <summary>Returns an instance of the RedirectResult class with the Permanent property set to true using the specified route name and route values.</summary>
		/// <returns>An instance of the RedirectResult class with the Permanent property set to true.</returns>
		/// <param name="routeName">The route name.</param>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x060006E9 RID: 1769 RVA: 0x00012C63 File Offset: 0x00010E63
		protected internal virtual RedirectToRouteResult RedirectToRoutePermanent(string routeName, RouteValueDictionary routeValues)
		{
			return new RedirectToRouteResult(routeName, RouteValuesHelpers.GetRouteValues(routeValues), true);
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="model" /> parameter or the ValueProvider property is null.</exception>
		// Token: 0x060006EA RID: 1770 RVA: 0x00012C72 File Offset: 0x00010E72
		protected internal bool TryUpdateModel<TModel>(TModel model) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, null, null, null, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider and a prefix.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">The prefix to use when looking up values in the value provider.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="model" /> parameter or the ValueProvider property is null.</exception>
		// Token: 0x060006EB RID: 1771 RVA: 0x00012C84 File Offset: 0x00010E84
		protected internal bool TryUpdateModel<TModel>(TModel model, string prefix) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, prefix, null, null, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider and included properties.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006EC RID: 1772 RVA: 0x00012C96 File Offset: 0x00010E96
		protected internal bool TryUpdateModel<TModel>(TModel model, string[] includeProperties) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, null, includeProperties, null, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider, a prefix, and included properties.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">The prefix to use when looking up values in the value provider.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="model" /> parameter or the ValueProvider property is null.</exception>
		// Token: 0x060006ED RID: 1773 RVA: 0x00012CA8 File Offset: 0x00010EA8
		protected internal bool TryUpdateModel<TModel>(TModel model, string prefix, string[] includeProperties) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, prefix, includeProperties, null, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider, a prefix, a list of properties to exclude, and a list of properties to include.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">The prefix to use when looking up values in the value provider.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <param name="excludeProperties">A list of properties to explicitly exclude from the update. These are excluded even if they are listed in the includeProperties parameter list.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="model" /> parameter or the ValueProvider property is null.</exception>
		// Token: 0x060006EE RID: 1774 RVA: 0x00012CBA File Offset: 0x00010EBA
		protected internal bool TryUpdateModel<TModel>(TModel model, string prefix, string[] includeProperties, string[] excludeProperties) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, prefix, includeProperties, excludeProperties, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006EF RID: 1775 RVA: 0x00012CCD File Offset: 0x00010ECD
		protected internal bool TryUpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, null, null, null, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider and a list of properties to include.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">A list of properties of the model to update.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006F0 RID: 1776 RVA: 0x00012CDA File Offset: 0x00010EDA
		protected internal bool TryUpdateModel<TModel>(TModel model, string prefix, IValueProvider valueProvider) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, prefix, null, null, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider and a list of properties to include.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006F1 RID: 1777 RVA: 0x00012CE7 File Offset: 0x00010EE7
		protected internal bool TryUpdateModel<TModel>(TModel model, string[] includeProperties, IValueProvider valueProvider) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, null, includeProperties, null, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider, a prefix, and included properties.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">The prefix to use when looking up values in the value provider.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006F2 RID: 1778 RVA: 0x00012CF4 File Offset: 0x00010EF4
		protected internal bool TryUpdateModel<TModel>(TModel model, string prefix, string[] includeProperties, IValueProvider valueProvider) where TModel : class
		{
			return this.TryUpdateModel<TModel>(model, prefix, includeProperties, null, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider, a prefix, a list of properties to exclude , and a list of properties to include.</summary>
		/// <returns>true if the update is successful; otherwise, false.</returns>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">The prefix to use when looking up values in the value provider.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <param name="excludeProperties">A list of properties to explicitly exclude from the update. These are excluded even if they are listed in the includeProperties parameter list.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006F3 RID: 1779 RVA: 0x00012D2C File Offset: 0x00010F2C
		protected internal bool TryUpdateModel<TModel>(TModel model, string prefix, string[] includeProperties, string[] excludeProperties, IValueProvider valueProvider) where TModel : class
		{
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			if (valueProvider == null)
			{
				throw new ArgumentNullException("valueProvider");
			}
			Predicate<string> predicate = (string propertyName) => BindAttribute.IsPropertyAllowed(propertyName, includeProperties, excludeProperties);
			IModelBinder binder = this.Binders.GetBinder(typeof(TModel));
			ModelBindingContext modelBindingContext = new ModelBindingContext
			{
				ModelMetadata = ModelMetadataProviders.Current.GetMetadataForType(() => model, typeof(TModel)),
				ModelName = prefix,
				ModelState = this.ModelState,
				PropertyFilter = predicate,
				ValueProvider = valueProvider
			};
			binder.BindModel(base.ControllerContext, modelBindingContext);
			return this.ModelState.IsValid;
		}

		/// <summary>Validates the specified model instance.</summary>
		/// <returns>true if the model validation is successful; otherwise, false.</returns>
		/// <param name="model">The model to validate.</param>
		// Token: 0x060006F4 RID: 1780 RVA: 0x00012E0F File Offset: 0x0001100F
		protected internal bool TryValidateModel(object model)
		{
			return this.TryValidateModel(model, null);
		}

		/// <summary>Validates the specified model instance using an HTML prefix.</summary>
		/// <returns>true if the model validation is successful; otherwise, false.</returns>
		/// <param name="model">The model to validate.</param>
		/// <param name="prefix">The prefix to use when looking up values in the model provider.</param>
		// Token: 0x060006F5 RID: 1781 RVA: 0x00012E2C File Offset: 0x0001102C
		protected internal bool TryValidateModel(object model, string prefix)
		{
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			ModelMetadata metadataForType = ModelMetadataProviders.Current.GetMetadataForType(() => model, model.GetType());
			foreach (ModelValidationResult modelValidationResult in ModelValidator.GetModelValidator(metadataForType, base.ControllerContext).Validate(null))
			{
				this.ModelState.AddModelError(DefaultModelBinder.CreateSubPropertyName(prefix, modelValidationResult.MemberName), modelValidationResult.Message);
			}
			return this.ModelState.IsValid;
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006F6 RID: 1782 RVA: 0x00012EE8 File Offset: 0x000110E8
		protected internal void UpdateModel<TModel>(TModel model) where TModel : class
		{
			this.UpdateModel<TModel>(model, null, null, null, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider and a prefix.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">A prefix to use when looking up values in the value provider.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006F7 RID: 1783 RVA: 0x00012EFA File Offset: 0x000110FA
		protected internal void UpdateModel<TModel>(TModel model, string prefix) where TModel : class
		{
			this.UpdateModel<TModel>(model, prefix, null, null, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the controller object's current value provider.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006F8 RID: 1784 RVA: 0x00012F0C File Offset: 0x0001110C
		protected internal void UpdateModel<TModel>(TModel model, string[] includeProperties) where TModel : class
		{
			this.UpdateModel<TModel>(model, null, includeProperties, null, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider, a prefix, and included properties.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">A prefix to use when looking up values in the value provider.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006F9 RID: 1785 RVA: 0x00012F1E File Offset: 0x0001111E
		protected internal void UpdateModel<TModel>(TModel model, string prefix, string[] includeProperties) where TModel : class
		{
			this.UpdateModel<TModel>(model, prefix, includeProperties, null, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the controller's current value provider, a prefix, a list of properties to exclude, and a list of properties to include.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">A prefix to use when looking up values in the value provider.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <param name="excludeProperties">A list of properties to explicitly exclude from the update. These are excluded even if they are listed in the includeProperties list.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006FA RID: 1786 RVA: 0x00012F30 File Offset: 0x00011130
		protected internal void UpdateModel<TModel>(TModel model, string prefix, string[] includeProperties, string[] excludeProperties) where TModel : class
		{
			this.UpdateModel<TModel>(model, prefix, includeProperties, excludeProperties, base.ValueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006FB RID: 1787 RVA: 0x00012F43 File Offset: 0x00011143
		protected internal void UpdateModel<TModel>(TModel model, IValueProvider valueProvider) where TModel : class
		{
			this.UpdateModel<TModel>(model, null, null, null, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider, a prefix, and a list of properties to include.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">A list of properties of the model to update.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006FC RID: 1788 RVA: 0x00012F50 File Offset: 0x00011150
		protected internal void UpdateModel<TModel>(TModel model, string prefix, IValueProvider valueProvider) where TModel : class
		{
			this.UpdateModel<TModel>(model, prefix, null, null, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider, a prefix, and a list of properties to include.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006FD RID: 1789 RVA: 0x00012F5D File Offset: 0x0001115D
		protected internal void UpdateModel<TModel>(TModel model, string[] includeProperties, IValueProvider valueProvider) where TModel : class
		{
			this.UpdateModel<TModel>(model, null, includeProperties, null, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider, a prefix, and a list of properties to include.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">The prefix to use when looking up values in the value provider.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006FE RID: 1790 RVA: 0x00012F6A File Offset: 0x0001116A
		protected internal void UpdateModel<TModel>(TModel model, string prefix, string[] includeProperties, IValueProvider valueProvider) where TModel : class
		{
			this.UpdateModel<TModel>(model, prefix, includeProperties, null, valueProvider);
		}

		/// <summary>Updates the specified model instance using values from the value provider, a prefix, a list of properties to exclude, and a list of properties to include.</summary>
		/// <param name="model">The model instance to update.</param>
		/// <param name="prefix">The prefix to use when looking up values in the value provider.</param>
		/// <param name="includeProperties">A list of properties of the model to update.</param>
		/// <param name="excludeProperties">A list of properties to explicitly exclude from the update. These are excluded even if they are listed in the includeProperties parameter list.</param>
		/// <param name="valueProvider">A dictionary of values that is used to update the model.</param>
		/// <typeparam name="TModel">The type of the model object.</typeparam>
		// Token: 0x060006FF RID: 1791 RVA: 0x00012F78 File Offset: 0x00011178
		protected internal void UpdateModel<TModel>(TModel model, string prefix, string[] includeProperties, string[] excludeProperties, IValueProvider valueProvider) where TModel : class
		{
			if (!this.TryUpdateModel<TModel>(model, prefix, includeProperties, excludeProperties, valueProvider))
			{
				string text = string.Format(CultureInfo.CurrentCulture, MvcResources.Controller_UpdateModel_UpdateUnsuccessful, new object[] { typeof(TModel).FullName });
				throw new InvalidOperationException(text);
			}
		}

		/// <summary>Validates the specified model instance.</summary>
		/// <param name="model">The model to validate.</param>
		// Token: 0x06000700 RID: 1792 RVA: 0x00012FC7 File Offset: 0x000111C7
		protected internal void ValidateModel(object model)
		{
			this.ValidateModel(model, null);
		}

		/// <summary>Validates the specified model instance using an HTML prefix.</summary>
		/// <param name="model">The model to validate.</param>
		/// <param name="prefix">The prefix to use when looking up values in the model provider.</param>
		// Token: 0x06000701 RID: 1793 RVA: 0x00012FD4 File Offset: 0x000111D4
		protected internal void ValidateModel(object model, string prefix)
		{
			if (!this.TryValidateModel(model, prefix))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.Controller_Validate_ValidationFailed, new object[] { model.GetType().FullName }));
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.ViewResult" /> object that renders a view to the response.</summary>
		/// <returns>The <see cref="M:System.Web.Mvc.Controller.View" /> result that renders a view to the response.</returns>
		// Token: 0x06000702 RID: 1794 RVA: 0x00013016 File Offset: 0x00011216
		protected internal ViewResult View()
		{
			return this.View(null, null, null);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.ViewResult" /> object by using the model that renders a view to the response.</summary>
		/// <returns>The view result.</returns>
		/// <param name="model">The model that is rendered by the view.</param>
		// Token: 0x06000703 RID: 1795 RVA: 0x00013021 File Offset: 0x00011221
		protected internal ViewResult View(object model)
		{
			return this.View(null, null, model);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.ViewResult" /> object by using the view name that renders a view.</summary>
		/// <returns>The view result.</returns>
		/// <param name="viewName">The name of the view that is rendered to the response.</param>
		// Token: 0x06000704 RID: 1796 RVA: 0x0001302C File Offset: 0x0001122C
		protected internal ViewResult View(string viewName)
		{
			return this.View(viewName, null, null);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.ViewResult" /> object using the view name and master-page name that renders a view to the response.</summary>
		/// <returns>The view result.</returns>
		/// <param name="viewName">The name of the view that is rendered to the response.</param>
		/// <param name="masterName">The name of the master page or template to use when the view is rendered.</param>
		// Token: 0x06000705 RID: 1797 RVA: 0x00013037 File Offset: 0x00011237
		protected internal ViewResult View(string viewName, string masterName)
		{
			return this.View(viewName, masterName, null);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.ViewResult" /> object that renders the specified IView object.</summary>
		/// <returns>The view result.</returns>
		/// <param name="viewName">The view that is rendered to the response.</param>
		/// <param name="model">The model that is rendered by the view.</param>
		// Token: 0x06000706 RID: 1798 RVA: 0x00013042 File Offset: 0x00011242
		protected internal ViewResult View(string viewName, object model)
		{
			return this.View(viewName, null, model);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.ViewResult" /> object using the view name, master-page name, and model that renders a view.</summary>
		/// <returns>The view result.</returns>
		/// <param name="viewName">The name of the view that is rendered to the response.</param>
		/// <param name="masterName">The name of the master page or template to use when the view is rendered.</param>
		/// <param name="model">The model that is rendered by the view.</param>
		// Token: 0x06000707 RID: 1799 RVA: 0x00013050 File Offset: 0x00011250
		protected internal virtual ViewResult View(string viewName, string masterName, object model)
		{
			if (model != null)
			{
				base.ViewData.Model = model;
			}
			return new ViewResult
			{
				ViewName = viewName,
				MasterName = masterName,
				ViewData = base.ViewData,
				TempData = base.TempData,
				ViewEngineCollection = this.ViewEngineCollection
			};
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.ViewResult" /> object that renders the specified IView object.</summary>
		/// <returns>The view result.</returns>
		/// <param name="view">The view that is rendered to the response.</param>
		// Token: 0x06000708 RID: 1800 RVA: 0x000130A5 File Offset: 0x000112A5
		protected internal ViewResult View(IView view)
		{
			return this.View(view, null);
		}

		/// <summary>Creates a <see cref="T:System.Web.Mvc.ViewResult" /> object that renders the specified <see cref="T:System.Web.Mvc.IView" /> object.</summary>
		/// <returns>The view result.</returns>
		/// <param name="view">The view that is rendered to the response.</param>
		/// <param name="model">The model that is rendered by the view.</param>
		// Token: 0x06000709 RID: 1801 RVA: 0x000130B0 File Offset: 0x000112B0
		protected internal virtual ViewResult View(IView view, object model)
		{
			if (model != null)
			{
				base.ViewData.Model = model;
			}
			return new ViewResult
			{
				View = view,
				ViewData = base.ViewData,
				TempData = base.TempData
			};
		}

		/// <summary>This method calls the BeginExecute method.</summary>
		/// <returns>The result of the operation.</returns>
		/// <param name="requestContext">The request context.</param>
		/// <param name="callback">The asynchronous callback.</param>
		/// <param name="state">The state of the object.</param>
		// Token: 0x0600070A RID: 1802 RVA: 0x000130F2 File Offset: 0x000112F2
		IAsyncResult IAsyncController.BeginExecute(RequestContext requestContext, AsyncCallback callback, object state)
		{
			return this.BeginExecute(requestContext, callback, state);
		}

		/// <summary>This method calls the EndExecute method.</summary>
		/// <param name="asyncResult">The asynchronous result of the operation.</param>
		// Token: 0x0600070B RID: 1803 RVA: 0x000130FD File Offset: 0x000112FD
		void IAsyncController.EndExecute(IAsyncResult asyncResult)
		{
			this.EndExecute(asyncResult);
		}

		/// <summary>Begins execution of the specified request context</summary>
		/// <returns>Returns an IAsyncController instance.</returns>
		/// <param name="requestContext">The request context.</param>
		/// <param name="callback">The asynchronous callback.</param>
		/// <param name="state">The state.</param>
		// Token: 0x0600070C RID: 1804 RVA: 0x00013134 File Offset: 0x00011334
		protected virtual IAsyncResult BeginExecute(RequestContext requestContext, AsyncCallback callback, object state)
		{
			if (this.DisableAsyncSupport)
			{
				Action action = delegate
				{
					this.Execute(requestContext);
				};
				return AsyncResultWrapper.BeginSynchronous(callback, state, action, Controller._executeTag);
			}
			if (requestContext == null)
			{
				throw new ArgumentNullException("requestContext");
			}
			base.VerifyExecuteCalledOnce();
			this.Initialize(requestContext);
			BeginInvokeDelegate<Controller> beginInvokeDelegate = (AsyncCallback asyncCallback, object callbackState, Controller controller) => controller.BeginExecuteCore(asyncCallback, callbackState);
			EndInvokeVoidDelegate<Controller> endInvokeVoidDelegate = delegate(IAsyncResult asyncResult, Controller controller)
			{
				controller.EndExecuteCore(asyncResult);
			};
			return AsyncResultWrapper.Begin<Controller>(callback, state, beginInvokeDelegate, endInvokeVoidDelegate, this, Controller._executeTag, -1, null);
		}

		/// <summary>Begins to invoke the action in the current controller context.</summary>
		/// <returns>Returns an IAsyncController instance.</returns>
		/// <param name="callback">The callback.</param>
		/// <param name="state">The state.</param>
		// Token: 0x0600070D RID: 1805 RVA: 0x00013278 File Offset: 0x00011478
		protected virtual IAsyncResult BeginExecuteCore(AsyncCallback callback, object state)
		{
			this.PossiblyLoadTempData();
			IAsyncResult asyncResult2;
			try
			{
				string actionName = Controller.GetActionName(this.RouteData);
				IActionInvoker invoker = this.ActionInvoker;
				IAsyncActionInvoker asyncActionInvoker = invoker as IAsyncActionInvoker;
				if (asyncActionInvoker != null)
				{
					BeginInvokeDelegate<Controller.ExecuteCoreState> beginInvokeDelegate = (AsyncCallback asyncCallback, object asyncState, Controller.ExecuteCoreState innerState) => innerState.AsyncInvoker.BeginInvokeAction(innerState.Controller.ControllerContext, innerState.ActionName, asyncCallback, asyncState);
					EndInvokeVoidDelegate<Controller.ExecuteCoreState> endInvokeVoidDelegate = delegate(IAsyncResult asyncResult, Controller.ExecuteCoreState innerState)
					{
						if (!innerState.AsyncInvoker.EndInvokeAction(asyncResult))
						{
							innerState.Controller.HandleUnknownAction(innerState.ActionName);
						}
					};
					Controller.ExecuteCoreState executeCoreState = new Controller.ExecuteCoreState
					{
						Controller = this,
						AsyncInvoker = asyncActionInvoker,
						ActionName = actionName
					};
					asyncResult2 = AsyncResultWrapper.Begin<Controller.ExecuteCoreState>(callback, state, beginInvokeDelegate, endInvokeVoidDelegate, executeCoreState, Controller._executeCoreTag, -1, null);
				}
				else
				{
					Action action = delegate
					{
						if (!invoker.InvokeAction(this.ControllerContext, actionName))
						{
							this.HandleUnknownAction(actionName);
						}
					};
					asyncResult2 = AsyncResultWrapper.BeginSynchronous(callback, state, action, Controller._executeCoreTag);
				}
			}
			catch
			{
				this.PossiblySaveTempData();
				throw;
			}
			return asyncResult2;
		}

		/// <summary>Ends the invocation of the action in the current controller context.</summary>
		/// <param name="asyncResult">The asynchronous result.</param>
		// Token: 0x0600070E RID: 1806 RVA: 0x0001338C File Offset: 0x0001158C
		protected virtual void EndExecute(IAsyncResult asyncResult)
		{
			AsyncResultWrapper.End(asyncResult, Controller._executeTag);
		}

		/// <summary>Ends the execute core.</summary>
		/// <param name="asyncResult">The asynchronous result.</param>
		// Token: 0x0600070F RID: 1807 RVA: 0x0001339C File Offset: 0x0001159C
		protected virtual void EndExecuteCore(IAsyncResult asyncResult)
		{
			try
			{
				AsyncResultWrapper.End(asyncResult, Controller._executeCoreTag);
			}
			finally
			{
				this.PossiblySaveTempData();
			}
		}

		/// <summary>This method calls the OnActionExecuting method.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000710 RID: 1808 RVA: 0x000133D0 File Offset: 0x000115D0
		void IActionFilter.OnActionExecuting(ActionExecutingContext filterContext)
		{
			this.OnActionExecuting(filterContext);
		}

		/// <summary>This method calls the OnActionExecuted method.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000711 RID: 1809 RVA: 0x000133D9 File Offset: 0x000115D9
		void IActionFilter.OnActionExecuted(ActionExecutedContext filterContext)
		{
			this.OnActionExecuted(filterContext);
		}

		/// <summary>This method calls the OnAuthentication method.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000712 RID: 1810 RVA: 0x000133E2 File Offset: 0x000115E2
		void IAuthenticationFilter.OnAuthentication(AuthenticationContext filterContext)
		{
			this.OnAuthentication(filterContext);
		}

		/// <summary>This method calls the OnAuthenticationChallenge method.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000713 RID: 1811 RVA: 0x000133EB File Offset: 0x000115EB
		void IAuthenticationFilter.OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
		{
			this.OnAuthenticationChallenge(filterContext);
		}

		/// <summary>This method calls the OnAuthorization method.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000714 RID: 1812 RVA: 0x000133F4 File Offset: 0x000115F4
		void IAuthorizationFilter.OnAuthorization(AuthorizationContext filterContext)
		{
			this.OnAuthorization(filterContext);
		}

		/// <summary>This method calls the OnException method.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000715 RID: 1813 RVA: 0x000133FD File Offset: 0x000115FD
		void IExceptionFilter.OnException(ExceptionContext filterContext)
		{
			this.OnException(filterContext);
		}

		/// <summary>This method calls the OnResultExecuting method.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000716 RID: 1814 RVA: 0x00013406 File Offset: 0x00011606
		void IResultFilter.OnResultExecuting(ResultExecutingContext filterContext)
		{
			this.OnResultExecuting(filterContext);
		}

		/// <summary>This method calls the OnResultExecuted method.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000717 RID: 1815 RVA: 0x0001340F File Offset: 0x0001160F
		void IResultFilter.OnResultExecuted(ResultExecutedContext filterContext)
		{
			this.OnResultExecuted(filterContext);
		}

		// Token: 0x040001E7 RID: 487
		private static readonly object _executeTag = new object();

		// Token: 0x040001E8 RID: 488
		private static readonly object _executeCoreTag = new object();

		// Token: 0x040001E9 RID: 489
		private readonly AsyncManager _asyncManager = new AsyncManager();

		// Token: 0x040001EA RID: 490
		private IActionInvoker _actionInvoker;

		// Token: 0x040001EB RID: 491
		private ModelBinderDictionary _binders;

		// Token: 0x040001EC RID: 492
		private RouteCollection _routeCollection;

		// Token: 0x040001ED RID: 493
		private ITempDataProvider _tempDataProvider;

		// Token: 0x040001EE RID: 494
		private ViewEngineCollection _viewEngineCollection;

		// Token: 0x040001EF RID: 495
		private IDependencyResolver _resolver;

		// Token: 0x02000104 RID: 260
		private struct ExecuteCoreState
		{
			// Token: 0x040001F5 RID: 501
			internal IAsyncActionInvoker AsyncInvoker;

			// Token: 0x040001F6 RID: 502
			internal Controller Controller;

			// Token: 0x040001F7 RID: 503
			internal string ActionName;
		}
	}
}

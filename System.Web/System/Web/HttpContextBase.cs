using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Web.Caching;
using System.Web.Configuration;
using System.Web.Instrumentation;
using System.Web.Profile;
using System.Web.SessionState;
using System.Web.WebSockets;

namespace System.Web
{
	/// <summary>Serves as the base class for classes that contain HTTP-specific information about an individual HTTP request.</summary>
	// Token: 0x02000028 RID: 40
	[TypeForwardedFrom("System.Web.Abstractions, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class HttpContextBase : IServiceProvider
	{
		/// <summary>When implemented in a derived class, raises a virtual event that occurs when the HTTP part of the request is ending.</summary>
		/// <param name="callback">The HTTP context object.</param>
		/// <returns>The subscription token.</returns>
		// Token: 0x06000246 RID: 582 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual ISubscriptionToken AddOnRequestCompleted(Action<HttpContextBase> callback)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, gets an array of errors (if any) that accumulated when an HTTP request was being processed.</summary>
		/// <returns>An array of <see cref="T:System.Exception" /> objects for the current HTTP request, or <see langword="null" /> if no errors accumulated during the HTTP request processing.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Exception[] AllErrors
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets or sets a value that indicates whether asynchronous operations are allowed during parts of ASP.NET request processing when they are not expected.</summary>
		/// <returns>
		///     <see langword="false" /> if ASP.NET will throw an exception when the asynchronous API is used at a time when it is not expected; otherwise, <see langword="true" />. The default value is <see langword="false" />.</returns>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00003ABB File Offset: 0x00001CBB
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public virtual bool AllowAsyncDuringSyncStages
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.HttpApplicationState" /> object for the current HTTP request.</summary>
		/// <returns>The application state object for the current HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpApplicationStateBase Application
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets the <see cref="T:System.Web.HttpApplication" /> object for the current HTTP request.</summary>
		/// <returns>The object for the current HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x0600024C RID: 588 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpApplication ApplicationInstance
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets or sets an object that contains flags that pertain to asynchronous preload mode.</summary>
		/// <returns>An object that contains flags that pertain to asynchronous preload mode.</returns>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x0600024E RID: 590 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual AsyncPreloadModeFlags AsyncPreloadMode
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.Caching.Cache" /> object for the current application domain.</summary>
		/// <returns>The cache for the current application domain.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Cache Cache
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.IHttpHandler" /> object that represents the handler that is currently executing.</summary>
		/// <returns>An object that represents the currently executing handler. </returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000250 RID: 592 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual IHttpHandler CurrentHandler
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a <see cref="T:System.Web.RequestNotification" /> value that indicates the <see cref="T:System.Web.HttpApplication" /> event that is currently processing. </summary>
		/// <returns>One of the <see cref="T:System.Web.RequestNotification" /> values.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual RequestNotification CurrentNotification
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the first error (if any) that accumulated when an HTTP request was being processed.</summary>
		/// <returns>The first exception for the current HTTP request/response process, or <see langword="null" /> if no errors accumulated during the HTTP request processing.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual Exception Error
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets the <see cref="T:System.Web.IHttpHandler" /> object that is responsible for processing the HTTP request.</summary>
		/// <returns>The object that is responsible for processing the HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual IHttpHandler Handler
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether custom errors are enabled for the current HTTP request.</summary>
		/// <returns>
		///     <see langword="true" /> if custom errors are enabled; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsCustomErrorEnabled
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether the current HTTP request is in debug mode.</summary>
		/// <returns>
		///     <see langword="true" /> if the request is in debug mode; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsDebuggingEnabled
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a value that indicates whether an <see cref="T:System.Web.HttpApplication" /> event has finished processing. </summary>
		/// <returns>
		///     <see langword="true" /> if the event has finished processing; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsPostNotification
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets a value that indicates whether the request is an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection request.</summary>
		/// <returns>
		///     <see langword="true" /> if the request is an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> request; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsWebSocketRequest
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets a value that indicates whether the connection is upgrading from an HTTP connection to an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection.</summary>
		/// <returns>
		///     <see langword="true" /> if the connection is upgrading; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool IsWebSocketRequestUpgrading
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets a key/value collection that can be used to organize and share data between a module and a handler during an HTTP request.</summary>
		/// <returns>A key/value collection that provides access to an individual value in the collection by using a specified key.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual IDictionary Items
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets a reference to the page-instrumentation service instance for this request.</summary>
		/// <returns>The page-instrumentation service instance for this request.</returns>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual PageInstrumentationService PageInstrumentation
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.IHttpHandler" /> object for the parent handler.</summary>
		/// <returns>An <see cref="T:System.Web.IHttpHandler" /> object that represents the parent handler, or <see langword="null" /> if no parent handler was found.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual IHttpHandler PreviousHandler
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.Profile.ProfileBase" /> object for the current user profile.</summary>
		/// <returns>If the profile properties are defined in the application configuration file and profiles are enabled for the application, an object that represents the current user profile; otherwise, <see langword="null" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual ProfileBase Profile
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.HttpRequest" /> object for the current HTTP request.</summary>
		/// <returns>The current HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpRequestBase Request
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.HttpResponse" /> object for the current HTTP response.</summary>
		/// <returns>The current HTTP response.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpResponseBase Response
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.HttpServerUtility" /> object that provides methods that are used when Web requests are being processed.</summary>
		/// <returns>The server utility object for the current HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpServerUtilityBase Server
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.SessionState.HttpSessionState" /> object for the current HTTP request.</summary>
		/// <returns>The session-state object for the current HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual HttpSessionStateBase Session
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets a value that specifies whether the <see cref="T:System.Web.Security.UrlAuthorizationModule" /> object should skip the authorization check for the current request.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="T:System.Web.Security.UrlAuthorizationModule" /> should skip the authorization check; otherwise, <see langword="false" />. </returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool SkipAuthorization
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the initial timestamp of the current HTTP request.</summary>
		/// <returns>The timestamp of the current HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual DateTime Timestamp
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets or sets a value that specifies whether the ASP.NET runtime should call <see cref="M:System.Threading.Thread.Abort" /> on the thread that is servicing this request when the request times out.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="M:System.Threading.Thread.Abort" /> will be called when the thread times out; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000266 RID: 614 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual bool ThreadAbortOnTimeout
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Web.TraceContext" /> object for the current HTTP response.</summary>
		/// <returns>The trace object for the current HTTP response.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual TraceContext Trace
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When overridden in a derived class, gets or sets security information for the current HTTP request.</summary>
		/// <returns>An object that contains security information for the current HTTP request.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual IPrincipal User
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets the negotiated protocol that was sent from the server to the client for an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection.</summary>
		/// <returns>The negotiated protocol.</returns>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual string WebSocketNegotiatedProtocol
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, gets the ordered list of protocols that were requested by the client.</summary>
		/// <returns>The requested protocols, or <see langword="null" /> if this is not an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> request or if no list is present.</returns>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual IList<string> WebSocketRequestedProtocols
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>When implemented in a derived class, accepts an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> request using the specified user function.</summary>
		/// <param name="userFunc">The user function.</param>
		// Token: 0x0600026C RID: 620 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void AcceptWebSocketRequest(Func<AspNetWebSocketContext, Task> userFunc)
		{
			throw new NotImplementedException();
		}

		/// <summary>When implemented in a derived class, accepts an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> request using the specified user function and options object.</summary>
		/// <param name="userFunc">The user function.</param>
		/// <param name="options">The options object.</param>
		// Token: 0x0600026D RID: 621 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void AcceptWebSocketRequest(Func<AspNetWebSocketContext, Task> userFunc, AspNetWebSocketOptions options)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, adds an exception to the exception collection for the current HTTP request.</summary>
		/// <param name="errorInfo">The exception to add to the exception collection.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600026E RID: 622 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void AddError(Exception errorInfo)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, clears all errors for the current HTTP request.</summary>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600026F RID: 623 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void ClearError()
		{
			throw new NotImplementedException();
		}

		/// <summary>When implemented in a derived class, enables an object's <see cref="M:System.IDisposable.Dispose" /> method to be called when the <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection part of this request is completed.</summary>
		/// <param name="target">The object whose <see cref="M:System.IDisposable.Dispose" /> method must be called when the <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection part of the request is completed.</param>
		/// <returns>The subscription token.</returns>
		// Token: 0x06000270 RID: 624 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual ISubscriptionToken DisposeOnPipelineCompleted(IDisposable target)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, gets an application-level resource object based on the specified <see cref="P:System.Web.Compilation.ResourceExpressionFields.ClassKey" /> and <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" /> properties.</summary>
		/// <param name="classKey">A string that represents the <see cref="P:System.Web.Compilation.ResourceExpressionFields.ClassKey" /> property of the requested resource object.</param>
		/// <param name="resourceKey">A string that represents the <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" />   property of the requested resource object.</param>
		/// <returns>The requested application-level resource object, or <see langword="null" /> if no matching resource object is found.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000271 RID: 625 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual object GetGlobalResourceObject(string classKey, string resourceKey)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, gets an application-level resource object based on the specified <see cref="P:System.Web.Compilation.ResourceExpressionFields.ClassKey" /> and <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" /> properties, and on the <see cref="T:System.Globalization.CultureInfo" /> object.</summary>
		/// <param name="classKey">A string that represents the <see cref="P:System.Web.Compilation.ResourceExpressionFields.ClassKey" /> property of the requested resource object.</param>
		/// <param name="resourceKey">A string that represents the <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" />   property of the requested resource object.</param>
		/// <param name="culture">A string that represents the <see cref="T:System.Globalization.CultureInfo" /> object of the requested resource.</param>
		/// <returns>The requested application-level resource object, which is localized for the specified culture, or <see langword="null" /> if no matching resource object is found.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000272 RID: 626 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual object GetGlobalResourceObject(string classKey, string resourceKey, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, gets a page-level resource object based on the specified <see cref="P:System.Web.Compilation.ExpressionBuilderContext.VirtualPath" /> and <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" /> properties.</summary>
		/// <param name="virtualPath">A string that represents the <see cref="P:System.Web.Compilation.ExpressionBuilderContext.VirtualPath" /> property of the local resource object.</param>
		/// <param name="resourceKey">A string that represents the <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" />   property of the requested resource object.</param>
		/// <returns>The requested page-level resource object, or <see langword="null" /> if no matching resource object is found.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000273 RID: 627 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual object GetLocalResourceObject(string virtualPath, string resourceKey)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, gets a page-level resource object based on the specified <see cref="P:System.Web.Compilation.ExpressionBuilderContext.VirtualPath" /> and <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" /> properties, and on the <see cref="T:System.Globalization.CultureInfo" /> object.</summary>
		/// <param name="virtualPath">A string that represents the <see cref="P:System.Web.Compilation.ExpressionBuilderContext.VirtualPath" /> property of the local resource object.</param>
		/// <param name="resourceKey">A string that represents the <see cref="P:System.Web.Compilation.ResourceExpressionFields.ResourceKey" />   property of the requested resource object.</param>
		/// <param name="culture">A string that represents the <see cref="T:System.Globalization.CultureInfo" /> object of the requested resource object.</param>
		/// <returns>The requested local resource object, which is localized for the specified culture, or <see langword="null" /> if no matching resource object is found.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000274 RID: 628 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual object GetLocalResourceObject(string virtualPath, string resourceKey, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, gets the specified configuration section of the current application's default configuration. </summary>
		/// <param name="sectionName">The configuration section path (in XPath format) and the configuration element name.</param>
		/// <returns>The specified section, or <see langword="null" /> if the section does not exist.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000275 RID: 629 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual object GetSection(string sectionName)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, specifies a handler for the request.</summary>
		/// <param name="handler">The object that should process the request.</param>
		/// <exception cref="T:System.NotImplementedException">A derived type fails to implement this method.</exception>
		// Token: 0x06000276 RID: 630 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void RemapHandler(IHttpHandler handler)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, rewrites the URL by using the specified path.</summary>
		/// <param name="path">The replacement path.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000277 RID: 631 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void RewritePath(string path)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, rewrites the URL by using the specified path and a value that specifies whether the virtual path for server resources is modified.</summary>
		/// <param name="path">The replacement path.</param>
		/// <param name="rebaseClientPath">
		///       <see langword="true" /> to reset the virtual path; <see langword="false" /> to keep the virtual path unchanged.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000278 RID: 632 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void RewritePath(string path, bool rebaseClientPath)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, rewrites the URL by using the specified path, path information, and query string information.</summary>
		/// <param name="filePath">The replacement path.</param>
		/// <param name="pathInfo">Additional path information for a resource.</param>
		/// <param name="queryString">The request query string.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x06000279 RID: 633 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void RewritePath(string filePath, string pathInfo, string queryString)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, rewrites the URL by using the specified path, path information, query string information, and a value that specifies whether the client file path is set to the rewrite path. </summary>
		/// <param name="filePath">The replacement path.</param>
		/// <param name="pathInfo">Additional path information for a resource.</param>
		/// <param name="queryString">The request query string.</param>
		/// <param name="setClientFilePath">
		///       <see langword="true" /> to set the file path used for client resources to the value of the <paramref name="filePath" /> parameter; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600027A RID: 634 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void RewritePath(string filePath, string pathInfo, string queryString, bool setClientFilePath)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, sets the type of session state behavior that is required to support an HTTP request.</summary>
		/// <param name="sessionStateBehavior">One of the enumeration values that specifies what type of session state behavior is required.</param>
		/// <exception cref="T:System.NotImplementedException">A derived type fails to implement this method.</exception>
		// Token: 0x0600027B RID: 635 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual void SetSessionStateBehavior(SessionStateBehavior sessionStateBehavior)
		{
			throw new NotImplementedException();
		}

		/// <summary>When overridden in a derived class, returns an object for the current service type.</summary>
		/// <param name="serviceType">The type of service object to get.</param>
		/// <returns>The current service type, or <see langword="null" /> if no service is found.</returns>
		/// <exception cref="T:System.NotImplementedException">Always.</exception>
		// Token: 0x0600027C RID: 636 RVA: 0x00003ABB File Offset: 0x00001CBB
		public virtual object GetService(Type serviceType)
		{
			throw new NotImplementedException();
		}
	}
}

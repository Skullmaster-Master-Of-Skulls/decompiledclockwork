using System;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.ExceptionHandling
{
	/// <summary>Represents an exception and the contextual data associated with it when it was caught.</summary>
	// Token: 0x0200003F RID: 63
	public class ExceptionContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ExceptionHandling.ExceptionContext" /> class.</summary>
		/// <param name="exception">The caught exception.</param>
		/// <param name="catchBlock">The catch block where the exception was caught.</param>
		// Token: 0x06000163 RID: 355 RVA: 0x00007547 File Offset: 0x00005747
		public ExceptionContext(Exception exception, ExceptionContextCatchBlock catchBlock)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			this.Exception = exception;
			if (catchBlock == null)
			{
				throw new ArgumentNullException("catchBlock");
			}
			this.CatchBlock = catchBlock;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ExceptionHandling.ExceptionContext" /> class.</summary>
		/// <param name="exception">The caught exception.</param>
		/// <param name="catchBlock">The catch block where the exception was caught.</param>
		/// <param name="actionContext">The action context in which the exception occurred.</param>
		// Token: 0x06000164 RID: 356 RVA: 0x0000757C File Offset: 0x0000577C
		public ExceptionContext(Exception exception, ExceptionContextCatchBlock catchBlock, HttpActionContext actionContext)
			: this(exception, catchBlock)
		{
			if (actionContext == null)
			{
				throw new ArgumentNullException("actionContext");
			}
			this.ActionContext = actionContext;
			HttpControllerContext controllerContext = actionContext.ControllerContext;
			if (controllerContext == null)
			{
				throw new ArgumentException(Error.Format(SRResources.TypePropertyMustNotBeNull, new object[]
				{
					typeof(HttpActionContext).Name,
					"ControllerContext"
				}), "actionContext");
			}
			this.ControllerContext = controllerContext;
			HttpRequestContext requestContext = controllerContext.RequestContext;
			this.RequestContext = requestContext;
			HttpRequestMessage request = controllerContext.Request;
			if (request == null)
			{
				throw new ArgumentException(Error.Format(SRResources.TypePropertyMustNotBeNull, new object[]
				{
					typeof(HttpControllerContext).Name,
					"Request"
				}), "actionContext");
			}
			this.Request = request;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ExceptionHandling.ExceptionContext" /> class.</summary>
		/// <param name="exception">The caught exception.</param>
		/// <param name="catchBlock">The catch block where the exception was caught.</param>
		/// <param name="request">The request being processed when the exception was caught.</param>
		// Token: 0x06000165 RID: 357 RVA: 0x00007648 File Offset: 0x00005848
		public ExceptionContext(Exception exception, ExceptionContextCatchBlock catchBlock, HttpRequestMessage request)
			: this(exception, catchBlock)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			this.Request = request;
			this.RequestContext = request.GetRequestContext();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ExceptionHandling.ExceptionContext" /> class.</summary>
		/// <param name="exception">The caught exception.</param>
		/// <param name="catchBlock">The catch block where the exception was caught.</param>
		/// <param name="request">The request being processed when the exception was caught.</param>
		/// <param name="response">The repsonse being returned when the exception was caught.</param>
		// Token: 0x06000166 RID: 358 RVA: 0x00007674 File Offset: 0x00005874
		public ExceptionContext(Exception exception, ExceptionContextCatchBlock catchBlock, HttpRequestMessage request, HttpResponseMessage response)
			: this(exception, catchBlock)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			this.Request = request;
			this.RequestContext = request.GetRequestContext();
			if (response == null)
			{
				throw new ArgumentNullException("response");
			}
			this.Response = response;
		}

		/// <summary>Gets the caught exception.</summary>
		/// <returns>The caught exception.</returns>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000076C1 File Offset: 0x000058C1
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000076C9 File Offset: 0x000058C9
		public Exception Exception { get; private set; }

		/// <summary>Gets the catch block in which the exception was caught.</summary>
		/// <returns>The catch block in which the exception was caught.</returns>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000076D2 File Offset: 0x000058D2
		// (set) Token: 0x0600016A RID: 362 RVA: 0x000076DA File Offset: 0x000058DA
		public ExceptionContextCatchBlock CatchBlock { get; private set; }

		/// <summary>Gets the request being processed when the exception was caught.</summary>
		/// <returns>The request being processed when the exception was caught.</returns>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000076E3 File Offset: 0x000058E3
		// (set) Token: 0x0600016C RID: 364 RVA: 0x000076EB File Offset: 0x000058EB
		public HttpRequestMessage Request { get; set; }

		/// <summary>Gets the request context in which the exception occurred.</summary>
		/// <returns>The request context in which the exception occurred.</returns>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600016D RID: 365 RVA: 0x000076F4 File Offset: 0x000058F4
		// (set) Token: 0x0600016E RID: 366 RVA: 0x000076FC File Offset: 0x000058FC
		public HttpRequestContext RequestContext { get; set; }

		/// <summary>Gets the controller context in which the exception occurred, if available.</summary>
		/// <returns>The controller context in which the exception occurred, if available.</returns>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00007705 File Offset: 0x00005905
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0000770D File Offset: 0x0000590D
		public HttpControllerContext ControllerContext { get; set; }

		/// <summary>Gets the action context in which the exception occurred, if available.</summary>
		/// <returns>The action context in which the exception occurred, if available.</returns>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00007716 File Offset: 0x00005916
		// (set) Token: 0x06000172 RID: 370 RVA: 0x0000771E File Offset: 0x0000591E
		public HttpActionContext ActionContext { get; set; }

		/// <summary>Gets the response being sent when the exception was caught.</summary>
		/// <returns>The response being sent when the exception was caught.</returns>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00007727 File Offset: 0x00005927
		// (set) Token: 0x06000174 RID: 372 RVA: 0x0000772F File Offset: 0x0000592F
		public HttpResponseMessage Response { get; set; }
	}
}

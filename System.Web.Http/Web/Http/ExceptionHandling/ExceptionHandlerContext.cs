using System;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.ExceptionHandling
{
	/// <summary>Represents the context within which unhandled exception handling occurs.</summary>
	// Token: 0x02000041 RID: 65
	public class ExceptionHandlerContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ExceptionHandling.ExceptionHandlerContext" /> class.</summary>
		/// <param name="exceptionContext">The exception context.</param>
		// Token: 0x0600017A RID: 378 RVA: 0x000077AF File Offset: 0x000059AF
		public ExceptionHandlerContext(ExceptionContext exceptionContext)
		{
			if (exceptionContext == null)
			{
				throw new ArgumentNullException("exceptionContext");
			}
			this._exceptionContext = exceptionContext;
		}

		/// <summary>Gets the exception context providing the exception and related data.</summary>
		/// <returns>The exception context providing the exception and related data.</returns>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600017B RID: 379 RVA: 0x000077CC File Offset: 0x000059CC
		public ExceptionContext ExceptionContext
		{
			get
			{
				return this._exceptionContext;
			}
		}

		/// <summary>Gets or sets the result providing the response message when the exception is handled.</summary>
		/// <returns>The result providing the response message when the exception is handled.</returns>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600017C RID: 380 RVA: 0x000077D4 File Offset: 0x000059D4
		// (set) Token: 0x0600017D RID: 381 RVA: 0x000077DC File Offset: 0x000059DC
		public IHttpActionResult Result { get; set; }

		/// <summary>Gets the caught exception.</summary>
		/// <returns>The caught exception.</returns>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600017E RID: 382 RVA: 0x000077E5 File Offset: 0x000059E5
		public Exception Exception
		{
			get
			{
				return this._exceptionContext.Exception;
			}
		}

		/// <summary>Gets the catch block in which the exception was caught.</summary>
		/// <returns>The catch block in which the exception was caught.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600017F RID: 383 RVA: 0x000077F2 File Offset: 0x000059F2
		public ExceptionContextCatchBlock CatchBlock
		{
			get
			{
				return this._exceptionContext.CatchBlock;
			}
		}

		/// <summary>Gets the request being processed when the exception was caught.</summary>
		/// <returns>The request being processed when the exception was caught.</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000180 RID: 384 RVA: 0x000077FF File Offset: 0x000059FF
		public HttpRequestMessage Request
		{
			get
			{
				return this._exceptionContext.Request;
			}
		}

		/// <summary>Gets the request context in which the exception occurred.</summary>
		/// <returns>The request context in which the exception occurred.</returns>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000780C File Offset: 0x00005A0C
		public HttpRequestContext RequestContext
		{
			get
			{
				return this._exceptionContext.RequestContext;
			}
		}

		// Token: 0x0400008C RID: 140
		private readonly ExceptionContext _exceptionContext;
	}
}

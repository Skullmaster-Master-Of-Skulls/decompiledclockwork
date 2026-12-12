using System;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.ExceptionHandling
{
	/// <summary>Represents the context within which unhandled exception logging occurs.</summary>
	// Token: 0x02000045 RID: 69
	public class ExceptionLoggerContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ExceptionHandling.ExceptionLoggerContext" /> class.</summary>
		/// <param name="exceptionContext">The exception context.</param>
		// Token: 0x0600018E RID: 398 RVA: 0x000079C9 File Offset: 0x00005BC9
		public ExceptionLoggerContext(ExceptionContext exceptionContext)
		{
			if (exceptionContext == null)
			{
				throw new ArgumentNullException("exceptionContext");
			}
			this._exceptionContext = exceptionContext;
		}

		/// <summary>Gets the exception context providing the exception and related data.</summary>
		/// <returns>The exception context providing the exception and related data.</returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600018F RID: 399 RVA: 0x000079E6 File Offset: 0x00005BE6
		public ExceptionContext ExceptionContext
		{
			get
			{
				return this._exceptionContext;
			}
		}

		/// <summary>Gets the caught exception.</summary>
		/// <returns>The caught exception.</returns>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000190 RID: 400 RVA: 0x000079EE File Offset: 0x00005BEE
		public Exception Exception
		{
			get
			{
				return this._exceptionContext.Exception;
			}
		}

		/// <summary>Gets the catch block in which the exception was caught.</summary>
		/// <returns>The catch block in which the exception was caught.</returns>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000191 RID: 401 RVA: 0x000079FB File Offset: 0x00005BFB
		public ExceptionContextCatchBlock CatchBlock
		{
			get
			{
				return this._exceptionContext.CatchBlock;
			}
		}

		/// <summary>Gets the request being processed when the exception was caught.</summary>
		/// <returns>The request being processed when the exception was caught.</returns>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00007A08 File Offset: 0x00005C08
		public HttpRequestMessage Request
		{
			get
			{
				return this._exceptionContext.Request;
			}
		}

		/// <summary>Gets the request context in which the exception occurred.</summary>
		/// <returns>The request context in which the exception occurred.</returns>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00007A15 File Offset: 0x00005C15
		public HttpRequestContext RequestContext
		{
			get
			{
				return this._exceptionContext.RequestContext;
			}
		}

		/// <summary>Gets or sets a value indicating whether the exception can subsequently be handled by an <see cref="T:System.Web.Http.ExceptionHandling.IExceptionHandler" /> to produce a new response message.</summary>
		/// <returns>A value indicating whether the exception can subsequently be handled by an <see cref="T:System.Web.Http.ExceptionHandling.IExceptionHandler" /> to produce a new response message.</returns>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00007A24 File Offset: 0x00005C24
		public bool CallsHandler
		{
			get
			{
				ExceptionContextCatchBlock catchBlock = this._exceptionContext.CatchBlock;
				return catchBlock.CallsHandler;
			}
		}

		// Token: 0x04000092 RID: 146
		private readonly ExceptionContext _exceptionContext;
	}
}

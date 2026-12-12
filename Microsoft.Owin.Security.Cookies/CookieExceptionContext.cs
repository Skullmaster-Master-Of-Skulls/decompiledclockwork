using System;
using Microsoft.Owin.Security.Provider;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Context object passed to the ICookieAuthenticationProvider method Exception.
	/// </summary>    
	// Token: 0x0200000B RID: 11
	public class CookieExceptionContext : BaseContext<CookieAuthenticationOptions>
	{
		/// <summary>
		/// Creates a new instance of the context object.
		/// </summary>
		/// <param name="context">The OWIN request context</param>
		/// <param name="options">The middleware options</param>
		/// <param name="location">The location of the exception</param>
		/// <param name="exception">The exception thrown.</param>
		/// <param name="ticket">The current ticket, if any.</param>
		// Token: 0x0600004C RID: 76 RVA: 0x0000399F File Offset: 0x00001B9F
		public CookieExceptionContext(IOwinContext context, CookieAuthenticationOptions options, CookieExceptionContext.ExceptionLocation location, Exception exception, AuthenticationTicket ticket)
			: base(context, options)
		{
			this.Location = location;
			this.Exception = exception;
			this.Rethrow = true;
			this.Ticket = ticket;
		}

		/// <summary>
		/// The code path the exception occurred in.
		/// </summary>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000039C7 File Offset: 0x00001BC7
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000039CF File Offset: 0x00001BCF
		public CookieExceptionContext.ExceptionLocation Location { get; private set; }

		/// <summary>
		/// The exception thrown.
		/// </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000039D8 File Offset: 0x00001BD8
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000039E0 File Offset: 0x00001BE0
		public Exception Exception { get; private set; }

		/// <summary>
		/// True if the exception should be re-thrown (default), false if it should be suppressed. 
		/// </summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000039E9 File Offset: 0x00001BE9
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000039F1 File Offset: 0x00001BF1
		public bool Rethrow { get; set; }

		/// <summary>
		/// The current authentication ticket, if any.
		/// In the AuthenticateAsync code path, if the given exception is not re-thrown then this ticket
		/// will be returned to the application. The ticket may be replaced if needed.
		/// </summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000039FA File Offset: 0x00001BFA
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003A02 File Offset: 0x00001C02
		public AuthenticationTicket Ticket { get; set; }

		/// <summary>
		/// The code paths where exceptions may be reported.
		/// </summary>
		// Token: 0x0200000C RID: 12
		public enum ExceptionLocation
		{
			/// <summary>
			/// The exception was reported in the AuthenticateAsync code path.
			/// </summary>
			// Token: 0x04000037 RID: 55
			AuthenticateAsync,
			/// <summary>
			/// The exception was reported in the ApplyResponseGrant code path, during sign-in, sign-out, or refresh.
			/// </summary>
			// Token: 0x04000038 RID: 56
			ApplyResponseGrant,
			/// <summary>
			/// The exception was reported in the ApplyResponseChallenge code path, during redirect generation.
			/// </summary>
			// Token: 0x04000039 RID: 57
			ApplyResponseChallenge
		}
	}
}

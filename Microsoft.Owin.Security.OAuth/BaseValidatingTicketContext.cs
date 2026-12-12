using System;
using System.Security.Claims;

namespace Microsoft.Owin.Security.OAuth
{
	/// <summary>
	/// Base class used for certain event contexts
	/// </summary>
	// Token: 0x0200001E RID: 30
	public abstract class BaseValidatingTicketContext<TOptions> : BaseValidatingContext<TOptions>
	{
		/// <summary>
		/// Initializes base class used for certain event contexts
		/// </summary>
		// Token: 0x060000A8 RID: 168 RVA: 0x00006A15 File Offset: 0x00004C15
		protected BaseValidatingTicketContext(IOwinContext context, TOptions options, AuthenticationTicket ticket)
			: base(context, options)
		{
			this.Ticket = ticket;
		}

		/// <summary>
		/// Contains the identity and properties for the application to authenticate. If the Validated method
		/// is invoked with an AuthenticationTicket or ClaimsIdentity argument, that new value is assigned to 
		/// this property in addition to changing IsValidated to true.
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00006A26 File Offset: 0x00004C26
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00006A2E File Offset: 0x00004C2E
		public AuthenticationTicket Ticket { get; private set; }

		/// <summary>
		/// Replaces the ticket information on this context and marks it as as validated by the application. 
		/// IsValidated becomes true and HasError becomes false as a result of calling.
		/// </summary>
		/// <param name="ticket">Assigned to the Ticket property</param>
		/// <returns>True if the validation has taken effect.</returns>
		// Token: 0x060000AB RID: 171 RVA: 0x00006A37 File Offset: 0x00004C37
		public bool Validated(AuthenticationTicket ticket)
		{
			this.Ticket = ticket;
			return this.Validated();
		}

		/// <summary>
		/// Alters the ticket information on this context and marks it as as validated by the application. 
		/// IsValidated becomes true and HasError becomes false as a result of calling.
		/// </summary>
		/// <param name="identity">Assigned to the Ticket.Identity property</param>
		/// <returns>True if the validation has taken effect.</returns>
		// Token: 0x060000AC RID: 172 RVA: 0x00006A48 File Offset: 0x00004C48
		public bool Validated(ClaimsIdentity identity)
		{
			AuthenticationProperties authenticationProperties = ((this.Ticket != null) ? this.Ticket.Properties : new AuthenticationProperties());
			return this.Validated(new AuthenticationTicket(identity, authenticationProperties));
		}
	}
}

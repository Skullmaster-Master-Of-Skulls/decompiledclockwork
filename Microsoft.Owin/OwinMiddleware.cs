using System;
using System.Threading.Tasks;

namespace Microsoft.Owin
{
	/// <summary>
	/// An abstract base class for a standard middleware pattern.
	/// </summary>
	// Token: 0x02000045 RID: 69
	public abstract class OwinMiddleware
	{
		/// <summary>
		/// Instantiates the middleware with an optional pointer to the next component.
		/// </summary>
		/// <param name="next"></param>
		// Token: 0x060001F9 RID: 505 RVA: 0x00006D1F File Offset: 0x00004F1F
		protected OwinMiddleware(OwinMiddleware next)
		{
			this.Next = next;
		}

		/// <summary>
		/// The optional next component.
		/// </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00006D2E File Offset: 0x00004F2E
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00006D36 File Offset: 0x00004F36
		protected OwinMiddleware Next { get; set; }

		/// <summary>
		/// Process an individual request.
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		// Token: 0x060001FC RID: 508
		public abstract Task Invoke(IOwinContext context);
	}
}

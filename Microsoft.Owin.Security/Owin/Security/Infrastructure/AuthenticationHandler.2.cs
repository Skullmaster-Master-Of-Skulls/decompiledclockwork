using System;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security.Infrastructure
{
	/// <summary>
	/// Base class for the per-request work performed by most authentication middleware.
	/// </summary>
	/// <typeparam name="TOptions">Specifies which type for of AuthenticationOptions property</typeparam>
	// Token: 0x0200001C RID: 28
	public abstract class AuthenticationHandler<TOptions> : AuthenticationHandler where TOptions : AuthenticationOptions
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00003A99 File Offset: 0x00001C99
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00003AA1 File Offset: 0x00001CA1
		private protected TOptions Options { protected get; private set; }

		/// <summary>
		/// Initialize is called once per request to contextualize this instance with appropriate state.
		/// </summary>
		/// <param name="options">The original options passed by the application control behavior</param>
		/// <param name="context">The utility object to observe the current request and response</param>
		/// <returns>async completion</returns>
		// Token: 0x06000078 RID: 120 RVA: 0x00003AAA File Offset: 0x00001CAA
		internal Task Initialize(TOptions options, IOwinContext context)
		{
			this.Options = options;
			return base.BaseInitializeAsync(options, context);
		}
	}
}

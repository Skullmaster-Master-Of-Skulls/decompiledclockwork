using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Filters
{
	/// <summary>Defines a filter that performs authentication.</summary>
	// Token: 0x02000073 RID: 115
	public interface IAuthenticationFilter : IFilter
	{
		/// <summary>Authenticates the request.</summary>
		/// <returns>A Task that will perform authentication.</returns>
		/// <param name="context">The authentication context.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		// Token: 0x06000319 RID: 793
		Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken);

		// Token: 0x0600031A RID: 794
		Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken);
	}
}

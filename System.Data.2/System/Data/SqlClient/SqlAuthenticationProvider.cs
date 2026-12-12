using System;
using System.Threading.Tasks;

namespace System.Data.SqlClient
{
	/// <summary>Defines the core behavior of authentication providers and provides a base class for derived classes.</summary>
	// Token: 0x020001D8 RID: 472
	public abstract class SqlAuthenticationProvider
	{
		/// <summary>Gets an authentication provider by method.</summary>
		/// <param name="authenticationMethod">The authentication method.</param>
		/// <returns>The authentication provider or <see langword="null" /> if not found.</returns>
		// Token: 0x06001DF1 RID: 7665 RVA: 0x000D3020 File Offset: 0x000D2420
		public static SqlAuthenticationProvider GetProvider(SqlAuthenticationMethod authenticationMethod)
		{
			return SqlAuthenticationProviderManager.Instance.GetProvider(authenticationMethod);
		}

		/// <summary>Sets an authentication provider by method.</summary>
		/// <param name="authenticationMethod">The authentication method.</param>
		/// <param name="provider">The authentication provider.</param>
		/// <returns>
		///   <see langword="true" /> if the operation succeeded; otherwise, <see langword="false" /> (for example, the existing provider disallows overriding).</returns>
		// Token: 0x06001DF2 RID: 7666 RVA: 0x000D3038 File Offset: 0x000D2438
		public static bool SetProvider(SqlAuthenticationMethod authenticationMethod, SqlAuthenticationProvider provider)
		{
			return SqlAuthenticationProviderManager.Instance.SetProvider(authenticationMethod, provider);
		}

		/// <summary>This method is called immediately before the provider is added to SQL drivers registry.</summary>
		/// <param name="authenticationMethod">The authentication method.</param>
		// Token: 0x06001DF3 RID: 7667 RVA: 0x000D3054 File Offset: 0x000D2454
		public virtual void BeforeLoad(SqlAuthenticationMethod authenticationMethod)
		{
		}

		/// <summary>This method is called immediately before the provider is removed from the SQL drivers registry.</summary>
		/// <param name="authenticationMethod">The authentication method.</param>
		// Token: 0x06001DF4 RID: 7668 RVA: 0x000D3064 File Offset: 0x000D2464
		public virtual void BeforeUnload(SqlAuthenticationMethod authenticationMethod)
		{
		}

		/// <summary>Indicates whether the specified authentication method is supported.</summary>
		/// <param name="authenticationMethod">The authentication method.</param>
		/// <returns>
		///   <see langword="true" /> if the specified authentication method is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001DF5 RID: 7669
		public abstract bool IsSupported(SqlAuthenticationMethod authenticationMethod);

		/// <summary>Acquires a security token from the authority.</summary>
		/// <param name="parameters">The Active Directory authentication parameters passed by the driver to authentication providers.</param>
		/// <returns>Represents an asynchronous operation that returns the AD authentication token.</returns>
		// Token: 0x06001DF6 RID: 7670
		public abstract Task<SqlAuthenticationToken> AcquireTokenAsync(SqlAuthenticationParameters parameters);
	}
}

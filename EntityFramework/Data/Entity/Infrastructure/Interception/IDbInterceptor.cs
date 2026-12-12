using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// This is the base interface for all interfaces that provide interception points for various
	/// different types and operations. For example, see <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />.
	/// Interceptors are registered on the <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterception" /> class.
	/// </summary>
	// Token: 0x02000148 RID: 328
	[SuppressMessage("Microsoft.Design", "CA1040:AvoidEmptyInterfaces")]
	public interface IDbInterceptor
	{
	}
}

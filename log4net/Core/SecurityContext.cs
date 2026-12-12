using System;

namespace log4net.Core
{
	/// <summary>
	/// A SecurityContext used by log4net when interacting with protected resources
	/// </summary>
	/// <remarks>
	/// <para>
	/// A SecurityContext used by log4net when interacting with protected resources
	/// for example with operating system services. This can be used to impersonate
	/// a principal that has been granted privileges on the system resources.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x02000074 RID: 116
	public abstract class SecurityContext
	{
		/// <summary>
		/// Impersonate this SecurityContext
		/// </summary>
		/// <param name="state">State supplied by the caller</param>
		/// <returns>An <see cref="T:System.IDisposable" /> instance that will
		/// revoke the impersonation of this SecurityContext, or <c>null</c></returns>
		/// <remarks>
		/// <para>
		/// Impersonate this security context. Further calls on the current
		/// thread should now be made in the security context provided
		/// by this object. When the <see cref="T:System.IDisposable" /> result 
		/// <see cref="M:System.IDisposable.Dispose" /> method is called the security
		/// context of the thread should be reverted to the state it was in
		/// before <see cref="M:log4net.Core.SecurityContext.Impersonate(System.Object)" /> was called.
		/// </para>
		/// </remarks>
		// Token: 0x06000435 RID: 1077
		public abstract IDisposable Impersonate(object state);
	}
}

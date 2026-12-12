using System;
using log4net.Core;

namespace log4net.Util
{
	/// <summary>
	/// A SecurityContext used when a SecurityContext is not required
	/// </summary>
	/// <remarks>
	/// <para>
	/// The <see cref="T:log4net.Util.NullSecurityContext" /> is a no-op implementation of the
	/// <see cref="T:log4net.Core.SecurityContext" /> base class. It is used where a <see cref="T:log4net.Core.SecurityContext" />
	/// is required but one has not been provided.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200010A RID: 266
	public sealed class NullSecurityContext : SecurityContext
	{
		/// <summary>
		/// Private constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Private constructor for singleton pattern.
		/// </para>
		/// </remarks>
		// Token: 0x060007A8 RID: 1960 RVA: 0x00017C3F File Offset: 0x00015E3F
		private NullSecurityContext()
		{
		}

		/// <summary>
		/// Impersonate this SecurityContext
		/// </summary>
		/// <param name="state">State supplied by the caller</param>
		/// <returns><c>null</c></returns>
		/// <remarks>
		/// <para>
		/// No impersonation is done and <c>null</c> is always returned.
		/// </para>
		/// </remarks>
		// Token: 0x060007A9 RID: 1961 RVA: 0x00017C47 File Offset: 0x00015E47
		public override IDisposable Impersonate(object state)
		{
			return null;
		}

		/// <summary>
		/// Singleton instance of <see cref="T:log4net.Util.NullSecurityContext" />
		/// </summary>
		/// <remarks>
		/// <para>
		/// Singleton instance of <see cref="T:log4net.Util.NullSecurityContext" />
		/// </para>
		/// </remarks>
		// Token: 0x040002D5 RID: 725
		public static readonly NullSecurityContext Instance = new NullSecurityContext();
	}
}

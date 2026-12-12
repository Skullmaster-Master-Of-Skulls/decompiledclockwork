using System;
using System.Data.Entity.Core;
using System.Data.Entity.Internal;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Exception thrown by <see cref="T:System.Data.Entity.DbContext" /> when it was expected that SaveChanges for an entity would
	/// result in a database update but in fact no rows in the database were affected.  This usually indicates
	/// that the database has been concurrently updated such that a concurrency token that was expected to match
	/// did not actually match.
	/// Note that state entries referenced by this exception are not serialized due to security and accesses to
	/// the state entries after serialization will return null.
	/// </summary>
	// Token: 0x02000756 RID: 1878
	[SuppressMessage("Microsoft.Design", "CA1032:ImplementStandardExceptionConstructors", Justification = "SerializeObjectState used instead")]
	[Serializable]
	public class DbUpdateConcurrencyException : DbUpdateException
	{
		// Token: 0x0600551F RID: 21791 RVA: 0x0017293E File Offset: 0x00170B3E
		internal DbUpdateConcurrencyException(InternalContext context, OptimisticConcurrencyException innerException)
			: base(context, innerException, false)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.DbUpdateException" /> class.
		/// </summary>
		// Token: 0x06005520 RID: 21792 RVA: 0x00172949 File Offset: 0x00170B49
		public DbUpdateConcurrencyException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.DbUpdateException" /> class.
		/// </summary>
		/// <param name="message"> The message. </param>
		// Token: 0x06005521 RID: 21793 RVA: 0x00172951 File Offset: 0x00170B51
		public DbUpdateConcurrencyException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.DbUpdateException" /> class.
		/// </summary>
		/// <param name="message"> The message. </param>
		/// <param name="innerException"> The inner exception. </param>
		// Token: 0x06005522 RID: 21794 RVA: 0x0017295A File Offset: 0x00170B5A
		public DbUpdateConcurrencyException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}

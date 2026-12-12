using System;
using System.Runtime.Serialization;

namespace System.Data.Entity.Migrations.Infrastructure
{
	/// <summary>
	/// Thrown when an operation can't be performed because there are existing migrations that have not been applied to the database.
	/// </summary>
	// Token: 0x020002AA RID: 682
	[Serializable]
	public sealed class MigrationsPendingException : MigrationsException
	{
		/// <summary>
		/// Initializes a new instance of the MigrationsPendingException class.
		/// </summary>
		// Token: 0x06001811 RID: 6161 RVA: 0x00079762 File Offset: 0x00077962
		public MigrationsPendingException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the MigrationsPendingException class.
		/// </summary>
		/// <param name="message"> The message that describes the error. </param>
		// Token: 0x06001812 RID: 6162 RVA: 0x0007976A File Offset: 0x0007796A
		public MigrationsPendingException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the MigrationsPendingException class.
		/// </summary>
		/// <param name="message"> The message that describes the error. </param>
		/// <param name="innerException"> The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified. </param>
		// Token: 0x06001813 RID: 6163 RVA: 0x00079773 File Offset: 0x00077973
		public MigrationsPendingException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x0007977D File Offset: 0x0007797D
		private MigrationsPendingException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

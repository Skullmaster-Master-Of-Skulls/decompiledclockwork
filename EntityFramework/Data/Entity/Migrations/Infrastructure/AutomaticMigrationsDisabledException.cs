using System;
using System.Runtime.Serialization;

namespace System.Data.Entity.Migrations.Infrastructure
{
	/// <summary>
	/// Represents an error that occurs when there are pending model changes after applying the last migration and automatic migration is disabled.
	/// </summary>
	// Token: 0x020006F9 RID: 1785
	[Serializable]
	public sealed class AutomaticMigrationsDisabledException : MigrationsException
	{
		/// <summary>
		/// Initializes a new instance of the AutomaticMigrationsDisabledException class.
		/// </summary>
		// Token: 0x0600476F RID: 18287 RVA: 0x001537EB File Offset: 0x001519EB
		public AutomaticMigrationsDisabledException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the AutomaticMigrationsDisabledException class.
		/// </summary>
		/// <param name="message"> The message that describes the error. </param>
		// Token: 0x06004770 RID: 18288 RVA: 0x001537F3 File Offset: 0x001519F3
		public AutomaticMigrationsDisabledException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the MigrationsException class.
		/// </summary>
		/// <param name="message"> The message that describes the error. </param>
		/// <param name="innerException"> The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified. </param>
		// Token: 0x06004771 RID: 18289 RVA: 0x001537FC File Offset: 0x001519FC
		public AutomaticMigrationsDisabledException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06004772 RID: 18290 RVA: 0x00153806 File Offset: 0x00151A06
		private AutomaticMigrationsDisabledException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

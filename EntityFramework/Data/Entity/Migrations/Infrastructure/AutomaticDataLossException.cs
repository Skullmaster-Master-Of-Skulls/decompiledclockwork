using System;
using System.Data.Entity.Utilities;
using System.Runtime.Serialization;

namespace System.Data.Entity.Migrations.Infrastructure
{
	/// <summary>
	/// Represents an error that occurs when an automatic migration would result in data loss.
	/// </summary>
	// Token: 0x020006F8 RID: 1784
	[Serializable]
	public sealed class AutomaticDataLossException : MigrationsException
	{
		/// <summary>
		/// Initializes a new instance of the AutomaticDataLossException class.
		/// </summary>
		// Token: 0x0600476B RID: 18283 RVA: 0x001537BA File Offset: 0x001519BA
		public AutomaticDataLossException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the AutomaticDataLossException class.
		/// </summary>
		/// <param name="message"> The message that describes the error. </param>
		// Token: 0x0600476C RID: 18284 RVA: 0x001537C2 File Offset: 0x001519C2
		public AutomaticDataLossException(string message)
			: base(message)
		{
			Check.NotEmpty(message, "message");
		}

		/// <summary>
		/// Initializes a new instance of the MigrationsException class.
		/// </summary>
		/// <param name="message"> The message that describes the error. </param>
		/// <param name="innerException"> The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified. </param>
		// Token: 0x0600476D RID: 18285 RVA: 0x001537D7 File Offset: 0x001519D7
		public AutomaticDataLossException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600476E RID: 18286 RVA: 0x001537E1 File Offset: 0x001519E1
		private AutomaticDataLossException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

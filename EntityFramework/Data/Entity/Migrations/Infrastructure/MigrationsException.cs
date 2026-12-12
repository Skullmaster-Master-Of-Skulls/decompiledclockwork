using System;
using System.Runtime.Serialization;

namespace System.Data.Entity.Migrations.Infrastructure
{
	/// <summary>
	/// Represents errors that occur inside the Code First Migrations pipeline.
	/// </summary>
	// Token: 0x020002A9 RID: 681
	[Serializable]
	public class MigrationsException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the MigrationsException class.
		/// </summary>
		// Token: 0x0600180D RID: 6157 RVA: 0x0007973D File Offset: 0x0007793D
		public MigrationsException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the MigrationsException class.
		/// </summary>
		/// <param name="message"> The message that describes the error. </param>
		// Token: 0x0600180E RID: 6158 RVA: 0x00079745 File Offset: 0x00077945
		public MigrationsException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the MigrationsException class.
		/// </summary>
		/// <param name="message"> The message that describes the error. </param>
		/// <param name="innerException"> The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified. </param>
		// Token: 0x0600180F RID: 6159 RVA: 0x0007974E File Offset: 0x0007794E
		public MigrationsException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the MigrationsException class with serialized data.
		/// </summary>
		/// <param name="info">
		/// The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.
		/// </param>
		/// <param name="context">
		/// The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.
		/// </param>
		// Token: 0x06001810 RID: 6160 RVA: 0x00079758 File Offset: 0x00077958
		protected MigrationsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

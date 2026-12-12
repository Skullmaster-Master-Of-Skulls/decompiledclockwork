using System;
using System.Data.Entity.Resources;
using System.Runtime.Serialization;

namespace System.Data.Entity.Core
{
	/// <summary>
	/// Provider exception - Used by the entity client.
	/// </summary>
	// Token: 0x02000290 RID: 656
	[Serializable]
	public class EntityException : DataException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.EntityException" /> class.
		/// </summary>
		// Token: 0x06001700 RID: 5888 RVA: 0x00072C36 File Offset: 0x00070E36
		public EntityException()
			: base(Strings.EntityClient_ProviderGeneralError)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.EntityException" /> class.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06001701 RID: 5889 RVA: 0x00072C43 File Offset: 0x00070E43
		public EntityException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.EntityException" /> class.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that caused the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x06001702 RID: 5890 RVA: 0x00072C4C File Offset: 0x00070E4C
		public EntityException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.EntityException" /> class.
		/// </summary>
		/// <param name="info">
		/// The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.
		/// </param>
		/// <param name="context">
		/// The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.
		/// </param>
		// Token: 0x06001703 RID: 5891 RVA: 0x00072C56 File Offset: 0x00070E56
		protected EntityException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

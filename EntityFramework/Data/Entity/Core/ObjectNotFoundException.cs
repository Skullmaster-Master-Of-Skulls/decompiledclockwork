using System;
using System.Runtime.Serialization;

namespace System.Data.Entity.Core
{
	/// <summary>
	/// This exception is thrown when a requested object is not found in the store.
	/// </summary>
	// Token: 0x0200052A RID: 1322
	[Serializable]
	public sealed class ObjectNotFoundException : DataException
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.ObjectNotFoundException" />.
		/// </summary>
		// Token: 0x0600321A RID: 12826 RVA: 0x000EF294 File Offset: 0x000ED494
		public ObjectNotFoundException()
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.ObjectNotFoundException" /> with a specialized error message.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x0600321B RID: 12827 RVA: 0x000EF29C File Offset: 0x000ED49C
		public ObjectNotFoundException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.ObjectNotFoundException" /> class that uses a specified error message and a reference to the inner exception.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x0600321C RID: 12828 RVA: 0x000EF2A5 File Offset: 0x000ED4A5
		public ObjectNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x000EF2AF File Offset: 0x000ED4AF
		private ObjectNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

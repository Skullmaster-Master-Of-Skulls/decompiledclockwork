using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Runtime.Serialization;

namespace System.Data.Entity.Core
{
	/// <summary>
	/// This exception is thrown when a update operation violates the concurrency constraint.
	/// </summary>
	// Token: 0x020005C2 RID: 1474
	[Serializable]
	public sealed class OptimisticConcurrencyException : UpdateException
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.OptimisticConcurrencyException" />.
		/// </summary>
		// Token: 0x06003B05 RID: 15109 RVA: 0x00117D76 File Offset: 0x00115F76
		public OptimisticConcurrencyException()
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.OptimisticConcurrencyException" /> with a specialized error message.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06003B06 RID: 15110 RVA: 0x00117D7E File Offset: 0x00115F7E
		public OptimisticConcurrencyException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.OptimisticConcurrencyException" /> that uses a specified error message and a reference to the inner exception.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x06003B07 RID: 15111 RVA: 0x00117D87 File Offset: 0x00115F87
		public OptimisticConcurrencyException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.OptimisticConcurrencyException" /> that uses a specified error message, a reference to the inner exception, and an enumerable collection of
		/// <see cref="T:System.Data.Entity.Core.Objects.ObjectStateEntry" />
		/// objects.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
		/// <param name="stateEntries">
		/// The enumerable collection of <see cref="T:System.Data.Entity.Core.Objects.ObjectStateEntry" /> objects.
		/// </param>
		// Token: 0x06003B08 RID: 15112 RVA: 0x00117D91 File Offset: 0x00115F91
		public OptimisticConcurrencyException(string message, Exception innerException, IEnumerable<ObjectStateEntry> stateEntries)
			: base(message, innerException, stateEntries)
		{
		}

		// Token: 0x06003B09 RID: 15113 RVA: 0x00117D9C File Offset: 0x00115F9C
		private OptimisticConcurrencyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

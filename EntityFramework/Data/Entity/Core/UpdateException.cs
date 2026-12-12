using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Objects;
using System.Runtime.Serialization;

namespace System.Data.Entity.Core
{
	/// <summary>
	/// Exception during save changes to store
	/// </summary>
	// Token: 0x020005C1 RID: 1473
	[Serializable]
	public class UpdateException : DataException
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.UpdateException" />.
		/// </summary>
		// Token: 0x06003AFF RID: 15103 RVA: 0x00117D21 File Offset: 0x00115F21
		public UpdateException()
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.UpdateException" /> with a specialized error message.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06003B00 RID: 15104 RVA: 0x00117D29 File Offset: 0x00115F29
		public UpdateException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.UpdateException" /> class that uses a specified error message and a reference to the inner exception that is the cause of this exception.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x06003B01 RID: 15105 RVA: 0x00117D32 File Offset: 0x00115F32
		public UpdateException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Core.UpdateException" /> class that uses a specified error message, a reference to the inner exception, and an enumerable collection of
		/// <see cref="T:System.Data.Entity.Core.Objects.ObjectStateEntry" />
		/// objects.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception. </param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
		/// <param name="stateEntries">
		/// The collection of <see cref="T:System.Data.Entity.Core.Objects.ObjectStateEntry" /> objects.
		/// </param>
		// Token: 0x06003B02 RID: 15106 RVA: 0x00117D3C File Offset: 0x00115F3C
		public UpdateException(string message, Exception innerException, IEnumerable<ObjectStateEntry> stateEntries)
			: base(message, innerException)
		{
			List<ObjectStateEntry> list = new List<ObjectStateEntry>(stateEntries);
			this._stateEntries = new ReadOnlyCollection<ObjectStateEntry>(list);
		}

		/// <summary>
		/// Gets the <see cref="T:System.Data.Entity.Core.Objects.ObjectStateEntry" /> objects for this
		/// <see cref="T:System.Data.Entity.Core.UpdateException" />
		/// .
		/// </summary>
		/// <returns>
		/// A collection of <see cref="T:System.Data.Entity.Core.Objects.ObjectStateEntry" /> objects comprised of either a single entity and 0 or more relationships, or 0 entities and 1 or more relationships.
		/// </returns>
		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06003B03 RID: 15107 RVA: 0x00117D64 File Offset: 0x00115F64
		public ReadOnlyCollection<ObjectStateEntry> StateEntries
		{
			get
			{
				return this._stateEntries;
			}
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.UpdateException" /> with serialized data.
		/// </summary>
		/// <param name="info">
		/// The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.
		/// </param>
		/// <param name="context">
		/// The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.
		/// </param>
		// Token: 0x06003B04 RID: 15108 RVA: 0x00117D6C File Offset: 0x00115F6C
		protected UpdateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0400164C RID: 5708
		[NonSerialized]
		private readonly ReadOnlyCollection<ObjectStateEntry> _stateEntries;
	}
}

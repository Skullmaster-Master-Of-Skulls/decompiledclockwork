using System;
using System.Data.Entity.Resources;
using System.Runtime.Serialization;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Thrown when an error occurs committing a <see cref="T:System.Data.Common.DbTransaction" />.
	/// </summary>
	// Token: 0x02000150 RID: 336
	[Serializable]
	public class CommitFailedException : DataException
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Infrastructure.CommitFailedException" />
		/// </summary>
		// Token: 0x06000B01 RID: 2817 RVA: 0x0003782F File Offset: 0x00035A2F
		public CommitFailedException()
			: base(Strings.CommitFailed)
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Infrastructure.CommitFailedException" />
		/// </summary>
		/// <param name="message"> The exception message. </param>
		// Token: 0x06000B02 RID: 2818 RVA: 0x0003783C File Offset: 0x00035A3C
		public CommitFailedException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Infrastructure.CommitFailedException" />
		/// </summary>
		/// <param name="message"> The exception message. </param>
		/// <param name="innerException"> The inner exception. </param>
		// Token: 0x06000B03 RID: 2819 RVA: 0x00037845 File Offset: 0x00035A45
		public CommitFailedException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.CommitFailedException" /> class.
		/// </summary>
		/// <param name="info">The data necessary to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000B04 RID: 2820 RVA: 0x0003784F File Offset: 0x00035A4F
		protected CommitFailedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

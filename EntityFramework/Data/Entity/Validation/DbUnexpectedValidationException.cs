using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;

namespace System.Data.Entity.Validation
{
	/// <summary>
	/// Exception thrown from <see cref="M:System.Data.Entity.DbContext.GetValidationErrors" /> when an exception is thrown from the validation
	/// code.
	/// </summary>
	// Token: 0x02000833 RID: 2099
	[Serializable]
	public class DbUnexpectedValidationException : DataException
	{
		/// <summary>
		/// Initializes a new instance of DbUnexpectedValidationException.
		/// </summary>
		// Token: 0x06005DEC RID: 24044 RVA: 0x00195C4F File Offset: 0x00193E4F
		public DbUnexpectedValidationException()
		{
		}

		/// <summary>
		/// Initializes a new instance of DbUnexpectedValidationException.
		/// </summary>
		/// <param name="message"> The exception message. </param>
		// Token: 0x06005DED RID: 24045 RVA: 0x00195C57 File Offset: 0x00193E57
		public DbUnexpectedValidationException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of DbUnexpectedValidationException.
		/// </summary>
		/// <param name="message"> The exception message. </param>
		/// <param name="innerException"> The inner exception. </param>
		// Token: 0x06005DEE RID: 24046 RVA: 0x00195C60 File Offset: 0x00193E60
		public DbUnexpectedValidationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of DbUnexpectedValidationException with the specified serialization info and
		/// context.
		/// </summary>
		/// <param name="info"> The serialization info. </param>
		/// <param name="context"> The streaming context. </param>
		// Token: 0x06005DEF RID: 24047 RVA: 0x00195C6A File Offset: 0x00193E6A
		[ExcludeFromCodeCoverage]
		protected DbUnexpectedValidationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

using System;
using System.Runtime.Serialization;

namespace NLog.Conditions
{
	/// <summary>
	/// Exception during parsing of condition expression.
	/// </summary>
	// Token: 0x02000038 RID: 56
	[Serializable]
	public class ConditionParseException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionParseException" /> class.
		/// </summary>
		// Token: 0x060000F1 RID: 241 RVA: 0x00003A68 File Offset: 0x00001C68
		public ConditionParseException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionParseException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x060000F2 RID: 242 RVA: 0x00003A70 File Offset: 0x00001C70
		public ConditionParseException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionParseException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x060000F3 RID: 243 RVA: 0x00003A79 File Offset: 0x00001C79
		public ConditionParseException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Conditions.ConditionParseException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// The <paramref name="info" /> parameter is null.
		/// </exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">
		/// The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
		/// </exception>
		// Token: 0x060000F4 RID: 244 RVA: 0x00003A83 File Offset: 0x00001C83
		protected ConditionParseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

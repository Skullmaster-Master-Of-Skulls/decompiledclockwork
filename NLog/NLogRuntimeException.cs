using System;
using System.Runtime.Serialization;
using JetBrains.Annotations;

namespace NLog
{
	/// <summary>
	/// Exception thrown during log event processing.
	/// </summary>
	// Token: 0x02000142 RID: 322
	[Serializable]
	public class NLogRuntimeException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		// Token: 0x06000B4F RID: 2895 RVA: 0x00019D36 File Offset: 0x00017F36
		public NLogRuntimeException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x06000B50 RID: 2896 RVA: 0x00019D3E File Offset: 0x00017F3E
		public NLogRuntimeException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="messageParameters">Parameters for the message</param>
		// Token: 0x06000B51 RID: 2897 RVA: 0x00019D47 File Offset: 0x00017F47
		[StringFormatMethod("message")]
		public NLogRuntimeException(string message, params object[] messageParameters)
			: base(string.Format(message, messageParameters))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06000B52 RID: 2898 RVA: 0x00019D56 File Offset: 0x00017F56
		public NLogRuntimeException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// The <paramref name="info" /> parameter is null.
		/// </exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">
		/// The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
		/// </exception>
		// Token: 0x06000B53 RID: 2899 RVA: 0x00019D60 File Offset: 0x00017F60
		protected NLogRuntimeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

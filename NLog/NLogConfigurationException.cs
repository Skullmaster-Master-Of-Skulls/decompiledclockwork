using System;
using System.Runtime.Serialization;
using JetBrains.Annotations;

namespace NLog
{
	/// <summary>
	/// Exception thrown during NLog configuration.
	/// </summary>
	// Token: 0x02000141 RID: 321
	[Serializable]
	public class NLogConfigurationException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogConfigurationException" /> class.
		/// </summary>
		// Token: 0x06000B4A RID: 2890 RVA: 0x00019D02 File Offset: 0x00017F02
		public NLogConfigurationException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogConfigurationException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x06000B4B RID: 2891 RVA: 0x00019D0A File Offset: 0x00017F0A
		public NLogConfigurationException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogRuntimeException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="messageParameters">Parameters for the message</param>
		// Token: 0x06000B4C RID: 2892 RVA: 0x00019D13 File Offset: 0x00017F13
		[StringFormatMethod("message")]
		public NLogConfigurationException(string message, params object[] messageParameters)
			: base(string.Format(message, messageParameters))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogConfigurationException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06000B4D RID: 2893 RVA: 0x00019D22 File Offset: 0x00017F22
		public NLogConfigurationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.NLogConfigurationException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// The <paramref name="info" /> parameter is null.
		/// </exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">
		/// The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
		/// </exception>
		// Token: 0x06000B4E RID: 2894 RVA: 0x00019D2C File Offset: 0x00017F2C
		protected NLogConfigurationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

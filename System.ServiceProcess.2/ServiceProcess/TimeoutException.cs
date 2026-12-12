using System;
using System.Runtime.Serialization;

namespace System.ServiceProcess
{
	/// <summary>The exception that is thrown when a specified timeout has expired.</summary>
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class TimeoutException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.TimeoutException" /> class with no message text.</summary>
		// Token: 0x060000E1 RID: 225 RVA: 0x00006030 File Offset: 0x00004230
		public TimeoutException()
		{
			base.HResult = -2146232058;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.TimeoutException" /> class with the specified message text.</summary>
		/// <param name="message">Text that describes the type or source of the exception.</param>
		// Token: 0x060000E2 RID: 226 RVA: 0x00006043 File Offset: 0x00004243
		public TimeoutException(string message)
			: base(message)
		{
			base.HResult = -2146232058;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.TimeoutException" /> class with the specified message text and inner exception.</summary>
		/// <param name="message">Text that describes the type or source of the exception.</param>
		/// <param name="innerException">The exception that caused the current exception.</param>
		// Token: 0x060000E3 RID: 227 RVA: 0x00006057 File Offset: 0x00004257
		public TimeoutException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232058;
		}

		/// <summary>Initializes a new instace of the <see cref="T:System.ServiceProcess.TimeoutException" /> class with the specified serialization information and context.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is <see langword="null" /> or <see cref="P:System.Exception.HResult" /> is zero (0).</exception>
		// Token: 0x060000E4 RID: 228 RVA: 0x0000606C File Offset: 0x0000426C
		protected TimeoutException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

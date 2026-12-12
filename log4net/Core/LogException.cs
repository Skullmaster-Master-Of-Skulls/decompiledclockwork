using System;
using System.Runtime.Serialization;

namespace log4net.Core
{
	/// <summary>
	/// Exception base type for log4net.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This type extends <see cref="T:System.ApplicationException" />. It
	/// does not add any new functionality but does differentiate the
	/// type of exception being thrown.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000024 RID: 36
	[Serializable]
	public class LogException : ApplicationException
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LogException" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x0600016D RID: 365 RVA: 0x000055E8 File Offset: 0x000037E8
		public LogException()
		{
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="message">A message to include with the exception.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LogException" /> class with
		/// the specified message.
		/// </para>
		/// </remarks>
		// Token: 0x0600016E RID: 366 RVA: 0x000055F0 File Offset: 0x000037F0
		public LogException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="message">A message to include with the exception.</param>
		/// <param name="innerException">A nested exception to include.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LogException" /> class
		/// with the specified message and inner exception.
		/// </para>
		/// </remarks>
		// Token: 0x0600016F RID: 367 RVA: 0x000055F9 File Offset: 0x000037F9
		public LogException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Serialization constructor
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LogException" /> class 
		/// with serialized data.
		/// </para>
		/// </remarks>
		// Token: 0x06000170 RID: 368 RVA: 0x00005603 File Offset: 0x00003803
		protected LogException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

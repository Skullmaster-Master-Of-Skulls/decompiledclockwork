using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.Tar
{
	/// <summary>
	/// This exception is used to indicate that there is a problem
	/// with a TAR archive header.
	/// </summary>
	// Token: 0x02000040 RID: 64
	[Serializable]
	public class InvalidHeaderException : TarException
	{
		/// <summary>
		/// Deserialization constructor 
		/// </summary>
		/// <param name="information"><see cref="T:System.Runtime.Serialization.SerializationInfo" /> for this constructor</param>
		/// <param name="context"><see cref="T:System.Runtime.Serialization.StreamingContext" /> for this constructor</param>
		// Token: 0x060002C1 RID: 705 RVA: 0x0000FFA6 File Offset: 0x0000EFA6
		protected InvalidHeaderException(SerializationInfo information, StreamingContext context)
			: base(information, context)
		{
		}

		/// <summary>
		/// Initialise a new instance of the InvalidHeaderException class.
		/// </summary>
		// Token: 0x060002C2 RID: 706 RVA: 0x0000FFB0 File Offset: 0x0000EFB0
		public InvalidHeaderException()
		{
		}

		/// <summary>
		/// Initialises a new instance of the InvalidHeaderException class with a specified message.
		/// </summary>
		/// <param name="message">Message describing the exception cause.</param>
		// Token: 0x060002C3 RID: 707 RVA: 0x0000FFB8 File Offset: 0x0000EFB8
		public InvalidHeaderException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initialise a new instance of InvalidHeaderException
		/// </summary>
		/// <param name="message">Message describing the problem.</param>
		/// <param name="exception">The exception that is the cause of the current exception.</param>
		// Token: 0x060002C4 RID: 708 RVA: 0x0000FFC1 File Offset: 0x0000EFC1
		public InvalidHeaderException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}

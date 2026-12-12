using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// Represents exception conditions specific to Zip archive handling
	/// </summary>
	// Token: 0x02000034 RID: 52
	[Serializable]
	public class ZipException : SharpZipBaseException
	{
		/// <summary>
		/// Deserialization constructor 
		/// </summary>
		/// <param name="info"><see cref="T:System.Runtime.Serialization.SerializationInfo" /> for this constructor</param>
		/// <param name="context"><see cref="T:System.Runtime.Serialization.StreamingContext" /> for this constructor</param>
		// Token: 0x060001C8 RID: 456 RVA: 0x00009F11 File Offset: 0x00008F11
		protected ZipException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Initializes a new instance of the ZipException class.
		/// </summary>
		// Token: 0x060001C9 RID: 457 RVA: 0x00009F1B File Offset: 0x00008F1B
		public ZipException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the ZipException class with a specified error message.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x060001CA RID: 458 RVA: 0x00009F23 File Offset: 0x00008F23
		public ZipException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initialise a new instance of ZipException.
		/// </summary>
		/// <param name="message">A message describing the error.</param>
		/// <param name="exception">The exception that is the cause of the current exception.</param>
		// Token: 0x060001CB RID: 459 RVA: 0x00009F2C File Offset: 0x00008F2C
		public ZipException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}

using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.Tar
{
	/// <summary>
	/// TarExceptions are used for exceptions specific to tar classes and code.	
	/// </summary>
	// Token: 0x0200003F RID: 63
	[Serializable]
	public class TarException : SharpZipBaseException
	{
		/// <summary>
		/// Deserialization constructor 
		/// </summary>
		/// <param name="info"><see cref="T:System.Runtime.Serialization.SerializationInfo" /> for this constructor</param>
		/// <param name="context"><see cref="T:System.Runtime.Serialization.StreamingContext" /> for this constructor</param>
		// Token: 0x060002BD RID: 701 RVA: 0x0000FF81 File Offset: 0x0000EF81
		protected TarException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Initialises a new instance of the TarException class.
		/// </summary>
		// Token: 0x060002BE RID: 702 RVA: 0x0000FF8B File Offset: 0x0000EF8B
		public TarException()
		{
		}

		/// <summary>
		/// Initialises a new instance of the TarException class with a specified message.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x060002BF RID: 703 RVA: 0x0000FF93 File Offset: 0x0000EF93
		public TarException(string message)
			: base(message)
		{
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="message">A message describing the error.</param>
		/// <param name="exception">The exception that is the cause of the current exception.</param>
		// Token: 0x060002C0 RID: 704 RVA: 0x0000FF9C File Offset: 0x0000EF9C
		public TarException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}

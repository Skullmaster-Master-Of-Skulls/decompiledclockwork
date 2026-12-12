using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib
{
	/// <summary>
	/// SharpZipBaseException is the base exception class for the SharpZipLibrary.
	/// All library exceptions are derived from this.
	/// </summary>
	/// <remarks>NOTE: Not all exceptions thrown will be derived from this class.
	/// A variety of other exceptions are possible for example <see cref="T:System.ArgumentNullException"></see></remarks>
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class SharpZipBaseException : ApplicationException
	{
		/// <summary>
		/// Deserialization constructor 
		/// </summary>
		/// <param name="info"><see cref="T:System.Runtime.Serialization.SerializationInfo" /> for this constructor</param>
		/// <param name="context"><see cref="T:System.Runtime.Serialization.StreamingContext" /> for this constructor</param>
		// Token: 0x060001C4 RID: 452 RVA: 0x00009EEC File Offset: 0x00008EEC
		protected SharpZipBaseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Initializes a new instance of the SharpZipBaseException class.
		/// </summary>
		// Token: 0x060001C5 RID: 453 RVA: 0x00009EF6 File Offset: 0x00008EF6
		public SharpZipBaseException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the SharpZipBaseException class with a specified error message.
		/// </summary>
		/// <param name="message">A message describing the exception.</param>
		// Token: 0x060001C6 RID: 454 RVA: 0x00009EFE File Offset: 0x00008EFE
		public SharpZipBaseException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the SharpZipBaseException class with a specified
		/// error message and a reference to the inner exception that is the cause of this exception.
		/// </summary>
		/// <param name="message">A message describing the exception.</param>
		/// <param name="innerException">The inner exception</param>
		// Token: 0x060001C7 RID: 455 RVA: 0x00009F07 File Offset: 0x00008F07
		public SharpZipBaseException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}

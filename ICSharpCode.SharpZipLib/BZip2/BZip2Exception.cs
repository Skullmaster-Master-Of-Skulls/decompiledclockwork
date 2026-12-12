using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.BZip2
{
	/// <summary>
	/// BZip2Exception represents exceptions specific to Bzip2 algorithm
	/// </summary>
	// Token: 0x02000055 RID: 85
	[Serializable]
	public class BZip2Exception : SharpZipBaseException
	{
		/// <summary>
		/// Deserialization constructor 
		/// </summary>
		/// <param name="info"><see cref="T:System.Runtime.Serialization.SerializationInfo" /> for this constructor</param>
		/// <param name="context"><see cref="T:System.Runtime.Serialization.StreamingContext" /> for this constructor</param>
		// Token: 0x060003AF RID: 943 RVA: 0x00015456 File Offset: 0x00014456
		protected BZip2Exception(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Initialise a new instance of BZip2Exception.
		/// </summary>
		// Token: 0x060003B0 RID: 944 RVA: 0x00015460 File Offset: 0x00014460
		public BZip2Exception()
		{
		}

		/// <summary>
		/// Initialise a new instance of BZip2Exception with its message set to message.
		/// </summary>
		/// <param name="message">The message describing the error.</param>
		// Token: 0x060003B1 RID: 945 RVA: 0x00015468 File Offset: 0x00014468
		public BZip2Exception(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initialise an instance of BZip2Exception
		/// </summary>
		/// <param name="message">A message describing the error.</param>
		/// <param name="exception">The exception that is the cause of the current exception.</param>
		// Token: 0x060003B2 RID: 946 RVA: 0x00015471 File Offset: 0x00014471
		public BZip2Exception(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}

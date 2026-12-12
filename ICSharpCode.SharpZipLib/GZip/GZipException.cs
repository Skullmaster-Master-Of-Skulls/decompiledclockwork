using System;
using System.Runtime.Serialization;

namespace ICSharpCode.SharpZipLib.GZip
{
	/// <summary>
	/// GZipException represents a Gzip specific exception	
	/// </summary>
	// Token: 0x02000054 RID: 84
	[Serializable]
	public class GZipException : SharpZipBaseException
	{
		/// <summary>
		/// Deserialization constructor 
		/// </summary>
		/// <param name="info"><see cref="T:System.Runtime.Serialization.SerializationInfo" /> for this constructor</param>
		/// <param name="context"><see cref="T:System.Runtime.Serialization.StreamingContext" /> for this constructor</param>
		// Token: 0x060003AB RID: 939 RVA: 0x00015431 File Offset: 0x00014431
		protected GZipException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Initialise a new instance of GZipException
		/// </summary>
		// Token: 0x060003AC RID: 940 RVA: 0x0001543B File Offset: 0x0001443B
		public GZipException()
		{
		}

		/// <summary>
		/// Initialise a new instance of GZipException with its message string.
		/// </summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		// Token: 0x060003AD RID: 941 RVA: 0x00015443 File Offset: 0x00014443
		public GZipException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initialise a new instance of <see cref="T:ICSharpCode.SharpZipLib.GZip.GZipException"></see>.
		/// </summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> that caused this exception.</param>
		// Token: 0x060003AE RID: 942 RVA: 0x0001544C File Offset: 0x0001444C
		public GZipException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}

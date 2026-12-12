using System;
using System.Runtime.Serialization;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// The exception that is thrown when SCP error occurred.
	/// </summary>
	// Token: 0x020000F2 RID: 242
	[Serializable]
	public class ProxyException : SshException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.ScpException" /> class.
		/// </summary>
		// Token: 0x06000A8B RID: 2699 RVA: 0x0002417D File Offset: 0x0002237D
		public ProxyException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.ScpException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x06000A8C RID: 2700 RVA: 0x00024185 File Offset: 0x00022385
		public ProxyException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.ScpException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06000A8D RID: 2701 RVA: 0x0002418E File Offset: 0x0002238E
		public ProxyException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.ProxyException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <c>null</c>.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is <c>null</c> or <see cref="P:System.Exception.HResult" /> is zero (0).</exception>
		// Token: 0x06000A8E RID: 2702 RVA: 0x00024198 File Offset: 0x00022398
		protected ProxyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

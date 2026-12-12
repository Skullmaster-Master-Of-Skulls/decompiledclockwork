using System;
using System.Runtime.Serialization;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// The exception that is thrown when there is something wrong with the server capabilities.
	/// </summary>
	// Token: 0x020000F6 RID: 246
	[Serializable]
	public class NetConfServerException : SshException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.NetConfServerException" /> class.
		/// </summary>
		// Token: 0x06000AAF RID: 2735 RVA: 0x0002417D File Offset: 0x0002237D
		public NetConfServerException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.NetConfServerException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x06000AB0 RID: 2736 RVA: 0x00024185 File Offset: 0x00022385
		public NetConfServerException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.NetConfServerException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06000AB1 RID: 2737 RVA: 0x0002418E File Offset: 0x0002238E
		public NetConfServerException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshAuthenticationException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <c>null</c>.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is <c>null</c> or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
		// Token: 0x06000AB2 RID: 2738 RVA: 0x00024198 File Offset: 0x00022398
		protected NetConfServerException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

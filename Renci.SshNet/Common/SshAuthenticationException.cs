using System;
using System.Runtime.Serialization;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// The exception that is thrown when authentication failed.
	/// </summary>
	// Token: 0x02000101 RID: 257
	[Serializable]
	public class SshAuthenticationException : SshException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshAuthenticationException" /> class.
		/// </summary>
		// Token: 0x06000AF3 RID: 2803 RVA: 0x0002417D File Offset: 0x0002237D
		public SshAuthenticationException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshAuthenticationException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x06000AF4 RID: 2804 RVA: 0x00024185 File Offset: 0x00022385
		public SshAuthenticationException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshAuthenticationException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06000AF5 RID: 2805 RVA: 0x0002418E File Offset: 0x0002238E
		public SshAuthenticationException(string message, Exception innerException)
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
		// Token: 0x06000AF6 RID: 2806 RVA: 0x00024198 File Offset: 0x00022398
		protected SshAuthenticationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

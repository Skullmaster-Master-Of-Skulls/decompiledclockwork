using System;
using System.Runtime.Serialization;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// The exception that is thrown when pass phrase for key file is empty or null
	/// </summary>
	// Token: 0x02000106 RID: 262
	[Serializable]
	public class SshPassPhraseNullOrEmptyException : SshException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshPassPhraseNullOrEmptyException" /> class.
		/// </summary>
		// Token: 0x06000B2E RID: 2862 RVA: 0x0002417D File Offset: 0x0002237D
		public SshPassPhraseNullOrEmptyException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshPassPhraseNullOrEmptyException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x06000B2F RID: 2863 RVA: 0x00024185 File Offset: 0x00022385
		public SshPassPhraseNullOrEmptyException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshPassPhraseNullOrEmptyException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06000B30 RID: 2864 RVA: 0x0002418E File Offset: 0x0002238E
		public SshPassPhraseNullOrEmptyException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshPassPhraseNullOrEmptyException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <c>null</c>.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is <c>null</c> or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
		// Token: 0x06000B31 RID: 2865 RVA: 0x00024198 File Offset: 0x00022398
		protected SshPassPhraseNullOrEmptyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

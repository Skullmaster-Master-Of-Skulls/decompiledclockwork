using System;
using System.Runtime.Serialization;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// The exception that is thrown when SSH exception occurs.
	/// </summary>
	// Token: 0x02000104 RID: 260
	[Serializable]
	public class SshException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshException" /> class.
		/// </summary>
		// Token: 0x06000B26 RID: 2854 RVA: 0x00025206 File Offset: 0x00023406
		public SshException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x06000B27 RID: 2855 RVA: 0x0002520E File Offset: 0x0002340E
		public SshException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="inner">The inner.</param>
		// Token: 0x06000B28 RID: 2856 RVA: 0x00025217 File Offset: 0x00023417
		public SshException(string message, Exception inner)
			: base(message, inner)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <c>null</c>.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is <c>null</c> or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
		// Token: 0x06000B29 RID: 2857 RVA: 0x00025221 File Offset: 0x00023421
		protected SshException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

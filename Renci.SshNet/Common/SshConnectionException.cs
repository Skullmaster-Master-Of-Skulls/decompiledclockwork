using System;
using System.Runtime.Serialization;
using Renci.SshNet.Messages.Transport;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// The exception that is thrown when connection was terminated.
	/// </summary>
	// Token: 0x02000102 RID: 258
	[Serializable]
	public class SshConnectionException : SshException
	{
		/// <summary>
		/// Gets the disconnect reason if provided by the server or client. Otherwise None.
		/// </summary>
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00024DE0 File Offset: 0x00022FE0
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x00024DE8 File Offset: 0x00022FE8
		public DisconnectReason DisconnectReason { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshConnectionException" /> class.
		/// </summary>
		// Token: 0x06000AF9 RID: 2809 RVA: 0x0002417D File Offset: 0x0002237D
		public SshConnectionException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshConnectionException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x06000AFA RID: 2810 RVA: 0x00024DF1 File Offset: 0x00022FF1
		public SshConnectionException(string message)
			: base(message)
		{
			this.DisconnectReason = DisconnectReason.None;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshConnectionException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="disconnectReasonCode">The disconnect reason code.</param>
		// Token: 0x06000AFB RID: 2811 RVA: 0x00024E01 File Offset: 0x00023001
		public SshConnectionException(string message, DisconnectReason disconnectReasonCode)
			: base(message)
		{
			this.DisconnectReason = disconnectReasonCode;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshConnectionException" /> class.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="disconnectReasonCode">The disconnect reason code.</param>
		/// <param name="inner">The inner.</param>
		// Token: 0x06000AFC RID: 2812 RVA: 0x00024E11 File Offset: 0x00023011
		public SshConnectionException(string message, DisconnectReason disconnectReasonCode, Exception inner)
			: base(message, inner)
		{
			this.DisconnectReason = disconnectReasonCode;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshConnectionException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <c>null</c>.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is <c>null</c> or <see cref="P:System.Exception.HResult" /> is zero (0). </exception>
		// Token: 0x06000AFD RID: 2813 RVA: 0x00024198 File Offset: 0x00022398
		protected SshConnectionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}

using System;
using System.Runtime.Serialization;

namespace MailBee
{
	/// <summary>
	/// The exception that is thrown if an attempt to resolve the remote host name through the call
	/// of <see cref="T:System.Net.Dns" /> class methods failed.
	/// </summary>
	/// <remarks>When this exception is thrown, <see cref="P:System.Exception.InnerException" /> property always
	/// contains the original exception thrown by <see cref="T:System.Net.Dns" /> class.</remarks>
	// Token: 0x02000045 RID: 69
	[Serializable]
	public class MailBeeGetRemoteHostNameException : MailBeeGetHostNameException
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x00008059 File Offset: 0x00007059
		internal MailBeeGetRemoteHostNameException(int A_0, Exception A_1, string A_2, TopLevelProtocolType A_3)
			: base(A_0, A_1)
		{
			this.m_hostName = A_2;
			this.m_hostProtocol = A_3;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00008072 File Offset: 0x00007072
		protected MailBeeGetRemoteHostNameException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Gets the host name which was not resolved.
		/// </summary>
		/// <value>A string containing the host name which was not resolved.</value>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000807C File Offset: 0x0000707C
		public string HostName
		{
			get
			{
				return this.m_hostName;
			}
		}

		/// <summary>
		/// Gets the type of application-level protocol for which the connection with this host
		/// would be used if it was established. 
		/// </summary>
		/// <value>Application-level protocol which was planned to be used if the connection
		/// with the host was established.</value>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00008084 File Offset: 0x00007084
		public TopLevelProtocolType HostProtocol
		{
			get
			{
				return this.m_hostProtocol;
			}
		}

		// Token: 0x04000161 RID: 353
		private string m_hostName;

		// Token: 0x04000162 RID: 354
		private TopLevelProtocolType m_hostProtocol;
	}
}

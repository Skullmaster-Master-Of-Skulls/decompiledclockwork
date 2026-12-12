using System;
using System.Runtime.Serialization;

namespace System.Net.Sockets
{
	/// <summary>Encapsulates the information that is necessary to duplicate a <see cref="T:System.Net.Sockets.Socket" />.</summary>
	// Token: 0x02000375 RID: 885
	[Serializable]
	public struct SocketInformation
	{
		/// <summary>Gets or sets the protocol information for a <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>An array of type <see cref="T:System.Byte" />.</returns>
		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06002006 RID: 8198 RVA: 0x00095D0A File Offset: 0x00093F0A
		// (set) Token: 0x06002007 RID: 8199 RVA: 0x00095D12 File Offset: 0x00093F12
		public byte[] ProtocolInformation
		{
			get
			{
				return this.protocolInformation;
			}
			set
			{
				this.protocolInformation = value;
			}
		}

		/// <summary>Gets or sets the options for a <see cref="T:System.Net.Sockets.Socket" />.</summary>
		/// <returns>A <see cref="T:System.Net.Sockets.SocketInformationOptions" /> instance.</returns>
		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06002008 RID: 8200 RVA: 0x00095D1B File Offset: 0x00093F1B
		// (set) Token: 0x06002009 RID: 8201 RVA: 0x00095D23 File Offset: 0x00093F23
		public SocketInformationOptions Options
		{
			get
			{
				return this.options;
			}
			set
			{
				this.options = value;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x0600200A RID: 8202 RVA: 0x00095D2C File Offset: 0x00093F2C
		// (set) Token: 0x0600200B RID: 8203 RVA: 0x00095D39 File Offset: 0x00093F39
		internal bool IsNonBlocking
		{
			get
			{
				return (this.options & SocketInformationOptions.NonBlocking) > (SocketInformationOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= SocketInformationOptions.NonBlocking;
					return;
				}
				this.options &= ~SocketInformationOptions.NonBlocking;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x00095D5C File Offset: 0x00093F5C
		// (set) Token: 0x0600200D RID: 8205 RVA: 0x00095D69 File Offset: 0x00093F69
		internal bool IsConnected
		{
			get
			{
				return (this.options & SocketInformationOptions.Connected) > (SocketInformationOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= SocketInformationOptions.Connected;
					return;
				}
				this.options &= ~SocketInformationOptions.Connected;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x0600200E RID: 8206 RVA: 0x00095D8C File Offset: 0x00093F8C
		// (set) Token: 0x0600200F RID: 8207 RVA: 0x00095D99 File Offset: 0x00093F99
		internal bool IsListening
		{
			get
			{
				return (this.options & SocketInformationOptions.Listening) > (SocketInformationOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= SocketInformationOptions.Listening;
					return;
				}
				this.options &= ~SocketInformationOptions.Listening;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06002010 RID: 8208 RVA: 0x00095DBC File Offset: 0x00093FBC
		// (set) Token: 0x06002011 RID: 8209 RVA: 0x00095DC9 File Offset: 0x00093FC9
		internal bool UseOnlyOverlappedIO
		{
			get
			{
				return (this.options & SocketInformationOptions.UseOnlyOverlappedIO) > (SocketInformationOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= SocketInformationOptions.UseOnlyOverlappedIO;
					return;
				}
				this.options &= ~SocketInformationOptions.UseOnlyOverlappedIO;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06002012 RID: 8210 RVA: 0x00095DEC File Offset: 0x00093FEC
		// (set) Token: 0x06002013 RID: 8211 RVA: 0x00095DF4 File Offset: 0x00093FF4
		internal EndPoint RemoteEndPoint
		{
			get
			{
				return this.remoteEndPoint;
			}
			set
			{
				this.remoteEndPoint = value;
			}
		}

		// Token: 0x04001E1A RID: 7706
		private byte[] protocolInformation;

		// Token: 0x04001E1B RID: 7707
		private SocketInformationOptions options;

		// Token: 0x04001E1C RID: 7708
		[OptionalField]
		private EndPoint remoteEndPoint;
	}
}

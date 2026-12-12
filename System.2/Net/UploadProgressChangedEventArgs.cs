using System;
using System.ComponentModel;

namespace System.Net
{
	/// <summary>Provides data for the <see cref="E:System.Net.WebClient.UploadProgressChanged" /> event of a <see cref="T:System.Net.WebClient" />.</summary>
	// Token: 0x0200017C RID: 380
	public class UploadProgressChangedEventArgs : ProgressChangedEventArgs
	{
		// Token: 0x06000DFD RID: 3581 RVA: 0x000497FD File Offset: 0x000479FD
		internal UploadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesSent, long totalBytesToSend, long bytesReceived, long totalBytesToReceive)
			: base(progressPercentage, userToken)
		{
			this.m_BytesReceived = bytesReceived;
			this.m_TotalBytesToReceive = totalBytesToReceive;
			this.m_BytesSent = bytesSent;
			this.m_TotalBytesToSend = totalBytesToSend;
		}

		/// <summary>Gets the number of bytes received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes received.</returns>
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x00049826 File Offset: 0x00047A26
		public long BytesReceived
		{
			get
			{
				return this.m_BytesReceived;
			}
		}

		/// <summary>Gets the total number of bytes in a <see cref="T:System.Net.WebClient" /> data upload operation.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes that will be received.</returns>
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0004982E File Offset: 0x00047A2E
		public long TotalBytesToReceive
		{
			get
			{
				return this.m_TotalBytesToReceive;
			}
		}

		/// <summary>Gets the number of bytes sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes sent.</returns>
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00049836 File Offset: 0x00047A36
		public long BytesSent
		{
			get
			{
				return this.m_BytesSent;
			}
		}

		/// <summary>Gets the total number of bytes to send.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes that will be sent.</returns>
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0004983E File Offset: 0x00047A3E
		public long TotalBytesToSend
		{
			get
			{
				return this.m_TotalBytesToSend;
			}
		}

		// Token: 0x0400120D RID: 4621
		private long m_BytesReceived;

		// Token: 0x0400120E RID: 4622
		private long m_TotalBytesToReceive;

		// Token: 0x0400120F RID: 4623
		private long m_BytesSent;

		// Token: 0x04001210 RID: 4624
		private long m_TotalBytesToSend;
	}
}

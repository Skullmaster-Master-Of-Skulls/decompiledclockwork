using System;
using System.ComponentModel;

namespace System.Net.Security
{
	// Token: 0x02000351 RID: 849
	internal class ProtocolToken
	{
		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x0008F6CF File Offset: 0x0008D8CF
		internal bool Failed
		{
			get
			{
				return this.Status != SecurityStatus.OK && this.Status != SecurityStatus.ContinueNeeded;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001E73 RID: 7795 RVA: 0x0008F6EB File Offset: 0x0008D8EB
		internal bool Done
		{
			get
			{
				return this.Status == SecurityStatus.OK;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x0008F6F6 File Offset: 0x0008D8F6
		internal bool Renegotiate
		{
			get
			{
				return this.Status == SecurityStatus.Renegotiate;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001E75 RID: 7797 RVA: 0x0008F705 File Offset: 0x0008D905
		internal bool CloseConnection
		{
			get
			{
				return this.Status == SecurityStatus.ContextExpired;
			}
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x0008F714 File Offset: 0x0008D914
		internal ProtocolToken(byte[] data, SecurityStatus errorCode)
		{
			this.Status = errorCode;
			this.Payload = data;
			this.Size = ((data != null) ? data.Length : 0);
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x0008F739 File Offset: 0x0008D939
		internal Win32Exception GetException()
		{
			if (!this.Done)
			{
				return new Win32Exception((int)this.Status);
			}
			return null;
		}

		// Token: 0x04001CCC RID: 7372
		internal SecurityStatus Status;

		// Token: 0x04001CCD RID: 7373
		internal byte[] Payload;

		// Token: 0x04001CCE RID: 7374
		internal int Size;
	}
}

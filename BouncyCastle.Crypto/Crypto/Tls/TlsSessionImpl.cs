using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004A6 RID: 1190
	internal class TlsSessionImpl : TlsSession
	{
		// Token: 0x06001FEA RID: 8170 RVA: 0x000A742C File Offset: 0x000A642C
		internal TlsSessionImpl(byte[] sessionID, SessionParameters sessionParameters)
		{
			if (sessionID == null)
			{
				throw new ArgumentNullException("sessionID");
			}
			if (sessionID.Length < 1 || sessionID.Length > 32)
			{
				throw new ArgumentException("must have length between 1 and 32 bytes, inclusive", "sessionID");
			}
			this.mSessionID = Arrays.Clone(sessionID);
			this.mSessionParameters = sessionParameters;
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000A7480 File Offset: 0x000A6480
		public virtual SessionParameters ExportSessionParameters()
		{
			SessionParameters sessionParameters;
			lock (this)
			{
				sessionParameters = ((this.mSessionParameters == null) ? null : this.mSessionParameters.Copy());
			}
			return sessionParameters;
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001FEC RID: 8172 RVA: 0x000A74D4 File Offset: 0x000A64D4
		public virtual byte[] SessionID
		{
			get
			{
				byte[] array;
				lock (this)
				{
					array = this.mSessionID;
				}
				return array;
			}
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x000A7518 File Offset: 0x000A6518
		public virtual void Invalidate()
		{
			lock (this)
			{
				if (this.mSessionParameters != null)
				{
					this.mSessionParameters.Clear();
					this.mSessionParameters = null;
				}
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x000A756C File Offset: 0x000A656C
		public virtual bool IsResumable
		{
			get
			{
				bool flag;
				lock (this)
				{
					flag = this.mSessionParameters != null;
				}
				return flag;
			}
		}

		// Token: 0x0400146A RID: 5226
		internal readonly byte[] mSessionID;

		// Token: 0x0400146B RID: 5227
		internal SessionParameters mSessionParameters;
	}
}

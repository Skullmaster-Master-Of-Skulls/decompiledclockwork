using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Ocsp
{
	// Token: 0x02000581 RID: 1409
	public class RevokedStatus : CertificateStatus
	{
		// Token: 0x06002C13 RID: 11283 RVA: 0x000E7B1C File Offset: 0x000E6B1C
		public RevokedStatus(RevokedInfo info)
		{
			this.info = info;
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x000E7B38 File Offset: 0x000E6B38
		public RevokedStatus(DateTime revocationDate, int reason)
		{
			this.info = new RevokedInfo(new DerGeneralizedTime(revocationDate), new CrlReason(reason));
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002C15 RID: 11285 RVA: 0x000E7B64 File Offset: 0x000E6B64
		public DateTime RevocationTime
		{
			get
			{
				return this.info.RevocationTime.ToDateTime();
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002C16 RID: 11286 RVA: 0x000E7B84 File Offset: 0x000E6B84
		public bool HasRevocationReason
		{
			get
			{
				return this.info.RevocationReason != null;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002C17 RID: 11287 RVA: 0x000E7BA4 File Offset: 0x000E6BA4
		public int RevocationReason
		{
			get
			{
				if (this.info.RevocationReason == null)
				{
					throw new InvalidOperationException("attempt to get a reason where none is available");
				}
				return this.info.RevocationReason.Value.IntValue;
			}
		}

		// Token: 0x04001620 RID: 5664
		internal readonly RevokedInfo info;
	}
}

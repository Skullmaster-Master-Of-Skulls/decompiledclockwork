using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200017A RID: 378
	public class CrlEntry : Asn1Encodable
	{
		// Token: 0x06000978 RID: 2424 RVA: 0x0002619C File Offset: 0x0002519C
		public CrlEntry(Asn1Sequence seq)
		{
			if (seq.Count < 2 || seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.seq = seq;
			this.userCertificate = DerInteger.GetInstance(seq[0]);
			this.revocationDate = Time.GetInstance(seq[1]);
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x00026208 File Offset: 0x00025208
		public DerInteger UserCertificate
		{
			get
			{
				return this.userCertificate;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0002621C File Offset: 0x0002521C
		public Time RevocationDate
		{
			get
			{
				return this.revocationDate;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x00026230 File Offset: 0x00025230
		public X509Extensions Extensions
		{
			get
			{
				if (this.crlEntryExtensions == null && this.seq.Count == 3)
				{
					this.crlEntryExtensions = X509Extensions.GetInstance(this.seq[2]);
				}
				return this.crlEntryExtensions;
			}
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00026270 File Offset: 0x00025270
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x04000647 RID: 1607
		internal Asn1Sequence seq;

		// Token: 0x04000648 RID: 1608
		internal DerInteger userCertificate;

		// Token: 0x04000649 RID: 1609
		internal Time revocationDate;

		// Token: 0x0400064A RID: 1610
		internal X509Extensions crlEntryExtensions;
	}
}

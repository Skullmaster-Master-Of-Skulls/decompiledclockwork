using System;
using Org.BouncyCastle.Asn1.Crmf;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000031 RID: 49
	public class RevDetails : Asn1Encodable
	{
		// Token: 0x0600012B RID: 299 RVA: 0x00005CFC File Offset: 0x00004CFC
		private RevDetails(Asn1Sequence seq)
		{
			this.certDetails = CertTemplate.GetInstance(seq[0]);
			this.crlEntryDetails = ((seq.Count <= 1) ? null : X509Extensions.GetInstance(seq[1]));
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005D40 File Offset: 0x00004D40
		public static RevDetails GetInstance(object obj)
		{
			if (obj is RevDetails)
			{
				return (RevDetails)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RevDetails((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005D8C File Offset: 0x00004D8C
		public RevDetails(CertTemplate certDetails)
			: this(certDetails, null)
		{
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005DA4 File Offset: 0x00004DA4
		public RevDetails(CertTemplate certDetails, X509Extensions crlEntryDetails)
		{
			this.certDetails = certDetails;
			this.crlEntryDetails = crlEntryDetails;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00005DC8 File Offset: 0x00004DC8
		public virtual CertTemplate CertDetails
		{
			get
			{
				return this.certDetails;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00005DDC File Offset: 0x00004DDC
		public virtual X509Extensions CrlEntryDetails
		{
			get
			{
				return this.crlEntryDetails;
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005DF0 File Offset: 0x00004DF0
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certDetails });
			asn1EncodableVector.AddOptional(new Asn1Encodable[] { this.crlEntryDetails });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040000DA RID: 218
		private readonly CertTemplate certDetails;

		// Token: 0x040000DB RID: 219
		private readonly X509Extensions crlEntryDetails;
	}
}

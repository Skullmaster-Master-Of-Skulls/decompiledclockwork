using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Tsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x0200060A RID: 1546
	public class TimeStampRequestGenerator
	{
		// Token: 0x060030B7 RID: 12471 RVA: 0x001094E0 File Offset: 0x001084E0
		public void SetReqPolicy(string reqPolicy)
		{
			this.reqPolicy = new DerObjectIdentifier(reqPolicy);
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x001094FC File Offset: 0x001084FC
		public void SetCertReq(bool certReq)
		{
			this.certReq = DerBoolean.GetInstance(certReq);
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x00109518 File Offset: 0x00108518
		[Obsolete("Use method taking DerObjectIdentifier")]
		public void AddExtension(string oid, bool critical, Asn1Encodable value)
		{
			this.AddExtension(oid, critical, value.GetEncoded());
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x00109534 File Offset: 0x00108534
		[Obsolete("Use method taking DerObjectIdentifier")]
		public void AddExtension(string oid, bool critical, byte[] value)
		{
			DerObjectIdentifier derObjectIdentifier = new DerObjectIdentifier(oid);
			this.extensions[derObjectIdentifier] = new X509Extension(critical, new DerOctetString(value));
			this.extOrdering.Add(derObjectIdentifier);
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x00109570 File Offset: 0x00108570
		public virtual void AddExtension(DerObjectIdentifier oid, bool critical, Asn1Encodable extValue)
		{
			this.AddExtension(oid, critical, extValue.GetEncoded());
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x0010958C File Offset: 0x0010858C
		public virtual void AddExtension(DerObjectIdentifier oid, bool critical, byte[] extValue)
		{
			this.extensions.Add(oid, new X509Extension(critical, new DerOctetString(extValue)));
			this.extOrdering.Add(oid);
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x001095C0 File Offset: 0x001085C0
		public TimeStampRequest Generate(string digestAlgorithm, byte[] digest)
		{
			return this.Generate(digestAlgorithm, digest, null);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x001095D8 File Offset: 0x001085D8
		public TimeStampRequest Generate(string digestAlgorithmOid, byte[] digest, BigInteger nonce)
		{
			if (digestAlgorithmOid == null)
			{
				throw new ArgumentException("No digest algorithm specified");
			}
			DerObjectIdentifier derObjectIdentifier = new DerObjectIdentifier(digestAlgorithmOid);
			AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(derObjectIdentifier, DerNull.Instance);
			MessageImprint messageImprint = new MessageImprint(algorithmIdentifier, digest);
			X509Extensions x509Extensions = null;
			if (this.extOrdering.Count != 0)
			{
				x509Extensions = new X509Extensions(this.extOrdering, this.extensions);
			}
			DerInteger derInteger = ((nonce == null) ? null : new DerInteger(nonce));
			return new TimeStampRequest(new TimeStampReq(messageImprint, this.reqPolicy, derInteger, this.certReq, x509Extensions));
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x00109658 File Offset: 0x00108658
		public virtual TimeStampRequest Generate(DerObjectIdentifier digestAlgorithm, byte[] digest)
		{
			return this.Generate(digestAlgorithm.Id, digest);
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x00109674 File Offset: 0x00108674
		public virtual TimeStampRequest Generate(DerObjectIdentifier digestAlgorithm, byte[] digest, BigInteger nonce)
		{
			return this.Generate(digestAlgorithm.Id, digest, nonce);
		}

		// Token: 0x040017FA RID: 6138
		private DerObjectIdentifier reqPolicy;

		// Token: 0x040017FB RID: 6139
		private DerBoolean certReq;

		// Token: 0x040017FC RID: 6140
		private IDictionary extensions = Platform.CreateHashtable();

		// Token: 0x040017FD RID: 6141
		private IList extOrdering = Platform.CreateArrayList();
	}
}

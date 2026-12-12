using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ess
{
	// Token: 0x020000A0 RID: 160
	public class EssCertID : Asn1Encodable
	{
		// Token: 0x06000447 RID: 1095 RVA: 0x00011304 File Offset: 0x00010304
		public static EssCertID GetInstance(object o)
		{
			if (o == null || o is EssCertID)
			{
				return (EssCertID)o;
			}
			if (o is Asn1Sequence)
			{
				return new EssCertID((Asn1Sequence)o);
			}
			throw new ArgumentException("unknown object in 'EssCertID' factory : " + Platform.GetTypeName(o) + ".");
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00011354 File Offset: 0x00010354
		public EssCertID(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.certHash = Asn1OctetString.GetInstance(seq[0]);
			if (seq.Count > 1)
			{
				this.issuerSerial = IssuerSerial.GetInstance(seq[1]);
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000113C4 File Offset: 0x000103C4
		public EssCertID(byte[] hash)
		{
			this.certHash = new DerOctetString(hash);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000113E4 File Offset: 0x000103E4
		public EssCertID(byte[] hash, IssuerSerial issuerSerial)
		{
			this.certHash = new DerOctetString(hash);
			this.issuerSerial = issuerSerial;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001140C File Offset: 0x0001040C
		public byte[] GetCertHash()
		{
			return this.certHash.GetOctets();
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00011424 File Offset: 0x00010424
		public IssuerSerial IssuerSerial
		{
			get
			{
				return this.issuerSerial;
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00011438 File Offset: 0x00010438
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.certHash });
			if (this.issuerSerial != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.issuerSerial });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000267 RID: 615
		private Asn1OctetString certHash;

		// Token: 0x04000268 RID: 616
		private IssuerSerial issuerSerial;
	}
}

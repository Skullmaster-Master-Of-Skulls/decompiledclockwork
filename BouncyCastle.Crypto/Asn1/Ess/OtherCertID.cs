using System;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ess
{
	// Token: 0x020000A2 RID: 162
	[Obsolete("Use version in Asn1.Esf instead")]
	public class OtherCertID : Asn1Encodable
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x000116D0 File Offset: 0x000106D0
		public static OtherCertID GetInstance(object o)
		{
			if (o == null || o is OtherCertID)
			{
				return (OtherCertID)o;
			}
			if (o is Asn1Sequence)
			{
				return new OtherCertID((Asn1Sequence)o);
			}
			throw new ArgumentException("unknown object in 'OtherCertID' factory : " + Platform.GetTypeName(o) + ".");
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00011720 File Offset: 0x00010720
		public OtherCertID(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			if (seq[0].ToAsn1Object() is Asn1OctetString)
			{
				this.otherCertHash = Asn1OctetString.GetInstance(seq[0]);
			}
			else
			{
				this.otherCertHash = DigestInfo.GetInstance(seq[0]);
			}
			if (seq.Count > 1)
			{
				this.issuerSerial = IssuerSerial.GetInstance(Asn1Sequence.GetInstance(seq[1]));
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x000117BC File Offset: 0x000107BC
		public OtherCertID(AlgorithmIdentifier algId, byte[] digest)
		{
			this.otherCertHash = new DigestInfo(algId, digest);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x000117DC File Offset: 0x000107DC
		public OtherCertID(AlgorithmIdentifier algId, byte[] digest, IssuerSerial issuerSerial)
		{
			this.otherCertHash = new DigestInfo(algId, digest);
			this.issuerSerial = issuerSerial;
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00011804 File Offset: 0x00010804
		public AlgorithmIdentifier AlgorithmHash
		{
			get
			{
				if (this.otherCertHash.ToAsn1Object() is Asn1OctetString)
				{
					return new AlgorithmIdentifier(OiwObjectIdentifiers.IdSha1);
				}
				return DigestInfo.GetInstance(this.otherCertHash).AlgorithmID;
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00011840 File Offset: 0x00010840
		public byte[] GetCertHash()
		{
			if (this.otherCertHash.ToAsn1Object() is Asn1OctetString)
			{
				return ((Asn1OctetString)this.otherCertHash.ToAsn1Object()).GetOctets();
			}
			return DigestInfo.GetInstance(this.otherCertHash).GetDigest();
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00011888 File Offset: 0x00010888
		public IssuerSerial IssuerSerial
		{
			get
			{
				return this.issuerSerial;
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001189C File Offset: 0x0001089C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.otherCertHash });
			if (this.issuerSerial != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.issuerSerial });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400026D RID: 621
		private Asn1Encodable otherCertHash;

		// Token: 0x0400026E RID: 622
		private IssuerSerial issuerSerial;
	}
}

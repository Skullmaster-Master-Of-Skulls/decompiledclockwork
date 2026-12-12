using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000092 RID: 146
	public class OtherCertID : Asn1Encodable
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x0000FA68 File Offset: 0x0000EA68
		public static OtherCertID GetInstance(object obj)
		{
			if (obj == null || obj is OtherCertID)
			{
				return (OtherCertID)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OtherCertID((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'OtherCertID' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000FAB8 File Offset: 0x0000EAB8
		private OtherCertID(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.otherCertHash = OtherHash.GetInstance(seq[0].ToAsn1Object());
			if (seq.Count > 1)
			{
				this.issuerSerial = IssuerSerial.GetInstance(seq[1].ToAsn1Object());
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000FB44 File Offset: 0x0000EB44
		public OtherCertID(OtherHash otherCertHash)
			: this(otherCertHash, null)
		{
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000FB5C File Offset: 0x0000EB5C
		public OtherCertID(OtherHash otherCertHash, IssuerSerial issuerSerial)
		{
			if (otherCertHash == null)
			{
				throw new ArgumentNullException("otherCertHash");
			}
			this.otherCertHash = otherCertHash;
			this.issuerSerial = issuerSerial;
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0000FB8C File Offset: 0x0000EB8C
		public OtherHash OtherCertHash
		{
			get
			{
				return this.otherCertHash;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000FBA0 File Offset: 0x0000EBA0
		public IssuerSerial IssuerSerial
		{
			get
			{
				return this.issuerSerial;
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000FBB4 File Offset: 0x0000EBB4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.otherCertHash.ToAsn1Object() });
			if (this.issuerSerial != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.issuerSerial.ToAsn1Object() });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400024A RID: 586
		private readonly OtherHash otherCertHash;

		// Token: 0x0400024B RID: 587
		private readonly IssuerSerial issuerSerial;
	}
}

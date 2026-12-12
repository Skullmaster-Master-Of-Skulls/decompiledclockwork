using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000094 RID: 148
	public class OtherHashAlgAndValue : Asn1Encodable
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x0000FD48 File Offset: 0x0000ED48
		public static OtherHashAlgAndValue GetInstance(object obj)
		{
			if (obj == null || obj is OtherHashAlgAndValue)
			{
				return (OtherHashAlgAndValue)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OtherHashAlgAndValue((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'OtherHashAlgAndValue' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000FD98 File Offset: 0x0000ED98
		private OtherHashAlgAndValue(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.hashAlgorithm = AlgorithmIdentifier.GetInstance(seq[0].ToAsn1Object());
			this.hashValue = (Asn1OctetString)seq[1].ToAsn1Object();
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000FE10 File Offset: 0x0000EE10
		public OtherHashAlgAndValue(AlgorithmIdentifier hashAlgorithm, byte[] hashValue)
		{
			if (hashAlgorithm == null)
			{
				throw new ArgumentNullException("hashAlgorithm");
			}
			if (hashValue == null)
			{
				throw new ArgumentNullException("hashValue");
			}
			this.hashAlgorithm = hashAlgorithm;
			this.hashValue = new DerOctetString(hashValue);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000FE54 File Offset: 0x0000EE54
		public OtherHashAlgAndValue(AlgorithmIdentifier hashAlgorithm, Asn1OctetString hashValue)
		{
			if (hashAlgorithm == null)
			{
				throw new ArgumentNullException("hashAlgorithm");
			}
			if (hashValue == null)
			{
				throw new ArgumentNullException("hashValue");
			}
			this.hashAlgorithm = hashAlgorithm;
			this.hashValue = hashValue;
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000FE94 File Offset: 0x0000EE94
		public AlgorithmIdentifier HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000FEA8 File Offset: 0x0000EEA8
		public byte[] GetHashValue()
		{
			return this.hashValue.GetOctets();
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000FEC0 File Offset: 0x0000EEC0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.hashAlgorithm, this.hashValue });
		}

		// Token: 0x0400024E RID: 590
		private readonly AlgorithmIdentifier hashAlgorithm;

		// Token: 0x0400024F RID: 591
		private readonly Asn1OctetString hashValue;
	}
}

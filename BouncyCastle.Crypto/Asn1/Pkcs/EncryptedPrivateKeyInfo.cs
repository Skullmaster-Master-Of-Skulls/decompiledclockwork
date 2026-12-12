using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E4 RID: 228
	public class EncryptedPrivateKeyInfo : Asn1Encodable
	{
		// Token: 0x060005EA RID: 1514 RVA: 0x00017914 File Offset: 0x00016914
		private EncryptedPrivateKeyInfo(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.algId = AlgorithmIdentifier.GetInstance(seq[0]);
			this.data = Asn1OctetString.GetInstance(seq[1]);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00017964 File Offset: 0x00016964
		public EncryptedPrivateKeyInfo(AlgorithmIdentifier algId, byte[] encoding)
		{
			this.algId = algId;
			this.data = new DerOctetString(encoding);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001798C File Offset: 0x0001698C
		public static EncryptedPrivateKeyInfo GetInstance(object obj)
		{
			if (obj is EncryptedPrivateKeyInfo)
			{
				return (EncryptedPrivateKeyInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new EncryptedPrivateKeyInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x000179D8 File Offset: 0x000169D8
		public AlgorithmIdentifier EncryptionAlgorithm
		{
			get
			{
				return this.algId;
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000179EC File Offset: 0x000169EC
		public byte[] GetEncryptedData()
		{
			return this.data.GetOctets();
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00017A04 File Offset: 0x00016A04
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.algId, this.data });
		}

		// Token: 0x040003BB RID: 955
		private readonly AlgorithmIdentifier algId;

		// Token: 0x040003BC RID: 956
		private readonly Asn1OctetString data;
	}
}

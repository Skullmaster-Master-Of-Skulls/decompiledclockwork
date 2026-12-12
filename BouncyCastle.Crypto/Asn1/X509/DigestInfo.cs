using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000158 RID: 344
	public class DigestInfo : Asn1Encodable
	{
		// Token: 0x06000875 RID: 2165 RVA: 0x0002227C File Offset: 0x0002127C
		public static DigestInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return DigestInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00022298 File Offset: 0x00021298
		public static DigestInfo GetInstance(object obj)
		{
			if (obj is DigestInfo)
			{
				return (DigestInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new DigestInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x000222E4 File Offset: 0x000212E4
		public DigestInfo(AlgorithmIdentifier algID, byte[] digest)
		{
			this.digest = digest;
			this.algID = algID;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00022308 File Offset: 0x00021308
		private DigestInfo(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.algID = AlgorithmIdentifier.GetInstance(seq[0]);
			this.digest = Asn1OctetString.GetInstance(seq[1]).GetOctets();
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00022360 File Offset: 0x00021360
		public AlgorithmIdentifier AlgorithmID
		{
			get
			{
				return this.algID;
			}
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00022374 File Offset: 0x00021374
		public byte[] GetDigest()
		{
			return this.digest;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00022388 File Offset: 0x00021388
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.algID,
				new DerOctetString(this.digest)
			});
		}

		// Token: 0x040005C1 RID: 1473
		private readonly byte[] digest;

		// Token: 0x040005C2 RID: 1474
		private readonly AlgorithmIdentifier algID;
	}
}

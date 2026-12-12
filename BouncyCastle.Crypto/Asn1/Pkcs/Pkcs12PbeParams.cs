using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000EE RID: 238
	public class Pkcs12PbeParams : Asn1Encodable
	{
		// Token: 0x0600062D RID: 1581 RVA: 0x000185D4 File Offset: 0x000175D4
		public Pkcs12PbeParams(byte[] salt, int iterations)
		{
			this.iv = new DerOctetString(salt);
			this.iterations = new DerInteger(iterations);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00018600 File Offset: 0x00017600
		private Pkcs12PbeParams(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.iv = Asn1OctetString.GetInstance(seq[0]);
			this.iterations = DerInteger.GetInstance(seq[1]);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00018650 File Offset: 0x00017650
		public static Pkcs12PbeParams GetInstance(object obj)
		{
			if (obj is Pkcs12PbeParams)
			{
				return (Pkcs12PbeParams)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Pkcs12PbeParams((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0001869C File Offset: 0x0001769C
		public BigInteger Iterations
		{
			get
			{
				return this.iterations.Value;
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x000186B4 File Offset: 0x000176B4
		public byte[] GetIV()
		{
			return this.iv.GetOctets();
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000186CC File Offset: 0x000176CC
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.iv, this.iterations });
		}

		// Token: 0x040003CF RID: 975
		private readonly DerInteger iterations;

		// Token: 0x040003D0 RID: 976
		private readonly Asn1OctetString iv;
	}
}

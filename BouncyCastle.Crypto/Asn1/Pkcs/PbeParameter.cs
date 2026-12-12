using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000EA RID: 234
	public class PbeParameter : Asn1Encodable
	{
		// Token: 0x0600060F RID: 1551 RVA: 0x00017F98 File Offset: 0x00016F98
		public static PbeParameter GetInstance(object obj)
		{
			if (obj is PbeParameter || obj == null)
			{
				return (PbeParameter)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PbeParameter((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00017FE8 File Offset: 0x00016FE8
		private PbeParameter(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.salt = Asn1OctetString.GetInstance(seq[0]);
			this.iterationCount = DerInteger.GetInstance(seq[1]);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00018038 File Offset: 0x00017038
		public PbeParameter(byte[] salt, int iterationCount)
		{
			this.salt = new DerOctetString(salt);
			this.iterationCount = new DerInteger(iterationCount);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00018064 File Offset: 0x00017064
		public byte[] GetSalt()
		{
			return this.salt.GetOctets();
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001807C File Offset: 0x0001707C
		public BigInteger IterationCount
		{
			get
			{
				return this.iterationCount.Value;
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00018094 File Offset: 0x00017094
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.salt, this.iterationCount });
		}

		// Token: 0x040003C4 RID: 964
		private readonly Asn1OctetString salt;

		// Token: 0x040003C5 RID: 965
		private readonly DerInteger iterationCount;
	}
}

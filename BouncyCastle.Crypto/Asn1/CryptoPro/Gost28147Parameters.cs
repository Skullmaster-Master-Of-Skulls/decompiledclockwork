using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.CryptoPro
{
	// Token: 0x0200007F RID: 127
	public class Gost28147Parameters : Asn1Encodable
	{
		// Token: 0x06000376 RID: 886 RVA: 0x0000DC38 File Offset: 0x0000CC38
		public static Gost28147Parameters GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return Gost28147Parameters.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000DC54 File Offset: 0x0000CC54
		public static Gost28147Parameters GetInstance(object obj)
		{
			if (obj == null || obj is Gost28147Parameters)
			{
				return (Gost28147Parameters)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Gost28147Parameters((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid GOST3410Parameter: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000DC9C File Offset: 0x0000CC9C
		private Gost28147Parameters(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.iv = Asn1OctetString.GetInstance(seq[0]);
			this.paramSet = DerObjectIdentifier.GetInstance(seq[1]);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000DCEC File Offset: 0x0000CCEC
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.iv, this.paramSet });
		}

		// Token: 0x040001FE RID: 510
		private readonly Asn1OctetString iv;

		// Token: 0x040001FF RID: 511
		private readonly DerObjectIdentifier paramSet;
	}
}

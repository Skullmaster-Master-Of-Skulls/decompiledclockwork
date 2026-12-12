using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.CryptoPro
{
	// Token: 0x02000081 RID: 129
	public class Gost3410ParamSetParameters : Asn1Encodable
	{
		// Token: 0x06000380 RID: 896 RVA: 0x0000DEDC File Offset: 0x0000CEDC
		public static Gost3410ParamSetParameters GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return Gost3410ParamSetParameters.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000DEF8 File Offset: 0x0000CEF8
		public static Gost3410ParamSetParameters GetInstance(object obj)
		{
			if (obj == null || obj is Gost3410ParamSetParameters)
			{
				return (Gost3410ParamSetParameters)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Gost3410ParamSetParameters((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid GOST3410Parameter: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000DF40 File Offset: 0x0000CF40
		public Gost3410ParamSetParameters(int keySize, BigInteger p, BigInteger q, BigInteger a)
		{
			this.keySize = keySize;
			this.p = new DerInteger(p);
			this.q = new DerInteger(q);
			this.a = new DerInteger(a);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000DF80 File Offset: 0x0000CF80
		private Gost3410ParamSetParameters(Asn1Sequence seq)
		{
			if (seq.Count != 4)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.keySize = DerInteger.GetInstance(seq[0]).Value.IntValue;
			this.p = DerInteger.GetInstance(seq[1]);
			this.q = DerInteger.GetInstance(seq[2]);
			this.a = DerInteger.GetInstance(seq[3]);
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0000E000 File Offset: 0x0000D000
		public int KeySize
		{
			get
			{
				return this.keySize;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000385 RID: 901 RVA: 0x0000E014 File Offset: 0x0000D014
		public BigInteger P
		{
			get
			{
				return this.p.PositiveValue;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0000E02C File Offset: 0x0000D02C
		public BigInteger Q
		{
			get
			{
				return this.q.PositiveValue;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000387 RID: 903 RVA: 0x0000E044 File Offset: 0x0000D044
		public BigInteger A
		{
			get
			{
				return this.a.PositiveValue;
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000E05C File Offset: 0x0000D05C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				new DerInteger(this.keySize),
				this.p,
				this.q,
				this.a
			});
		}

		// Token: 0x04000205 RID: 517
		private readonly int keySize;

		// Token: 0x04000206 RID: 518
		private readonly DerInteger p;

		// Token: 0x04000207 RID: 519
		private readonly DerInteger q;

		// Token: 0x04000208 RID: 520
		private readonly DerInteger a;
	}
}

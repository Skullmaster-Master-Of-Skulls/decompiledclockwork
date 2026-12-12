using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.Field;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020001AF RID: 431
	public class X9ECParameters : Asn1Encodable
	{
		// Token: 0x06000ABF RID: 2751 RVA: 0x0002BBC0 File Offset: 0x0002ABC0
		public static X9ECParameters GetInstance(object obj)
		{
			if (obj is X9ECParameters)
			{
				return (X9ECParameters)obj;
			}
			if (obj != null)
			{
				return new X9ECParameters(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0002BBEC File Offset: 0x0002ABEC
		public X9ECParameters(Asn1Sequence seq)
		{
			if (!(seq[0] is DerInteger) || !((DerInteger)seq[0]).Value.Equals(BigInteger.One))
			{
				throw new ArgumentException("bad version in X9ECParameters");
			}
			X9Curve x9Curve = new X9Curve(X9FieldID.GetInstance(seq[1]), Asn1Sequence.GetInstance(seq[2]));
			this.curve = x9Curve.Curve;
			object obj = seq[3];
			if (obj is X9ECPoint)
			{
				this.g = (X9ECPoint)obj;
			}
			else
			{
				this.g = new X9ECPoint(this.curve, (Asn1OctetString)obj);
			}
			this.n = ((DerInteger)seq[4]).Value;
			this.seed = x9Curve.GetSeed();
			if (seq.Count == 6)
			{
				this.h = ((DerInteger)seq[5]).Value;
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0002BCD8 File Offset: 0x0002ACD8
		public X9ECParameters(ECCurve curve, ECPoint g, BigInteger n)
			: this(curve, g, n, null, null)
		{
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0002BCF0 File Offset: 0x0002ACF0
		public X9ECParameters(ECCurve curve, X9ECPoint g, BigInteger n, BigInteger h)
			: this(curve, g, n, h, null)
		{
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0002BD0C File Offset: 0x0002AD0C
		public X9ECParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h)
			: this(curve, g, n, h, null)
		{
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0002BD28 File Offset: 0x0002AD28
		public X9ECParameters(ECCurve curve, ECPoint g, BigInteger n, BigInteger h, byte[] seed)
			: this(curve, new X9ECPoint(g), n, h, seed)
		{
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0002BD48 File Offset: 0x0002AD48
		public X9ECParameters(ECCurve curve, X9ECPoint g, BigInteger n, BigInteger h, byte[] seed)
		{
			this.curve = curve;
			this.g = g;
			this.n = n;
			this.h = h;
			this.seed = seed;
			if (ECAlgorithms.IsFpCurve(curve))
			{
				this.fieldID = new X9FieldID(curve.Field.Characteristic);
				return;
			}
			if (!ECAlgorithms.IsF2mCurve(curve))
			{
				throw new ArgumentException("'curve' is of an unsupported type");
			}
			IPolynomialExtensionField polynomialExtensionField = (IPolynomialExtensionField)curve.Field;
			int[] exponentsPresent = polynomialExtensionField.MinimalPolynomial.GetExponentsPresent();
			if (exponentsPresent.Length == 3)
			{
				this.fieldID = new X9FieldID(exponentsPresent[2], exponentsPresent[1]);
				return;
			}
			if (exponentsPresent.Length == 5)
			{
				this.fieldID = new X9FieldID(exponentsPresent[4], exponentsPresent[1], exponentsPresent[2], exponentsPresent[3]);
				return;
			}
			throw new ArgumentException("Only trinomial and pentomial curves are supported");
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x0002BE0C File Offset: 0x0002AE0C
		public ECCurve Curve
		{
			get
			{
				return this.curve;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x0002BE20 File Offset: 0x0002AE20
		public ECPoint G
		{
			get
			{
				return this.g.Point;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x0002BE38 File Offset: 0x0002AE38
		public BigInteger N
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x0002BE4C File Offset: 0x0002AE4C
		public BigInteger H
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0002BE60 File Offset: 0x0002AE60
		public byte[] GetSeed()
		{
			return this.seed;
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x0002BE74 File Offset: 0x0002AE74
		public X9Curve CurveEntry
		{
			get
			{
				return new X9Curve(this.curve, this.seed);
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x0002BE94 File Offset: 0x0002AE94
		public X9FieldID FieldIDEntry
		{
			get
			{
				return this.fieldID;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x0002BEA8 File Offset: 0x0002AEA8
		public X9ECPoint BaseEntry
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0002BEBC File Offset: 0x0002AEBC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger(BigInteger.One),
				this.fieldID,
				new X9Curve(this.curve, this.seed),
				this.g,
				new DerInteger(this.n)
			});
			if (this.h != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerInteger(this.h)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000718 RID: 1816
		private X9FieldID fieldID;

		// Token: 0x04000719 RID: 1817
		private ECCurve curve;

		// Token: 0x0400071A RID: 1818
		private X9ECPoint g;

		// Token: 0x0400071B RID: 1819
		private BigInteger n;

		// Token: 0x0400071C RID: 1820
		private BigInteger h;

		// Token: 0x0400071D RID: 1821
		private byte[] seed;
	}
}

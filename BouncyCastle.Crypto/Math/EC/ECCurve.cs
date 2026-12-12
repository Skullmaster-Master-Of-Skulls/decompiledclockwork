using System;
using System.Collections;
using Org.BouncyCastle.Math.EC.Endo;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Math.Field;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020004C1 RID: 1217
	public abstract class ECCurve
	{
		// Token: 0x06002153 RID: 8531 RVA: 0x000AD758 File Offset: 0x000AC758
		public static int[] GetAllCoordinateSystems()
		{
			return new int[] { 0, 1, 2, 3, 4, 5, 6, 7 };
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x000AD778 File Offset: 0x000AC778
		protected ECCurve(IFiniteField field)
		{
			this.m_field = field;
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06002155 RID: 8533
		public abstract int FieldSize { get; }

		// Token: 0x06002156 RID: 8534
		public abstract ECFieldElement FromBigInteger(BigInteger x);

		// Token: 0x06002157 RID: 8535
		public abstract bool IsValidFieldElement(BigInteger x);

		// Token: 0x06002158 RID: 8536 RVA: 0x000AD7A8 File Offset: 0x000AC7A8
		public virtual ECCurve.Config Configure()
		{
			return new ECCurve.Config(this, this.m_coord, this.m_endomorphism, this.m_multiplier);
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x000AD7D0 File Offset: 0x000AC7D0
		public virtual ECPoint ValidatePoint(BigInteger x, BigInteger y)
		{
			ECPoint ecpoint = this.CreatePoint(x, y);
			if (!ecpoint.IsValid())
			{
				throw new ArgumentException("Invalid point coordinates");
			}
			return ecpoint;
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x000AD7FC File Offset: 0x000AC7FC
		[Obsolete("Per-point compression property will be removed")]
		public virtual ECPoint ValidatePoint(BigInteger x, BigInteger y, bool withCompression)
		{
			ECPoint ecpoint = this.CreatePoint(x, y, withCompression);
			if (!ecpoint.IsValid())
			{
				throw new ArgumentException("Invalid point coordinates");
			}
			return ecpoint;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x000AD828 File Offset: 0x000AC828
		public virtual ECPoint CreatePoint(BigInteger x, BigInteger y)
		{
			return this.CreatePoint(x, y, false);
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x000AD840 File Offset: 0x000AC840
		[Obsolete("Per-point compression property will be removed")]
		public virtual ECPoint CreatePoint(BigInteger x, BigInteger y, bool withCompression)
		{
			return this.CreateRawPoint(this.FromBigInteger(x), this.FromBigInteger(y), withCompression);
		}

		// Token: 0x0600215D RID: 8541
		protected abstract ECCurve CloneCurve();

		// Token: 0x0600215E RID: 8542
		protected internal abstract ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, bool withCompression);

		// Token: 0x0600215F RID: 8543
		protected internal abstract ECPoint CreateRawPoint(ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression);

		// Token: 0x06002160 RID: 8544 RVA: 0x000AD864 File Offset: 0x000AC864
		protected virtual ECMultiplier CreateDefaultMultiplier()
		{
			GlvEndomorphism glvEndomorphism = this.m_endomorphism as GlvEndomorphism;
			if (glvEndomorphism != null)
			{
				return new GlvMultiplier(this, glvEndomorphism);
			}
			return new WNafL2RMultiplier();
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x000AD890 File Offset: 0x000AC890
		public virtual bool SupportsCoordinateSystem(int coord)
		{
			return coord == 0;
		}

		// Token: 0x06002162 RID: 8546 RVA: 0x000AD8A4 File Offset: 0x000AC8A4
		public virtual PreCompInfo GetPreCompInfo(ECPoint point, string name)
		{
			this.CheckPoint(point);
			PreCompInfo preCompInfo;
			lock (point)
			{
				IDictionary preCompTable = point.m_preCompTable;
				preCompInfo = ((preCompTable == null) ? null : ((PreCompInfo)preCompTable[name]));
			}
			return preCompInfo;
		}

		// Token: 0x06002163 RID: 8547 RVA: 0x000AD900 File Offset: 0x000AC900
		public virtual void SetPreCompInfo(ECPoint point, string name, PreCompInfo preCompInfo)
		{
			this.CheckPoint(point);
			lock (point)
			{
				IDictionary dictionary = point.m_preCompTable;
				if (dictionary == null)
				{
					dictionary = (point.m_preCompTable = Platform.CreateHashtable(4));
				}
				dictionary[name] = preCompInfo;
			}
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x000AD964 File Offset: 0x000AC964
		public virtual ECPoint ImportPoint(ECPoint p)
		{
			if (this == p.Curve)
			{
				return p;
			}
			if (p.IsInfinity)
			{
				return this.Infinity;
			}
			p = p.Normalize();
			return this.ValidatePoint(p.XCoord.ToBigInteger(), p.YCoord.ToBigInteger(), p.IsCompressed);
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x000AD9B8 File Offset: 0x000AC9B8
		public virtual void NormalizeAll(ECPoint[] points)
		{
			this.NormalizeAll(points, 0, points.Length, null);
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x000AD9D4 File Offset: 0x000AC9D4
		public virtual void NormalizeAll(ECPoint[] points, int off, int len, ECFieldElement iso)
		{
			this.CheckPoints(points, off, len);
			int coordinateSystem = this.CoordinateSystem;
			if (coordinateSystem == 0 || coordinateSystem == 5)
			{
				if (iso != null)
				{
					throw new ArgumentException("not valid for affine coordinates", "iso");
				}
				return;
			}
			else
			{
				ECFieldElement[] array = new ECFieldElement[len];
				int[] array2 = new int[len];
				int num = 0;
				for (int i = 0; i < len; i++)
				{
					ECPoint ecpoint = points[off + i];
					if (ecpoint != null && (iso != null || !ecpoint.IsNormalized()))
					{
						array[num] = ecpoint.GetZCoord(0);
						array2[num++] = off + i;
					}
				}
				if (num == 0)
				{
					return;
				}
				ECAlgorithms.MontgomeryTrick(array, 0, num, iso);
				for (int j = 0; j < num; j++)
				{
					int num2 = array2[j];
					points[num2] = points[num2].Normalize(array[j]);
				}
				return;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06002167 RID: 8551
		public abstract ECPoint Infinity { get; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x000ADA90 File Offset: 0x000ACA90
		public virtual IFiniteField Field
		{
			get
			{
				return this.m_field;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x000ADAA4 File Offset: 0x000ACAA4
		public virtual ECFieldElement A
		{
			get
			{
				return this.m_a;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600216A RID: 8554 RVA: 0x000ADAB8 File Offset: 0x000ACAB8
		public virtual ECFieldElement B
		{
			get
			{
				return this.m_b;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x000ADACC File Offset: 0x000ACACC
		public virtual BigInteger Order
		{
			get
			{
				return this.m_order;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600216C RID: 8556 RVA: 0x000ADAE0 File Offset: 0x000ACAE0
		public virtual BigInteger Cofactor
		{
			get
			{
				return this.m_cofactor;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x000ADAF4 File Offset: 0x000ACAF4
		public virtual int CoordinateSystem
		{
			get
			{
				return this.m_coord;
			}
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x000ADB08 File Offset: 0x000ACB08
		protected virtual void CheckPoint(ECPoint point)
		{
			if (point == null || this != point.Curve)
			{
				throw new ArgumentException("must be non-null and on this curve", "point");
			}
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x000ADB34 File Offset: 0x000ACB34
		protected virtual void CheckPoints(ECPoint[] points)
		{
			this.CheckPoints(points, 0, points.Length);
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x000ADB4C File Offset: 0x000ACB4C
		protected virtual void CheckPoints(ECPoint[] points, int off, int len)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			if (off < 0 || len < 0 || off > points.Length - len)
			{
				throw new ArgumentException("invalid range specified", "points");
			}
			for (int i = 0; i < len; i++)
			{
				ECPoint ecpoint = points[off + i];
				if (ecpoint != null && this != ecpoint.Curve)
				{
					throw new ArgumentException("entries must be null or on this curve", "points");
				}
			}
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x000ADBB8 File Offset: 0x000ACBB8
		public virtual bool Equals(ECCurve other)
		{
			return this == other || (other != null && (this.Field.Equals(other.Field) && this.A.ToBigInteger().Equals(other.A.ToBigInteger())) && this.B.ToBigInteger().Equals(other.B.ToBigInteger()));
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x000ADC20 File Offset: 0x000ACC20
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ECCurve);
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x000ADC3C File Offset: 0x000ACC3C
		public override int GetHashCode()
		{
			return this.Field.GetHashCode() ^ Integers.RotateLeft(this.A.ToBigInteger().GetHashCode(), 8) ^ Integers.RotateLeft(this.B.ToBigInteger().GetHashCode(), 16);
		}

		// Token: 0x06002174 RID: 8564
		protected abstract ECPoint DecompressPoint(int yTilde, BigInteger X1);

		// Token: 0x06002175 RID: 8565 RVA: 0x000ADC84 File Offset: 0x000ACC84
		public virtual ECEndomorphism GetEndomorphism()
		{
			return this.m_endomorphism;
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x000ADC98 File Offset: 0x000ACC98
		public virtual ECMultiplier GetMultiplier()
		{
			ECMultiplier multiplier;
			lock (this)
			{
				if (this.m_multiplier == null)
				{
					this.m_multiplier = this.CreateDefaultMultiplier();
				}
				multiplier = this.m_multiplier;
			}
			return multiplier;
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x000ADCF0 File Offset: 0x000ACCF0
		public virtual ECPoint DecodePoint(byte[] encoded)
		{
			int num = (this.FieldSize + 7) / 8;
			byte b = encoded[0];
			ECPoint ecpoint;
			switch (b)
			{
			case 0:
				if (encoded.Length != 1)
				{
					throw new ArgumentException("Incorrect length for infinity encoding", "encoded");
				}
				ecpoint = this.Infinity;
				goto IL_015B;
			case 2:
			case 3:
			{
				if (encoded.Length != num + 1)
				{
					throw new ArgumentException("Incorrect length for compressed encoding", "encoded");
				}
				int num2 = (int)(b & 1);
				BigInteger bigInteger = new BigInteger(1, encoded, 1, num);
				ecpoint = this.DecompressPoint(num2, bigInteger);
				if (!ecpoint.SatisfiesCofactor())
				{
					throw new ArgumentException("Invalid point");
				}
				goto IL_015B;
			}
			case 4:
			{
				if (encoded.Length != 2 * num + 1)
				{
					throw new ArgumentException("Incorrect length for uncompressed encoding", "encoded");
				}
				BigInteger bigInteger2 = new BigInteger(1, encoded, 1, num);
				BigInteger bigInteger3 = new BigInteger(1, encoded, 1 + num, num);
				ecpoint = this.ValidatePoint(bigInteger2, bigInteger3);
				goto IL_015B;
			}
			case 6:
			case 7:
			{
				if (encoded.Length != 2 * num + 1)
				{
					throw new ArgumentException("Incorrect length for hybrid encoding", "encoded");
				}
				BigInteger bigInteger4 = new BigInteger(1, encoded, 1, num);
				BigInteger bigInteger5 = new BigInteger(1, encoded, 1 + num, num);
				if (bigInteger5.TestBit(0) != (b == 7))
				{
					throw new ArgumentException("Inconsistent Y coordinate in hybrid encoding", "encoded");
				}
				ecpoint = this.ValidatePoint(bigInteger4, bigInteger5);
				goto IL_015B;
			}
			}
			throw new FormatException("Invalid point encoding " + b);
			IL_015B:
			if (b != 0 && ecpoint.IsInfinity)
			{
				throw new ArgumentException("Invalid infinity encoding", "encoded");
			}
			return ecpoint;
		}

		// Token: 0x040014A8 RID: 5288
		public const int COORD_AFFINE = 0;

		// Token: 0x040014A9 RID: 5289
		public const int COORD_HOMOGENEOUS = 1;

		// Token: 0x040014AA RID: 5290
		public const int COORD_JACOBIAN = 2;

		// Token: 0x040014AB RID: 5291
		public const int COORD_JACOBIAN_CHUDNOVSKY = 3;

		// Token: 0x040014AC RID: 5292
		public const int COORD_JACOBIAN_MODIFIED = 4;

		// Token: 0x040014AD RID: 5293
		public const int COORD_LAMBDA_AFFINE = 5;

		// Token: 0x040014AE RID: 5294
		public const int COORD_LAMBDA_PROJECTIVE = 6;

		// Token: 0x040014AF RID: 5295
		public const int COORD_SKEWED = 7;

		// Token: 0x040014B0 RID: 5296
		protected readonly IFiniteField m_field;

		// Token: 0x040014B1 RID: 5297
		protected ECFieldElement m_a;

		// Token: 0x040014B2 RID: 5298
		protected ECFieldElement m_b;

		// Token: 0x040014B3 RID: 5299
		protected BigInteger m_order;

		// Token: 0x040014B4 RID: 5300
		protected BigInteger m_cofactor;

		// Token: 0x040014B5 RID: 5301
		protected int m_coord = 0;

		// Token: 0x040014B6 RID: 5302
		protected ECEndomorphism m_endomorphism = null;

		// Token: 0x040014B7 RID: 5303
		protected ECMultiplier m_multiplier = null;

		// Token: 0x020004C2 RID: 1218
		public class Config
		{
			// Token: 0x06002178 RID: 8568 RVA: 0x000ADE74 File Offset: 0x000ACE74
			internal Config(ECCurve outer, int coord, ECEndomorphism endomorphism, ECMultiplier multiplier)
			{
				this.outer = outer;
				this.coord = coord;
				this.endomorphism = endomorphism;
				this.multiplier = multiplier;
			}

			// Token: 0x06002179 RID: 8569 RVA: 0x000ADEA4 File Offset: 0x000ACEA4
			public ECCurve.Config SetCoordinateSystem(int coord)
			{
				this.coord = coord;
				return this;
			}

			// Token: 0x0600217A RID: 8570 RVA: 0x000ADEBC File Offset: 0x000ACEBC
			public ECCurve.Config SetEndomorphism(ECEndomorphism endomorphism)
			{
				this.endomorphism = endomorphism;
				return this;
			}

			// Token: 0x0600217B RID: 8571 RVA: 0x000ADED4 File Offset: 0x000ACED4
			public ECCurve.Config SetMultiplier(ECMultiplier multiplier)
			{
				this.multiplier = multiplier;
				return this;
			}

			// Token: 0x0600217C RID: 8572 RVA: 0x000ADEEC File Offset: 0x000ACEEC
			public ECCurve Create()
			{
				if (!this.outer.SupportsCoordinateSystem(this.coord))
				{
					throw new InvalidOperationException("unsupported coordinate system");
				}
				ECCurve eccurve = this.outer.CloneCurve();
				if (eccurve == this.outer)
				{
					throw new InvalidOperationException("implementation returned current curve");
				}
				eccurve.m_coord = this.coord;
				eccurve.m_endomorphism = this.endomorphism;
				eccurve.m_multiplier = this.multiplier;
				return eccurve;
			}

			// Token: 0x040014B8 RID: 5304
			protected ECCurve outer;

			// Token: 0x040014B9 RID: 5305
			protected int coord;

			// Token: 0x040014BA RID: 5306
			protected ECEndomorphism endomorphism;

			// Token: 0x040014BB RID: 5307
			protected ECMultiplier multiplier;
		}
	}
}

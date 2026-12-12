using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004DC RID: 1244
	internal class SecP192K1FieldElement : ECFieldElement
	{
		// Token: 0x060022F6 RID: 8950 RVA: 0x000B3C94 File Offset: 0x000B2C94
		public SecP192K1FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.CompareTo(SecP192K1FieldElement.Q) >= 0)
			{
				throw new ArgumentException("value invalid for SecP192K1FieldElement", "x");
			}
			this.x = SecP192K1Field.FromBigInteger(x);
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000B3CE0 File Offset: 0x000B2CE0
		public SecP192K1FieldElement()
		{
			this.x = Nat192.Create();
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000B3D00 File Offset: 0x000B2D00
		protected internal SecP192K1FieldElement(uint[] x)
		{
			this.x = x;
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060022F9 RID: 8953 RVA: 0x000B3D1C File Offset: 0x000B2D1C
		public override bool IsZero
		{
			get
			{
				return Nat192.IsZero(this.x);
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x000B3D34 File Offset: 0x000B2D34
		public override bool IsOne
		{
			get
			{
				return Nat192.IsOne(this.x);
			}
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x000B3D4C File Offset: 0x000B2D4C
		public override bool TestBitZero()
		{
			return Nat192.GetBit(this.x, 0) == 1U;
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x000B3D68 File Offset: 0x000B2D68
		public override BigInteger ToBigInteger()
		{
			return Nat192.ToBigInteger(this.x);
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x060022FD RID: 8957 RVA: 0x000B3D80 File Offset: 0x000B2D80
		public override string FieldName
		{
			get
			{
				return "SecP192K1Field";
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x060022FE RID: 8958 RVA: 0x000B3D94 File Offset: 0x000B2D94
		public override int FieldSize
		{
			get
			{
				return SecP192K1FieldElement.Q.BitLength;
			}
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000B3DAC File Offset: 0x000B2DAC
		public override ECFieldElement Add(ECFieldElement b)
		{
			uint[] array = Nat192.Create();
			SecP192K1Field.Add(this.x, ((SecP192K1FieldElement)b).x, array);
			return new SecP192K1FieldElement(array);
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000B3DDC File Offset: 0x000B2DDC
		public override ECFieldElement AddOne()
		{
			uint[] array = Nat192.Create();
			SecP192K1Field.AddOne(this.x, array);
			return new SecP192K1FieldElement(array);
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000B3E04 File Offset: 0x000B2E04
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			uint[] array = Nat192.Create();
			SecP192K1Field.Subtract(this.x, ((SecP192K1FieldElement)b).x, array);
			return new SecP192K1FieldElement(array);
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000B3E34 File Offset: 0x000B2E34
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			uint[] array = Nat192.Create();
			SecP192K1Field.Multiply(this.x, ((SecP192K1FieldElement)b).x, array);
			return new SecP192K1FieldElement(array);
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x000B3E64 File Offset: 0x000B2E64
		public override ECFieldElement Divide(ECFieldElement b)
		{
			uint[] array = Nat192.Create();
			Mod.Invert(SecP192K1Field.P, ((SecP192K1FieldElement)b).x, array);
			SecP192K1Field.Multiply(array, this.x, array);
			return new SecP192K1FieldElement(array);
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x000B3EA0 File Offset: 0x000B2EA0
		public override ECFieldElement Negate()
		{
			uint[] array = Nat192.Create();
			SecP192K1Field.Negate(this.x, array);
			return new SecP192K1FieldElement(array);
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x000B3EC8 File Offset: 0x000B2EC8
		public override ECFieldElement Square()
		{
			uint[] array = Nat192.Create();
			SecP192K1Field.Square(this.x, array);
			return new SecP192K1FieldElement(array);
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000B3EF0 File Offset: 0x000B2EF0
		public override ECFieldElement Invert()
		{
			uint[] array = Nat192.Create();
			Mod.Invert(SecP192K1Field.P, this.x, array);
			return new SecP192K1FieldElement(array);
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x000B3F1C File Offset: 0x000B2F1C
		public override ECFieldElement Sqrt()
		{
			uint[] array = this.x;
			if (Nat192.IsZero(array) || Nat192.IsOne(array))
			{
				return this;
			}
			uint[] array2 = Nat192.Create();
			SecP192K1Field.Square(array, array2);
			SecP192K1Field.Multiply(array2, array, array2);
			uint[] array3 = Nat192.Create();
			SecP192K1Field.Square(array2, array3);
			SecP192K1Field.Multiply(array3, array, array3);
			uint[] array4 = Nat192.Create();
			SecP192K1Field.SquareN(array3, 3, array4);
			SecP192K1Field.Multiply(array4, array3, array4);
			uint[] array5 = array4;
			SecP192K1Field.SquareN(array4, 2, array5);
			SecP192K1Field.Multiply(array5, array2, array5);
			uint[] array6 = array2;
			SecP192K1Field.SquareN(array5, 8, array6);
			SecP192K1Field.Multiply(array6, array5, array6);
			uint[] array7 = array5;
			SecP192K1Field.SquareN(array6, 3, array7);
			SecP192K1Field.Multiply(array7, array3, array7);
			uint[] array8 = Nat192.Create();
			SecP192K1Field.SquareN(array7, 16, array8);
			SecP192K1Field.Multiply(array8, array6, array8);
			uint[] array9 = array6;
			SecP192K1Field.SquareN(array8, 35, array9);
			SecP192K1Field.Multiply(array9, array8, array9);
			uint[] array10 = array8;
			SecP192K1Field.SquareN(array9, 70, array10);
			SecP192K1Field.Multiply(array10, array9, array10);
			uint[] array11 = array9;
			SecP192K1Field.SquareN(array10, 19, array11);
			SecP192K1Field.Multiply(array11, array7, array11);
			uint[] array12 = array11;
			SecP192K1Field.SquareN(array12, 20, array12);
			SecP192K1Field.Multiply(array12, array7, array12);
			SecP192K1Field.SquareN(array12, 4, array12);
			SecP192K1Field.Multiply(array12, array3, array12);
			SecP192K1Field.SquareN(array12, 6, array12);
			SecP192K1Field.Multiply(array12, array3, array12);
			SecP192K1Field.Square(array12, array12);
			uint[] array13 = array3;
			SecP192K1Field.Square(array12, array13);
			if (!Nat192.Eq(array, array13))
			{
				return null;
			}
			return new SecP192K1FieldElement(array12);
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x000B40A0 File Offset: 0x000B30A0
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecP192K1FieldElement);
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x000B40BC File Offset: 0x000B30BC
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecP192K1FieldElement);
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x000B40D8 File Offset: 0x000B30D8
		public virtual bool Equals(SecP192K1FieldElement other)
		{
			return this == other || (other != null && Nat192.Eq(this.x, other.x));
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x000B4104 File Offset: 0x000B3104
		public override int GetHashCode()
		{
			return SecP192K1FieldElement.Q.GetHashCode() ^ Arrays.GetHashCode(this.x, 0, 6);
		}

		// Token: 0x040014F9 RID: 5369
		public static readonly BigInteger Q = SecP192K1Curve.q;

		// Token: 0x040014FA RID: 5370
		protected internal readonly uint[] x;
	}
}

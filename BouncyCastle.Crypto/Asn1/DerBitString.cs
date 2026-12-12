using System;
using System.Text;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000021 RID: 33
	public class DerBitString : DerStringBase
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x000042EC File Offset: 0x000032EC
		public static DerBitString GetInstance(object obj)
		{
			if (obj == null || obj is DerBitString)
			{
				return (DerBitString)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004320 File Offset: 0x00003320
		public static DerBitString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerBitString)
			{
				return DerBitString.GetInstance(@object);
			}
			return DerBitString.FromAsn1Octets(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004358 File Offset: 0x00003358
		public DerBitString(byte[] data, int padBits)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (padBits < 0 || padBits > 7)
			{
				throw new ArgumentException("must be in the range 0 to 7", "padBits");
			}
			if (data.Length == 0 && padBits != 0)
			{
				throw new ArgumentException("if 'data' is empty, 'padBits' must be 0");
			}
			this.mData = Arrays.Clone(data);
			this.mPadBits = padBits;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000043B8 File Offset: 0x000033B8
		public DerBitString(byte[] data)
			: this(data, 0)
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000043D0 File Offset: 0x000033D0
		public DerBitString(int namedBits)
		{
			if (namedBits == 0)
			{
				this.mData = new byte[0];
				this.mPadBits = 0;
				return;
			}
			int num = BigInteger.BitLen(namedBits);
			int num2 = (num + 7) / 8;
			byte[] array = new byte[num2];
			num2--;
			for (int i = 0; i < num2; i++)
			{
				array[i] = (byte)namedBits;
				namedBits >>= 8;
			}
			array[num2] = (byte)namedBits;
			int num3 = 0;
			while ((namedBits & (1 << num3)) == 0)
			{
				num3++;
			}
			this.mData = array;
			this.mPadBits = num3;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004454 File Offset: 0x00003454
		public DerBitString(Asn1Encodable obj)
			: this(obj.GetDerEncoded())
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004470 File Offset: 0x00003470
		public virtual byte[] GetOctets()
		{
			if (this.mPadBits != 0)
			{
				throw new InvalidOperationException("attempt to get non-octet aligned data from BIT STRING");
			}
			return Arrays.Clone(this.mData);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000449C File Offset: 0x0000349C
		public virtual byte[] GetBytes()
		{
			byte[] array = Arrays.Clone(this.mData);
			if (this.mPadBits > 0)
			{
				byte[] array2;
				IntPtr intPtr;
				(array2 = array)[(int)(intPtr = (IntPtr)(array.Length - 1))] = array2[(int)intPtr] & (byte)(255 << this.mPadBits);
			}
			return array;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000044E0 File Offset: 0x000034E0
		public virtual int PadBits
		{
			get
			{
				return this.mPadBits;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000044F4 File Offset: 0x000034F4
		public virtual int IntValue
		{
			get
			{
				int num = 0;
				int num2 = Math.Min(4, this.mData.Length);
				for (int i = 0; i < num2; i++)
				{
					num |= (int)this.mData[i] << 8 * i;
				}
				if (this.mPadBits > 0 && num2 == this.mData.Length)
				{
					int num3 = (1 << this.mPadBits) - 1;
					num &= ~(num3 << 8 * (num2 - 1));
				}
				return num;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004564 File Offset: 0x00003564
		internal override void Encode(DerOutputStream derOut)
		{
			if (this.mPadBits > 0)
			{
				int num = (int)this.mData[this.mData.Length - 1];
				int num2 = (1 << this.mPadBits) - 1;
				int num3 = num & num2;
				if (num3 != 0)
				{
					byte[] array = Arrays.Prepend(this.mData, (byte)this.mPadBits);
					array[array.Length - 1] = (byte)(num ^ num3);
					derOut.WriteEncoded(3, array);
					return;
				}
			}
			derOut.WriteEncoded(3, (byte)this.mPadBits, this.mData);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000045DC File Offset: 0x000035DC
		protected override int Asn1GetHashCode()
		{
			return this.mPadBits.GetHashCode() ^ Arrays.GetHashCode(this.mData);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004604 File Offset: 0x00003604
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerBitString derBitString = asn1Object as DerBitString;
			return derBitString != null && this.mPadBits == derBitString.mPadBits && Arrays.AreEqual(this.mData, derBitString.mData);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004640 File Offset: 0x00003640
		public override string GetString()
		{
			StringBuilder stringBuilder = new StringBuilder("#");
			byte[] derEncoded = base.GetDerEncoded();
			for (int num = 0; num != derEncoded.Length; num++)
			{
				uint num2 = (uint)derEncoded[num];
				stringBuilder.Append(DerBitString.table[(int)((UIntPtr)((num2 >> 4) & 15U))]);
				stringBuilder.Append(DerBitString.table[(int)(derEncoded[num] & 15)]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000046A0 File Offset: 0x000036A0
		internal static DerBitString FromAsn1Octets(byte[] octets)
		{
			if (octets.Length < 1)
			{
				throw new ArgumentException("truncated BIT STRING detected", "octets");
			}
			int num = (int)octets[0];
			byte[] array = Arrays.CopyOfRange(octets, 1, octets.Length);
			if (num > 0 && num < 8 && array.Length > 0)
			{
				int num2 = (int)array[array.Length - 1];
				int num3 = (1 << num) - 1;
				if ((num2 & num3) != 0)
				{
					return new BerBitString(array, num);
				}
			}
			return new DerBitString(array, num);
		}

		// Token: 0x0400007B RID: 123
		private static readonly char[] table = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};

		// Token: 0x0400007C RID: 124
		protected readonly byte[] mData;

		// Token: 0x0400007D RID: 125
		protected readonly int mPadBits;
	}
}

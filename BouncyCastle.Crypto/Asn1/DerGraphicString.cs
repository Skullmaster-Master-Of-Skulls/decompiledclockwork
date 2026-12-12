using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F0 RID: 496
	public class DerGraphicString : DerStringBase
	{
		// Token: 0x06000C68 RID: 3176 RVA: 0x00031544 File Offset: 0x00030544
		public static DerGraphicString GetInstance(object obj)
		{
			if (obj == null || obj is DerGraphicString)
			{
				return (DerGraphicString)obj;
			}
			if (obj is byte[])
			{
				try
				{
					return (DerGraphicString)Asn1Object.FromByteArray((byte[])obj);
				}
				catch (Exception ex)
				{
					throw new ArgumentException("encoding error in GetInstance: " + ex.ToString(), "obj");
				}
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x000315D4 File Offset: 0x000305D4
		public static DerGraphicString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerGraphicString)
			{
				return DerGraphicString.GetInstance(@object);
			}
			return new DerGraphicString(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0003160C File Offset: 0x0003060C
		public DerGraphicString(byte[] encoding)
		{
			this.mString = Arrays.Clone(encoding);
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0003162C File Offset: 0x0003062C
		public override string GetString()
		{
			return Strings.FromByteArray(this.mString);
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00031644 File Offset: 0x00030644
		public byte[] GetOctets()
		{
			return Arrays.Clone(this.mString);
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0003165C File Offset: 0x0003065C
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(25, this.mString);
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00031678 File Offset: 0x00030678
		protected override int Asn1GetHashCode()
		{
			return Arrays.GetHashCode(this.mString);
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00031690 File Offset: 0x00030690
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerGraphicString derGraphicString = asn1Object as DerGraphicString;
			return derGraphicString != null && Arrays.AreEqual(this.mString, derGraphicString.mString);
		}

		// Token: 0x040007CA RID: 1994
		private readonly byte[] mString;
	}
}

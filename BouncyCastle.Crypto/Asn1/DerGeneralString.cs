using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001EE RID: 494
	public class DerGeneralString : DerStringBase
	{
		// Token: 0x06000C5A RID: 3162 RVA: 0x000312B0 File Offset: 0x000302B0
		public static DerGeneralString GetInstance(object obj)
		{
			if (obj == null || obj is DerGeneralString)
			{
				return (DerGeneralString)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x000312E4 File Offset: 0x000302E4
		public static DerGeneralString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerGeneralString)
			{
				return DerGeneralString.GetInstance(@object);
			}
			return new DerGeneralString(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0003131C File Offset: 0x0003031C
		public DerGeneralString(byte[] str)
			: this(Strings.FromAsciiByteArray(str))
		{
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00031338 File Offset: 0x00030338
		public DerGeneralString(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00031360 File Offset: 0x00030360
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00031374 File Offset: 0x00030374
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0003138C File Offset: 0x0003038C
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(27, this.GetOctets());
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x000313A8 File Offset: 0x000303A8
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerGeneralString derGeneralString = asn1Object as DerGeneralString;
			return derGeneralString != null && this.str.Equals(derGeneralString.str);
		}

		// Token: 0x040007C6 RID: 1990
		private readonly string str;
	}
}

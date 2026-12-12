using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F8 RID: 504
	public class DerT61String : DerStringBase
	{
		// Token: 0x06000C97 RID: 3223 RVA: 0x00031CC4 File Offset: 0x00030CC4
		public static DerT61String GetInstance(object obj)
		{
			if (obj == null || obj is DerT61String)
			{
				return (DerT61String)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00031CF8 File Offset: 0x00030CF8
		public static DerT61String GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerT61String)
			{
				return DerT61String.GetInstance(@object);
			}
			return new DerT61String(Asn1OctetString.GetInstance(@object).GetOctets());
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00031D30 File Offset: 0x00030D30
		public DerT61String(byte[] str)
			: this(Strings.FromByteArray(str))
		{
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00031D4C File Offset: 0x00030D4C
		public DerT61String(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00031D74 File Offset: 0x00030D74
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00031D88 File Offset: 0x00030D88
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(20, this.GetOctets());
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00031DA4 File Offset: 0x00030DA4
		public byte[] GetOctets()
		{
			return Strings.ToByteArray(this.str);
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00031DBC File Offset: 0x00030DBC
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerT61String derT61String = asn1Object as DerT61String;
			return derT61String != null && this.str.Equals(derT61String.str);
		}

		// Token: 0x040007D2 RID: 2002
		private readonly string str;
	}
}

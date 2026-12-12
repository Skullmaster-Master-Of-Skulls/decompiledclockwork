using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001FB RID: 507
	public class DerUtf8String : DerStringBase
	{
		// Token: 0x06000CB7 RID: 3255 RVA: 0x00032324 File Offset: 0x00031324
		public static DerUtf8String GetInstance(object obj)
		{
			if (obj == null || obj is DerUtf8String)
			{
				return (DerUtf8String)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00032358 File Offset: 0x00031358
		public static DerUtf8String GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerUtf8String)
			{
				return DerUtf8String.GetInstance(@object);
			}
			return new DerUtf8String(Asn1OctetString.GetInstance(@object).GetOctets());
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00032390 File Offset: 0x00031390
		public DerUtf8String(byte[] str)
			: this(Encoding.UTF8.GetString(str, 0, str.Length))
		{
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x000323B4 File Offset: 0x000313B4
		public DerUtf8String(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000323DC File Offset: 0x000313DC
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000323F0 File Offset: 0x000313F0
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerUtf8String derUtf8String = asn1Object as DerUtf8String;
			return derUtf8String != null && this.str.Equals(derUtf8String.str);
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0003241C File Offset: 0x0003141C
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(12, Encoding.UTF8.GetBytes(this.str));
		}

		// Token: 0x040007D6 RID: 2006
		private readonly string str;
	}
}

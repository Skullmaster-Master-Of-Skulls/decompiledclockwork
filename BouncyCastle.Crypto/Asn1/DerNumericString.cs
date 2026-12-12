using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F1 RID: 497
	public class DerNumericString : DerStringBase
	{
		// Token: 0x06000C70 RID: 3184 RVA: 0x000316BC File Offset: 0x000306BC
		public static DerNumericString GetInstance(object obj)
		{
			if (obj == null || obj is DerNumericString)
			{
				return (DerNumericString)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x000316F0 File Offset: 0x000306F0
		public static DerNumericString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerNumericString)
			{
				return DerNumericString.GetInstance(@object);
			}
			return new DerNumericString(Asn1OctetString.GetInstance(@object).GetOctets());
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00031728 File Offset: 0x00030728
		public DerNumericString(byte[] str)
			: this(Strings.FromAsciiByteArray(str), false)
		{
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00031744 File Offset: 0x00030744
		public DerNumericString(string str)
			: this(str, false)
		{
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0003175C File Offset: 0x0003075C
		public DerNumericString(string str, bool validate)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (validate && !DerNumericString.IsNumericString(str))
			{
				throw new ArgumentException("string contains illegal characters", "str");
			}
			this.str = str;
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x000317A0 File Offset: 0x000307A0
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x000317B4 File Offset: 0x000307B4
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x000317CC File Offset: 0x000307CC
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(18, this.GetOctets());
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x000317E8 File Offset: 0x000307E8
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerNumericString derNumericString = asn1Object as DerNumericString;
			return derNumericString != null && this.str.Equals(derNumericString.str);
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00031814 File Offset: 0x00030814
		public static bool IsNumericString(string str)
		{
			foreach (char c in str)
			{
				if (c > '\u007f' || (c != ' ' && !char.IsDigit(c)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040007CB RID: 1995
		private readonly string str;
	}
}

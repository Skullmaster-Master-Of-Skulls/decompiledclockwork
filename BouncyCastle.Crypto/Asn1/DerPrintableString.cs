using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F3 RID: 499
	public class DerPrintableString : DerStringBase
	{
		// Token: 0x06000C7D RID: 3197 RVA: 0x000318E0 File Offset: 0x000308E0
		public static DerPrintableString GetInstance(object obj)
		{
			if (obj == null || obj is DerPrintableString)
			{
				return (DerPrintableString)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00031914 File Offset: 0x00030914
		public static DerPrintableString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerPrintableString)
			{
				return DerPrintableString.GetInstance(@object);
			}
			return new DerPrintableString(Asn1OctetString.GetInstance(@object).GetOctets());
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0003194C File Offset: 0x0003094C
		public DerPrintableString(byte[] str)
			: this(Strings.FromAsciiByteArray(str), false)
		{
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00031968 File Offset: 0x00030968
		public DerPrintableString(string str)
			: this(str, false)
		{
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00031980 File Offset: 0x00030980
		public DerPrintableString(string str, bool validate)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (validate && !DerPrintableString.IsPrintableString(str))
			{
				throw new ArgumentException("string contains illegal characters", "str");
			}
			this.str = str;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x000319C4 File Offset: 0x000309C4
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x000319D8 File Offset: 0x000309D8
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x000319F0 File Offset: 0x000309F0
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(19, this.GetOctets());
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00031A0C File Offset: 0x00030A0C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerPrintableString derPrintableString = asn1Object as DerPrintableString;
			return derPrintableString != null && this.str.Equals(derPrintableString.str);
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00031A38 File Offset: 0x00030A38
		public static bool IsPrintableString(string str)
		{
			int i = 0;
			while (i < str.Length)
			{
				char c = str[i];
				if (c <= '\u007f')
				{
					if (!char.IsLetterOrDigit(c))
					{
						char c2 = c;
						switch (c2)
						{
						case ' ':
						case '\'':
						case '(':
						case ')':
						case '+':
						case ',':
						case '-':
						case '.':
						case '/':
							goto IL_0092;
						case '!':
						case '"':
						case '#':
						case '$':
						case '%':
						case '&':
						case '*':
							break;
						default:
							if (c2 == ':')
							{
								goto IL_0092;
							}
							switch (c2)
							{
							case '=':
							case '?':
								goto IL_0092;
							}
							break;
						}
						return false;
					}
					IL_0092:
					i++;
					continue;
				}
				return false;
			}
			return true;
		}

		// Token: 0x040007CD RID: 1997
		private readonly string str;
	}
}

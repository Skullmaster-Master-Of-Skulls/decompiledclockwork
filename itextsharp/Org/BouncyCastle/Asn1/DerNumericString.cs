using System;
using System.Text;

namespace Org.BouncyCastle.Asn1
{
	/// Der NumericString object - this is an ascii string of characters {0,1,2,3,4,5,6,7,8,9, }.
	// Token: 0x0200038C RID: 908
	public class DerNumericString : DerStringBase
	{
		/// return a Numeric string from the passed in object
		///
		/// @exception ArgumentException if the object cannot be converted.
		// Token: 0x06001F97 RID: 8087 RVA: 0x000BC774 File Offset: 0x000BB774
		public static DerNumericString GetInstance(object obj)
		{
			if (obj == null || obj is DerNumericString)
			{
				return (DerNumericString)obj;
			}
			if (obj is Asn1OctetString)
			{
				return new DerNumericString(((Asn1OctetString)obj).GetOctets());
			}
			if (obj is Asn1TaggedObject)
			{
				return DerNumericString.GetInstance(((Asn1TaggedObject)obj).GetObject());
			}
			throw new ArgumentException("illegal object in GetInstance: " + obj.GetType().Name);
		}

		/// return an Numeric string from a tagged object.
		///
		/// @param obj the tagged object holding the object we want
		/// @param explicitly true if the object is meant to be explicitly
		///              tagged false otherwise.
		/// @exception ArgumentException if the tagged object cannot
		///               be converted.
		// Token: 0x06001F98 RID: 8088 RVA: 0x000BC7DF File Offset: 0x000BB7DF
		public static DerNumericString GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return DerNumericString.GetInstance(obj.GetObject());
		}

		/// basic constructor - with bytes.
		// Token: 0x06001F99 RID: 8089 RVA: 0x000BC7EC File Offset: 0x000BB7EC
		public DerNumericString(byte[] str)
			: this(Encoding.ASCII.GetString(str, 0, str.Length), false)
		{
		}

		/// basic constructor -  without validation..
		// Token: 0x06001F9A RID: 8090 RVA: 0x000BC804 File Offset: 0x000BB804
		public DerNumericString(string str)
			: this(str, false)
		{
		}

		/// Constructor with optional validation.
		///
		/// @param string the base string to wrap.
		/// @param validate whether or not to check the string.
		/// @throws ArgumentException if validate is true and the string
		/// contains characters that should not be in a NumericString.
		// Token: 0x06001F9B RID: 8091 RVA: 0x000BC80E File Offset: 0x000BB80E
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

		// Token: 0x06001F9C RID: 8092 RVA: 0x000BC846 File Offset: 0x000BB846
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x000BC84E File Offset: 0x000BB84E
		public byte[] GetOctets()
		{
			return Encoding.ASCII.GetBytes(this.str);
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x000BC860 File Offset: 0x000BB860
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(18, this.GetOctets());
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x000BC870 File Offset: 0x000BB870
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerNumericString derNumericString = asn1Object as DerNumericString;
			return derNumericString != null && this.str.Equals(derNumericString.str);
		}

		/// Return true if the string can be represented as a NumericString ('0'..'9', ' ')
		///
		/// @param str string to validate.
		/// @return true if numeric, fale otherwise.
		// Token: 0x06001FA0 RID: 8096 RVA: 0x000BC89C File Offset: 0x000BB89C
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

		// Token: 0x040015DC RID: 5596
		private readonly string str;
	}
}

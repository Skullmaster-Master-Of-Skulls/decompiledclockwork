using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001BC RID: 444
	public abstract class Asn1OctetString : Asn1Object, Asn1OctetStringParser, IAsn1Convertible
	{
		// Token: 0x06000B1B RID: 2843 RVA: 0x0002D218 File Offset: 0x0002C218
		public static Asn1OctetString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is Asn1OctetString)
			{
				return Asn1OctetString.GetInstance(@object);
			}
			return BerOctetString.FromSequence(Asn1Sequence.GetInstance(@object));
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0002D24C File Offset: 0x0002C24C
		public static Asn1OctetString GetInstance(object obj)
		{
			if (obj == null || obj is Asn1OctetString)
			{
				return (Asn1OctetString)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return Asn1OctetString.GetInstance(((Asn1TaggedObject)obj).GetObject());
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0002D29C File Offset: 0x0002C29C
		internal Asn1OctetString(byte[] str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0002D2C4 File Offset: 0x0002C2C4
		internal Asn1OctetString(Asn1Encodable obj)
		{
			try
			{
				this.str = obj.GetEncoded("DER");
			}
			catch (IOException ex)
			{
				throw new ArgumentException("Error processing object : " + ex.ToString());
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0002D320 File Offset: 0x0002C320
		public Stream GetOctetStream()
		{
			return new MemoryStream(this.str, false);
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x0002D33C File Offset: 0x0002C33C
		public Asn1OctetStringParser Parser
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0002D34C File Offset: 0x0002C34C
		public virtual byte[] GetOctets()
		{
			return this.str;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0002D360 File Offset: 0x0002C360
		protected override int Asn1GetHashCode()
		{
			return Arrays.GetHashCode(this.GetOctets());
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0002D378 File Offset: 0x0002C378
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerOctetString derOctetString = asn1Object as DerOctetString;
			return derOctetString != null && Arrays.AreEqual(this.GetOctets(), derOctetString.GetOctets());
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0002D3A4 File Offset: 0x0002C3A4
		public override string ToString()
		{
			return "#" + Hex.ToHexString(this.str);
		}

		// Token: 0x0400076B RID: 1899
		internal byte[] str;
	}
}

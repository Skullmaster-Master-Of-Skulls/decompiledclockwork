using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000008 RID: 8
	public abstract class Asn1Encodable : IAsn1Convertible
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002534 File Offset: 0x00001534
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			Asn1OutputStream asn1OutputStream = new Asn1OutputStream(memoryStream);
			asn1OutputStream.WriteObject(this);
			return memoryStream.ToArray();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000255C File Offset: 0x0000155C
		public byte[] GetEncoded(string encoding)
		{
			if (encoding.Equals("DER"))
			{
				MemoryStream memoryStream = new MemoryStream();
				DerOutputStream derOutputStream = new DerOutputStream(memoryStream);
				derOutputStream.WriteObject(this);
				return memoryStream.ToArray();
			}
			return this.GetEncoded();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002598 File Offset: 0x00001598
		public byte[] GetDerEncoded()
		{
			byte[] array;
			try
			{
				array = this.GetEncoded("DER");
			}
			catch (IOException)
			{
				array = null;
			}
			return array;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000025D8 File Offset: 0x000015D8
		public sealed override int GetHashCode()
		{
			return this.ToAsn1Object().CallAsn1GetHashCode();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000025F0 File Offset: 0x000015F0
		public sealed override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			IAsn1Convertible asn1Convertible = obj as IAsn1Convertible;
			if (asn1Convertible == null)
			{
				return false;
			}
			Asn1Object asn1Object = this.ToAsn1Object();
			Asn1Object asn1Object2 = asn1Convertible.ToAsn1Object();
			return asn1Object == asn1Object2 || asn1Object.CallAsn1Equals(asn1Object2);
		}

		// Token: 0x0600001B RID: 27
		public abstract Asn1Object ToAsn1Object();

		// Token: 0x04000018 RID: 24
		public const string Der = "DER";

		// Token: 0x04000019 RID: 25
		public const string Ber = "BER";
	}
}

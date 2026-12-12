using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200001E RID: 30
	public abstract class Asn1Object : Asn1Encodable
	{
		// Token: 0x06000097 RID: 151 RVA: 0x000041B0 File Offset: 0x000031B0
		public static Asn1Object FromByteArray(byte[] data)
		{
			Asn1Object asn1Object2;
			try
			{
				MemoryStream memoryStream = new MemoryStream(data, false);
				Asn1InputStream asn1InputStream = new Asn1InputStream(memoryStream, data.Length);
				Asn1Object asn1Object = asn1InputStream.ReadObject();
				if (memoryStream.Position != memoryStream.Length)
				{
					throw new IOException("extra data found after object");
				}
				asn1Object2 = asn1Object;
			}
			catch (InvalidCastException)
			{
				throw new IOException("cannot recognise object in byte array");
			}
			return asn1Object2;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000421C File Offset: 0x0000321C
		public static Asn1Object FromStream(Stream inStr)
		{
			Asn1Object asn1Object;
			try
			{
				asn1Object = new Asn1InputStream(inStr).ReadObject();
			}
			catch (InvalidCastException)
			{
				throw new IOException("cannot recognise object in stream");
			}
			return asn1Object;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004260 File Offset: 0x00003260
		public sealed override Asn1Object ToAsn1Object()
		{
			return this;
		}

		// Token: 0x0600009A RID: 154
		internal abstract void Encode(DerOutputStream derOut);

		// Token: 0x0600009B RID: 155
		protected abstract bool Asn1Equals(Asn1Object asn1Object);

		// Token: 0x0600009C RID: 156
		protected abstract int Asn1GetHashCode();

		// Token: 0x0600009D RID: 157 RVA: 0x00004270 File Offset: 0x00003270
		internal bool CallAsn1Equals(Asn1Object obj)
		{
			return this.Asn1Equals(obj);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004284 File Offset: 0x00003284
		internal int CallAsn1GetHashCode()
		{
			return this.Asn1GetHashCode();
		}
	}
}

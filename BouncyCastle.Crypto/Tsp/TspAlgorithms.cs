using System;
using System.Collections;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x02000612 RID: 1554
	public abstract class TspAlgorithms
	{
		// Token: 0x06003100 RID: 12544 RVA: 0x0010A7F8 File Offset: 0x001097F8
		static TspAlgorithms()
		{
			string[] array = new string[]
			{
				TspAlgorithms.Gost3411,
				TspAlgorithms.MD5,
				TspAlgorithms.Sha1,
				TspAlgorithms.Sha224,
				TspAlgorithms.Sha256,
				TspAlgorithms.Sha384,
				TspAlgorithms.Sha512,
				TspAlgorithms.RipeMD128,
				TspAlgorithms.RipeMD160,
				TspAlgorithms.RipeMD256
			};
			TspAlgorithms.Allowed = Platform.CreateArrayList();
			foreach (string text in array)
			{
				TspAlgorithms.Allowed.Add(text);
			}
		}

		// Token: 0x0400181C RID: 6172
		public static readonly string MD5 = PkcsObjectIdentifiers.MD5.Id;

		// Token: 0x0400181D RID: 6173
		public static readonly string Sha1 = OiwObjectIdentifiers.IdSha1.Id;

		// Token: 0x0400181E RID: 6174
		public static readonly string Sha224 = NistObjectIdentifiers.IdSha224.Id;

		// Token: 0x0400181F RID: 6175
		public static readonly string Sha256 = NistObjectIdentifiers.IdSha256.Id;

		// Token: 0x04001820 RID: 6176
		public static readonly string Sha384 = NistObjectIdentifiers.IdSha384.Id;

		// Token: 0x04001821 RID: 6177
		public static readonly string Sha512 = NistObjectIdentifiers.IdSha512.Id;

		// Token: 0x04001822 RID: 6178
		public static readonly string RipeMD128 = TeleTrusTObjectIdentifiers.RipeMD128.Id;

		// Token: 0x04001823 RID: 6179
		public static readonly string RipeMD160 = TeleTrusTObjectIdentifiers.RipeMD160.Id;

		// Token: 0x04001824 RID: 6180
		public static readonly string RipeMD256 = TeleTrusTObjectIdentifiers.RipeMD256.Id;

		// Token: 0x04001825 RID: 6181
		public static readonly string Gost3411 = CryptoProObjectIdentifiers.GostR3411.Id;

		// Token: 0x04001826 RID: 6182
		public static readonly IList Allowed;
	}
}

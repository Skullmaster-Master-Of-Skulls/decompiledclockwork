using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Kisa;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Ntt;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	// Token: 0x02000605 RID: 1541
	public sealed class WrapperUtilities
	{
		// Token: 0x06003096 RID: 12438 RVA: 0x00108D40 File Offset: 0x00107D40
		private WrapperUtilities()
		{
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x00108D54 File Offset: 0x00107D54
		static WrapperUtilities()
		{
			((WrapperUtilities.WrapAlgorithm)Enums.GetArbitraryValue(typeof(WrapperUtilities.WrapAlgorithm))).ToString();
			WrapperUtilities.algorithms[NistObjectIdentifiers.IdAes128Wrap.Id] = "AESWRAP";
			WrapperUtilities.algorithms[NistObjectIdentifiers.IdAes192Wrap.Id] = "AESWRAP";
			WrapperUtilities.algorithms[NistObjectIdentifiers.IdAes256Wrap.Id] = "AESWRAP";
			WrapperUtilities.algorithms[NttObjectIdentifiers.IdCamellia128Wrap.Id] = "CAMELLIAWRAP";
			WrapperUtilities.algorithms[NttObjectIdentifiers.IdCamellia192Wrap.Id] = "CAMELLIAWRAP";
			WrapperUtilities.algorithms[NttObjectIdentifiers.IdCamellia256Wrap.Id] = "CAMELLIAWRAP";
			WrapperUtilities.algorithms[PkcsObjectIdentifiers.IdAlgCms3DesWrap.Id] = "DESEDEWRAP";
			WrapperUtilities.algorithms["TDEAWRAP"] = "DESEDEWRAP";
			WrapperUtilities.algorithms[PkcsObjectIdentifiers.IdAlgCmsRC2Wrap.Id] = "RC2WRAP";
			WrapperUtilities.algorithms[KisaObjectIdentifiers.IdNpkiAppCmsSeedWrap.Id] = "SEEDWRAP";
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x00108E80 File Offset: 0x00107E80
		public static IWrapper GetWrapper(DerObjectIdentifier oid)
		{
			return WrapperUtilities.GetWrapper(oid.Id);
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x00108E98 File Offset: 0x00107E98
		public static IWrapper GetWrapper(string algorithm)
		{
			string text = Platform.ToUpperInvariant(algorithm);
			string text2 = (string)WrapperUtilities.algorithms[text];
			if (text2 == null)
			{
				text2 = text;
			}
			try
			{
				switch ((WrapperUtilities.WrapAlgorithm)Enums.GetEnumValue(typeof(WrapperUtilities.WrapAlgorithm), text2))
				{
				case WrapperUtilities.WrapAlgorithm.AESWRAP:
					return new AesWrapEngine();
				case WrapperUtilities.WrapAlgorithm.CAMELLIAWRAP:
					return new CamelliaWrapEngine();
				case WrapperUtilities.WrapAlgorithm.DESEDEWRAP:
					return new DesEdeWrapEngine();
				case WrapperUtilities.WrapAlgorithm.RC2WRAP:
					return new RC2WrapEngine();
				case WrapperUtilities.WrapAlgorithm.SEEDWRAP:
					return new SeedWrapEngine();
				case WrapperUtilities.WrapAlgorithm.DESEDERFC3211WRAP:
					return new Rfc3211WrapEngine(new DesEdeEngine());
				case WrapperUtilities.WrapAlgorithm.AESRFC3211WRAP:
					return new Rfc3211WrapEngine(new AesFastEngine());
				case WrapperUtilities.WrapAlgorithm.CAMELLIARFC3211WRAP:
					return new Rfc3211WrapEngine(new CamelliaEngine());
				}
			}
			catch (ArgumentException)
			{
			}
			IBufferedCipher cipher = CipherUtilities.GetCipher(algorithm);
			if (cipher != null)
			{
				return new WrapperUtilities.BufferedCipherWrapper(cipher);
			}
			throw new SecurityUtilityException("Wrapper " + algorithm + " not recognised.");
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x00108FA8 File Offset: 0x00107FA8
		public static string GetAlgorithmName(DerObjectIdentifier oid)
		{
			return (string)WrapperUtilities.algorithms[oid.Id];
		}

		// Token: 0x040017EB RID: 6123
		private static readonly IDictionary algorithms = Platform.CreateHashtable();

		// Token: 0x02000606 RID: 1542
		private enum WrapAlgorithm
		{
			// Token: 0x040017ED RID: 6125
			AESWRAP,
			// Token: 0x040017EE RID: 6126
			CAMELLIAWRAP,
			// Token: 0x040017EF RID: 6127
			DESEDEWRAP,
			// Token: 0x040017F0 RID: 6128
			RC2WRAP,
			// Token: 0x040017F1 RID: 6129
			SEEDWRAP,
			// Token: 0x040017F2 RID: 6130
			DESEDERFC3211WRAP,
			// Token: 0x040017F3 RID: 6131
			AESRFC3211WRAP,
			// Token: 0x040017F4 RID: 6132
			CAMELLIARFC3211WRAP
		}

		// Token: 0x02000607 RID: 1543
		private class BufferedCipherWrapper : IWrapper
		{
			// Token: 0x0600309B RID: 12443 RVA: 0x00108FCC File Offset: 0x00107FCC
			public BufferedCipherWrapper(IBufferedCipher cipher)
			{
				this.cipher = cipher;
			}

			// Token: 0x170007E8 RID: 2024
			// (get) Token: 0x0600309C RID: 12444 RVA: 0x00108FE8 File Offset: 0x00107FE8
			public string AlgorithmName
			{
				get
				{
					return this.cipher.AlgorithmName;
				}
			}

			// Token: 0x0600309D RID: 12445 RVA: 0x00109000 File Offset: 0x00108000
			public void Init(bool forWrapping, ICipherParameters parameters)
			{
				this.forWrapping = forWrapping;
				this.cipher.Init(forWrapping, parameters);
			}

			// Token: 0x0600309E RID: 12446 RVA: 0x00109024 File Offset: 0x00108024
			public byte[] Wrap(byte[] input, int inOff, int length)
			{
				if (!this.forWrapping)
				{
					throw new InvalidOperationException("Not initialised for wrapping");
				}
				return this.cipher.DoFinal(input, inOff, length);
			}

			// Token: 0x0600309F RID: 12447 RVA: 0x00109054 File Offset: 0x00108054
			public byte[] Unwrap(byte[] input, int inOff, int length)
			{
				if (this.forWrapping)
				{
					throw new InvalidOperationException("Not initialised for unwrapping");
				}
				return this.cipher.DoFinal(input, inOff, length);
			}

			// Token: 0x040017F5 RID: 6133
			private readonly IBufferedCipher cipher;

			// Token: 0x040017F6 RID: 6134
			private bool forWrapping;
		}
	}
}

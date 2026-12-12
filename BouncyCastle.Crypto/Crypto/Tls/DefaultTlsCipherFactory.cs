using System;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000439 RID: 1081
	public class DefaultTlsCipherFactory : AbstractTlsCipherFactory
	{
		// Token: 0x06001CDB RID: 7387 RVA: 0x00098F04 File Offset: 0x00097F04
		public override TlsCipher CreateCipher(TlsContext context, int encryptionAlgorithm, int macAlgorithm)
		{
			switch (encryptionAlgorithm)
			{
			case 0:
				return this.CreateNullCipher(context, macAlgorithm);
			case 1:
			case 3:
			case 4:
			case 5:
			case 6:
				break;
			case 2:
				return this.CreateRC4Cipher(context, 16, macAlgorithm);
			case 7:
				return this.CreateDesEdeCipher(context, macAlgorithm);
			case 8:
				return this.CreateAESCipher(context, 16, macAlgorithm);
			case 9:
				return this.CreateAESCipher(context, 32, macAlgorithm);
			case 10:
				return this.CreateCipher_Aes_Gcm(context, 16, 16);
			case 11:
				return this.CreateCipher_Aes_Gcm(context, 32, 16);
			case 12:
				return this.CreateCamelliaCipher(context, 16, macAlgorithm);
			case 13:
				return this.CreateCamelliaCipher(context, 32, macAlgorithm);
			case 14:
				return this.CreateSeedCipher(context, macAlgorithm);
			case 15:
				return this.CreateCipher_Aes_Ccm(context, 16, 16);
			case 16:
				return this.CreateCipher_Aes_Ccm(context, 16, 8);
			case 17:
				return this.CreateCipher_Aes_Ccm(context, 32, 16);
			case 18:
				return this.CreateCipher_Aes_Ccm(context, 32, 8);
			case 19:
				return this.CreateCipher_Camellia_Gcm(context, 16, 16);
			case 20:
				return this.CreateCipher_Camellia_Gcm(context, 32, 16);
			default:
				switch (encryptionAlgorithm)
				{
				case 100:
					return this.CreateSalsa20Cipher(context, 12, 32, macAlgorithm);
				case 101:
					return this.CreateSalsa20Cipher(context, 20, 32, macAlgorithm);
				case 102:
					return this.CreateChaCha20Poly1305(context);
				}
				break;
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x00099060 File Offset: 0x00098060
		protected virtual TlsBlockCipher CreateAESCipher(TlsContext context, int cipherKeySize, int macAlgorithm)
		{
			return new TlsBlockCipher(context, this.CreateAesBlockCipher(), this.CreateAesBlockCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), cipherKeySize);
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x00099090 File Offset: 0x00098090
		protected virtual TlsBlockCipher CreateCamelliaCipher(TlsContext context, int cipherKeySize, int macAlgorithm)
		{
			return new TlsBlockCipher(context, this.CreateCamelliaBlockCipher(), this.CreateCamelliaBlockCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), cipherKeySize);
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x000990C0 File Offset: 0x000980C0
		protected virtual TlsCipher CreateChaCha20Poly1305(TlsContext context)
		{
			return new Chacha20Poly1305(context);
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x000990D4 File Offset: 0x000980D4
		protected virtual TlsAeadCipher CreateCipher_Aes_Ccm(TlsContext context, int cipherKeySize, int macSize)
		{
			return new TlsAeadCipher(context, this.CreateAeadBlockCipher_Aes_Ccm(), this.CreateAeadBlockCipher_Aes_Ccm(), cipherKeySize, macSize);
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x000990F8 File Offset: 0x000980F8
		protected virtual TlsAeadCipher CreateCipher_Aes_Gcm(TlsContext context, int cipherKeySize, int macSize)
		{
			return new TlsAeadCipher(context, this.CreateAeadBlockCipher_Aes_Gcm(), this.CreateAeadBlockCipher_Aes_Gcm(), cipherKeySize, macSize);
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x0009911C File Offset: 0x0009811C
		protected virtual TlsAeadCipher CreateCipher_Camellia_Gcm(TlsContext context, int cipherKeySize, int macSize)
		{
			return new TlsAeadCipher(context, this.CreateAeadBlockCipher_Camellia_Gcm(), this.CreateAeadBlockCipher_Camellia_Gcm(), cipherKeySize, macSize);
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x00099140 File Offset: 0x00098140
		protected virtual TlsBlockCipher CreateDesEdeCipher(TlsContext context, int macAlgorithm)
		{
			return new TlsBlockCipher(context, this.CreateDesEdeBlockCipher(), this.CreateDesEdeBlockCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), 24);
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00099170 File Offset: 0x00098170
		protected virtual TlsNullCipher CreateNullCipher(TlsContext context, int macAlgorithm)
		{
			return new TlsNullCipher(context, this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm));
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x00099194 File Offset: 0x00098194
		protected virtual TlsStreamCipher CreateRC4Cipher(TlsContext context, int cipherKeySize, int macAlgorithm)
		{
			return new TlsStreamCipher(context, this.CreateRC4StreamCipher(), this.CreateRC4StreamCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), cipherKeySize, false);
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x000991C4 File Offset: 0x000981C4
		protected virtual TlsStreamCipher CreateSalsa20Cipher(TlsContext context, int rounds, int cipherKeySize, int macAlgorithm)
		{
			return new TlsStreamCipher(context, this.CreateSalsa20StreamCipher(rounds), this.CreateSalsa20StreamCipher(rounds), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), cipherKeySize, true);
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x000991F8 File Offset: 0x000981F8
		protected virtual TlsBlockCipher CreateSeedCipher(TlsContext context, int macAlgorithm)
		{
			return new TlsBlockCipher(context, this.CreateSeedBlockCipher(), this.CreateSeedBlockCipher(), this.CreateHMacDigest(macAlgorithm), this.CreateHMacDigest(macAlgorithm), 16);
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00099228 File Offset: 0x00098228
		protected virtual IBlockCipher CreateAesEngine()
		{
			return new AesEngine();
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x0009923C File Offset: 0x0009823C
		protected virtual IBlockCipher CreateCamelliaEngine()
		{
			return new CamelliaEngine();
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x00099250 File Offset: 0x00098250
		protected virtual IBlockCipher CreateAesBlockCipher()
		{
			return new CbcBlockCipher(this.CreateAesEngine());
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00099268 File Offset: 0x00098268
		protected virtual IAeadBlockCipher CreateAeadBlockCipher_Aes_Ccm()
		{
			return new CcmBlockCipher(this.CreateAesEngine());
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x00099280 File Offset: 0x00098280
		protected virtual IAeadBlockCipher CreateAeadBlockCipher_Aes_Gcm()
		{
			return new GcmBlockCipher(this.CreateAesEngine());
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x00099298 File Offset: 0x00098298
		protected virtual IAeadBlockCipher CreateAeadBlockCipher_Camellia_Gcm()
		{
			return new GcmBlockCipher(this.CreateCamelliaEngine());
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x000992B0 File Offset: 0x000982B0
		protected virtual IBlockCipher CreateCamelliaBlockCipher()
		{
			return new CbcBlockCipher(this.CreateCamelliaEngine());
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000992C8 File Offset: 0x000982C8
		protected virtual IBlockCipher CreateDesEdeBlockCipher()
		{
			return new CbcBlockCipher(new DesEdeEngine());
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x000992E0 File Offset: 0x000982E0
		protected virtual IStreamCipher CreateRC4StreamCipher()
		{
			return new RC4Engine();
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x000992F4 File Offset: 0x000982F4
		protected virtual IStreamCipher CreateSalsa20StreamCipher(int rounds)
		{
			return new Salsa20Engine(rounds);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00099308 File Offset: 0x00098308
		protected virtual IBlockCipher CreateSeedBlockCipher()
		{
			return new CbcBlockCipher(new SeedEngine());
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x00099320 File Offset: 0x00098320
		protected virtual IDigest CreateHMacDigest(int macAlgorithm)
		{
			switch (macAlgorithm)
			{
			case 0:
				return null;
			case 1:
				return TlsUtilities.CreateHash(1);
			case 2:
				return TlsUtilities.CreateHash(2);
			case 3:
				return TlsUtilities.CreateHash(4);
			case 4:
				return TlsUtilities.CreateHash(5);
			case 5:
				return TlsUtilities.CreateHash(6);
			default:
				throw new TlsFatalAlert(80);
			}
		}
	}
}

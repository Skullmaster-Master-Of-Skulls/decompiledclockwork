using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200049E RID: 1182
	public class TlsPskKeyExchange : AbstractTlsKeyExchange
	{
		// Token: 0x06001FAB RID: 8107 RVA: 0x000A5A8C File Offset: 0x000A4A8C
		public TlsPskKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, TlsPskIdentity pskIdentity, TlsPskIdentityManager pskIdentityManager, DHParameters dhParameters, int[] namedCurves, byte[] clientECPointFormats, byte[] serverECPointFormats)
			: base(keyExchange, supportedSignatureAlgorithms)
		{
			switch (keyExchange)
			{
			case 13:
			case 14:
			case 15:
				break;
			default:
				if (keyExchange != 24)
				{
					throw new InvalidOperationException("unsupported key exchange algorithm");
				}
				break;
			}
			this.mPskIdentity = pskIdentity;
			this.mPskIdentityManager = pskIdentityManager;
			this.mDHParameters = dhParameters;
			this.mNamedCurves = namedCurves;
			this.mClientECPointFormats = clientECPointFormats;
			this.mServerECPointFormats = serverECPointFormats;
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x000A5B38 File Offset: 0x000A4B38
		public override void SkipServerCredentials()
		{
			if (this.mKeyExchange == 15)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x000A5B58 File Offset: 0x000A4B58
		public override void ProcessServerCredentials(TlsCredentials serverCredentials)
		{
			if (!(serverCredentials is TlsEncryptionCredentials))
			{
				throw new TlsFatalAlert(80);
			}
			this.ProcessServerCertificate(serverCredentials.Certificate);
			this.mServerCredentials = (TlsEncryptionCredentials)serverCredentials;
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x000A5B90 File Offset: 0x000A4B90
		public override byte[] GenerateServerKeyExchange()
		{
			this.mPskIdentityHint = this.mPskIdentityManager.GetHint();
			if (this.mPskIdentityHint == null && !this.RequiresServerKeyExchange)
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream();
			if (this.mPskIdentityHint == null)
			{
				TlsUtilities.WriteOpaque16(TlsUtilities.EmptyBytes, memoryStream);
			}
			else
			{
				TlsUtilities.WriteOpaque16(this.mPskIdentityHint, memoryStream);
			}
			if (this.mKeyExchange == 14)
			{
				if (this.mDHParameters == null)
				{
					throw new TlsFatalAlert(80);
				}
				this.mDHAgreePrivateKey = TlsDHUtilities.GenerateEphemeralServerKeyExchange(this.mContext.SecureRandom, this.mDHParameters, memoryStream);
			}
			else if (this.mKeyExchange == 24)
			{
				this.mECAgreePrivateKey = TlsEccUtilities.GenerateEphemeralServerKeyExchange(this.mContext.SecureRandom, this.mNamedCurves, this.mClientECPointFormats, memoryStream);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x000A5C54 File Offset: 0x000A4C54
		public override void ProcessServerCertificate(Certificate serverCertificate)
		{
			if (this.mKeyExchange != 15)
			{
				throw new TlsFatalAlert(10);
			}
			if (serverCertificate.IsEmpty)
			{
				throw new TlsFatalAlert(42);
			}
			X509CertificateStructure certificateAt = serverCertificate.GetCertificateAt(0);
			SubjectPublicKeyInfo subjectPublicKeyInfo = certificateAt.SubjectPublicKeyInfo;
			try
			{
				this.mServerPublicKey = PublicKeyFactory.CreateKey(subjectPublicKeyInfo);
			}
			catch (Exception ex)
			{
				throw new TlsFatalAlert(43, ex);
			}
			if (this.mServerPublicKey.IsPrivate)
			{
				throw new TlsFatalAlert(80);
			}
			this.mRsaServerPublicKey = this.ValidateRsaPublicKey((RsaKeyParameters)this.mServerPublicKey);
			TlsUtilities.ValidateKeyUsage(certificateAt, 32);
			base.ProcessServerCertificate(serverCertificate);
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x000A5D04 File Offset: 0x000A4D04
		public override bool RequiresServerKeyExchange
		{
			get
			{
				int mKeyExchange = this.mKeyExchange;
				return mKeyExchange == 14 || mKeyExchange == 24;
			}
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x000A5D28 File Offset: 0x000A4D28
		public override void ProcessServerKeyExchange(Stream input)
		{
			this.mPskIdentityHint = TlsUtilities.ReadOpaque16(input);
			if (this.mKeyExchange == 14)
			{
				ServerDHParams serverDHParams = ServerDHParams.Parse(input);
				this.mDHAgreePublicKey = TlsDHUtilities.ValidateDHPublicKey(serverDHParams.PublicKey);
				this.mDHParameters = this.mDHAgreePublicKey.Parameters;
				return;
			}
			if (this.mKeyExchange == 24)
			{
				ECDomainParameters ecdomainParameters = TlsEccUtilities.ReadECParameters(this.mNamedCurves, this.mClientECPointFormats, input);
				byte[] array = TlsUtilities.ReadOpaque8(input);
				this.mECAgreePublicKey = TlsEccUtilities.ValidateECPublicKey(TlsEccUtilities.DeserializeECPublicKey(this.mClientECPointFormats, ecdomainParameters, array));
			}
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x000A5DB4 File Offset: 0x000A4DB4
		public override void ValidateCertificateRequest(CertificateRequest certificateRequest)
		{
			throw new TlsFatalAlert(10);
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x000A5DC8 File Offset: 0x000A4DC8
		public override void ProcessClientCredentials(TlsCredentials clientCredentials)
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x000A5DDC File Offset: 0x000A4DDC
		public override void GenerateClientKeyExchange(Stream output)
		{
			if (this.mPskIdentityHint == null)
			{
				this.mPskIdentity.SkipIdentityHint();
			}
			else
			{
				this.mPskIdentity.NotifyIdentityHint(this.mPskIdentityHint);
			}
			byte[] pskIdentity = this.mPskIdentity.GetPskIdentity();
			if (pskIdentity == null)
			{
				throw new TlsFatalAlert(80);
			}
			this.mPsk = this.mPskIdentity.GetPsk();
			if (this.mPsk == null)
			{
				throw new TlsFatalAlert(80);
			}
			TlsUtilities.WriteOpaque16(pskIdentity, output);
			this.mContext.SecurityParameters.pskIdentity = pskIdentity;
			if (this.mKeyExchange == 14)
			{
				this.mDHAgreePrivateKey = TlsDHUtilities.GenerateEphemeralClientKeyExchange(this.mContext.SecureRandom, this.mDHParameters, output);
				return;
			}
			if (this.mKeyExchange == 24)
			{
				this.mECAgreePrivateKey = TlsEccUtilities.GenerateEphemeralClientKeyExchange(this.mContext.SecureRandom, this.mServerECPointFormats, this.mECAgreePublicKey.Parameters, output);
				return;
			}
			if (this.mKeyExchange == 15)
			{
				this.mPremasterSecret = TlsRsaUtilities.GenerateEncryptedPreMasterSecret(this.mContext, this.mRsaServerPublicKey, output);
			}
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x000A5EDC File Offset: 0x000A4EDC
		public override void ProcessClientKeyExchange(Stream input)
		{
			byte[] array = TlsUtilities.ReadOpaque16(input);
			this.mPsk = this.mPskIdentityManager.GetPsk(array);
			if (this.mPsk == null)
			{
				throw new TlsFatalAlert(115);
			}
			this.mContext.SecurityParameters.pskIdentity = array;
			if (this.mKeyExchange == 14)
			{
				BigInteger bigInteger = TlsDHUtilities.ReadDHParameter(input);
				this.mDHAgreePublicKey = TlsDHUtilities.ValidateDHPublicKey(new DHPublicKeyParameters(bigInteger, this.mDHParameters));
				return;
			}
			if (this.mKeyExchange == 24)
			{
				byte[] array2 = TlsUtilities.ReadOpaque8(input);
				ECDomainParameters parameters = this.mECAgreePrivateKey.Parameters;
				this.mECAgreePublicKey = TlsEccUtilities.ValidateECPublicKey(TlsEccUtilities.DeserializeECPublicKey(this.mServerECPointFormats, parameters, array2));
				return;
			}
			if (this.mKeyExchange == 15)
			{
				byte[] array3;
				if (TlsUtilities.IsSsl(this.mContext))
				{
					array3 = Streams.ReadAll(input);
				}
				else
				{
					array3 = TlsUtilities.ReadOpaque16(input);
				}
				this.mPremasterSecret = this.mServerCredentials.DecryptPreMasterSecret(array3);
			}
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x000A5FC0 File Offset: 0x000A4FC0
		public override byte[] GeneratePremasterSecret()
		{
			byte[] array = this.GenerateOtherSecret(this.mPsk.Length);
			MemoryStream memoryStream = new MemoryStream(4 + array.Length + this.mPsk.Length);
			TlsUtilities.WriteOpaque16(array, memoryStream);
			TlsUtilities.WriteOpaque16(this.mPsk, memoryStream);
			Arrays.Fill(this.mPsk, 0);
			this.mPsk = null;
			return memoryStream.ToArray();
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x000A601C File Offset: 0x000A501C
		protected virtual byte[] GenerateOtherSecret(int pskLength)
		{
			if (this.mKeyExchange == 14)
			{
				if (this.mDHAgreePrivateKey != null)
				{
					return TlsDHUtilities.CalculateDHBasicAgreement(this.mDHAgreePublicKey, this.mDHAgreePrivateKey);
				}
				throw new TlsFatalAlert(80);
			}
			else if (this.mKeyExchange == 24)
			{
				if (this.mECAgreePrivateKey != null)
				{
					return TlsEccUtilities.CalculateECDHBasicAgreement(this.mECAgreePublicKey, this.mECAgreePrivateKey);
				}
				throw new TlsFatalAlert(80);
			}
			else
			{
				if (this.mKeyExchange == 15)
				{
					return this.mPremasterSecret;
				}
				return new byte[pskLength];
			}
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x000A6098 File Offset: 0x000A5098
		protected virtual RsaKeyParameters ValidateRsaPublicKey(RsaKeyParameters key)
		{
			if (!key.Exponent.IsProbablePrime(2))
			{
				throw new TlsFatalAlert(47);
			}
			return key;
		}

		// Token: 0x0400144F RID: 5199
		protected TlsPskIdentity mPskIdentity;

		// Token: 0x04001450 RID: 5200
		protected TlsPskIdentityManager mPskIdentityManager;

		// Token: 0x04001451 RID: 5201
		protected DHParameters mDHParameters;

		// Token: 0x04001452 RID: 5202
		protected int[] mNamedCurves;

		// Token: 0x04001453 RID: 5203
		protected byte[] mClientECPointFormats;

		// Token: 0x04001454 RID: 5204
		protected byte[] mServerECPointFormats;

		// Token: 0x04001455 RID: 5205
		protected byte[] mPskIdentityHint = null;

		// Token: 0x04001456 RID: 5206
		protected byte[] mPsk = null;

		// Token: 0x04001457 RID: 5207
		protected DHPrivateKeyParameters mDHAgreePrivateKey = null;

		// Token: 0x04001458 RID: 5208
		protected DHPublicKeyParameters mDHAgreePublicKey = null;

		// Token: 0x04001459 RID: 5209
		protected ECPrivateKeyParameters mECAgreePrivateKey = null;

		// Token: 0x0400145A RID: 5210
		protected ECPublicKeyParameters mECAgreePublicKey = null;

		// Token: 0x0400145B RID: 5211
		protected AsymmetricKeyParameter mServerPublicKey = null;

		// Token: 0x0400145C RID: 5212
		protected RsaKeyParameters mRsaServerPublicKey = null;

		// Token: 0x0400145D RID: 5213
		protected TlsEncryptionCredentials mServerCredentials = null;

		// Token: 0x0400145E RID: 5214
		protected byte[] mPremasterSecret;
	}
}

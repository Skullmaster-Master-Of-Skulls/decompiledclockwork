using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Agreement.Srp;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004A7 RID: 1191
	public class TlsSrpKeyExchange : AbstractTlsKeyExchange
	{
		// Token: 0x06001FEF RID: 8175 RVA: 0x000A75B4 File Offset: 0x000A65B4
		protected static TlsSigner CreateSigner(int keyExchange)
		{
			switch (keyExchange)
			{
			case 21:
				return null;
			case 22:
				return new TlsDssSigner();
			case 23:
				return new TlsRsaSigner();
			default:
				throw new ArgumentException("unsupported key exchange algorithm");
			}
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x000A75F4 File Offset: 0x000A65F4
		[Obsolete("Use constructor taking an explicit 'groupVerifier' argument")]
		public TlsSrpKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, byte[] identity, byte[] password)
			: this(keyExchange, supportedSignatureAlgorithms, new DefaultTlsSrpGroupVerifier(), identity, password)
		{
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x000A7614 File Offset: 0x000A6614
		public TlsSrpKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, TlsSrpGroupVerifier groupVerifier, byte[] identity, byte[] password)
		{
			this.mServerPublicKey = null;
			this.mSrpGroup = null;
			this.mSrpClient = null;
			this.mSrpServer = null;
			this.mSrpPeerCredentials = null;
			this.mSrpVerifier = null;
			this.mSrpSalt = null;
			this.mServerCredentials = null;
			base..ctor(keyExchange, supportedSignatureAlgorithms);
			this.mTlsSigner = TlsSrpKeyExchange.CreateSigner(keyExchange);
			this.mGroupVerifier = groupVerifier;
			this.mIdentity = identity;
			this.mPassword = password;
			this.mSrpClient = new Srp6Client();
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x000A7690 File Offset: 0x000A6690
		public TlsSrpKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, byte[] identity, TlsSrpLoginParameters loginParameters)
		{
			this.mServerPublicKey = null;
			this.mSrpGroup = null;
			this.mSrpClient = null;
			this.mSrpServer = null;
			this.mSrpPeerCredentials = null;
			this.mSrpVerifier = null;
			this.mSrpSalt = null;
			this.mServerCredentials = null;
			base..ctor(keyExchange, supportedSignatureAlgorithms);
			this.mTlsSigner = TlsSrpKeyExchange.CreateSigner(keyExchange);
			this.mIdentity = identity;
			this.mSrpServer = new Srp6Server();
			this.mSrpGroup = loginParameters.Group;
			this.mSrpVerifier = loginParameters.Verifier;
			this.mSrpSalt = loginParameters.Salt;
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x000A7724 File Offset: 0x000A6724
		public override void Init(TlsContext context)
		{
			base.Init(context);
			if (this.mTlsSigner != null)
			{
				this.mTlsSigner.Init(context);
			}
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x000A774C File Offset: 0x000A674C
		public override void SkipServerCredentials()
		{
			if (this.mTlsSigner != null)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x000A776C File Offset: 0x000A676C
		public override void ProcessServerCertificate(Certificate serverCertificate)
		{
			if (this.mTlsSigner == null)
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
			if (!this.mTlsSigner.IsValidPublicKey(this.mServerPublicKey))
			{
				throw new TlsFatalAlert(46);
			}
			TlsUtilities.ValidateKeyUsage(certificateAt, 128);
			base.ProcessServerCertificate(serverCertificate);
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x000A780C File Offset: 0x000A680C
		public override void ProcessServerCredentials(TlsCredentials serverCredentials)
		{
			if (this.mKeyExchange == 21 || !(serverCredentials is TlsSignerCredentials))
			{
				throw new TlsFatalAlert(80);
			}
			this.ProcessServerCertificate(serverCredentials.Certificate);
			this.mServerCredentials = (TlsSignerCredentials)serverCredentials;
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x000A784C File Offset: 0x000A684C
		public override bool RequiresServerKeyExchange
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x000A785C File Offset: 0x000A685C
		public override byte[] GenerateServerKeyExchange()
		{
			this.mSrpServer.Init(this.mSrpGroup, this.mSrpVerifier, TlsUtilities.CreateHash(2), this.mContext.SecureRandom);
			BigInteger bigInteger = this.mSrpServer.GenerateServerCredentials();
			ServerSrpParams serverSrpParams = new ServerSrpParams(this.mSrpGroup.N, this.mSrpGroup.G, this.mSrpSalt, bigInteger);
			DigestInputBuffer digestInputBuffer = new DigestInputBuffer();
			serverSrpParams.Encode(digestInputBuffer);
			if (this.mServerCredentials != null)
			{
				SignatureAndHashAlgorithm signatureAndHashAlgorithm = TlsUtilities.GetSignatureAndHashAlgorithm(this.mContext, this.mServerCredentials);
				IDigest digest = TlsUtilities.CreateHash(signatureAndHashAlgorithm);
				SecurityParameters securityParameters = this.mContext.SecurityParameters;
				digest.BlockUpdate(securityParameters.clientRandom, 0, securityParameters.clientRandom.Length);
				digest.BlockUpdate(securityParameters.serverRandom, 0, securityParameters.serverRandom.Length);
				digestInputBuffer.UpdateDigest(digest);
				byte[] array = new byte[digest.GetDigestSize()];
				digest.DoFinal(array, 0);
				byte[] array2 = this.mServerCredentials.GenerateCertificateSignature(array);
				DigitallySigned digitallySigned = new DigitallySigned(signatureAndHashAlgorithm, array2);
				digitallySigned.Encode(digestInputBuffer);
			}
			return digestInputBuffer.ToArray();
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x000A7978 File Offset: 0x000A6978
		public override void ProcessServerKeyExchange(Stream input)
		{
			SecurityParameters securityParameters = this.mContext.SecurityParameters;
			SignerInputBuffer signerInputBuffer = null;
			Stream stream = input;
			if (this.mTlsSigner != null)
			{
				signerInputBuffer = new SignerInputBuffer();
				stream = new TeeInputStream(input, signerInputBuffer);
			}
			ServerSrpParams serverSrpParams = ServerSrpParams.Parse(stream);
			if (signerInputBuffer != null)
			{
				DigitallySigned digitallySigned = this.ParseSignature(input);
				ISigner signer = this.InitVerifyer(this.mTlsSigner, digitallySigned.Algorithm, securityParameters);
				signerInputBuffer.UpdateSigner(signer);
				if (!signer.VerifySignature(digitallySigned.Signature))
				{
					throw new TlsFatalAlert(51);
				}
			}
			this.mSrpGroup = new Srp6GroupParameters(serverSrpParams.N, serverSrpParams.G);
			if (!this.mGroupVerifier.Accept(this.mSrpGroup))
			{
				throw new TlsFatalAlert(71);
			}
			this.mSrpSalt = serverSrpParams.S;
			try
			{
				this.mSrpPeerCredentials = Srp6Utilities.ValidatePublicValue(this.mSrpGroup.N, serverSrpParams.B);
			}
			catch (CryptoException ex)
			{
				throw new TlsFatalAlert(47, ex);
			}
			this.mSrpClient.Init(this.mSrpGroup, TlsUtilities.CreateHash(2), this.mContext.SecureRandom);
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000A7A9C File Offset: 0x000A6A9C
		public override void ValidateCertificateRequest(CertificateRequest certificateRequest)
		{
			throw new TlsFatalAlert(10);
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x000A7AB0 File Offset: 0x000A6AB0
		public override void ProcessClientCredentials(TlsCredentials clientCredentials)
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000A7AC4 File Offset: 0x000A6AC4
		public override void GenerateClientKeyExchange(Stream output)
		{
			BigInteger bigInteger = this.mSrpClient.GenerateClientCredentials(this.mSrpSalt, this.mIdentity, this.mPassword);
			TlsSrpUtilities.WriteSrpParameter(bigInteger, output);
			this.mContext.SecurityParameters.srpIdentity = Arrays.Clone(this.mIdentity);
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000A7B14 File Offset: 0x000A6B14
		public override void ProcessClientKeyExchange(Stream input)
		{
			try
			{
				this.mSrpPeerCredentials = Srp6Utilities.ValidatePublicValue(this.mSrpGroup.N, TlsSrpUtilities.ReadSrpParameter(input));
			}
			catch (CryptoException ex)
			{
				throw new TlsFatalAlert(47, ex);
			}
			this.mContext.SecurityParameters.srpIdentity = Arrays.Clone(this.mIdentity);
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000A7B80 File Offset: 0x000A6B80
		public override byte[] GeneratePremasterSecret()
		{
			byte[] array;
			try
			{
				BigInteger bigInteger = ((this.mSrpServer != null) ? this.mSrpServer.CalculateSecret(this.mSrpPeerCredentials) : this.mSrpClient.CalculateSecret(this.mSrpPeerCredentials));
				array = BigIntegers.AsUnsignedByteArray(bigInteger);
			}
			catch (CryptoException ex)
			{
				throw new TlsFatalAlert(47, ex);
			}
			return array;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000A7BEC File Offset: 0x000A6BEC
		protected virtual ISigner InitVerifyer(TlsSigner tlsSigner, SignatureAndHashAlgorithm algorithm, SecurityParameters securityParameters)
		{
			ISigner signer = tlsSigner.CreateVerifyer(algorithm, this.mServerPublicKey);
			signer.BlockUpdate(securityParameters.clientRandom, 0, securityParameters.clientRandom.Length);
			signer.BlockUpdate(securityParameters.serverRandom, 0, securityParameters.serverRandom.Length);
			return signer;
		}

		// Token: 0x0400146C RID: 5228
		protected TlsSigner mTlsSigner;

		// Token: 0x0400146D RID: 5229
		protected TlsSrpGroupVerifier mGroupVerifier;

		// Token: 0x0400146E RID: 5230
		protected byte[] mIdentity;

		// Token: 0x0400146F RID: 5231
		protected byte[] mPassword;

		// Token: 0x04001470 RID: 5232
		protected AsymmetricKeyParameter mServerPublicKey;

		// Token: 0x04001471 RID: 5233
		protected Srp6GroupParameters mSrpGroup;

		// Token: 0x04001472 RID: 5234
		protected Srp6Client mSrpClient;

		// Token: 0x04001473 RID: 5235
		protected Srp6Server mSrpServer;

		// Token: 0x04001474 RID: 5236
		protected BigInteger mSrpPeerCredentials;

		// Token: 0x04001475 RID: 5237
		protected BigInteger mSrpVerifier;

		// Token: 0x04001476 RID: 5238
		protected byte[] mSrpSalt;

		// Token: 0x04001477 RID: 5239
		protected TlsSignerCredentials mServerCredentials;
	}
}

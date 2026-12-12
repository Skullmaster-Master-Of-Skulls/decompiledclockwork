using System;
using System.Collections;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000415 RID: 1045
	public abstract class AbstractTlsKeyExchange : TlsKeyExchange
	{
		// Token: 0x06001BF8 RID: 7160 RVA: 0x00096EDC File Offset: 0x00095EDC
		protected AbstractTlsKeyExchange(int keyExchange, IList supportedSignatureAlgorithms)
		{
			this.mKeyExchange = keyExchange;
			this.mSupportedSignatureAlgorithms = supportedSignatureAlgorithms;
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x00096F00 File Offset: 0x00095F00
		protected virtual DigitallySigned ParseSignature(Stream input)
		{
			DigitallySigned digitallySigned = DigitallySigned.Parse(this.mContext, input);
			SignatureAndHashAlgorithm algorithm = digitallySigned.Algorithm;
			if (algorithm != null)
			{
				TlsUtilities.VerifySupportedSignatureAlgorithm(this.mSupportedSignatureAlgorithms, algorithm);
			}
			return digitallySigned;
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00096F34 File Offset: 0x00095F34
		public virtual void Init(TlsContext context)
		{
			this.mContext = context;
			ProtocolVersion clientVersion = context.ClientVersion;
			if (TlsUtilities.IsSignatureAlgorithmsExtensionAllowed(clientVersion))
			{
				if (this.mSupportedSignatureAlgorithms == null)
				{
					switch (this.mKeyExchange)
					{
					case 1:
					case 5:
					case 9:
					case 15:
					case 18:
					case 19:
					case 23:
						this.mSupportedSignatureAlgorithms = TlsUtilities.GetDefaultRsaSignatureAlgorithms();
						return;
					case 3:
					case 7:
					case 22:
						this.mSupportedSignatureAlgorithms = TlsUtilities.GetDefaultDssSignatureAlgorithms();
						return;
					case 13:
					case 14:
					case 21:
					case 24:
						return;
					case 16:
					case 17:
						this.mSupportedSignatureAlgorithms = TlsUtilities.GetDefaultECDsaSignatureAlgorithms();
						return;
					}
					throw new InvalidOperationException("unsupported key exchange algorithm");
				}
			}
			else if (this.mSupportedSignatureAlgorithms != null)
			{
				throw new InvalidOperationException("supported_signature_algorithms not allowed for " + clientVersion);
			}
		}

		// Token: 0x06001BFB RID: 7163
		public abstract void SkipServerCredentials();

		// Token: 0x06001BFC RID: 7164 RVA: 0x00097020 File Offset: 0x00096020
		public virtual void ProcessServerCertificate(Certificate serverCertificate)
		{
			if (this.mSupportedSignatureAlgorithms == null)
			{
			}
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x00097038 File Offset: 0x00096038
		public virtual void ProcessServerCredentials(TlsCredentials serverCredentials)
		{
			this.ProcessServerCertificate(serverCredentials.Certificate);
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001BFE RID: 7166 RVA: 0x00097054 File Offset: 0x00096054
		public virtual bool RequiresServerKeyExchange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x00097064 File Offset: 0x00096064
		public virtual byte[] GenerateServerKeyExchange()
		{
			if (this.RequiresServerKeyExchange)
			{
				throw new TlsFatalAlert(80);
			}
			return null;
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x00097084 File Offset: 0x00096084
		public virtual void SkipServerKeyExchange()
		{
			if (this.RequiresServerKeyExchange)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x000970A4 File Offset: 0x000960A4
		public virtual void ProcessServerKeyExchange(Stream input)
		{
			if (!this.RequiresServerKeyExchange)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x06001C02 RID: 7170
		public abstract void ValidateCertificateRequest(CertificateRequest certificateRequest);

		// Token: 0x06001C03 RID: 7171 RVA: 0x000970C4 File Offset: 0x000960C4
		public virtual void SkipClientCredentials()
		{
		}

		// Token: 0x06001C04 RID: 7172
		public abstract void ProcessClientCredentials(TlsCredentials clientCredentials);

		// Token: 0x06001C05 RID: 7173 RVA: 0x000970D4 File Offset: 0x000960D4
		public virtual void ProcessClientCertificate(Certificate clientCertificate)
		{
		}

		// Token: 0x06001C06 RID: 7174
		public abstract void GenerateClientKeyExchange(Stream output);

		// Token: 0x06001C07 RID: 7175 RVA: 0x000970E4 File Offset: 0x000960E4
		public virtual void ProcessClientKeyExchange(Stream input)
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001C08 RID: 7176
		public abstract byte[] GeneratePremasterSecret();

		// Token: 0x040010DB RID: 4315
		protected readonly int mKeyExchange;

		// Token: 0x040010DC RID: 4316
		protected IList mSupportedSignatureAlgorithms;

		// Token: 0x040010DD RID: 4317
		protected TlsContext mContext;
	}
}

using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000417 RID: 1047
	public abstract class AbstractTlsServer : AbstractTlsPeer, TlsServer, TlsPeer
	{
		// Token: 0x06001C1B RID: 7195 RVA: 0x000970F8 File Offset: 0x000960F8
		public AbstractTlsServer()
			: this(new DefaultTlsCipherFactory())
		{
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x00097110 File Offset: 0x00096110
		public AbstractTlsServer(TlsCipherFactory cipherFactory)
		{
			this.mCipherFactory = cipherFactory;
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x0009712C File Offset: 0x0009612C
		protected virtual bool AllowEncryptThenMac
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001C1E RID: 7198 RVA: 0x0009713C File Offset: 0x0009613C
		protected virtual bool AllowTruncatedHMac
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x0009714C File Offset: 0x0009614C
		protected virtual IDictionary CheckServerExtensions()
		{
			return this.mServerExtensions = TlsExtensionsUtilities.EnsureExtensionsInitialised(this.mServerExtensions);
		}

		// Token: 0x06001C20 RID: 7200
		protected abstract int[] GetCipherSuites();

		// Token: 0x06001C21 RID: 7201 RVA: 0x00097170 File Offset: 0x00096170
		protected byte[] GetCompressionMethods()
		{
			return new byte[1];
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x00097188 File Offset: 0x00096188
		protected virtual ProtocolVersion MaximumVersion
		{
			get
			{
				return ProtocolVersion.TLSv11;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x0009719C File Offset: 0x0009619C
		protected virtual ProtocolVersion MinimumVersion
		{
			get
			{
				return ProtocolVersion.TLSv10;
			}
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x000971B0 File Offset: 0x000961B0
		protected virtual bool SupportsClientEccCapabilities(int[] namedCurves, byte[] ecPointFormats)
		{
			if (namedCurves == null)
			{
				return TlsEccUtilities.HasAnySupportedNamedCurves();
			}
			foreach (int num in namedCurves)
			{
				if (NamedCurve.IsValid(num) && (!NamedCurve.RefersToASpecificNamedCurve(num) || TlsEccUtilities.IsSupportedNamedCurve(num)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x000971F4 File Offset: 0x000961F4
		public virtual void Init(TlsServerContext context)
		{
			this.mContext = context;
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x00097208 File Offset: 0x00096208
		public virtual void NotifyClientVersion(ProtocolVersion clientVersion)
		{
			this.mClientVersion = clientVersion;
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x0009721C File Offset: 0x0009621C
		public virtual void NotifyFallback(bool isFallback)
		{
			if (isFallback && this.MaximumVersion.IsLaterVersionOf(this.mClientVersion))
			{
				throw new TlsFatalAlert(86);
			}
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x00097248 File Offset: 0x00096248
		public virtual void NotifyOfferedCipherSuites(int[] offeredCipherSuites)
		{
			this.mOfferedCipherSuites = offeredCipherSuites;
			this.mEccCipherSuitesOffered = TlsEccUtilities.ContainsEccCipherSuites(this.mOfferedCipherSuites);
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x00097270 File Offset: 0x00096270
		public virtual void NotifyOfferedCompressionMethods(byte[] offeredCompressionMethods)
		{
			this.mOfferedCompressionMethods = offeredCompressionMethods;
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x00097284 File Offset: 0x00096284
		public virtual void ProcessClientExtensions(IDictionary clientExtensions)
		{
			this.mClientExtensions = clientExtensions;
			if (clientExtensions != null)
			{
				this.mEncryptThenMacOffered = TlsExtensionsUtilities.HasEncryptThenMacExtension(clientExtensions);
				this.mMaxFragmentLengthOffered = TlsExtensionsUtilities.GetMaxFragmentLengthExtension(clientExtensions);
				if (this.mMaxFragmentLengthOffered >= 0 && !MaxFragmentLength.IsValid((byte)this.mMaxFragmentLengthOffered))
				{
					throw new TlsFatalAlert(47);
				}
				this.mTruncatedHMacOffered = TlsExtensionsUtilities.HasTruncatedHMacExtension(clientExtensions);
				this.mSupportedSignatureAlgorithms = TlsUtilities.GetSignatureAlgorithmsExtension(clientExtensions);
				if (this.mSupportedSignatureAlgorithms != null && !TlsUtilities.IsSignatureAlgorithmsExtensionAllowed(this.mClientVersion))
				{
					throw new TlsFatalAlert(47);
				}
				this.mNamedCurves = TlsEccUtilities.GetSupportedEllipticCurvesExtension(clientExtensions);
				this.mClientECPointFormats = TlsEccUtilities.GetSupportedPointFormatsExtension(clientExtensions);
			}
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x00097324 File Offset: 0x00096324
		public virtual ProtocolVersion GetServerVersion()
		{
			if (this.MinimumVersion.IsEqualOrEarlierVersionOf(this.mClientVersion))
			{
				ProtocolVersion maximumVersion = this.MaximumVersion;
				if (this.mClientVersion.IsEqualOrEarlierVersionOf(maximumVersion))
				{
					return this.mServerVersion = this.mClientVersion;
				}
				if (this.mClientVersion.IsLaterVersionOf(maximumVersion))
				{
					return this.mServerVersion = maximumVersion;
				}
			}
			throw new TlsFatalAlert(70);
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x0009738C File Offset: 0x0009638C
		public virtual int GetSelectedCipherSuite()
		{
			bool flag = this.SupportsClientEccCapabilities(this.mNamedCurves, this.mClientECPointFormats);
			foreach (int num in this.GetCipherSuites())
			{
				if (Arrays.Contains(this.mOfferedCipherSuites, num) && (flag || !TlsEccUtilities.IsEccCipherSuite(num)) && TlsUtilities.IsValidCipherSuiteForVersion(num, this.mServerVersion))
				{
					return this.mSelectedCipherSuite = num;
				}
			}
			throw new TlsFatalAlert(40);
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00097400 File Offset: 0x00096400
		public virtual byte GetSelectedCompressionMethod()
		{
			byte[] compressionMethods = this.GetCompressionMethods();
			for (int i = 0; i < compressionMethods.Length; i++)
			{
				if (Arrays.Contains(this.mOfferedCompressionMethods, compressionMethods[i]))
				{
					return this.mSelectedCompressionMethod = compressionMethods[i];
				}
			}
			throw new TlsFatalAlert(40);
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x00097448 File Offset: 0x00096448
		public virtual IDictionary GetServerExtensions()
		{
			if (this.mEncryptThenMacOffered && this.AllowEncryptThenMac && TlsUtilities.IsBlockCipherSuite(this.mSelectedCipherSuite))
			{
				TlsExtensionsUtilities.AddEncryptThenMacExtension(this.CheckServerExtensions());
			}
			if (this.mMaxFragmentLengthOffered >= 0 && TlsUtilities.IsValidUint8((int)this.mMaxFragmentLengthOffered) && MaxFragmentLength.IsValid((byte)this.mMaxFragmentLengthOffered))
			{
				TlsExtensionsUtilities.AddMaxFragmentLengthExtension(this.CheckServerExtensions(), (byte)this.mMaxFragmentLengthOffered);
			}
			if (this.mTruncatedHMacOffered && this.AllowTruncatedHMac)
			{
				TlsExtensionsUtilities.AddTruncatedHMacExtension(this.CheckServerExtensions());
			}
			if (this.mClientECPointFormats != null && TlsEccUtilities.IsEccCipherSuite(this.mSelectedCipherSuite))
			{
				this.mServerECPointFormats = new byte[] { 0, 1, 2 };
				TlsEccUtilities.AddSupportedPointFormatsExtension(this.CheckServerExtensions(), this.mServerECPointFormats);
			}
			return this.mServerExtensions;
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x00097510 File Offset: 0x00096510
		public virtual IList GetServerSupplementalData()
		{
			return null;
		}

		// Token: 0x06001C30 RID: 7216
		public abstract TlsCredentials GetCredentials();

		// Token: 0x06001C31 RID: 7217 RVA: 0x00097520 File Offset: 0x00096520
		public virtual CertificateStatus GetCertificateStatus()
		{
			return null;
		}

		// Token: 0x06001C32 RID: 7218
		public abstract TlsKeyExchange GetKeyExchange();

		// Token: 0x06001C33 RID: 7219 RVA: 0x00097530 File Offset: 0x00096530
		public virtual CertificateRequest GetCertificateRequest()
		{
			return null;
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x00097540 File Offset: 0x00096540
		public virtual void ProcessClientSupplementalData(IList clientSupplementalData)
		{
			if (clientSupplementalData != null)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00097558 File Offset: 0x00096558
		public virtual void NotifyClientCertificate(Certificate clientCertificate)
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x0009756C File Offset: 0x0009656C
		public override TlsCompression GetCompression()
		{
			byte b = this.mSelectedCompressionMethod;
			if (b == 0)
			{
				return new TlsNullCompression();
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x00097594 File Offset: 0x00096594
		public override TlsCipher GetCipher()
		{
			int encryptionAlgorithm = TlsUtilities.GetEncryptionAlgorithm(this.mSelectedCipherSuite);
			int macAlgorithm = TlsUtilities.GetMacAlgorithm(this.mSelectedCipherSuite);
			return this.mCipherFactory.CreateCipher(this.mContext, encryptionAlgorithm, macAlgorithm);
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000975CC File Offset: 0x000965CC
		public virtual NewSessionTicket GetNewSessionTicket()
		{
			return new NewSessionTicket(0L, TlsUtilities.EmptyBytes);
		}

		// Token: 0x040010DE RID: 4318
		protected TlsCipherFactory mCipherFactory;

		// Token: 0x040010DF RID: 4319
		protected TlsServerContext mContext;

		// Token: 0x040010E0 RID: 4320
		protected ProtocolVersion mClientVersion;

		// Token: 0x040010E1 RID: 4321
		protected int[] mOfferedCipherSuites;

		// Token: 0x040010E2 RID: 4322
		protected byte[] mOfferedCompressionMethods;

		// Token: 0x040010E3 RID: 4323
		protected IDictionary mClientExtensions;

		// Token: 0x040010E4 RID: 4324
		protected bool mEncryptThenMacOffered;

		// Token: 0x040010E5 RID: 4325
		protected short mMaxFragmentLengthOffered;

		// Token: 0x040010E6 RID: 4326
		protected bool mTruncatedHMacOffered;

		// Token: 0x040010E7 RID: 4327
		protected IList mSupportedSignatureAlgorithms;

		// Token: 0x040010E8 RID: 4328
		protected bool mEccCipherSuitesOffered;

		// Token: 0x040010E9 RID: 4329
		protected int[] mNamedCurves;

		// Token: 0x040010EA RID: 4330
		protected byte[] mClientECPointFormats;

		// Token: 0x040010EB RID: 4331
		protected byte[] mServerECPointFormats;

		// Token: 0x040010EC RID: 4332
		protected ProtocolVersion mServerVersion;

		// Token: 0x040010ED RID: 4333
		protected int mSelectedCipherSuite;

		// Token: 0x040010EE RID: 4334
		protected byte mSelectedCompressionMethod;

		// Token: 0x040010EF RID: 4335
		protected IDictionary mServerExtensions;
	}
}

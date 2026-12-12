using System;
using System.Collections;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200040F RID: 1039
	public abstract class AbstractTlsClient : AbstractTlsPeer, TlsClient, TlsPeer
	{
		// Token: 0x06001BB3 RID: 7091 RVA: 0x00096968 File Offset: 0x00095968
		public AbstractTlsClient()
			: this(new DefaultTlsCipherFactory())
		{
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x00096980 File Offset: 0x00095980
		public AbstractTlsClient(TlsCipherFactory cipherFactory)
		{
			this.mCipherFactory = cipherFactory;
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x0009699C File Offset: 0x0009599C
		protected virtual bool AllowUnexpectedServerExtension(int extensionType, byte[] extensionData)
		{
			if (extensionType == 10)
			{
				TlsEccUtilities.ReadSupportedEllipticCurvesExtension(extensionData);
				return true;
			}
			return false;
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x000969BC File Offset: 0x000959BC
		protected virtual void CheckForUnexpectedServerExtension(IDictionary serverExtensions, int extensionType)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(serverExtensions, extensionType);
			if (extensionData != null && !this.AllowUnexpectedServerExtension(extensionType, extensionData))
			{
				throw new TlsFatalAlert(47);
			}
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x000969E8 File Offset: 0x000959E8
		public virtual void Init(TlsClientContext context)
		{
			this.mContext = context;
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000969FC File Offset: 0x000959FC
		public virtual TlsSession GetSessionToResume()
		{
			return null;
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x00096A0C File Offset: 0x00095A0C
		public virtual ProtocolVersion ClientHelloRecordLayerVersion
		{
			get
			{
				return this.ClientVersion;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x00096A20 File Offset: 0x00095A20
		public virtual ProtocolVersion ClientVersion
		{
			get
			{
				return ProtocolVersion.TLSv12;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001BBB RID: 7099 RVA: 0x00096A34 File Offset: 0x00095A34
		public virtual bool IsFallback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x00096A44 File Offset: 0x00095A44
		public virtual IDictionary GetClientExtensions()
		{
			IDictionary dictionary = null;
			ProtocolVersion clientVersion = this.mContext.ClientVersion;
			if (TlsUtilities.IsSignatureAlgorithmsExtensionAllowed(clientVersion))
			{
				this.mSupportedSignatureAlgorithms = TlsUtilities.GetDefaultSupportedSignatureAlgorithms();
				dictionary = TlsExtensionsUtilities.EnsureExtensionsInitialised(dictionary);
				TlsUtilities.AddSignatureAlgorithmsExtension(dictionary, this.mSupportedSignatureAlgorithms);
			}
			if (TlsEccUtilities.ContainsEccCipherSuites(this.GetCipherSuites()))
			{
				this.mNamedCurves = new int[] { 23, 24 };
				this.mClientECPointFormats = new byte[] { 0, 1, 2 };
				dictionary = TlsExtensionsUtilities.EnsureExtensionsInitialised(dictionary);
				TlsEccUtilities.AddSupportedEllipticCurvesExtension(dictionary, this.mNamedCurves);
				TlsEccUtilities.AddSupportedPointFormatsExtension(dictionary, this.mClientECPointFormats);
			}
			return dictionary;
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x00096AE0 File Offset: 0x00095AE0
		public virtual ProtocolVersion MinimumVersion
		{
			get
			{
				return ProtocolVersion.TLSv10;
			}
		}

		// Token: 0x06001BBE RID: 7102 RVA: 0x00096AF4 File Offset: 0x00095AF4
		public virtual void NotifyServerVersion(ProtocolVersion serverVersion)
		{
			if (!this.MinimumVersion.IsEqualOrEarlierVersionOf(serverVersion))
			{
				throw new TlsFatalAlert(70);
			}
		}

		// Token: 0x06001BBF RID: 7103
		public abstract int[] GetCipherSuites();

		// Token: 0x06001BC0 RID: 7104 RVA: 0x00096B18 File Offset: 0x00095B18
		public virtual byte[] GetCompressionMethods()
		{
			return new byte[1];
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x00096B30 File Offset: 0x00095B30
		public virtual void NotifySessionID(byte[] sessionID)
		{
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x00096B40 File Offset: 0x00095B40
		public virtual void NotifySelectedCipherSuite(int selectedCipherSuite)
		{
			this.mSelectedCipherSuite = selectedCipherSuite;
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x00096B54 File Offset: 0x00095B54
		public virtual void NotifySelectedCompressionMethod(byte selectedCompressionMethod)
		{
			this.mSelectedCompressionMethod = (short)selectedCompressionMethod;
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x00096B68 File Offset: 0x00095B68
		public virtual void ProcessServerExtensions(IDictionary serverExtensions)
		{
			if (serverExtensions != null)
			{
				this.CheckForUnexpectedServerExtension(serverExtensions, 13);
				this.CheckForUnexpectedServerExtension(serverExtensions, 10);
				if (TlsEccUtilities.IsEccCipherSuite(this.mSelectedCipherSuite))
				{
					this.mServerECPointFormats = TlsEccUtilities.GetSupportedPointFormatsExtension(serverExtensions);
					return;
				}
				this.CheckForUnexpectedServerExtension(serverExtensions, 11);
			}
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x00096BB0 File Offset: 0x00095BB0
		public virtual void ProcessServerSupplementalData(IList serverSupplementalData)
		{
			if (serverSupplementalData != null)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x06001BC6 RID: 7110
		public abstract TlsKeyExchange GetKeyExchange();

		// Token: 0x06001BC7 RID: 7111
		public abstract TlsAuthentication GetAuthentication();

		// Token: 0x06001BC8 RID: 7112 RVA: 0x00096BC8 File Offset: 0x00095BC8
		public virtual IList GetClientSupplementalData()
		{
			return null;
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x00096BD8 File Offset: 0x00095BD8
		public override TlsCompression GetCompression()
		{
			switch (this.mSelectedCompressionMethod)
			{
			case 0:
				return new TlsNullCompression();
			case 1:
				return new TlsDeflateCompression();
			default:
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x00096C10 File Offset: 0x00095C10
		public override TlsCipher GetCipher()
		{
			int encryptionAlgorithm = TlsUtilities.GetEncryptionAlgorithm(this.mSelectedCipherSuite);
			int macAlgorithm = TlsUtilities.GetMacAlgorithm(this.mSelectedCipherSuite);
			return this.mCipherFactory.CreateCipher(this.mContext, encryptionAlgorithm, macAlgorithm);
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00096C48 File Offset: 0x00095C48
		public virtual void NotifyNewSessionTicket(NewSessionTicket newSessionTicket)
		{
		}

		// Token: 0x040010CB RID: 4299
		protected TlsCipherFactory mCipherFactory;

		// Token: 0x040010CC RID: 4300
		protected TlsClientContext mContext;

		// Token: 0x040010CD RID: 4301
		protected IList mSupportedSignatureAlgorithms;

		// Token: 0x040010CE RID: 4302
		protected int[] mNamedCurves;

		// Token: 0x040010CF RID: 4303
		protected byte[] mClientECPointFormats;

		// Token: 0x040010D0 RID: 4304
		protected byte[] mServerECPointFormats;

		// Token: 0x040010D1 RID: 4305
		protected int mSelectedCipherSuite;

		// Token: 0x040010D2 RID: 4306
		protected short mSelectedCompressionMethod;
	}
}

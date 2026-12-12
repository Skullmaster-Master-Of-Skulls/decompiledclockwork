using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000475 RID: 1141
	public sealed class SessionParameters
	{
		// Token: 0x06001E38 RID: 7736 RVA: 0x0009EFEC File Offset: 0x0009DFEC
		private SessionParameters(int cipherSuite, byte compressionAlgorithm, byte[] masterSecret, Certificate peerCertificate, byte[] pskIdentity, byte[] srpIdentity, byte[] encodedServerExtensions)
		{
			this.mCipherSuite = cipherSuite;
			this.mCompressionAlgorithm = compressionAlgorithm;
			this.mMasterSecret = Arrays.Clone(masterSecret);
			this.mPeerCertificate = peerCertificate;
			this.mPskIdentity = Arrays.Clone(pskIdentity);
			this.mSrpIdentity = Arrays.Clone(srpIdentity);
			this.mEncodedServerExtensions = encodedServerExtensions;
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x0009F044 File Offset: 0x0009E044
		public void Clear()
		{
			if (this.mMasterSecret != null)
			{
				Arrays.Fill(this.mMasterSecret, 0);
			}
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x0009F068 File Offset: 0x0009E068
		public SessionParameters Copy()
		{
			return new SessionParameters(this.mCipherSuite, this.mCompressionAlgorithm, this.mMasterSecret, this.mPeerCertificate, this.mPskIdentity, this.mSrpIdentity, this.mEncodedServerExtensions);
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x0009F0A4 File Offset: 0x0009E0A4
		public int CipherSuite
		{
			get
			{
				return this.mCipherSuite;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x0009F0B8 File Offset: 0x0009E0B8
		public byte CompressionAlgorithm
		{
			get
			{
				return this.mCompressionAlgorithm;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x0009F0CC File Offset: 0x0009E0CC
		public byte[] MasterSecret
		{
			get
			{
				return this.mMasterSecret;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x0009F0E0 File Offset: 0x0009E0E0
		public Certificate PeerCertificate
		{
			get
			{
				return this.mPeerCertificate;
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x0009F0F4 File Offset: 0x0009E0F4
		public byte[] PskIdentity
		{
			get
			{
				return this.mPskIdentity;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x0009F108 File Offset: 0x0009E108
		public byte[] SrpIdentity
		{
			get
			{
				return this.mSrpIdentity;
			}
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x0009F11C File Offset: 0x0009E11C
		public IDictionary ReadServerExtensions()
		{
			if (this.mEncodedServerExtensions == null)
			{
				return null;
			}
			MemoryStream memoryStream = new MemoryStream(this.mEncodedServerExtensions, false);
			return TlsProtocol.ReadExtensions(memoryStream);
		}

		// Token: 0x040013A9 RID: 5033
		private int mCipherSuite;

		// Token: 0x040013AA RID: 5034
		private byte mCompressionAlgorithm;

		// Token: 0x040013AB RID: 5035
		private byte[] mMasterSecret;

		// Token: 0x040013AC RID: 5036
		private Certificate mPeerCertificate;

		// Token: 0x040013AD RID: 5037
		private byte[] mPskIdentity;

		// Token: 0x040013AE RID: 5038
		private byte[] mSrpIdentity;

		// Token: 0x040013AF RID: 5039
		private byte[] mEncodedServerExtensions;

		// Token: 0x02000476 RID: 1142
		public sealed class Builder
		{
			// Token: 0x06001E43 RID: 7747 RVA: 0x0009F18C File Offset: 0x0009E18C
			public SessionParameters Build()
			{
				this.Validate(this.mCipherSuite >= 0, "cipherSuite");
				this.Validate(this.mCompressionAlgorithm >= 0, "compressionAlgorithm");
				this.Validate(this.mMasterSecret != null, "masterSecret");
				return new SessionParameters(this.mCipherSuite, (byte)this.mCompressionAlgorithm, this.mMasterSecret, this.mPeerCertificate, this.mPskIdentity, this.mSrpIdentity, this.mEncodedServerExtensions);
			}

			// Token: 0x06001E44 RID: 7748 RVA: 0x0009F210 File Offset: 0x0009E210
			public SessionParameters.Builder SetCipherSuite(int cipherSuite)
			{
				this.mCipherSuite = cipherSuite;
				return this;
			}

			// Token: 0x06001E45 RID: 7749 RVA: 0x0009F228 File Offset: 0x0009E228
			public SessionParameters.Builder SetCompressionAlgorithm(byte compressionAlgorithm)
			{
				this.mCompressionAlgorithm = (short)compressionAlgorithm;
				return this;
			}

			// Token: 0x06001E46 RID: 7750 RVA: 0x0009F240 File Offset: 0x0009E240
			public SessionParameters.Builder SetMasterSecret(byte[] masterSecret)
			{
				this.mMasterSecret = masterSecret;
				return this;
			}

			// Token: 0x06001E47 RID: 7751 RVA: 0x0009F258 File Offset: 0x0009E258
			public SessionParameters.Builder SetPeerCertificate(Certificate peerCertificate)
			{
				this.mPeerCertificate = peerCertificate;
				return this;
			}

			// Token: 0x06001E48 RID: 7752 RVA: 0x0009F270 File Offset: 0x0009E270
			public SessionParameters.Builder SetPskIdentity(byte[] pskIdentity)
			{
				this.mPskIdentity = pskIdentity;
				return this;
			}

			// Token: 0x06001E49 RID: 7753 RVA: 0x0009F288 File Offset: 0x0009E288
			public SessionParameters.Builder SetSrpIdentity(byte[] srpIdentity)
			{
				this.mSrpIdentity = srpIdentity;
				return this;
			}

			// Token: 0x06001E4A RID: 7754 RVA: 0x0009F2A0 File Offset: 0x0009E2A0
			public SessionParameters.Builder SetServerExtensions(IDictionary serverExtensions)
			{
				if (serverExtensions == null)
				{
					this.mEncodedServerExtensions = null;
				}
				else
				{
					MemoryStream memoryStream = new MemoryStream();
					TlsProtocol.WriteExtensions(memoryStream, serverExtensions);
					this.mEncodedServerExtensions = memoryStream.ToArray();
				}
				return this;
			}

			// Token: 0x06001E4B RID: 7755 RVA: 0x0009F2D4 File Offset: 0x0009E2D4
			private void Validate(bool condition, string parameter)
			{
				if (!condition)
				{
					throw new InvalidOperationException("Required session parameter '" + parameter + "' not configured");
				}
			}

			// Token: 0x040013B0 RID: 5040
			private int mCipherSuite = -1;

			// Token: 0x040013B1 RID: 5041
			private short mCompressionAlgorithm = -1;

			// Token: 0x040013B2 RID: 5042
			private byte[] mMasterSecret = null;

			// Token: 0x040013B3 RID: 5043
			private Certificate mPeerCertificate = null;

			// Token: 0x040013B4 RID: 5044
			private byte[] mPskIdentity = null;

			// Token: 0x040013B5 RID: 5045
			private byte[] mSrpIdentity = null;

			// Token: 0x040013B6 RID: 5046
			private byte[] mEncodedServerExtensions = null;
		}
	}
}

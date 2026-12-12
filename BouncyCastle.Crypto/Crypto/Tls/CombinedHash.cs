using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000433 RID: 1075
	internal class CombinedHash : TlsHandshakeHash, IDigest
	{
		// Token: 0x06001CBF RID: 7359 RVA: 0x00098AE8 File Offset: 0x00097AE8
		internal CombinedHash()
		{
			this.mMd5 = TlsUtilities.CreateHash(1);
			this.mSha1 = TlsUtilities.CreateHash(2);
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00098B14 File Offset: 0x00097B14
		internal CombinedHash(CombinedHash t)
		{
			this.mContext = t.mContext;
			this.mMd5 = TlsUtilities.CloneHash(1, t.mMd5);
			this.mSha1 = TlsUtilities.CloneHash(2, t.mSha1);
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x00098B58 File Offset: 0x00097B58
		public virtual void Init(TlsContext context)
		{
			this.mContext = context;
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00098B6C File Offset: 0x00097B6C
		public virtual TlsHandshakeHash NotifyPrfDetermined()
		{
			return this;
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00098B7C File Offset: 0x00097B7C
		public virtual void TrackHashAlgorithm(byte hashAlgorithm)
		{
			throw new InvalidOperationException("CombinedHash only supports calculating the legacy PRF for handshake hash");
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x00098B94 File Offset: 0x00097B94
		public virtual void SealHashAlgorithms()
		{
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00098BA4 File Offset: 0x00097BA4
		public virtual TlsHandshakeHash StopTracking()
		{
			return new CombinedHash(this);
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x00098BB8 File Offset: 0x00097BB8
		public virtual IDigest ForkPrfHash()
		{
			return new CombinedHash(this);
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00098BCC File Offset: 0x00097BCC
		public virtual byte[] GetFinalHash(byte hashAlgorithm)
		{
			throw new InvalidOperationException("CombinedHash doesn't support multiple hashes");
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x00098BE4 File Offset: 0x00097BE4
		public virtual string AlgorithmName
		{
			get
			{
				return this.mMd5.AlgorithmName + " and " + this.mSha1.AlgorithmName;
			}
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x00098C14 File Offset: 0x00097C14
		public virtual int GetByteLength()
		{
			return Math.Max(this.mMd5.GetByteLength(), this.mSha1.GetByteLength());
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x00098C3C File Offset: 0x00097C3C
		public virtual int GetDigestSize()
		{
			return this.mMd5.GetDigestSize() + this.mSha1.GetDigestSize();
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x00098C60 File Offset: 0x00097C60
		public virtual void Update(byte input)
		{
			this.mMd5.Update(input);
			this.mSha1.Update(input);
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x00098C88 File Offset: 0x00097C88
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.mMd5.BlockUpdate(input, inOff, len);
			this.mSha1.BlockUpdate(input, inOff, len);
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x00098CB4 File Offset: 0x00097CB4
		public virtual int DoFinal(byte[] output, int outOff)
		{
			if (this.mContext != null && TlsUtilities.IsSsl(this.mContext))
			{
				this.Ssl3Complete(this.mMd5, Ssl3Mac.IPAD, Ssl3Mac.OPAD, 48);
				this.Ssl3Complete(this.mSha1, Ssl3Mac.IPAD, Ssl3Mac.OPAD, 40);
			}
			int num = this.mMd5.DoFinal(output, outOff);
			int num2 = this.mSha1.DoFinal(output, outOff + num);
			return num + num2;
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x00098D28 File Offset: 0x00097D28
		public virtual void Reset()
		{
			this.mMd5.Reset();
			this.mSha1.Reset();
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x00098D4C File Offset: 0x00097D4C
		protected virtual void Ssl3Complete(IDigest d, byte[] ipad, byte[] opad, int padLength)
		{
			byte[] masterSecret = this.mContext.SecurityParameters.masterSecret;
			d.BlockUpdate(masterSecret, 0, masterSecret.Length);
			d.BlockUpdate(ipad, 0, padLength);
			byte[] array = DigestUtilities.DoFinal(d);
			d.BlockUpdate(masterSecret, 0, masterSecret.Length);
			d.BlockUpdate(opad, 0, padLength);
			d.BlockUpdate(array, 0, array.Length);
		}

		// Token: 0x04001251 RID: 4689
		protected TlsContext mContext;

		// Token: 0x04001252 RID: 4690
		protected IDigest mMd5;

		// Token: 0x04001253 RID: 4691
		protected IDigest mSha1;
	}
}

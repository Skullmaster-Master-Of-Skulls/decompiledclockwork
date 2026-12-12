using System;
using System.Collections;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000440 RID: 1088
	internal class DeferredHash : TlsHandshakeHash, IDigest
	{
		// Token: 0x06001D1B RID: 7451 RVA: 0x00099C08 File Offset: 0x00098C08
		internal DeferredHash()
		{
			this.mBuf = new DigestInputBuffer();
			this.mHashes = Platform.CreateHashtable();
			this.mPrfHashAlgorithm = -1;
		}

		// Token: 0x06001D1C RID: 7452 RVA: 0x00099C38 File Offset: 0x00098C38
		private DeferredHash(byte prfHashAlgorithm, IDigest prfHash)
		{
			this.mBuf = null;
			this.mHashes = Platform.CreateHashtable();
			this.mPrfHashAlgorithm = (int)prfHashAlgorithm;
			this.mHashes[prfHashAlgorithm] = prfHash;
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x00099C78 File Offset: 0x00098C78
		public virtual void Init(TlsContext context)
		{
			this.mContext = context;
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x00099C8C File Offset: 0x00098C8C
		public virtual TlsHandshakeHash NotifyPrfDetermined()
		{
			int prfAlgorithm = this.mContext.SecurityParameters.PrfAlgorithm;
			if (prfAlgorithm == 0)
			{
				CombinedHash combinedHash = new CombinedHash();
				combinedHash.Init(this.mContext);
				this.mBuf.UpdateDigest(combinedHash);
				return combinedHash.NotifyPrfDetermined();
			}
			this.mPrfHashAlgorithm = (int)TlsUtilities.GetHashAlgorithmForPrfAlgorithm(prfAlgorithm);
			this.CheckTrackingHash((byte)this.mPrfHashAlgorithm);
			return this;
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x00099CEC File Offset: 0x00098CEC
		public virtual void TrackHashAlgorithm(byte hashAlgorithm)
		{
			if (this.mBuf == null)
			{
				throw new InvalidOperationException("Too late to track more hash algorithms");
			}
			this.CheckTrackingHash(hashAlgorithm);
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x00099D14 File Offset: 0x00098D14
		public virtual void SealHashAlgorithms()
		{
			this.CheckStopBuffering();
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x00099D28 File Offset: 0x00098D28
		public virtual TlsHandshakeHash StopTracking()
		{
			byte b = (byte)this.mPrfHashAlgorithm;
			IDigest digest = TlsUtilities.CloneHash(b, (IDigest)this.mHashes[b]);
			if (this.mBuf != null)
			{
				this.mBuf.UpdateDigest(digest);
			}
			DeferredHash deferredHash = new DeferredHash(b, digest);
			deferredHash.Init(this.mContext);
			return deferredHash;
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x00099D84 File Offset: 0x00098D84
		public virtual IDigest ForkPrfHash()
		{
			this.CheckStopBuffering();
			byte b = (byte)this.mPrfHashAlgorithm;
			if (this.mBuf != null)
			{
				IDigest digest = TlsUtilities.CreateHash(b);
				this.mBuf.UpdateDigest(digest);
				return digest;
			}
			return TlsUtilities.CloneHash(b, (IDigest)this.mHashes[b]);
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x00099DD8 File Offset: 0x00098DD8
		public virtual byte[] GetFinalHash(byte hashAlgorithm)
		{
			IDigest digest = (IDigest)this.mHashes[hashAlgorithm];
			if (digest == null)
			{
				throw new InvalidOperationException("HashAlgorithm." + HashAlgorithm.GetText(hashAlgorithm) + " is not being tracked");
			}
			digest = TlsUtilities.CloneHash(hashAlgorithm, digest);
			if (this.mBuf != null)
			{
				this.mBuf.UpdateDigest(digest);
			}
			return DigestUtilities.DoFinal(digest);
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x00099E3C File Offset: 0x00098E3C
		public virtual string AlgorithmName
		{
			get
			{
				throw new InvalidOperationException("Use Fork() to get a definite IDigest");
			}
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x00099E54 File Offset: 0x00098E54
		public virtual int GetByteLength()
		{
			throw new InvalidOperationException("Use Fork() to get a definite IDigest");
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x00099E6C File Offset: 0x00098E6C
		public virtual int GetDigestSize()
		{
			throw new InvalidOperationException("Use Fork() to get a definite IDigest");
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x00099E84 File Offset: 0x00098E84
		public virtual void Update(byte input)
		{
			if (this.mBuf != null)
			{
				this.mBuf.WriteByte(input);
				return;
			}
			foreach (object obj in this.mHashes.Values)
			{
				IDigest digest = (IDigest)obj;
				digest.Update(input);
			}
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x00099F04 File Offset: 0x00098F04
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			if (this.mBuf != null)
			{
				this.mBuf.Write(input, inOff, len);
				return;
			}
			foreach (object obj in this.mHashes.Values)
			{
				IDigest digest = (IDigest)obj;
				digest.BlockUpdate(input, inOff, len);
			}
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x00099F88 File Offset: 0x00098F88
		public virtual int DoFinal(byte[] output, int outOff)
		{
			throw new InvalidOperationException("Use Fork() to get a definite IDigest");
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x00099FA0 File Offset: 0x00098FA0
		public virtual void Reset()
		{
			if (this.mBuf != null)
			{
				this.mBuf.SetLength(0L);
				return;
			}
			foreach (object obj in this.mHashes.Values)
			{
				IDigest digest = (IDigest)obj;
				digest.Reset();
			}
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x0009A020 File Offset: 0x00099020
		protected virtual void CheckStopBuffering()
		{
			if (this.mBuf != null && this.mHashes.Count <= 4)
			{
				foreach (object obj in this.mHashes.Values)
				{
					IDigest digest = (IDigest)obj;
					this.mBuf.UpdateDigest(digest);
				}
				this.mBuf = null;
			}
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x0009A0AC File Offset: 0x000990AC
		protected virtual void CheckTrackingHash(byte hashAlgorithm)
		{
			if (!this.mHashes.Contains(hashAlgorithm))
			{
				IDigest digest = TlsUtilities.CreateHash(hashAlgorithm);
				this.mHashes[hashAlgorithm] = digest;
			}
		}

		// Token: 0x0400126B RID: 4715
		protected const int BUFFERING_HASH_LIMIT = 4;

		// Token: 0x0400126C RID: 4716
		protected TlsContext mContext;

		// Token: 0x0400126D RID: 4717
		private DigestInputBuffer mBuf;

		// Token: 0x0400126E RID: 4718
		private IDictionary mHashes;

		// Token: 0x0400126F RID: 4719
		private int mPrfHashAlgorithm;
	}
}

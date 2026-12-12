using System;
using Renci.SshNet.Common;
using Renci.SshNet.Security.Cryptography;

namespace Renci.SshNet.Security
{
	/// <summary>
	/// Contains DSA private and public key
	/// </summary>
	// Token: 0x0200006B RID: 107
	public class DsaKey : Key, IDisposable
	{
		/// <summary>
		/// Gets the P.
		/// </summary>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x00013DA3 File Offset: 0x00011FA3
		public BigInteger P
		{
			get
			{
				return this._privateKey[0];
			}
		}

		/// <summary>
		/// Gets the Q.
		/// </summary>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00013DB1 File Offset: 0x00011FB1
		public BigInteger Q
		{
			get
			{
				return this._privateKey[1];
			}
		}

		/// <summary>
		/// Gets the G.
		/// </summary>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00013DBF File Offset: 0x00011FBF
		public BigInteger G
		{
			get
			{
				return this._privateKey[2];
			}
		}

		/// <summary>
		/// Gets public key Y.
		/// </summary>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00013DCD File Offset: 0x00011FCD
		public BigInteger Y
		{
			get
			{
				return this._privateKey[3];
			}
		}

		/// <summary>
		/// Gets private key X.
		/// </summary>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00013DDB File Offset: 0x00011FDB
		public BigInteger X
		{
			get
			{
				return this._privateKey[4];
			}
		}

		/// <summary>
		/// Gets the length of the key.
		/// </summary>
		/// <value>
		/// The length of the key.
		/// </value>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00013DEC File Offset: 0x00011FEC
		public override int KeyLength
		{
			get
			{
				return this.P.BitLength;
			}
		}

		/// <summary>
		/// Gets the digital signature.
		/// </summary>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00013E07 File Offset: 0x00012007
		protected override DigitalSignature DigitalSignature
		{
			get
			{
				if (this._digitalSignature == null)
				{
					this._digitalSignature = new DsaDigitalSignature(this);
				}
				return this._digitalSignature;
			}
		}

		/// <summary>
		/// Gets or sets the public.
		/// </summary>
		/// <value>
		/// The public.
		/// </value>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00013E23 File Offset: 0x00012023
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x00013E5F File Offset: 0x0001205F
		public override BigInteger[] Public
		{
			get
			{
				return new BigInteger[] { this.P, this.Q, this.G, this.Y };
			}
			set
			{
				if (value.Length != 4)
				{
					throw new InvalidOperationException("Invalid public key.");
				}
				this._privateKey = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.DsaKey" /> class.
		/// </summary>
		// Token: 0x06000657 RID: 1623 RVA: 0x00013E79 File Offset: 0x00012079
		public DsaKey()
		{
			this._privateKey = new BigInteger[5];
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.DsaKey" /> class.
		/// </summary>
		/// <param name="data">DER encoded private key data.</param>
		// Token: 0x06000658 RID: 1624 RVA: 0x00013E8D File Offset: 0x0001208D
		public DsaKey(byte[] data)
			: base(data)
		{
			if (this._privateKey.Length != 5)
			{
				throw new InvalidOperationException("Invalid private key.");
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.DsaKey" /> class.
		/// </summary>
		/// <param name="p">The p.</param>
		/// <param name="q">The q.</param>
		/// <param name="g">The g.</param>
		/// <param name="y">The y.</param>
		/// <param name="x">The x.</param>
		// Token: 0x06000659 RID: 1625 RVA: 0x00013EAC File Offset: 0x000120AC
		public DsaKey(BigInteger p, BigInteger q, BigInteger g, BigInteger y, BigInteger x)
		{
			this._privateKey = new BigInteger[5];
			this._privateKey[0] = p;
			this._privateKey[1] = q;
			this._privateKey[2] = g;
			this._privateKey[3] = y;
			this._privateKey[4] = x;
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x0600065A RID: 1626 RVA: 0x00013F0E File Offset: 0x0001210E
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x0600065B RID: 1627 RVA: 0x00013F20 File Offset: 0x00012120
		protected virtual void Dispose(bool disposing)
		{
			if (this._isDisposed)
			{
				return;
			}
			if (disposing)
			{
				DsaDigitalSignature digitalSignature = this._digitalSignature;
				if (digitalSignature != null)
				{
					digitalSignature.Dispose();
					this._digitalSignature = null;
				}
				this._isDisposed = true;
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00013F58 File Offset: 0x00012158
		~DsaKey()
		{
			this.Dispose(false);
		}

		// Token: 0x04000241 RID: 577
		private DsaDigitalSignature _digitalSignature;

		// Token: 0x04000242 RID: 578
		private bool _isDisposed;
	}
}

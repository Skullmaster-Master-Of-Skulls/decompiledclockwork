using System;
using System.Collections.Generic;
using Renci.SshNet.Common;
using Renci.SshNet.Security.Cryptography;

namespace Renci.SshNet.Security
{
	/// <summary>
	/// Base class for asymmetric cipher algorithms
	/// </summary>
	// Token: 0x0200006C RID: 108
	public abstract class Key
	{
		/// <summary>
		/// Gets the key specific digital signature.
		/// </summary>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600065D RID: 1629
		protected abstract DigitalSignature DigitalSignature { get; }

		/// <summary>
		/// Gets or sets the public key.
		/// </summary>
		/// <value>
		/// The public.
		/// </value>
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600065E RID: 1630
		// (set) Token: 0x0600065F RID: 1631
		public abstract BigInteger[] Public { get; set; }

		/// <summary>
		/// Gets the length of the key.
		/// </summary>
		/// <value>
		/// The length of the key.
		/// </value>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000660 RID: 1632
		public abstract int KeyLength { get; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.Key" /> class.
		/// </summary>
		/// <param name="data">DER encoded private key data.</param>
		// Token: 0x06000661 RID: 1633 RVA: 0x00013F88 File Offset: 0x00012188
		protected Key(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			DerData derData = new DerData(data);
			derData.ReadBigInteger();
			List<BigInteger> list = new List<BigInteger>();
			while (!derData.IsEndOfData)
			{
				list.Add(derData.ReadBigInteger());
			}
			this._privateKey = list.ToArray();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.Key" /> class.
		/// </summary>
		// Token: 0x06000662 RID: 1634 RVA: 0x000027FD File Offset: 0x000009FD
		protected Key()
		{
		}

		/// <summary>
		/// Signs the specified data with the key.
		/// </summary>
		/// <param name="data">The data to sign.</param>
		/// <returns>
		/// Signed data.
		/// </returns>
		// Token: 0x06000663 RID: 1635 RVA: 0x00013FDF File Offset: 0x000121DF
		public byte[] Sign(byte[] data)
		{
			return this.DigitalSignature.Sign(data);
		}

		/// <summary>
		/// Verifies the signature.
		/// </summary>
		/// <param name="data">The data to verify.</param>
		/// <param name="signature">The signature to verify against.</param>
		/// <returns><c>True</c> is signature was successfully verifies; otherwise <c>false</c>.</returns>
		// Token: 0x06000664 RID: 1636 RVA: 0x00013FED File Offset: 0x000121ED
		public bool VerifySignature(byte[] data, byte[] signature)
		{
			return this.DigitalSignature.Verify(data, signature);
		}

		/// <summary>
		/// Specifies array of big integers that represent private key
		/// </summary>
		// Token: 0x04000243 RID: 579
		protected BigInteger[] _privateKey;
	}
}

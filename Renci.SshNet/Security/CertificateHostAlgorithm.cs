using System;

namespace Renci.SshNet.Security
{
	/// <summary>
	/// Implements certificate support for host algorithm.
	/// </summary>
	// Token: 0x0200006A RID: 106
	public class CertificateHostAlgorithm : HostAlgorithm
	{
		/// <summary>
		/// Gets the host key data.
		/// </summary>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		public override byte[] Data
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.CertificateHostAlgorithm" /> class.
		/// </summary>
		/// <param name="name">The host key name.</param>
		// Token: 0x0600064B RID: 1611 RVA: 0x00013D9A File Offset: 0x00011F9A
		public CertificateHostAlgorithm(string name)
			: base(name)
		{
		}

		/// <summary>
		/// Signs the specified data.
		/// </summary>
		/// <param name="data">The data.</param>
		/// <returns>Signed data.</returns>
		/// <exception cref="T:System.NotImplementedException"></exception>
		// Token: 0x0600064C RID: 1612 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		public override byte[] Sign(byte[] data)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Verifies the signature.
		/// </summary>
		/// <param name="data">The data.</param>
		/// <param name="signature">The signature.</param>
		/// <returns><c>true</c> if signature was successfully verified; otherwise <c>false</c>.</returns>
		/// <exception cref="T:System.NotImplementedException"></exception>
		// Token: 0x0600064D RID: 1613 RVA: 0x0000B8A3 File Offset: 0x00009AA3
		public override bool VerifySignature(byte[] data, byte[] signature)
		{
			throw new NotImplementedException();
		}
	}
}

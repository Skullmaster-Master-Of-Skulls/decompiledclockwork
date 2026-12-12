using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Provides pinned certificate validation based on the certificate thumbprint.
	/// </summary>
	// Token: 0x02000022 RID: 34
	public class CertificateThumbprintValidator : ICertificateValidator
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.CertificateThumbprintValidator" /> class.
		/// </summary>
		/// <param name="validThumbprints">A set of thumbprints which are valid for an HTTPS request.</param>
		// Token: 0x0600008B RID: 139 RVA: 0x0000412E File Offset: 0x0000232E
		public CertificateThumbprintValidator(IEnumerable<string> validThumbprints)
		{
			if (validThumbprints == null)
			{
				throw new ArgumentNullException("validThumbprints");
			}
			this._validCertificateThumbprints = new HashSet<string>(validThumbprints, StringComparer.OrdinalIgnoreCase);
			if (this._validCertificateThumbprints.Count == 0)
			{
				throw new ArgumentOutOfRangeException("validThumbprints");
			}
		}

		/// <summary>
		/// Validates that the certificate thumbprints in the signing chain match at least one whitelisted thumbprint.
		/// </summary>
		/// <param name="sender">An object that contains state information for this validation.</param>
		/// <param name="certificate">The certificate used to authenticate the remote party.</param>
		/// <param name="chain">The chain of certificate authorities associated with the remote certificate.</param>
		/// <param name="sslPolicyErrors">One or more errors associated with the remote certificate.</param>
		/// <returns>A Boolean value that determines whether the specified certificate is accepted for authentication.</returns>
		// Token: 0x0600008C RID: 140 RVA: 0x00004170 File Offset: 0x00002370
		public bool Validate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if (sslPolicyErrors != SslPolicyErrors.None)
			{
				return false;
			}
			if (chain == null)
			{
				throw new ArgumentNullException("chain");
			}
			if (chain.ChainElements.Count < 2)
			{
				return false;
			}
			foreach (X509ChainElement x509ChainElement in chain.ChainElements)
			{
				string thumbprint = x509ChainElement.Certificate.Thumbprint;
				if (thumbprint != null && this._validCertificateThumbprints.Contains(thumbprint))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000038 RID: 56
		private readonly HashSet<string> _validCertificateThumbprints;
	}
}

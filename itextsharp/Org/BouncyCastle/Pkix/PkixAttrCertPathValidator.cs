using System;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	/// CertPathValidatorSpi implementation for X.509 Attribute Certificates la RFC 3281.
	///
	/// @see org.bouncycastle.x509.ExtendedPkixParameters
	// Token: 0x0200046A RID: 1130
	public class PkixAttrCertPathValidator
	{
		/// Validates an attribute certificate with the given certificate path.
		///
		/// <p>
		/// <code>params</code> must be an instance of
		/// <code>ExtendedPkixParameters</code>.
		/// </p><p>
		/// The target constraints in the <code>params</code> must be an
		/// <code>X509AttrCertStoreSelector</code> with at least the attribute
		/// certificate criterion set. Obey that also target informations may be
		/// necessary to correctly validate this attribute certificate.
		/// </p><p>
		/// The attribute certificate issuer must be added to the trusted attribute
		/// issuers with {@link ExtendedPkixParameters#setTrustedACIssuers(Set)}.
		/// </p>
		/// @param certPath The certificate path which belongs to the attribute
		///            certificate issuer public key certificate.
		/// @param params The PKIX parameters.
		/// @return A <code>PKIXCertPathValidatorResult</code> of the result of
		///         validating the <code>certPath</code>.
		/// @throws InvalidAlgorithmParameterException if <code>params</code> is
		///             inappropriate for this validator.
		/// @throws CertPathValidatorException if the verification fails.
		// Token: 0x0600269D RID: 9885 RVA: 0x000EA23C File Offset: 0x000E923C
		public virtual PkixCertPathValidatorResult Validate(PkixCertPath certPath, PkixParameters pkixParams)
		{
			IX509Selector targetConstraints = pkixParams.GetTargetConstraints();
			if (!(targetConstraints is X509AttrCertStoreSelector))
			{
				throw new ArgumentException("TargetConstraints must be an instance of " + typeof(X509AttrCertStoreSelector).FullName, "pkixParams");
			}
			IX509AttributeCertificate attributeCert = ((X509AttrCertStoreSelector)targetConstraints).AttributeCert;
			PkixCertPath pkixCertPath = Rfc3281CertPathUtilities.ProcessAttrCert1(attributeCert, pkixParams);
			PkixCertPathValidatorResult pkixCertPathValidatorResult = Rfc3281CertPathUtilities.ProcessAttrCert2(certPath, pkixParams);
			X509Certificate x509Certificate = (X509Certificate)certPath.Certificates[0];
			Rfc3281CertPathUtilities.ProcessAttrCert3(x509Certificate, pkixParams);
			Rfc3281CertPathUtilities.ProcessAttrCert4(x509Certificate, pkixParams);
			Rfc3281CertPathUtilities.ProcessAttrCert5(attributeCert, pkixParams);
			Rfc3281CertPathUtilities.ProcessAttrCert7(attributeCert, certPath, pkixCertPath, pkixParams);
			Rfc3281CertPathUtilities.AdditionalChecks(attributeCert, pkixParams);
			DateTime validCertDateFromValidityModel;
			try
			{
				validCertDateFromValidityModel = PkixCertPathValidatorUtilities.GetValidCertDateFromValidityModel(pkixParams, null, -1);
			}
			catch (Exception ex)
			{
				throw new PkixCertPathValidatorException("Could not get validity date from attribute certificate.", ex);
			}
			Rfc3281CertPathUtilities.CheckCrls(attributeCert, pkixParams, x509Certificate, validCertDateFromValidityModel, certPath.Certificates);
			return pkixCertPathValidatorResult;
		}
	}
}

using System;
using System.Collections;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	/// Implements the PKIX CertPathBuilding algorithm for BouncyCastle.
	///
	/// @see CertPathBuilderSpi
	// Token: 0x020001DD RID: 477
	public class PkixCertPathBuilder
	{
		/// Build and validate a CertPath using the given parameter.
		///
		/// @param params PKIXBuilderParameters object containing all information to
		///            build the CertPath
		// Token: 0x060012CE RID: 4814 RVA: 0x0006B478 File Offset: 0x0006A478
		public virtual PkixCertPathBuilderResult Build(PkixBuilderParameters pkixParams)
		{
			IX509Selector targetCertConstraints = pkixParams.GetTargetCertConstraints();
			if (!(targetCertConstraints is X509CertStoreSelector))
			{
				throw new PkixCertPathBuilderException(string.Concat(new object[]
				{
					"TargetConstraints must be an instance of ",
					typeof(X509CertStoreSelector).FullName,
					" for ",
					base.GetType(),
					" class."
				}));
			}
			ISet set = new HashSet();
			try
			{
				set.AddAll(PkixCertPathValidatorUtilities.FindCertificates((X509CertStoreSelector)targetCertConstraints, pkixParams.GetStores()));
			}
			catch (Exception ex)
			{
				throw new PkixCertPathBuilderException("Error finding target certificate.", ex);
			}
			if (set.IsEmpty)
			{
				throw new PkixCertPathBuilderException("No certificate found matching targetContraints.");
			}
			PkixCertPathBuilderResult pkixCertPathBuilderResult = null;
			IList list = new ArrayList();
			foreach (object obj in set)
			{
				X509Certificate x509Certificate = (X509Certificate)obj;
				pkixCertPathBuilderResult = this.Build(x509Certificate, pkixParams, list);
				if (pkixCertPathBuilderResult != null)
				{
					break;
				}
			}
			if (pkixCertPathBuilderResult == null && this.certPathException != null)
			{
				throw new PkixCertPathBuilderException(this.certPathException.Message, this.certPathException.InnerException);
			}
			if (pkixCertPathBuilderResult == null && this.certPathException == null)
			{
				throw new PkixCertPathBuilderException("Unable to find certificate chain.");
			}
			return pkixCertPathBuilderResult;
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0006B5CC File Offset: 0x0006A5CC
		protected virtual PkixCertPathBuilderResult Build(X509Certificate tbvCert, PkixBuilderParameters pkixParams, IList tbvPath)
		{
			if (tbvPath.Contains(tbvCert))
			{
				return null;
			}
			if (pkixParams.GetExcludedCerts().Contains(tbvCert))
			{
				return null;
			}
			if (pkixParams.MaxPathLength != -1 && tbvPath.Count - 1 > pkixParams.MaxPathLength)
			{
				return null;
			}
			tbvPath.Add(tbvCert);
			new X509CertificateParser();
			PkixCertPathBuilderResult pkixCertPathBuilderResult = null;
			PkixCertPathValidator pkixCertPathValidator = new PkixCertPathValidator();
			try
			{
				if (PkixCertPathValidatorUtilities.FindTrustAnchor(tbvCert, pkixParams.GetTrustAnchors()) != null)
				{
					PkixCertPath pkixCertPath = null;
					try
					{
						pkixCertPath = new PkixCertPath(tbvPath);
					}
					catch (Exception ex)
					{
						throw new Exception("Certification path could not be constructed from certificate list.", ex);
					}
					PkixCertPathValidatorResult pkixCertPathValidatorResult = null;
					try
					{
						pkixCertPathValidatorResult = pkixCertPathValidator.Validate(pkixCertPath, pkixParams);
					}
					catch (Exception ex2)
					{
						throw new Exception("Certification path could not be validated.", ex2);
					}
					return new PkixCertPathBuilderResult(pkixCertPath, pkixCertPathValidatorResult.TrustAnchor, pkixCertPathValidatorResult.PolicyTree, pkixCertPathValidatorResult.SubjectPublicKey);
				}
				try
				{
					PkixCertPathValidatorUtilities.AddAdditionalStoresFromAltNames(tbvCert, pkixParams);
				}
				catch (CertificateParsingException ex3)
				{
					throw new Exception("No additiontal X.509 stores can be added from certificate locations.", ex3);
				}
				HashSet hashSet = new HashSet();
				try
				{
					hashSet.AddAll(PkixCertPathValidatorUtilities.FindIssuerCerts(tbvCert, pkixParams));
				}
				catch (Exception ex4)
				{
					throw new Exception("Cannot find issuer certificate for certificate in certification path.", ex4);
				}
				if (hashSet.IsEmpty)
				{
					throw new Exception("No issuer certificate for certificate in certification path found.");
				}
				foreach (object obj in hashSet)
				{
					X509Certificate x509Certificate = (X509Certificate)obj;
					pkixCertPathBuilderResult = this.Build(x509Certificate, pkixParams, tbvPath);
					if (pkixCertPathBuilderResult != null)
					{
						break;
					}
				}
			}
			catch (Exception ex5)
			{
				this.certPathException = ex5;
			}
			if (pkixCertPathBuilderResult == null)
			{
				tbvPath.Remove(tbvCert);
			}
			return pkixCertPathBuilderResult;
		}

		// Token: 0x04000D4C RID: 3404
		private Exception certPathException;
	}
}

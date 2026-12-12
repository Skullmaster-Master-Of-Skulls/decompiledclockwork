using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x02000077 RID: 119
	public class PkixAttrCertPathBuilder
	{
		/// Build and validate a CertPath using the given parameter.
		///
		/// @param params PKIXBuilderParameters object containing all information to
		///            build the CertPath
		// Token: 0x060003DC RID: 988 RVA: 0x00014E84 File Offset: 0x00013E84
		public virtual PkixCertPathBuilderResult Build(PkixBuilderParameters pkixParams)
		{
			IX509Selector targetConstraints = pkixParams.GetTargetConstraints();
			if (!(targetConstraints is X509AttrCertStoreSelector))
			{
				throw new PkixCertPathBuilderException(string.Concat(new string[]
				{
					"TargetConstraints must be an instance of ",
					typeof(X509AttrCertStoreSelector).FullName,
					" for ",
					typeof(PkixAttrCertPathBuilder).FullName,
					" class."
				}));
			}
			ICollection collection;
			try
			{
				collection = PkixCertPathValidatorUtilities.FindCertificates((X509AttrCertStoreSelector)targetConstraints, pkixParams.GetStores());
			}
			catch (Exception ex)
			{
				throw new PkixCertPathBuilderException("Error finding target attribute certificate.", ex);
			}
			if (collection.Count == 0)
			{
				throw new PkixCertPathBuilderException("No attribute certificate found matching targetContraints.");
			}
			PkixCertPathBuilderResult pkixCertPathBuilderResult = null;
			foreach (object obj in collection)
			{
				IX509AttributeCertificate ix509AttributeCertificate = (IX509AttributeCertificate)obj;
				X509CertStoreSelector x509CertStoreSelector = new X509CertStoreSelector();
				X509Name[] principals = ix509AttributeCertificate.Issuer.GetPrincipals();
				ISet set = new HashSet();
				for (int i = 0; i < principals.Length; i++)
				{
					try
					{
						x509CertStoreSelector.Subject = principals[i];
						set.AddAll(PkixCertPathValidatorUtilities.FindCertificates(x509CertStoreSelector, pkixParams.GetStores()));
					}
					catch (Exception ex2)
					{
						throw new PkixCertPathBuilderException("Public key certificate for attribute certificate cannot be searched.", ex2);
					}
				}
				if (set.IsEmpty)
				{
					throw new PkixCertPathBuilderException("Public key certificate for attribute certificate cannot be found.");
				}
				IList list = new ArrayList();
				foreach (object obj2 in set)
				{
					X509Certificate x509Certificate = (X509Certificate)obj2;
					pkixCertPathBuilderResult = this.Build(ix509AttributeCertificate, x509Certificate, pkixParams, list);
					if (pkixCertPathBuilderResult != null)
					{
						break;
					}
				}
				if (pkixCertPathBuilderResult != null)
				{
					break;
				}
			}
			if (pkixCertPathBuilderResult == null && this.certPathException != null)
			{
				throw new PkixCertPathBuilderException("Possible certificate chain could not be validated.", this.certPathException);
			}
			if (pkixCertPathBuilderResult == null && this.certPathException == null)
			{
				throw new PkixCertPathBuilderException("Unable to find certificate chain.");
			}
			return pkixCertPathBuilderResult;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001509C File Offset: 0x0001409C
		private PkixCertPathBuilderResult Build(IX509AttributeCertificate attrCert, X509Certificate tbvCert, PkixBuilderParameters pkixParams, IList tbvPath)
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
			PkixCertPathBuilderResult pkixCertPathBuilderResult = null;
			new X509CertificateParser();
			PkixAttrCertPathValidator pkixAttrCertPathValidator = new PkixAttrCertPathValidator();
			try
			{
				if (PkixCertPathValidatorUtilities.FindTrustAnchor(tbvCert, pkixParams.GetTrustAnchors()) != null)
				{
					PkixCertPath pkixCertPath = new PkixCertPath(tbvPath);
					PkixCertPathValidatorResult pkixCertPathValidatorResult;
					try
					{
						pkixCertPathValidatorResult = pkixAttrCertPathValidator.Validate(pkixCertPath, pkixParams);
					}
					catch (Exception ex)
					{
						throw new Exception("Certification path could not be validated.", ex);
					}
					return new PkixCertPathBuilderResult(pkixCertPath, pkixCertPathValidatorResult.TrustAnchor, pkixCertPathValidatorResult.PolicyTree, pkixCertPathValidatorResult.SubjectPublicKey);
				}
				try
				{
					PkixCertPathValidatorUtilities.AddAdditionalStoresFromAltNames(tbvCert, pkixParams);
				}
				catch (CertificateParsingException ex2)
				{
					throw new Exception("No additional X.509 stores can be added from certificate locations.", ex2);
				}
				ISet set = new HashSet();
				try
				{
					set.AddAll(PkixCertPathValidatorUtilities.FindIssuerCerts(tbvCert, pkixParams));
				}
				catch (Exception ex3)
				{
					throw new Exception("Cannot find issuer certificate for certificate in certification path.", ex3);
				}
				if (set.IsEmpty)
				{
					throw new Exception("No issuer certificate for certificate in certification path found.");
				}
				foreach (object obj in set)
				{
					X509Certificate x509Certificate = (X509Certificate)obj;
					if (!PkixCertPathValidatorUtilities.IsSelfIssued(x509Certificate))
					{
						pkixCertPathBuilderResult = this.Build(attrCert, x509Certificate, pkixParams, tbvPath);
						if (pkixCertPathBuilderResult != null)
						{
							break;
						}
					}
				}
			}
			catch (Exception ex4)
			{
				this.certPathException = new Exception("No valid certification path could be build.", ex4);
			}
			if (pkixCertPathBuilderResult == null)
			{
				tbvPath.Remove(tbvCert);
			}
			return pkixCertPathBuilderResult;
		}

		// Token: 0x04000203 RID: 515
		private Exception certPathException;
	}
}

using System;
using System.Collections;
using System.Globalization;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x02000076 RID: 118
	internal class Rfc3281CertPathUtilities
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x00014580 File Offset: 0x00013580
		internal static void ProcessAttrCert7(IX509AttributeCertificate attrCert, PkixCertPath certPath, PkixCertPath holderCertPath, PkixParameters pkixParams)
		{
			ISet criticalExtensionOids = attrCert.GetCriticalExtensionOids();
			if (criticalExtensionOids.Contains(X509Extensions.TargetInformation.Id))
			{
				try
				{
					TargetInformation.GetInstance(PkixCertPathValidatorUtilities.GetExtensionValue(attrCert, X509Extensions.TargetInformation));
				}
				catch (Exception ex)
				{
					throw new PkixCertPathValidatorException("Target information extension could not be read.", ex);
				}
			}
			criticalExtensionOids.Remove(X509Extensions.TargetInformation.Id);
			foreach (object obj in pkixParams.GetAttrCertCheckers())
			{
				PkixAttrCertChecker pkixAttrCertChecker = (PkixAttrCertChecker)obj;
				pkixAttrCertChecker.Check(attrCert, certPath, holderCertPath, criticalExtensionOids);
			}
			if (!criticalExtensionOids.IsEmpty)
			{
				throw new PkixCertPathValidatorException("Attribute certificate contains unsupported critical extensions: " + criticalExtensionOids);
			}
		}

		/// Checks if an attribute certificate is revoked.
		///
		/// @param attrCert Attribute certificate to check if it is revoked.
		/// @param paramsPKIX PKIX parameters.
		/// @param issuerCert The issuer certificate of the attribute certificate
		///            <code>attrCert</code>.
		/// @param validDate The date when the certificate revocation status should
		///            be checked.
		/// @param certPathCerts The certificates of the certification path to be
		///            checked.
		///
		/// @throws CertPathValidatorException if the certificate is revoked or the
		///             status cannot be checked or some error occurs.
		// Token: 0x060003D3 RID: 979 RVA: 0x00014650 File Offset: 0x00013650
		internal static void CheckCrls(IX509AttributeCertificate attrCert, PkixParameters paramsPKIX, X509Certificate issuerCert, DateTime validDate, IList certPathCerts)
		{
			if (paramsPKIX.IsRevocationEnabled)
			{
				if (attrCert.GetExtensionValue(X509Extensions.NoRevAvail) == null)
				{
					CrlDistPoint crlDistPoint = null;
					try
					{
						crlDistPoint = CrlDistPoint.GetInstance(PkixCertPathValidatorUtilities.GetExtensionValue(attrCert, X509Extensions.CrlDistributionPoints));
					}
					catch (Exception ex)
					{
						throw new PkixCertPathValidatorException("CRL distribution point extension could not be read.", ex);
					}
					try
					{
						PkixCertPathValidatorUtilities.AddAdditionalStoresFromCrlDistributionPoint(crlDistPoint, paramsPKIX);
					}
					catch (Exception ex2)
					{
						throw new PkixCertPathValidatorException("No additional CRL locations could be decoded from CRL distribution point extension.", ex2);
					}
					CertStatus certStatus = new CertStatus();
					ReasonsMask reasonsMask = new ReasonsMask();
					Exception ex3 = null;
					bool flag = false;
					if (crlDistPoint != null)
					{
						DistributionPoint[] array = null;
						try
						{
							array = crlDistPoint.GetDistributionPoints();
						}
						catch (Exception ex4)
						{
							throw new PkixCertPathValidatorException("Distribution points could not be read.", ex4);
						}
						try
						{
							int num = 0;
							while (num < array.Length && certStatus.Status == 11 && !reasonsMask.IsAllReasons)
							{
								PkixParameters pkixParameters = (PkixParameters)paramsPKIX.Clone();
								Rfc3281CertPathUtilities.CheckCrl(array[num], attrCert, pkixParameters, validDate, issuerCert, certStatus, reasonsMask, certPathCerts);
								flag = true;
								num++;
							}
						}
						catch (Exception ex5)
						{
							ex3 = new Exception("No valid CRL for distribution point found.", ex5);
						}
					}
					if (certStatus.Status == 11 && !reasonsMask.IsAllReasons)
					{
						try
						{
							Asn1Object asn1Object = null;
							try
							{
								asn1Object = new Asn1InputStream(attrCert.Issuer.GetPrincipals()[0].GetEncoded()).ReadObject();
							}
							catch (Exception ex6)
							{
								throw new Exception("Issuer from certificate for CRL could not be reencoded.", ex6);
							}
							DistributionPoint distributionPoint = new DistributionPoint(new DistributionPointName(0, new GeneralNames(new GeneralName(4, asn1Object))), null, null);
							PkixParameters pkixParameters2 = (PkixParameters)paramsPKIX.Clone();
							Rfc3281CertPathUtilities.CheckCrl(distributionPoint, attrCert, pkixParameters2, validDate, issuerCert, certStatus, reasonsMask, certPathCerts);
							flag = true;
						}
						catch (Exception ex7)
						{
							ex3 = new Exception("No valid CRL for distribution point found.", ex7);
						}
					}
					if (!flag)
					{
						throw new PkixCertPathValidatorException("No valid CRL found.", ex3);
					}
					if (certStatus.Status != 11)
					{
						string text = certStatus.RevocationDate.Value.ToString("G", CultureInfo.CreateSpecificCulture("en-us"));
						string text2 = "Attribute certificate revocation after " + text;
						text2 = text2 + ", reason: " + Rfc3280CertPathUtilities.CrlReasons[certStatus.Status];
						throw new PkixCertPathValidatorException(text2);
					}
					if (!reasonsMask.IsAllReasons && certStatus.Status == 11)
					{
						certStatus.Status = 12;
					}
					if (certStatus.Status == 12)
					{
						throw new PkixCertPathValidatorException("Attribute certificate status could not be determined.");
					}
				}
				else if (attrCert.GetExtensionValue(X509Extensions.CrlDistributionPoints) != null || attrCert.GetExtensionValue(X509Extensions.AuthorityInfoAccess) != null)
				{
					throw new PkixCertPathValidatorException("No rev avail extension is set, but also an AC revocation pointer.");
				}
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000148F0 File Offset: 0x000138F0
		internal static void AdditionalChecks(IX509AttributeCertificate attrCert, PkixParameters pkixParams)
		{
			foreach (object obj in pkixParams.GetProhibitedACAttributes())
			{
				string text = (string)obj;
				if (attrCert.GetAttributes(text) != null)
				{
					throw new PkixCertPathValidatorException("Attribute certificate contains prohibited attribute: " + text + ".");
				}
			}
			foreach (object obj2 in pkixParams.GetNecessaryACAttributes())
			{
				string text2 = (string)obj2;
				if (attrCert.GetAttributes(text2) == null)
				{
					throw new PkixCertPathValidatorException("Attribute certificate does not contain necessary attribute: " + text2 + ".");
				}
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x000149C8 File Offset: 0x000139C8
		internal static void ProcessAttrCert5(IX509AttributeCertificate attrCert, PkixParameters pkixParams)
		{
			try
			{
				attrCert.CheckValidity(PkixCertPathValidatorUtilities.GetValidDate(pkixParams));
			}
			catch (CertificateExpiredException ex)
			{
				throw new PkixCertPathValidatorException("Attribute certificate is not valid.", ex);
			}
			catch (CertificateNotYetValidException ex2)
			{
				throw new PkixCertPathValidatorException("Attribute certificate is not valid.", ex2);
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00014A1C File Offset: 0x00013A1C
		internal static void ProcessAttrCert4(X509Certificate acIssuerCert, PkixParameters pkixParams)
		{
			ISet trustedACIssuers = pkixParams.GetTrustedACIssuers();
			bool flag = false;
			foreach (object obj in trustedACIssuers)
			{
				TrustAnchor trustAnchor = (TrustAnchor)obj;
				if (acIssuerCert.SubjectDN.ToString(false, X509Name.RFC2253Symbols).Equals(trustAnchor.CAName) || acIssuerCert.Equals(trustAnchor.TrustedCert))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new PkixCertPathValidatorException("Attribute certificate issuer is not directly trusted.");
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00014AB4 File Offset: 0x00013AB4
		internal static void ProcessAttrCert3(X509Certificate acIssuerCert, PkixParameters pkixParams)
		{
			if (acIssuerCert.GetKeyUsage() != null && !acIssuerCert.GetKeyUsage()[0] && !acIssuerCert.GetKeyUsage()[1])
			{
				throw new PkixCertPathValidatorException("Attribute certificate issuer public key cannot be used to validate digital signatures.");
			}
			if (acIssuerCert.GetBasicConstraints() != -1)
			{
				throw new PkixCertPathValidatorException("Attribute certificate issuer is also a public key certificate issuer.");
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00014AF4 File Offset: 0x00013AF4
		internal static PkixCertPathValidatorResult ProcessAttrCert2(PkixCertPath certPath, PkixParameters pkixParams)
		{
			PkixCertPathValidator pkixCertPathValidator = new PkixCertPathValidator();
			PkixCertPathValidatorResult pkixCertPathValidatorResult;
			try
			{
				pkixCertPathValidatorResult = pkixCertPathValidator.Validate(certPath, pkixParams);
			}
			catch (PkixCertPathValidatorException ex)
			{
				throw new PkixCertPathValidatorException("Certification path for issuer certificate of attribute certificate could not be validated.", ex);
			}
			return pkixCertPathValidatorResult;
		}

		/// Searches for a holder public key certificate and verifies its
		/// certification path.
		///
		/// @param attrCert the attribute certificate.
		/// @param pkixParams The PKIX parameters.
		/// @return The certificate path of the holder certificate.
		/// @throws Exception if
		///             <ul>
		///             <li>no public key certificate can be found although holder
		///             information is given by an entity name or a base certificate
		///             ID</li>
		///             <li>support classes cannot be created</li>
		///             <li>no certification path for the public key certificate can
		///             be built</li>
		///             </ul>
		// Token: 0x060003D9 RID: 985 RVA: 0x00014B30 File Offset: 0x00013B30
		internal static PkixCertPath ProcessAttrCert1(IX509AttributeCertificate attrCert, PkixParameters pkixParams)
		{
			PkixCertPathBuilderResult pkixCertPathBuilderResult = null;
			ISet set = new HashSet();
			if (attrCert.Holder.GetIssuer() != null)
			{
				X509CertStoreSelector x509CertStoreSelector = new X509CertStoreSelector();
				x509CertStoreSelector.SerialNumber = attrCert.Holder.SerialNumber;
				X509Name[] issuer = attrCert.Holder.GetIssuer();
				for (int i = 0; i < issuer.Length; i++)
				{
					try
					{
						x509CertStoreSelector.Issuer = issuer[i];
						set.AddAll(PkixCertPathValidatorUtilities.FindCertificates(x509CertStoreSelector, pkixParams.GetStores()));
					}
					catch (Exception ex)
					{
						throw new PkixCertPathValidatorException("Public key certificate for attribute certificate cannot be searched.", ex);
					}
				}
				if (set.IsEmpty)
				{
					throw new PkixCertPathValidatorException("Public key certificate specified in base certificate ID for attribute certificate cannot be found.");
				}
			}
			if (attrCert.Holder.GetEntityNames() != null)
			{
				X509CertStoreSelector x509CertStoreSelector2 = new X509CertStoreSelector();
				X509Name[] entityNames = attrCert.Holder.GetEntityNames();
				for (int j = 0; j < entityNames.Length; j++)
				{
					try
					{
						x509CertStoreSelector2.Issuer = entityNames[j];
						set.AddAll(PkixCertPathValidatorUtilities.FindCertificates(x509CertStoreSelector2, pkixParams.GetStores()));
					}
					catch (Exception ex2)
					{
						throw new PkixCertPathValidatorException("Public key certificate for attribute certificate cannot be searched.", ex2);
					}
				}
				if (set.IsEmpty)
				{
					throw new PkixCertPathValidatorException("Public key certificate specified in entity name for attribute certificate cannot be found.");
				}
			}
			PkixBuilderParameters instance = PkixBuilderParameters.GetInstance(pkixParams);
			PkixCertPathValidatorException ex3 = null;
			foreach (object obj in set)
			{
				X509Certificate x509Certificate = (X509Certificate)obj;
				instance.SetTargetConstraints(new X509CertStoreSelector
				{
					Certificate = x509Certificate
				});
				PkixCertPathBuilder pkixCertPathBuilder = new PkixCertPathBuilder();
				try
				{
					pkixCertPathBuilderResult = pkixCertPathBuilder.Build(PkixBuilderParameters.GetInstance(instance));
				}
				catch (PkixCertPathBuilderException ex4)
				{
					ex3 = new PkixCertPathValidatorException("Certification path for public key certificate of attribute certificate could not be build.", ex4);
				}
			}
			if (ex3 != null)
			{
				throw ex3;
			}
			return pkixCertPathBuilderResult.CertPath;
		}

		/// Checks a distribution point for revocation information for the
		/// certificate <code>attrCert</code>.
		///
		/// @param dp The distribution point to consider.
		/// @param attrCert The attribute certificate which should be checked.
		/// @param paramsPKIX PKIX parameters.
		/// @param validDate The date when the certificate revocation status should
		///            be checked.
		/// @param issuerCert Certificate to check if it is revoked.
		/// @param reasonMask The reasons mask which is already checked.
		/// @param certPathCerts The certificates of the certification path to be
		///            checked.
		/// @throws Exception if the certificate is revoked or the status
		///             cannot be checked or some error occurs.
		// Token: 0x060003DA RID: 986 RVA: 0x00014D08 File Offset: 0x00013D08
		private static void CheckCrl(DistributionPoint dp, IX509AttributeCertificate attrCert, PkixParameters paramsPKIX, DateTime validDate, X509Certificate issuerCert, CertStatus certStatus, ReasonsMask reasonMask, IList certPathCerts)
		{
			if (attrCert.GetExtensionValue(X509Extensions.NoRevAvail) != null)
			{
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			if (validDate.CompareTo(utcNow) > 0)
			{
				throw new Exception("Validation time is in future.");
			}
			ISet completeCrls = PkixCertPathValidatorUtilities.GetCompleteCrls(dp, attrCert, utcNow, paramsPKIX);
			bool flag = false;
			Exception ex = null;
			IEnumerator enumerator = completeCrls.GetEnumerator();
			while (enumerator.MoveNext() && certStatus.Status == 11 && !reasonMask.IsAllReasons)
			{
				try
				{
					X509Crl x509Crl = (X509Crl)enumerator.Current;
					ReasonsMask reasonsMask = Rfc3280CertPathUtilities.ProcessCrlD(x509Crl, dp);
					if (reasonsMask.HasNewReasons(reasonMask))
					{
						ISet set = Rfc3280CertPathUtilities.ProcessCrlF(x509Crl, attrCert, null, null, paramsPKIX, certPathCerts);
						AsymmetricKeyParameter asymmetricKeyParameter = Rfc3280CertPathUtilities.ProcessCrlG(x509Crl, set);
						X509Crl x509Crl2 = null;
						if (paramsPKIX.IsUseDeltasEnabled)
						{
							ISet deltaCrls = PkixCertPathValidatorUtilities.GetDeltaCrls(utcNow, paramsPKIX, x509Crl);
							x509Crl2 = Rfc3280CertPathUtilities.ProcessCrlH(deltaCrls, asymmetricKeyParameter);
						}
						if (paramsPKIX.ValidityModel != 1 && attrCert.NotAfter.CompareTo(x509Crl.ThisUpdate) < 0)
						{
							throw new Exception("No valid CRL for current time found.");
						}
						Rfc3280CertPathUtilities.ProcessCrlB1(dp, attrCert, x509Crl);
						Rfc3280CertPathUtilities.ProcessCrlB2(dp, attrCert, x509Crl);
						Rfc3280CertPathUtilities.ProcessCrlC(x509Crl2, x509Crl, paramsPKIX);
						Rfc3280CertPathUtilities.ProcessCrlI(validDate, x509Crl2, attrCert, certStatus, paramsPKIX);
						Rfc3280CertPathUtilities.ProcessCrlJ(validDate, x509Crl, attrCert, certStatus);
						if (certStatus.Status == 8)
						{
							certStatus.Status = 11;
						}
						reasonMask.AddReasons(reasonsMask);
						flag = true;
					}
				}
				catch (Exception ex2)
				{
					ex = ex2;
				}
			}
			if (!flag)
			{
				throw ex;
			}
		}
	}
}

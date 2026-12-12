using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	/// The <i>Service Provider Interface</i> (<b>SPI</b>) 
	/// for the {@link CertPathValidator CertPathValidator} class. All 
	/// <code>CertPathValidator</code> implementations must include a class (the
	/// SPI class) that extends this class (<code>CertPathValidatorSpi</code>) 
	/// and implements all of its methods. In general, instances of this class 
	/// should only be accessed through the <code>CertPathValidator</code> class. 
	/// For details, see the Java Cryptography Architecture.<br />
	/// <br />
	/// <b>Concurrent Access</b><br />
	/// <br />
	/// Instances of this class need not be protected against concurrent
	/// access from multiple threads. Threads that need to access a single
	/// <code>CertPathValidatorSpi</code> instance concurrently should synchronize
	/// amongst themselves and provide the necessary locking before calling the
	/// wrapping <code>CertPathValidator</code> object.<br />
	/// <br />
	/// However, implementations of <code>CertPathValidatorSpi</code> may still
	/// encounter concurrency issues, since multiple threads each
	/// manipulating a different <code>CertPathValidatorSpi</code> instance need not
	/// synchronize.
	/// <summary>
	/// CertPathValidatorSpi implementation for X.509 Certificate validation a la RFC
	/// 3280.
	/// </summary>
	// Token: 0x0200017F RID: 383
	public class PkixCertPathValidator
	{
		// Token: 0x06000EE0 RID: 3808 RVA: 0x000566F0 File Offset: 0x000556F0
		public virtual PkixCertPathValidatorResult Validate(PkixCertPath certPath, PkixParameters paramsPkix)
		{
			if (paramsPkix.GetTrustAnchors() == null)
			{
				throw new ArgumentException("trustAnchors is null, this is not allowed for certification path validation.", "parameters");
			}
			IList certificates = certPath.Certificates;
			int count = certificates.Count;
			if (certificates.Count == 0)
			{
				throw new PkixCertPathValidatorException("Certification path is empty.", null, certPath, 0);
			}
			ISet initialPolicies = paramsPkix.GetInitialPolicies();
			TrustAnchor trustAnchor;
			try
			{
				trustAnchor = PkixCertPathValidatorUtilities.FindTrustAnchor((X509Certificate)certificates[certificates.Count - 1], paramsPkix.GetTrustAnchors());
			}
			catch (Exception ex)
			{
				throw new PkixCertPathValidatorException(ex.Message, ex, certPath, certificates.Count - 1);
			}
			if (trustAnchor == null)
			{
				throw new PkixCertPathValidatorException("Trust anchor for certification path not found.", null, certPath, -1);
			}
			int i = 0;
			IList[] array = new ArrayList[count + 1];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = new ArrayList();
			}
			ISet set = new HashSet();
			set.Add(Rfc3280CertPathUtilities.ANY_POLICY);
			PkixPolicyNode pkixPolicyNode = new PkixPolicyNode(new ArrayList(), 0, set, null, new HashSet(), Rfc3280CertPathUtilities.ANY_POLICY, false);
			array[0].Add(pkixPolicyNode);
			PkixNameConstraintValidator pkixNameConstraintValidator = new PkixNameConstraintValidator();
			ISet set2 = new HashSet();
			int num;
			if (paramsPkix.IsExplicitPolicyRequired)
			{
				num = 0;
			}
			else
			{
				num = count + 1;
			}
			int num2;
			if (paramsPkix.IsAnyPolicyInhibited)
			{
				num2 = 0;
			}
			else
			{
				num2 = count + 1;
			}
			int num3;
			if (paramsPkix.IsPolicyMappingInhibited)
			{
				num3 = 0;
			}
			else
			{
				num3 = count + 1;
			}
			X509Certificate x509Certificate = trustAnchor.TrustedCert;
			X509Name x509Name;
			AsymmetricKeyParameter asymmetricKeyParameter;
			try
			{
				if (x509Certificate != null)
				{
					x509Name = x509Certificate.SubjectDN;
					asymmetricKeyParameter = x509Certificate.GetPublicKey();
				}
				else
				{
					x509Name = new X509Name(trustAnchor.CAName);
					asymmetricKeyParameter = trustAnchor.CAPublicKey;
				}
			}
			catch (ArgumentException ex2)
			{
				throw new PkixCertPathValidatorException("Subject of trust anchor could not be (re)encoded.", ex2, certPath, -1);
			}
			AlgorithmIdentifier algorithmIdentifier = null;
			try
			{
				algorithmIdentifier = PkixCertPathValidatorUtilities.GetAlgorithmIdentifier(asymmetricKeyParameter);
			}
			catch (PkixCertPathValidatorException ex3)
			{
				throw new PkixCertPathValidatorException("Algorithm identifier of public key of trust anchor could not be read.", ex3, certPath, -1);
			}
			DerObjectIdentifier objectID = algorithmIdentifier.ObjectID;
			Asn1Encodable parameters = algorithmIdentifier.Parameters;
			int num4 = count;
			X509CertStoreSelector targetCertConstraints = paramsPkix.GetTargetCertConstraints();
			if (targetCertConstraints != null && !targetCertConstraints.Match((X509Certificate)certificates[0]))
			{
				throw new PkixCertPathValidatorException("Target certificate in certification path does not match targetConstraints.", null, certPath, 0);
			}
			IList certPathCheckers = paramsPkix.GetCertPathCheckers();
			foreach (object obj in certPathCheckers)
			{
				((PkixCertPathChecker)obj).Init(false);
			}
			X509Certificate x509Certificate2 = null;
			for (i = certificates.Count - 1; i >= 0; i--)
			{
				int num5 = count - i;
				x509Certificate2 = (X509Certificate)certificates[i];
				Rfc3280CertPathUtilities.ProcessCertA(certPath, paramsPkix, i, asymmetricKeyParameter, x509Name, x509Certificate);
				Rfc3280CertPathUtilities.ProcessCertBC(certPath, i, pkixNameConstraintValidator);
				pkixPolicyNode = Rfc3280CertPathUtilities.ProcessCertD(certPath, i, set2, pkixPolicyNode, array, num2);
				pkixPolicyNode = Rfc3280CertPathUtilities.ProcessCertE(certPath, i, pkixPolicyNode);
				Rfc3280CertPathUtilities.ProcessCertF(certPath, i, pkixPolicyNode, num);
				if (num5 != count)
				{
					if (x509Certificate2 != null && x509Certificate2.Version == 1)
					{
						throw new PkixCertPathValidatorException("Version 1 certificates can't be used as CA ones.", null, certPath, i);
					}
					Rfc3280CertPathUtilities.PrepareNextCertA(certPath, i);
					pkixPolicyNode = Rfc3280CertPathUtilities.PrepareCertB(certPath, i, array, pkixPolicyNode, num3);
					Rfc3280CertPathUtilities.PrepareNextCertG(certPath, i, pkixNameConstraintValidator);
					num = Rfc3280CertPathUtilities.PrepareNextCertH1(certPath, i, num);
					num3 = Rfc3280CertPathUtilities.PrepareNextCertH2(certPath, i, num3);
					num2 = Rfc3280CertPathUtilities.PrepareNextCertH3(certPath, i, num2);
					num = Rfc3280CertPathUtilities.PrepareNextCertI1(certPath, i, num);
					num3 = Rfc3280CertPathUtilities.PrepareNextCertI2(certPath, i, num3);
					num2 = Rfc3280CertPathUtilities.PrepareNextCertJ(certPath, i, num2);
					Rfc3280CertPathUtilities.PrepareNextCertK(certPath, i);
					num4 = Rfc3280CertPathUtilities.PrepareNextCertL(certPath, i, num4);
					num4 = Rfc3280CertPathUtilities.PrepareNextCertM(certPath, i, num4);
					Rfc3280CertPathUtilities.PrepareNextCertN(certPath, i);
					ISet set3 = x509Certificate2.GetCriticalExtensionOids();
					if (set3 != null)
					{
						set3 = new HashSet(set3);
						set3.Remove(X509Extensions.KeyUsage.Id);
						set3.Remove(X509Extensions.CertificatePolicies.Id);
						set3.Remove(X509Extensions.PolicyMappings.Id);
						set3.Remove(X509Extensions.InhibitAnyPolicy.Id);
						set3.Remove(X509Extensions.IssuingDistributionPoint.Id);
						set3.Remove(X509Extensions.DeltaCrlIndicator.Id);
						set3.Remove(X509Extensions.PolicyConstraints.Id);
						set3.Remove(X509Extensions.BasicConstraints.Id);
						set3.Remove(X509Extensions.SubjectAlternativeName.Id);
						set3.Remove(X509Extensions.NameConstraints.Id);
					}
					else
					{
						set3 = new HashSet();
					}
					Rfc3280CertPathUtilities.PrepareNextCertO(certPath, i, set3, certPathCheckers);
					x509Certificate = x509Certificate2;
					x509Name = x509Certificate.SubjectDN;
					try
					{
						asymmetricKeyParameter = PkixCertPathValidatorUtilities.GetNextWorkingKey(certPath.Certificates, i);
					}
					catch (PkixCertPathValidatorException ex4)
					{
						throw new PkixCertPathValidatorException("Next working key could not be retrieved.", ex4, certPath, i);
					}
					algorithmIdentifier = PkixCertPathValidatorUtilities.GetAlgorithmIdentifier(asymmetricKeyParameter);
					DerObjectIdentifier objectID2 = algorithmIdentifier.ObjectID;
					Asn1Encodable parameters2 = algorithmIdentifier.Parameters;
				}
			}
			num = Rfc3280CertPathUtilities.WrapupCertA(num, x509Certificate2);
			num = Rfc3280CertPathUtilities.WrapupCertB(certPath, i + 1, num);
			ISet set4 = x509Certificate2.GetCriticalExtensionOids();
			if (set4 != null)
			{
				set4 = new HashSet(set4);
				set4.Remove(X509Extensions.KeyUsage.Id);
				set4.Remove(X509Extensions.CertificatePolicies.Id);
				set4.Remove(X509Extensions.PolicyMappings.Id);
				set4.Remove(X509Extensions.InhibitAnyPolicy.Id);
				set4.Remove(X509Extensions.IssuingDistributionPoint.Id);
				set4.Remove(X509Extensions.DeltaCrlIndicator.Id);
				set4.Remove(X509Extensions.PolicyConstraints.Id);
				set4.Remove(X509Extensions.BasicConstraints.Id);
				set4.Remove(X509Extensions.SubjectAlternativeName.Id);
				set4.Remove(X509Extensions.NameConstraints.Id);
				set4.Remove(X509Extensions.CrlDistributionPoints.Id);
			}
			else
			{
				set4 = new HashSet();
			}
			Rfc3280CertPathUtilities.WrapupCertF(certPath, i + 1, certPathCheckers, set4);
			PkixPolicyNode pkixPolicyNode2 = Rfc3280CertPathUtilities.WrapupCertG(certPath, paramsPkix, initialPolicies, i + 1, array, pkixPolicyNode, set2);
			if (num > 0 || pkixPolicyNode2 != null)
			{
				return new PkixCertPathValidatorResult(trustAnchor, pkixPolicyNode2, x509Certificate2.GetPublicKey());
			}
			throw new PkixCertPathValidatorException("Path processing failed on policy.", null, certPath, i);
		}
	}
}

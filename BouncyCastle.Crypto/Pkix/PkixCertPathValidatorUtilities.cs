using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.IsisMtt;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Extension;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005E1 RID: 1505
	public class PkixCertPathValidatorUtilities
	{
		// Token: 0x06002F3B RID: 12091 RVA: 0x000FA470 File Offset: 0x000F9470
		internal static TrustAnchor FindTrustAnchor(X509Certificate cert, ISet trustAnchors)
		{
			IEnumerator enumerator = trustAnchors.GetEnumerator();
			TrustAnchor trustAnchor = null;
			AsymmetricKeyParameter asymmetricKeyParameter = null;
			Exception ex = null;
			X509CertStoreSelector x509CertStoreSelector = new X509CertStoreSelector();
			try
			{
				x509CertStoreSelector.Subject = PkixCertPathValidatorUtilities.GetIssuerPrincipal(cert);
				goto IL_00C4;
			}
			catch (IOException ex2)
			{
				throw new Exception("Cannot set subject search criteria for trust anchor.", ex2);
			}
			IL_0035:
			trustAnchor = (TrustAnchor)enumerator.Current;
			if (trustAnchor.TrustedCert != null)
			{
				if (x509CertStoreSelector.Match(trustAnchor.TrustedCert))
				{
					asymmetricKeyParameter = trustAnchor.TrustedCert.GetPublicKey();
				}
				else
				{
					trustAnchor = null;
				}
			}
			else
			{
				if (trustAnchor.CAName != null && trustAnchor.CAPublicKey != null)
				{
					try
					{
						X509Name issuerPrincipal = PkixCertPathValidatorUtilities.GetIssuerPrincipal(cert);
						X509Name x509Name = new X509Name(trustAnchor.CAName);
						if (issuerPrincipal.Equivalent(x509Name, true))
						{
							asymmetricKeyParameter = trustAnchor.CAPublicKey;
						}
						else
						{
							trustAnchor = null;
						}
						goto IL_00AF;
					}
					catch (InvalidParameterException)
					{
						trustAnchor = null;
						goto IL_00AF;
					}
				}
				trustAnchor = null;
			}
			IL_00AF:
			if (asymmetricKeyParameter != null)
			{
				try
				{
					cert.Verify(asymmetricKeyParameter);
				}
				catch (Exception ex3)
				{
					ex = ex3;
					trustAnchor = null;
				}
			}
			IL_00C4:
			if (enumerator.MoveNext() && trustAnchor == null)
			{
				goto IL_0035;
			}
			if (trustAnchor == null && ex != null)
			{
				throw new Exception("TrustAnchor found but certificate validation failed.", ex);
			}
			return trustAnchor;
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x000FA5B0 File Offset: 0x000F95B0
		internal static void AddAdditionalStoresFromAltNames(X509Certificate cert, PkixParameters pkixParams)
		{
			if (cert.GetIssuerAlternativeNames() != null)
			{
				foreach (object obj in cert.GetIssuerAlternativeNames())
				{
					IList list = (IList)obj;
					if (list[0].Equals(6))
					{
						string text = (string)list[1];
						PkixCertPathValidatorUtilities.AddAdditionalStoreFromLocation(text, pkixParams);
					}
				}
			}
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x000FA610 File Offset: 0x000F9610
		internal static DateTime GetValidDate(PkixParameters paramsPKIX)
		{
			DateTimeObject date = paramsPKIX.Date;
			if (date == null)
			{
				return DateTime.UtcNow;
			}
			return date.Value;
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x000FA634 File Offset: 0x000F9634
		internal static X509Name GetIssuerPrincipal(object cert)
		{
			if (cert is X509Certificate)
			{
				return ((X509Certificate)cert).IssuerDN;
			}
			return ((IX509AttributeCertificate)cert).Issuer.GetPrincipals()[0];
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000FA668 File Offset: 0x000F9668
		internal static bool IsSelfIssued(X509Certificate cert)
		{
			return cert.SubjectDN.Equivalent(cert.IssuerDN, true);
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000FA688 File Offset: 0x000F9688
		internal static AlgorithmIdentifier GetAlgorithmIdentifier(AsymmetricKeyParameter key)
		{
			AlgorithmIdentifier algorithmID;
			try
			{
				SubjectPublicKeyInfo subjectPublicKeyInfo = SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(key);
				algorithmID = subjectPublicKeyInfo.AlgorithmID;
			}
			catch (Exception ex)
			{
				throw new PkixCertPathValidatorException("Subject public key cannot be decoded.", ex);
			}
			return algorithmID;
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x000FA6D0 File Offset: 0x000F96D0
		internal static bool IsAnyPolicy(ISet policySet)
		{
			return policySet == null || policySet.Contains(PkixCertPathValidatorUtilities.ANY_POLICY) || policySet.Count == 0;
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x000FA6F8 File Offset: 0x000F96F8
		internal static void AddAdditionalStoreFromLocation(string location, PkixParameters pkixParams)
		{
			if (pkixParams.IsAdditionalLocationsEnabled)
			{
				try
				{
					if (Platform.StartsWith(location, "ldap://"))
					{
						location = location.Substring(7);
						int num = location.IndexOf('/');
						if (num != -1)
						{
							"ldap://" + location.Substring(0, num);
						}
						else
						{
							"ldap://" + location;
						}
						throw Platform.CreateNotImplementedException("LDAP cert/CRL stores");
					}
				}
				catch (Exception)
				{
					throw new Exception("Exception adding X.509 stores.");
				}
			}
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x000FA788 File Offset: 0x000F9788
		private static BigInteger GetSerialNumber(object cert)
		{
			if (cert is X509Certificate)
			{
				return ((X509Certificate)cert).SerialNumber;
			}
			return ((X509V2AttributeCertificate)cert).SerialNumber;
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x000FA7B4 File Offset: 0x000F97B4
		internal static ISet GetQualifierSet(Asn1Sequence qualifiers)
		{
			ISet set = new HashSet();
			if (qualifiers == null)
			{
				return set;
			}
			foreach (object obj in qualifiers)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				try
				{
					set.Add(PolicyQualifierInfo.GetInstance(asn1Encodable.ToAsn1Object()));
				}
				catch (IOException ex)
				{
					throw new PkixCertPathValidatorException("Policy qualifier info cannot be decoded.", ex);
				}
			}
			return set;
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x000FA854 File Offset: 0x000F9854
		internal static PkixPolicyNode RemovePolicyNode(PkixPolicyNode validPolicyTree, IList[] policyNodes, PkixPolicyNode _node)
		{
			PkixPolicyNode parent = _node.Parent;
			if (validPolicyTree == null)
			{
				return null;
			}
			if (parent == null)
			{
				for (int i = 0; i < policyNodes.Length; i++)
				{
					policyNodes[i] = Platform.CreateArrayList();
				}
				return null;
			}
			parent.RemoveChild(_node);
			PkixCertPathValidatorUtilities.RemovePolicyNodeRecurse(policyNodes, _node);
			return validPolicyTree;
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x000FA898 File Offset: 0x000F9898
		private static void RemovePolicyNodeRecurse(IList[] policyNodes, PkixPolicyNode _node)
		{
			policyNodes[_node.Depth].Remove(_node);
			if (_node.HasChildren)
			{
				foreach (object obj in _node.Children)
				{
					PkixPolicyNode pkixPolicyNode = (PkixPolicyNode)obj;
					PkixCertPathValidatorUtilities.RemovePolicyNodeRecurse(policyNodes, pkixPolicyNode);
				}
			}
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x000FA914 File Offset: 0x000F9914
		internal static void PrepareNextCertB1(int i, IList[] policyNodes, string id_p, IDictionary m_idp, X509Certificate cert)
		{
			bool flag = false;
			foreach (object obj in policyNodes[i])
			{
				PkixPolicyNode pkixPolicyNode = (PkixPolicyNode)obj;
				if (pkixPolicyNode.ValidPolicy.Equals(id_p))
				{
					flag = true;
					pkixPolicyNode.ExpectedPolicies = (ISet)m_idp[id_p];
					break;
				}
			}
			if (!flag)
			{
				foreach (object obj2 in policyNodes[i])
				{
					PkixPolicyNode pkixPolicyNode2 = (PkixPolicyNode)obj2;
					if (PkixCertPathValidatorUtilities.ANY_POLICY.Equals(pkixPolicyNode2.ValidPolicy))
					{
						ISet set = null;
						Asn1Sequence asn1Sequence = null;
						try
						{
							asn1Sequence = Asn1Sequence.GetInstance(PkixCertPathValidatorUtilities.GetExtensionValue(cert, X509Extensions.CertificatePolicies));
						}
						catch (Exception ex)
						{
							throw new Exception("Certificate policies cannot be decoded.", ex);
						}
						IEnumerator enumerator2 = asn1Sequence.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							PolicyInformation policyInformation = null;
							try
							{
								policyInformation = PolicyInformation.GetInstance(enumerator2.Current);
							}
							catch (Exception ex2)
							{
								throw new Exception("Policy information cannot be decoded.", ex2);
							}
							if (PkixCertPathValidatorUtilities.ANY_POLICY.Equals(policyInformation.PolicyIdentifier.Id))
							{
								try
								{
									set = PkixCertPathValidatorUtilities.GetQualifierSet(policyInformation.PolicyQualifiers);
									break;
								}
								catch (PkixCertPathValidatorException ex3)
								{
									throw new PkixCertPathValidatorException("Policy qualifier info set could not be built.", ex3);
								}
							}
						}
						bool flag2 = false;
						ISet criticalExtensionOids = cert.GetCriticalExtensionOids();
						if (criticalExtensionOids != null)
						{
							flag2 = criticalExtensionOids.Contains(X509Extensions.CertificatePolicies.Id);
						}
						PkixPolicyNode parent = pkixPolicyNode2.Parent;
						if (PkixCertPathValidatorUtilities.ANY_POLICY.Equals(parent.ValidPolicy))
						{
							PkixPolicyNode pkixPolicyNode3 = new PkixPolicyNode(Platform.CreateArrayList(), i, (ISet)m_idp[id_p], parent, set, id_p, flag2);
							parent.AddChild(pkixPolicyNode3);
							policyNodes[i].Add(pkixPolicyNode3);
							return;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x000FAAFC File Offset: 0x000F9AFC
		internal static PkixPolicyNode PrepareNextCertB2(int i, IList[] policyNodes, string id_p, PkixPolicyNode validPolicyTree)
		{
			int num = 0;
			foreach (object obj in Platform.CreateArrayList(policyNodes[i]))
			{
				PkixPolicyNode pkixPolicyNode = (PkixPolicyNode)obj;
				if (pkixPolicyNode.ValidPolicy.Equals(id_p))
				{
					PkixPolicyNode parent = pkixPolicyNode.Parent;
					parent.RemoveChild(pkixPolicyNode);
					policyNodes[i].RemoveAt(num);
					for (int j = i - 1; j >= 0; j--)
					{
						IList list = policyNodes[j];
						for (int k = 0; k < list.Count; k++)
						{
							PkixPolicyNode pkixPolicyNode2 = (PkixPolicyNode)list[k];
							if (!pkixPolicyNode2.HasChildren)
							{
								validPolicyTree = PkixCertPathValidatorUtilities.RemovePolicyNode(validPolicyTree, policyNodes, pkixPolicyNode2);
								if (validPolicyTree == null)
								{
									break;
								}
							}
						}
					}
				}
				else
				{
					num++;
				}
			}
			return validPolicyTree;
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x000FABE8 File Offset: 0x000F9BE8
		internal static void GetCertStatus(DateTime validDate, X509Crl crl, object cert, CertStatus certStatus)
		{
			X509Crl x509Crl = null;
			try
			{
				x509Crl = new X509Crl(CertificateList.GetInstance((Asn1Sequence)Asn1Object.FromByteArray(crl.GetEncoded())));
			}
			catch (Exception ex)
			{
				throw new Exception("Bouncy Castle X509Crl could not be created.", ex);
			}
			X509CrlEntry revokedCertificate = x509Crl.GetRevokedCertificate(PkixCertPathValidatorUtilities.GetSerialNumber(cert));
			if (revokedCertificate == null)
			{
				return;
			}
			X509Name issuerPrincipal = PkixCertPathValidatorUtilities.GetIssuerPrincipal(cert);
			if (issuerPrincipal.Equivalent(revokedCertificate.GetCertificateIssuer(), true) || issuerPrincipal.Equivalent(crl.IssuerDN, true))
			{
				DerEnumerated derEnumerated = null;
				if (revokedCertificate.HasExtensions)
				{
					try
					{
						derEnumerated = DerEnumerated.GetInstance(PkixCertPathValidatorUtilities.GetExtensionValue(revokedCertificate, X509Extensions.ReasonCode));
					}
					catch (Exception ex2)
					{
						throw new Exception("Reason code CRL entry extension could not be decoded.", ex2);
					}
				}
				if (validDate.Ticks >= revokedCertificate.RevocationDate.Ticks || derEnumerated == null || derEnumerated.Value.TestBit(0) || derEnumerated.Value.TestBit(1) || derEnumerated.Value.TestBit(2) || derEnumerated.Value.TestBit(8))
				{
					if (derEnumerated != null)
					{
						certStatus.Status = derEnumerated.Value.SignValue;
					}
					else
					{
						certStatus.Status = 0;
					}
					certStatus.RevocationDate = new DateTimeObject(revokedCertificate.RevocationDate);
				}
			}
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x000FAD44 File Offset: 0x000F9D44
		internal static AsymmetricKeyParameter GetNextWorkingKey(IList certs, int index)
		{
			X509Certificate x509Certificate = (X509Certificate)certs[index];
			AsymmetricKeyParameter asymmetricKeyParameter = x509Certificate.GetPublicKey();
			if (!(asymmetricKeyParameter is DsaPublicKeyParameters))
			{
				return asymmetricKeyParameter;
			}
			DsaPublicKeyParameters dsaPublicKeyParameters = (DsaPublicKeyParameters)asymmetricKeyParameter;
			if (dsaPublicKeyParameters.Parameters != null)
			{
				return dsaPublicKeyParameters;
			}
			for (int i = index + 1; i < certs.Count; i++)
			{
				X509Certificate x509Certificate2 = (X509Certificate)certs[i];
				asymmetricKeyParameter = x509Certificate2.GetPublicKey();
				if (!(asymmetricKeyParameter is DsaPublicKeyParameters))
				{
					throw new PkixCertPathValidatorException("DSA parameters cannot be inherited from previous certificate.");
				}
				DsaPublicKeyParameters dsaPublicKeyParameters2 = (DsaPublicKeyParameters)asymmetricKeyParameter;
				if (dsaPublicKeyParameters2.Parameters != null)
				{
					DsaParameters parameters = dsaPublicKeyParameters2.Parameters;
					try
					{
						return new DsaPublicKeyParameters(dsaPublicKeyParameters.Y, parameters);
					}
					catch (Exception ex)
					{
						throw new Exception(ex.Message);
					}
				}
			}
			throw new PkixCertPathValidatorException("DSA parameters cannot be inherited from previous certificate.");
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x000FAE20 File Offset: 0x000F9E20
		internal static DateTime GetValidCertDateFromValidityModel(PkixParameters paramsPkix, PkixCertPath certPath, int index)
		{
			if (paramsPkix.ValidityModel != 1)
			{
				return PkixCertPathValidatorUtilities.GetValidDate(paramsPkix);
			}
			if (index <= 0)
			{
				return PkixCertPathValidatorUtilities.GetValidDate(paramsPkix);
			}
			if (index - 1 == 0)
			{
				DerGeneralizedTime derGeneralizedTime = null;
				try
				{
					X509Certificate x509Certificate = (X509Certificate)certPath.Certificates[index - 1];
					Asn1OctetString extensionValue = x509Certificate.GetExtensionValue(IsisMttObjectIdentifiers.IdIsisMttATDateOfCertGen);
					derGeneralizedTime = DerGeneralizedTime.GetInstance(extensionValue);
				}
				catch (ArgumentException)
				{
					throw new Exception("Date of cert gen extension could not be read.");
				}
				if (derGeneralizedTime != null)
				{
					try
					{
						return derGeneralizedTime.ToDateTime();
					}
					catch (ArgumentException ex)
					{
						throw new Exception("Date from date of cert gen extension could not be parsed.", ex);
					}
				}
			}
			return ((X509Certificate)certPath.Certificates[index - 1]).NotBefore;
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x000FAEF0 File Offset: 0x000F9EF0
		internal static ICollection FindCertificates(X509CertStoreSelector certSelect, IList certStores)
		{
			ISet set = new HashSet();
			foreach (object obj in certStores)
			{
				IX509Store ix509Store = (IX509Store)obj;
				try
				{
					foreach (object obj2 in ix509Store.GetMatches(certSelect))
					{
						X509Certificate x509Certificate = (X509Certificate)obj2;
						set.Add(x509Certificate);
					}
				}
				catch (Exception ex)
				{
					throw new Exception("Problem while picking certificates from X.509 store.", ex);
				}
			}
			return set;
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x000FAFDC File Offset: 0x000F9FDC
		internal static void GetCrlIssuersFromDistributionPoint(DistributionPoint dp, ICollection issuerPrincipals, X509CrlStoreSelector selector, PkixParameters pkixParams)
		{
			IList list = Platform.CreateArrayList();
			if (dp.CrlIssuer != null)
			{
				GeneralName[] names = dp.CrlIssuer.GetNames();
				for (int i = 0; i < names.Length; i++)
				{
					if (names[i].TagNo == 4)
					{
						try
						{
							list.Add(X509Name.GetInstance(names[i].Name.ToAsn1Object()));
						}
						catch (IOException ex)
						{
							throw new Exception("CRL issuer information from distribution point cannot be decoded.", ex);
						}
					}
				}
			}
			else
			{
				if (dp.DistributionPointName == null)
				{
					throw new Exception("CRL issuer is omitted from distribution point but no distributionPoint field present.");
				}
				foreach (object obj in issuerPrincipals)
				{
					list.Add((X509Name)obj);
				}
			}
			selector.Issuers = list;
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000FB0A4 File Offset: 0x000FA0A4
		internal static ISet GetCompleteCrls(DistributionPoint dp, object cert, DateTime currentDate, PkixParameters paramsPKIX)
		{
			X509CrlStoreSelector x509CrlStoreSelector = new X509CrlStoreSelector();
			try
			{
				ISet set = new HashSet();
				if (cert is X509V2AttributeCertificate)
				{
					set.Add(((X509V2AttributeCertificate)cert).Issuer.GetPrincipals()[0]);
				}
				else
				{
					set.Add(PkixCertPathValidatorUtilities.GetIssuerPrincipal(cert));
				}
				PkixCertPathValidatorUtilities.GetCrlIssuersFromDistributionPoint(dp, set, x509CrlStoreSelector, paramsPKIX);
			}
			catch (Exception ex)
			{
				throw new Exception("Could not get issuer information from distribution point.", ex);
			}
			if (cert is X509Certificate)
			{
				x509CrlStoreSelector.CertificateChecking = (X509Certificate)cert;
			}
			else if (cert is X509V2AttributeCertificate)
			{
				x509CrlStoreSelector.AttrCertChecking = (IX509AttributeCertificate)cert;
			}
			x509CrlStoreSelector.CompleteCrlEnabled = true;
			ISet set2 = PkixCertPathValidatorUtilities.CrlUtilities.FindCrls(x509CrlStoreSelector, paramsPKIX, currentDate);
			if (!set2.IsEmpty)
			{
				return set2;
			}
			if (cert is IX509AttributeCertificate)
			{
				IX509AttributeCertificate ix509AttributeCertificate = (IX509AttributeCertificate)cert;
				throw new Exception("No CRLs found for issuer \"" + ix509AttributeCertificate.Issuer.GetPrincipals()[0] + "\"");
			}
			X509Certificate x509Certificate = (X509Certificate)cert;
			throw new Exception("No CRLs found for issuer \"" + x509Certificate.IssuerDN + "\"");
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x000FB1C0 File Offset: 0x000FA1C0
		internal static ISet GetDeltaCrls(DateTime currentDate, PkixParameters paramsPKIX, X509Crl completeCRL)
		{
			X509CrlStoreSelector x509CrlStoreSelector = new X509CrlStoreSelector();
			try
			{
				IList list = Platform.CreateArrayList();
				list.Add(completeCRL.IssuerDN);
				x509CrlStoreSelector.Issuers = list;
			}
			catch (IOException ex)
			{
				throw new Exception("Cannot extract issuer from CRL.", ex);
			}
			BigInteger bigInteger = null;
			try
			{
				Asn1Object extensionValue = PkixCertPathValidatorUtilities.GetExtensionValue(completeCRL, X509Extensions.CrlNumber);
				if (extensionValue != null)
				{
					bigInteger = DerInteger.GetInstance(extensionValue).PositiveValue;
				}
			}
			catch (Exception ex2)
			{
				throw new Exception("CRL number extension could not be extracted from CRL.", ex2);
			}
			byte[] array = null;
			try
			{
				Asn1Object extensionValue2 = PkixCertPathValidatorUtilities.GetExtensionValue(completeCRL, X509Extensions.IssuingDistributionPoint);
				if (extensionValue2 != null)
				{
					array = extensionValue2.GetDerEncoded();
				}
			}
			catch (Exception ex3)
			{
				throw new Exception("Issuing distribution point extension value could not be read.", ex3);
			}
			x509CrlStoreSelector.MinCrlNumber = ((bigInteger == null) ? null : bigInteger.Add(BigInteger.One));
			x509CrlStoreSelector.IssuingDistributionPoint = array;
			x509CrlStoreSelector.IssuingDistributionPointEnabled = true;
			x509CrlStoreSelector.MaxBaseCrlNumber = bigInteger;
			ISet set = PkixCertPathValidatorUtilities.CrlUtilities.FindCrls(x509CrlStoreSelector, paramsPKIX, currentDate);
			ISet set2 = new HashSet();
			foreach (object obj in set)
			{
				X509Crl x509Crl = (X509Crl)obj;
				if (PkixCertPathValidatorUtilities.isDeltaCrl(x509Crl))
				{
					set2.Add(x509Crl);
				}
			}
			return set2;
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000FB350 File Offset: 0x000FA350
		private static bool isDeltaCrl(X509Crl crl)
		{
			ISet criticalExtensionOids = crl.GetCriticalExtensionOids();
			return criticalExtensionOids.Contains(X509Extensions.DeltaCrlIndicator.Id);
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000FB374 File Offset: 0x000FA374
		internal static ICollection FindCertificates(X509AttrCertStoreSelector certSelect, IList certStores)
		{
			ISet set = new HashSet();
			foreach (object obj in certStores)
			{
				IX509Store ix509Store = (IX509Store)obj;
				try
				{
					foreach (object obj2 in ix509Store.GetMatches(certSelect))
					{
						X509V2AttributeCertificate x509V2AttributeCertificate = (X509V2AttributeCertificate)obj2;
						set.Add(x509V2AttributeCertificate);
					}
				}
				catch (Exception ex)
				{
					throw new Exception("Problem while picking certificates from X.509 store.", ex);
				}
			}
			return set;
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000FB460 File Offset: 0x000FA460
		internal static void AddAdditionalStoresFromCrlDistributionPoint(CrlDistPoint crldp, PkixParameters pkixParams)
		{
			if (crldp != null)
			{
				DistributionPoint[] array = null;
				try
				{
					array = crldp.GetDistributionPoints();
				}
				catch (Exception ex)
				{
					throw new Exception("Distribution points could not be read.", ex);
				}
				for (int i = 0; i < array.Length; i++)
				{
					DistributionPointName distributionPointName = array[i].DistributionPointName;
					if (distributionPointName != null && distributionPointName.PointType == 0)
					{
						GeneralName[] names = GeneralNames.GetInstance(distributionPointName.Name).GetNames();
						for (int j = 0; j < names.Length; j++)
						{
							if (names[j].TagNo == 6)
							{
								string @string = DerIA5String.GetInstance(names[j].Name).GetString();
								PkixCertPathValidatorUtilities.AddAdditionalStoreFromLocation(@string, pkixParams);
							}
						}
					}
				}
			}
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x000FB51C File Offset: 0x000FA51C
		internal static bool ProcessCertD1i(int index, IList[] policyNodes, DerObjectIdentifier pOid, ISet pq)
		{
			IList list = policyNodes[index - 1];
			for (int i = 0; i < list.Count; i++)
			{
				PkixPolicyNode pkixPolicyNode = (PkixPolicyNode)list[i];
				ISet expectedPolicies = pkixPolicyNode.ExpectedPolicies;
				if (expectedPolicies.Contains(pOid.Id))
				{
					ISet set = new HashSet();
					set.Add(pOid.Id);
					PkixPolicyNode pkixPolicyNode2 = new PkixPolicyNode(Platform.CreateArrayList(), index, set, pkixPolicyNode, pq, pOid.Id, false);
					pkixPolicyNode.AddChild(pkixPolicyNode2);
					policyNodes[index].Add(pkixPolicyNode2);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000FB5A4 File Offset: 0x000FA5A4
		internal static void ProcessCertD1ii(int index, IList[] policyNodes, DerObjectIdentifier _poid, ISet _pq)
		{
			IList list = policyNodes[index - 1];
			for (int i = 0; i < list.Count; i++)
			{
				PkixPolicyNode pkixPolicyNode = (PkixPolicyNode)list[i];
				if (PkixCertPathValidatorUtilities.ANY_POLICY.Equals(pkixPolicyNode.ValidPolicy))
				{
					ISet set = new HashSet();
					set.Add(_poid.Id);
					PkixPolicyNode pkixPolicyNode2 = new PkixPolicyNode(Platform.CreateArrayList(), index, set, pkixPolicyNode, _pq, _poid.Id, false);
					pkixPolicyNode.AddChild(pkixPolicyNode2);
					policyNodes[index].Add(pkixPolicyNode2);
					return;
				}
			}
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000FB624 File Offset: 0x000FA624
		internal static ICollection FindIssuerCerts(X509Certificate cert, PkixBuilderParameters pkixParams)
		{
			X509CertStoreSelector x509CertStoreSelector = new X509CertStoreSelector();
			ISet set = new HashSet();
			try
			{
				x509CertStoreSelector.Subject = cert.IssuerDN;
			}
			catch (IOException ex)
			{
				throw new Exception("Subject criteria for certificate selector to find issuer certificate could not be set.", ex);
			}
			try
			{
				set.AddAll(PkixCertPathValidatorUtilities.FindCertificates(x509CertStoreSelector, pkixParams.GetStores()));
				set.AddAll(PkixCertPathValidatorUtilities.FindCertificates(x509CertStoreSelector, pkixParams.GetAdditionalStores()));
			}
			catch (Exception ex2)
			{
				throw new Exception("Issuer certificate cannot be searched.", ex2);
			}
			return set;
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x000FB6C0 File Offset: 0x000FA6C0
		internal static Asn1Object GetExtensionValue(IX509Extension ext, DerObjectIdentifier oid)
		{
			Asn1OctetString extensionValue = ext.GetExtensionValue(oid);
			if (extensionValue == null)
			{
				return null;
			}
			return X509ExtensionUtilities.FromExtensionValue(extensionValue);
		}

		// Token: 0x04001742 RID: 5954
		private static readonly PkixCrlUtilities CrlUtilities = new PkixCrlUtilities();

		// Token: 0x04001743 RID: 5955
		internal static readonly string ANY_POLICY = "2.5.29.32.0";

		// Token: 0x04001744 RID: 5956
		internal static readonly string CRL_NUMBER = X509Extensions.CrlNumber.Id;

		// Token: 0x04001745 RID: 5957
		internal static readonly int KEY_CERT_SIGN = 5;

		// Token: 0x04001746 RID: 5958
		internal static readonly int CRL_SIGN = 6;

		// Token: 0x04001747 RID: 5959
		internal static readonly string[] crlReasons = new string[]
		{
			"unspecified", "keyCompromise", "cACompromise", "affiliationChanged", "superseded", "cessationOfOperation", "certificateHold", "unknown", "removeFromCRL", "privilegeWithdrawn",
			"aACompromise"
		};
	}
}

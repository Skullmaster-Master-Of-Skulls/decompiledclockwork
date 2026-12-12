using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Utilities.Encoders;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005CB RID: 1483
	public class Pkcs12Store
	{
		// Token: 0x06002E91 RID: 11921 RVA: 0x000F5C08 File Offset: 0x000F4C08
		private static SubjectKeyIdentifier CreateSubjectKeyID(AsymmetricKeyParameter pubKey)
		{
			return new SubjectKeyIdentifier(SubjectPublicKeyInfoFactory.CreateSubjectPublicKeyInfo(pubKey));
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x000F5C20 File Offset: 0x000F4C20
		internal Pkcs12Store(DerObjectIdentifier keyAlgorithm, DerObjectIdentifier certAlgorithm, bool useDerEncoding)
		{
			this.keyAlgorithm = keyAlgorithm;
			this.certAlgorithm = certAlgorithm;
			this.useDerEncoding = useDerEncoding;
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x000F5C88 File Offset: 0x000F4C88
		public Pkcs12Store()
			: this(PkcsObjectIdentifiers.PbeWithShaAnd3KeyTripleDesCbc, PkcsObjectIdentifiers.PbewithShaAnd40BitRC2Cbc, false)
		{
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x000F5CA8 File Offset: 0x000F4CA8
		public Pkcs12Store(Stream input, char[] password)
			: this()
		{
			this.Load(input, password);
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x000F5CC4 File Offset: 0x000F4CC4
		protected virtual void LoadKeyBag(PrivateKeyInfo privKeyInfo, Asn1Set bagAttributes)
		{
			AsymmetricKeyParameter asymmetricKeyParameter = PrivateKeyFactory.CreateKey(privKeyInfo);
			IDictionary dictionary = Platform.CreateHashtable();
			AsymmetricKeyEntry asymmetricKeyEntry = new AsymmetricKeyEntry(asymmetricKeyParameter, dictionary);
			string text = null;
			Asn1OctetString asn1OctetString = null;
			if (bagAttributes != null)
			{
				foreach (object obj in bagAttributes)
				{
					Asn1Sequence asn1Sequence = (Asn1Sequence)obj;
					DerObjectIdentifier instance = DerObjectIdentifier.GetInstance(asn1Sequence[0]);
					Asn1Set instance2 = Asn1Set.GetInstance(asn1Sequence[1]);
					if (instance2.Count > 0)
					{
						Asn1Encodable asn1Encodable = instance2[0];
						if (dictionary.Contains(instance.Id))
						{
							if (!dictionary[instance.Id].Equals(asn1Encodable))
							{
								throw new IOException("attempt to add existing attribute with different value");
							}
						}
						else
						{
							dictionary.Add(instance.Id, asn1Encodable);
						}
						if (instance.Equals(PkcsObjectIdentifiers.Pkcs9AtFriendlyName))
						{
							text = ((DerBmpString)asn1Encodable).GetString();
							this.keys[text] = asymmetricKeyEntry;
						}
						else if (instance.Equals(PkcsObjectIdentifiers.Pkcs9AtLocalKeyID))
						{
							asn1OctetString = (Asn1OctetString)asn1Encodable;
						}
					}
				}
			}
			if (asn1OctetString == null)
			{
				this.unmarkedKeyEntry = asymmetricKeyEntry;
				return;
			}
			string text2 = Hex.ToHexString(asn1OctetString.GetOctets());
			if (text == null)
			{
				this.keys[text2] = asymmetricKeyEntry;
				return;
			}
			this.localIds[text] = text2;
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x000F5E40 File Offset: 0x000F4E40
		protected virtual void LoadPkcs8ShroudedKeyBag(EncryptedPrivateKeyInfo encPrivKeyInfo, Asn1Set bagAttributes, char[] password, bool wrongPkcs12Zero)
		{
			if (password != null)
			{
				PrivateKeyInfo privateKeyInfo = PrivateKeyInfoFactory.CreatePrivateKeyInfo(password, wrongPkcs12Zero, encPrivKeyInfo);
				this.LoadKeyBag(privateKeyInfo, bagAttributes);
			}
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x000F5E64 File Offset: 0x000F4E64
		public void Load(Stream input, char[] password)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			Asn1Sequence asn1Sequence = (Asn1Sequence)Asn1Object.FromStream(input);
			Pfx pfx = new Pfx(asn1Sequence);
			ContentInfo authSafe = pfx.AuthSafe;
			bool flag = false;
			if (password != null && pfx.MacData != null)
			{
				MacData macData = pfx.MacData;
				DigestInfo mac = macData.Mac;
				AlgorithmIdentifier algorithmID = mac.AlgorithmID;
				byte[] salt = macData.GetSalt();
				int intValue = macData.IterationCount.IntValue;
				byte[] octets = ((Asn1OctetString)authSafe.Content).GetOctets();
				byte[] array = Pkcs12Store.CalculatePbeMac(algorithmID.Algorithm, salt, intValue, password, false, octets);
				byte[] digest = mac.GetDigest();
				if (!Arrays.ConstantTimeAreEqual(array, digest))
				{
					if (password.Length > 0)
					{
						throw new IOException("PKCS12 key store MAC invalid - wrong password or corrupted file.");
					}
					array = Pkcs12Store.CalculatePbeMac(algorithmID.Algorithm, salt, intValue, password, true, octets);
					if (!Arrays.ConstantTimeAreEqual(array, digest))
					{
						throw new IOException("PKCS12 key store MAC invalid - wrong password or corrupted file.");
					}
					flag = true;
				}
			}
			this.keys.Clear();
			this.localIds.Clear();
			this.unmarkedKeyEntry = null;
			IList list = Platform.CreateArrayList();
			if (authSafe.ContentType.Equals(PkcsObjectIdentifiers.Data))
			{
				byte[] octets2 = ((Asn1OctetString)authSafe.Content).GetOctets();
				AuthenticatedSafe authenticatedSafe = new AuthenticatedSafe((Asn1Sequence)Asn1Object.FromByteArray(octets2));
				ContentInfo[] contentInfo = authenticatedSafe.GetContentInfo();
				foreach (ContentInfo contentInfo2 in contentInfo)
				{
					DerObjectIdentifier contentType = contentInfo2.ContentType;
					byte[] array3 = null;
					if (contentType.Equals(PkcsObjectIdentifiers.Data))
					{
						array3 = ((Asn1OctetString)contentInfo2.Content).GetOctets();
					}
					else if (contentType.Equals(PkcsObjectIdentifiers.EncryptedData) && password != null)
					{
						EncryptedData instance = EncryptedData.GetInstance(contentInfo2.Content);
						array3 = Pkcs12Store.CryptPbeData(false, instance.EncryptionAlgorithm, password, flag, instance.Content.GetOctets());
					}
					if (array3 != null)
					{
						Asn1Sequence asn1Sequence2 = (Asn1Sequence)Asn1Object.FromByteArray(array3);
						foreach (object obj in asn1Sequence2)
						{
							Asn1Sequence asn1Sequence3 = (Asn1Sequence)obj;
							SafeBag safeBag = new SafeBag(asn1Sequence3);
							if (safeBag.BagID.Equals(PkcsObjectIdentifiers.CertBag))
							{
								list.Add(safeBag);
							}
							else if (safeBag.BagID.Equals(PkcsObjectIdentifiers.Pkcs8ShroudedKeyBag))
							{
								this.LoadPkcs8ShroudedKeyBag(EncryptedPrivateKeyInfo.GetInstance(safeBag.BagValue), safeBag.BagAttributes, password, flag);
							}
							else if (safeBag.BagID.Equals(PkcsObjectIdentifiers.KeyBag))
							{
								this.LoadKeyBag(PrivateKeyInfo.GetInstance(safeBag.BagValue), safeBag.BagAttributes);
							}
						}
					}
				}
			}
			this.certs.Clear();
			this.chainCerts.Clear();
			this.keyCerts.Clear();
			foreach (object obj2 in list)
			{
				SafeBag safeBag2 = (SafeBag)obj2;
				CertBag certBag = new CertBag((Asn1Sequence)safeBag2.BagValue);
				byte[] octets3 = ((Asn1OctetString)certBag.CertValue).GetOctets();
				X509Certificate x509Certificate = new X509CertificateParser().ReadCertificate(octets3);
				IDictionary dictionary = Platform.CreateHashtable();
				Asn1OctetString asn1OctetString = null;
				string text = null;
				if (safeBag2.BagAttributes != null)
				{
					foreach (object obj3 in safeBag2.BagAttributes)
					{
						Asn1Sequence asn1Sequence4 = (Asn1Sequence)obj3;
						DerObjectIdentifier instance2 = DerObjectIdentifier.GetInstance(asn1Sequence4[0]);
						Asn1Set instance3 = Asn1Set.GetInstance(asn1Sequence4[1]);
						if (instance3.Count > 0)
						{
							Asn1Encodable asn1Encodable = instance3[0];
							if (dictionary.Contains(instance2.Id))
							{
								if (!dictionary[instance2.Id].Equals(asn1Encodable))
								{
									throw new IOException("attempt to add existing attribute with different value");
								}
							}
							else
							{
								dictionary.Add(instance2.Id, asn1Encodable);
							}
							if (instance2.Equals(PkcsObjectIdentifiers.Pkcs9AtFriendlyName))
							{
								text = ((DerBmpString)asn1Encodable).GetString();
							}
							else if (instance2.Equals(PkcsObjectIdentifiers.Pkcs9AtLocalKeyID))
							{
								asn1OctetString = (Asn1OctetString)asn1Encodable;
							}
						}
					}
				}
				Pkcs12Store.CertId certId = new Pkcs12Store.CertId(x509Certificate.GetPublicKey());
				X509CertificateEntry x509CertificateEntry = new X509CertificateEntry(x509Certificate, dictionary);
				this.chainCerts[certId] = x509CertificateEntry;
				if (this.unmarkedKeyEntry != null)
				{
					if (this.keyCerts.Count == 0)
					{
						string text2 = Hex.ToHexString(certId.Id);
						this.keyCerts[text2] = x509CertificateEntry;
						this.keys[text2] = this.unmarkedKeyEntry;
					}
				}
				else
				{
					if (asn1OctetString != null)
					{
						string text3 = Hex.ToHexString(asn1OctetString.GetOctets());
						this.keyCerts[text3] = x509CertificateEntry;
					}
					if (text != null)
					{
						this.certs[text] = x509CertificateEntry;
					}
				}
			}
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x000F63B4 File Offset: 0x000F53B4
		public AsymmetricKeyEntry GetKey(string alias)
		{
			if (alias == null)
			{
				throw new ArgumentNullException("alias");
			}
			return (AsymmetricKeyEntry)this.keys[alias];
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x000F63E0 File Offset: 0x000F53E0
		public bool IsCertificateEntry(string alias)
		{
			if (alias == null)
			{
				throw new ArgumentNullException("alias");
			}
			return this.certs[alias] != null && this.keys[alias] == null;
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x000F641C File Offset: 0x000F541C
		public bool IsKeyEntry(string alias)
		{
			if (alias == null)
			{
				throw new ArgumentNullException("alias");
			}
			return this.keys[alias] != null;
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x000F644C File Offset: 0x000F544C
		private IDictionary GetAliasesTable()
		{
			IDictionary dictionary = Platform.CreateHashtable();
			foreach (object obj in this.certs.Keys)
			{
				string text = (string)obj;
				dictionary[text] = "cert";
			}
			foreach (object obj2 in this.keys.Keys)
			{
				string text2 = (string)obj2;
				if (dictionary[text2] == null)
				{
					dictionary[text2] = "key";
				}
			}
			return dictionary;
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06002E9C RID: 11932 RVA: 0x000F6530 File Offset: 0x000F5530
		public IEnumerable Aliases
		{
			get
			{
				return new EnumerableProxy(this.GetAliasesTable().Keys);
			}
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x000F6550 File Offset: 0x000F5550
		public bool ContainsAlias(string alias)
		{
			return this.certs[alias] != null || this.keys[alias] != null;
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x000F6580 File Offset: 0x000F5580
		public X509CertificateEntry GetCertificate(string alias)
		{
			if (alias == null)
			{
				throw new ArgumentNullException("alias");
			}
			X509CertificateEntry x509CertificateEntry = (X509CertificateEntry)this.certs[alias];
			if (x509CertificateEntry == null)
			{
				string text = (string)this.localIds[alias];
				if (text != null)
				{
					x509CertificateEntry = (X509CertificateEntry)this.keyCerts[text];
				}
				else
				{
					x509CertificateEntry = (X509CertificateEntry)this.keyCerts[alias];
				}
			}
			return x509CertificateEntry;
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x000F65EC File Offset: 0x000F55EC
		public string GetCertificateAlias(X509Certificate cert)
		{
			if (cert == null)
			{
				throw new ArgumentNullException("cert");
			}
			foreach (object obj in this.certs)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				X509CertificateEntry x509CertificateEntry = (X509CertificateEntry)dictionaryEntry.Value;
				if (x509CertificateEntry.Certificate.Equals(cert))
				{
					return (string)dictionaryEntry.Key;
				}
			}
			foreach (object obj2 in this.keyCerts)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				X509CertificateEntry x509CertificateEntry2 = (X509CertificateEntry)dictionaryEntry2.Value;
				if (x509CertificateEntry2.Certificate.Equals(cert))
				{
					return (string)dictionaryEntry2.Key;
				}
			}
			return null;
		}

		// Token: 0x06002EA0 RID: 11936 RVA: 0x000F671C File Offset: 0x000F571C
		public X509CertificateEntry[] GetCertificateChain(string alias)
		{
			if (alias == null)
			{
				throw new ArgumentNullException("alias");
			}
			if (!this.IsKeyEntry(alias))
			{
				return null;
			}
			X509CertificateEntry x509CertificateEntry = this.GetCertificate(alias);
			if (x509CertificateEntry != null)
			{
				IList list = Platform.CreateArrayList();
				while (x509CertificateEntry != null)
				{
					X509Certificate certificate = x509CertificateEntry.Certificate;
					X509CertificateEntry x509CertificateEntry2 = null;
					Asn1OctetString extensionValue = certificate.GetExtensionValue(X509Extensions.AuthorityKeyIdentifier);
					if (extensionValue != null)
					{
						AuthorityKeyIdentifier instance = AuthorityKeyIdentifier.GetInstance(Asn1Object.FromByteArray(extensionValue.GetOctets()));
						if (instance.GetKeyIdentifier() != null)
						{
							x509CertificateEntry2 = (X509CertificateEntry)this.chainCerts[new Pkcs12Store.CertId(instance.GetKeyIdentifier())];
						}
					}
					if (x509CertificateEntry2 == null)
					{
						X509Name issuerDN = certificate.IssuerDN;
						X509Name subjectDN = certificate.SubjectDN;
						if (!issuerDN.Equivalent(subjectDN))
						{
							foreach (object obj in this.chainCerts.Keys)
							{
								Pkcs12Store.CertId certId = (Pkcs12Store.CertId)obj;
								X509CertificateEntry x509CertificateEntry3 = (X509CertificateEntry)this.chainCerts[certId];
								X509Certificate certificate2 = x509CertificateEntry3.Certificate;
								X509Name subjectDN2 = certificate2.SubjectDN;
								if (subjectDN2.Equivalent(issuerDN))
								{
									try
									{
										certificate.Verify(certificate2.GetPublicKey());
										x509CertificateEntry2 = x509CertificateEntry3;
										break;
									}
									catch (InvalidKeyException)
									{
									}
								}
							}
						}
					}
					list.Add(x509CertificateEntry);
					if (x509CertificateEntry2 != x509CertificateEntry)
					{
						x509CertificateEntry = x509CertificateEntry2;
					}
					else
					{
						x509CertificateEntry = null;
					}
				}
				X509CertificateEntry[] array = new X509CertificateEntry[list.Count];
				for (int i = 0; i < list.Count; i++)
				{
					array[i] = (X509CertificateEntry)list[i];
				}
				return array;
			}
			return null;
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x000F68E0 File Offset: 0x000F58E0
		public void SetCertificateEntry(string alias, X509CertificateEntry certEntry)
		{
			if (alias == null)
			{
				throw new ArgumentNullException("alias");
			}
			if (certEntry == null)
			{
				throw new ArgumentNullException("certEntry");
			}
			if (this.keys[alias] != null)
			{
				throw new ArgumentException("There is a key entry with the name " + alias + ".");
			}
			this.certs[alias] = certEntry;
			this.chainCerts[new Pkcs12Store.CertId(certEntry.Certificate.GetPublicKey())] = certEntry;
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x000F6958 File Offset: 0x000F5958
		public void SetKeyEntry(string alias, AsymmetricKeyEntry keyEntry, X509CertificateEntry[] chain)
		{
			if (alias == null)
			{
				throw new ArgumentNullException("alias");
			}
			if (keyEntry == null)
			{
				throw new ArgumentNullException("keyEntry");
			}
			if (keyEntry.Key.IsPrivate && chain == null)
			{
				throw new ArgumentException("No certificate chain for private key");
			}
			if (this.keys[alias] != null)
			{
				this.DeleteEntry(alias);
			}
			this.keys[alias] = keyEntry;
			this.certs[alias] = chain[0];
			for (int num = 0; num != chain.Length; num++)
			{
				this.chainCerts[new Pkcs12Store.CertId(chain[num].Certificate.GetPublicKey())] = chain[num];
			}
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x000F69FC File Offset: 0x000F59FC
		public void DeleteEntry(string alias)
		{
			if (alias == null)
			{
				throw new ArgumentNullException("alias");
			}
			AsymmetricKeyEntry asymmetricKeyEntry = (AsymmetricKeyEntry)this.keys[alias];
			if (asymmetricKeyEntry != null)
			{
				this.keys.Remove(alias);
			}
			X509CertificateEntry x509CertificateEntry = (X509CertificateEntry)this.certs[alias];
			if (x509CertificateEntry != null)
			{
				this.certs.Remove(alias);
				this.chainCerts.Remove(new Pkcs12Store.CertId(x509CertificateEntry.Certificate.GetPublicKey()));
			}
			if (asymmetricKeyEntry != null)
			{
				string text = (string)this.localIds[alias];
				if (text != null)
				{
					this.localIds.Remove(alias);
					x509CertificateEntry = (X509CertificateEntry)this.keyCerts[text];
				}
				if (x509CertificateEntry != null)
				{
					this.keyCerts.Remove(text);
					this.chainCerts.Remove(new Pkcs12Store.CertId(x509CertificateEntry.Certificate.GetPublicKey()));
				}
			}
			if (x509CertificateEntry == null && asymmetricKeyEntry == null)
			{
				throw new ArgumentException("no such entry as " + alias);
			}
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x000F6AF0 File Offset: 0x000F5AF0
		public bool IsEntryOfType(string alias, Type entryType)
		{
			if (entryType == typeof(X509CertificateEntry))
			{
				return this.IsCertificateEntry(alias);
			}
			return entryType == typeof(AsymmetricKeyEntry) && this.IsKeyEntry(alias) && this.GetCertificate(alias) != null;
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x000F6B3C File Offset: 0x000F5B3C
		[Obsolete("Use 'Count' property instead")]
		public int Size()
		{
			return this.Count;
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x000F6B50 File Offset: 0x000F5B50
		public int Count
		{
			get
			{
				return this.GetAliasesTable().Count;
			}
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x000F6B68 File Offset: 0x000F5B68
		public void Save(Stream stream, char[] password, SecureRandom random)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (random == null)
			{
				throw new ArgumentNullException("random");
			}
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in this.keys.Keys)
			{
				string text = (string)obj;
				byte[] array = new byte[20];
				random.NextBytes(array);
				AsymmetricKeyEntry asymmetricKeyEntry = (AsymmetricKeyEntry)this.keys[text];
				DerObjectIdentifier derObjectIdentifier;
				Asn1Encodable asn1Encodable;
				if (password == null)
				{
					derObjectIdentifier = PkcsObjectIdentifiers.KeyBag;
					asn1Encodable = PrivateKeyInfoFactory.CreatePrivateKeyInfo(asymmetricKeyEntry.Key);
				}
				else
				{
					derObjectIdentifier = PkcsObjectIdentifiers.Pkcs8ShroudedKeyBag;
					asn1Encodable = EncryptedPrivateKeyInfoFactory.CreateEncryptedPrivateKeyInfo(this.keyAlgorithm, password, array, 1024, asymmetricKeyEntry.Key);
				}
				Asn1EncodableVector asn1EncodableVector2 = new Asn1EncodableVector(new Asn1Encodable[0]);
				foreach (object obj2 in asymmetricKeyEntry.BagAttributeKeys)
				{
					string text2 = (string)obj2;
					Asn1Encodable asn1Encodable2 = asymmetricKeyEntry[text2];
					if (!text2.Equals(PkcsObjectIdentifiers.Pkcs9AtFriendlyName.Id))
					{
						asn1EncodableVector2.Add(new Asn1Encodable[]
						{
							new DerSequence(new Asn1Encodable[]
							{
								new DerObjectIdentifier(text2),
								new DerSet(asn1Encodable2)
							})
						});
					}
				}
				asn1EncodableVector2.Add(new Asn1Encodable[]
				{
					new DerSequence(new Asn1Encodable[]
					{
						PkcsObjectIdentifiers.Pkcs9AtFriendlyName,
						new DerSet(new DerBmpString(text))
					})
				});
				if (asymmetricKeyEntry[PkcsObjectIdentifiers.Pkcs9AtLocalKeyID] == null)
				{
					X509CertificateEntry certificate = this.GetCertificate(text);
					AsymmetricKeyParameter publicKey = certificate.Certificate.GetPublicKey();
					SubjectKeyIdentifier subjectKeyIdentifier = Pkcs12Store.CreateSubjectKeyID(publicKey);
					asn1EncodableVector2.Add(new Asn1Encodable[]
					{
						new DerSequence(new Asn1Encodable[]
						{
							PkcsObjectIdentifiers.Pkcs9AtLocalKeyID,
							new DerSet(subjectKeyIdentifier)
						})
					});
				}
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new SafeBag(derObjectIdentifier, asn1Encodable.ToAsn1Object(), new DerSet(asn1EncodableVector2))
				});
			}
			byte[] derEncoded = new DerSequence(asn1EncodableVector).GetDerEncoded();
			ContentInfo contentInfo = new ContentInfo(PkcsObjectIdentifiers.Data, new BerOctetString(derEncoded));
			byte[] array2 = new byte[20];
			random.NextBytes(array2);
			Asn1EncodableVector asn1EncodableVector3 = new Asn1EncodableVector(new Asn1Encodable[0]);
			Pkcs12PbeParams pkcs12PbeParams = new Pkcs12PbeParams(array2, 1024);
			AlgorithmIdentifier algorithmIdentifier = new AlgorithmIdentifier(this.certAlgorithm, pkcs12PbeParams.ToAsn1Object());
			ISet set = new HashSet();
			foreach (object obj3 in this.keys.Keys)
			{
				string text3 = (string)obj3;
				X509CertificateEntry certificate2 = this.GetCertificate(text3);
				CertBag certBag = new CertBag(PkcsObjectIdentifiers.X509Certificate, new DerOctetString(certificate2.Certificate.GetEncoded()));
				Asn1EncodableVector asn1EncodableVector4 = new Asn1EncodableVector(new Asn1Encodable[0]);
				foreach (object obj4 in certificate2.BagAttributeKeys)
				{
					string text4 = (string)obj4;
					Asn1Encodable asn1Encodable3 = certificate2[text4];
					if (!text4.Equals(PkcsObjectIdentifiers.Pkcs9AtFriendlyName.Id))
					{
						asn1EncodableVector4.Add(new Asn1Encodable[]
						{
							new DerSequence(new Asn1Encodable[]
							{
								new DerObjectIdentifier(text4),
								new DerSet(asn1Encodable3)
							})
						});
					}
				}
				asn1EncodableVector4.Add(new Asn1Encodable[]
				{
					new DerSequence(new Asn1Encodable[]
					{
						PkcsObjectIdentifiers.Pkcs9AtFriendlyName,
						new DerSet(new DerBmpString(text3))
					})
				});
				if (certificate2[PkcsObjectIdentifiers.Pkcs9AtLocalKeyID] == null)
				{
					AsymmetricKeyParameter publicKey2 = certificate2.Certificate.GetPublicKey();
					SubjectKeyIdentifier subjectKeyIdentifier2 = Pkcs12Store.CreateSubjectKeyID(publicKey2);
					asn1EncodableVector4.Add(new Asn1Encodable[]
					{
						new DerSequence(new Asn1Encodable[]
						{
							PkcsObjectIdentifiers.Pkcs9AtLocalKeyID,
							new DerSet(subjectKeyIdentifier2)
						})
					});
				}
				asn1EncodableVector3.Add(new Asn1Encodable[]
				{
					new SafeBag(PkcsObjectIdentifiers.CertBag, certBag.ToAsn1Object(), new DerSet(asn1EncodableVector4))
				});
				set.Add(certificate2.Certificate);
			}
			foreach (object obj5 in this.certs.Keys)
			{
				string text5 = (string)obj5;
				X509CertificateEntry x509CertificateEntry = (X509CertificateEntry)this.certs[text5];
				if (this.keys[text5] == null)
				{
					CertBag certBag2 = new CertBag(PkcsObjectIdentifiers.X509Certificate, new DerOctetString(x509CertificateEntry.Certificate.GetEncoded()));
					Asn1EncodableVector asn1EncodableVector5 = new Asn1EncodableVector(new Asn1Encodable[0]);
					foreach (object obj6 in x509CertificateEntry.BagAttributeKeys)
					{
						string text6 = (string)obj6;
						if (!text6.Equals(PkcsObjectIdentifiers.Pkcs9AtLocalKeyID.Id))
						{
							Asn1Encodable asn1Encodable4 = x509CertificateEntry[text6];
							if (!text6.Equals(PkcsObjectIdentifiers.Pkcs9AtFriendlyName.Id))
							{
								asn1EncodableVector5.Add(new Asn1Encodable[]
								{
									new DerSequence(new Asn1Encodable[]
									{
										new DerObjectIdentifier(text6),
										new DerSet(asn1Encodable4)
									})
								});
							}
						}
					}
					asn1EncodableVector5.Add(new Asn1Encodable[]
					{
						new DerSequence(new Asn1Encodable[]
						{
							PkcsObjectIdentifiers.Pkcs9AtFriendlyName,
							new DerSet(new DerBmpString(text5))
						})
					});
					asn1EncodableVector3.Add(new Asn1Encodable[]
					{
						new SafeBag(PkcsObjectIdentifiers.CertBag, certBag2.ToAsn1Object(), new DerSet(asn1EncodableVector5))
					});
					set.Add(x509CertificateEntry.Certificate);
				}
			}
			foreach (object obj7 in this.chainCerts.Keys)
			{
				Pkcs12Store.CertId certId = (Pkcs12Store.CertId)obj7;
				X509CertificateEntry x509CertificateEntry2 = (X509CertificateEntry)this.chainCerts[certId];
				if (!set.Contains(x509CertificateEntry2.Certificate))
				{
					CertBag certBag3 = new CertBag(PkcsObjectIdentifiers.X509Certificate, new DerOctetString(x509CertificateEntry2.Certificate.GetEncoded()));
					Asn1EncodableVector asn1EncodableVector6 = new Asn1EncodableVector(new Asn1Encodable[0]);
					foreach (object obj8 in x509CertificateEntry2.BagAttributeKeys)
					{
						string text7 = (string)obj8;
						if (!text7.Equals(PkcsObjectIdentifiers.Pkcs9AtLocalKeyID.Id))
						{
							asn1EncodableVector6.Add(new Asn1Encodable[]
							{
								new DerSequence(new Asn1Encodable[]
								{
									new DerObjectIdentifier(text7),
									new DerSet(x509CertificateEntry2[text7])
								})
							});
						}
					}
					asn1EncodableVector3.Add(new Asn1Encodable[]
					{
						new SafeBag(PkcsObjectIdentifiers.CertBag, certBag3.ToAsn1Object(), new DerSet(asn1EncodableVector6))
					});
				}
			}
			byte[] derEncoded2 = new DerSequence(asn1EncodableVector3).GetDerEncoded();
			ContentInfo contentInfo2;
			if (password == null)
			{
				contentInfo2 = new ContentInfo(PkcsObjectIdentifiers.Data, new BerOctetString(derEncoded2));
			}
			else
			{
				byte[] array3 = Pkcs12Store.CryptPbeData(true, algorithmIdentifier, password, false, derEncoded2);
				EncryptedData encryptedData = new EncryptedData(PkcsObjectIdentifiers.Data, algorithmIdentifier, new BerOctetString(array3));
				contentInfo2 = new ContentInfo(PkcsObjectIdentifiers.EncryptedData, encryptedData.ToAsn1Object());
			}
			ContentInfo[] array4 = new ContentInfo[] { contentInfo, contentInfo2 };
			byte[] encoded = new AuthenticatedSafe(array4).GetEncoded(this.useDerEncoding ? "DER" : "BER");
			ContentInfo contentInfo3 = new ContentInfo(PkcsObjectIdentifiers.Data, new BerOctetString(encoded));
			MacData macData = null;
			if (password != null)
			{
				byte[] array5 = new byte[20];
				random.NextBytes(array5);
				byte[] array6 = Pkcs12Store.CalculatePbeMac(OiwObjectIdentifiers.IdSha1, array5, 1024, password, false, encoded);
				AlgorithmIdentifier algorithmIdentifier2 = new AlgorithmIdentifier(OiwObjectIdentifiers.IdSha1, DerNull.Instance);
				DigestInfo digestInfo = new DigestInfo(algorithmIdentifier2, array6);
				macData = new MacData(digestInfo, array5, 1024);
			}
			Pfx pfx = new Pfx(contentInfo3, macData);
			DerOutputStream derOutputStream;
			if (this.useDerEncoding)
			{
				derOutputStream = new DerOutputStream(stream);
			}
			else
			{
				derOutputStream = new BerOutputStream(stream);
			}
			derOutputStream.WriteObject(pfx);
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x000F7504 File Offset: 0x000F6504
		internal static byte[] CalculatePbeMac(DerObjectIdentifier oid, byte[] salt, int itCount, char[] password, bool wrongPkcs12Zero, byte[] data)
		{
			Asn1Encodable asn1Encodable = PbeUtilities.GenerateAlgorithmParameters(oid, salt, itCount);
			ICipherParameters cipherParameters = PbeUtilities.GenerateCipherParameters(oid, password, wrongPkcs12Zero, asn1Encodable);
			IMac mac = (IMac)PbeUtilities.CreateEngine(oid);
			mac.Init(cipherParameters);
			return MacUtilities.DoFinal(mac, data);
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x000F7540 File Offset: 0x000F6540
		private static byte[] CryptPbeData(bool forEncryption, AlgorithmIdentifier algId, char[] password, bool wrongPkcs12Zero, byte[] data)
		{
			IBufferedCipher bufferedCipher = PbeUtilities.CreateEngine(algId.Algorithm) as IBufferedCipher;
			if (bufferedCipher == null)
			{
				throw new Exception("Unknown encryption algorithm: " + algId.Algorithm);
			}
			Pkcs12PbeParams instance = Pkcs12PbeParams.GetInstance(algId.Parameters);
			ICipherParameters cipherParameters = PbeUtilities.GenerateCipherParameters(algId.Algorithm, password, wrongPkcs12Zero, instance);
			bufferedCipher.Init(forEncryption, cipherParameters);
			return bufferedCipher.DoFinal(data);
		}

		// Token: 0x04001709 RID: 5897
		private const int MinIterations = 1024;

		// Token: 0x0400170A RID: 5898
		private const int SaltSize = 20;

		// Token: 0x0400170B RID: 5899
		private readonly Pkcs12Store.IgnoresCaseHashtable keys = new Pkcs12Store.IgnoresCaseHashtable();

		// Token: 0x0400170C RID: 5900
		private readonly IDictionary localIds = Platform.CreateHashtable();

		// Token: 0x0400170D RID: 5901
		private readonly Pkcs12Store.IgnoresCaseHashtable certs = new Pkcs12Store.IgnoresCaseHashtable();

		// Token: 0x0400170E RID: 5902
		private readonly IDictionary chainCerts = Platform.CreateHashtable();

		// Token: 0x0400170F RID: 5903
		private readonly IDictionary keyCerts = Platform.CreateHashtable();

		// Token: 0x04001710 RID: 5904
		private readonly DerObjectIdentifier keyAlgorithm;

		// Token: 0x04001711 RID: 5905
		private readonly DerObjectIdentifier certAlgorithm;

		// Token: 0x04001712 RID: 5906
		private readonly bool useDerEncoding;

		// Token: 0x04001713 RID: 5907
		private AsymmetricKeyEntry unmarkedKeyEntry = null;

		// Token: 0x020005CC RID: 1484
		internal class CertId
		{
			// Token: 0x06002EAA RID: 11946 RVA: 0x000F75A4 File Offset: 0x000F65A4
			internal CertId(AsymmetricKeyParameter pubKey)
			{
				this.id = Pkcs12Store.CreateSubjectKeyID(pubKey).GetKeyIdentifier();
			}

			// Token: 0x06002EAB RID: 11947 RVA: 0x000F75C8 File Offset: 0x000F65C8
			internal CertId(byte[] id)
			{
				this.id = id;
			}

			// Token: 0x170007BB RID: 1979
			// (get) Token: 0x06002EAC RID: 11948 RVA: 0x000F75E4 File Offset: 0x000F65E4
			internal byte[] Id
			{
				get
				{
					return this.id;
				}
			}

			// Token: 0x06002EAD RID: 11949 RVA: 0x000F75F8 File Offset: 0x000F65F8
			public override int GetHashCode()
			{
				return Arrays.GetHashCode(this.id);
			}

			// Token: 0x06002EAE RID: 11950 RVA: 0x000F7610 File Offset: 0x000F6610
			public override bool Equals(object obj)
			{
				if (obj == this)
				{
					return true;
				}
				Pkcs12Store.CertId certId = obj as Pkcs12Store.CertId;
				return certId != null && Arrays.AreEqual(this.id, certId.id);
			}

			// Token: 0x04001714 RID: 5908
			private readonly byte[] id;
		}

		// Token: 0x020005CD RID: 1485
		private class IgnoresCaseHashtable : IEnumerable
		{
			// Token: 0x06002EAF RID: 11951 RVA: 0x000F7640 File Offset: 0x000F6640
			public void Clear()
			{
				this.orig.Clear();
				this.keys.Clear();
			}

			// Token: 0x06002EB0 RID: 11952 RVA: 0x000F7664 File Offset: 0x000F6664
			public IEnumerator GetEnumerator()
			{
				return this.orig.GetEnumerator();
			}

			// Token: 0x170007BC RID: 1980
			// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x000F767C File Offset: 0x000F667C
			public ICollection Keys
			{
				get
				{
					return this.orig.Keys;
				}
			}

			// Token: 0x06002EB2 RID: 11954 RVA: 0x000F7694 File Offset: 0x000F6694
			public object Remove(string alias)
			{
				string text = Platform.ToUpperInvariant(alias);
				string text2 = (string)this.keys[text];
				if (text2 == null)
				{
					return null;
				}
				this.keys.Remove(text);
				object obj = this.orig[text2];
				this.orig.Remove(text2);
				return obj;
			}

			// Token: 0x170007BD RID: 1981
			public object this[string alias]
			{
				get
				{
					string text = Platform.ToUpperInvariant(alias);
					string text2 = (string)this.keys[text];
					if (text2 == null)
					{
						return null;
					}
					return this.orig[text2];
				}
				set
				{
					string text = Platform.ToUpperInvariant(alias);
					string text2 = (string)this.keys[text];
					if (text2 != null)
					{
						this.orig.Remove(text2);
					}
					this.keys[text] = alias;
					this.orig[alias] = value;
				}
			}

			// Token: 0x170007BE RID: 1982
			// (get) Token: 0x06002EB5 RID: 11957 RVA: 0x000F7770 File Offset: 0x000F6770
			public ICollection Values
			{
				get
				{
					return this.orig.Values;
				}
			}

			// Token: 0x04001715 RID: 5909
			private readonly IDictionary orig = Platform.CreateHashtable();

			// Token: 0x04001716 RID: 5910
			private readonly IDictionary keys = Platform.CreateHashtable();
		}
	}
}

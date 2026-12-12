using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Security.Certificates;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000281 RID: 641
	internal class CmsUtilities
	{
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0003EF60 File Offset: 0x0003DF60
		internal static int MaximumMemory
		{
			get
			{
				long num = 2147483647L;
				if (num > 2147483647L)
				{
					return int.MaxValue;
				}
				return (int)num;
			}
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0003EF88 File Offset: 0x0003DF88
		internal static ContentInfo ReadContentInfo(byte[] input)
		{
			return CmsUtilities.ReadContentInfo(new Asn1InputStream(input));
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0003EFA0 File Offset: 0x0003DFA0
		internal static ContentInfo ReadContentInfo(Stream input)
		{
			return CmsUtilities.ReadContentInfo(new Asn1InputStream(input, CmsUtilities.MaximumMemory));
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0003EFC0 File Offset: 0x0003DFC0
		private static ContentInfo ReadContentInfo(Asn1InputStream aIn)
		{
			ContentInfo instance;
			try
			{
				instance = ContentInfo.GetInstance(aIn.ReadObject());
			}
			catch (IOException ex)
			{
				throw new CmsException("IOException reading content.", ex);
			}
			catch (InvalidCastException ex2)
			{
				throw new CmsException("Malformed content.", ex2);
			}
			catch (ArgumentException ex3)
			{
				throw new CmsException("Malformed content.", ex3);
			}
			return instance;
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0003F050 File Offset: 0x0003E050
		public static byte[] StreamToByteArray(Stream inStream)
		{
			return Streams.ReadAll(inStream);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0003F064 File Offset: 0x0003E064
		public static byte[] StreamToByteArray(Stream inStream, int limit)
		{
			return Streams.ReadAllLimited(inStream, limit);
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0003F078 File Offset: 0x0003E078
		public static IList GetCertificatesFromStore(IX509Store certStore)
		{
			IList list2;
			try
			{
				IList list = Platform.CreateArrayList();
				if (certStore != null)
				{
					foreach (object obj in certStore.GetMatches(null))
					{
						X509Certificate x509Certificate = (X509Certificate)obj;
						list.Add(X509CertificateStructure.GetInstance(Asn1Object.FromByteArray(x509Certificate.GetEncoded())));
					}
				}
				list2 = list;
			}
			catch (CertificateEncodingException ex)
			{
				throw new CmsException("error encoding certs", ex);
			}
			catch (Exception ex2)
			{
				throw new CmsException("error processing certs", ex2);
			}
			return list2;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0003F150 File Offset: 0x0003E150
		public static IList GetCrlsFromStore(IX509Store crlStore)
		{
			IList list2;
			try
			{
				IList list = Platform.CreateArrayList();
				if (crlStore != null)
				{
					foreach (object obj in crlStore.GetMatches(null))
					{
						X509Crl x509Crl = (X509Crl)obj;
						list.Add(CertificateList.GetInstance(Asn1Object.FromByteArray(x509Crl.GetEncoded())));
					}
				}
				list2 = list;
			}
			catch (CrlException ex)
			{
				throw new CmsException("error encoding crls", ex);
			}
			catch (Exception ex2)
			{
				throw new CmsException("error processing crls", ex2);
			}
			return list2;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0003F228 File Offset: 0x0003E228
		public static Asn1Set CreateBerSetFromList(IList berObjects)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in berObjects)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				asn1EncodableVector.Add(new Asn1Encodable[] { asn1Encodable });
			}
			return new BerSet(asn1EncodableVector);
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0003F2A8 File Offset: 0x0003E2A8
		public static Asn1Set CreateDerSetFromList(IList derObjects)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in derObjects)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				asn1EncodableVector.Add(new Asn1Encodable[] { asn1Encodable });
			}
			return new DerSet(asn1EncodableVector);
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0003F328 File Offset: 0x0003E328
		internal static Stream CreateBerOctetOutputStream(Stream s, int tagNo, bool isExplicit, int bufferSize)
		{
			BerOctetStringGenerator berOctetStringGenerator = new BerOctetStringGenerator(s, tagNo, isExplicit);
			return berOctetStringGenerator.GetOctetOutputStream(bufferSize);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0003F348 File Offset: 0x0003E348
		internal static TbsCertificateStructure GetTbsCertificateStructure(X509Certificate cert)
		{
			return TbsCertificateStructure.GetInstance(Asn1Object.FromByteArray(cert.GetTbsCertificate()));
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0003F368 File Offset: 0x0003E368
		internal static IssuerAndSerialNumber GetIssuerAndSerialNumber(X509Certificate cert)
		{
			TbsCertificateStructure tbsCertificateStructure = CmsUtilities.GetTbsCertificateStructure(cert);
			return new IssuerAndSerialNumber(tbsCertificateStructure.Issuer, tbsCertificateStructure.SerialNumber.Value);
		}
	}
}

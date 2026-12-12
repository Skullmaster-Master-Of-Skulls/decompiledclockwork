using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Cms
{
	/// * General class for generating a compressed CMS message.
	/// * <p>
	/// * A simple example of usage.</p>
	/// * <p>
	/// * <pre>
	/// *      CMSCompressedDataGenerator fact = new CMSCompressedDataGenerator();
	/// *      CMSCompressedData data = fact.Generate(content, algorithm);
	/// * </pre>
	///             	* </p>
	// Token: 0x02000359 RID: 857
	public class CmsCompressedDataGenerator
	{
		/// Generate an object that contains an CMS Compressed Data
		// Token: 0x06001ED1 RID: 7889 RVA: 0x000B9BC8 File Offset: 0x000B8BC8
		public CmsCompressedData Generate(CmsProcessable content, string compressionOid)
		{
			AlgorithmIdentifier algorithmIdentifier;
			Asn1OctetString asn1OctetString;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				ZDeflaterOutputStream zdeflaterOutputStream = new ZDeflaterOutputStream(memoryStream);
				content.Write(zdeflaterOutputStream);
				zdeflaterOutputStream.Close();
				algorithmIdentifier = new AlgorithmIdentifier(new DerObjectIdentifier(compressionOid));
				asn1OctetString = new BerOctetString(memoryStream.ToArray());
			}
			catch (IOException ex)
			{
				throw new CmsException("exception encoding data.", ex);
			}
			ContentInfo contentInfo = new ContentInfo(CmsObjectIdentifiers.Data, asn1OctetString);
			ContentInfo contentInfo2 = new ContentInfo(CmsObjectIdentifiers.CompressedData, new CompressedData(algorithmIdentifier, contentInfo));
			return new CmsCompressedData(contentInfo2);
		}

		// Token: 0x04001550 RID: 5456
		public const string ZLib = "1.2.840.113549.1.9.16.3.8";
	}
}

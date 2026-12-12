using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200025F RID: 607
	public class CmsCompressedDataGenerator
	{
		// Token: 0x06000EAE RID: 3758 RVA: 0x00039D54 File Offset: 0x00038D54
		public CmsCompressedData Generate(CmsProcessable content, string compressionOid)
		{
			AlgorithmIdentifier algorithmIdentifier;
			Asn1OctetString asn1OctetString;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				ZOutputStream zoutputStream = new ZOutputStream(memoryStream, -1);
				content.Write(zoutputStream);
				Platform.Dispose(zoutputStream);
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

		// Token: 0x0400093A RID: 2362
		public const string ZLib = "1.2.840.113549.1.9.16.3.8";
	}
}

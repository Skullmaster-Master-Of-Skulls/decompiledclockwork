using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000260 RID: 608
	public class CmsCompressedDataParser : CmsContentInfoParser
	{
		// Token: 0x06000EAF RID: 3759 RVA: 0x00039DEC File Offset: 0x00038DEC
		public CmsCompressedDataParser(byte[] compressedData)
			: this(new MemoryStream(compressedData, false))
		{
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00039E08 File Offset: 0x00038E08
		public CmsCompressedDataParser(Stream compressedData)
			: base(compressedData)
		{
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00039E1C File Offset: 0x00038E1C
		public CmsTypedStream GetContent()
		{
			CmsTypedStream cmsTypedStream;
			try
			{
				CompressedDataParser compressedDataParser = new CompressedDataParser((Asn1SequenceParser)this.contentInfo.GetContent(16));
				ContentInfoParser encapContentInfo = compressedDataParser.GetEncapContentInfo();
				Asn1OctetStringParser asn1OctetStringParser = (Asn1OctetStringParser)encapContentInfo.GetContent(4);
				cmsTypedStream = new CmsTypedStream(encapContentInfo.ContentType.ToString(), new ZInputStream(asn1OctetStringParser.GetOctetStream()));
			}
			catch (IOException ex)
			{
				throw new CmsException("IOException reading compressed content.", ex);
			}
			return cmsTypedStream;
		}
	}
}

using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200025E RID: 606
	public class CmsCompressedData
	{
		// Token: 0x06000EA6 RID: 3750 RVA: 0x00039BB0 File Offset: 0x00038BB0
		public CmsCompressedData(byte[] compressedData)
			: this(CmsUtilities.ReadContentInfo(compressedData))
		{
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00039BCC File Offset: 0x00038BCC
		public CmsCompressedData(Stream compressedDataStream)
			: this(CmsUtilities.ReadContentInfo(compressedDataStream))
		{
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00039BE8 File Offset: 0x00038BE8
		public CmsCompressedData(ContentInfo contentInfo)
		{
			this.contentInfo = contentInfo;
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00039C04 File Offset: 0x00038C04
		public byte[] GetContent()
		{
			CompressedData instance = CompressedData.GetInstance(this.contentInfo.Content);
			ContentInfo encapContentInfo = instance.EncapContentInfo;
			Asn1OctetString asn1OctetString = (Asn1OctetString)encapContentInfo.Content;
			ZInputStream zinputStream = new ZInputStream(asn1OctetString.GetOctetStream());
			byte[] array;
			try
			{
				array = CmsUtilities.StreamToByteArray(zinputStream);
			}
			catch (IOException ex)
			{
				throw new CmsException("exception reading compressed stream.", ex);
			}
			finally
			{
				Platform.Dispose(zinputStream);
			}
			return array;
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00039C98 File Offset: 0x00038C98
		public byte[] GetContent(int limit)
		{
			CompressedData instance = CompressedData.GetInstance(this.contentInfo.Content);
			ContentInfo encapContentInfo = instance.EncapContentInfo;
			Asn1OctetString asn1OctetString = (Asn1OctetString)encapContentInfo.Content;
			ZInputStream zinputStream = new ZInputStream(new MemoryStream(asn1OctetString.GetOctets(), false));
			byte[] array;
			try
			{
				array = CmsUtilities.StreamToByteArray(zinputStream, limit);
			}
			catch (IOException ex)
			{
				throw new CmsException("exception reading compressed stream.", ex);
			}
			return array;
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x00039D14 File Offset: 0x00038D14
		public ContentInfo ContentInfo
		{
			get
			{
				return this.contentInfo;
			}
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00039D28 File Offset: 0x00038D28
		public byte[] GetEncoded()
		{
			return this.contentInfo.GetEncoded();
		}

		// Token: 0x04000939 RID: 2361
		internal ContentInfo contentInfo;
	}
}

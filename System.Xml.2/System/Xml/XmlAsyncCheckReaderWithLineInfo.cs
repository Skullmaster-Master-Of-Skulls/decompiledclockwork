using System;

namespace System.Xml
{
	// Token: 0x020000C6 RID: 198
	internal class XmlAsyncCheckReaderWithLineInfo : XmlAsyncCheckReader, IXmlLineInfo
	{
		// Token: 0x06000751 RID: 1873 RVA: 0x00018876 File Offset: 0x00016A76
		public XmlAsyncCheckReaderWithLineInfo(XmlReader reader)
			: base(reader)
		{
			this.readerAsIXmlLineInfo = (IXmlLineInfo)reader;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0001888B File Offset: 0x00016A8B
		public virtual bool HasLineInfo()
		{
			return this.readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00018898 File Offset: 0x00016A98
		public virtual int LineNumber
		{
			get
			{
				return this.readerAsIXmlLineInfo.LineNumber;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x000188A5 File Offset: 0x00016AA5
		public virtual int LinePosition
		{
			get
			{
				return this.readerAsIXmlLineInfo.LinePosition;
			}
		}

		// Token: 0x040002DD RID: 733
		private readonly IXmlLineInfo readerAsIXmlLineInfo;
	}
}

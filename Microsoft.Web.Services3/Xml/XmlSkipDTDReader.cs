using System;
using System.IO;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x0200028F RID: 655
	internal class XmlSkipDTDReader : XmlTextReader
	{
		// Token: 0x0600130E RID: 4878 RVA: 0x00053FF5 File Offset: 0x00052FF5
		internal XmlSkipDTDReader(Stream stream)
			: base(stream)
		{
			base.XmlResolver = null;
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00054008 File Offset: 0x00053008
		public override bool Read()
		{
			bool flag;
			while ((flag = base.Read()) && base.NodeType == XmlNodeType.DocumentType)
			{
			}
			return flag;
		}
	}
}

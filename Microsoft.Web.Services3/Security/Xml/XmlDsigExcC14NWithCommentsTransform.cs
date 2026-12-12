using System;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000283 RID: 643
	public class XmlDsigExcC14NWithCommentsTransform : XmlDsigExcC14NTransform
	{
		// Token: 0x060012AD RID: 4781 RVA: 0x0005287D File Offset: 0x0005187D
		public XmlDsigExcC14NWithCommentsTransform()
			: base(true)
		{
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00052886 File Offset: 0x00051886
		public XmlDsigExcC14NWithCommentsTransform(string inclusiveNamespacesPrefixList)
			: base(true, inclusiveNamespacesPrefixList)
		{
		}
	}
}

using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x020000C7 RID: 199
	internal class XmlAsyncCheckReaderWithLineInfoNS : XmlAsyncCheckReaderWithLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000755 RID: 1877 RVA: 0x000188B2 File Offset: 0x00016AB2
		public XmlAsyncCheckReaderWithLineInfoNS(XmlReader reader)
			: base(reader)
		{
			this.readerAsIXmlNamespaceResolver = (IXmlNamespaceResolver)reader;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x000188C7 File Offset: 0x00016AC7
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.readerAsIXmlNamespaceResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x000188D5 File Offset: 0x00016AD5
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.readerAsIXmlNamespaceResolver.LookupNamespace(prefix);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x000188E3 File Offset: 0x00016AE3
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.readerAsIXmlNamespaceResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x040002DE RID: 734
		private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver;
	}
}

using System;
using System.Collections;
using System.IO;

namespace System.Runtime.Remoting.MetadataServices
{
	// Token: 0x02000072 RID: 114
	internal class SUDSParser
	{
		// Token: 0x0600038A RID: 906 RVA: 0x00010CF3 File Offset: 0x0000FCF3
		internal SUDSParser(TextReader input, string outputDir, ArrayList outCodeStreamList, string locationURL, bool bWrappedProxy, string proxyNamespace)
		{
			this.wsdlParser = new WsdlParser(input, outputDir, outCodeStreamList, locationURL, bWrappedProxy, proxyNamespace);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00010D0F File Offset: 0x0000FD0F
		internal void Parse()
		{
			this.wsdlParser.Parse();
		}

		// Token: 0x04000287 RID: 647
		private WsdlParser wsdlParser;
	}
}

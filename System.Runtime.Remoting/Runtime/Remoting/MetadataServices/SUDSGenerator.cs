using System;
using System.IO;

namespace System.Runtime.Remoting.MetadataServices
{
	// Token: 0x02000074 RID: 116
	internal class SUDSGenerator
	{
		// Token: 0x0600038E RID: 910 RVA: 0x00010D2F File Offset: 0x0000FD2F
		internal SUDSGenerator(Type[] types, SdlType sdlType, TextWriter output)
		{
			this.wsdlGenerator = new WsdlGenerator(types, sdlType, output);
			this.sdlType = sdlType;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00010D4C File Offset: 0x0000FD4C
		internal SUDSGenerator(ServiceType[] serviceTypes, SdlType sdlType, TextWriter output)
		{
			this.wsdlGenerator = new WsdlGenerator(serviceTypes, sdlType, output);
			this.sdlType = sdlType;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00010D69 File Offset: 0x0000FD69
		internal void Generate()
		{
			this.wsdlGenerator.Generate();
		}

		// Token: 0x04000288 RID: 648
		private WsdlGenerator wsdlGenerator;

		// Token: 0x04000289 RID: 649
		private SdlType sdlType;
	}
}

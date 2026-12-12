using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000060 RID: 96
	internal class WseProtocolExtension : SoapExtension
	{
		// Token: 0x06000393 RID: 915 RVA: 0x0000E653 File Offset: 0x0000D653
		public WseProtocolExtension(WseProtocol protocol)
		{
			this._protocol = protocol;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000E664 File Offset: 0x0000D664
		public override void ProcessMessage(SoapMessage soapMessage)
		{
			SoapServerMessage soapServerMessage = (SoapServerMessage)soapMessage;
			if (soapServerMessage.Stage == SoapMessageStage.BeforeDeserialize)
			{
				this._protocol.ProcessBeforeDeserializeStage(soapServerMessage);
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000E68D File Offset: 0x0000D68D
		public override object GetInitializer(Type serviceType)
		{
			return null;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000E690 File Offset: 0x0000D690
		public override object GetInitializer(LogicalMethodInfo methodInfo, SoapExtensionAttribute attribute)
		{
			return null;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000E693 File Offset: 0x0000D693
		public override void Initialize(object initializer)
		{
		}

		// Token: 0x040003FB RID: 1019
		private WseProtocol _protocol;
	}
}

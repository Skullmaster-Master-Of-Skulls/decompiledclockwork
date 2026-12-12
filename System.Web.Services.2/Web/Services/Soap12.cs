using System;

namespace System.Web.Services
{
	// Token: 0x02000006 RID: 6
	internal sealed class Soap12
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000020FD File Offset: 0x000002FD
		private Soap12()
		{
		}

		// Token: 0x04000036 RID: 54
		internal const string Namespace = "http://www.w3.org/2003/05/soap-envelope";

		// Token: 0x04000037 RID: 55
		internal const string Encoding = "http://www.w3.org/2003/05/soap-encoding";

		// Token: 0x04000038 RID: 56
		internal const string RpcNamespace = "http://www.w3.org/2003/05/soap-rpc";

		// Token: 0x04000039 RID: 57
		internal const string Prefix = "soap12";

		// Token: 0x0200013D RID: 317
		internal class Attribute
		{
			// Token: 0x06000A4E RID: 2638 RVA: 0x000020FD File Offset: 0x000002FD
			private Attribute()
			{
			}

			// Token: 0x04000638 RID: 1592
			internal const string UpgradeEnvelopeQname = "qname";

			// Token: 0x04000639 RID: 1593
			internal const string Role = "role";

			// Token: 0x0400063A RID: 1594
			internal const string Relay = "relay";
		}

		// Token: 0x0200013E RID: 318
		internal sealed class Element
		{
			// Token: 0x06000A4F RID: 2639 RVA: 0x000020FD File Offset: 0x000002FD
			private Element()
			{
			}

			// Token: 0x0400063B RID: 1595
			internal const string Upgrade = "Upgrade";

			// Token: 0x0400063C RID: 1596
			internal const string UpgradeEnvelope = "SupportedEnvelope";

			// Token: 0x0400063D RID: 1597
			internal const string FaultRole = "Role";

			// Token: 0x0400063E RID: 1598
			internal const string FaultReason = "Reason";

			// Token: 0x0400063F RID: 1599
			internal const string FaultReasonText = "Text";

			// Token: 0x04000640 RID: 1600
			internal const string FaultCode = "Code";

			// Token: 0x04000641 RID: 1601
			internal const string FaultNode = "Node";

			// Token: 0x04000642 RID: 1602
			internal const string FaultCodeValue = "Value";

			// Token: 0x04000643 RID: 1603
			internal const string FaultSubcode = "Subcode";

			// Token: 0x04000644 RID: 1604
			internal const string FaultDetail = "Detail";
		}

		// Token: 0x0200013F RID: 319
		internal sealed class Code
		{
			// Token: 0x06000A50 RID: 2640 RVA: 0x000020FD File Offset: 0x000002FD
			private Code()
			{
			}

			// Token: 0x04000645 RID: 1605
			internal const string VersionMismatch = "VersionMismatch";

			// Token: 0x04000646 RID: 1606
			internal const string MustUnderstand = "MustUnderstand";

			// Token: 0x04000647 RID: 1607
			internal const string DataEncodingUnknown = "DataEncodingUnknown";

			// Token: 0x04000648 RID: 1608
			internal const string Sender = "Sender";

			// Token: 0x04000649 RID: 1609
			internal const string Receiver = "Receiver";

			// Token: 0x0400064A RID: 1610
			internal const string RpcProcedureNotPresentSubcode = "ProcedureNotPresent";

			// Token: 0x0400064B RID: 1611
			internal const string RpcBadArgumentsSubcode = "BadArguments";

			// Token: 0x0400064C RID: 1612
			internal const string EncodingMissingIDFaultSubcode = "MissingID";

			// Token: 0x0400064D RID: 1613
			internal const string EncodingUntypedValueFaultSubcode = "UntypedValue";
		}
	}
}

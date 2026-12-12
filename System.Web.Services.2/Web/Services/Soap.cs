using System;

namespace System.Web.Services
{
	// Token: 0x02000005 RID: 5
	internal class Soap
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000020FD File Offset: 0x000002FD
		private Soap()
		{
		}

		// Token: 0x0400002B RID: 43
		internal const string XmlNamespace = "http://www.w3.org/XML/1998/namespace";

		// Token: 0x0400002C RID: 44
		internal const string Encoding = "http://schemas.xmlsoap.org/soap/encoding/";

		// Token: 0x0400002D RID: 45
		internal const string Namespace = "http://schemas.xmlsoap.org/soap/envelope/";

		// Token: 0x0400002E RID: 46
		internal const string ConformanceClaim = "http://ws-i.org/schemas/conformanceClaim/";

		// Token: 0x0400002F RID: 47
		internal const string BasicProfile1_1 = "http://ws-i.org/profiles/basic/1.1";

		// Token: 0x04000030 RID: 48
		internal const string Action = "SOAPAction";

		// Token: 0x04000031 RID: 49
		internal const string ArrayType = "Array";

		// Token: 0x04000032 RID: 50
		internal const string Prefix = "soap";

		// Token: 0x04000033 RID: 51
		internal const string ClaimPrefix = "wsi";

		// Token: 0x04000034 RID: 52
		internal const string DimeContentType = "application/dime";

		// Token: 0x04000035 RID: 53
		internal const string SoapContentType = "text/xml";

		// Token: 0x0200013A RID: 314
		internal class Attribute
		{
			// Token: 0x06000A4B RID: 2635 RVA: 0x000020FD File Offset: 0x000002FD
			private Attribute()
			{
			}

			// Token: 0x04000624 RID: 1572
			internal const string MustUnderstand = "mustUnderstand";

			// Token: 0x04000625 RID: 1573
			internal const string Actor = "actor";

			// Token: 0x04000626 RID: 1574
			internal const string EncodingStyle = "encodingStyle";

			// Token: 0x04000627 RID: 1575
			internal const string Lang = "lang";

			// Token: 0x04000628 RID: 1576
			internal const string ConformsTo = "conformsTo";
		}

		// Token: 0x0200013B RID: 315
		internal class Element
		{
			// Token: 0x06000A4C RID: 2636 RVA: 0x000020FD File Offset: 0x000002FD
			private Element()
			{
			}

			// Token: 0x04000629 RID: 1577
			internal const string Envelope = "Envelope";

			// Token: 0x0400062A RID: 1578
			internal const string Header = "Header";

			// Token: 0x0400062B RID: 1579
			internal const string Body = "Body";

			// Token: 0x0400062C RID: 1580
			internal const string Fault = "Fault";

			// Token: 0x0400062D RID: 1581
			internal const string FaultActor = "faultactor";

			// Token: 0x0400062E RID: 1582
			internal const string FaultCode = "faultcode";

			// Token: 0x0400062F RID: 1583
			internal const string FaultDetail = "detail";

			// Token: 0x04000630 RID: 1584
			internal const string FaultString = "faultstring";

			// Token: 0x04000631 RID: 1585
			internal const string StackTrace = "StackTrace";

			// Token: 0x04000632 RID: 1586
			internal const string Message = "Message";

			// Token: 0x04000633 RID: 1587
			internal const string Claim = "Claim";
		}

		// Token: 0x0200013C RID: 316
		internal class Code
		{
			// Token: 0x06000A4D RID: 2637 RVA: 0x000020FD File Offset: 0x000002FD
			private Code()
			{
			}

			// Token: 0x04000634 RID: 1588
			internal const string Server = "Server";

			// Token: 0x04000635 RID: 1589
			internal const string VersionMismatch = "VersionMismatch";

			// Token: 0x04000636 RID: 1590
			internal const string MustUnderstand = "MustUnderstand";

			// Token: 0x04000637 RID: 1591
			internal const string Client = "Client";
		}
	}
}

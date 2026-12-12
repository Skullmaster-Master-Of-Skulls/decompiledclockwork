using System;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x02000021 RID: 33
	public static class WSAddressing
	{
		// Token: 0x04000334 RID: 820
		public const string Prefix = "wsa";

		// Token: 0x04000335 RID: 821
		public const string NamespaceURI = "http://schemas.xmlsoap.org/ws/2004/08/addressing";

		// Token: 0x04000336 RID: 822
		public const string ResponseAction = "Response";

		// Token: 0x04000337 RID: 823
		public const string FaultAction = "http://schemas.xmlsoap.org/ws/2004/08/addressing/fault";

		// Token: 0x04000338 RID: 824
		public static readonly Uri AnonymousRole = new Uri("http://schemas.xmlsoap.org/ws/2004/08/addressing/role/anonymous");

		// Token: 0x04000339 RID: 825
		public static readonly Uri AnyRole = new Uri("http://schemas.xmlsoap.org/ws/2004/08/addressing/role/any");

		// Token: 0x02000022 RID: 34
		public static class ElementNames
		{
			// Token: 0x0400033A RID: 826
			public const string Action = "Action";

			// Token: 0x0400033B RID: 827
			public const string Address = "Address";

			// Token: 0x0400033C RID: 828
			public const string EndpointReference = "EndpointReference";

			// Token: 0x0400033D RID: 829
			public const string FaultTo = "FaultTo";

			// Token: 0x0400033E RID: 830
			public const string From = "From";

			// Token: 0x0400033F RID: 831
			public const string MessageID = "MessageID";

			// Token: 0x04000340 RID: 832
			public const string PortType = "PortType";

			// Token: 0x04000341 RID: 833
			public const string ReferenceProperties = "ReferenceProperties";

			// Token: 0x04000342 RID: 834
			public const string ReferenceParameters = "ReferenceParameters";

			// Token: 0x04000343 RID: 835
			public const string RelatesTo = "RelatesTo";

			// Token: 0x04000344 RID: 836
			public const string ReplyTo = "ReplyTo";

			// Token: 0x04000345 RID: 837
			public const string ServiceName = "ServiceName";

			// Token: 0x04000346 RID: 838
			public const string To = "To";
		}

		// Token: 0x02000023 RID: 35
		public static class AttributeNames
		{
			// Token: 0x04000347 RID: 839
			public const string PortName = "PortName";

			// Token: 0x04000348 RID: 840
			public const string RelationshipType = "RelationshipType";
		}

		// Token: 0x02000024 RID: 36
		public static class AttributeValues
		{
			// Token: 0x04000349 RID: 841
			public static readonly QualifiedName Reply = new QualifiedName("wsa", "Reply", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
		}
	}
}

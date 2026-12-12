using System;
using System.Web.Services.Description;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000113 RID: 275
	internal class SoapReflectedMethod
	{
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x00040A5D File Offset: 0x0003EC5D
		internal bool IsClaimsConformance
		{
			get
			{
				return this.binding != null && this.binding.ConformsTo == WsiProfiles.BasicProfile1_1;
			}
		}

		// Token: 0x040005B5 RID: 1461
		internal LogicalMethodInfo methodInfo;

		// Token: 0x040005B6 RID: 1462
		internal string action;

		// Token: 0x040005B7 RID: 1463
		internal string name;

		// Token: 0x040005B8 RID: 1464
		internal XmlMembersMapping requestMappings;

		// Token: 0x040005B9 RID: 1465
		internal XmlMembersMapping responseMappings;

		// Token: 0x040005BA RID: 1466
		internal XmlMembersMapping inHeaderMappings;

		// Token: 0x040005BB RID: 1467
		internal XmlMembersMapping outHeaderMappings;

		// Token: 0x040005BC RID: 1468
		internal SoapReflectedHeader[] headers;

		// Token: 0x040005BD RID: 1469
		internal SoapReflectedExtension[] extensions;

		// Token: 0x040005BE RID: 1470
		internal bool oneWay;

		// Token: 0x040005BF RID: 1471
		internal bool rpc;

		// Token: 0x040005C0 RID: 1472
		internal SoapBindingUse use;

		// Token: 0x040005C1 RID: 1473
		internal SoapParameterStyle paramStyle;

		// Token: 0x040005C2 RID: 1474
		internal WebServiceBindingAttribute binding;

		// Token: 0x040005C3 RID: 1475
		internal XmlQualifiedName requestElementName;

		// Token: 0x040005C4 RID: 1476
		internal XmlQualifiedName portType;
	}
}

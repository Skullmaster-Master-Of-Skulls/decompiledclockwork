using System;
using System.Net;

namespace System.Xml
{
	// Token: 0x02000094 RID: 148
	internal class XmlNullResolver : XmlResolver
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x00013B54 File Offset: 0x00011D54
		private XmlNullResolver()
		{
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00013B5C File Offset: 0x00011D5C
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			throw new XmlException("Xml_NullResolver", string.Empty);
		}

		// Token: 0x17000104 RID: 260
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00013B6D File Offset: 0x00011D6D
		public override ICredentials Credentials
		{
			set
			{
			}
		}

		// Token: 0x04000226 RID: 550
		public static readonly XmlNullResolver Singleton = new XmlNullResolver();
	}
}

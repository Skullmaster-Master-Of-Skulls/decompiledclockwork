using System;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x02000049 RID: 73
	internal class MimeXmlReturn : MimeReturn
	{
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00007782 File Offset: 0x00005982
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0000778A File Offset: 0x0000598A
		internal XmlTypeMapping TypeMapping
		{
			get
			{
				return this.mapping;
			}
			set
			{
				this.mapping = value;
			}
		}

		// Token: 0x04000274 RID: 628
		private XmlTypeMapping mapping;
	}
}

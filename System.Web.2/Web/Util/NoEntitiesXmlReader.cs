using System;
using System.IO;
using System.Xml;

namespace System.Web.Util
{
	// Token: 0x0200076F RID: 1903
	internal sealed class NoEntitiesXmlReader : XmlTextReader
	{
		// Token: 0x06005C4D RID: 23629 RVA: 0x001723D4 File Offset: 0x001713D4
		public NoEntitiesXmlReader(string filepath)
			: base(filepath)
		{
			this.Initialize();
		}

		// Token: 0x06005C4E RID: 23630 RVA: 0x001723E3 File Offset: 0x001713E3
		public NoEntitiesXmlReader(Stream datastream)
			: base(datastream)
		{
			this.Initialize();
		}

		// Token: 0x06005C4F RID: 23631 RVA: 0x001723F2 File Offset: 0x001713F2
		public NoEntitiesXmlReader(TextReader reader)
			: base(reader)
		{
			this.Initialize();
		}

		// Token: 0x06005C50 RID: 23632 RVA: 0x00172401 File Offset: 0x00171401
		public NoEntitiesXmlReader(string baseURI, Stream contentStream)
			: base(baseURI, contentStream)
		{
			this.Initialize();
		}

		// Token: 0x06005C51 RID: 23633 RVA: 0x00172411 File Offset: 0x00171411
		private void Initialize()
		{
			base.EntityHandling = EntityHandling.ExpandCharEntities;
		}

		// Token: 0x06005C52 RID: 23634 RVA: 0x0017241A File Offset: 0x0017141A
		public override void ResolveEntity()
		{
		}
	}
}

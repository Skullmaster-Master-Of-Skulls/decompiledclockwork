using System;
using System.IO;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000106 RID: 262
	internal class XmlDOMTextWriter : XmlTextWriter
	{
		// Token: 0x06001273 RID: 4723 RVA: 0x0004D25C File Offset: 0x0004B45C
		public XmlDOMTextWriter(Stream w, Encoding encoding)
			: base(w, encoding)
		{
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x0004D266 File Offset: 0x0004B466
		public XmlDOMTextWriter(string filename, Encoding encoding)
			: base(filename, encoding)
		{
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x0004D270 File Offset: 0x0004B470
		public XmlDOMTextWriter(TextWriter w)
			: base(w)
		{
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x0004D279 File Offset: 0x0004B479
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (ns.Length == 0 && prefix.Length != 0)
			{
				prefix = "";
			}
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x0004D29B File Offset: 0x0004B49B
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns.Length == 0 && prefix.Length != 0)
			{
				prefix = "";
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}
	}
}

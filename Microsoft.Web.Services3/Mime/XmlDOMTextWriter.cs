using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000F9 RID: 249
	internal class XmlDOMTextWriter : XmlTextWriter
	{
		// Token: 0x060007BA RID: 1978 RVA: 0x00021648 File Offset: 0x00020648
		public XmlDOMTextWriter(Stream w, Encoding encoding)
			: base(w, encoding)
		{
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00021652 File Offset: 0x00020652
		public XmlDOMTextWriter(string filename, Encoding encoding)
			: base(filename, encoding)
		{
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0002165C File Offset: 0x0002065C
		public XmlDOMTextWriter(TextWriter w)
			: base(w)
		{
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00021665 File Offset: 0x00020665
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (ns == null)
			{
				throw new ArgumentNullException("ns");
			}
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			if (ns.Length == 0 && prefix.Length != 0)
			{
				prefix = "";
			}
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000216A3 File Offset: 0x000206A3
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (ns == null)
			{
				throw new ArgumentNullException("ns");
			}
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			if (ns.Length == 0 && prefix.Length != 0)
			{
				prefix = "";
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}
	}
}

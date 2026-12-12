using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000045 RID: 69
	internal sealed class ConfigXmlElement : XmlElement, IConfigErrorInfo
	{
		// Token: 0x060002FD RID: 765 RVA: 0x000124B8 File Offset: 0x000106B8
		public ConfigXmlElement(string filename, int line, string prefix, string localName, string namespaceUri, XmlDocument doc)
			: base(prefix, localName, namespaceUri, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002FE RID: 766 RVA: 0x000124D5 File Offset: 0x000106D5
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002FF RID: 767 RVA: 0x000124DD File Offset: 0x000106DD
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x000124E8 File Offset: 0x000106E8
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlElement configXmlElement = xmlNode as ConfigXmlElement;
			if (configXmlElement != null)
			{
				configXmlElement._line = this._line;
				configXmlElement._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x0400022D RID: 557
		private int _line;

		// Token: 0x0400022E RID: 558
		private string _filename;
	}
}

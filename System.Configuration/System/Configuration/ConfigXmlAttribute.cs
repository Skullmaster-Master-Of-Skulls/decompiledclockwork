using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000042 RID: 66
	internal sealed class ConfigXmlAttribute : XmlAttribute, IConfigErrorInfo
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x00012388 File Offset: 0x00010588
		public ConfigXmlAttribute(string filename, int line, string prefix, string localName, string namespaceUri, XmlDocument doc)
			: base(prefix, localName, namespaceUri, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x000123A5 File Offset: 0x000105A5
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x000123AD File Offset: 0x000105AD
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x000123B8 File Offset: 0x000105B8
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlAttribute configXmlAttribute = xmlNode as ConfigXmlAttribute;
			if (configXmlAttribute != null)
			{
				configXmlAttribute._line = this._line;
				configXmlAttribute._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x04000227 RID: 551
		private int _line;

		// Token: 0x04000228 RID: 552
		private string _filename;
	}
}

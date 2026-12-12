using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000049 RID: 73
	internal sealed class ConfigXmlWhitespace : XmlWhitespace, IConfigErrorInfo
	{
		// Token: 0x0600030F RID: 783 RVA: 0x00012684 File Offset: 0x00010884
		public ConfigXmlWhitespace(string filename, int line, string comment, XmlDocument doc)
			: base(comment, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0001269D File Offset: 0x0001089D
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000311 RID: 785 RVA: 0x000126A5 File Offset: 0x000108A5
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x000126B0 File Offset: 0x000108B0
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlWhitespace configXmlWhitespace = xmlNode as ConfigXmlWhitespace;
			if (configXmlWhitespace != null)
			{
				configXmlWhitespace._line = this._line;
				configXmlWhitespace._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x04000237 RID: 567
		private int _line;

		// Token: 0x04000238 RID: 568
		private string _filename;
	}
}

using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000047 RID: 71
	internal sealed class ConfigXmlSignificantWhitespace : XmlSignificantWhitespace, IConfigErrorInfo
	{
		// Token: 0x06000307 RID: 775 RVA: 0x000125BD File Offset: 0x000107BD
		public ConfigXmlSignificantWhitespace(string filename, int line, string strData, XmlDocument doc)
			: base(strData, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000308 RID: 776 RVA: 0x000125D6 File Offset: 0x000107D6
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000309 RID: 777 RVA: 0x000125DE File Offset: 0x000107DE
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000125E8 File Offset: 0x000107E8
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlSignificantWhitespace configXmlSignificantWhitespace = xmlNode as ConfigXmlSignificantWhitespace;
			if (configXmlSignificantWhitespace != null)
			{
				configXmlSignificantWhitespace._line = this._line;
				configXmlSignificantWhitespace._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x04000233 RID: 563
		private int _line;

		// Token: 0x04000234 RID: 564
		private string _filename;
	}
}

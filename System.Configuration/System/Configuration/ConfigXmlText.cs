using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000048 RID: 72
	internal sealed class ConfigXmlText : XmlText, IConfigErrorInfo
	{
		// Token: 0x0600030B RID: 779 RVA: 0x00012620 File Offset: 0x00010820
		public ConfigXmlText(string filename, int line, string strData, XmlDocument doc)
			: base(strData, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00012639 File Offset: 0x00010839
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00012641 File Offset: 0x00010841
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0001264C File Offset: 0x0001084C
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlText configXmlText = xmlNode as ConfigXmlText;
			if (configXmlText != null)
			{
				configXmlText._line = this._line;
				configXmlText._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x04000235 RID: 565
		private int _line;

		// Token: 0x04000236 RID: 566
		private string _filename;
	}
}

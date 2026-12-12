using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000044 RID: 68
	internal sealed class ConfigXmlComment : XmlComment, IConfigErrorInfo
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x00012454 File Offset: 0x00010654
		public ConfigXmlComment(string filename, int line, string comment, XmlDocument doc)
			: base(comment, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0001246D File Offset: 0x0001066D
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00012475 File Offset: 0x00010675
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00012480 File Offset: 0x00010680
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlComment configXmlComment = xmlNode as ConfigXmlComment;
			if (configXmlComment != null)
			{
				configXmlComment._line = this._line;
				configXmlComment._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x0400022B RID: 555
		private int _line;

		// Token: 0x0400022C RID: 556
		private string _filename;
	}
}

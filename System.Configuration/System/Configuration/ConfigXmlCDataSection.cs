using System;
using System.Configuration.Internal;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000043 RID: 67
	internal sealed class ConfigXmlCDataSection : XmlCDataSection, IConfigErrorInfo
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x000123F0 File Offset: 0x000105F0
		public ConfigXmlCDataSection(string filename, int line, string data, XmlDocument doc)
			: base(data, doc)
		{
			this._line = line;
			this._filename = filename;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00012409 File Offset: 0x00010609
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00012411 File Offset: 0x00010611
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0001241C File Offset: 0x0001061C
		public override XmlNode CloneNode(bool deep)
		{
			XmlNode xmlNode = base.CloneNode(deep);
			ConfigXmlCDataSection configXmlCDataSection = xmlNode as ConfigXmlCDataSection;
			if (configXmlCDataSection != null)
			{
				configXmlCDataSection._line = this._line;
				configXmlCDataSection._filename = this._filename;
			}
			return xmlNode;
		}

		// Token: 0x04000229 RID: 553
		private int _line;

		// Token: 0x0400022A RID: 554
		private string _filename;
	}
}

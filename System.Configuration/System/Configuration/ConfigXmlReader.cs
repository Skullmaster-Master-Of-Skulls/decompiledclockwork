using System;
using System.Configuration.Internal;
using System.IO;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000046 RID: 70
	internal sealed class ConfigXmlReader : XmlTextReader, IConfigErrorInfo
	{
		// Token: 0x06000301 RID: 769 RVA: 0x00012520 File Offset: 0x00010720
		internal ConfigXmlReader(string rawXml, string filename, int lineOffset)
			: this(rawXml, filename, lineOffset, false)
		{
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0001252C File Offset: 0x0001072C
		internal ConfigXmlReader(string rawXml, string filename, int lineOffset, bool lineNumberIsConstant)
			: base(new StringReader(rawXml))
		{
			this._rawXml = rawXml;
			this._filename = filename;
			this._lineOffset = lineOffset;
			this._lineNumberIsConstant = lineNumberIsConstant;
			base.DtdProcessing = DtdProcessing.Ignore;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0001255E File Offset: 0x0001075E
		internal ConfigXmlReader Clone()
		{
			return new ConfigXmlReader(this._rawXml, this._filename, this._lineOffset, this._lineNumberIsConstant);
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0001257D File Offset: 0x0001077D
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				if (this._lineNumberIsConstant)
				{
					return this._lineOffset;
				}
				if (this._lineOffset > 0)
				{
					return base.LineNumber + (this._lineOffset - 1);
				}
				return base.LineNumber;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000305 RID: 773 RVA: 0x000125AD File Offset: 0x000107AD
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this._filename;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000125B5 File Offset: 0x000107B5
		internal string RawXml
		{
			get
			{
				return this._rawXml;
			}
		}

		// Token: 0x0400022F RID: 559
		private string _rawXml;

		// Token: 0x04000230 RID: 560
		private int _lineOffset;

		// Token: 0x04000231 RID: 561
		private string _filename;

		// Token: 0x04000232 RID: 562
		private bool _lineNumberIsConstant;
	}
}

using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x020000FE RID: 254
	internal class XmlWrappingWriter : XmlWriter
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000838 RID: 2104 RVA: 0x00023A56 File Offset: 0x00022A56
		// (remove) Token: 0x06000839 RID: 2105 RVA: 0x00023A6F File Offset: 0x00022A6F
		public event EventHandler OnClosed;

		// Token: 0x0600083A RID: 2106 RVA: 0x00023A88 File Offset: 0x00022A88
		internal XmlWrappingWriter()
			: this(null, false, false)
		{
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00023A93 File Offset: 0x00022A93
		internal XmlWrappingWriter(XmlWriter baseWriter)
			: this(baseWriter, false, false)
		{
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00023A9E File Offset: 0x00022A9E
		internal XmlWrappingWriter(XmlWriter baseWriter, bool ignoreDocumentOps, bool finishAfterLastFlush)
		{
			this.Writer = baseWriter;
			this._ignoreDocumentOps = ignoreDocumentOps;
			this._finishAfterFlush = finishAfterLastFlush;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00023ABB File Offset: 0x00022ABB
		protected virtual void Finish()
		{
			if (!this._finished)
			{
				if (this.OnClosed != null)
				{
					this.OnClosed(this, EventArgs.Empty);
				}
				this._finished = true;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x00023AE5 File Offset: 0x00022AE5
		public override XmlWriterSettings Settings
		{
			get
			{
				return this.writer.Settings;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x00023AF2 File Offset: 0x00022AF2
		public override WriteState WriteState
		{
			get
			{
				return this.writer.WriteState;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x00023AFF File Offset: 0x00022AFF
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.writer.XmlSpace;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00023B0C File Offset: 0x00022B0C
		public override string XmlLang
		{
			get
			{
				return this.writer.XmlLang;
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00023B19 File Offset: 0x00022B19
		public override void WriteStartDocument()
		{
			if (!this._ignoreDocumentOps)
			{
				this.writer.WriteStartDocument();
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00023B2E File Offset: 0x00022B2E
		public override void WriteStartDocument(bool standalone)
		{
			if (!this._ignoreDocumentOps)
			{
				this.writer.WriteStartDocument(standalone);
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00023B44 File Offset: 0x00022B44
		public override void WriteEndDocument()
		{
			if (!this._ignoreDocumentOps)
			{
				this.writer.WriteEndDocument();
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00023B59 File Offset: 0x00022B59
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (!this._ignoreDocumentOps)
			{
				this.writer.WriteDocType(name, pubid, sysid, subset);
			}
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00023B73 File Offset: 0x00022B73
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this._elementsWritten++;
			this.writer.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00023B91 File Offset: 0x00022B91
		public override void WriteEndElement()
		{
			this._elementsWritten--;
			this.writer.WriteEndElement();
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00023BAC File Offset: 0x00022BAC
		public override void WriteFullEndElement()
		{
			this._elementsWritten--;
			this.writer.WriteFullEndElement();
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00023BC7 File Offset: 0x00022BC7
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.writer.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00023BD7 File Offset: 0x00022BD7
		public override void WriteEndAttribute()
		{
			this.writer.WriteEndAttribute();
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00023BE4 File Offset: 0x00022BE4
		public override void WriteCData(string text)
		{
			this.writer.WriteCData(text);
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00023BF2 File Offset: 0x00022BF2
		public override void WriteComment(string text)
		{
			this.writer.WriteComment(text);
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00023C00 File Offset: 0x00022C00
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.writer.WriteProcessingInstruction(name, text);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00023C0F File Offset: 0x00022C0F
		public override void WriteEntityRef(string name)
		{
			this.writer.WriteEntityRef(name);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00023C1D File Offset: 0x00022C1D
		public override void WriteCharEntity(char ch)
		{
			this.writer.WriteCharEntity(ch);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00023C2B File Offset: 0x00022C2B
		public override void WriteWhitespace(string ws)
		{
			this.writer.WriteWhitespace(ws);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00023C39 File Offset: 0x00022C39
		public override void WriteString(string text)
		{
			this.writer.WriteString(text);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00023C47 File Offset: 0x00022C47
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.writer.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00023C56 File Offset: 0x00022C56
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.writer.WriteChars(buffer, index, count);
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00023C66 File Offset: 0x00022C66
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.writer.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00023C76 File Offset: 0x00022C76
		public override void WriteRaw(string data)
		{
			this.writer.WriteRaw(data);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00023C84 File Offset: 0x00022C84
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.writer.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00023C94 File Offset: 0x00022C94
		public override void Close()
		{
			this.writer.Close();
			this.Finish();
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00023CA7 File Offset: 0x00022CA7
		public override void Flush()
		{
			this.writer.Flush();
			if (this._finishAfterFlush && this._elementsWritten == 0)
			{
				this.Finish();
			}
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00023CCA File Offset: 0x00022CCA
		public override string LookupPrefix(string ns)
		{
			return this.writer.LookupPrefix(ns);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00023CD8 File Offset: 0x00022CD8
		public override void WriteValue(object value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00023CE6 File Offset: 0x00022CE6
		public override void WriteValue(string value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00023CF4 File Offset: 0x00022CF4
		public override void WriteValue(bool value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00023D02 File Offset: 0x00022D02
		public override void WriteValue(DateTime value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00023D10 File Offset: 0x00022D10
		public override void WriteValue(double value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00023D1E File Offset: 0x00022D1E
		public override void WriteValue(int value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00023D2C File Offset: 0x00022D2C
		public override void WriteValue(long value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00023D3A File Offset: 0x00022D3A
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00023D42 File Offset: 0x00022D42
		protected XmlWriter Writer
		{
			get
			{
				return this.writer;
			}
			set
			{
				this.writer = value;
			}
		}

		// Token: 0x0400062C RID: 1580
		protected XmlWriter writer;

		// Token: 0x0400062D RID: 1581
		private int _elementsWritten;

		// Token: 0x0400062E RID: 1582
		private bool _ignoreDocumentOps;

		// Token: 0x0400062F RID: 1583
		private bool _finishAfterFlush;

		// Token: 0x04000630 RID: 1584
		private bool _finished;
	}
}

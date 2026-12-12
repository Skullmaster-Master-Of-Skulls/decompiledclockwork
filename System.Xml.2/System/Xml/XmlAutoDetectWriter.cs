using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x020000CA RID: 202
	internal class XmlAutoDetectWriter : XmlRawWriter, IRemovableWriter
	{
		// Token: 0x060007AF RID: 1967 RVA: 0x00019229 File Offset: 0x00017429
		private XmlAutoDetectWriter(XmlWriterSettings writerSettings)
		{
			this.writerSettings = writerSettings.Clone();
			this.writerSettings.ReadOnly = true;
			this.eventCache = new XmlEventCache(string.Empty, true);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0001925A File Offset: 0x0001745A
		public XmlAutoDetectWriter(TextWriter textWriter, XmlWriterSettings writerSettings)
			: this(writerSettings)
		{
			this.textWriter = textWriter;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0001926A File Offset: 0x0001746A
		public XmlAutoDetectWriter(Stream strm, XmlWriterSettings writerSettings)
			: this(writerSettings)
		{
			this.strm = strm;
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0001927A File Offset: 0x0001747A
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00019282 File Offset: 0x00017482
		public OnRemoveWriter OnRemoveWriterEvent
		{
			get
			{
				return this.onRemove;
			}
			set
			{
				this.onRemove = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0001928B File Offset: 0x0001748B
		public override XmlWriterSettings Settings
		{
			get
			{
				return this.writerSettings;
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00019293 File Offset: 0x00017493
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x000192AC File Offset: 0x000174AC
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (this.wrapped == null)
			{
				if (ns.Length == 0 && XmlAutoDetectWriter.IsHtmlTag(localName))
				{
					this.CreateWrappedWriter(XmlOutputMethod.Html);
				}
				else
				{
					this.CreateWrappedWriter(XmlOutputMethod.Xml);
				}
			}
			this.wrapped.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x000192E4 File Offset: 0x000174E4
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x000192FB File Offset: 0x000174FB
		public override void WriteEndAttribute()
		{
			this.wrapped.WriteEndAttribute();
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00019308 File Offset: 0x00017508
		public override void WriteCData(string text)
		{
			if (this.TextBlockCreatesWriter(text))
			{
				this.wrapped.WriteCData(text);
				return;
			}
			this.eventCache.WriteCData(text);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0001932C File Offset: 0x0001752C
		public override void WriteComment(string text)
		{
			if (this.wrapped == null)
			{
				this.eventCache.WriteComment(text);
				return;
			}
			this.wrapped.WriteComment(text);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001934F File Offset: 0x0001754F
		public override void WriteProcessingInstruction(string name, string text)
		{
			if (this.wrapped == null)
			{
				this.eventCache.WriteProcessingInstruction(name, text);
				return;
			}
			this.wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00019374 File Offset: 0x00017574
		public override void WriteWhitespace(string ws)
		{
			if (this.wrapped == null)
			{
				this.eventCache.WriteWhitespace(ws);
				return;
			}
			this.wrapped.WriteWhitespace(ws);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00019397 File Offset: 0x00017597
		public override void WriteString(string text)
		{
			if (this.TextBlockCreatesWriter(text))
			{
				this.wrapped.WriteString(text);
				return;
			}
			this.eventCache.WriteString(text);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000193BB File Offset: 0x000175BB
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x000193CB File Offset: 0x000175CB
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteRaw(new string(buffer, index, count));
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x000193DB File Offset: 0x000175DB
		public override void WriteRaw(string data)
		{
			if (this.TextBlockCreatesWriter(data))
			{
				this.wrapped.WriteRaw(data);
				return;
			}
			this.eventCache.WriteRaw(data);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x000193FF File Offset: 0x000175FF
		public override void WriteEntityRef(string name)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteEntityRef(name);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00019414 File Offset: 0x00017614
		public override void WriteCharEntity(char ch)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteCharEntity(ch);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00019429 File Offset: 0x00017629
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0001943F File Offset: 0x0001763F
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteBase64(buffer, index, count);
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00019456 File Offset: 0x00017656
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteBinHex(buffer, index, count);
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0001946D File Offset: 0x0001766D
		public override void Close()
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.Close();
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x00019481 File Offset: 0x00017681
		public override void Flush()
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.Flush();
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00019495 File Offset: 0x00017695
		public override void WriteValue(object value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x000194AA File Offset: 0x000176AA
		public override void WriteValue(string value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x000194BF File Offset: 0x000176BF
		public override void WriteValue(bool value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x000194D4 File Offset: 0x000176D4
		public override void WriteValue(DateTime value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000194E9 File Offset: 0x000176E9
		public override void WriteValue(DateTimeOffset value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000194FE File Offset: 0x000176FE
		public override void WriteValue(double value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00019513 File Offset: 0x00017713
		public override void WriteValue(float value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00019528 File Offset: 0x00017728
		public override void WriteValue(decimal value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0001953D File Offset: 0x0001773D
		public override void WriteValue(int value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00019552 File Offset: 0x00017752
		public override void WriteValue(long value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00019567 File Offset: 0x00017767
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x0001956F File Offset: 0x0001776F
		internal override IXmlNamespaceResolver NamespaceResolver
		{
			get
			{
				return this.resolver;
			}
			set
			{
				this.resolver = value;
				if (this.wrapped == null)
				{
					this.eventCache.NamespaceResolver = value;
					return;
				}
				this.wrapped.NamespaceResolver = value;
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00019599 File Offset: 0x00017799
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteXmlDeclaration(standalone);
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000195AE File Offset: 0x000177AE
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteXmlDeclaration(xmldecl);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x000195C3 File Offset: 0x000177C3
		internal override void StartElementContent()
		{
			this.wrapped.StartElementContent();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000195D0 File Offset: 0x000177D0
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.wrapped.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x000195E0 File Offset: 0x000177E0
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.wrapped.WriteFullEndElement(prefix, localName, ns);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x000195F0 File Offset: 0x000177F0
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteNamespaceDeclaration(prefix, ns);
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00019606 File Offset: 0x00017806
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return this.wrapped.SupportsNamespaceDeclarationInChunks;
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00019613 File Offset: 0x00017813
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteStartNamespaceDeclaration(prefix);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00019628 File Offset: 0x00017828
		internal override void WriteEndNamespaceDeclaration()
		{
			this.wrapped.WriteEndNamespaceDeclaration();
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00019638 File Offset: 0x00017838
		private static bool IsHtmlTag(string tagName)
		{
			return tagName.Length == 4 && (tagName[0] == 'H' || tagName[0] == 'h') && (tagName[1] == 'T' || tagName[1] == 't') && (tagName[2] == 'M' || tagName[2] == 'm') && (tagName[3] == 'L' || tagName[3] == 'l');
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x000196B1 File Offset: 0x000178B1
		private void EnsureWrappedWriter(XmlOutputMethod outMethod)
		{
			if (this.wrapped == null)
			{
				this.CreateWrappedWriter(outMethod);
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x000196C4 File Offset: 0x000178C4
		private bool TextBlockCreatesWriter(string textBlock)
		{
			if (this.wrapped == null)
			{
				if (XmlCharType.Instance.IsOnlyWhitespace(textBlock))
				{
					return false;
				}
				this.CreateWrappedWriter(XmlOutputMethod.Xml);
			}
			return true;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x000196F4 File Offset: 0x000178F4
		private void CreateWrappedWriter(XmlOutputMethod outMethod)
		{
			this.writerSettings.ReadOnly = false;
			this.writerSettings.OutputMethod = outMethod;
			if (outMethod == XmlOutputMethod.Html && this.writerSettings.IndentInternal == TriState.Unknown)
			{
				this.writerSettings.Indent = true;
			}
			this.writerSettings.ReadOnly = true;
			if (this.textWriter != null)
			{
				this.wrapped = ((XmlWellFormedWriter)XmlWriter.Create(this.textWriter, this.writerSettings)).RawWriter;
			}
			else
			{
				this.wrapped = ((XmlWellFormedWriter)XmlWriter.Create(this.strm, this.writerSettings)).RawWriter;
			}
			this.eventCache.EndEvents();
			this.eventCache.EventsToWriter(this.wrapped);
			if (this.onRemove != null)
			{
				this.onRemove(this.wrapped);
			}
		}

		// Token: 0x040002E2 RID: 738
		private XmlRawWriter wrapped;

		// Token: 0x040002E3 RID: 739
		private OnRemoveWriter onRemove;

		// Token: 0x040002E4 RID: 740
		private XmlWriterSettings writerSettings;

		// Token: 0x040002E5 RID: 741
		private XmlEventCache eventCache;

		// Token: 0x040002E6 RID: 742
		private TextWriter textWriter;

		// Token: 0x040002E7 RID: 743
		private Stream strm;
	}
}

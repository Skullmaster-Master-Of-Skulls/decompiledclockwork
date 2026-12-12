using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x020000BF RID: 191
	internal class TextEncodedRawTextWriter : XmlEncodedRawTextWriter
	{
		// Token: 0x06000685 RID: 1669 RVA: 0x0001794B File Offset: 0x00015B4B
		public TextEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings)
			: base(writer, settings)
		{
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00017955 File Offset: 0x00015B55
		public TextEncodedRawTextWriter(Stream stream, XmlWriterSettings settings)
			: base(stream, settings)
		{
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001795F File Offset: 0x00015B5F
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00017961 File Offset: 0x00015B61
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00017963 File Offset: 0x00015B63
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00017965 File Offset: 0x00015B65
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00017967 File Offset: 0x00015B67
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00017969 File Offset: 0x00015B69
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001796B File Offset: 0x00015B6B
		internal override void StartElementContent()
		{
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001796D File Offset: 0x00015B6D
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.inAttributeValue = true;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00017976 File Offset: 0x00015B76
		public override void WriteEndAttribute()
		{
			this.inAttributeValue = false;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001797F File Offset: 0x00015B7F
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00017981 File Offset: 0x00015B81
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00017984 File Offset: 0x00015B84
		public override void WriteCData(string text)
		{
			base.WriteRaw(text);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001798D File Offset: 0x00015B8D
		public override void WriteComment(string text)
		{
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001798F File Offset: 0x00015B8F
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00017991 File Offset: 0x00015B91
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00017993 File Offset: 0x00015B93
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00017995 File Offset: 0x00015B95
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00017997 File Offset: 0x00015B97
		public override void WriteWhitespace(string ws)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(ws);
			}
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x000179A8 File Offset: 0x00015BA8
		public override void WriteString(string textBlock)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(textBlock);
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000179B9 File Offset: 0x00015BB9
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x000179CC File Offset: 0x00015BCC
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x000179DF File Offset: 0x00015BDF
		public override void WriteRaw(string data)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(data);
			}
		}
	}
}

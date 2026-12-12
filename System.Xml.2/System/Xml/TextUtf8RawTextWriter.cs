using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x020000C0 RID: 192
	internal class TextUtf8RawTextWriter : XmlUtf8RawTextWriter
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x000179F0 File Offset: 0x00015BF0
		public TextUtf8RawTextWriter(Stream stream, XmlWriterSettings settings)
			: base(stream, settings)
		{
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000179FA File Offset: 0x00015BFA
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000179FC File Offset: 0x00015BFC
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000179FE File Offset: 0x00015BFE
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00017A00 File Offset: 0x00015C00
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00017A02 File Offset: 0x00015C02
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00017A04 File Offset: 0x00015C04
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00017A06 File Offset: 0x00015C06
		internal override void StartElementContent()
		{
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00017A08 File Offset: 0x00015C08
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.inAttributeValue = true;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00017A11 File Offset: 0x00015C11
		public override void WriteEndAttribute()
		{
			this.inAttributeValue = false;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00017A1A File Offset: 0x00015C1A
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00017A1C File Offset: 0x00015C1C
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00017A1F File Offset: 0x00015C1F
		public override void WriteCData(string text)
		{
			base.WriteRaw(text);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00017A28 File Offset: 0x00015C28
		public override void WriteComment(string text)
		{
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00017A2A File Offset: 0x00015C2A
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00017A2C File Offset: 0x00015C2C
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00017A2E File Offset: 0x00015C2E
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00017A30 File Offset: 0x00015C30
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00017A32 File Offset: 0x00015C32
		public override void WriteWhitespace(string ws)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(ws);
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00017A43 File Offset: 0x00015C43
		public override void WriteString(string textBlock)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(textBlock);
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00017A54 File Offset: 0x00015C54
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00017A67 File Offset: 0x00015C67
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00017A7A File Offset: 0x00015C7A
		public override void WriteRaw(string data)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(data);
			}
		}
	}
}

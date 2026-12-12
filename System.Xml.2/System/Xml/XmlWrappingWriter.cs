using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x020000E3 RID: 227
	internal class XmlWrappingWriter : XmlWriter
	{
		// Token: 0x06000EC9 RID: 3785 RVA: 0x0003FE18 File Offset: 0x0003E018
		internal XmlWrappingWriter(XmlWriter baseWriter)
		{
			this.writer = baseWriter;
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0003FE27 File Offset: 0x0003E027
		public override XmlWriterSettings Settings
		{
			get
			{
				return this.writer.Settings;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0003FE34 File Offset: 0x0003E034
		public override WriteState WriteState
		{
			get
			{
				return this.writer.WriteState;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0003FE41 File Offset: 0x0003E041
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.writer.XmlSpace;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x0003FE4E File Offset: 0x0003E04E
		public override string XmlLang
		{
			get
			{
				return this.writer.XmlLang;
			}
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0003FE5B File Offset: 0x0003E05B
		public override void WriteStartDocument()
		{
			this.writer.WriteStartDocument();
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0003FE68 File Offset: 0x0003E068
		public override void WriteStartDocument(bool standalone)
		{
			this.writer.WriteStartDocument(standalone);
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0003FE76 File Offset: 0x0003E076
		public override void WriteEndDocument()
		{
			this.writer.WriteEndDocument();
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0003FE83 File Offset: 0x0003E083
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.writer.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x0003FE95 File Offset: 0x0003E095
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.writer.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0003FEA5 File Offset: 0x0003E0A5
		public override void WriteEndElement()
		{
			this.writer.WriteEndElement();
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0003FEB2 File Offset: 0x0003E0B2
		public override void WriteFullEndElement()
		{
			this.writer.WriteFullEndElement();
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0003FEBF File Offset: 0x0003E0BF
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.writer.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0003FECF File Offset: 0x0003E0CF
		public override void WriteEndAttribute()
		{
			this.writer.WriteEndAttribute();
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0003FEDC File Offset: 0x0003E0DC
		public override void WriteCData(string text)
		{
			this.writer.WriteCData(text);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0003FEEA File Offset: 0x0003E0EA
		public override void WriteComment(string text)
		{
			this.writer.WriteComment(text);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0003FEF8 File Offset: 0x0003E0F8
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.writer.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0003FF07 File Offset: 0x0003E107
		public override void WriteEntityRef(string name)
		{
			this.writer.WriteEntityRef(name);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0003FF15 File Offset: 0x0003E115
		public override void WriteCharEntity(char ch)
		{
			this.writer.WriteCharEntity(ch);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0003FF23 File Offset: 0x0003E123
		public override void WriteWhitespace(string ws)
		{
			this.writer.WriteWhitespace(ws);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0003FF31 File Offset: 0x0003E131
		public override void WriteString(string text)
		{
			this.writer.WriteString(text);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0003FF3F File Offset: 0x0003E13F
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.writer.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0003FF4E File Offset: 0x0003E14E
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.writer.WriteChars(buffer, index, count);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0003FF5E File Offset: 0x0003E15E
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.writer.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0003FF6E File Offset: 0x0003E16E
		public override void WriteRaw(string data)
		{
			this.writer.WriteRaw(data);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0003FF7C File Offset: 0x0003E17C
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.writer.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0003FF8C File Offset: 0x0003E18C
		public override void Close()
		{
			this.writer.Close();
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0003FF99 File Offset: 0x0003E199
		public override void Flush()
		{
			this.writer.Flush();
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0003FFA6 File Offset: 0x0003E1A6
		public override string LookupPrefix(string ns)
		{
			return this.writer.LookupPrefix(ns);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0003FFB4 File Offset: 0x0003E1B4
		public override void WriteValue(object value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0003FFC2 File Offset: 0x0003E1C2
		public override void WriteValue(string value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0003FFD0 File Offset: 0x0003E1D0
		public override void WriteValue(bool value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0003FFDE File Offset: 0x0003E1DE
		public override void WriteValue(DateTime value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0003FFEC File Offset: 0x0003E1EC
		public override void WriteValue(DateTimeOffset value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0003FFFA File Offset: 0x0003E1FA
		public override void WriteValue(double value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00040008 File Offset: 0x0003E208
		public override void WriteValue(float value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00040016 File Offset: 0x0003E216
		public override void WriteValue(decimal value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x00040024 File Offset: 0x0003E224
		public override void WriteValue(int value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00040032 File Offset: 0x0003E232
		public override void WriteValue(long value)
		{
			this.writer.WriteValue(value);
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00040040 File Offset: 0x0003E240
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				((IDisposable)this.writer).Dispose();
			}
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00040050 File Offset: 0x0003E250
		public override Task WriteStartDocumentAsync()
		{
			return this.writer.WriteStartDocumentAsync();
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0004005D File Offset: 0x0003E25D
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			return this.writer.WriteStartDocumentAsync(standalone);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0004006B File Offset: 0x0003E26B
		public override Task WriteEndDocumentAsync()
		{
			return this.writer.WriteEndDocumentAsync();
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x00040078 File Offset: 0x0003E278
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			return this.writer.WriteDocTypeAsync(name, pubid, sysid, subset);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0004008A File Offset: 0x0003E28A
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			return this.writer.WriteStartElementAsync(prefix, localName, ns);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0004009A File Offset: 0x0003E29A
		public override Task WriteEndElementAsync()
		{
			return this.writer.WriteEndElementAsync();
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000400A7 File Offset: 0x0003E2A7
		public override Task WriteFullEndElementAsync()
		{
			return this.writer.WriteFullEndElementAsync();
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x000400B4 File Offset: 0x0003E2B4
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			return this.writer.WriteStartAttributeAsync(prefix, localName, ns);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x000400C4 File Offset: 0x0003E2C4
		protected internal override Task WriteEndAttributeAsync()
		{
			return this.writer.WriteEndAttributeAsync();
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x000400D1 File Offset: 0x0003E2D1
		public override Task WriteCDataAsync(string text)
		{
			return this.writer.WriteCDataAsync(text);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x000400DF File Offset: 0x0003E2DF
		public override Task WriteCommentAsync(string text)
		{
			return this.writer.WriteCommentAsync(text);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x000400ED File Offset: 0x0003E2ED
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			return this.writer.WriteProcessingInstructionAsync(name, text);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x000400FC File Offset: 0x0003E2FC
		public override Task WriteEntityRefAsync(string name)
		{
			return this.writer.WriteEntityRefAsync(name);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0004010A File Offset: 0x0003E30A
		public override Task WriteCharEntityAsync(char ch)
		{
			return this.writer.WriteCharEntityAsync(ch);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00040118 File Offset: 0x0003E318
		public override Task WriteWhitespaceAsync(string ws)
		{
			return this.writer.WriteWhitespaceAsync(ws);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00040126 File Offset: 0x0003E326
		public override Task WriteStringAsync(string text)
		{
			return this.writer.WriteStringAsync(text);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00040134 File Offset: 0x0003E334
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			return this.writer.WriteSurrogateCharEntityAsync(lowChar, highChar);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00040143 File Offset: 0x0003E343
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			return this.writer.WriteCharsAsync(buffer, index, count);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00040153 File Offset: 0x0003E353
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			return this.writer.WriteRawAsync(buffer, index, count);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00040163 File Offset: 0x0003E363
		public override Task WriteRawAsync(string data)
		{
			return this.writer.WriteRawAsync(data);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00040171 File Offset: 0x0003E371
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			return this.writer.WriteBase64Async(buffer, index, count);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00040181 File Offset: 0x0003E381
		public override Task FlushAsync()
		{
			return this.writer.FlushAsync();
		}

		// Token: 0x04000440 RID: 1088
		protected XmlWriter writer;
	}
}

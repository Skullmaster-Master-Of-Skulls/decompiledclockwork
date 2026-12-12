using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x020000B7 RID: 183
	internal class QueryOutputWriterV1 : XmlWriter
	{
		// Token: 0x06000649 RID: 1609 RVA: 0x00016860 File Offset: 0x00014A60
		public QueryOutputWriterV1(XmlWriter writer, XmlWriterSettings settings)
		{
			this.wrapped = writer;
			this.systemId = settings.DocTypeSystem;
			this.publicId = settings.DocTypePublic;
			if (settings.OutputMethod == XmlOutputMethod.Xml)
			{
				bool flag = false;
				if (this.systemId != null)
				{
					flag = true;
					this.outputDocType = true;
				}
				if (settings.Standalone == XmlStandalone.Yes)
				{
					flag = true;
					this.standalone = settings.Standalone;
				}
				if (flag)
				{
					if (settings.Standalone == XmlStandalone.Yes)
					{
						this.wrapped.WriteStartDocument(true);
					}
					else
					{
						this.wrapped.WriteStartDocument();
					}
				}
				if (settings.CDataSectionElements != null && settings.CDataSectionElements.Count > 0)
				{
					this.bitsCData = new BitStack();
					this.lookupCDataElems = new Dictionary<XmlQualifiedName, XmlQualifiedName>();
					this.qnameCData = new XmlQualifiedName();
					foreach (XmlQualifiedName xmlQualifiedName in settings.CDataSectionElements)
					{
						this.lookupCDataElems[xmlQualifiedName] = null;
					}
					this.bitsCData.PushBit(false);
					return;
				}
			}
			else if (settings.OutputMethod == XmlOutputMethod.Html && (this.systemId != null || this.publicId != null))
			{
				this.outputDocType = true;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x000169A4 File Offset: 0x00014BA4
		public override WriteState WriteState
		{
			get
			{
				return this.wrapped.WriteState;
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x000169B1 File Offset: 0x00014BB1
		public override void WriteStartDocument()
		{
			this.wrapped.WriteStartDocument();
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x000169BE File Offset: 0x00014BBE
		public override void WriteStartDocument(bool standalone)
		{
			this.wrapped.WriteStartDocument(standalone);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x000169CC File Offset: 0x00014BCC
		public override void WriteEndDocument()
		{
			this.wrapped.WriteEndDocument();
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000169D9 File Offset: 0x00014BD9
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this.publicId == null && this.systemId == null)
			{
				this.wrapped.WriteDocType(name, pubid, sysid, subset);
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x000169FC File Offset: 0x00014BFC
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			if (this.outputDocType)
			{
				WriteState writeState = this.wrapped.WriteState;
				if (writeState == WriteState.Start || writeState == WriteState.Prolog)
				{
					this.wrapped.WriteDocType((prefix.Length != 0) ? (prefix + ":" + localName) : localName, this.publicId, this.systemId, null);
				}
				this.outputDocType = false;
			}
			this.wrapped.WriteStartElement(prefix, localName, ns);
			if (this.lookupCDataElems != null)
			{
				this.qnameCData.Init(localName, ns);
				this.bitsCData.PushBit(this.lookupCDataElems.ContainsKey(this.qnameCData));
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00016A9F File Offset: 0x00014C9F
		public override void WriteEndElement()
		{
			this.EndCDataSection();
			this.wrapped.WriteEndElement();
			if (this.lookupCDataElems != null)
			{
				this.bitsCData.PopBit();
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00016AC6 File Offset: 0x00014CC6
		public override void WriteFullEndElement()
		{
			this.EndCDataSection();
			this.wrapped.WriteFullEndElement();
			if (this.lookupCDataElems != null)
			{
				this.bitsCData.PopBit();
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00016AED File Offset: 0x00014CED
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.inAttr = true;
			this.wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00016B04 File Offset: 0x00014D04
		public override void WriteEndAttribute()
		{
			this.inAttr = false;
			this.wrapped.WriteEndAttribute();
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00016B18 File Offset: 0x00014D18
		public override void WriteCData(string text)
		{
			this.wrapped.WriteCData(text);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00016B26 File Offset: 0x00014D26
		public override void WriteComment(string text)
		{
			this.EndCDataSection();
			this.wrapped.WriteComment(text);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00016B3A File Offset: 0x00014D3A
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.EndCDataSection();
			this.wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00016B4F File Offset: 0x00014D4F
		public override void WriteWhitespace(string ws)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(ws);
				return;
			}
			this.wrapped.WriteWhitespace(ws);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00016B82 File Offset: 0x00014D82
		public override void WriteString(string text)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(text);
				return;
			}
			this.wrapped.WriteString(text);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00016BB5 File Offset: 0x00014DB5
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this.wrapped.WriteChars(buffer, index, count);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00016BF1 File Offset: 0x00014DF1
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteBase64(buffer, index, count);
				return;
			}
			this.wrapped.WriteBase64(buffer, index, count);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00016C28 File Offset: 0x00014E28
		public override void WriteEntityRef(string name)
		{
			this.EndCDataSection();
			this.wrapped.WriteEntityRef(name);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00016C3C File Offset: 0x00014E3C
		public override void WriteCharEntity(char ch)
		{
			this.EndCDataSection();
			this.wrapped.WriteCharEntity(ch);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00016C50 File Offset: 0x00014E50
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.EndCDataSection();
			this.wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00016C65 File Offset: 0x00014E65
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this.wrapped.WriteRaw(buffer, index, count);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00016CA1 File Offset: 0x00014EA1
		public override void WriteRaw(string data)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(data);
				return;
			}
			this.wrapped.WriteRaw(data);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00016CD4 File Offset: 0x00014ED4
		public override void Close()
		{
			this.wrapped.Close();
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00016CE1 File Offset: 0x00014EE1
		public override void Flush()
		{
			this.wrapped.Flush();
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00016CEE File Offset: 0x00014EEE
		public override string LookupPrefix(string ns)
		{
			return this.wrapped.LookupPrefix(ns);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00016CFC File Offset: 0x00014EFC
		private bool StartCDataSection()
		{
			if (this.lookupCDataElems != null && this.bitsCData.PeekBit())
			{
				this.inCDataSection = true;
				return true;
			}
			return false;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00016D1D File Offset: 0x00014F1D
		private void EndCDataSection()
		{
			this.inCDataSection = false;
		}

		// Token: 0x04000293 RID: 659
		private XmlWriter wrapped;

		// Token: 0x04000294 RID: 660
		private bool inCDataSection;

		// Token: 0x04000295 RID: 661
		private Dictionary<XmlQualifiedName, XmlQualifiedName> lookupCDataElems;

		// Token: 0x04000296 RID: 662
		private BitStack bitsCData;

		// Token: 0x04000297 RID: 663
		private XmlQualifiedName qnameCData;

		// Token: 0x04000298 RID: 664
		private bool outputDocType;

		// Token: 0x04000299 RID: 665
		private bool inAttr;

		// Token: 0x0400029A RID: 666
		private string systemId;

		// Token: 0x0400029B RID: 667
		private string publicId;

		// Token: 0x0400029C RID: 668
		private XmlStandalone standalone;
	}
}

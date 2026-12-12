using System;
using System.Xml;

namespace System.Data
{
	// Token: 0x02000140 RID: 320
	internal sealed class DataTextReader : XmlReader
	{
		// Token: 0x060012CE RID: 4814 RVA: 0x00094294 File Offset: 0x00093694
		internal static XmlReader CreateReader(XmlReader xr)
		{
			return new DataTextReader(xr);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x000942A8 File Offset: 0x000936A8
		private DataTextReader(XmlReader input)
		{
			this._xmlreader = input;
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x000942C4 File Offset: 0x000936C4
		public override XmlReaderSettings Settings
		{
			get
			{
				return this._xmlreader.Settings;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x000942DC File Offset: 0x000936DC
		public override XmlNodeType NodeType
		{
			get
			{
				return this._xmlreader.NodeType;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x000942F4 File Offset: 0x000936F4
		public override string Name
		{
			get
			{
				return this._xmlreader.Name;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x0009430C File Offset: 0x0009370C
		public override string LocalName
		{
			get
			{
				return this._xmlreader.LocalName;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x00094324 File Offset: 0x00093724
		public override string NamespaceURI
		{
			get
			{
				return this._xmlreader.NamespaceURI;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060012D5 RID: 4821 RVA: 0x0009433C File Offset: 0x0009373C
		public override string Prefix
		{
			get
			{
				return this._xmlreader.Prefix;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x00094354 File Offset: 0x00093754
		public override bool HasValue
		{
			get
			{
				return this._xmlreader.HasValue;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x0009436C File Offset: 0x0009376C
		public override string Value
		{
			get
			{
				return this._xmlreader.Value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x00094384 File Offset: 0x00093784
		public override int Depth
		{
			get
			{
				return this._xmlreader.Depth;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x0009439C File Offset: 0x0009379C
		public override string BaseURI
		{
			get
			{
				return this._xmlreader.BaseURI;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x000943B4 File Offset: 0x000937B4
		public override bool IsEmptyElement
		{
			get
			{
				return this._xmlreader.IsEmptyElement;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x000943CC File Offset: 0x000937CC
		public override bool IsDefault
		{
			get
			{
				return this._xmlreader.IsDefault;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x000943E4 File Offset: 0x000937E4
		public override char QuoteChar
		{
			get
			{
				return this._xmlreader.QuoteChar;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060012DD RID: 4829 RVA: 0x000943FC File Offset: 0x000937FC
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._xmlreader.XmlSpace;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x00094414 File Offset: 0x00093814
		public override string XmlLang
		{
			get
			{
				return this._xmlreader.XmlLang;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060012DF RID: 4831 RVA: 0x0009442C File Offset: 0x0009382C
		public override int AttributeCount
		{
			get
			{
				return this._xmlreader.AttributeCount;
			}
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00094444 File Offset: 0x00093844
		public override string GetAttribute(string name)
		{
			return this._xmlreader.GetAttribute(name);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00094460 File Offset: 0x00093860
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this._xmlreader.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x0009447C File Offset: 0x0009387C
		public override string GetAttribute(int i)
		{
			return this._xmlreader.GetAttribute(i);
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00094498 File Offset: 0x00093898
		public override bool MoveToAttribute(string name)
		{
			return this._xmlreader.MoveToAttribute(name);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x000944B4 File Offset: 0x000938B4
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			return this._xmlreader.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x000944D0 File Offset: 0x000938D0
		public override void MoveToAttribute(int i)
		{
			this._xmlreader.MoveToAttribute(i);
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x000944EC File Offset: 0x000938EC
		public override bool MoveToFirstAttribute()
		{
			return this._xmlreader.MoveToFirstAttribute();
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00094504 File Offset: 0x00093904
		public override bool MoveToNextAttribute()
		{
			return this._xmlreader.MoveToNextAttribute();
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0009451C File Offset: 0x0009391C
		public override bool MoveToElement()
		{
			return this._xmlreader.MoveToElement();
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x00094534 File Offset: 0x00093934
		public override bool ReadAttributeValue()
		{
			return this._xmlreader.ReadAttributeValue();
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0009454C File Offset: 0x0009394C
		public override bool Read()
		{
			return this._xmlreader.Read();
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x00094564 File Offset: 0x00093964
		public override bool EOF
		{
			get
			{
				return this._xmlreader.EOF;
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0009457C File Offset: 0x0009397C
		public override void Close()
		{
			this._xmlreader.Close();
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x00094594 File Offset: 0x00093994
		public override ReadState ReadState
		{
			get
			{
				return this._xmlreader.ReadState;
			}
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x000945AC File Offset: 0x000939AC
		public override void Skip()
		{
			this._xmlreader.Skip();
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x000945C4 File Offset: 0x000939C4
		public override XmlNameTable NameTable
		{
			get
			{
				return this._xmlreader.NameTable;
			}
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x000945DC File Offset: 0x000939DC
		public override string LookupNamespace(string prefix)
		{
			return this._xmlreader.LookupNamespace(prefix);
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x000945F8 File Offset: 0x000939F8
		public override bool CanResolveEntity
		{
			get
			{
				return this._xmlreader.CanResolveEntity;
			}
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x00094610 File Offset: 0x00093A10
		public override void ResolveEntity()
		{
			this._xmlreader.ResolveEntity();
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x00094628 File Offset: 0x00093A28
		public override bool CanReadBinaryContent
		{
			get
			{
				return this._xmlreader.CanReadBinaryContent;
			}
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00094640 File Offset: 0x00093A40
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0009465C File Offset: 0x00093A5C
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x00094678 File Offset: 0x00093A78
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00094694 File Offset: 0x00093A94
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060012F8 RID: 4856 RVA: 0x000946B0 File Offset: 0x00093AB0
		public override bool CanReadValueChunk
		{
			get
			{
				return this._xmlreader.CanReadValueChunk;
			}
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x000946C8 File Offset: 0x00093AC8
		public override string ReadString()
		{
			return this._xmlreader.ReadString();
		}

		// Token: 0x0400076B RID: 1899
		private XmlReader _xmlreader;
	}
}

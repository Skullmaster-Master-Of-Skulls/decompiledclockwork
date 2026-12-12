using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc.Collections;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;
using Spire.Layouting;

namespace Spire.Doc.Documents
{
	// Token: 0x020004EE RID: 1262
	public class Paragraph : BodyRegion, spr\u17C8, IParagraph
	{
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06004122 RID: 16674 RVA: 0x003D9558 File Offset: 0x003D8558
		// (set) Token: 0x06004123 RID: 16675 RVA: 0x003D959C File Offset: 0x003D859C
		internal bool IsStyleApplied
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜊ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜊ = value;
			}
		}

		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06004124 RID: 16676 RVA: 0x003D95E0 File Offset: 0x003D85E0
		public override DocumentObjectType DocumentObjectType
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return DocumentObjectType.Paragraph;
			}
		}

		/// <summary>
		/// Gets the child objects.
		/// </summary>
		/// <value>The child objects.</value>
		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06004125 RID: 16677 RVA: 0x003D961C File Offset: 0x003D861C
		public DocumentObjectCollection ChildObjects
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.m_pItemColl;
			}
		}

		/// <summary>
		/// Gets paragraph style name.
		/// </summary>
		/// <value></value>
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06004126 RID: 16678 RVA: 0x003D9660 File Offset: 0x003D8660
		public string StyleName
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.m_style != null)
					{
						return this.m_style.Name;
					}
					if (true)
					{
					}
					break;
				}
				return null;
			}
		}

		/// <summary>
		/// Returns or setsparagraph text.
		/// </summary>
		/// <value></value>
		/// <remarks>All internal formatting will be cleared when new text is set.</remarks>
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06004127 RID: 16679 RVA: 0x003D96B4 File Offset: 0x003D86B4
		// (set) Token: 0x06004128 RID: 16680 RVA: 0x003D96FC File Offset: 0x003D86FC
		public string Text
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜃ.ToString();
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.Items.Clear();
				ITextRange textRange = this.AppendText(value);
				textRange.CharacterFormat.ImportContainer(this.BreakCharacterFormat);
			}
		}

		/// <summary>
		/// Gets paragraph item by index.
		/// </summary>
		/// <value></value>
		// Token: 0x170003F9 RID: 1017
		public ParagraphBase this[int index]
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.m_pItemColl[index];
			}
		}

		/// <summary>
		/// Gets paragraph items.
		/// </summary>
		/// <value>The items.</value>
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x003D97A4 File Offset: 0x003D87A4
		public ParagraphItemCollection Items
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.m_pItemColl;
			}
		}

		/// <summary>
		/// Gets paragraph format.
		/// </summary>
		/// <value></value>
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x0600412B RID: 16683 RVA: 0x003D97E8 File Offset: 0x003D87E8
		public ParagraphFormat Format
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.m_prFormat;
			}
		}

		/// <summary>
		/// Gets character format for the break symbol.
		/// </summary>
		/// <value></value>
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x003D982C File Offset: 0x003D882C
		public CharacterFormat BreakCharacterFormat
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜇ;
			}
		}

		/// <summary>
		/// Gets format of the list for the paragraph.
		/// </summary>
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600412D RID: 16685 RVA: 0x003D9870 File Offset: 0x003D8870
		public ListFormat ListFormat
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0066;
					case 2:
						for (;;)
						{
							this.m_listFormat = new ListFormat(this);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0058;
							}
						}
						IL_0058:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (this.m_listFormat != null)
					{
						break;
					}
					num = 2;
				}
				IL_0066:
				return this.m_listFormat;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this paragraph is in cell.
		/// </summary>
		/// <value>
		/// 	if this paragraph is in cell, set to <c>true</c>.
		/// </value>
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600412E RID: 16686 RVA: 0x003D98F8 File Offset: 0x003D88F8
		public bool IsInCell
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return base.Owner is TableCell;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this paragraph is end of section.
		/// </summary>
		/// <value>
		///    if this paragraph is end of section, set to <c>true</c>.
		/// </value>
		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600412F RID: 16687 RVA: 0x003D9944 File Offset: 0x003D8944
		public bool IsEndOfSection
		{
			get
			{
				while (base.Owner.Owner is Section)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						return base.NextSibling == null;
					}
				}
				return false;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this paragraph is end of document.
		/// </summary>
		/// <value>
		/// 	if this instance is end of document, set to <c>true</c>.
		/// </value>
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06004130 RID: 16688 RVA: 0x003D99A0 File Offset: 0x003D89A0
		public bool IsEndOfDocument
		{
			get
			{
				while (this.IsEndOfSection)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						return (base.Owner.Owner as Section).NextSibling == null;
					}
				}
				return false;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06004131 RID: 16689 RVA: 0x003D9A00 File Offset: 0x003D8A00
		internal bool HasSDTInlineItem
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜋ;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06004132 RID: 16690 RVA: 0x003D9A44 File Offset: 0x003D8A44
		int spr\u17C8.Count
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.WidgetCollection.Count;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06004133 RID: 16691 RVA: 0x003D9A8C File Offset: 0x003D8A8C
		spr\u1AB8 spr\u17C8.Item
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.WidgetCollection[index] as spr\u1AB8;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06004134 RID: 16692 RVA: 0x003D9AD8 File Offset: 0x003D8AD8
		internal IDocumentObjectCollection WidgetCollection
		{
			get
			{
				int num = 3;
				ParagraphItemCollection paragraphItemCollection;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num)
					{
					case 0:
						if (this.m_pItemColl.Count > 1)
						{
							num = 2;
							continue;
						}
						num = 1;
						continue;
					case 1:
						flag = false;
						goto IL_0138;
					case 2:
						num = 17;
						continue;
					case 4:
						goto IL_0074;
					case 5:
						if (this.ᜋ)
						{
							num = 12;
							continue;
						}
						goto IL_024C;
					case 6:
						if (!flag2)
						{
							num = 8;
							continue;
						}
						return paragraphItemCollection;
					case 7:
						if ((this.m_pItemColl[this.m_pItemColl.Count - 1] as Break).BreakType == BreakType.LineBreak)
						{
							num = 13;
							continue;
						}
						goto IL_00DC;
					case 8:
						paragraphItemCollection.InnerList.Add(this.ᜄ[0]);
						num = 16;
						continue;
					case 9:
						num = 7;
						continue;
					case 10:
						if (!this.ᜋ)
						{
							num = 14;
							continue;
						}
						goto IL_0157;
					case 11:
						num = 10;
						continue;
					case 12:
						goto IL_00FD;
					case 13:
						num = 0;
						continue;
					case 14:
						goto IL_023A;
					case 15:
						if (this.m_pItemColl[this.m_pItemColl.Count - 1] is Break)
						{
							num = 9;
							continue;
						}
						goto IL_00DC;
					case 16:
						goto IL_0125;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006C;
						default:
							if (false)
							{
							}
							flag = !(this.m_pItemColl[this.m_pItemColl.Count - 2] is Break);
							goto IL_0138;
						}
						break;
					case 18:
						if (flag2)
						{
							num = 11;
							continue;
						}
						goto IL_0157;
					}
					goto IL_005C;
					IL_006C:
					num = 4;
					continue;
					IL_005C:
					if (this.m_pItemColl.Count == 0)
					{
						goto IL_006C;
					}
					num = 15;
					continue;
					IL_00DC:
					num = 5;
					continue;
					IL_0138:
					flag2 = flag;
					num = 18;
					continue;
					IL_0157:
					paragraphItemCollection = this.\u1712();
					num = 6;
				}
				IL_0074:
				return this.ᜄ;
				IL_00FD:
				return this.\u1712();
				IL_0125:
				return paragraphItemCollection;
				IL_023A:
				return this.m_pItemColl;
				IL_024C:
				if (true)
				{
				}
				return this.m_pItemColl;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06004135 RID: 16693 RVA: 0x003D9D40 File Offset: 0x003D8D40
		// (set) Token: 0x06004136 RID: 16694 RVA: 0x003D9D84 File Offset: 0x003D8D84
		internal bool RemoveEmpty
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜅ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜅ = value;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06004137 RID: 16695 RVA: 0x003D9DC8 File Offset: 0x003D8DC8
		internal ParagraphBase LastItem
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this[this.m_pItemColl.Count - 1];
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06004138 RID: 16696 RVA: 0x003D9E18 File Offset: 0x003D8E18
		internal ParagraphStyle ParaStyle
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.m_style as ParagraphStyle;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06004139 RID: 16697 RVA: 0x003D9E60 File Offset: 0x003D8E60
		internal bool SectionEndMark
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ();
			}
		}

		// Token: 0x0600413A RID: 16698 RVA: 0x003D9EA4 File Offset: 0x003D8EA4
		public Paragraph(IDocument doc)
		{
			int num = 7;
			this.ᜃ = new StringBuilder(1);
			base..ctor((Document)doc);
			this.m_pItemColl = new ParagraphItemCollection(this);
			this.ᜇ = new CharacterFormat(base.Document);
			this.m_prFormat = new ParagraphFormat(base.Document);
			this.m_listFormat = new ListFormat(this);
			this.ᜇ.ᜀ(this);
			this.m_prFormat.ᜀ(this);
			this.m_listFormat.ᜀ(this);
			this.ApplyStyle(ClipboardData.b("⍬nͰṲᑴ᭶", num));
			this.ᜂ();
		}

		// Token: 0x0600413B RID: 16699 RVA: 0x003D9F4C File Offset: 0x003D8F4C
		public void ApplyStyle(string styleName)
		{
			int num = 4;
			ParagraphStyle paragraphStyle;
			for (;;)
			{
				this.IsStyleApplied = true;
				paragraphStyle = base.Document.Styles.FindByName(styleName, StyleType.ParagraphStyle) as ParagraphStyle;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0061;
					case 1:
						paragraphStyle = (ParagraphStyle)Style.CreateBuiltinStyle(BuiltinStyle.Normal, base.Document);
						num2 = 0;
						continue;
					case 2:
						if (paragraphStyle == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0061;
					case 3:
						num2 = 6;
						continue;
					case 4:
						if (paragraphStyle == null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0100;
					case 5:
						goto IL_0077;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (styleName == ClipboardData.b("⑩\u036bᱭᵯ፱ᡳ", num))
							{
								num2 = 1;
								continue;
							}
							goto IL_0061;
						}
						break;
					}
					break;
					IL_0061:
					num2 = 4;
				}
			}
			IL_0077:
			throw new ArgumentException(ClipboardData.b("㩩൫ᱭѯ፱፳ѵ\u1977\u0a79ᑻ幽\uf37f\uf681ﶃ\uea85\ued87ꪉ\uef8b\uef8dﺏ늑望秊\uec97몙ﺛﮝ肟쒡쮣펥욧캩芫", num));
			IL_0100:
			if (true)
			{
			}
			this.ᜀ(paragraphStyle);
			this.ᜀ(paragraphStyle);
		}

		// Token: 0x0600413C RID: 16700 RVA: 0x003DA070 File Offset: 0x003D9070
		public void ApplyStyle(BuiltinStyle builtinStyle)
		{
			int num = 7;
			IStyle style;
			for (;;)
			{
				this.IsStyleApplied = true;
				bool flag = Style.ᜀ(builtinStyle);
				this.ᜃ();
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if ((style as ParagraphStyle).StyleId > 10)
						{
							num2 = 3;
							continue;
						}
						goto IL_0089;
					case 1:
						style = (IParagraphStyle)Style.CreateBuiltinStyle(builtinStyle, base.Document);
						if (true)
						{
						}
						num2 = 0;
						continue;
					case 2:
						if (builtinStyle != BuiltinStyle.MacroText)
						{
							num2 = 6;
							continue;
						}
						goto IL_01AA;
					case 3:
						(style as ParagraphStyle).StyleId = 4094;
						num2 = 8;
						continue;
					case 4:
						goto IL_013C;
					case 5:
						(style as ParagraphStyle).ApplyBaseStyle(ClipboardData.b("⍬nͰṲᑴ᭶", num));
						num2 = 4;
						continue;
					case 6:
						num2 = 7;
						continue;
					case 7:
						if (builtinStyle != BuiltinStyle.CommentSubject)
						{
							num2 = 5;
							continue;
						}
						goto IL_01AA;
					case 8:
						goto IL_0089;
					case 9:
						goto IL_0084;
					case 10:
						if (style == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_01AA;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							if (flag)
							{
								num2 = 9;
								continue;
							}
							string text = Style.ᜁ(builtinStyle);
							style = base.Document.Styles.FindByName(text, StyleType.ParagraphStyle) as IParagraphStyle;
							num2 = 10;
							continue;
						}
						}
						break;
					}
					break;
					IL_0089:
					base.Document.Styles.Add(style);
					num2 = 2;
				}
			}
			IL_0084:
			this.ᜀ(builtinStyle);
			return;
			IL_013C:
			IL_01AA:
			this.ᜀ(style as ParagraphStyle);
			this.ᜀ(style as Style);
		}

		// Token: 0x0600413D RID: 16701 RVA: 0x003DA24C File Offset: 0x003D924C
		private new void ᜀ(Style A_0)
		{
			int num = 9;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009D;
				case 1:
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EF;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 4:
					if (A_0.NextStyle == string.Empty)
					{
						num2 = 6;
						continue;
					}
					return;
				case 5:
					if (A_0.Name != ClipboardData.b("ⅮṰ卲♴ݶᡸ\u187aᑼᅾ\ue680", num))
					{
						num2 = 0;
						continue;
					}
					goto IL_00EF;
				case 6:
					goto IL_0108;
				case 7:
					num2 = 5;
					continue;
				case 8:
					if (!A_0.Name.Contains(ClipboardData.b("⍮ᡰrŴ", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_00EF;
				}
				if (A_0.NextStyle != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0108;
				IL_00EF:
				A_0.NextStyle = A_0.Name;
				num2 = 1;
				continue;
				IL_0108:
				num2 = 8;
			}
			IL_009D:
			if (true)
			{
			}
			A_0.NextStyle = ClipboardData.b("ⅮṰŲᡴᙶᕸ", num);
		}

		// Token: 0x0600413E RID: 16702 RVA: 0x003DA398 File Offset: 0x003D9398
		public ParagraphStyle GetStyle()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.m_style as ParagraphStyle;
		}

		// Token: 0x0600413F RID: 16703 RVA: 0x003DA3E0 File Offset: 0x003D93E0
		public void RemoveAbsPosition()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					for (;;)
					{
						this.m_prFormat.RemovePositioning();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_004F;
						}
					}
					IL_004F:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				if (this.m_prFormat == null)
				{
					break;
				}
				num = 0;
			}
		}

		/// <summary>
		/// Appends text to end of document.
		/// </summary>
		/// <param name="text"></param>
		/// <returns></returns>
		// Token: 0x06004140 RID: 16704 RVA: 0x003DA460 File Offset: 0x003D9460
		public TextRange AppendText(string text)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			TextRange textRange = this.ᜀ(ParagraphItemType.TextRange) as TextRange;
			textRange.Text = text;
			return textRange;
		}

		/// <summary>
		/// Appends image to end of paragraph.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06004141 RID: 16705 RVA: 0x003DA4B0 File Offset: 0x003D94B0
		public DocPicture AppendPicture(byte[] imageBytes)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			DocPicture docPicture = (DocPicture)this.ᜀ(ParagraphItemType.Picture);
			docPicture.LoadImage(imageBytes);
			base.Document.HasPicture = true;
			return docPicture;
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x003DA50C File Offset: 0x003D950C
		public Field AppendField(string fieldName, FieldType fieldType)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 40;
				Field field;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (fieldType == FieldType.FieldFormTextInput)
						{
							num2 = 15;
							continue;
						}
						num2 = 21;
						continue;
					case 1:
						if (fieldType == FieldType.FieldFormDropDown)
						{
							num2 = 24;
							continue;
						}
						num2 = 0;
						continue;
					case 2:
						goto IL_0194;
					case 3:
						goto IL_02A6;
					case 4:
						num2 = 9;
						continue;
					case 5:
						if (fieldName.IndexOf(' ') != -1)
						{
							num2 = 36;
							continue;
						}
						goto IL_03C1;
					case 6:
						field = new MergeField(base.Document)
						{
							FieldName = fieldName
						};
						num2 = 7;
						continue;
					case 7:
						goto IL_0447;
					case 8:
						fieldName = fieldName.Replace(ClipboardData.b("䭪", num), string.Empty);
						fieldName = fieldName.Replace(ClipboardData.b("䥪", num), string.Empty);
						fieldName = fieldName.Replace(ClipboardData.b("噪", num), string.Empty);
						num2 = 22;
						continue;
					case 9:
						if (field.Type != FieldType.FieldNext)
						{
							num2 = 41;
							continue;
						}
						goto IL_014A;
					case 10:
						if (field.Type == FieldType.FieldFormula)
						{
							num2 = 8;
							continue;
						}
						goto IL_0208;
					case 11:
						goto IL_0279;
					case 12:
						if (fieldType == FieldType.FieldFormCheckBox)
						{
							num2 = 18;
							continue;
						}
						num2 = 1;
						continue;
					case 13:
						if (fieldType != FieldType.FieldSequence)
						{
							num2 = 17;
							continue;
						}
						goto IL_0279;
					case 14:
						if (fieldType != FieldType.FieldMergeField)
						{
							num2 = 32;
							continue;
						}
						return field;
					case 15:
						goto IL_02FC;
					case 16:
						if (true)
						{
						}
						if (fieldType == FieldType.FieldSequence)
						{
							num2 = 35;
							continue;
						}
						field = new Field(base.Document);
						num2 = 28;
						continue;
					case 17:
					{
						TextRange textRange = new TextRange(base.Document);
						textRange.Text = fieldName;
						this.m_pItemColl.Add(textRange);
						num2 = 37;
						continue;
					}
					case 18:
						goto IL_052E;
					case 19:
						if (fieldType == FieldType.FieldMergeField)
						{
							num2 = 6;
							continue;
						}
						num2 = 16;
						continue;
					case 20:
						if (fieldType == FieldType.FieldDocVariable)
						{
							num2 = 31;
							continue;
						}
						goto IL_04D7;
					case 21:
						if (fieldType == FieldType.FieldIndexEntry)
						{
							num2 = 23;
							continue;
						}
						num2 = 19;
						continue;
					case 22:
						goto IL_0208;
					case 23:
						goto IL_0252;
					case 24:
						goto IL_018F;
					case 25:
					{
						TextRange textRange;
						textRange.CharacterFormat.TextColor = Color.Blue;
						textRange.CharacterFormat.UnderlineStyle = UnderlineStyle.Single;
						num2 = 11;
						continue;
					}
					case 26:
						goto IL_04D7;
					case 27:
						goto IL_014A;
					case 28:
						goto IL_0447;
					case 29:
						if (field.Type != FieldType.FieldMergeField)
						{
							num2 = 4;
							continue;
						}
						goto IL_014A;
					case 30:
						goto IL_0447;
					case 31:
						field.m_formattingString = ClipboardData.b("㝪䝬佮㱰㙲❴ぶ㱸㵺㉼\u2d7e첀슂톄", num);
						num2 = 26;
						continue;
					case 32:
						num2 = 33;
						continue;
					case 33:
						if (fieldType != FieldType.FieldNext)
						{
							num2 = 42;
							continue;
						}
						return field;
					case 34:
						field.m_fieldValue = ClipboardData.b("䥪", num) + fieldName + ClipboardData.b("䥪", num);
						num2 = 2;
						continue;
					case 35:
						field = new SequenceField(base.Document);
						num2 = 30;
						continue;
					case 36:
						num2 = 39;
						continue;
					case 37:
						if (fieldType == FieldType.FieldHyperlink)
						{
							num2 = 25;
							continue;
						}
						goto IL_0279;
					case 38:
						goto IL_00EE;
					case 39:
						if (field.Type != FieldType.FieldIndex)
						{
							num2 = 34;
							continue;
						}
						goto IL_03C1;
					case 41:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_043F;
						default:
							if (false)
							{
							}
							field.Separator = this.ᜀ(FieldMarkType.FieldSeparator);
							num2 = 27;
							continue;
						}
						break;
					case 42:
						num2 = 13;
						continue;
					case 43:
						goto IL_0194;
					}
					if (fieldName == null)
					{
						num2 = 38;
						continue;
					}
					num2 = 12;
					continue;
					IL_014A:
					num2 = 14;
					continue;
					IL_0194:
					num2 = 20;
					continue;
					IL_0208:
					num2 = 5;
					continue;
					IL_0279:
					FieldMark fieldMark = new FieldMark(base.Document, FieldMarkType.FieldEnd);
					this.m_pItemColl.Add(fieldMark);
					field.End = fieldMark;
					num2 = 3;
					continue;
					IL_03C1:
					field.m_fieldValue = fieldName;
					num2 = 43;
					continue;
					IL_0447:
					field.Type = fieldType;
					num2 = 10;
					continue;
					IL_04D7:
					this.m_pItemColl.Add(field);
					num2 = 29;
				}
				IL_00EE:
				throw new ArgumentNullException(ClipboardData.b("൪Ѭ੮ᵰ\u1772㭴ᙶᑸṺ", num));
				IL_018F:
				return this.AppendDropDownFormField(fieldName);
				IL_0252:
				goto IL_043F;
				IL_02A6:
				return field;
				IL_02FC:
				return this.AppendTextFormField(fieldName, fieldName);
				IL_043F:
				return this.ᜁ(fieldName);
				IL_052E:
				return this.ᜀ(fieldName, false);
			}
			}
		}

		/// <summary>
		/// Appends the hyperlink.
		/// </summary>
		/// <param name="link">The link.</param>
		/// <param name="text">The text to display.</param>
		/// <param name="type">The hyperlink type.</param>
		/// <returns></returns>
		// Token: 0x06004143 RID: 16707 RVA: 0x003DAAB4 File Offset: 0x003D9AB4
		public Field AppendHyperlink(string link, string text, HyperlinkType type)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜀ(link, text, null, type);
		}

		/// <summary>
		/// Appends the hyperlink.
		/// </summary>
		/// <param name="link">The link.</param>
		/// <param name="picture">The picture to display.</param>
		/// <param name="type">The type of hyperlink.</param>
		/// <returns></returns>
		// Token: 0x06004144 RID: 16708 RVA: 0x003DAAFC File Offset: 0x003D9AFC
		public Field AppendHyperlink(string link, DocPicture picture, HyperlinkType type)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜀ(link, null, picture, type);
		}

		/// <summary>
		/// Appends start of the bookmark with specified name into paragraph.
		/// </summary>
		// Token: 0x06004145 RID: 16709 RVA: 0x003DAB44 File Offset: 0x003D9B44
		public BookmarkStart AppendBookmarkStart(string name)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			BookmarkStart bookmarkStart = new BookmarkStart(base.Document, name);
			this.Items.Add(bookmarkStart);
			return bookmarkStart;
		}

		/// <summary>
		/// Appends end of the bookmark with specified name into paragraph.
		/// </summary>
		// Token: 0x06004146 RID: 16710 RVA: 0x003DAB9C File Offset: 0x003D9B9C
		public BookmarkEnd AppendBookmarkEnd(string name)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			BookmarkEnd bookmarkEnd = new BookmarkEnd(base.Document, name);
			this.Items.Add(bookmarkEnd);
			return bookmarkEnd;
		}

		/// <summary>
		/// Appends the comment.
		/// </summary>
		/// <param name="text">The string.</param>
		/// <returns>Returns WComment.</returns>
		// Token: 0x06004147 RID: 16711 RVA: 0x003DABF4 File Offset: 0x003D9BF4
		public Comment AppendComment(string text)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			Comment comment = (Comment)this.ᜀ(ParagraphItemType.Comment);
			IParagraph paragraph = comment.Body.AddParagraph();
			paragraph.AppendText(text);
			return comment;
		}

		/// <summary>
		/// Appends the footnote.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <returns>returns the footnotes.</returns>
		// Token: 0x06004148 RID: 16712 RVA: 0x003DAC54 File Offset: 0x003D9C54
		public Footnote AppendFootnote(FootnoteType type)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			Footnote footnote = (Footnote)this.ᜀ(ParagraphItemType.Footnote);
			footnote.FootnoteType = type;
			footnote.ᜂ();
			return footnote;
		}

		/// <summary>
		/// Append Textbox to the end of the paragraph
		/// </summary>
		/// <param name="width">Textbox width</param>
		/// <param name="height">Textbox height</param>
		/// <returns></returns>
		// Token: 0x06004149 RID: 16713 RVA: 0x003DACAC File Offset: 0x003D9CAC
		public TextBox AppendTextBox(float width, float height)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			TextBox textBox = this.ᜀ(ParagraphItemType.TextBox) as TextBox;
			textBox.Format.Width = width;
			textBox.Format.Height = height;
			return textBox;
		}

		/// <summary>
		/// Appends the check box form field.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600414A RID: 16714 RVA: 0x003DAD10 File Offset: 0x003D9D10
		public CheckBoxFormField AppendCheckBox()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜇ();
		}

		/// <summary>
		/// Appends the check box.
		/// </summary>
		/// <param name="checkBoxName">Name of the check box.</param>
		/// <param name="defaultCheckBoxValue">Default checkbox value</param>
		/// <returns></returns>
		// Token: 0x0600414B RID: 16715 RVA: 0x003DAD54 File Offset: 0x003D9D54
		public CheckBoxFormField AppendCheckBox(string checkBoxName, bool defaultCheckBoxValue)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.ᜀ(checkBoxName, defaultCheckBoxValue);
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x003DAD98 File Offset: 0x003D9D98
		internal CheckBoxFormField ᜇ()
		{
			int num = 18;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string text = ClipboardData.b("㭷ቹ\u197bᵽ\ueb7f\udd81", num) + Guid.NewGuid().ToString().Replace(ClipboardData.b("啷", num), ClipboardData.b("❷", num));
			text = text.Substring(0, 20);
			return this.AppendCheckBox(text, false);
		}

		// Token: 0x0600414D RID: 16717 RVA: 0x003DAE38 File Offset: 0x003D9E38
		internal new CheckBoxFormField ᜀ(string A_0, bool A_1)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			CheckBoxFormField checkBoxFormField = base.Document.CreateParagraphItem(ParagraphItemType.CheckBox) as CheckBoxFormField;
			checkBoxFormField.Name = A_0;
			checkBoxFormField.DefaultCheckBoxValue = A_1;
			this.Items.Add(checkBoxFormField);
			return checkBoxFormField;
		}

		/// <summary>
		/// Appends the text form field.
		/// </summary>
		/// <param name="defaultText">The default text. Pass "null" to insert default Word text</param>
		/// <returns></returns>
		// Token: 0x0600414E RID: 16718 RVA: 0x003DAEA4 File Offset: 0x003D9EA4
		public TextFormField AppendTextFormField(string defaultText)
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string text = ClipboardData.b("㩭ᕯ\u0a71s⥵", num) + Guid.NewGuid().ToString().Replace(ClipboardData.b("䍭", num), ClipboardData.b("ㅭ", num));
			text = text.Substring(0, 20);
			return this.AppendTextFormField(text, defaultText);
		}

		/// <summary>
		/// Appends the text form field.
		/// </summary>
		/// <param name="formFieldName">Name of the form field.</param>
		/// <param name="defaultText">The default text. Pass "null" to insert default Word text</param>
		/// <returns></returns>
		// Token: 0x0600414F RID: 16719 RVA: 0x003DAF44 File Offset: 0x003D9F44
		public TextFormField AppendTextFormField(string formFieldName, string defaultText)
		{
			int num = 13;
			TextFormField textFormField;
			for (;;)
			{
				IL_0021:
				textFormField = base.Document.CreateParagraphItem(ParagraphItemType.TextFormField) as TextFormField;
				textFormField.Name = formFieldName;
				for (;;)
				{
					IL_003A:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003A;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								textFormField.DefaultText = ClipboardData.b("煒睔畖筘祚", num);
								num2 = 2;
								continue;
							}
							break;
						case 1:
							if (defaultText == null)
							{
								num2 = 0;
								continue;
							}
							textFormField.DefaultText = defaultText;
							num2 = 3;
							continue;
						case 2:
							goto IL_00B0;
						case 3:
							goto IL_008F;
						}
						goto IL_0021;
					}
				}
			}
			IL_008F:
			IL_00B0:
			this.Items.Add(textFormField);
			return textFormField;
		}

		/// <summary>
		/// Appends the drop down form field.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06004150 RID: 16720 RVA: 0x003DB014 File Offset: 0x003DA014
		public DropDownFormField AppendDropDownFormField()
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string text = ClipboardData.b("Ⱨᡩ\u036bṭ⽯", num) + Guid.NewGuid().ToString().Replace(ClipboardData.b("䕧", num), ClipboardData.b("㝧", num));
			text = text.Substring(0, 20);
			return this.AppendDropDownFormField(text);
		}

		/// <summary>
		/// Appends the drop down form field.
		/// </summary>
		/// <param name="dropDropDownName">Name of the drop drop down.</param>
		/// <returns></returns>
		// Token: 0x06004151 RID: 16721 RVA: 0x003DB0B4 File Offset: 0x003DA0B4
		public DropDownFormField AppendDropDownFormField(string dropDropDownName)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			DropDownFormField dropDownFormField = base.Document.CreateParagraphItem(ParagraphItemType.DropDownFormField) as DropDownFormField;
			dropDownFormField.Name = dropDropDownName;
			this.Items.Add(dropDownFormField);
			return dropDownFormField;
		}

		/// <summary>
		/// Appends special symbol to end of paragraph.
		/// </summary>
		/// <param name="characterCode">The character code.</param>
		/// <returns></returns>
		// Token: 0x06004152 RID: 16722 RVA: 0x003DB118 File Offset: 0x003DA118
		public Symbol AppendSymbol(byte characterCode)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			Symbol symbol = (Symbol)this.ᜀ(ParagraphItemType.Symbol);
			symbol.CharacterCode = characterCode;
			return symbol;
		}

		/// <summary>
		/// Appends break to end of paragraph.
		/// </summary>
		// Token: 0x06004153 RID: 16723 RVA: 0x003DB16C File Offset: 0x003DA16C
		public Break AppendBreak(BreakType breakType)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			Break @break = new Break(base.Document, breakType);
			this.Items.Add(@break);
			return @break;
		}

		/// <summary>
		/// Appends the table of content.
		/// </summary>
		/// <param name="lowerLevel">The starting heading level of the table of content.</param>
		/// <param name="upperLevel">The ending heading level of the table of content.</param>
		/// <returns></returns>
		// Token: 0x06004154 RID: 16724 RVA: 0x003DB1C4 File Offset: 0x003DA1C4
		public TableOfContent AppendTOC(int lowerLevel, int upperLevel)
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			TableOfContent tableOfContent = this.ᜀ(ParagraphItemType.TOC) as TableOfContent;
			tableOfContent.LowerHeadingLevel = lowerLevel;
			tableOfContent.UpperHeadingLevel = upperLevel;
			this.ᜀ(FieldMarkType.FieldSeparator);
			this.AppendText(ClipboardData.b("㩭㽯ㅱ", num));
			this.ᜀ(FieldMarkType.FieldEnd);
			base.Document.TOC = tableOfContent;
			return tableOfContent;
		}

		/// <summary>
		/// Appends the picture
		/// </summary>
		/// <param name="image">The image</param>
		/// <returns></returns>
		// Token: 0x06004155 RID: 16725 RVA: 0x003DB258 File Offset: 0x003DA258
		public DocPicture AppendPicture(Image image)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			DocPicture docPicture = this.ᜀ(ParagraphItemType.Picture) as DocPicture;
			docPicture.LoadImage(image);
			base.Document.HasPicture = true;
			return docPicture;
		}

		/// <summary>
		/// Appends the HTML.
		/// </summary>
		/// <param name="html">The HTML.</param>
		// Token: 0x06004156 RID: 16726 RVA: 0x003DB2B4 File Offset: 0x003DA2B4
		public void AppendHTML(string html)
		{
			int num = 8;
			spr\u2477 spr_u;
			for (;;)
			{
				string text = html.ToLower();
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!text.StartsWith(ClipboardData.b("剭兯ᙱ\u1b73ᕵ౷\u0379౻᭽", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_006F;
					case 1:
						goto IL_006F;
					case 2:
						num2 = 0;
						continue;
					case 3:
						if (!text.StartsWith(ClipboardData.b("剭佯\u0a71ᥳ\u1a75", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_006F;
					case 4:
						if (this.IsStyleApplied)
						{
							num2 = 9;
							continue;
						}
						goto IL_01BD;
					case 5:
						goto IL_0189;
					case 6:
						if (!text.StartsWith(ClipboardData.b("剭ቯᵱ\u1073\u0f75", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_006F;
					case 7:
						num2 = 6;
						continue;
					case 8:
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0189;
						default:
							goto IL_00B3;
						}
						break;
					case 10:
						if (!text.StartsWith(ClipboardData.b("剭ᡯٱᥳ\u1a75", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_006F;
					}
					break;
					IL_006F:
					spr_u = sprᴈ.ᜀ();
					num2 = 4;
					continue;
					IL_0189:
					html = ClipboardData.b("剭ᡯٱᥳ\u1a75䙷䙹ᑻ᭽\ue17f\ue681몃명ﲇ\ue389\uf88b\ue28d\uf58f붑ꪓꪕ랗\uf299鍊ﾝ쒟鲡颣쒥잧캩햫邭", num) + html + ClipboardData.b("剭彯\u1071\u1b73ትŷ䑹䁻兽\ue87f\uf681\ue983\uea85뚇", num);
					num2 = 1;
				}
			}
			IL_00B3:
			if (false)
			{
			}
			spr_u.ᜀ(base.OwnerTextBody, html, base.ឯ(), this.Items.Count, this.ParaStyle, this.ListFormat.CurrentListStyle);
			return;
			IL_01BD:
			spr_u.ᜀ(base.OwnerTextBody, html, base.ឯ(), this.Items.Count, null, this.ListFormat.CurrentListStyle);
		}

		/// <summary>
		/// Appends the OLE object.
		/// </summary>
		/// <param name="oleStorage">The OLE object (file) stream.</param>
		/// <param name="olePicture">The OLE picture.</param>
		/// <param name="type">The type of OLE object.</param>
		/// <returns></returns>
		// Token: 0x06004157 RID: 16727 RVA: 0x003DB4A8 File Offset: 0x003DA4A8
		public DocOleObject AppendOleObject(Stream oleStream, DocPicture olePicture, OleObjectType type)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				DocOleObject docOleObject;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						try
						{
							string tempFileName;
							File.Delete(tempFileName);
							return docOleObject;
						}
						catch (Exception)
						{
							return docOleObject;
						}
						goto IL_00F1;
					case 2:
						goto IL_00F1;
					case 3:
						if (oleStream.Length == 0L)
						{
							num2 = 7;
							continue;
						}
						num2 = 4;
						continue;
					case 4:
					{
						if (type == OleObjectType.Package)
						{
							num2 = 6;
							continue;
						}
						oleStream.Position = 0L;
						string tempFileName = Path.GetTempFileName();
						FileStream fileStream = new FileStream(tempFileName, FileMode.OpenOrCreate);
						num2 = 5;
						continue;
					}
					case 5:
					{
						try
						{
							byte[] array = new byte[oleStream.Length];
							oleStream.Read(array, 0, array.Length);
							FileStream fileStream;
							fileStream.Write(array, 0, array.Length);
							goto IL_0065;
						}
						finally
						{
							num2 = 2;
							for (;;)
							{
								FileStream fileStream;
								switch (num2)
								{
								case 0:
									((IDisposable)fileStream).Dispose();
									num2 = 1;
									continue;
								case 1:
									goto IL_00DB;
								}
								if (fileStream == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_00DB:;
						}
						goto IL_00DE;
						IL_0065:
						string tempFileName;
						docOleObject = this.AppendOleObject(tempFileName, olePicture, type);
						num2 = 0;
						continue;
					}
					case 6:
						goto IL_0146;
					case 7:
						goto IL_0113;
					}
					if (true)
					{
					}
					if (oleStream != null)
					{
						num2 = 2;
						continue;
					}
					break;
					IL_00F1:
					num2 = 3;
				}
				IL_00DE:
				return null;
				IL_0113:
				goto IL_00DE;
				IL_0146:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0113;
				default:
					if (false)
					{
					}
					throw new ArgumentException(ClipboardData.b("⡷ᙹ\u197bώ\uf37f\ue781ꒃ\uf385ﮇ\uef89겋쾍\ue08f\ue291\uf193\uf895ﲗ햙\uf09bﮝ\uef9f삡캣쎥쮧\udea9蒫ﶭ쒯삱톳ힵ햷骹펻튽ꖿ釁냃듅귇ꯉꇋ\ue2cd\uf0cf雑믓뗕裗동뿛ꫝ闟郡臣웥蟧蛩觫뻭駯釱胳菵諷鿹탻\udefd珿瘁瘃漅昇洉Ⰻ栍礏縑焓匕怗渙礛瀝匟䬡䬣䠥ħ\u0a29䄫䬭䐯娱嬳刵ᘷᨹ᰻渽ℿ⅁⽃❅⽇⽉汋㩍⥏≑ㅓ癕ㅗ⥙籛㝝\u0e5fᑡգ\u0a65ŧ\u0e69䱫ݭṯ剱sṵᅷॹ屻ᵽ\uef7f\uec81\uf083\ue385\uf087ﺉꊋ", num));
				}
				return docOleObject;
			}
			}
		}

		/// <summary>
		/// Appends the OLE object into paragraph.
		/// </summary>
		/// <param name="oleBytes">The OLE object (file) bytes.</param>
		/// <param name="olePicture">The OLE picture.</param>
		/// <param name="type">The type of OLE object.</param>
		/// <returns></returns>
		// Token: 0x06004158 RID: 16728 RVA: 0x003DB668 File Offset: 0x003DA668
		public DocOleObject AppendOleObject(byte[] oleBytes, DocPicture olePicture, OleObjectType type)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0053;
				case 2:
					if (oleBytes.Length == 0)
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				case 3:
					num2 = 2;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						goto IL_008C;
					}
					break;
				case 5:
					goto IL_0046;
				}
				if (oleBytes != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0055;
				IL_0046:
				if (type != OleObjectType.Package)
				{
					goto IL_00A8;
				}
				num2 = 1;
			}
			IL_0053:
			throw new ArgumentException(ClipboardData.b("㙥ѧཀྵ൫ᵭᕯ剱ųյᵷ婹㵻\u0e7d\uf07f\ue781\uea83\ue285잇\ue689\ue98b속\uf28f\uf891\uf193\uf595\uec97늙ﺛ\ue79d풟잡ﾣﮥ袧얩삫쮭\uf2af쮱삳펵쮷隹鲻諾꾿ꇁ铃꿅ꯇ뻉맋볍뗏\uf2d1믓뫕뷗諙뗛뷝铟韡難菥쓧쫩鿫髭苯鯱髳釵\ud8f7鳹闻鋽旿䜁簃爅洇搉缋服缏簑㴓㘕甗缙栛瘝伟䘡ਣإ\u0827稩䴫䴭嬯匱匳匵ᠷ丹䔻丽┿扁ⵃ㕅桇⍉≋㡍ㅏ㹑㵓㉕硗㍙㉛繝ᑟ\u0a61\u0d63ᕥ䡧३\u036bmѯ\u1771\u0c73ɵ噷", num));
			IL_0055:
			return null;
			IL_008C:
			if (false)
			{
			}
			goto IL_0055;
			IL_00A8:
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream(oleBytes);
			return this.AppendOleObject(memoryStream, olePicture, type);
		}

		/// <summary>
		/// Appends the OLE object into paragraph.
		/// </summary>
		/// <param name="pathToFile">The path to file.</param>
		/// <param name="olePicture">The OLE picture.</param>
		/// <param name="type">The type of OLE object.</param>
		/// <returns></returns>
		// Token: 0x06004159 RID: 16729 RVA: 0x003DB738 File Offset: 0x003DA738
		public DocOleObject AppendOleObject(string pathToFile, DocPicture olePicture, OleObjectType type)
		{
			DocOleObject docOleObject;
			for (;;)
			{
				docOleObject = new DocOleObject(this.m_doc);
				this.Items.Add(docOleObject);
				docOleObject.ᜀ(olePicture);
				docOleObject.ᜀ(OleLinkType.Embed);
				docOleObject.ObjectType = spr\u20F5.ᜀ(type, false);
				docOleObject.OleObjectType = type;
				docOleObject.ᜂ(pathToFile);
				docOleObject.Field.Type = FieldType.FieldEmbed;
				FieldMark fieldMark = new FieldMark(this.m_doc);
				fieldMark.Type = FieldMarkType.FieldSeparator;
				fieldMark.CharacterFormat.CharacterProps.ᜄ(int.Parse(docOleObject.OleStorageName));
				fieldMark.CharacterFormat.CharacterProps.ᜋ(true);
				this.Items.Add(fieldMark);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (olePicture.Owner != null)
						{
							num = 2;
							continue;
						}
						goto IL_0117;
					case 1:
						goto IL_0115;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0115;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							olePicture = olePicture.Clone() as DocPicture;
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0115:
			IL_0117:
			this.Items.Add(olePicture);
			this.ᜀ(FieldMarkType.FieldEnd);
			return docOleObject;
		}

		/// <summary>
		/// Appends the OLE object.
		/// </summary>
		/// <param name="pathToFile">The path to file.</param>
		/// <param name="olePicture">The OLE picture.</param>
		/// <returns></returns>
		// Token: 0x0600415A RID: 16730 RVA: 0x003DB874 File Offset: 0x003DA874
		public DocOleObject AppendOleObject(string pathToFile, DocPicture olePicture)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.AppendOleObject(pathToFile, olePicture, OleObjectType.Package);
		}

		/// <summary>
		/// Appends the OLE object into paragraph.
		/// </summary>
		/// <param name="oleStorage">The OLE storage.</param>
		/// <param name="olePicture">The OLE picture.</param>
		/// <param name="oleLinkType">The type of OLE object link type.</param>
		/// <param name="oleLinkType"></param>
		/// <returns></returns>
		// Token: 0x0600415B RID: 16731 RVA: 0x003DB8BC File Offset: 0x003DA8BC
		public DocOleObject AppendOleObject(Stream oleStream, DocPicture olePicture, OleLinkType oleLinkType)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				DocOleObject docOleObject;
				for (;;)
				{
					for (;;)
					{
						docOleObject = this.ᜀ(ParagraphItemType.OleObject) as DocOleObject;
						docOleObject.ᜀ(olePicture);
						docOleObject.ᜀ(oleLinkType);
						int num2 = -1;
						int num3 = 0;
						for (;;)
						{
							FieldMark fieldMark;
							switch (num3)
							{
							case 0:
								try
								{
									oleStream.Position = 0L;
									sprᤘ sprᤘ = new sprᤘ(oleStream);
									string text = sprᤘ.\u1717()[0].Replace(ClipboardData.b("\u2e70", num), string.Empty);
									num2 = int.Parse(text);
									docOleObject.OleStorageName = text;
									sprᤘ.Close();
									sprᤘ.Dispose();
									goto IL_01FE;
								}
								catch
								{
									docOleObject.ᜀ(oleStream);
									goto IL_01FE;
								}
								goto IL_018F;
								IL_01FE:
								num3 = 2;
								continue;
							case 1:
								goto IL_01E1;
							case 2:
								if (oleLinkType == OleLinkType.Embed)
								{
									num3 = 7;
									continue;
								}
								docOleObject.Field.Type = FieldType.FieldLink;
								num3 = 10;
								continue;
							case 3:
								if (olePicture.Owner != null)
								{
									num3 = 9;
									continue;
								}
								goto IL_021E;
							case 4:
								if (num2 != -1)
								{
									num3 = 8;
									continue;
								}
								goto IL_0103;
							case 5:
								goto IL_0103;
							case 6:
								goto IL_018F;
							case 7:
								docOleObject.Field.Type = FieldType.FieldEmbed;
								num3 = 6;
								continue;
							case 8:
								fieldMark.CharacterFormat.CharacterProps.ᜄ(num2);
								fieldMark.CharacterFormat.CharacterProps.ᜋ(true);
								spr\u1C2D.ᜀ(oleStream, num2, this.m_doc);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									num3 = 5;
									continue;
								}
								break;
							case 9:
								olePicture = olePicture.Clone() as DocPicture;
								num3 = 1;
								continue;
							case 10:
								goto IL_018F;
							}
							break;
							IL_0103:
							this.Items.Add(fieldMark);
							num3 = 3;
							continue;
							IL_018F:
							fieldMark = new FieldMark(this.m_doc);
							fieldMark.Type = FieldMarkType.FieldSeparator;
							num3 = 4;
						}
					}
				}
				IL_01E1:
				IL_021E:
				this.Items.Add(olePicture);
				this.ᜀ(FieldMarkType.FieldEnd);
				return docOleObject;
			}
			}
		}

		/// <summary>
		/// Appends the OLE object.
		/// </summary>
		/// <param name="oleBytes">The OLE bytes.</param>
		/// <param name="olePicture">The OLE picture.</param>
		/// <param name="oleLinkType">Type of the OLE link.</param>
		/// <returns></returns>
		// Token: 0x0600415C RID: 16732 RVA: 0x003DBB10 File Offset: 0x003DAB10
		public DocOleObject AppendOleObject(byte[] oleBytes, DocPicture olePicture, OleLinkType oleLinkType)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			MemoryStream memoryStream = new MemoryStream(oleBytes);
			return this.AppendOleObject(memoryStream, olePicture, oleLinkType);
		}

		/// <summary>
		/// Appends the package OLE object (ole object without specified type).
		/// </summary>
		/// <param name="oleBytes">The OLE object bytes.</param>
		/// <param name="olePicture">The OLE picture.</param>
		/// <param name="fileExtension">The file extension.</param>
		/// <returns></returns>
		// Token: 0x0600415D RID: 16733 RVA: 0x003DBB5C File Offset: 0x003DAB5C
		public DocOleObject AppendOleObject(byte[] oleBytes, DocPicture olePicture, string fileExtension)
		{
			int num = 13;
			DocOleObject docOleObject;
			for (;;)
			{
				docOleObject = new DocOleObject(this.m_doc);
				this.Items.Add(docOleObject);
				docOleObject.ᜀ(olePicture);
				docOleObject.ᜀ(OleLinkType.Embed);
				docOleObject.ObjectType = spr\u20F5.ᜀ(OleObjectType.Package, false);
				docOleObject.OleObjectType = OleObjectType.Package;
				string text = ClipboardData.b("⍲ᑴᑶቸ\u1a7a\u1a7c\u1a7e꾀", num) + fileExtension.Replace(ClipboardData.b("嵲", num), string.Empty);
				docOleObject.ᜀ(oleBytes, text);
				docOleObject.Field.Type = FieldType.FieldEmbed;
				FieldMark fieldMark = new FieldMark(this.m_doc);
				fieldMark.Type = FieldMarkType.FieldSeparator;
				fieldMark.CharacterFormat.CharacterProps.ᜄ(int.Parse(docOleObject.OleStorageName));
				fieldMark.CharacterFormat.CharacterProps.ᜋ(true);
				this.Items.Add(fieldMark);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (olePicture.Owner != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0150;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0146;
						default:
							if (false)
							{
							}
							olePicture = olePicture.Clone() as DocPicture;
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0146;
					}
					break;
				}
			}
			IL_0146:
			if (true)
			{
			}
			IL_0150:
			this.Items.Add(olePicture);
			this.ᜀ(FieldMarkType.FieldEnd);
			return docOleObject;
		}

		/// <summary>
		/// Appends the package OLE object (ole object without specified type).
		/// </summary>
		/// <param name="oleStream">The OLE file stream.</param>
		/// <param name="olePicture">The OLE picture.</param>
		/// <param name="fileExtension">The file extension.</param>
		/// <returns></returns>
		// Token: 0x0600415E RID: 16734 RVA: 0x003DBCD0 File Offset: 0x003DACD0
		public DocOleObject AppendOleObject(Stream oleStream, DocPicture olePicture, string fileExtension)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			oleStream.Position = 0L;
			byte[] array = new byte[oleStream.Length];
			oleStream.Read(array, 0, array.Length);
			return this.AppendOleObject(array, olePicture, fileExtension);
		}

		// Token: 0x0600415F RID: 16735 RVA: 0x003DBD38 File Offset: 0x003DAD38
		internal new FieldMark ᜀ(FieldMarkType A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			FieldMark fieldMark = (FieldMark)this.ᜀ(ParagraphItemType.FieldMark);
			fieldMark.Type = A_0;
			return fieldMark;
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x003DBD88 File Offset: 0x003DAD88
		internal Break ᜃ(string A_0)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			Break @break = new Break(base.Document, BreakType.LineBreak);
			@break.TextRange.Text = A_0;
			this.Items.Add(@break);
			return @break;
		}

		// Token: 0x06004161 RID: 16737 RVA: 0x003DBDEC File Offset: 0x003DADEC
		internal new Field ᜀ(string A_0, string A_1, DocPicture A_2, HyperlinkType A_3)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				Field field;
				for (;;)
				{
					field = new Field(base.Document);
					field.Type = FieldType.FieldHyperlink;
					this.Items.Add(field);
					this.ᜀ(FieldMarkType.FieldSeparator);
					int num2 = 5;
					for (;;)
					{
						Hyperlink hyperlink;
						switch (num2)
						{
						case 0:
							hyperlink.FilePath = A_0;
							num2 = 13;
							continue;
						case 1:
							goto IL_0238;
						case 2:
							return field;
						case 3:
						{
							ITextRange textRange = this.AppendText(A_1);
							textRange.CharacterFormat.TextColor = Color.Blue;
							textRange.CharacterFormat.UnderlineStyle = UnderlineStyle.Single;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E8;
							default:
								if (false)
								{
								}
								num2 = 11;
								continue;
							}
							break;
						}
						case 4:
							this.Items.Add(A_2);
							num2 = 8;
							continue;
						case 5:
							if (A_1 != null)
							{
								num2 = 3;
								continue;
							}
							num2 = 15;
							continue;
						case 6:
							hyperlink.BookmarkName = A_0;
							num2 = 2;
							continue;
						case 7:
							return field;
						case 8:
							goto IL_01CA;
						case 9:
							if (A_3 == HyperlinkType.EMailLink)
							{
								goto IL_00E8;
							}
							num2 = 16;
							continue;
						case 10:
							if (true)
							{
							}
							num2 = 9;
							continue;
						case 11:
							goto IL_01CA;
						case 12:
							goto IL_01CA;
						case 13:
							return field;
						case 14:
							if (hyperlink.Type == HyperlinkType.FileLink)
							{
								num2 = 0;
								continue;
							}
							return field;
						case 15:
							if (A_2 != null)
							{
								num2 = 4;
								continue;
							}
							this.AppendText(ClipboardData.b("\u2e65ᅧ\u1a69५ᱭᱯ\u1b71\u1a73ᵵ", num));
							num2 = 12;
							continue;
						case 16:
							if (hyperlink.Type == HyperlinkType.Bookmark)
							{
								num2 = 6;
								continue;
							}
							num2 = 14;
							continue;
						case 17:
							if (A_3 != HyperlinkType.WebLink)
							{
								num2 = 10;
								continue;
							}
							goto IL_0238;
						}
						break;
						IL_00E8:
						num2 = 1;
						continue;
						IL_01CA:
						FieldMark fieldMark = new FieldMark(base.Document, FieldMarkType.FieldEnd);
						this.Items.Add(fieldMark);
						hyperlink = new Hyperlink(field);
						hyperlink.Type = A_3;
						num2 = 17;
						continue;
						IL_0238:
						hyperlink.Uri = A_0;
						num2 = 7;
					}
				}
				return field;
			}
			}
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x003DC070 File Offset: 0x003DB070
		internal new IPicture ᜀ(byte[] A_0, bool A_1, bool A_2)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			DocPicture docPicture = this.ᜀ(ParagraphItemType.Picture) as DocPicture;
			HMACSHA1 hmacsha = new HMACSHA1();
			byte[] array = hmacsha.ComputeHash(A_0);
			docPicture.ᜀ(A_0, array, A_1, A_2);
			base.Document.HasPicture = true;
			return docPicture;
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x003DC0E0 File Offset: 0x003DB0E0
		internal new void ᜀ(DocPicture A_0, sprᠾ A_1)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			A_0.ᜀ(A_1);
			base.Document.HasPicture = true;
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x003DC130 File Offset: 0x003DB130
		internal Field ᜁ(string A_0)
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			Field field = new Field(base.Document);
			field.Type = FieldType.FieldIndexEntry;
			field.m_formattingString = ClipboardData.b("學", num) + A_0 + ClipboardData.b("學", num);
			field.CharacterFormat.FieldVanishComplex = 129;
			this.Items.Add(field);
			FieldMark fieldMark = this.ᜀ(FieldMarkType.FieldEnd);
			fieldMark.CharacterFormat.FieldVanishComplex = 129;
			return field;
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x003DC1E8 File Offset: 0x003DB1E8
		public override TextSelection Find(Regex pattern)
		{
			int num = 19;
			int num2 = 1;
			List<TextSelection> list;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (list.Count <= 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_00A8;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					goto IL_0067;
				case 3:
					goto IL_0092;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0094;
				default:
					if (false)
					{
					}
					if (spr\u1AB5.ᜀ(pattern))
					{
						num2 = 2;
					}
					else
					{
						list = spr\u25C5.ᜀ().ᜀ(this, pattern, true);
						num2 = 0;
					}
					break;
				}
			}
			IL_0067:
			goto IL_0094;
			IL_0092:
			return null;
			IL_0094:
			throw new ArgumentException(ClipboardData.b("⩸Ṻᱼൾ\ue280\ueb82ꖄ\uf486ﶈ力\ue48c\ue18e\uf690뎒\uf694\uf696\uf798\uf59a\uf29c\ueb9e膠솢삤螦첨욪\uddac\udbae좰", num));
			IL_00A8:
			return list[0];
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x003DC2A4 File Offset: 0x003DB2A4
		public TextSelection Find(string given, bool caseSensitive, bool wholeWord)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			Regex regex = spr\u1AB5.ᜀ(given, caseSensitive, wholeWord);
			return this.Find(regex);
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x003DC2F0 File Offset: 0x003DB2F0
		public override int Replace(Regex pattern, string replace)
		{
			int num = 3;
			if (!spr\u1AB5.ᜀ(pattern))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					spr\u21D6 spr_u21D = spr\u21D6.ᜀ();
					return spr_u21D.ᜁ(this, pattern, replace);
				}
				}
			}
			throw new ArgumentException(ClipboardData.b("㩨\u0e6a౬ᵮተ\u1b72啴Ѷ൸ॺᑼᅾ\ue680ꎂ\ue684\ue686\ue788\ue58a\ue28cﮎ놐\uf192\uf094랖ﲘ\uf69a\ued9c\ueb9e\ud8a0", num));
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x003DC364 File Offset: 0x003DB364
		public override int Replace(string given, string replace, bool caseSensitive, bool wholeWord)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			Regex regex = spr\u1AB5.ᜀ(given, caseSensitive, wholeWord);
			return this.Replace(regex, replace);
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x003DC3B4 File Offset: 0x003DB3B4
		public override int Replace(Regex pattern, TextSelection textSelection)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.Replace(pattern, textSelection, false);
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x003DC3F8 File Offset: 0x003DB3F8
		public override int Replace(Regex pattern, TextSelection textSelection, bool saveFormatting)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				spr\u226E spr_u226E;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u226E != null)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						return 0;
					case 1:
					{
						List<TextSelection>.Enumerator enumerator = spr_u226E.GetEnumerator();
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_006B;
					case 3:
						goto IL_004E;
					}
					if (spr\u1AB5.ᜀ(pattern))
					{
						num2 = 3;
					}
					else
					{
						textSelection.ᜂ();
						spr_u226E = this.FindAll(pattern);
						num2 = 0;
					}
				}
				IL_004E:
				throw new ArgumentException(ClipboardData.b("\u2072\u1074ᙶ\u0b78\u187aᕼ彾\uf280\uf782\uf784\uee86\ue788\uec8a권\uec8e\uf090ﶒﮔ\uf896\ued98뮚ﾜ爵膠욢좤\ud7a6\udda8튪", num));
				IL_006B:
				try
				{
					num2 = 7;
					for (;;)
					{
						List<TextSelection>.Enumerator enumerator;
						TextSelection textSelection2;
						CharacterFormat characterFormat;
						switch (num2)
						{
						case 0:
							goto IL_01CA;
						case 1:
							if (!enumerator.MoveNext())
							{
								num2 = 2;
								continue;
							}
							goto IL_012E;
						case 2:
							num2 = 0;
							continue;
						case 3:
							if (saveFormatting)
							{
								num2 = 4;
								continue;
							}
							goto IL_0173;
						case 4:
							characterFormat = textSelection2.StartTextRange.CharacterFormat;
							num2 = 9;
							continue;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_012E;
							default:
								if (false)
								{
								}
								if (textSelection2.StartTextRange != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_0173;
							}
							break;
						case 8:
							num2 = 3;
							continue;
						case 9:
							goto IL_0173;
						}
						IL_00F7:
						num2 = 1;
						continue;
						goto IL_00F7;
						IL_012E:
						textSelection2 = enumerator.Current;
						characterFormat = null;
						num2 = 6;
						continue;
						IL_0173:
						int num3 = textSelection2.ᜄ();
						Paragraph paragraph = textSelection2.OwnerParagraph;
						textSelection.ᜀ(paragraph, num3, saveFormatting, characterFormat);
						num2 = 5;
					}
					IL_01CA:
					goto IL_0081;
				}
				finally
				{
					List<TextSelection>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return 0;
				IL_0081:
				return spr_u226E.Count;
			}
			}
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x003DC600 File Offset: 0x003DB600
		public int Replace(string given, TextSelection textSelection, bool caseSensitive, bool wholeWord)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			Regex regex = spr\u1AB5.ᜀ(given, caseSensitive, wholeWord);
			return this.Replace(regex, textSelection, false);
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x003DC650 File Offset: 0x003DB650
		public int Replace(string given, TextSelection textSelection, bool caseSensitive, bool wholeWord, bool saveFormatting)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			Regex regex = spr\u1AB5.ᜀ(given, caseSensitive, wholeWord);
			return this.Replace(regex, textSelection, saveFormatting);
		}

		// Token: 0x0600416D RID: 16749 RVA: 0x003DC6A0 File Offset: 0x003DB6A0
		internal new int ᜀ(string A_0, string A_1, bool A_2, bool A_3)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			Regex regex = spr\u1AB5.ᜀ(A_0, A_2, A_3);
			return this.ᜀ(regex, A_1);
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x003DC6F0 File Offset: 0x003DB6F0
		internal new int ᜀ(Regex A_0, string A_1)
		{
			int num = 4;
			if (true)
			{
			}
			if (!spr\u1AB5.ᜀ(A_0))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					spr\u21D6 spr_u21D = spr\u21D6.ᜀ();
					bool replaceFirst = base.Document.ReplaceFirst;
					base.Document.ReplaceFirst = true;
					int num2 = spr_u21D.ᜁ(this, A_0, A_1);
					base.Document.ReplaceFirst = replaceFirst;
					return num2;
				}
				}
			}
			throw new ArgumentException(ClipboardData.b("㥩५\u0f6dɯᅱᱳ噵୷\u0e79\u0e7b\u177d\uee7f\ue581ꒃ\ue585\ue987\ue489\ue28b\ue18d\ue48f늑\uf693\uf395뢗ﾙ\uf19b\uee9d풟\udba1", num));
		}

		/// <summary>
		/// Inserts the section break.
		/// </summary>
		// Token: 0x0600416F RID: 16751 RVA: 0x003DC788 File Offset: 0x003DB788
		public Section InsertSectionBreak()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.InsertSectionBreak(SectionBreakType.NewPage);
		}

		/// <summary>
		/// Inserts the section break.
		/// </summary>
		/// <param name="breakType">Type of the break.</param>
		// Token: 0x06004170 RID: 16752 RVA: 0x003DC7CC File Offset: 0x003DB7CC
		public Section InsertSectionBreak(SectionBreakType breakType)
		{
			int num = 8;
			switch (0)
			{
			default:
				for (;;)
				{
					Section section = this.ᜅ();
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (this.ᜈ.Owner is HeaderFooter)
							{
								num2 = 2;
								continue;
							}
							int num3 = section.ឯ();
							Section section2 = section.ᜂ();
							base.Document.Sections.Insert(num3 + 1, section2);
							section2.BreakCode = breakType;
							int num4 = this.ᜈ.ឯ();
							int count = section.Body.Items.Count;
							int num5 = num4 + 1;
							num2 = 7;
							continue;
						}
						case 1:
							goto IL_005F;
						case 2:
							goto IL_014E;
						case 3:
							if (section == null)
							{
								num2 = 1;
								continue;
							}
							num2 = 0;
							continue;
						case 4:
						{
							Section section2;
							return section2;
						}
						case 5:
						{
							int count;
							int num5;
							if (num5 >= count)
							{
								num2 = 4;
								continue;
							}
							Section section2;
							int num4;
							section2.Body.Items.Insert(section2.Body.Items.Count, section.Body.Items[num4 + 1]);
							num5++;
							num2 = 6;
							continue;
						}
						case 6:
							goto IL_00E2;
						case 7:
							goto IL_00E2;
						}
						break;
						IL_00E2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A8;
						default:
							if (false)
							{
							}
							num2 = 5;
							break;
						}
					}
				}
				IL_005F:
				if (true)
				{
				}
				throw new Exception(ClipboardData.b("Ⅽݯᱱᅳѵ塷ॹ\u197bᵽ\uf47f\ueb81\ueb83\ue885ꢇ\ue989\ued8b\ue08dﺏ\ufd91\ue093뚕流ﾙ벛\uf09d햟캡좣袥", num));
				IL_00A8:
				throw new NotSupportedException(ClipboardData.b("\u2d6dᅯᱱ\u1a73\u1975౷婹ᕻၽ\uf37f\ue781\uf683\uf285ꢇ黎\ue98b\ued8d\ue48fﮑﮓ\uf895뢗\uf899\uee9bﮝ솟즡蒣삥잧\ud8a9貫욭햯펱킳펵쪷骹\udabb톽꾿뛁ꇃ듅\ue8c7ꏉ룋ꯍ뷏ꇑ䀘", num));
				IL_014E:
				goto IL_00A8;
			}
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x003DC98C File Offset: 0x003DB98C
		private Section ᜅ()
		{
			DocumentObject documentObject;
			for (;;)
			{
				documentObject = this;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (documentObject.Owner != null)
						{
							num = 4;
							continue;
						}
						goto IL_00ED;
					case 1:
						goto IL_0051;
					case 2:
						goto IL_0095;
					case 3:
						goto IL_0095;
					case 4:
						documentObject = documentObject.Owner;
						if (true)
						{
						}
						num = 3;
						continue;
					case 5:
						if (documentObject is Section)
						{
							num = 6;
							continue;
						}
						goto IL_006E;
					case 6:
						goto IL_00B3;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006E;
						default:
							if (false)
							{
							}
							this.ᜈ = documentObject as Body;
							num = 1;
							continue;
						}
						break;
					case 8:
						if (documentObject is Body)
						{
							num = 7;
							continue;
						}
						goto IL_0051;
					}
					break;
					IL_0051:
					num = 0;
					continue;
					IL_006E:
					num = 8;
					continue;
					IL_0095:
					num = 5;
				}
			}
			IL_00B3:
			IL_00ED:
			return documentObject as Section;
		}

		// Token: 0x06004172 RID: 16754 RVA: 0x003DCA8C File Offset: 0x003DBA8C
		internal ParagraphItemCollection \u1712()
		{
			ParagraphItemCollection paragraphItemCollection;
			for (;;)
			{
				paragraphItemCollection = new ParagraphItemCollection(this);
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						(this.m_pItemColl[num] as sprờ).ᜀ(paragraphItemCollection);
						num2 = 5;
						continue;
					case 1:
						goto IL_00D5;
					case 2:
						return paragraphItemCollection;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D5;
						default:
							if (false)
							{
							}
							goto IL_00CA;
						}
						break;
					case 4:
						goto IL_00CA;
					case 5:
						goto IL_0048;
					case 6:
						goto IL_0048;
					case 7:
						if (this.m_pItemColl[num] is sprờ)
						{
							num2 = 0;
							continue;
						}
						paragraphItemCollection.InnerList.Add(this.m_pItemColl[num]);
						num2 = 6;
						continue;
					}
					break;
					IL_0048:
					num++;
					num2 = 3;
					continue;
					IL_00D5:
					if (num >= this.m_pItemColl.Count)
					{
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					num2 = 7;
					continue;
					IL_00CA:
					num2 = 1;
				}
			}
			return paragraphItemCollection;
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x003DCBB4 File Offset: 0x003DBBB4
		internal bool ᜆ()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					return true;
				case 2:
					num = 3;
					continue;
				case 3:
					if (this.m_pItemColl[0].DocumentObjectType == DocumentObjectType.BookmarkEnd)
					{
						num = 1;
						continue;
					}
					return false;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					if (this.m_pItemColl.Count != 1)
					{
						return false;
					}
					num = 2;
					break;
				}
			}
			return true;
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x003DCC54 File Offset: 0x003DBC54
		internal void ᜍ()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.Items.InnerList.Clear();
			this.ᜃ = new StringBuilder(1);
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x003DCCAC File Offset: 0x003DBCAC
		internal override spr\u226E FindAll(Regex pattern)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return spr\u25C5.ᜀ().ᜀ(this, pattern, false);
		}

		// Token: 0x06004176 RID: 16758 RVA: 0x003DCCF4 File Offset: 0x003DBCF4
		internal new spr\u226E ᜀ(Regex A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return spr\u25C5.ᜀ().ᜀ(this, A_0, true);
		}

		// Token: 0x06004177 RID: 16759 RVA: 0x003DCD3C File Offset: 0x003DBD3C
		internal new void ᜀ(int A_0, bool A_1)
		{
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_0064;
				case 2:
					if (A_0 >= this.Items.Count)
					{
						num = 5;
						continue;
					}
					this.Items.RemoveAt(A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 3:
					goto IL_009B;
				case 4:
					return;
				case 5:
					return;
				case 6:
					if (A_0 <= -1)
					{
						num = 4;
						continue;
					}
					this.Items.RemoveAt(A_0);
					A_0--;
					if (true)
					{
					}
					num = 3;
					continue;
				case 7:
					goto IL_0064;
				}
				if (A_1)
				{
					num = 0;
					continue;
				}
				goto IL_009B;
				IL_0064:
				num = 2;
				continue;
				IL_009B:
				num = 6;
			}
		}

		// Token: 0x06004178 RID: 16760 RVA: 0x003DCE3C File Offset: 0x003DBE3C
		internal Paragraph ᜐ()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜀ(false);
		}

		// Token: 0x06004179 RID: 16761 RVA: 0x003DCE80 File Offset: 0x003DBE80
		internal new IParagraphBase ᜀ(ParagraphItemType A_0)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			IParagraphBase paragraphBase = base.Document.CreateParagraphItem(A_0);
			this.Items.Add(paragraphBase);
			return paragraphBase;
		}

		// Token: 0x0600417A RID: 16762 RVA: 0x003DCED8 File Offset: 0x003DBED8
		internal new void ᜀ(TextRange A_0, string A_1)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ(A_0, A_0.TextLength, A_1);
		}

		// Token: 0x0600417B RID: 16763 RVA: 0x003DCF24 File Offset: 0x003DBF24
		internal new void ᜀ(ParagraphBase A_0, int A_1, string A_2)
		{
			int num = 9;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜃ.Remove(A_0.StartPos, A_1);
					this.ᜃ.Insert(A_0.StartPos, A_2);
					int num2 = A_2.Length - A_1;
					int num3 = this.m_pItemColl.IndexOf(A_0);
					int num4 = 4;
					for (;;)
					{
						int num5;
						ParagraphBase paragraphBase;
						switch (num4)
						{
						case 0:
						{
							int count;
							if (num5 >= count)
							{
								num4 = 2;
								continue;
							}
							paragraphBase = this.m_pItemColl[num5];
							num4 = 3;
							continue;
						}
						case 1:
							goto IL_0113;
						case 2:
							return;
						case 3:
							goto IL_00D1;
						case 4:
						{
							if (num3 < 0)
							{
								num4 = 6;
								continue;
							}
							num5 = num3 + 1;
							int count = this.m_pItemColl.Count;
							num4 = 7;
							continue;
						}
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D1;
							default:
								if (false)
								{
								}
								paragraphBase.StartPos += num2;
								num4 = 8;
								continue;
							}
							break;
						case 6:
							goto IL_0099;
						case 7:
							if (true)
							{
							}
							goto IL_0113;
						case 8:
							goto IL_00A5;
						}
						break;
						IL_00A5:
						num5++;
						num4 = 1;
						continue;
						IL_00D1:
						if (paragraphBase != null)
						{
							num4 = 5;
							continue;
						}
						goto IL_00A5;
						IL_0113:
						num4 = 0;
					}
				}
				IL_0099:
				throw new InvalidOperationException(ClipboardData.b("Ὦ㡰ݲ\u1074\u1a76奸፺ᱼॾ\ue480\ued82ꊄ\uf386ꦈ\ued8a\ue28c搜ﾐ\uf792떔ﺖ\uf798뮚\ued9cﺞ펠슢스햦좨\udbaa얬辮\ud8b0잲킴\udab6쪸", num));
			}
		}

		// Token: 0x0600417C RID: 16764 RVA: 0x003DD0A8 File Offset: 0x003DC0A8
		internal new void ᜀ(IParagraphStyle A_0)
		{
			int num = 17;
			if (true)
			{
			}
			if (A_0 != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.m_style = A_0;
					this.ᜄ();
					this.ᜀ(A_0 as Style);
					return;
				}
			}
			throw new ArgumentNullException(ClipboardData.b("\u1976ᱸ౺\u2e7c\u0b7e\uf880\uef82\ue084", num));
		}

		// Token: 0x0600417D RID: 16765 RVA: 0x003DD120 File Offset: 0x003DC120
		internal new void ᜀ(int A_0, int A_1, string A_2)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			int length = A_2.Length;
			this.ᜃ.Remove(A_0, A_1);
			this.ᜃ.Insert(A_0, A_2);
		}

		// Token: 0x0600417E RID: 16766 RVA: 0x003DD180 File Offset: 0x003DC180
		internal override void CloneRelationsTo(Document doc, OwnerHolder nextOwner)
		{
			int num = 13;
			for (;;)
			{
				int num2;
				int count;
				switch (num)
				{
				case 0:
					goto IL_007A;
				case 1:
					goto IL_0096;
				case 2:
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_018E;
					default:
						if (false)
						{
						}
						this.ᜂ(doc);
						num = 1;
						continue;
					}
					break;
				case 4:
					if (doc.ImportOption != ImportOptions.UseDestinationStyles)
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					this.ᜄ(doc);
					goto IL_018E;
				case 6:
					this.ᜀ(this.m_style);
					num = 2;
					continue;
				case 7:
					if (true)
					{
					}
					if (doc.ImportOption == ImportOptions.MergeFormatting)
					{
						num = 5;
						continue;
					}
					this.ᜃ(doc);
					num = 11;
					continue;
				case 8:
					goto IL_007A;
				case 9:
				{
					if (num2 >= count)
					{
						num = 10;
						continue;
					}
					ParagraphBase paragraphBase = this.Items[num2];
					paragraphBase.CloneRelationsTo(doc, nextOwner);
					num2++;
					num = 8;
					continue;
				}
				case 10:
					num = 4;
					continue;
				case 11:
					goto IL_0096;
				case 12:
					goto IL_0096;
				}
				if (doc.ImportOption == ImportOptions.UseDestinationStyles)
				{
					num = 3;
					continue;
				}
				num = 7;
				continue;
				IL_007A:
				num = 9;
				continue;
				IL_0096:
				this.ᜁ(doc);
				num2 = 0;
				count = this.Items.Count;
				num = 0;
				continue;
				IL_018E:
				num = 12;
			}
		}

		// Token: 0x0600417F RID: 16767 RVA: 0x003DD32C File Offset: 0x003DC32C
		private void ᜄ(Document A_0)
		{
			Paragraph paragraph;
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					paragraph = A_0.LastParagraph;
					break;
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (paragraph == null)
						{
							num = 1;
							continue;
						}
						goto IL_006F;
					case 1:
						paragraph = new Paragraph(A_0);
						num = 2;
						continue;
					case 2:
						goto IL_006D;
					}
					break;
				}
			}
			IL_006D:
			IL_006F:
			this.Format.ImportContainer(paragraph.Format);
			this.Format.ᜃ(paragraph.Format);
			this.BreakCharacterFormat.ᜂ(paragraph.BreakCharacterFormat);
			this.m_style = paragraph.m_style;
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x003DD3E8 File Offset: 0x003DC3E8
		private void ᜃ(Document A_0)
		{
			int num = 19;
			ParagraphStyle paragraphStyle;
			for (;;)
			{
				paragraphStyle = A_0.Styles.FindByName(ClipboardData.b("㝸ᑺ\u0f7cቾ\ue080\uef82", num), StyleType.ParagraphStyle) as ParagraphStyle;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B9;
					case 1:
						goto IL_00BB;
					case 2:
						paragraphStyle = (ParagraphStyle)Style.CreateBuiltinStyle(BuiltinStyle.Normal, A_0);
						A_0.Styles.Add(paragraphStyle);
						num2 = 1;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0054;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						this.Format.ᜃ(paragraphStyle.ParagraphFormat);
						this.BreakCharacterFormat.ᜅ(paragraphStyle.CharacterFormat);
						num2 = 0;
						continue;
					case 4:
						if (A_0.ImportOption == ImportOptions.KeepSourceFormatting)
						{
							num2 = 3;
							continue;
						}
						goto IL_0102;
					case 5:
						if (paragraphStyle == null)
						{
							goto IL_0054;
						}
						goto IL_00BB;
					}
					break;
					IL_0054:
					num2 = 2;
					continue;
					IL_00BB:
					num2 = 4;
				}
			}
			IL_00B9:
			IL_0102:
			this.m_style = paragraphStyle;
		}

		// Token: 0x06004181 RID: 16769 RVA: 0x003DD500 File Offset: 0x003DC500
		private void ᜂ(Document A_0)
		{
			int num = 0;
			IStyle style;
			for (;;)
			{
				switch (num)
				{
				case 1:
					(this.m_style as ParagraphStyle).ᜀ(A_0);
					num = 5;
					continue;
				case 2:
					goto IL_003C;
				case 3:
					if (true)
					{
					}
					if (style != null)
					{
						num = 4;
						continue;
					}
					num = 6;
					continue;
				case 4:
					goto IL_00EB;
				case 5:
					goto IL_00AD;
				case 6:
					if (!(this.m_style is ParagraphStyle))
					{
						goto IL_00F7;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F7;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				if (A_0.ImportStyles)
				{
					num = 2;
				}
				else
				{
					style = A_0.Styles.FindByName(this.m_style.Name, StyleType.ParagraphStyle);
					num = 3;
				}
			}
			IL_003C:
			this.ᜀ(A_0);
			return;
			IL_00AD:
			goto IL_00F7;
			IL_00EB:
			this.ᜀ(style as ParagraphStyle);
			return;
			IL_00F7:
			ParagraphStyle paragraphStyle = this.m_style.Clone() as ParagraphStyle;
			A_0.Styles.Add(paragraphStyle);
			this.ᜀ(paragraphStyle);
		}

		// Token: 0x06004182 RID: 16770 RVA: 0x003DD62C File Offset: 0x003DC62C
		private void ᜁ(Document A_0)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.ListFormat.LFOStyleName == null)
					{
						num = 11;
						continue;
					}
					num = 7;
					continue;
				case 2:
				{
					ListStyle currentListStyle;
					A_0.ListStyles.Add((ListStyle)currentListStyle.Clone());
					num = 4;
					continue;
				}
				case 3:
				{
					spr\u177D spr_u177D;
					A_0.ListOverrides.ᜀ((spr\u177D)spr_u177D.Clone());
					num = 5;
					continue;
				}
				case 4:
					goto IL_0182;
				case 5:
					goto IL_0101;
				case 6:
				{
					spr\u177D spr_u177D = base.Document.ListOverrides.ᜀ(this.ListFormat.LFOStyleName);
					goto IL_0164;
				}
				case 7:
					if (A_0.ListOverrides.ᜀ(this.ListFormat.LFOStyleName) != null)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0164;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 8:
				{
					spr\u177D spr_u177D;
					if (spr_u177D != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				case 9:
				{
					if (true)
					{
					}
					ListStyle currentListStyle = this.ListFormat.CurrentListStyle;
					num = 10;
					continue;
				}
				case 10:
				{
					ListStyle currentListStyle;
					if (A_0.ListStyles.FindByName(currentListStyle.Name) == null)
					{
						num = 2;
						continue;
					}
					goto IL_0182;
				}
				case 11:
					return;
				}
				if (this.ListFormat.ListType != ListType.NoList)
				{
					num = 9;
					continue;
				}
				goto IL_0182;
				IL_0164:
				num = 8;
				continue;
				IL_0182:
				num = 1;
			}
			IL_0101:;
		}

		// Token: 0x06004183 RID: 16771 RVA: 0x003DD7E8 File Offset: 0x003DC7E8
		private new void ᜀ(Document A_0)
		{
			int num = 6;
			IStyle style;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_01C6;
				case 2:
					(this.m_style as Style).ᜁ(A_0);
					num = 9;
					continue;
				case 3:
					if (style is IParagraphStyle)
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					this.m_style = (ParagraphStyle)(this.m_style as Style).ᜀ(A_0, style);
					(this.m_style as ParagraphStyle).ᜀ(A_0);
					this.ᜀ(this.m_style);
					num = 0;
					continue;
				case 5:
					if (true)
					{
					}
					if (A_0.CurClonedSection != null)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					goto IL_00A8;
				case 8:
					style = A_0.Styles.FindByName(this.m_style.Name, StyleType.ParagraphStyle);
					num = 11;
					continue;
				case 9:
					if (this.m_style is ParagraphStyle)
					{
						num = 10;
						continue;
					}
					goto IL_006F;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C6;
					default:
						if (false)
						{
						}
						(this.m_style as ParagraphStyle).ᜀ(A_0);
						num = 1;
						continue;
					}
					break;
				case 11:
					if (style == null)
					{
						num = 2;
						continue;
					}
					num = 5;
					continue;
				}
				if (this.m_style != null)
				{
					num = 8;
					continue;
				}
				return;
				IL_006F:
				style = A_0.Styles.FindByName(this.m_style.Name, StyleType.ParagraphStyle);
				num = 3;
				continue;
				IL_01C6:
				goto IL_006F;
			}
			IL_00A8:
			this.ᜀ(style as IParagraphStyle);
		}

		// Token: 0x06004184 RID: 16772 RVA: 0x003DD9C0 File Offset: 0x003DC9C0
		protected override object CloneImpl()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜀ(true);
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x003DDA04 File Offset: 0x003DCA04
		private new Paragraph ᜀ(bool A_0)
		{
			Paragraph paragraph;
			for (;;)
			{
				paragraph = (Paragraph)base.CloneImpl();
				paragraph.ᜃ = new StringBuilder(this.Text);
				paragraph.m_pItemColl = new ParagraphItemCollection(paragraph);
				int num = 4;
				for (;;)
				{
					IParagraphStyle style;
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C1;
						default:
							if (false)
							{
							}
							paragraph.m_listFormat = new ListFormat(this);
							paragraph.m_listFormat.ImportContainer(this.ListFormat);
							paragraph.m_listFormat.ᜀ(paragraph);
							num = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0177;
					case 2:
						goto IL_009C;
					case 3:
						if (paragraph.ListFormat.ListType != ListType.NoList)
						{
							num = 0;
							continue;
						}
						goto IL_009C;
					case 4:
						if (A_0)
						{
							num = 7;
							continue;
						}
						goto IL_00C1;
					case 5:
						if (Document.IsCloneParagraphCheckFormat)
						{
							goto IL_01C1;
						}
						goto IL_022B;
					case 6:
						paragraph.m_prFormat.ᜀ(this.Format, style);
						num = 1;
						continue;
					case 7:
						this.m_pItemColl.ᜀ(paragraph.m_pItemColl);
						num = 8;
						continue;
					case 8:
						goto IL_00C1;
					case 9:
						goto IL_019D;
					case 10:
					{
						ParagraphStyle paragraphStyle = style.Clone() as ParagraphStyle;
						paragraph.ᜀ(paragraphStyle);
						num = 9;
						continue;
					}
					case 11:
						if (style != null)
						{
							num = 10;
							continue;
						}
						goto IL_019D;
					}
					break;
					IL_009C:
					style = this.GetStyle();
					num = 11;
					continue;
					IL_00C1:
					paragraph.ᜇ = new CharacterFormat(base.Document);
					paragraph.m_prFormat = new ParagraphFormat(base.Document);
					paragraph.ᜇ.ImportContainer(this.BreakCharacterFormat);
					paragraph.ᜇ.ᜃ(this.BreakCharacterFormat);
					paragraph.m_prFormat.ImportContainer(this.Format);
					paragraph.m_prFormat.ᜃ(this.Format);
					num = 3;
					continue;
					IL_019D:
					paragraph.ᜂ();
					paragraph.m_prFormat.ᜀ(paragraph);
					num = 5;
					continue;
					IL_01C1:
					num = 6;
				}
			}
			IL_0177:
			IL_022B:
			paragraph.ᜇ.ᜀ(paragraph);
			return paragraph;
		}

		// Token: 0x06004186 RID: 16774 RVA: 0x003DDC4C File Offset: 0x003DCC4C
		internal string ᜈ()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			string text = this.ᜀ(0, this.m_pItemColl.Count - 1);
			return text + spr\u20E8.ᜟ;
		}

		// Token: 0x06004187 RID: 16775 RVA: 0x003DDCA8 File Offset: 0x003DCCA8
		internal new string ᜀ(int A_0, int A_1)
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num = A_0;
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						ParagraphBase paragraphBase;
						text += (paragraphBase as Field).ᜐ();
						num2 = 2;
						continue;
					}
					case 1:
					{
						if (num > A_1)
						{
							num2 = 4;
							continue;
						}
						ParagraphBase paragraphBase = this.m_pItemColl[num];
						num2 = 18;
						continue;
					}
					case 2:
						if (base.Document.ᜅ == null)
						{
							num2 = 6;
							continue;
						}
						return text;
					case 3:
					{
						ParagraphBase paragraphBase;
						if ((paragraphBase as Field).End.OwnerParagraph == this)
						{
							num2 = 14;
							continue;
						}
						goto IL_00FE;
					}
					case 4:
						return text;
					case 5:
					{
						ParagraphBase paragraphBase;
						if (paragraphBase is Field)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						num2 = 12;
						continue;
					}
					case 6:
						num2 = 3;
						continue;
					case 7:
						goto IL_00FE;
					case 8:
					{
						ParagraphBase paragraphBase;
						text += (paragraphBase as TextRange).Text;
						num2 = 17;
						continue;
					}
					case 9:
						goto IL_00AE;
					case 10:
					{
						ParagraphBase paragraphBase;
						if (!(paragraphBase is Break))
						{
							goto IL_00FE;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AE;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					}
					case 11:
						goto IL_00FE;
					case 12:
					{
						ParagraphBase paragraphBase;
						if (paragraphBase is TextRange)
						{
							num2 = 19;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 13:
						goto IL_014D;
					case 14:
					{
						ParagraphBase paragraphBase;
						num = (paragraphBase as Field).End.ឯ();
						num2 = 7;
						continue;
					}
					case 15:
						goto IL_00FE;
					case 16:
						goto IL_014D;
					case 17:
						goto IL_00FE;
					case 18:
					{
						ParagraphBase paragraphBase;
						if (paragraphBase is MergeField)
						{
							num2 = 8;
							continue;
						}
						num2 = 5;
						continue;
					}
					case 19:
					{
						ParagraphBase paragraphBase;
						text += (paragraphBase as TextRange).Text;
						num2 = 15;
						continue;
					}
					}
					break;
					IL_00AE:
					text += spr\u20E8.ᜟ;
					num2 = 11;
					continue;
					IL_00FE:
					num++;
					num2 = 13;
					continue;
					IL_014D:
					num2 = 1;
				}
			}
			return text;
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x003DDF00 File Offset: 0x003DCF00
		private void ᜄ()
		{
			int num = 10;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_00FF;
				case 1:
				{
					ParagraphBase paragraphBase;
					if (paragraphBase is MergeField)
					{
						num = 7;
						continue;
					}
					num = 9;
					continue;
				}
				case 2:
				{
					int count;
					if (num2 >= count)
					{
						num = 8;
						continue;
					}
					ParagraphBase paragraphBase = this.m_pItemColl[num2];
					paragraphBase.ParaItemCharFormat.ApplyBase(this.m_style.CharacterFormat);
					num = 1;
					continue;
				}
				case 3:
					goto IL_016C;
				case 4:
				{
					this.ᜇ.ApplyBase(this.m_style.CharacterFormat);
					this.m_prFormat.ApplyBase(this.m_style.ParagraphFormat);
					ParagraphBase paragraphBase = null;
					num2 = 0;
					int count = this.m_pItemColl.Count;
					goto IL_015F;
				}
				case 5:
					goto IL_00FF;
				case 6:
				{
					ParagraphBase paragraphBase;
					(paragraphBase as sprờ).ᜆ();
					num = 11;
					continue;
				}
				case 7:
				{
					ParagraphBase paragraphBase;
					(paragraphBase as MergeField).ᜁ();
					num = 3;
					continue;
				}
				case 8:
					return;
				case 9:
				{
					ParagraphBase paragraphBase;
					if (paragraphBase is sprờ)
					{
						num = 6;
						continue;
					}
					goto IL_016C;
				}
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015F;
					default:
						if (false)
						{
						}
						goto IL_016C;
					}
					break;
				}
				if (this.m_style != null)
				{
					num = 4;
					continue;
				}
				break;
				IL_00FF:
				if (true)
				{
				}
				num = 2;
				continue;
				IL_015F:
				num = 5;
				continue;
				IL_016C:
				num2++;
				num = 0;
			}
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x003DE0A4 File Offset: 0x003DD0A4
		internal void ᜂ(string A_0)
		{
			int num = 18;
			for (;;)
			{
				IEnumerator enumerator = base.Document.Sections.GetEnumerator();
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					}
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_008F;
					case 1:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_013C;
								case 1:
									goto IL_00ED;
								case 3:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 4;
										continue;
									}
									Section section = (Section)enumerator.Current;
									num2 = 5;
									continue;
								}
								case 4:
									num2 = 0;
									continue;
								case 5:
								{
									Section section;
									if (section.Body.FormFields.ContainsName(A_0))
									{
										num2 = 1;
										continue;
									}
									break;
								}
								}
								IL_00EF:
								num2 = 3;
								continue;
								goto IL_00EF;
							}
							IL_00ED:
							throw new ArgumentException(ClipboardData.b("㹷ᕹ\u0e7b\u137dꁿ\ue481\ued83\ue385\ue487\uee89겋轢憐\ue691ﲓ뚕\uf697ﮙ\uf19bﮝ肟股", num) + A_0 + ClipboardData.b("婷婹ᵻች\uf27f\ue781\ue583\ue285\uf187ꪉ\ue98b\uf68d憐\ue191\ue093뢕", num));
							IL_013C:
							goto IL_0066;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_017F;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_0181;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_017F:
							IL_0181:;
						}
						goto IL_0182;
						IL_0066:
						num2 = 2;
						continue;
					case 2:
						IL_006E:
						if (base.Document.Bookmarks[A_0] != null)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
			IL_008F:
			IL_0182:
			throw new ArgumentException(ClipboardData.b("㭷᭹ቻ好\uf47fꊁ\ue783\uf485\ued87\ueb89\uf88b\ueb8d낏\uf491ﮓ\ue495\uf597ﲙ\uf59bﮝ첟욡蒣톥솧\udea9쒫躭銯", num) + A_0 + ClipboardData.b("婷婹ቻώ\ued7f\ue781뺃ꚅ\uea87\ue589\ue38b\ue58dﶏ\uf391\ue693ﶕ뢗\ued99\uf59b\uea9d좟芡힣펥쮧슩貫삭톯\udfb1톳隵\ud9b7횹캻\udbbdꆿꛁ뷃\ue6c5귇닉ꗋ뷍\ua4cfꇑ䀘", num));
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x003DE26C File Offset: 0x003DD26C
		private new void ᜀ(BuiltinStyle A_0)
		{
			int num = 9;
			ListStyle listStyle;
			ParagraphStyle paragraphStyle;
			for (;;)
			{
				if (true)
				{
				}
				string text = Style.ᜁ(A_0);
				listStyle = base.Document.ListStyles.FindByName(text);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005C;
					case 1:
						paragraphStyle = new ParagraphStyle(base.Document);
						paragraphStyle.Name = text;
						paragraphStyle.ApplyBaseStyle(ClipboardData.b("ⅮṰŲᡴᙶᕸ", num));
						base.Document.Styles.Add(paragraphStyle);
						num2 = 2;
						continue;
					case 2:
						goto IL_00B0;
					case 3:
						listStyle = (ListStyle)Style.CreateBuiltinStyle(A_0, StyleType.OtherStyle, base.Document);
						base.Document.ListStyles.Add(listStyle);
						num2 = 5;
						continue;
					case 4:
						if (paragraphStyle != null)
						{
							goto IL_0140;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005C;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 5:
						goto IL_00B5;
					}
					break;
					IL_005C:
					if (listStyle == null)
					{
						num2 = 3;
						continue;
					}
					IL_00B5:
					paragraphStyle = base.Document.Styles.FindByName(listStyle.Name) as ParagraphStyle;
					num2 = 4;
				}
			}
			IL_00B0:
			IL_0140:
			this.ᜀ(paragraphStyle);
			this.ListFormat.ApplyStyle(listStyle.Name);
		}

		// Token: 0x0600418B RID: 16779 RVA: 0x003DE3D4 File Offset: 0x003DD3D4
		private void ᜃ()
		{
			int num = 10;
			for (;;)
			{
				ParagraphStyle paragraphStyle = base.Document.Styles.FindByName(ClipboardData.b("㹯ᵱٳ᭵\u1977ᙹ", num), StyleType.ParagraphStyle) as ParagraphStyle;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0083;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						IL_0083:
						paragraphStyle = (ParagraphStyle)Style.CreateBuiltinStyle(BuiltinStyle.Normal, base.Document);
						base.Document.Styles.Add(paragraphStyle);
						num2 = 2;
						continue;
					case 1:
						if (paragraphStyle == null)
						{
							num2 = 0;
							continue;
						}
						return;
					case 2:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x0600418C RID: 16780 RVA: 0x003DE498 File Offset: 0x003DD498
		internal override void Close()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0170;
				case 1:
					goto IL_00BB;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0170;
					default:
					{
						if (false)
						{
						}
						int num2 = 0;
						num = 10;
						continue;
					}
					}
					break;
				case 3:
					this.m_pItemColl.Clear();
					this.m_pItemColl = null;
					num = 12;
					continue;
				case 5:
					if (this.m_prFormat != null)
					{
						num = 8;
						continue;
					}
					goto IL_00BB;
				case 6:
				{
					int num2;
					if (num2 >= this.m_pItemColl.Count)
					{
						num = 3;
						continue;
					}
					ParagraphBase paragraphBase = this.m_pItemColl[num2];
					paragraphBase.Close();
					num2++;
					num = 13;
					continue;
				}
				case 7:
					if (this.ᜇ != null)
					{
						num = 11;
						continue;
					}
					goto IL_01C1;
				case 8:
					this.m_prFormat.Close();
					this.m_prFormat = null;
					num = 1;
					continue;
				case 9:
					if (this.m_pItemColl.Count > 0)
					{
						num = 2;
						continue;
					}
					goto IL_012D;
				case 10:
					goto IL_0172;
				case 11:
					this.ᜇ.Close();
					this.ᜇ = null;
					num = 0;
					continue;
				case 12:
					goto IL_012D;
				case 13:
					goto IL_0172;
				case 14:
					num = 9;
					continue;
				}
				if (true)
				{
				}
				if (this.m_pItemColl != null)
				{
					num = 14;
					continue;
				}
				goto IL_012D;
				IL_00BB:
				num = 7;
				continue;
				IL_012D:
				num = 5;
				continue;
				IL_0172:
				num = 6;
			}
			IL_0170:
			IL_01C1:
			this.m_listFormat = null;
		}

		// Token: 0x0600418D RID: 16781 RVA: 0x003DE670 File Offset: 0x003DD670
		internal void ᜌ()
		{
			int num = 7;
			int num2 = 6;
			ParagraphStyle paragraphStyle;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_012A;
				case 1:
					if (paragraphStyle == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0136;
				case 2:
					paragraphStyle = new ParagraphStyle(base.Document);
					paragraphStyle.StyleId = 179;
					paragraphStyle.Name = ClipboardData.b("Ⅼٮɰݲ啴❶ᡸॺᱼ\u187e\uf380\ue282\uf584\uef86", num);
					paragraphStyle.NextStyle = ClipboardData.b("Ⅼٮɰݲ啴❶ᡸॺᱼ\u187e\uf380\ue282\uf584\uef86", num);
					base.Document.Styles.Add(paragraphStyle);
					goto IL_011F;
				case 3:
					goto IL_00CC;
				case 4:
					if ((this.m_style as ParagraphStyle).StyleId == 179)
					{
						num2 = 3;
						continue;
					}
					goto IL_0047;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011F;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				if (this.m_style != null)
				{
					num2 = 5;
					continue;
				}
				IL_0047:
				paragraphStyle = base.Document.Styles.FindById(179) as ParagraphStyle;
				num2 = 1;
				continue;
				IL_011F:
				num2 = 0;
			}
			IL_00CC:
			if (true)
			{
			}
			return;
			IL_012A:
			IL_0136:
			this.m_style = paragraphStyle;
		}

		// Token: 0x0600418E RID: 16782 RVA: 0x003DE7BC File Offset: 0x003DD7BC
		private void ᜂ()
		{
			int num = 7;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜄ = new ParagraphItemCollection(this);
			TextRange textRange = (TextRange)base.Document.CreateParagraphItem(ParagraphItemType.TextRange);
			textRange.Text = ClipboardData.b("䵬", num);
			textRange.CharacterFormat.ApplyBase(this.ᜇ);
			this.ᜄ.ᜀ(textRange);
			textRange.OwnerEmptyParagraph = this;
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x003DE858 File Offset: 0x003DD858
		internal FieldType ᜉ()
		{
			IDocumentObject documentObject;
			for (;;)
			{
				documentObject = this.Items.LastItem;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_009D;
					case 1:
						num = 4;
						continue;
					case 2:
						num = 7;
						continue;
					case 3:
						goto IL_00D4;
					case 4:
						if (documentObject is Field)
						{
							num = 5;
							continue;
						}
						goto IL_00FC;
					case 5:
						goto IL_0061;
					case 6:
						if (documentObject != null)
						{
							num = 2;
							continue;
						}
						goto IL_00D4;
					case 7:
						if (documentObject is Field)
						{
							num = 3;
							continue;
						}
						documentObject = documentObject.PreviousSibling;
						num = 8;
						continue;
					case 8:
						goto IL_009D;
					case 9:
						IL_00DF:
						if (documentObject != null)
						{
							num = 1;
							continue;
						}
						goto IL_00FC;
					}
					break;
					IL_009D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DF;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					IL_00D4:
					num = 9;
				}
			}
			IL_0061:
			return (documentObject as Field).Type;
			IL_00FC:
			if (true)
			{
			}
			return FieldType.FieldUnknown;
		}

		// Token: 0x06004190 RID: 16784 RVA: 0x003DE970 File Offset: 0x003DD970
		internal Field ᜑ()
		{
			IDocumentObject documentObject;
			for (;;)
			{
				documentObject = this.Items.LastItem;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (documentObject is Field)
						{
							num = 6;
							continue;
						}
						goto IL_00FF;
					case 1:
						num = 4;
						continue;
					case 2:
						if (documentObject != null)
						{
							num = 1;
							continue;
						}
						goto IL_00D7;
					case 3:
						goto IL_00D7;
					case 4:
						if (documentObject is Field)
						{
							num = 3;
							continue;
						}
						documentObject = documentObject.PreviousSibling;
						num = 8;
						continue;
					case 5:
						goto IL_00A0;
					case 6:
						goto IL_0061;
					case 7:
						IL_00EC:
						if (documentObject != null)
						{
							num = 9;
							continue;
						}
						goto IL_00FF;
					case 8:
						if (true)
						{
						}
						goto IL_00A0;
					case 9:
						num = 0;
						continue;
					}
					break;
					IL_00A0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EC;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					IL_00D7:
					num = 7;
				}
			}
			IL_0061:
			return documentObject as Field;
			IL_00FF:
			return null;
		}

		// Token: 0x06004191 RID: 16785 RVA: 0x003DEA80 File Offset: 0x003DDA80
		private bool ᜁ()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (base.NextSibling == null)
					{
						num = 12;
						continue;
					}
					return false;
				case 1:
					num = 15;
					continue;
				case 2:
				{
					Section section;
					if (section != null)
					{
						num = 1;
						continue;
					}
					return false;
				}
				case 4:
				{
					string text;
					if (text.Contains('\r'.ToString()))
					{
						return false;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_018B;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				}
				case 5:
				{
					Section section = base.OwnerTextBody.Owner as Section;
					num = 2;
					continue;
				}
				case 6:
				{
					string text = this.ᜀ(this.Text);
					num = 14;
					continue;
				}
				case 7:
					if (base.OwnerTextBody != null)
					{
						num = 13;
						continue;
					}
					return false;
				case 8:
					num = 0;
					continue;
				case 9:
					return true;
				case 10:
					goto IL_018B;
				case 11:
					num = 4;
					continue;
				case 12:
					num = 7;
					continue;
				case 13:
					num = 10;
					continue;
				case 14:
				{
					if (true)
					{
					}
					Section section;
					if (section != null)
					{
						num = 11;
						continue;
					}
					return false;
				}
				case 15:
				{
					Section section;
					if (section.NextSibling != null)
					{
						num = 6;
						continue;
					}
					return false;
				}
				}
				if (this != null)
				{
					num = 8;
					continue;
				}
				return false;
				IL_018B:
				if (base.OwnerTextBody is HeaderFooter)
				{
					return false;
				}
				num = 5;
			}
			return true;
		}

		// Token: 0x06004192 RID: 16786 RVA: 0x003DEC34 File Offset: 0x003DDC34
		private new string ᜀ(string A_0)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			char c = '\r';
			char c2 = '\n';
			A_0 = A_0.Replace(Environment.NewLine, c.ToString());
			A_0 = A_0.Replace(c2, c);
			A_0 = A_0.Replace('\a'.ToString(), string.Empty);
			A_0 = A_0.Replace('\b'.ToString(), string.Empty);
			return A_0;
		}

		// Token: 0x06004193 RID: 16787 RVA: 0x003DECC0 File Offset: 0x003DDCC0
		internal override void MakeChanges(bool acceptChanges)
		{
			int num = 9;
			for (;;)
			{
				ParagraphBase paragraphBase;
				int num2;
				switch (num)
				{
				case 0:
					(paragraphBase as Footnote).TextBody.ᜂ(acceptChanges);
					num = 18;
					continue;
				case 1:
					goto IL_01A4;
				case 2:
					if (paragraphBase.IsInsertRevision)
					{
						num = 31;
						continue;
					}
					goto IL_0352;
				case 3:
					goto IL_01A4;
				case 4:
					if (this.m_listFormat != null)
					{
						num = 25;
						continue;
					}
					goto IL_0250;
				case 5:
					if (paragraphBase is TextBox)
					{
						num = 11;
						continue;
					}
					num = 16;
					continue;
				case 6:
					goto IL_0224;
				case 7:
					if (num2 >= this.m_pItemColl.Count)
					{
						num = 22;
						continue;
					}
					paragraphBase = this.m_pItemColl[num2];
					num = 26;
					continue;
				case 8:
					if (!acceptChanges)
					{
						num = 37;
						continue;
					}
					goto IL_03CE;
				case 10:
					if (true)
					{
					}
					num = 35;
					continue;
				case 11:
					(paragraphBase as TextBox).Body.ᜂ(acceptChanges);
					num = 1;
					continue;
				case 12:
					this.m_listFormat.LFOStyleName = this.m_listFormat.NewLfoStyleName;
					num = 23;
					continue;
				case 13:
					goto IL_0250;
				case 14:
					goto IL_03CE;
				case 15:
					this.m_listFormat.ListLevelNumber = this.m_listFormat.NewListLevelNumber;
					num = 20;
					continue;
				case 16:
					if (paragraphBase is Footnote)
					{
						num = 0;
						continue;
					}
					goto IL_01A4;
				case 17:
					if (this.m_listFormat.NewStyleName != string.Empty)
					{
						num = 24;
						continue;
					}
					goto IL_028A;
				case 18:
					goto IL_01A4;
				case 19:
					num = 4;
					continue;
				case 20:
					goto IL_01DB;
				case 21:
					goto IL_0224;
				case 22:
					return;
				case 23:
					goto IL_02D9;
				case 24:
					this.m_listFormat.ApplyStyle(this.m_listFormat.NewStyleName);
					num = 33;
					continue;
				case 25:
					num = 17;
					continue;
				case 26:
					if (paragraphBase.IsDeleteRevision)
					{
						num = 30;
						continue;
					}
					goto IL_01B5;
				case 27:
					goto IL_0423;
				case 28:
					if (!acceptChanges)
					{
						num = 14;
						continue;
					}
					goto IL_0352;
				case 29:
					paragraphBase.ឪ();
					num = 27;
					continue;
				case 30:
					num = 8;
					continue;
				case 31:
					num = 28;
					continue;
				case 32:
					if (this.m_listFormat.NewLfoStyleName != null)
					{
						num = 12;
						continue;
					}
					goto IL_02D9;
				case 33:
					goto IL_028A;
				case 34:
					if (paragraphBase.IsChangedCFormat)
					{
						num = 10;
						continue;
					}
					goto IL_0423;
				case 35:
					if (acceptChanges)
					{
						goto IL_0423;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0321;
					default:
						if (false)
						{
						}
						num = 29;
						continue;
					}
					break;
				case 36:
					if (this.m_listFormat.NewListLevelNumber != -1)
					{
						num = 15;
						continue;
					}
					goto IL_01DB;
				case 37:
					goto IL_01B5;
				}
				if (acceptChanges)
				{
					num = 19;
					continue;
				}
				goto IL_0250;
				IL_01A4:
				num2++;
				num = 21;
				continue;
				IL_01B5:
				num = 2;
				continue;
				IL_01DB:
				num = 32;
				continue;
				IL_0224:
				num = 7;
				continue;
				IL_0250:
				paragraphBase = null;
				num2 = 0;
				num = 6;
				continue;
				IL_028A:
				num = 36;
				continue;
				IL_0321:
				num = 13;
				continue;
				IL_02D9:
				this.m_listFormat.OwnerParagraph.Format.ParaProps.ᜪ().ᜆ(9283);
				this.m_listFormat.OwnerParagraph.Format.ParaProps.ᜪ().ᜆ(50757);
				goto IL_0321;
				IL_0352:
				num = 34;
				continue;
				IL_03CE:
				this.m_pItemColl.RemoveAt(num2);
				num2--;
				num = 3;
				continue;
				IL_0423:
				paragraphBase.ឨ();
				num = 5;
			}
		}

		// Token: 0x06004194 RID: 16788 RVA: 0x003DF128 File Offset: 0x003DE128
		internal override void RemoveCFormatChanges()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					this.ᜇ.RemoveChanges();
					goto IL_005D;
				}
				if (true)
				{
				}
				if (this.ᜇ == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				IL_005D:
				num = 0;
			}
		}

		// Token: 0x06004195 RID: 16789 RVA: 0x003DF1A8 File Offset: 0x003DE1A8
		internal override void RemovePFormatChanges()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					this.m_prFormat.RemoveChanges();
					goto IL_005D;
				}
				if (true)
				{
				}
				if (this.m_prFormat == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				IL_005D:
				num = 0;
			}
		}

		// Token: 0x06004196 RID: 16790 RVA: 0x003DF228 File Offset: 0x003DE228
		internal override void AcceptCChanges()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_005D;
				case 2:
					this.ᜇ.AcceptChanges();
					goto IL_0055;
				}
				if (this.ᜇ == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				IL_0055:
				num = 1;
			}
			IL_005D:
			if (true)
			{
			}
		}

		// Token: 0x06004197 RID: 16791 RVA: 0x003DF2A8 File Offset: 0x003DE2A8
		internal override void AcceptPChanges()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.m_prFormat.AcceptChanges();
					goto IL_005D;
				case 2:
					return;
				}
				if (true)
				{
				}
				if (this.m_prFormat == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				IL_005D:
				num = 2;
			}
		}

		// Token: 0x06004198 RID: 16792 RVA: 0x003DF328 File Offset: 0x003DE328
		internal override bool CheckChangedPFormat()
		{
			if (this.m_prFormat != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					return this.m_prFormat.IsChangedFormat;
				}
			}
			return false;
		}

		// Token: 0x06004199 RID: 16793 RVA: 0x003DF37C File Offset: 0x003DE37C
		internal override bool CheckInsertRev()
		{
			if (this.ᜇ != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					return this.ᜇ.IsInsertRevision;
				}
			}
			return false;
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x003DF3D0 File Offset: 0x003DE3D0
		internal override bool CheckDeleteRev()
		{
			if (this.ᜇ != null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return this.ᜇ.IsDeleteRevision;
				}
			}
			return false;
		}

		// Token: 0x0600419B RID: 16795 RVA: 0x003DF424 File Offset: 0x003DE424
		internal override bool CheckChangedCFormat()
		{
			if (this.ᜇ != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return this.ᜇ.IsChangedFormat;
				}
			}
			if (true)
			{
			}
			return false;
		}

		// Token: 0x0600419C RID: 16796 RVA: 0x003DF478 File Offset: 0x003DE478
		internal bool \u1713()
		{
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = this.m_pItemColl.GetEnumerator();
				bool flag;
				try
				{
					int num = 8;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							ParagraphBase paragraphBase;
							if (!paragraphBase.IsDeleteRevision)
							{
								num = 5;
								continue;
							}
							break;
						}
						case 1:
							num = 3;
							continue;
						case 2:
							goto IL_00AF;
						case 3:
							goto IL_00E2;
						case 4:
							flag = false;
							num = 2;
							continue;
						case 5:
							num = 6;
							continue;
						case 6:
						{
							ParagraphBase paragraphBase;
							if (!paragraphBase.IsInsertRevision)
							{
								num = 4;
								continue;
							}
							break;
						}
						case 7:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							ParagraphBase paragraphBase = (ParagraphBase)enumerator.Current;
							num = 0;
							continue;
						}
						}
						IL_0060:
						num = 7;
						continue;
						goto IL_0060;
					}
					IL_00AF:
					return flag;
					IL_00E2:
					return true;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable == null)
								{
									goto IL_014F;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_014F;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							case 2:
								goto IL_0145;
							}
							break;
						}
					}
					IL_0145:
					if (true)
					{
					}
					IL_014F:;
				}
				return flag;
			}
			}
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x003DF5E8 File Offset: 0x003DE5E8
		internal override bool HasTrackedChanges()
		{
			switch (0)
			{
			default:
			{
				int num = 7;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						goto IL_01F3;
					case 1:
						num = 4;
						continue;
					case 2:
						goto IL_0067;
						try
						{
							bool flag;
							for (;;)
							{
								IL_0067:
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										flag = true;
										num = 1;
										continue;
									case 1:
										goto IL_0108;
									case 3:
									{
										ParagraphBase paragraphBase;
										if (paragraphBase.ឭ())
										{
											num = 0;
											continue;
										}
										break;
									}
									case 4:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0067;
										default:
										{
											if (false)
											{
											}
											if (!enumerator.MoveNext())
											{
												num = 5;
												continue;
											}
											ParagraphBase paragraphBase = (ParagraphBase)enumerator.Current;
											num = 3;
											continue;
										}
										}
										break;
									case 5:
										num = 6;
										continue;
									case 6:
										goto IL_0119;
									}
									IL_00BF:
									num = 4;
									continue;
									goto IL_00BF;
								}
							}
							IL_0108:
							return flag;
							IL_0119:
							return false;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0160;
									case 1:
										disposable.Dispose();
										num = 0;
										continue;
									case 2:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_0162;
									}
									break;
								}
							}
							IL_0160:
							IL_0162:;
						}
						goto IL_0163;
					case 3:
						num = 8;
						continue;
					case 4:
						if (base.IsChangedPFormat)
						{
							num = 0;
							continue;
						}
						goto IL_0163;
					case 5:
						if (true)
						{
						}
						num = 6;
						continue;
					case 6:
						if (!base.IsDeleteRevision)
						{
							num = 3;
							continue;
						}
						return true;
					case 8:
						if (!base.IsChangedCFormat)
						{
							num = 1;
							continue;
						}
						return true;
					}
					if (!base.IsInsertRevision)
					{
						num = 5;
						continue;
					}
					return true;
					IL_0163:
					enumerator = this.m_pItemColl.GetEnumerator();
					num = 2;
				}
				return false;
				IL_01F3:
				return true;
			}
			}
		}

		// Token: 0x0600419E RID: 16798 RVA: 0x003DF7FC File Offset: 0x003DE7FC
		internal override void SetDeleteRev(bool check)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					break;
				case 1:
					return;
				case 2:
					goto IL_0050;
				}
				if (this.ᜇ != null)
				{
					num = 2;
					continue;
				}
				break;
				IL_0050:
				this.ᜇ.IsDeleteRevision = check;
				num = 1;
			}
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x003DF87C File Offset: 0x003DE87C
		internal override void SetInsertRev(bool check)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					return;
				case 2:
					goto IL_0050;
				}
				if (this.ᜇ != null)
				{
					num = 2;
					continue;
				}
				break;
				IL_0050:
				this.ᜇ.IsInsertRevision = check;
				num = 1;
			}
		}

		// Token: 0x060041A0 RID: 16800 RVA: 0x003DF8FC File Offset: 0x003DE8FC
		internal override void SetChangedCFormat(bool check)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0048;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_0048;
				}
				if (this.ᜇ != null)
				{
					num = 2;
					continue;
				}
				break;
				IL_0048:
				if (true)
				{
				}
				this.ᜇ.IsChangedFormat = check;
				num = 0;
			}
		}

		// Token: 0x060041A1 RID: 16801 RVA: 0x003DF97C File Offset: 0x003DE97C
		internal override void SetChangedPFormat(bool check)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					goto IL_0050;
				case 2:
					return;
				}
				if (true)
				{
				}
				if (this.m_prFormat != null)
				{
					num = 1;
					continue;
				}
				break;
				IL_0050:
				this.m_prFormat.IsChangedFormat = check;
				num = 2;
			}
		}

		// Token: 0x060041A2 RID: 16802 RVA: 0x003DF9FC File Offset: 0x003DE9FC
		internal override BodyRegion GetNextTextBodyItem()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (base.Owner is Body)
					{
						num = 5;
						continue;
					}
					goto IL_0166;
				case 1:
					goto IL_0090;
				case 3:
					if (base.Owner is TableCell)
					{
						num = 6;
						continue;
					}
					num = 0;
					continue;
				case 4:
					if (base.OwnerTextBody.Owner is Section)
					{
						num = 8;
						continue;
					}
					goto IL_0166;
				case 5:
					num = 7;
					continue;
				case 6:
					goto IL_00BF;
				case 7:
					if (base.OwnerTextBody.Owner is TextBox)
					{
						num = 1;
						continue;
					}
					num = 4;
					continue;
				case 8:
					goto IL_010F;
				case 9:
					goto IL_0048;
				}
				if (base.NextSibling != null)
				{
					num = 9;
				}
				else
				{
					num = 3;
				}
			}
			IL_0048:
			return base.NextSibling as BodyRegion;
			IL_004D:
			if (true)
			{
			}
			return (base.OwnerTextBody.Owner as TextBox).ᜄ();
			IL_0090:
			goto IL_004D;
			IL_00BF:
			return (base.Owner as TableCell).ᜋ();
			IL_010F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004D;
			default:
				if (false)
				{
				}
				return base.GetNextInSection(base.OwnerTextBody.Owner as Section);
			}
			IL_0166:
			return null;
		}

		// Token: 0x060041A3 RID: 16803 RVA: 0x003DFB70 File Offset: 0x003DEB70
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.WriteXmlAttributes(writer);
			writer.WriteValue(ClipboardData.b("ᥬ᙮Űᙲ", num), ClipboardData.b("㵬\u0e6eͰቲቴնᡸ\u0b7aᕼ", num));
		}

		// Token: 0x060041A4 RID: 16804 RVA: 0x003DFBE0 File Offset: 0x003DEBE0
		protected override void InitXDLSHolder()
		{
			int num = 5;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.XDLSHolder.AddRefElement(ClipboardData.b("ᡪᥬ᙮ᵰᙲ", num), this.GetStyle());
			base.XDLSHolder.AddElement(ClipboardData.b("᭪౬ᵮၰᑲݴᙶॸ፺偼\u197e\uee80\uf182\ue884\ue686ﶈ", num), this.m_prFormat);
			base.XDLSHolder.AddElement(ClipboardData.b("ࡪլ\u0e6eͰቲᙴͶᱸॺ偼\u197e\uee80\uf182\ue884\ue686ﶈ", num), this.ᜇ);
			base.XDLSHolder.AddElement(ClipboardData.b("ݪѬᱮհ干፴ᡶ\u0b78ᙺᱼ\u0b7e", num), this.ListFormat);
			base.XDLSHolder.AddElement(ClipboardData.b("ɪᥬ੮ᱰr", num), this.m_pItemColl);
		}

		// Token: 0x060041A5 RID: 16805 RVA: 0x003DFCC0 File Offset: 0x003DECC0
		protected override void RestoreReference(string name, int index)
		{
			int num = 6;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A4;
				case 2:
					if (true)
					{
					}
					goto IL_004D;
				case 3:
					if (index > -1)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A4;
				case 4:
					num2 = 3;
					continue;
				}
				if (name == ClipboardData.b("Ὣ\u1a6d९ṱᅳ", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_00A4;
				IL_004D:
				this.m_style = base.Document.Styles[index] as ParagraphStyle;
				this.ᜄ();
				num2 = 0;
				continue;
				IL_00A4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004D;
				default:
					goto IL_00BA;
				}
			}
			IL_00BA:
			if (false)
			{
			}
		}

		// Token: 0x060041A6 RID: 16806 RVA: 0x003DFD90 File Offset: 0x003DED90
		void spr\u1AB8.Draw(spr\u19E0 dc, sprᦰ ltWidget)
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					base.DrawImpl(dc, ltWidget);
					int num2 = 11;
					for (;;)
					{
						bool flag;
						bool flag2;
						switch (num2)
						{
						case 0:
						{
							Break @break;
							if (@break.BreakType == BreakType.PageBreak)
							{
								num2 = 19;
								continue;
							}
							goto IL_0174;
						}
						case 1:
							goto IL_0174;
						case 2:
							num2 = 12;
							continue;
						case 3:
							if (flag)
							{
								num2 = 17;
								continue;
							}
							return;
						case 4:
							if (!this.ᜉ)
							{
								goto IL_0296;
							}
							goto IL_0174;
						case 5:
							flag = true;
							this.ᜉ = true;
							num2 = 1;
							continue;
						case 6:
							flag2 = false;
							goto IL_0194;
						case 7:
						{
							Paragraph paragraph = (ltWidget.ᜂ() as sprᴛ).ᜁ() as Paragraph;
							int count = paragraph.ChildObjects.Count;
							int num3 = 0;
							num2 = 8;
							continue;
						}
						case 8:
							goto IL_00D5;
						case 9:
							if (ltWidget.ᜂ() is sprᴛ)
							{
								num2 = 22;
								continue;
							}
							goto IL_0174;
						case 10:
							if ((ltWidget.ᜂ() as sprᴛ).ᜁ() is Paragraph)
							{
								num2 = 7;
								continue;
							}
							goto IL_0174;
						case 11:
							if (ltWidget.ᜊ().Count > 0)
							{
								num2 = 23;
								continue;
							}
							num2 = 6;
							continue;
						case 12:
						{
							Paragraph paragraph;
							int count;
							if (paragraph.ChildObjects[count - 1 - (ltWidget.ᜂ() as sprᴛ).ᜂ()].DocumentObjectType.ToString() == ClipboardData.b("\u2e6bᱭᕯ፱έ", num))
							{
								num2 = 20;
								continue;
							}
							goto IL_0174;
						}
						case 13:
							return;
						case 14:
						{
							if (true)
							{
							}
							int count;
							if (count > (ltWidget.ᜂ() as sprᴛ).ᜂ())
							{
								num2 = 2;
								continue;
							}
							goto IL_0174;
						}
						case 15:
						{
							int num3;
							if (num3 >= ltWidget.ᜊ().Count)
							{
								num2 = 18;
								continue;
							}
							sprᦰ sprᦰ = ltWidget.ᜊ()[num3];
							dc.ᜅ(sprᦰ);
							num3++;
							num2 = 21;
							continue;
						}
						case 16:
							flag2 = ltWidget.ᜊ()[0].ᜂ() == this;
							goto IL_0194;
						case 17:
							dc.ᜁ(this, ltWidget);
							num2 = 13;
							continue;
						case 18:
							num2 = 14;
							continue;
						case 19:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0296;
							default:
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						case 20:
						{
							Paragraph paragraph;
							int count;
							DocumentObject documentObject = paragraph.ChildObjects[count - 1 - (ltWidget.ᜂ() as sprᴛ).ᜂ()];
							Break @break = documentObject as Break;
							num2 = 0;
							continue;
						}
						case 21:
							goto IL_00D5;
						case 22:
							num2 = 10;
							continue;
						case 23:
							num2 = 16;
							continue;
						}
						break;
						IL_00D5:
						num2 = 15;
						continue;
						IL_0174:
						num2 = 3;
						continue;
						IL_0194:
						flag = flag2;
						num2 = 9;
						continue;
						IL_0296:
						num2 = 5;
					}
				}
				return;
			}
		}

		// Token: 0x060041A7 RID: 16807 RVA: 0x003E00F8 File Offset: 0x003DF0F8
		protected override void CreateLayoutInfo()
		{
			for (;;)
			{
				this.ᜀ = new Paragraph.ᜀ(this);
				int num = 17;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜀ())
						{
							num = 11;
							continue;
						}
						goto IL_028A;
					case 1:
						if (this.RemoveEmpty)
						{
							num = 3;
							continue;
						}
						goto IL_0205;
					case 2:
						num = 7;
						continue;
					case 3:
						this.ᜀ.ᜁ(true);
						num = 5;
						continue;
					case 4:
						if ((base.OwnerTextBody as TableCell).CellFormat.TextDirection != TextDirection.LeftToRight)
						{
							num = 16;
							continue;
						}
						goto IL_0230;
					case 5:
						goto IL_0205;
					case 6:
						num = 13;
						continue;
					case 7:
						if (this.Format.IsFrame)
						{
							num = 15;
							continue;
						}
						return;
					case 8:
						if (this.IsInCell)
						{
							num = 22;
							continue;
						}
						goto IL_0230;
					case 9:
						num = 20;
						continue;
					case 10:
						if (!(base.Owner is TableCell))
						{
							num = 2;
							continue;
						}
						return;
					case 11:
						goto IL_01DF;
					case 12:
						goto IL_028A;
					case 13:
						if (this.BreakCharacterFormat.HasValue(53))
						{
							num = 9;
							continue;
						}
						goto IL_00D9;
					case 14:
						goto IL_00D9;
					case 15:
						this.ᜀ.ᜇ(true);
						num = 19;
						continue;
					case 16:
						this.ᜀ.ᜆ(true);
						if (true)
						{
						}
						num = 21;
						continue;
					case 17:
						if (this.Items.Count == 0)
						{
							num = 6;
							continue;
						}
						goto IL_00D9;
					case 18:
						if (this.Text == string.Empty)
						{
							num = 23;
							continue;
						}
						goto IL_0205;
					case 19:
						return;
					case 20:
						if (!this.BreakCharacterFormat.Hidden)
						{
							num = 14;
							continue;
						}
						goto IL_01DF;
					case 21:
						goto IL_0230;
					case 22:
						goto IL_01AD;
					case 23:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01AD;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					break;
					IL_00D9:
					num = 0;
					continue;
					IL_01AD:
					num = 4;
					continue;
					IL_01DF:
					this.ᜀ.ᜁ(true);
					num = 12;
					continue;
					IL_0205:
					num = 10;
					continue;
					IL_0230:
					num = 18;
					continue;
					IL_028A:
					num = 8;
				}
			}
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x003E03B4 File Offset: 0x003DF3B4
		private new bool ᜀ()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.Items.Count == 0)
					{
						num = 5;
						continue;
					}
					return false;
				case 2:
					if ((base.Owner as TableCell).LastParagraph.Equals(this))
					{
						num = 3;
						continue;
					}
					return false;
				case 3:
					num = 4;
					continue;
				case 4:
					if (base.PreviousSibling != null)
					{
						num = 6;
						continue;
					}
					return false;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004D;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 6:
					goto IL_0072;
				case 7:
					num = 1;
					continue;
				}
				goto IL_0030;
				IL_004D:
				num = 7;
				continue;
				IL_0030:
				if (true)
				{
				}
				if (this.IsInCell)
				{
					goto IL_004D;
				}
				return false;
			}
			IL_0072:
			return base.PreviousSibling is Table;
		}

		// Token: 0x04003381 RID: 13185
		private new const string ᜀ = "Normal";

		// Token: 0x04003382 RID: 13186
		private const int ᜁ = 179;

		// Token: 0x04003383 RID: 13187
		private const int ᜂ = 4094;

		// Token: 0x04003384 RID: 13188
		protected IParagraphStyle m_style;

		// Token: 0x04003385 RID: 13189
		private StringBuilder ᜃ;

		// Token: 0x04003386 RID: 13190
		protected ParagraphFormat m_prFormat;

		// Token: 0x04003387 RID: 13191
		protected ListFormat m_listFormat;

		// Token: 0x04003388 RID: 13192
		protected ParagraphItemCollection m_pItemColl;

		// Token: 0x04003389 RID: 13193
		private new ParagraphItemCollection ᜄ;

		// Token: 0x0400338A RID: 13194
		private bool ᜅ;

		// Token: 0x0400338B RID: 13195
		internal float ᜆ;

		// Token: 0x0400338C RID: 13196
		private CharacterFormat ᜇ;

		// Token: 0x0400338D RID: 13197
		private Body ᜈ;

		// Token: 0x0400338E RID: 13198
		private bool ᜉ;

		// Token: 0x0400338F RID: 13199
		private bool ᜊ;

		// Token: 0x04003390 RID: 13200
		internal bool ᜋ;

		// Token: 0x020004F0 RID: 1264
		internal new class ᜀ : sprℐ
		{
			// Token: 0x060041D3 RID: 16851 RVA: 0x003E04B4 File Offset: 0x003DF4B4
			protected IDocument ᜅ()
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ.Document;
			}

			// Token: 0x060041D4 RID: 16852 RVA: 0x003E04FC File Offset: 0x003DF4FC
			public ᜀ(Paragraph A_0)
				: base(ChildrenLayoutDirection.Horizontal)
			{
				base.\u1712(true);
				this.ᜀ = A_0;
				this.ᜄ();
				this.ᜀ();
				this.ᜁ();
				this.ᜃ();
				this.ᜂ();
			}

			// Token: 0x060041D5 RID: 16853 RVA: 0x003E053C File Offset: 0x003DF53C
			private void ᜄ()
			{
				int num = 15;
				for (;;)
				{
					switch (num)
					{
					case 0:
						base.\u1717(true);
						num = 12;
						continue;
					case 1:
					{
						float num2 = -num2;
						num = 7;
						continue;
					}
					case 2:
						if ((this.ᜀ.Owner.Owner as TableRow).HeightType == TableRowHeightType.Exactly)
						{
							num = 3;
							continue;
						}
						goto IL_0184;
					case 3:
					{
						float num2 = (this.ᜀ.Owner.Owner as TableRow).Height;
						num = 8;
						continue;
					}
					case 4:
					{
						float num2;
						if (num2 > 1f)
						{
							goto IL_01CE;
						}
						return;
					}
					case 5:
					{
						bool flag;
						if (!flag)
						{
							num = 0;
							continue;
						}
						return;
					}
					case 6:
						num = 11;
						continue;
					case 7:
						goto IL_01BB;
					case 8:
					{
						if (true)
						{
						}
						float num2;
						if (num2 < 0f)
						{
							num = 1;
							continue;
						}
						goto IL_01BB;
					}
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01CE;
						default:
						{
							if (false)
							{
							}
							ushort num3 = (ushort)this.ᜀ.Format.FrameHeight;
							bool flag = (num3 & 32768) != 0;
							num = 5;
							continue;
						}
						}
						break;
					case 10:
						if (this.ᜀ != null)
						{
							num = 6;
							continue;
						}
						return;
					case 11:
						if (this.ᜀ.Format.IsFrame)
						{
							num = 9;
							continue;
						}
						return;
					case 12:
						goto IL_01B9;
					case 13:
						num = 2;
						continue;
					case 14:
						goto IL_01D9;
					}
					if (this.ᜀ.IsInCell)
					{
						num = 13;
						continue;
					}
					IL_0184:
					num = 10;
					continue;
					IL_01BB:
					num = 4;
					continue;
					IL_01CE:
					num = 14;
				}
				IL_01B9:
				return;
				IL_01D9:
				base.\u1717(true);
			}

			// Token: 0x060041D6 RID: 16854 RVA: 0x003E0738 File Offset: 0x003DF738
			private void ᜃ()
			{
				switch (0)
				{
				default:
				{
					int num = 71;
					for (;;)
					{
						ListLevel listLevel;
						ListFormat listFormat;
						ListLevel listLevel2;
						switch (num)
						{
						case 0:
						{
							ListStyle currentListStyle;
							if (currentListStyle.Levels.Count <= 0)
							{
								num = 57;
								continue;
							}
							num = 46;
							continue;
						}
						case 1:
							goto IL_0540;
						case 2:
						{
							ParagraphStyle paragraphStyle;
							base.ᜃ(paragraphStyle.ListFormat.ListLevelNumber);
							num = 51;
							continue;
						}
						case 3:
							base.ᜃ(listLevel.ParagraphFormat.FirstLineIndent);
							num = 53;
							continue;
						case 4:
							num = 56;
							continue;
						case 5:
						{
							ParagraphStyle paragraphStyle;
							base.ᜃ(paragraphStyle.ParagraphFormat.FirstLineIndent);
							num = 43;
							continue;
						}
						case 6:
							goto IL_024F;
						case 7:
							if (this.ᜀ.ListFormat.ListType != ListType.NoList)
							{
								num = 18;
								continue;
							}
							num = 60;
							continue;
						case 8:
							if (base.ᜤ().PropertiesHash.ContainsKey(7))
							{
								num = 78;
								continue;
							}
							goto IL_0759;
						case 9:
							if (listFormat.CurrentListStyle != null)
							{
								num = 77;
								continue;
							}
							return;
						case 10:
							num = 68;
							continue;
						case 11:
						{
							ParagraphStyle paragraphStyle;
							if (paragraphStyle.ParagraphFormat.HasValue(5))
							{
								num = 5;
								continue;
							}
							goto IL_04BE;
						}
						case 12:
							if (this.ᜀ.ListFormat.ListType == ListType.NoList)
							{
								num = 59;
								continue;
							}
							goto IL_04BE;
						case 13:
						{
							if (this.ᜀ.SectionEndMark)
							{
								num = 42;
								continue;
							}
							listFormat = null;
							ParagraphStyle paragraphStyle = this.ᜀ.ParaStyle;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0748;
							default:
								if (false)
								{
								}
								num = 7;
								continue;
							}
							break;
						}
						case 14:
							if (listFormat != null)
							{
								num = 25;
								continue;
							}
							return;
						case 15:
							goto IL_06A8;
						case 16:
							if (base.\u171B() < 0f)
							{
								num = 55;
								continue;
							}
							goto IL_0415;
						case 17:
							goto IL_095C;
						case 18:
							listFormat = this.ᜀ.ListFormat;
							num = 54;
							continue;
						case 19:
						{
							ParagraphStyle paragraphStyle;
							if (paragraphStyle.ListFormat.HasKey(0))
							{
								num = 2;
								continue;
							}
							goto IL_064A;
						}
						case 20:
							base.ᜰ().ᜂ((double)listLevel.ParagraphFormat.LeftIndent);
							num = 27;
							continue;
						case 21:
							base.ᜃ(this.ᜀ.ListFormat.ListLevelNumber);
							num = 41;
							continue;
						case 22:
						{
							spr\u177D spr_u177D = null;
							num = 47;
							continue;
						}
						case 23:
							if (base.ᜰ().ᜃ() == 0.0)
							{
								num = 73;
								continue;
							}
							goto IL_0415;
						case 24:
							if (listLevel.ParagraphFormat.HasValue(5))
							{
								num = 3;
								continue;
							}
							goto IL_0185;
						case 25:
							num = 9;
							continue;
						case 26:
							goto IL_093F;
						case 27:
							goto IL_01B8;
						case 28:
						{
							spr\u177D spr_u177D = (this.ᜅ() as Document).ListOverrides.ᜀ(listFormat.LFOStyleName);
							num = 63;
							continue;
						}
						case 29:
							if (this.ᜀ.ListFormat.ListType == ListType.NoList)
							{
								num = 4;
								continue;
							}
							goto IL_0540;
						case 30:
						{
							spr\u177D spr_u177D;
							if (spr_u177D != null)
							{
								num = 58;
								continue;
							}
							goto IL_09EA;
						}
						case 31:
						{
							spr\u177D spr_u177D;
							listLevel = spr_u177D.ᜃ().ᜀ(base.\u171D()).OverrideListLevel;
							goto IL_0748;
						}
						case 32:
							goto IL_05D5;
						case 33:
						{
							spr\u177D spr_u177D;
							if (spr_u177D.ᜃ().ᜁ(base.\u171D()))
							{
								num = 10;
								continue;
							}
							goto IL_09EA;
						}
						case 34:
							if (this.ᜀ.Format.HasValue(5))
							{
								num = 52;
								continue;
							}
							goto IL_05D5;
						case 35:
						{
							ListStyle currentListStyle;
							if (currentListStyle.ListType != ListType.Numbered)
							{
								num = 61;
								continue;
							}
							goto IL_06A8;
						}
						case 36:
							return;
						case 37:
							this.ᜀ(listLevel);
							num = 70;
							continue;
						case 38:
							if (this.ᜀ.Format.HasValue(2))
							{
								num = 45;
								continue;
							}
							goto IL_095C;
						case 39:
							num = 69;
							continue;
						case 40:
							if (listLevel != null)
							{
								num = 22;
								continue;
							}
							return;
						case 41:
							goto IL_064A;
						case 42:
							return;
						case 43:
							if (true)
							{
							}
							goto IL_04BE;
						case 44:
						{
							ParagraphStyle paragraphStyle;
							listFormat = paragraphStyle.ListFormat;
							num = 6;
							continue;
						}
						case 45:
							base.ᜰ().ᜂ((double)this.ᜀ.Format.LeftIndent);
							num = 17;
							continue;
						case 46:
						{
							ListStyle currentListStyle;
							listLevel2 = currentListStyle.GetNearLevel(base.\u171D());
							goto IL_0573;
						}
						case 47:
							if (listFormat.LFOStyleName != null)
							{
								num = 39;
								continue;
							}
							goto IL_04F1;
						case 48:
							num = 13;
							continue;
						case 49:
						{
							ParagraphStyle paragraphStyle;
							base.ᜰ().ᜂ((double)paragraphStyle.ParagraphFormat.LeftIndent);
							num = 1;
							continue;
						}
						case 50:
							goto IL_09EA;
						case 51:
							goto IL_064A;
						case 52:
							base.ᜃ(this.ᜀ.Format.FirstLineIndent);
							num = 32;
							continue;
						case 53:
							goto IL_0185;
						case 54:
							goto IL_024F;
						case 55:
							num = 23;
							continue;
						case 56:
						{
							ParagraphStyle paragraphStyle;
							if (paragraphStyle.ParagraphFormat.HasValue(2))
							{
								num = 49;
								continue;
							}
							goto IL_0540;
						}
						case 57:
							num = 72;
							continue;
						case 58:
							num = 33;
							continue;
						case 59:
							num = 11;
							continue;
						case 60:
						{
							ParagraphStyle paragraphStyle;
							if (paragraphStyle.ListFormat.ListType != ListType.NoList)
							{
								num = 44;
								continue;
							}
							goto IL_024F;
						}
						case 61:
							num = 64;
							continue;
						case 62:
							goto IL_0415;
						case 63:
							goto IL_04F1;
						case 64:
						{
							ListStyle currentListStyle;
							if (currentListStyle.ListType == ListType.Bulleted)
							{
								num = 15;
								continue;
							}
							goto IL_0415;
						}
						case 65:
							if (listLevel.FollowCharacter == FollowCharacterType.Tab)
							{
								num = 37;
								continue;
							}
							this.ᜁ(listLevel);
							num = 26;
							continue;
						case 66:
							if (listLevel.ParagraphFormat.HasValue(2))
							{
								num = 20;
								continue;
							}
							goto IL_01B8;
						case 67:
							if (!this.ᜀ.Format.HasValue(2))
							{
								num = 75;
								continue;
							}
							goto IL_0415;
						case 68:
						{
							spr\u177D spr_u177D;
							if (spr_u177D.ᜃ().ᜀ(base.\u171D()).OverrideFormatting)
							{
								num = 31;
								continue;
							}
							goto IL_09EA;
						}
						case 69:
							if (listFormat.LFOStyleName.Length > 0)
							{
								num = 28;
								continue;
							}
							goto IL_04F1;
						case 70:
							goto IL_093F;
						case 72:
							listLevel2 = null;
							goto IL_0573;
						case 73:
							num = 67;
							continue;
						case 74:
							goto IL_0759;
						case 75:
							base.ᜰ().ᜂ((double)Math.Abs(base.\u171B()));
							num = 62;
							continue;
						case 76:
							if (this.ᜀ.ListFormat.HasKey(0))
							{
								num = 21;
								continue;
							}
							num = 19;
							continue;
						case 77:
						{
							ListStyle currentListStyle = listFormat.CurrentListStyle;
							base.ᜃ(0);
							num = 76;
							continue;
						}
						case 78:
							base.ᜤ().UnderlineStyle = UnderlineStyle.None;
							base.ᜤ().PropertiesHash.Remove(7);
							num = 74;
							continue;
						}
						if (!this.ᜀ.ListFormat.IsEmptyList)
						{
							num = 48;
							continue;
						}
						break;
						IL_0185:
						num = 12;
						continue;
						IL_01B8:
						num = 29;
						continue;
						IL_024F:
						num = 14;
						continue;
						IL_0415:
						base.ᜀ((this.ᜅ() as Document).ᜀ(this.ᜀ, listFormat, listLevel));
						base.ᜀ(new CharacterFormat(this.ᜅ()));
						base.ᜤ().ImportContainer(this.ᜀ.BreakCharacterFormat);
						base.ᜤ().ᜃ(this.ᜀ.BreakCharacterFormat);
						base.ᜤ().ApplyBase(this.ᜀ.BreakCharacterFormat.BaseFormat);
						num = 8;
						continue;
						IL_04BE:
						num = 34;
						continue;
						IL_04F1:
						num = 30;
						continue;
						IL_0540:
						num = 38;
						continue;
						IL_0573:
						listLevel = listLevel2;
						num = 40;
						continue;
						IL_05D5:
						num = 16;
						continue;
						IL_064A:
						num = 0;
						continue;
						IL_06A8:
						num = 66;
						continue;
						IL_0748:
						num = 50;
						continue;
						IL_0759:
						this.ᜀ(listLevel.CharacterFormat, base.ᜤ());
						num = 65;
						continue;
						IL_093F:
						base.ᜀ(listLevel.NumberAlignment);
						num = 36;
						continue;
						IL_095C:
						num = 24;
						continue;
						IL_09EA:
						num = 35;
					}
					return;
				}
				}
			}

			// Token: 0x060041D7 RID: 16855 RVA: 0x003E1158 File Offset: 0x003E0158
			private void ᜁ(ListLevel A_0)
			{
				int num = 15;
				switch (0)
				{
				default:
				{
					spr\u19E0 spr_u19E;
					float num2;
					for (;;)
					{
						spr_u19E = new spr\u19E0();
						SizeF sizeF = spr_u19E.ᜁ(base.ᜡ(), base.ᜤ().Font, null);
						num2 = 0f;
						int num3 = 3;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_00A3;
							case 1:
								goto IL_00C7;
							case 2:
								if (A_0.FollowCharacter == FollowCharacterType.Space)
								{
									num3 = 1;
									continue;
								}
								goto IL_0167;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00F9;
								default:
									if (false)
									{
									}
									if (A_0.NumberAlignment == ListNumberAlignment.Left)
									{
										num3 = 5;
										continue;
									}
									if (true)
									{
									}
									num3 = 7;
									continue;
								}
								break;
							case 4:
								goto IL_00F9;
							case 5:
								num2 = sizeF.Width;
								num3 = 4;
								continue;
							case 6:
								num2 = sizeF.Width / 2f;
								num3 = 0;
								continue;
							case 7:
								if (A_0.NumberAlignment == ListNumberAlignment.Center)
								{
									num3 = 6;
									continue;
								}
								goto IL_00A3;
							}
							break;
							IL_00A3:
							num3 = 2;
							continue;
							IL_00F9:
							goto IL_00A3;
						}
					}
					IL_00C7:
					base.ᜅ(num2 + spr_u19E.ᜁ(ClipboardData.b("啴", num), base.ᜤ().Font, null).Width);
					return;
					IL_0167:
					base.ᜅ(num2);
					return;
				}
				}
			}

			// Token: 0x060041D8 RID: 16856 RVA: 0x003E12D4 File Offset: 0x003E02D4
			private void ᜀ(ListLevel A_0)
			{
				Paragraph.ᜁ ᜁ;
				for (;;)
				{
					ᜁ = new Paragraph.ᜁ(this.ᜀ);
					ᜁ.ᜀ(this.ᜀ.ParaStyle.ParagraphFormat);
					ᜁ.ᜀ(A_0.ParagraphFormat);
					spr\u19E0 spr_u19E = new spr\u19E0();
					SizeF sizeF = spr_u19E.ᜁ(base.ᜡ(), base.ᜤ().Font, null);
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.ᜀ(ᜁ, sizeF.Width / 2f);
							num = 1;
							continue;
						case 1:
							goto IL_00AD;
						case 2:
							if (A_0.NumberAlignment == ListNumberAlignment.Center)
							{
								num = 0;
								continue;
							}
							this.ᜀ(ᜁ, 0f);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00AD;
							default:
								if (false)
								{
								}
								num = 6;
								continue;
							}
							break;
						case 3:
							this.ᜀ(ᜁ, sizeF.Width);
							num = 5;
							continue;
						case 4:
							if (A_0.NumberAlignment == ListNumberAlignment.Left)
							{
								num = 3;
								continue;
							}
							num = 2;
							continue;
						case 5:
							goto IL_00EC;
						case 6:
							goto IL_0133;
						}
						break;
					}
				}
				IL_00AD:
				goto IL_0135;
				IL_00EC:
				if (true)
				{
				}
				IL_0133:
				IL_0135:
				base.ᜀ(ᜁ.ᜃ);
			}

			// Token: 0x060041D9 RID: 16857 RVA: 0x003E1424 File Offset: 0x003E0424
			private void ᜀ(Paragraph.ᜁ A_0, float A_1)
			{
				int num = 7;
				float num3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_01BF;
					case 1:
						num = 14;
						continue;
					case 2:
						goto IL_0083;
					case 3:
						num = 11;
						continue;
					case 4:
						num = 5;
						continue;
					case 5:
						if (A_0.ᜃ.ᜂ() != 0f)
						{
							num = 0;
							continue;
						}
						goto IL_0085;
					case 6:
						goto IL_0097;
					case 8:
						num = 12;
						continue;
					case 9:
						if (A_1 <= Math.Abs(base.\u171B()))
						{
							num = 3;
							continue;
						}
						goto IL_0151;
					case 10:
						goto IL_015C;
					case 11:
						if ((this.ᜅ() as Document).UseHangingIndentAsListTab)
						{
							num = 4;
							continue;
						}
						goto IL_0151;
					case 12:
						if (A_1 <= Math.Abs(base.\u171B()))
						{
							num = 2;
							continue;
						}
						goto IL_017E;
					case 13:
						goto IL_0192;
					case 14:
						if ((this.ᜅ() as Document).UseHangingIndentAsListTab)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015C;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						break;
					}
					if (base.ᜢ() >= A_1)
					{
						num = 1;
						continue;
					}
					IL_0097:
					float num2 = (float)((double)A_1 + base.ᜰ().ᜃ() + (double)base.\u171B());
					num3 = (float)A_0.ᜀ((double)num2, null);
					if (true)
					{
					}
					num = 9;
					continue;
					IL_0151:
					num = 10;
					continue;
					IL_015C:
					if (A_0.ᜃ.ᜂ() == 0f)
					{
						num = 8;
						continue;
					}
					IL_017E:
					base.ᜅ(A_1 + num3);
					num = 13;
				}
				IL_0083:
				base.ᜅ(Math.Min(A_1 + num3, Math.Abs(base.\u171B())));
				return;
				IL_0085:
				base.ᜅ(Math.Abs(base.\u171B()));
				return;
				IL_0192:
				return;
				IL_01BF:
				base.ᜅ(Math.Min(A_1 + num3, Math.Abs(base.\u171B())));
			}

			// Token: 0x060041DA RID: 16858 RVA: 0x003E1644 File Offset: 0x003E0644
			private void ᜀ(CharacterFormat A_0, CharacterFormat A_1)
			{
				int num = 53;
				for (;;)
				{
					switch (num)
					{
					case 0:
						A_1.TextBackgroundColor = A_0.TextBackgroundColor;
						num = 59;
						continue;
					case 1:
						goto IL_0295;
					case 2:
						if (A_0.HasValue(4))
						{
							num = 13;
							continue;
						}
						goto IL_016F;
					case 3:
						A_1.FieldVanish = A_0.FieldVanish;
						num = 15;
						continue;
					case 4:
						goto IL_05EE;
					case 5:
						goto IL_05AD;
					case 6:
						if (A_0.HasValue(59))
						{
							num = 40;
							continue;
						}
						goto IL_0339;
					case 7:
						goto IL_022E;
					case 8:
						if (A_0.HasValue(2))
						{
							num = 34;
							continue;
						}
						goto IL_041A;
					case 9:
						if (A_0.HasValue(50))
						{
							num = 12;
							continue;
						}
						goto IL_0295;
					case 10:
						goto IL_041A;
					case 11:
						A_1.CharacterSpacing = A_0.CharacterSpacing;
						num = 57;
						continue;
					case 12:
						A_1.IsShadow = A_0.IsShadow;
						num = 1;
						continue;
					case 13:
						A_1.Bold = A_0.Bold;
						num = 52;
						continue;
					case 14:
						A_1.Italic = A_0.Italic;
						num = 7;
						continue;
					case 15:
						goto IL_01EA;
					case 16:
						goto IL_0469;
					case 17:
						if (A_0.HasValue(55))
						{
							num = 31;
							continue;
						}
						return;
					case 18:
						if (A_0.HasValue(14))
						{
							num = 47;
							continue;
						}
						goto IL_0585;
					case 19:
						goto IL_0147;
					case 20:
						goto IL_0339;
					case 21:
						goto IL_0441;
					case 22:
						if (A_0.HasValue(53))
						{
							num = 46;
							continue;
						}
						goto IL_05AD;
					case 23:
						if (A_0.HasValue(5))
						{
							num = 14;
							continue;
						}
						goto IL_022E;
					case 24:
						A_1.Engrave = A_0.Engrave;
						num = 50;
						continue;
					case 25:
						A_1.SubSuperScript = A_0.SubSuperScript;
						num = 36;
						continue;
					case 26:
						goto IL_0311;
					case 27:
						A_1.Bidi = true;
						A_1.FontNameBidi = A_0.FontNameBidi;
						A_1.FontSizeBidi = A_0.FontSizeBidi;
						num = 21;
						continue;
					case 28:
						A_1.UnderlineStyle = A_0.UnderlineStyle;
						num = 26;
						continue;
					case 29:
						if (A_0.HasValue(63))
						{
							num = 48;
							continue;
						}
						goto IL_0469;
					case 30:
						if (A_0.HasValue(52))
						{
							num = 24;
							continue;
						}
						goto IL_04D2;
					case 31:
						A_1.IsSmallCaps = A_0.IsSmallCaps;
						if (true)
						{
						}
						num = 45;
						continue;
					case 32:
						if (A_0.HasValue(7))
						{
							num = 28;
							continue;
						}
						goto IL_0311;
					case 33:
						A_1.FontSize = A_0.FontSize;
						num = 49;
						continue;
					case 34:
						A_1.FontName = A_0.FontName;
						num = 10;
						continue;
					case 35:
						if (!A_0.Bidi)
						{
							goto IL_0441;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 27;
							continue;
						}
						break;
					case 36:
						goto IL_0631;
					case 37:
						if (A_0.HasValue(1))
						{
							num = 58;
							continue;
						}
						goto IL_05EE;
					case 38:
						goto IL_036B;
					case 39:
						if (A_0.HasValue(51))
						{
							num = 42;
							continue;
						}
						goto IL_0147;
					case 40:
						A_1.BoldBidi = A_0.BoldBidi;
						num = 20;
						continue;
					case 41:
						if (A_0.HasValue(10))
						{
							num = 25;
							continue;
						}
						goto IL_0631;
					case 42:
						A_1.Emboss = A_0.Emboss;
						num = 19;
						continue;
					case 43:
						if (A_0.HasValue(54))
						{
							num = 51;
							continue;
						}
						goto IL_036B;
					case 44:
						if (A_0.HasValue(9))
						{
							num = 0;
							continue;
						}
						goto IL_011F;
					case 45:
						return;
					case 46:
						A_1.Hidden = A_0.Hidden;
						num = 5;
						continue;
					case 47:
						A_1.DoubleStrike = A_0.DoubleStrike;
						num = 54;
						continue;
					case 48:
						A_1.HighlightColor = A_0.HighlightColor;
						num = 16;
						continue;
					case 49:
						goto IL_04FA;
					case 50:
						goto IL_04D2;
					case 51:
						A_1.AllCaps = A_0.AllCaps;
						num = 38;
						continue;
					case 52:
						goto IL_016F;
					case 54:
						goto IL_0585;
					case 55:
						if (A_0.HasValue(109))
						{
							num = 3;
							continue;
						}
						goto IL_01EA;
					case 56:
						if (A_0.HasValue(18))
						{
							num = 11;
							continue;
						}
						goto IL_04AD;
					case 57:
						goto IL_04AD;
					case 58:
						A_1.TextColor = A_0.TextColor;
						num = 4;
						continue;
					case 59:
						goto IL_011F;
					}
					if (A_0.HasValue(3))
					{
						num = 33;
						continue;
					}
					goto IL_04FA;
					IL_011F:
					num = 43;
					continue;
					IL_0147:
					num = 30;
					continue;
					IL_016F:
					num = 23;
					continue;
					IL_01EA:
					num = 22;
					continue;
					IL_022E:
					num = 32;
					continue;
					IL_0295:
					num = 56;
					continue;
					IL_0311:
					num = 29;
					continue;
					IL_0339:
					num = 55;
					continue;
					IL_036B:
					num = 35;
					continue;
					IL_041A:
					num = 2;
					continue;
					IL_0441:
					num = 6;
					continue;
					IL_0469:
					num = 9;
					continue;
					IL_04AD:
					num = 18;
					continue;
					IL_04D2:
					num = 41;
					continue;
					IL_04FA:
					num = 37;
					continue;
					IL_0585:
					num = 39;
					continue;
					IL_05AD:
					num = 17;
					continue;
					IL_05EE:
					num = 8;
					continue;
					IL_0631:
					num = 44;
				}
			}

			// Token: 0x060041DB RID: 16859 RVA: 0x003E1CC8 File Offset: 0x003E0CC8
			private void ᜂ()
			{
				for (;;)
				{
					Borders borders = this.ᜀ.Format.Borders;
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if ((this.ᜀ.PreviousSibling as Paragraph).Format.Borders.Bottom.LineWidth > 0f)
							{
								num = 9;
								continue;
							}
							return;
						case 1:
							num = 0;
							continue;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0299;
							default:
								goto IL_020B;
							}
							break;
						case 3:
							if (this.ᜀ.PreviousSibling is Paragraph)
							{
								num = 7;
								continue;
							}
							return;
						case 4:
							if (!borders.NoBorder)
							{
								num = 10;
								continue;
							}
							goto IL_0299;
						case 5:
							num = 6;
							continue;
						case 6:
							if ((this.ᜀ.PreviousSibling as Paragraph).Format.Borders.Bottom.BorderType != BorderStyle.None)
							{
								num = 1;
								continue;
							}
							return;
						case 7:
							num = 8;
							continue;
						case 8:
							if ((this.ᜀ.PreviousSibling as Paragraph).Format.Borders.Bottom.BorderType != BorderStyle.Cleared)
							{
								num = 5;
								continue;
							}
							return;
						case 9:
						{
							spr\u2326 spr_u = base.ᜭ();
							spr_u.ᜁ(spr_u.ᜁ() + (double)(this.ᜀ.PreviousSibling as Paragraph).Format.Borders.Bottom.LineWidth);
							num = 2;
							continue;
						}
						case 10:
							num = 11;
							continue;
						case 11:
							if (!this.ᜀ.SectionEndMark)
							{
								num = 12;
								continue;
							}
							goto IL_0299;
						case 12:
						{
							spr\u2326 spr_u2 = base.ᜭ();
							spr_u2.ᜂ(spr_u2.ᜃ() + (double)(borders.Left.LineWidth + borders.Left.Space));
							spr\u2326 spr_u3 = base.ᜭ();
							spr_u3.ᜃ(spr_u3.ᜂ() + (double)(borders.Right.LineWidth + borders.Right.Space));
							spr\u2326 spr_u4 = base.ᜭ();
							spr_u4.ᜁ(spr_u4.ᜁ() + (double)(borders.Top.LineWidth + borders.Top.Space));
							spr\u2326 spr_u5 = base.ᜭ();
							spr_u5.ᜀ(spr_u5.ᜀ() + (double)(borders.Bottom.LineWidth + borders.Bottom.Space));
							num = 13;
							continue;
						}
						case 13:
							goto IL_0299;
						}
						break;
						IL_0299:
						num = 3;
					}
				}
				IL_020B:
				if (true)
				{
				}
				if (false)
				{
				}
			}

			// Token: 0x060041DC RID: 16860 RVA: 0x003E1FA0 File Offset: 0x003E0FA0
			private void ᜁ()
			{
				switch (0)
				{
				default:
				{
					bool flag3;
					bool flag4;
					ParagraphFormat format;
					for (;;)
					{
						IDocumentObject documentObject = this.ᜀ.Owner;
						int num = 6;
						for (;;)
						{
							ISection section;
							Body body;
							bool flag;
							bool flag2;
							ISection section2;
							IParagraph paragraph;
							switch (num)
							{
							case 0:
								if (section.BreakCode != SectionBreakType.NewPage)
								{
									num = 8;
									continue;
								}
								goto IL_02ED;
							case 1:
								if (body != null)
								{
									num = 16;
									continue;
								}
								goto IL_048D;
							case 2:
								flag = true;
								goto IL_030B;
							case 3:
								num = 10;
								continue;
							case 4:
								num = 24;
								continue;
							case 5:
								if (this.ᜀ.NextSibling is Table)
								{
									num = 11;
									continue;
								}
								goto IL_0422;
							case 6:
								goto IL_00E9;
							case 7:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0326;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							case 8:
								num = 17;
								continue;
							case 9:
								if (flag2)
								{
									num = 7;
									continue;
								}
								num = 38;
								continue;
							case 10:
								if (documentObject.DocumentObjectType == DocumentObjectType.Body)
								{
									num = 31;
									continue;
								}
								documentObject = documentObject.Owner;
								num = 27;
								continue;
							case 11:
								num = 39;
								continue;
							case 12:
								num = 21;
								continue;
							case 13:
								num = 5;
								continue;
							case 14:
								goto IL_04A6;
							case 15:
								flag = section.BreakCode == SectionBreakType.NoBreak;
								goto IL_030B;
							case 16:
							{
								flag2 = body.Paragraphs.IndexOf(this.ᜀ) == body.Paragraphs.Count - 1;
								int num2 = this.ᜅ().Sections.IndexOf(body.Owner);
								num = 29;
								continue;
							}
							case 17:
								if (section.BreakCode != SectionBreakType.Oddpage)
								{
									num = 12;
									continue;
								}
								goto IL_02ED;
							case 18:
								goto IL_0454;
							case 19:
								section2 = null;
								goto IL_0209;
							case 20:
								if (paragraph != null)
								{
									num = 35;
									continue;
								}
								goto IL_048D;
							case 21:
								if (section.BreakCode != SectionBreakType.EvenPage)
								{
									num = 30;
									continue;
								}
								goto IL_02ED;
							case 22:
								if (true)
								{
								}
								num = 19;
								continue;
							case 23:
								goto IL_0454;
							case 24:
								if (!this.ᜀ.IsInCell)
								{
									num = 13;
									continue;
								}
								goto IL_048D;
							case 25:
								goto IL_031A;
							case 26:
								num = 9;
								continue;
							case 27:
								goto IL_00E9;
							case 28:
							{
								int num2;
								section2 = this.ᜅ().Sections[num2 + 1];
								goto IL_0209;
							}
							case 29:
							{
								int num2;
								if (num2 + 1 >= this.ᜀ.Document.Sections.Count)
								{
									num = 22;
									continue;
								}
								num = 28;
								continue;
							}
							case 30:
								num = 15;
								continue;
							case 31:
								goto IL_0129;
							case 32:
								goto IL_0326;
							case 33:
								if (section != null)
								{
									num = 26;
									continue;
								}
								goto IL_031A;
							case 34:
								paragraph = (this.ᜀ.NextSibling as Table).Rows[0].Cells[0].Paragraphs[0];
								num = 18;
								continue;
							case 35:
								flag3 = paragraph.Format.PageBreakBefore;
								num = 36;
								continue;
							case 36:
								goto IL_048D;
							case 37:
								if (documentObject != null)
								{
									num = 3;
									continue;
								}
								goto IL_0129;
							case 38:
								flag = false;
								goto IL_030B;
							case 39:
								if ((this.ᜀ.NextSibling as Table).Rows[0].Cells[0].Paragraphs.Count > 0)
								{
									num = 34;
									continue;
								}
								goto IL_0422;
							}
							break;
							IL_00E9:
							num = 37;
							continue;
							IL_0129:
							body = documentObject as Body;
							flag4 = false;
							flag3 = false;
							paragraph = null;
							num = 1;
							continue;
							IL_0209:
							section = section2;
							num = 33;
							continue;
							IL_02ED:
							num = 2;
							continue;
							IL_030B:
							flag4 = flag;
							num = 25;
							continue;
							IL_031A:
							num = 32;
							continue;
							IL_0326:
							if (!flag2)
							{
								num = 4;
								continue;
							}
							goto IL_048D;
							IL_0422:
							int num3 = body.Paragraphs.IndexOf(this.ᜀ);
							paragraph = body.Paragraphs[num3 + 1];
							num = 23;
							continue;
							IL_0454:
							num = 20;
							continue;
							IL_048D:
							format = this.ᜀ.Format;
							num = 14;
						}
					}
					IL_04A6:
					base.ᜌ(format.PageBreakAfter || flag3 || format.IsColumnBreakAfter || flag4);
					return;
				}
				}
			}

			// Token: 0x060041DD RID: 16861 RVA: 0x003E247C File Offset: 0x003E147C
			private void ᜀ()
			{
				int num = 10;
				switch (0)
				{
				default:
					for (;;)
					{
						ParagraphFormat format = this.ᜀ.Format;
						ParagraphStyle paragraphStyle = this.ᜀ.GetStyle();
						int num2 = 79;
						for (;;)
						{
							ParagraphFormat paragraphFormat;
							switch (num2)
							{
							case 0:
								goto IL_0373;
							case 1:
							{
								float? num3;
								base.ᜰ().ᜂ((double)num3.Value);
								num2 = 20;
								continue;
							}
							case 2:
							{
								float? num4;
								base.ᜰ().ᜃ((double)num4.Value);
								num2 = 109;
								continue;
							}
							case 3:
								num2 = 119;
								continue;
							case 4:
								num2 = 21;
								continue;
							case 5:
								goto IL_0BEE;
							case 6:
							{
								float? num5;
								if (num5 != null)
								{
									num2 = 108;
									continue;
								}
								goto IL_02E4;
							}
							case 7:
								if (paragraphStyle != null)
								{
									num2 = 35;
									continue;
								}
								goto IL_052A;
							case 8:
							{
								float? num5;
								if (num5 == null)
								{
									num2 = 93;
									continue;
								}
								goto IL_050B;
							}
							case 9:
								if (this.ᜀ.IsInCell)
								{
									num2 = 82;
									continue;
								}
								goto IL_0CF0;
							case 10:
								num2 = 15;
								continue;
							case 11:
								base.ᜰ().ᜁ(0.0);
								num2 = 39;
								continue;
							case 12:
								num2 = 98;
								continue;
							case 13:
								goto IL_0E0F;
							case 14:
								if (paragraphFormat.HasValue(9))
								{
									num2 = 69;
									continue;
								}
								goto IL_050B;
							case 15:
							{
								float? num4;
								if (num4 != null)
								{
									num2 = 46;
									continue;
								}
								goto IL_0DE6;
							}
							case 16:
								goto IL_02BB;
							case 17:
								base.ᜰ().ᜂ(0.0);
								num2 = 117;
								continue;
							case 18:
							{
								float? num6;
								base.ᜰ().ᜁ((double)num6.Value);
								num2 = 105;
								continue;
							}
							case 19:
								num2 = 110;
								continue;
							case 20:
								goto IL_0776;
							case 21:
								if ((this.ᜀ.Owner as TableCell).OwnerRow.OwnerTable != null)
								{
									num2 = 55;
									continue;
								}
								goto IL_0CA3;
							case 22:
								if ((this.ᜀ.Owner as TableCell).OwnerRow.OwnerTable.TableStyleName != null)
								{
									num2 = 99;
									continue;
								}
								goto IL_0CA3;
							case 23:
								if (format.HasValue(5))
								{
									num2 = 38;
									continue;
								}
								goto IL_0A24;
							case 24:
								if (this.ᜀ.Format.IsSpacingAfterAuto)
								{
									num2 = 120;
									continue;
								}
								goto IL_096F;
							case 25:
								goto IL_096F;
							case 26:
								goto IL_0437;
							case 27:
								num2 = 48;
								continue;
							case 28:
								goto IL_06C9;
							case 29:
								goto IL_0831;
							case 30:
								return;
							case 31:
								if (paragraphFormat != null)
								{
									num2 = 59;
									continue;
								}
								goto IL_0E0F;
							case 32:
								num2 = 68;
								continue;
							case 33:
								num2 = 67;
								continue;
							case 34:
								goto IL_02E4;
							case 35:
								num2 = 113;
								continue;
							case 36:
								base.ᜀ(HorizontalAlignment.Left);
								num2 = 26;
								continue;
							case 37:
								num2 = 56;
								continue;
							case 38:
								base.ᜃ(format.FirstLineIndent);
								num2 = 0;
								continue;
							case 39:
								goto IL_03B9;
							case 40:
								goto IL_0A6F;
							case 41:
							{
								float? num3;
								if (num3 == null)
								{
									num2 = 107;
									continue;
								}
								goto IL_0325;
							}
							case 42:
								goto IL_0BEE;
							case 43:
								base.ᜰ().ᜁ(0.0);
								num2 = 103;
								continue;
							case 44:
								goto IL_06C9;
							case 45:
								if (base.ᜠ() == HorizontalAlignment.Right)
								{
									num2 = 36;
									continue;
								}
								goto IL_0437;
							case 46:
								num2 = 51;
								continue;
							case 47:
							{
								float? num4;
								if (num4 != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_058E;
							}
							case 48:
								if (this.ᜀ.Format.IsSpacingBeforeAuto)
								{
									num2 = 104;
									continue;
								}
								goto IL_0CF0;
							case 49:
							{
								float? num4;
								if (num4 == null)
								{
									num2 = 33;
									continue;
								}
								goto IL_0A6F;
							}
							case 50:
								goto IL_050B;
							case 51:
							{
								float? num6;
								if (num6 != null)
								{
									num2 = 37;
									continue;
								}
								goto IL_0DE6;
							}
							case 52:
								if (paragraphFormat.HasValue(8))
								{
									num2 = 87;
									continue;
								}
								goto IL_02BB;
							case 53:
							{
								float? num6;
								if (num6 == null)
								{
									num2 = 54;
									continue;
								}
								goto IL_02BB;
							}
							case 54:
								num2 = 52;
								continue;
							case 55:
								num2 = 22;
								continue;
							case 56:
							{
								float? num5;
								if (num5 != null)
								{
									num2 = 13;
									continue;
								}
								goto IL_0DE6;
							}
							case 57:
								if (format.HasKey(5))
								{
									num2 = 118;
									continue;
								}
								goto IL_0A24;
							case 58:
								num2 = 77;
								continue;
							case 59:
								num2 = 80;
								continue;
							case 60:
								if (format.IsContextualSpacing)
								{
									num2 = 58;
									continue;
								}
								goto IL_02E4;
							case 61:
								if (this.ᜀ.SectionEndMark)
								{
									num2 = 73;
									continue;
								}
								return;
							case 62:
								if ((this.ᜀ.PreviousSibling as Paragraph).StyleName == this.ᜀ.StyleName)
								{
									num2 = 43;
									continue;
								}
								goto IL_079F;
							case 63:
							{
								float? num4 = new float?(paragraphFormat.RightIndent);
								num2 = 40;
								continue;
							}
							case 64:
								goto IL_0373;
							case 65:
								if (paragraphFormat.HasValue(2))
								{
									num2 = 66;
									continue;
								}
								goto IL_0325;
							case 66:
							{
								float? num3 = new float?(paragraphFormat.LeftIndent);
								num2 = 70;
								continue;
							}
							case 67:
								if (paragraphFormat.HasValue(3))
								{
									num2 = 63;
									continue;
								}
								goto IL_0A6F;
							case 68:
								if ((this.ᜀ.NextSibling as Paragraph).StyleName == this.ᜀ.StyleName)
								{
									num2 = 116;
									continue;
								}
								goto IL_02E4;
							case 69:
							{
								float? num5 = new float?(paragraphFormat.AfterSpacing);
								num2 = 50;
								continue;
							}
							case 70:
								goto IL_0325;
							case 71:
								goto IL_02E4;
							case 72:
								num2 = 62;
								continue;
							case 73:
								base.ᜰ().ᜁ(0.0);
								base.ᜰ().ᜀ(0.0);
								num2 = 30;
								continue;
							case 74:
								if (format.IsBidi)
								{
									num2 = 106;
									continue;
								}
								goto IL_0437;
							case 75:
								if ((this.ᜀ.Owner as TableCell).OwnerRow != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_0CA3;
							case 76:
							{
								float? num6;
								if (num6 != null)
								{
									num2 = 18;
									continue;
								}
								goto IL_07CC;
							}
							case 77:
								if (this.ᜀ.PreviousSibling != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_079F;
							case 78:
								if ((this.ᜀ.PreviousSibling as Paragraph).Format.AfterSpacing >= this.ᜀ.Format.BeforeSpacing)
								{
									num2 = 11;
									continue;
								}
								base.ᜰ().ᜁ((double)(this.ᜀ.Format.BeforeSpacing - (this.ᜀ.PreviousSibling as Paragraph).Format.AfterSpacing));
								num2 = 94;
								continue;
							case 79:
								if (paragraphStyle == null)
								{
									num2 = 95;
									continue;
								}
								goto IL_0831;
							case 80:
							{
								float? num3;
								if (num3 != null)
								{
									num2 = 10;
									continue;
								}
								goto IL_0DE6;
							}
							case 81:
							{
								float? num3;
								if (num3 != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0776;
							}
							case 82:
								num2 = 88;
								continue;
							case 83:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0CEB;
								default:
									if (false)
									{
									}
									base.ᜀ(HorizontalAlignment.Right);
									num2 = 85;
									continue;
								}
								break;
							case 84:
								if (this.ᜀ.PreviousSibling != null)
								{
									num2 = 19;
									continue;
								}
								goto IL_03B9;
							case 85:
								goto IL_0437;
							case 86:
								base.ᜰ().ᜂ((double)format.LeftIndent);
								num2 = 5;
								continue;
							case 87:
							{
								float? num6 = new float?(paragraphFormat.BeforeSpacing);
								num2 = 16;
								continue;
							}
							case 88:
								if (!(this.ᜀ.OwnerTextBody as TableCell).OwnerRow.OwnerTable.IsTextBox)
								{
									num2 = 111;
									continue;
								}
								goto IL_0CF0;
							case 89:
								goto IL_0373;
							case 90:
								goto IL_0CF0;
							case 91:
								if (this.ᜀ.ListFormat.IsEmptyList)
								{
									num2 = 17;
									continue;
								}
								base.ᜰ().ᜂ((double)format.LeftIndent);
								num2 = 42;
								continue;
							case 92:
								if (this.ᜀ.NextSibling == null)
								{
									num2 = 97;
									continue;
								}
								goto IL_096F;
							case 93:
								num2 = 14;
								continue;
							case 94:
								goto IL_03B9;
							case 95:
								paragraphStyle = this.ᜀ.Document.Styles.FindByName(ClipboardData.b("㹯ᵱٳ᭵\u1977ᙹ", num)) as ParagraphStyle;
								num2 = 29;
								continue;
							case 96:
								if (this.ᜀ.NextSibling != null)
								{
									num2 = 12;
									continue;
								}
								goto IL_02E4;
							case 97:
								num2 = 24;
								continue;
							case 98:
								if (this.ᜀ.NextSibling is Paragraph)
								{
									num2 = 32;
									continue;
								}
								goto IL_02E4;
							case 99:
							{
								float? num3 = null;
								float? num4 = null;
								float? num6 = null;
								float? num5 = null;
								paragraphFormat = format;
								num2 = 44;
								continue;
							}
							case 100:
								num2 = 78;
								continue;
							case 101:
								if (this.ᜀ.Owner is TableCell)
								{
									num2 = 112;
									continue;
								}
								goto IL_0CA3;
							case 102:
								base.ᜃ(format.FirstLineIndent);
								num2 = 89;
								continue;
							case 103:
								goto IL_079F;
							case 104:
								base.ᜰ().ᜁ(0.0);
								num2 = 90;
								continue;
							case 105:
								goto IL_07CC;
							case 106:
								num2 = 115;
								continue;
							case 107:
								num2 = 65;
								continue;
							case 108:
							{
								float? num5;
								base.ᜰ().ᜀ((double)num5.Value);
								num2 = 34;
								continue;
							}
							case 109:
								goto IL_0CEB;
							case 110:
								if (this.ᜀ.PreviousSibling is Paragraph)
								{
									num2 = 100;
									continue;
								}
								goto IL_03B9;
							case 111:
								num2 = 92;
								continue;
							case 112:
								num2 = 75;
								continue;
							case 113:
								if (paragraphStyle.ParagraphFormat != null)
								{
									num2 = 102;
									continue;
								}
								goto IL_052A;
							case 114:
								if (format.HasValue(2))
								{
									num2 = 86;
									continue;
								}
								num2 = 91;
								continue;
							case 115:
								if (base.ᜠ() == HorizontalAlignment.Left)
								{
									num2 = 83;
									continue;
								}
								num2 = 45;
								continue;
							case 116:
								base.ᜰ().ᜀ(0.0);
								num2 = 71;
								continue;
							case 117:
								goto IL_0BEE;
							case 118:
								num2 = 23;
								continue;
							case 119:
								if (this.ᜀ.PreviousSibling is Paragraph)
								{
									num2 = 72;
									continue;
								}
								goto IL_079F;
							case 120:
								if (true)
								{
								}
								base.ᜰ().ᜀ(0.0);
								num2 = 25;
								continue;
							case 121:
								if (this.ᜀ.PreviousSibling == null)
								{
									num2 = 27;
									continue;
								}
								goto IL_0CF0;
							}
							break;
							IL_02BB:
							num2 = 8;
							continue;
							IL_02E4:
							base.ᜎ(format.Keep);
							base.ᜏ(format.KeepFollow);
							num2 = 57;
							continue;
							IL_0325:
							num2 = 49;
							continue;
							IL_0373:
							base.ᜂ(this.ᜀ(this.ᜀ));
							base.ᜀ((HorizontalAlignment)format.HorizontalAlignment);
							num2 = 74;
							continue;
							IL_03B9:
							num2 = 9;
							continue;
							IL_0437:
							num2 = 61;
							continue;
							IL_050B:
							paragraphFormat = paragraphFormat.BaseFormat as ParagraphFormat;
							num2 = 28;
							continue;
							IL_052A:
							base.ᜃ(format.FirstLineIndent);
							num2 = 64;
							continue;
							IL_058E:
							num2 = 76;
							continue;
							IL_0CEB:
							goto IL_058E;
							IL_06C9:
							num2 = 31;
							continue;
							IL_0776:
							num2 = 47;
							continue;
							IL_079F:
							num2 = 96;
							continue;
							IL_07CC:
							num2 = 6;
							continue;
							IL_0831:
							num2 = 101;
							continue;
							IL_096F:
							num2 = 121;
							continue;
							IL_0A24:
							num2 = 7;
							continue;
							IL_0A6F:
							num2 = 53;
							continue;
							IL_0BEE:
							base.ᜰ().ᜃ((double)format.RightIndent);
							base.ᜰ().ᜁ((double)format.BeforeSpacing);
							base.ᜰ().ᜀ((double)format.AfterSpacing);
							num2 = 84;
							continue;
							IL_0CA3:
							num2 = 114;
							continue;
							IL_0CF0:
							num2 = 60;
							continue;
							IL_0DE6:
							num2 = 41;
							continue;
							IL_0E0F:
							num2 = 81;
						}
					}
					return;
				}
			}

			// Token: 0x060041DE RID: 16862 RVA: 0x003E33A0 File Offset: 0x003E23A0
			private float ᜀ(Paragraph A_0)
			{
				float num;
				for (;;)
				{
					IL_0020:
					num = 0f;
					spr\u19E0 spr_u19E = new spr\u19E0();
					for (;;)
					{
						IL_002C:
						int num2 = 2;
						for (;;)
						{
							if (true)
							{
							}
							switch (num2)
							{
							case 0:
								return num;
							case 1:
								return num;
							case 2:
								if (A_0.Format.LineSpacingRule == LineSpacingRule.Multiple)
								{
									num2 = 3;
									continue;
								}
								num = A_0.Format.LineSpacing;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_002C;
								default:
									if (false)
									{
									}
									num2 = 1;
									continue;
								}
								break;
							case 3:
							{
								sprᳯ sprᳯ = new sprᳯ(A_0.BreakCharacterFormat.Font, spr_u19E.ᜅ());
								num = (float)(sprᳯ.ᜁ() + sprᳯ.ᜀ()) * (A_0.Format.LineSpacing / 12f);
								num2 = 0;
								continue;
							}
							}
							goto IL_0020;
						}
					}
				}
				return num;
			}

			// Token: 0x04003391 RID: 13201
			private Paragraph ᜀ;
		}

		// Token: 0x020004F1 RID: 1265
		internal class ᜁ : sprḈ
		{
			// Token: 0x060041DF RID: 16863 RVA: 0x003E347C File Offset: 0x003E247C
			public ᜁ(Paragraph A_0)
				: base(ChildrenLayoutDirection.Horizontal)
			{
				this.ᜀ = (double)A_0.Document.LastSection.PageSetup.DefaultTabWidth;
				this.ᜀ(A_0.Format);
			}

			// Token: 0x060041E0 RID: 16864 RVA: 0x003E34C4 File Offset: 0x003E24C4
			internal new void ᜀ(ParagraphFormat A_0)
			{
				for (;;)
				{
					int num = 0;
					int count = A_0.Tabs.Count;
					int num2 = 10;
					for (;;)
					{
						Tab tab;
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							if (tab.DeletePosition != 0f)
							{
								num2 = 4;
								continue;
							}
							goto IL_0149;
						case 1:
							goto IL_00C9;
						case 2:
							num2 = 5;
							continue;
						case 3:
							if (this.ᜀ.Contains(tab.Position))
							{
								goto IL_0149;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00AC;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 4:
							this.ᜀ.Add(tab.DeletePosition / 20f);
							num2 = 8;
							continue;
						case 5:
							goto IL_00AC;
						case 6:
							goto IL_0149;
						case 7:
							return;
						case 8:
							goto IL_0149;
						case 9:
							if (num >= count)
							{
								num2 = 7;
								continue;
							}
							tab = A_0.Tabs[num];
							num2 = 3;
							continue;
						case 10:
							goto IL_00C9;
						case 11:
							base.ᜀ(tab.Position, (TabJustification)tab.Justification, (TabLeader)tab.TabLeader);
							num2 = 6;
							continue;
						}
						break;
						IL_00AC:
						if (tab.DeletePosition == 0f)
						{
							num2 = 11;
							continue;
						}
						num2 = 0;
						continue;
						IL_00C9:
						num2 = 9;
						continue;
						IL_0149:
						num++;
						num2 = 1;
					}
				}
			}

			// Token: 0x04003392 RID: 13202
			internal new List<float> ᜀ = new List<float>();
		}
	}
}

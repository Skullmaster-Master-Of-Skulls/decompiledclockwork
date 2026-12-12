using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Collections;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Doc.Interface;
using Spire.Layouting;

namespace Spire.Doc
{
	// Token: 0x020000F8 RID: 248
	public class Break : ParagraphBase, spr\u2297
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x000410C4 File Offset: 0x000400C4
		internal spr᪒ HtmlToDocLayoutInfo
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00041108 File Offset: 0x00040108
		public override DocumentObjectType DocumentObjectType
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
				return DocumentObjectType.Break;
			}
		}

		/// <summary>
		/// Gets the type of the break.
		/// </summary>
		/// <value>The type of the break.</value>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00041148 File Offset: 0x00040148
		public BreakType BreakType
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
				return this.ᜀ;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0004118C File Offset: 0x0004018C
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x000411D0 File Offset: 0x000401D0
		internal TextRange TextRange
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
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00041214 File Offset: 0x00040214
		internal override int EndPos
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
				return base.EndPos + this.ᜁ.Text.Length;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.Break" /> class.
		/// </summary>
		/// <param name="doc">The doc.</param>
		// Token: 0x06000612 RID: 1554 RVA: 0x00041268 File Offset: 0x00040268
		public Break(IDocument doc)
			: this(doc, BreakType.LineBreak)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.Break" /> class.
		/// </summary>
		/// <param name="doc">Document</param>
		/// <param name="breakType">Break type</param>
		// Token: 0x06000613 RID: 1555 RVA: 0x00041280 File Offset: 0x00040280
		public Break(IDocument doc, BreakType breakType)
			: base((Document)doc)
		{
			this.ᜀ = breakType;
			this.ᜁ = new TextRange(doc);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x000412B8 File Offset: 0x000402B8
		internal override void Attach(Paragraph paragraph, int itemPos)
		{
			for (;;)
			{
				IL_001C:
				base.Attach(paragraph, itemPos);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (base.OwnerParagraph != null)
						{
							num = 4;
							continue;
						}
						goto IL_0090;
					case 1:
						goto IL_0070;
					case 2:
						if (this.ᜀ == BreakType.LineBreak)
						{
							num = 3;
							continue;
						}
						goto IL_0090;
					case 3:
						base.OwnerParagraph.ᜀ(this, 0, this.ᜁ.Text);
						num = 1;
						continue;
					case 4:
						num = 2;
						continue;
					}
					goto IL_001C;
				}
				IL_0090:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_00A6;
				}
				IL_0070:
				goto IL_0090;
			}
			IL_00A6:
			if (false)
			{
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00041374 File Offset: 0x00040374
		internal override void Detach()
		{
			for (;;)
			{
				IL_001C:
				base.Detach();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜀ == BreakType.LineBreak)
						{
							num = 4;
							continue;
						}
						goto IL_0097;
					case 1:
						if (base.OwnerParagraph != null)
						{
							num = 3;
							continue;
						}
						goto IL_0097;
					case 2:
						goto IL_006F;
					case 3:
						if (true)
						{
						}
						num = 0;
						continue;
					case 4:
						base.OwnerParagraph.ᜀ(this, this.ᜁ.Text.Length, string.Empty);
						num = 2;
						continue;
					}
					goto IL_001C;
				}
				IL_0097:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_00AD;
				}
				IL_006F:
				goto IL_0097;
			}
			IL_00AD:
			if (false)
			{
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00041434 File Offset: 0x00040434
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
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
			base.WriteXmlAttributes(writer);
			writer.WriteValue(ClipboardData.b("౷\u0379౻᭽", num), ParagraphItemType.Break);
			writer.WriteValue(ClipboardData.b("㩷ࡹ\u197bώ\ueb7f횁ﶃ\uf685\ued87", num), this.BreakType);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x000414BC File Offset: 0x000404BC
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 13;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.ReadXmlAttributes(reader);
			this.ᜀ = (BreakType)reader.ReadEnum(ClipboardData.b("ㅲݴቶᡸၺ⥼پ\uf180\ue682", num), typeof(BreakType));
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00041530 File Offset: 0x00040530
		protected override void InitXDLSHolder()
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
			base.XDLSHolder.AddElement(ClipboardData.b("ᥬ੮॰ݲ塴նᡸᕺ\u1a7c\u1a7e", num), this.ᜁ);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00041594 File Offset: 0x00040594
		protected override void CreateLayoutInfo()
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			switch (this.ᜀ)
			{
			case BreakType.PageBreak:
				this.ᜀ = new sprℐ(ChildrenLayoutDirection.Vertical, false);
				this.ᜀ.ᜅ(true);
				return;
			case BreakType.ColumnBreak:
				this.ᜀ = new sprℐ(ChildrenLayoutDirection.Vertical, false);
				this.ᜀ.ᜅ(true);
				return;
			case BreakType.LineBreak:
				this.ᜀ = new sprℐ(ChildrenLayoutDirection.Vertical, false);
				this.ᜀ.ᜃ(true);
				return;
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00041638 File Offset: 0x00040638
		SizeF spr\u2297.Measure(spr\u19E0 dc)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				SizeF sizeF;
				for (;;)
				{
					sizeF = default(SizeF);
					Paragraph paragraph = base.OwnerParagraph;
					int num2 = 22;
					for (;;)
					{
						ParagraphItemCollection paragraphItemCollection;
						int num3;
						Break @break;
						int num4;
						TextRange textRange;
						switch (num2)
						{
						case 0:
							paragraphItemCollection = paragraph.\u1712();
							num2 = 43;
							continue;
						case 1:
							num2 = 39;
							continue;
						case 2:
							num2 = 40;
							continue;
						case 3:
							paragraph = base.Owner.Owner.Owner as Paragraph;
							num2 = 4;
							continue;
						case 4:
							goto IL_0541;
						case 5:
							goto IL_025F;
						case 6:
							if (paragraphItemCollection[num3] is TextRange)
							{
								num2 = 10;
								continue;
							}
							num3--;
							num2 = 27;
							continue;
						case 7:
							num2 = 23;
							continue;
						case 8:
							if (@break != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_03EC;
						case 9:
							if (!(paragraphItemCollection[num4 - 1] is Break))
							{
								num2 = 45;
								continue;
							}
							goto IL_02DC;
						case 10:
							IL_0368:
							textRange = paragraph.Items[num3] as TextRange;
							num2 = 19;
							continue;
						case 11:
							sizeF = dc.ᜀ(textRange, ClipboardData.b("䥦", num));
							num2 = 46;
							continue;
						case 12:
							goto IL_0594;
						case 13:
							return sizeF;
						case 14:
							goto IL_02B9;
						case 15:
							goto IL_0284;
						case 16:
							num2 = 9;
							continue;
						case 17:
							if (this.BreakType == BreakType.LineBreak)
							{
								num2 = 2;
								continue;
							}
							goto IL_02B9;
						case 18:
							if (paragraph.ᜋ)
							{
								num2 = 0;
								continue;
							}
							goto IL_01D2;
						case 19:
							goto IL_0152;
						case 20:
							if (textRange != null)
							{
								num2 = 11;
								continue;
							}
							sizeF.Height = dc.ᜁ(ClipboardData.b("䝦", num), this.TextRange.CharacterFormat.Font, null).Height;
							num2 = 12;
							continue;
						case 21:
							goto IL_0152;
						case 22:
							if (base.Owner is spr\u1AD2)
							{
								num2 = 3;
								continue;
							}
							goto IL_0541;
						case 23:
							if (paragraphItemCollection.Count == 1)
							{
								num2 = 44;
								continue;
							}
							return sizeF;
						case 24:
							if (num4 != 0)
							{
								num2 = 16;
								continue;
							}
							goto IL_02DC;
						case 25:
							if (paragraphItemCollection.Count == num4 + 1)
							{
								num2 = 15;
								continue;
							}
							goto IL_0594;
						case 26:
							num2 = 24;
							continue;
						case 27:
							goto IL_025F;
						case 28:
							goto IL_0503;
						case 29:
							if (!(paragraphItemCollection[num4 + 1] is spr\u248F))
							{
								num2 = 14;
								continue;
							}
							goto IL_02DC;
						case 30:
							if (num3 < 0)
							{
								num2 = 21;
								continue;
							}
							num2 = 6;
							continue;
						case 31:
							num2 = 25;
							continue;
						case 32:
							if (this != null)
							{
								num2 = 42;
								continue;
							}
							return sizeF;
						case 33:
							num2 = 35;
							continue;
						case 34:
							num2 = 17;
							continue;
						case 35:
							if (!(paragraphItemCollection[num4 - 1] is Break))
							{
								num2 = 31;
								continue;
							}
							goto IL_0284;
						case 36:
							if (this != null)
							{
								num2 = 34;
								continue;
							}
							goto IL_02B9;
						case 37:
							if (num4 > 0)
							{
								num2 = 33;
								continue;
							}
							goto IL_0594;
						case 38:
							if (this.BreakType == BreakType.LineBreak)
							{
								num2 = 7;
								continue;
							}
							return sizeF;
						case 39:
							if (@break.BreakType != BreakType.LineBreak)
							{
								num2 = 47;
								continue;
							}
							goto IL_0503;
						case 40:
							if (num4 < paragraphItemCollection.Count - 1)
							{
								if (true)
								{
								}
								num2 = 26;
								continue;
							}
							goto IL_02B9;
						case 41:
							if (paragraphItemCollection.Count == num4 + 1)
							{
								num2 = 28;
								continue;
							}
							goto IL_0594;
						case 42:
							num2 = 38;
							continue;
						case 43:
							goto IL_01D2;
						case 44:
							goto IL_02DC;
						case 45:
							num2 = 29;
							continue;
						case 46:
							goto IL_0594;
						case 47:
							goto IL_03EC;
						}
						break;
						IL_0152:
						num2 = 20;
						continue;
						IL_01D2:
						textRange = null;
						num4 = paragraphItemCollection.IndexOf(this);
						num2 = 37;
						continue;
						IL_025F:
						num2 = 30;
						continue;
						IL_0284:
						@break = paragraphItemCollection[num4 - 1] as Break;
						num2 = 8;
						continue;
						IL_02B9:
						num2 = 32;
						continue;
						IL_02DC:
						sizeF.Height = dc.ᜁ(ClipboardData.b("䝦", num), this.TextRange.CharacterFormat.Font, null).Height;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0368;
						default:
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						IL_03EC:
						num2 = 41;
						continue;
						IL_0503:
						num3 = num4;
						num2 = 5;
						continue;
						IL_0541:
						paragraphItemCollection = paragraph.Items;
						num2 = 18;
						continue;
						IL_0594:
						num2 = 36;
					}
				}
				return sizeF;
			}
			}
		}

		// Token: 0x04000DA0 RID: 3488
		private string \u25D8\u009E\u00A0\u0094;

		// Token: 0x04000DA1 RID: 3489
		private new BreakType ᜀ;

		// Token: 0x04000DA2 RID: 3490
		private string[] \u25D8\u0098\u0080\u0097;

		// Token: 0x04000DA3 RID: 3491
		private new TextRange ᜁ;

		// Token: 0x04000DA4 RID: 3492
		internal spr᪒ ᜂ = new spr᪒();
	}
}

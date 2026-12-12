using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Doc.Interface;
using Spire.Layouting;

namespace Spire.Doc
{
	// Token: 0x020000D7 RID: 215
	public class BookmarkEnd : ParagraphBase, spr\u2297
	{
		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00019784 File Offset: 0x00018784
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
				return DocumentObjectType.BookmarkEnd;
			}
		}

		/// <summary>
		/// Gets the bookmark name.
		/// </summary>
		/// <value>The name.</value>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000258 RID: 600 RVA: 0x000197C4 File Offset: 0x000187C4
		public string Name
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
				return this.ᜀ;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00019808 File Offset: 0x00018808
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0001984C File Offset: 0x0001884C
		internal bool IsCellGroupBkmk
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜁ = value;
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00019890 File Offset: 0x00018890
		internal BookmarkEnd(Document A_0)
			: this(A_0, "")
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.BookmarkEnd" /> class.
		/// </summary>
		/// <param name="document">The document.</param>
		/// <param name="name">The name.</param>
		// Token: 0x0600025C RID: 604 RVA: 0x000198AC File Offset: 0x000188AC
		public BookmarkEnd(IDocument document, string name)
			: base((Document)document)
		{
			this.ᜀ(name);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x000198D8 File Offset: 0x000188D8
		internal new void ᜀ(string A_0)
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
			this.ᜀ = A_0.Replace('-', '_');
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00019924 File Offset: 0x00018924
		internal override void Attach(Paragraph owner, int itemPos)
		{
			base.Attach(owner, itemPos);
			if (!base.DeepDetached)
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
					break;
				}
				base.Document.Bookmarks.ᜀ(this);
				this.ᜃ = false;
				return;
			}
			this.ᜃ = true;
			this.ᜂ = true;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00019998 File Offset: 0x00018998
		internal override void Detach()
		{
			for (;;)
			{
				IL_001C:
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0056:
					num = 1;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					base.Detach();
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_004E;
					case 1:
					{
						Bookmark bookmark = base.Document.Bookmarks.FindByName(this.Name);
						num = 3;
						continue;
					}
					case 2:
						return;
					case 3:
					{
						Bookmark bookmark;
						if (bookmark != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					case 4:
					{
						Bookmark bookmark;
						bookmark.ᜀ(null);
						num = 2;
						continue;
					}
					}
					goto IL_001C;
				}
				IL_004E:
				if (!base.DeepDetached)
				{
					goto IL_0056;
				}
				break;
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00019A54 File Offset: 0x00018A54
		internal override void CloneCommit()
		{
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_002A;
				default:
					goto IL_002A;
				}
				IL_004A:
				if (this.ᜃ)
				{
					num = 4;
					continue;
				}
				break;
				goto IL_004A;
				IL_002A:
				if (false)
				{
				}
				switch (num)
				{
				case 1:
					if (this.ᜂ)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					base.Document.Bookmarks.ᜀ(this);
					this.ᜃ = false;
					if (true)
					{
					}
					num = 3;
					continue;
				case 3:
					return;
				case 4:
					num = 1;
					continue;
				}
				goto IL_004A;
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00019B08 File Offset: 0x00018B08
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
			BookmarkEnd bookmarkEnd = (BookmarkEnd)base.CloneImpl();
			bookmarkEnd.ᜃ = true;
			bookmarkEnd.ᜂ = true;
			return bookmarkEnd;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00019B60 File Offset: 0x00018B60
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 9;
			for (;;)
			{
				base.WriteXmlAttributes(writer);
				writer.WriteValue(ClipboardData.b("\u1b6eࡰͲ\u1074", num), ParagraphItemType.BookmarkEnd);
				writer.WriteValue(ClipboardData.b("\u2d6eṰᱲṴ\u1a76ᡸॺᙼㅾ\ue080\uee82\ue084", num), this.Name);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						writer.WriteValue(ClipboardData.b("♮ɰひ\u1074᭶ᕸ㱺\u0f7cၾ\uf480\uf382임\uec86\ue488\ue08a", num), this.IsCellGroupBkmk);
						num2 = 2;
						continue;
					case 1:
						IL_006B:
						if (this.IsCellGroupBkmk)
						{
							num2 = 0;
							continue;
						}
						goto IL_00A4;
					case 2:
						goto IL_00A4;
					}
					break;
					IL_00A4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006B;
					default:
						goto IL_00BA;
					}
				}
			}
			IL_00BA:
			if (true)
			{
			}
			if (false)
			{
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00019C38 File Offset: 0x00018C38
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 15;
			for (;;)
			{
				base.ReadXmlAttributes(reader);
				this.ᜀ = reader.ReadString(ClipboardData.b("㝴ᡶᙸၺၼṾ\uf380\ue882쮄\ue686\ue488\uee8a", num));
				base.Document.Bookmarks.ᜀ(this);
				int num2 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						this.IsCellGroupBkmk = reader.ReadBoolean(ClipboardData.b("㱴Ѷ㩸Ṻᅼ\u137e욀\uf182\uea84\uf286麗즊\ue68c\ue28e敖", num));
						num2 = 1;
						continue;
					case 1:
						goto IL_00B0;
					case 2:
						IL_0069:
						if (reader.HasAttribute(ClipboardData.b("㱴Ѷ㩸Ṻᅼ\u137e욀\uf182\uea84\uf286麗즊\ue68c\ue28e敖", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_00B0;
					}
					break;
					IL_00B0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0069;
					default:
						goto IL_00C6;
					}
				}
			}
			IL_00C6:
			if (false)
			{
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00019D14 File Offset: 0x00018D14
		protected override void CreateLayoutInfo()
		{
			this.ᜀ = new spr\u22A8(ChildrenLayoutDirection.Horizontal);
			if (base.Owner is spr\u1AD2)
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
					break;
				}
				this.ᜀ.ᜀ((base.Owner.Owner.Owner as spr\u1AB8).ᜀ().ᜀ());
				return;
			}
			this.ᜀ.ᜀ(((spr\u1AB8)base.OwnerParagraph).ᜀ().ᜀ());
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00019DB0 File Offset: 0x00018DB0
		SizeF spr\u2297.Measure(spr\u19E0 dc)
		{
			int num = 10;
			SizeF sizeF;
			for (;;)
			{
				IL_0021:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_0041;
				default:
					goto IL_0041;
				}
				int num2;
				for (;;)
				{
					IL_000B:
					switch (num2)
					{
					case 0:
						return sizeF;
					case 1:
						sizeF.Height = dc.ᜁ(ClipboardData.b("偯", num), (base.Owner.Owner.Owner as Paragraph).BreakCharacterFormat.Font, null).Height;
						num2 = 0;
						continue;
					case 2:
						return sizeF;
					case 3:
						if (base.Owner is spr\u1AD2)
						{
							num2 = 1;
							continue;
						}
						sizeF.Height = dc.ᜁ(ClipboardData.b("偯", num), base.OwnerParagraph.BreakCharacterFormat.Font, null).Height;
						num2 = 2;
						continue;
					}
					goto IL_0021;
				}
				IL_0041:
				if (true)
				{
				}
				if (false)
				{
				}
				sizeF = default(SizeF);
				num2 = 3;
				goto IL_000B;
			}
			return sizeF;
		}

		// Token: 0x04000C65 RID: 3173
		private new string ᜀ = "";

		// Token: 0x04000C66 RID: 3174
		private new bool ᜁ;

		// Token: 0x04000C67 RID: 3175
		private bool \u2593\u00AF\u00A7\u00AE;

		// Token: 0x04000C68 RID: 3176
		private bool ᜂ;

		// Token: 0x04000C69 RID: 3177
		internal bool ᜃ;
	}
}

using System;
using Spire.CompoundFile.Doc;
using Spire.Doc.Collections;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;

namespace Spire.Doc.Documents
{
	// Token: 0x020004F3 RID: 1267
	public class BookmarksNavigator
	{
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060041E1 RID: 16865 RVA: 0x003E3654 File Offset: 0x003E2654
		// (set) Token: 0x060041E2 RID: 16866 RVA: 0x003E3698 File Offset: 0x003E2698
		public IDocument Document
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
				return this.ᜆ;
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
				this.ᜆ = (Document)value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060041E3 RID: 16867 RVA: 0x003E36E0 File Offset: 0x003E26E0
		public Bookmark CurrentBookmark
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
				return this.ᜉ;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060041E4 RID: 16868 RVA: 0x003E3724 File Offset: 0x003E2724
		private IParagraphBase CurrentParagraphItem
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (this.ᜇ >= 0)
						{
							num = 5;
							continue;
						}
						goto IL_0060;
					case 1:
						if (this.ᜇ > this.ᜈ.Items.Count - 1)
						{
							num = 4;
							continue;
						}
						goto IL_00B4;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008E;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 3:
						goto IL_008E;
					case 4:
						goto IL_008C;
					case 5:
						num = 1;
						continue;
					}
					if (this.ᜈ != null)
					{
						num = 3;
						continue;
					}
					break;
					IL_008E:
					num = 0;
				}
				IL_0060:
				return null;
				IL_008C:
				goto IL_0060;
				IL_00B4:
				return this.ᜈ[this.ᜇ];
			}
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x003E37F8 File Offset: 0x003E27F8
		public BookmarksNavigator(IDocument doc)
		{
			this.ᜆ = (Document)doc;
		}

		// Token: 0x060041E6 RID: 16870 RVA: 0x003E3818 File Offset: 0x003E2818
		public void MoveToBookmark(string bookmarkName)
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
			this.MoveToBookmark(bookmarkName, false, false);
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x003E385C File Offset: 0x003E285C
		public void MoveToBookmark(string bookmarkName, bool isStart, bool isAfter)
		{
			int num = 14;
			IParagraphBase paragraphBase2;
			for (;;)
			{
				this.ᜊ = isStart;
				this.ᜋ = isAfter;
				string text = bookmarkName.Replace('-', '_');
				int num2 = 3;
				for (;;)
				{
					IParagraphBase paragraphBase;
					switch (num2)
					{
					case 0:
						paragraphBase = this.ᜉ.BookmarkStart;
						goto IL_0188;
					case 1:
						if (isAfter)
						{
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0151;
						default:
							goto IL_00AA;
						}
						break;
					case 2:
					{
						IParagraphBase bookmarkEnd;
						paragraphBase = bookmarkEnd;
						goto IL_0188;
					}
					case 3:
						if (this.ᜆ == null)
						{
							num2 = 11;
							continue;
						}
						this.ᜉ = this.ᜆ.Bookmarks.FindByName(text);
						num2 = 5;
						continue;
					case 4:
						goto IL_0151;
					case 5:
						if (this.ᜉ != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_01CE;
					case 6:
						num2 = 9;
						continue;
					case 7:
					{
						IParagraphBase bookmarkEnd = this.ᜉ.BookmarkEnd;
						num2 = 2;
						continue;
					}
					case 8:
						goto IL_01B1;
					case 9:
						if (this.ᜉ.BookmarkEnd != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_01B6;
					case 10:
						num2 = 4;
						continue;
					case 11:
						goto IL_0075;
					}
					break;
					IL_0151:
					if (!isStart)
					{
						num2 = 6;
						continue;
					}
					goto IL_01B6;
					IL_0188:
					paragraphBase2 = paragraphBase;
					this.ᜈ = paragraphBase2.OwnerParagraph;
					num2 = 1;
					continue;
					IL_01B6:
					num2 = 0;
				}
			}
			IL_0075:
			throw new InvalidOperationException(ClipboardData.b("\u2d73\u1975൷婹ύώ\uee7fꊁ\uea83\ue985ﲇꪉ曆ﶍ\uf58f늑킓秊ﮗ\uef99\uf19bﮝ캟횡\ueaa3장\udea7쎩쮫쾭쒯\uddb1욳隵쾷펹좻횽꾿럁냃\ue6c5ꇇ\ua4c9ꗋ뫍맏돑룓뿕ꋗ동닛망샟ꛡ诣藥鷧蟩觫胭蓯틱蓳蓵韷諹駻賽瓿笁", num));
			IL_00AA:
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜇ = this.ᜈ.Items.IndexOf(paragraphBase2);
			return;
			IL_01B1:
			this.ᜇ = this.ᜈ.Items.IndexOf(paragraphBase2) + 1;
			return;
			IL_01CE:
			throw new ArgumentException(ClipboardData.b("❳ٵᵷ\u1979ᕻ\u187d\ue97f\ue781\ue083ꚅ\uea87\ue589\ue38b\ue58dﶏ\uf391\ue693ﶕ뢗\uf499\uf39b\uea9d肟쒡쮣펥욧캩", num));
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x003E3A4C File Offset: 0x003E2A4C
		public ITextRange InsertText(string text)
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
			return this.InsertText(text, true);
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x003E3A90 File Offset: 0x003E2A90
		public ITextRange InsertText(string text, bool saveFormatting)
		{
			ITextRange textRange;
			for (;;)
			{
				this.ᜀ();
				textRange = this.ᜉ.BookmarkStart.NextSibling as ITextRange;
				int num = 1;
				for (;;)
				{
					ITextRange textRange2;
					switch (num)
					{
					case 0:
						goto IL_00FF;
					case 1:
						if (saveFormatting)
						{
							num = 6;
							continue;
						}
						textRange = this.InsertParagraphItem(ParagraphItemType.TextRange) as ITextRange;
						textRange.Text = text;
						num = 0;
						continue;
					case 2:
						return textRange;
					case 3:
						if (textRange2 != null)
						{
							num = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0186;
						default:
							if (false)
							{
							}
							this.ᜀ(textRange);
							num = 7;
							continue;
						}
						break;
					case 4:
						goto IL_0186;
					case 5:
						if (textRange != null)
						{
							num = 9;
							continue;
						}
						textRange2 = this.ᜉ.BookmarkStart.PreviousSibling as ITextRange;
						textRange = this.InsertParagraphItem(ParagraphItemType.TextRange) as ITextRange;
						num = 3;
						continue;
					case 6:
						num = 5;
						continue;
					case 7:
						goto IL_0127;
					case 8:
						goto IL_0127;
					case 9:
					{
						ITextRange textRange3 = textRange;
						textRange3.Text += text;
						num = 10;
						continue;
					}
					case 10:
						goto IL_00DB;
					}
					break;
					IL_0127:
					textRange.Text = text;
					num = 2;
					continue;
					IL_0186:
					CharacterFormat characterFormat = textRange2.CharacterFormat;
					textRange.CharacterFormat.ImportContainer(characterFormat);
					num = 8;
				}
			}
			IL_00DB:
			return textRange;
			IL_00FF:
			if (true)
			{
			}
			return textRange;
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x003E3C2C File Offset: 0x003E2C2C
		public void InsertTable(ITable table)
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
			this.ᜀ(table as BodyRegion);
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x003E3C74 File Offset: 0x003E2C74
		public IParagraphBase InsertParagraphItem(ParagraphItemType itemType)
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
			IParagraphBase paragraphBase = this.ᜆ.CreateParagraphItem(itemType);
			this.ᜈ.Items.Insert(this.ᜇ, paragraphBase);
			return paragraphBase;
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x003E3CD4 File Offset: 0x003E2CD4
		public void InsertParagraph(IParagraph paragraph)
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
			this.ᜀ(paragraph as BodyRegion);
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x003E3D1C File Offset: 0x003E2D1C
		public void InsertTextBodyPart(TextBodyPart bodyPart)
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
				if (this.CurrentBookmark.BookmarkStart != null)
				{
					bodyPart.PasteAfter(this.ᜉ.BookmarkStart);
					return;
				}
				break;
			}
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x003E3D78 File Offset: 0x003E2D78
		public TextBodyPart GetBookmarkContent()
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
			this.ᜀ();
			BookmarkStart bookmarkStart = this.ᜉ.BookmarkStart;
			BookmarkEnd bookmarkEnd = this.ᜉ.BookmarkEnd;
			TextBodySelection textBodySelection = new TextBodySelection(bookmarkStart, bookmarkEnd);
			textBodySelection.ParagraphItemStartIndex++;
			textBodySelection.ParagraphItemEndIndex--;
			return new TextBodyPart(textBodySelection);
		}

		// Token: 0x060041EF RID: 16879 RVA: 0x003E3DFC File Offset: 0x003E2DFC
		public void DeleteBookmarkContent(bool saveFormatting)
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
			this.ᜀ(saveFormatting, false);
		}

		// Token: 0x060041F0 RID: 16880 RVA: 0x003E3E40 File Offset: 0x003E2E40
		internal void ᜀ(bool A_0, bool A_1)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 37;
				for (;;)
				{
					TextRange textRange;
					int num3;
					BookmarkEnd bookmarkEnd;
					Paragraph ownerParagraph;
					ParagraphItemCollection items;
					BookmarkStart bookmarkStart;
					switch (num2)
					{
					case 0:
						num2 = 34;
						continue;
					case 1:
						goto IL_0267;
					case 2:
						num2 = 36;
						continue;
					case 3:
						if (textRange != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0550;
					case 4:
						goto IL_04C2;
					case 5:
						if (num3 == 2)
						{
							num2 = 14;
							continue;
						}
						goto IL_05F6;
					case 6:
						goto IL_05F6;
					case 7:
						goto IL_0267;
					case 8:
						if (bookmarkEnd != null)
						{
							num2 = 32;
							continue;
						}
						goto IL_05F6;
					case 9:
						goto IL_0550;
					case 10:
						goto IL_0367;
					case 11:
					{
						Paragraph ownerParagraph2;
						if (ownerParagraph != ownerParagraph2)
						{
							num2 = 12;
							continue;
						}
						goto IL_0367;
					}
					case 12:
						num2 = 7;
						continue;
					case 13:
						if (A_1)
						{
							num2 = 0;
							continue;
						}
						goto IL_05F6;
					case 14:
						num2 = 46;
						continue;
					case 15:
					{
						ownerParagraph.RemoveSelf();
						Paragraph ownerParagraph2;
						int num4;
						ownerParagraph2.Items.RemoveAt(num4);
						num2 = 30;
						continue;
					}
					case 16:
					{
						int num4;
						if (num4 != 0)
						{
							num2 = 27;
							continue;
						}
						num2 = 13;
						continue;
					}
					case 17:
						if (items.Count > num3)
						{
							num2 = 47;
							continue;
						}
						goto IL_0550;
					case 18:
					{
						Paragraph ownerParagraph2;
						if (ownerParagraph != ownerParagraph2)
						{
							num2 = 19;
							continue;
						}
						goto IL_05F6;
					}
					case 19:
					{
						int num4 = bookmarkEnd.ឯ();
						num2 = 16;
						continue;
					}
					case 20:
						textRange.Text = "";
						num3++;
						num2 = 48;
						continue;
					case 21:
					{
						Paragraph ownerParagraph2;
						ownerParagraph2.RemoveSelf();
						num2 = 31;
						continue;
					}
					case 22:
						goto IL_011A;
					case 23:
						goto IL_0115;
					case 24:
					{
						Paragraph ownerParagraph2;
						int num4;
						if (num4 >= ownerParagraph2.Items.Count)
						{
							num2 = 21;
							continue;
						}
						DocumentObject documentObject = ownerParagraph2.Items[num4];
						ownerParagraph.Items.Add(documentObject);
						num2 = 22;
						continue;
					}
					case 25:
						if (items.Count > num3)
						{
							num2 = 28;
							continue;
						}
						goto IL_0149;
					case 26:
					{
						Paragraph ownerParagraph2;
						if (ownerParagraph.Owner != ownerParagraph2.Owner)
						{
							num2 = 4;
							continue;
						}
						Body body = (Body)ownerParagraph.Owner;
						BodyRegionCollection bodyRegionCollection = body.Items;
						int num5 = ownerParagraph.ឯ() + 1;
						num2 = 11;
						continue;
					}
					case 27:
						num2 = 38;
						continue;
					case 28:
						num2 = 40;
						continue;
					case 29:
						goto IL_02EA;
					case 30:
						goto IL_03A4;
					case 31:
						goto IL_05F6;
					case 32:
					{
						ownerParagraph = bookmarkStart.OwnerParagraph;
						Paragraph ownerParagraph2 = bookmarkEnd.OwnerParagraph;
						num2 = 26;
						continue;
					}
					case 33:
						if (this.ᜆ.Bookmarks.InnerList.Contains(this.CurrentBookmark))
						{
							num2 = 44;
							continue;
						}
						return;
					case 34:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_041E;
						default:
							if (false)
							{
							}
							if (num3 == 1)
							{
								num2 = 15;
								continue;
							}
							goto IL_03A4;
						}
						break;
					case 35:
						goto IL_0149;
					case 36:
					{
						Paragraph ownerParagraph2;
						BodyRegionCollection bodyRegionCollection;
						int num5;
						if (bodyRegionCollection[num5] == ownerParagraph2)
						{
							num2 = 10;
							continue;
						}
						bodyRegionCollection.RemoveAt(num5);
						num2 = 1;
						continue;
					}
					case 38:
						goto IL_011A;
					case 39:
						if (A_0)
						{
							if (true)
							{
							}
							num2 = 49;
							continue;
						}
						goto IL_0550;
					case 40:
						if (items[num3] == bookmarkEnd)
						{
							num2 = 35;
							continue;
						}
						items.RemoveAt(num3);
						num2 = 43;
						continue;
					case 41:
						this.ᜇ--;
						num2 = 9;
						continue;
					case 42:
					{
						Paragraph ownerParagraph2;
						int num4;
						ownerParagraph2.Items.RemoveAt(num4);
						BookmarkEnd bookmarkEnd2 = items[0] as BookmarkEnd;
						BodyRegionCollection bodyRegionCollection;
						int num5;
						((Paragraph)bodyRegionCollection[num5]).Items.Insert(0, bookmarkEnd2);
						ownerParagraph.RemoveSelf();
						num2 = 6;
						continue;
					}
					case 43:
						if (this.ᜇ > 0)
						{
							num2 = 41;
							continue;
						}
						goto IL_0550;
					case 44:
						this.MoveToBookmark(this.CurrentBookmark.Name, this.ᜊ, this.ᜋ);
						num2 = 29;
						continue;
					case 45:
					{
						BodyRegionCollection bodyRegionCollection;
						int num5;
						if (bodyRegionCollection.Count > num5)
						{
							num2 = 2;
							continue;
						}
						goto IL_0367;
					}
					case 46:
						if (items[0] is BookmarkEnd)
						{
							num2 = 42;
							continue;
						}
						goto IL_05F6;
					case 47:
						goto IL_041E;
					case 48:
						goto IL_0550;
					case 49:
						num2 = 17;
						continue;
					}
					if (this.CurrentBookmark == null)
					{
						num2 = 23;
						continue;
					}
					bookmarkStart = this.CurrentBookmark.BookmarkStart;
					bookmarkEnd = this.CurrentBookmark.BookmarkEnd;
					num2 = 8;
					continue;
					IL_011A:
					num2 = 24;
					continue;
					IL_0149:
					num2 = 18;
					continue;
					IL_0267:
					num2 = 45;
					continue;
					IL_0367:
					items = ownerParagraph.Items;
					num3 = bookmarkStart.ឯ() + 1;
					num2 = 39;
					continue;
					IL_03A4:
					num2 = 5;
					continue;
					IL_041E:
					textRange = items[num3] as TextRange;
					num2 = 3;
					continue;
					IL_0550:
					num2 = 25;
					continue;
					IL_05F6:
					num2 = 33;
				}
				IL_0115:
				throw new InvalidOperationException();
				IL_02EA:
				return;
				IL_04C2:
				throw new NotSupportedException(ClipboardData.b("⍬nհ卲ٴɶॸ\u0b7aቼൾ\uf580\ue682\ue184Ꞇ\ued88\uee8a\ue18c\uea8e\ue590朗ﮔ\uf096릘\uf89a\uf29c\uf19e햠욢쮤펦覨즪좬\udbae우횲킴\ud9b6馸\ud9ba튼킾ꫀ껂꓄뗆ꋈ룊\uedccꛎ뿐\uf3d2뇔뻖뿘뷚룜귞蓠跢釤쟦駨諪鿬軮雰臲铴蟶釸裺", num));
			}
			}
		}

		// Token: 0x060041F1 RID: 16881 RVA: 0x003E4480 File Offset: 0x003E3480
		public void ReplaceBookmarkContent(TextBodyPart bodyPart)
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
			this.ᜀ(false, false);
			bodyPart.PasteAfter(this.ᜉ.BookmarkStart);
		}

		// Token: 0x060041F2 RID: 16882 RVA: 0x003E44D4 File Offset: 0x003E34D4
		public void ReplaceBookmarkContent(string text, bool saveFormatting)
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
			this.ᜀ(saveFormatting, false);
			this.InsertText(text, saveFormatting);
		}

		// Token: 0x060041F3 RID: 16883 RVA: 0x003E4520 File Offset: 0x003E3520
		private void ᜀ()
		{
			int num = 2;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BA;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						if (this.ᜇ < 0)
						{
							num2 = 6;
							continue;
						}
						return;
					case 1:
						if (this.ᜉ != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_00CE;
					case 3:
						if (this.ᜈ != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_00CE;
					case 4:
						num2 = 0;
						continue;
					case 5:
						num2 = 3;
						continue;
					case 6:
						goto IL_0098;
					case 7:
						goto IL_0070;
					}
					if (this.ᜆ == null)
					{
						if (true)
						{
						}
						num2 = 7;
					}
					else
					{
						num2 = 1;
					}
					break;
				}
			}
			IL_0070:
			goto IL_00BA;
			IL_0098:
			goto IL_00CE;
			IL_00BA:
			throw new InvalidOperationException(ClipboardData.b("ㅧթᥫ乭፯፱\u1a73噵ᙷᕹࡻ幽\uf57f\uf181\ue183ꚅ첇\ue589\uef8bﮍﶏ\uf791望\ue295횗ﮙ\uea9b\uf79d잟쎡킣즥\udaa7誩\udbab잭쒯\udab1\udbb3쎵첷骹햻킽\ua9bf뛁귃Ʂ\ua4c7ꏉ뛋ꟍ뻏뗑\uf4d3鋕럗맙\ua9db돝藟賡郣웥飧飩菫黭闯胱胳迵", num));
			IL_00CE:
			throw new InvalidOperationException(ClipboardData.b("⭧Ὡṫᱭᕯᱱs噵㩷ᕹ፻ᕽ\ued7f\ue381\uf683\ued85ꢇ\uee89\ue58b\uea8dﺏ떑\ue093뚕\ueb97ﾙ\uf09bﮝ쎟횡", num));
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x003E4630 File Offset: 0x003E3630
		private void ᜀ(ITextRange A_0)
		{
			Paragraph ownerParagraph;
			for (;;)
			{
				ownerParagraph = this.ᜉ.BookmarkStart.OwnerParagraph;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (ownerParagraph == null)
						{
							num = 0;
							continue;
						}
						num = 6;
						continue;
					case 2:
						if (ownerParagraph.OwnerTextBody.Paragraphs.Count == 1)
						{
							num = 4;
							continue;
						}
						goto IL_0105;
					case 3:
						if (ownerParagraph.OwnerTextBody.DocumentObjectType == DocumentObjectType.TableCell)
						{
							num = 7;
							continue;
						}
						goto IL_0105;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						}
						goto Block_4;
					case 5:
						num = 3;
						continue;
					case 6:
						if (ownerParagraph.OwnerTextBody != null)
						{
							num = 5;
							continue;
						}
						goto IL_0105;
					case 7:
						goto IL_0051;
					}
					break;
					IL_0051:
					num = 2;
				}
			}
			return;
			Block_4:
			if (false)
			{
			}
			TableCell tableCell = ownerParagraph.OwnerTextBody as TableCell;
			A_0.CharacterFormat.ImportContainer(tableCell.CharacterFormat);
			return;
			IL_0105:
			if (true)
			{
			}
			A_0.CharacterFormat.ImportContainer(ownerParagraph.BreakCharacterFormat);
		}

		// Token: 0x060041F5 RID: 16885 RVA: 0x003E475C File Offset: 0x003E375C
		private void ᜀ(BodyRegion A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					ParagraphBase bookmarkStart = this.CurrentBookmark.BookmarkStart;
					int num = 17;
					for (;;)
					{
						Paragraph paragraph;
						int num2;
						Paragraph ownerParagraph;
						switch (num)
						{
						case 0:
							num = 16;
							continue;
						case 1:
							num = 2;
							continue;
						case 2:
							if (bookmarkStart.NextSibling == null)
							{
								goto IL_024B;
							}
							goto IL_00C4;
						case 3:
							num = 4;
							continue;
						case 4:
							if (paragraph.Text == "")
							{
								num = 12;
								continue;
							}
							return;
						case 5:
							num = 7;
							continue;
						case 6:
						{
							bool flag;
							if (flag)
							{
								num = 3;
								continue;
							}
							return;
						}
						case 7:
							if (bookmarkStart.OwnerBase.OwnerBase is Body)
							{
								num = 20;
								continue;
							}
							return;
						case 8:
						{
							bool flag = true;
							num = 14;
							continue;
						}
						case 9:
							return;
						case 10:
							if (bookmarkStart.NextSibling == null)
							{
								num = 8;
								continue;
							}
							goto IL_02A9;
						case 11:
							if (bookmarkStart.OwnerBase != null)
							{
								num = 0;
								continue;
							}
							return;
						case 12:
							num = 11;
							continue;
						case 13:
							if (A_0 is Paragraph)
							{
								num = 1;
								continue;
							}
							goto IL_00C4;
						case 14:
							goto IL_02A9;
						case 15:
							goto IL_00C4;
						case 16:
							if (bookmarkStart.OwnerBase.OwnerBase != null)
							{
								num = 5;
								continue;
							}
							return;
						case 17:
						{
							if (bookmarkStart == null)
							{
								num = 19;
								continue;
							}
							bool flag = false;
							num2 = bookmarkStart.ឯ();
							ownerParagraph = bookmarkStart.OwnerParagraph;
							paragraph = new Paragraph(ownerParagraph.Document);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_024B;
							default:
								if (false)
								{
								}
								num = 10;
								continue;
							}
							break;
						}
						case 18:
						{
							paragraph = A_0 as Paragraph;
							bool flag = false;
							num = 15;
							continue;
						}
						case 19:
							goto IL_008F;
						case 20:
						{
							int num3 = (bookmarkStart.OwnerBase.OwnerBase as Body).Paragraphs.IndexOf(paragraph);
							(bookmarkStart.OwnerBase.OwnerBase as Body).Paragraphs.RemoveAt(num3);
							num = 9;
							continue;
						}
						}
						break;
						IL_00C4:
						num2++;
						TextBodyPart.ᜀ(ownerParagraph, num2, paragraph);
						int num4 = paragraph.ឯ();
						ownerParagraph.OwnerTextBody.Items.Insert(num4, A_0);
						num = 6;
						continue;
						IL_024B:
						num = 18;
						continue;
						IL_02A9:
						num = 13;
					}
				}
				IL_008F:
				if (true)
				{
				}
				return;
			}
		}

		// Token: 0x04003397 RID: 13207
		private const string ᜀ = "You can not use DocumentNavigator without initializing Document property";

		// Token: 0x04003398 RID: 13208
		private const string ᜁ = "Specified bookmark not found";

		// Token: 0x04003399 RID: 13209
		private bool \u2460\u008A\u008B\u0099;

		// Token: 0x0400339A RID: 13210
		private const string ᜂ = " Document property must be equal this Document property";

		// Token: 0x0400339B RID: 13211
		private const string ᜃ = "Current Bookmark didn't select";

		// Token: 0x0400339C RID: 13212
		private const string ᜄ = "Not supported getting content between bookmarks in different paragraphs";

		// Token: 0x0400339D RID: 13213
		private const string ᜅ = "Not supported deleting content between bookmarks in different paragraphs";

		// Token: 0x0400339E RID: 13214
		private Document ᜆ;

		// Token: 0x0400339F RID: 13215
		private long[] \u25D8ª\u0089\u009B;

		// Token: 0x040033A0 RID: 13216
		private int ᜇ;

		// Token: 0x040033A1 RID: 13217
		private IParagraph ᜈ;

		// Token: 0x040033A2 RID: 13218
		private float \u25D8\u008C\u0088ª;

		// Token: 0x040033A3 RID: 13219
		private string[] \u2609\u009D\u00A6\u0083;

		// Token: 0x040033A4 RID: 13220
		private Bookmark ᜉ;

		// Token: 0x040033A5 RID: 13221
		private long \u2609\u0083\u00A5\u008B;

		// Token: 0x040033A6 RID: 13222
		private bool ᜊ;

		// Token: 0x040033A7 RID: 13223
		private byte \u25D8\u009C\u00A7\u00A8;

		// Token: 0x040033A8 RID: 13224
		private bool ᜋ;
	}
}

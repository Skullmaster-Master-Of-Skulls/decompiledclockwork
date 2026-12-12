using System;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields;
using Spire.Doc.Interface;

namespace Spire.Doc.Documents
{
	// Token: 0x02000493 RID: 1171
	public class TextBodySelection
	{
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600400B RID: 16395 RVA: 0x003B06B4 File Offset: 0x003AF6B4
		public Body TextBody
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

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600400C RID: 16396 RVA: 0x003B06F8 File Offset: 0x003AF6F8
		// (set) Token: 0x0600400D RID: 16397 RVA: 0x003B073C File Offset: 0x003AF73C
		public int ItemStartIndex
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

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600400E RID: 16398 RVA: 0x003B0780 File Offset: 0x003AF780
		// (set) Token: 0x0600400F RID: 16399 RVA: 0x003B07C4 File Offset: 0x003AF7C4
		public int ItemEndIndex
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
				return this.ᜂ;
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
				this.ᜂ = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x003B0808 File Offset: 0x003AF808
		// (set) Token: 0x06004011 RID: 16401 RVA: 0x003B084C File Offset: 0x003AF84C
		public int ParagraphItemStartIndex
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
				return this.ᜃ;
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
				this.ᜃ = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06004012 RID: 16402 RVA: 0x003B0890 File Offset: 0x003AF890
		// (set) Token: 0x06004013 RID: 16403 RVA: 0x003B08D4 File Offset: 0x003AF8D4
		public int ParagraphItemEndIndex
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
				return this.ᜄ;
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
				this.ᜄ = value;
			}
		}

		// Token: 0x06004014 RID: 16404 RVA: 0x003B0918 File Offset: 0x003AF918
		public TextBodySelection(ParagraphBase itemStart, ParagraphBase itemEnd)
		{
			int num = 1;
			this.ᜁ = -1;
			this.ᜂ = -1;
			this.ᜃ = -1;
			this.ᜄ = -1;
			base..ctor();
			Paragraph ownerParagraph = itemStart.OwnerParagraph;
			Paragraph ownerParagraph2 = itemEnd.OwnerParagraph;
			if (ownerParagraph.Owner != ownerParagraph2.Owner)
			{
				throw new ArgumentException(ClipboardData.b("\u0e66ᵨ\u0e6al㱮հቲݴͶ奸\u1a7a፼᭾ꆀ\uea82\uf184\ue286\ue488캊\ue38c\ueb8e놐ﺒ\ue094\ue496\ued98뮚ﾜ爵膠삢쪤즦\udda8쪪쒬솮풰ힲ閴\udeb6ힸ鮺튼톾꓀\ue3c2뇄ꋆ뇈뿊\uedcc귎뻐럒곔", num));
			}
			this.ᜀ = ownerParagraph.OwnerTextBody;
			this.ᜁ = ownerParagraph.ឯ();
			this.ᜂ = ownerParagraph2.ឯ();
			this.ᜃ = itemStart.ឯ();
			this.ᜄ = itemEnd.ឯ();
			this.ᜀ();
		}

		// Token: 0x06004015 RID: 16405 RVA: 0x003B09C4 File Offset: 0x003AF9C4
		public TextBodySelection(IBody textBody, int itemStartIndex, int itemEndIndex, int pItemStartIndex, int pItemEndIndex)
		{
			int num = 19;
			this.ᜁ = -1;
			this.ᜂ = -1;
			this.ᜃ = -1;
			this.ᜄ = -1;
			base..ctor();
			if (textBody == null)
			{
				throw new ArgumentNullException(ClipboardData.b("൸Ṻռ\u0b7e쎀\uec82\ue184ﺆ", num));
			}
			this.ᜀ = (Body)textBody;
			this.ᜁ = itemStartIndex;
			this.ᜂ = itemEndIndex;
			this.ᜃ = pItemStartIndex;
			this.ᜄ = pItemEndIndex;
			this.ᜀ();
		}

		// Token: 0x06004016 RID: 16406 RVA: 0x003B0A48 File Offset: 0x003AFA48
		internal int ᜀ(int A_0, int A_1)
		{
			int num;
			for (;;)
			{
				num = this.ᜂ - this.ᜁ;
				this.ᜁ += num;
				this.ᜂ += A_0;
				num = this.ᜄ - this.ᜃ;
				this.ᜃ += num;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AF;
					case 1:
						if (this.ᜁ == this.ᜂ)
						{
							goto IL_007A;
						}
						goto IL_00AF;
					case 2:
						this.ᜃ++;
						this.ᜄ += A_1 + 1;
						num2 = 0;
						continue;
					}
					break;
					IL_007A:
					num2 = 2;
					continue;
					IL_00AF:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						goto IL_00C5;
					}
				}
			}
			IL_00C5:
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ();
			return num;
		}

		// Token: 0x06004017 RID: 16407 RVA: 0x003B0B30 File Offset: 0x003AFB30
		private void ᜀ()
		{
			int num = 3;
			int num2 = 4;
			Paragraph paragraph;
			Paragraph paragraph2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜄ >= 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_019C;
				case 1:
					if (this.ᜂ >= this.ᜁ)
					{
						num2 = 12;
						continue;
					}
					goto IL_0316;
				case 2:
					num2 = 10;
					continue;
				case 3:
					if (this.ᜁ >= this.ᜀ.Items.Count)
					{
						num2 = 17;
						continue;
					}
					num2 = 1;
					continue;
				case 5:
					if (this.ᜂ >= this.ᜀ.Items.Count)
					{
						num2 = 7;
						continue;
					}
					paragraph = this.ᜀ.Items[this.ᜁ] as Paragraph;
					paragraph2 = this.ᜀ.Items[this.ᜂ] as Paragraph;
					num2 = 16;
					continue;
				case 6:
					num2 = 0;
					continue;
				case 7:
					goto IL_0279;
				case 8:
					if (paragraph2 != null)
					{
						num2 = 6;
						continue;
					}
					return;
				case 9:
					goto IL_02DB;
				case 10:
					if (this.ᜃ > paragraph.Items.Count)
					{
						num2 = 9;
						continue;
					}
					goto IL_008A;
				case 11:
					goto IL_0127;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021C;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 13:
					num2 = 19;
					continue;
				case 14:
					if (this.ᜄ > paragraph2.Items.Count)
					{
						num2 = 11;
						continue;
					}
					return;
				case 15:
					num2 = 14;
					continue;
				case 16:
					if (paragraph != null)
					{
						goto IL_021C;
					}
					goto IL_008A;
				case 17:
					goto IL_0311;
				case 18:
					num2 = 3;
					continue;
				case 19:
					if (this.ᜃ >= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0165;
				}
				if (true)
				{
				}
				if (this.ᜁ >= 0)
				{
					num2 = 18;
					continue;
				}
				goto IL_0129;
				IL_008A:
				num2 = 8;
				continue;
				IL_021C:
				num2 = 13;
			}
			IL_0127:
			goto IL_019C;
			IL_0129:
			throw new ArgumentOutOfRangeException(ClipboardData.b("Ѩ㑪Ѭ\u1b6eᑰṲ♴Ͷᡸॺॼ㙾\uef80\ue782\ue084ﾆ", num), ClipboardData.b("Ѩ㑪Ѭ\u1b6eᑰṲ♴Ͷᡸॺॼ㙾\uef80\ue782\ue084ﾆꦈ\ue28aﺌ꾎\ufd90\uf692\ue694\ue496릘\uef9a\uf59cﺞ쾠莢閤螦욨\ud9aa趬좮쎰횲풴쎶\udcb8즺鶼쮾\ua9c0ꋂꯄ\ue7c6", num) + this.ᜀ.Items.Count);
			IL_0165:
			throw new ArgumentOutOfRangeException(ClipboardData.b("Ѩ㑪ᵬ♮հᙲᡴ⑶൸\u1a7a\u0f7c\u0b7e좀\ued82\ue184\ue286\uf188", num), ClipboardData.b("Ѩ㑪ᵬ♮հᙲᡴ⑶൸\u1a7a\u0f7c\u0b7e좀\ued82\ue184\ue286\uf188ꮊ\ue48cﲎ놐ﾒ\uf094\ue496\uea98뮚\ue99c\uf79e삠춢薤鞦覨쒪\udfac辮횰솲킴횶춸\udeba쾼龾뗀ꯂ꓄꧆\ue9c8", num) + paragraph.Items.Count);
			IL_019C:
			throw new ArgumentOutOfRangeException(ClipboardData.b("Ѩ㑪ᵬ♮հᙲᡴ㉶\u1778ὺ㑼ᅾ\ue580\ue682ﶄ", num), ClipboardData.b("Ѩ㑪ᵬ♮հᙲᡴ㉶\u1778ὺ㑼ᅾ\ue580\ue682ﶄꞆ\ue088\uf88a권\ue38e\uf490\ue092\ue694랖\ued98\uf39aﲜ\uf19e膠鎢薤좦\udba8讪쪬\uddae풰튲솴튶쮸鮺즼ힾꃀ귂\ue5c4", num) + paragraph2.Items.Count);
			IL_0279:
			goto IL_0316;
			IL_02DB:
			goto IL_0165;
			IL_0311:
			goto IL_0129;
			IL_0316:
			throw new ArgumentOutOfRangeException(ClipboardData.b("Ѩ㑪Ѭ\u1b6eᑰṲぴ\u1976ᵸ㉺፼᭾\ue480ﮂ", num), string.Concat(new object[]
			{
				ClipboardData.b("Ѩ㑪Ѭ\u1b6eᑰṲぴ\u1976ᵸ㉺፼᭾\ue480ﮂꖄ\uee86愈ꮊ\ue18c\uea8e\ue290\ue092떔\ue396\uf198漢\uf39c뾞", num),
				this.ᜁ,
				ClipboardData.b("䥨ѪὬ佮ᙰŲ\u1074ᙶ൸Ṻ\u0f7c彾\uf580\ueb82\ue484\ue986ꦈ", num),
				this.ᜀ.Items.Count
			}));
		}

		// Token: 0x04002F8E RID: 12174
		private Body ᜀ;

		// Token: 0x04002F8F RID: 12175
		private byte[] \u2460\u00A1\u0093\u00A7;

		// Token: 0x04002F90 RID: 12176
		private float \u2593\u0080\u009A\u00A0;

		// Token: 0x04002F91 RID: 12177
		private int ᜁ;

		// Token: 0x04002F92 RID: 12178
		private int[] \u2593\u008D\u00A8\u00A6;

		// Token: 0x04002F93 RID: 12179
		private bool \u2609\u0089\u0082\u0083;

		// Token: 0x04002F94 RID: 12180
		private byte \u25D9\u00AF\u00AD\u0091;

		// Token: 0x04002F95 RID: 12181
		private int ᜂ;

		// Token: 0x04002F96 RID: 12182
		private int ᜃ;

		// Token: 0x04002F97 RID: 12183
		private int ᜄ;
	}
}

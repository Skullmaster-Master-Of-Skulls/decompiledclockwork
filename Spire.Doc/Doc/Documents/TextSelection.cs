using System;
using System.Collections;
using System.Collections.Generic;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;

namespace Spire.Doc.Documents
{
	// Token: 0x02000170 RID: 368
	public class TextSelection : IEnumerable
	{
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x000D2BBC File Offset: 0x000D1BBC
		public string SelectedText
		{
			get
			{
				int num = 14;
				int num2 = 0;
				int num4;
				int num5;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 1:
						num2 = 12;
						continue;
					case 2:
						num2 = 11;
						continue;
					case 3:
						goto IL_00EE;
					case 4:
						num3 = this.ᜂ.StartPos + this.ᜅ - num4;
						goto IL_00D0;
					case 5:
						if (this.ᜅ >= 0)
						{
							num2 = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0155;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 6:
						goto IL_010E;
					case 7:
						goto IL_0155;
					case 8:
						if (this.ᜄ != 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_0088;
					case 9:
						if (num5 < 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_01C4;
					case 10:
						num2 = 7;
						continue;
					case 11:
						if (this.ᜂ == null)
						{
							num2 = 6;
							continue;
						}
						num4 = this.ᜁ.StartPos;
						num2 = 8;
						continue;
					case 12:
						num3 = this.ᜂ.StartPos + this.ᜂ.TextLength - num4;
						goto IL_00D0;
					case 13:
						num4 += this.ᜄ;
						num2 = 14;
						continue;
					case 14:
						goto IL_0088;
					}
					if (this.ᜁ != null)
					{
						num2 = 2;
						continue;
					}
					break;
					IL_0088:
					num2 = 5;
					continue;
					IL_0155:
					if (this.ᜁ.SafeText)
					{
						num2 = 13;
						continue;
					}
					goto IL_0088;
					IL_00D0:
					num5 = num3;
					num2 = 9;
				}
				IL_00CA:
				return string.Empty;
				IL_00EE:
				throw new Exception(ClipboardData.b("\u2073፵w\u0e79屻ൽ\ue57f\uee81\ue183\ue585ﲇ\ue389\ue38b\ue08d낏\ue591\uf593\ue595뢗\uf799\uf39b瞧즟쒡춣쎥첧蒩貫節\ud8af\udbb1잳隵\udbb7햹즻튽꒿\ue2c1ꛃꏅ\ue8c7껉ꏋꃍ뗏\uf2d1ꏓ뻕뇗뛙맛ﻝ跟跡胣迥軧菩迫迭蓯鯱鯳飵\ud8f7闹髻\udefd珿洁焃琅欇漉Ⰻ樍缏焑愓笕紗琙栛〝", num));
				IL_010E:
				goto IL_00CA;
				IL_01C4:
				return this.OwnerParagraph.Text.Substring(num4, num5);
			}
		}

		// Token: 0x17000249 RID: 585
		public string this[int index]
		{
			get
			{
				string text;
				for (;;)
				{
					TextRange textRange = this.ᜃ[index];
					text = textRange.Text;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (index != 0)
							{
								goto IL_00AE;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E1;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num = 6;
								continue;
							}
							break;
						case 1:
							text = text.Substring(0, this.ᜅ - this.ᜄ);
							num = 7;
							continue;
						case 2:
							if (this.ᜅ != -1)
							{
								num = 1;
								continue;
							}
							return text;
						case 3:
							num = 2;
							continue;
						case 4:
							goto IL_00E1;
						case 5:
							if (index == this.ᜃ.Count - 1)
							{
								num = 3;
								continue;
							}
							return text;
						case 6:
							num = 4;
							continue;
						case 7:
							return text;
						case 8:
							text = text.Substring(this.ᜄ);
							num = 9;
							continue;
						case 9:
							goto IL_00AE;
						}
						break;
						IL_00AE:
						num = 5;
						continue;
						IL_00E1:
						if (this.ᜄ <= 0)
						{
							goto IL_00AE;
						}
						num = 8;
					}
				}
				return text;
			}
			set
			{
				TextRange textRange;
				string text;
				for (;;)
				{
					textRange = this.ᜃ[index];
					text = value;
					int num = 9;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 2;
							continue;
						case 1:
							goto IL_0110;
						case 2:
							if (this.ᜅ != -1)
							{
								num = 8;
								continue;
							}
							goto IL_013B;
						case 3:
							goto IL_009B;
						case 4:
							goto IL_00CF;
						case 5:
							num = 4;
							continue;
						case 6:
							text = textRange.Text.Substring(0, this.ᜄ) + text;
							num = 3;
							continue;
						case 7:
							if (index == this.ᜃ.Count)
							{
								num = 0;
								continue;
							}
							goto IL_013B;
						case 8:
							text += textRange.Text.Substring(this.ᜅ);
							if (true)
							{
							}
							num = 1;
							continue;
						case 9:
							if (index != 0)
							{
								goto IL_009B;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CF;
							default:
								if (false)
								{
								}
								num = 5;
								continue;
							}
							break;
						}
						break;
						IL_009B:
						num = 7;
						continue;
						IL_00CF:
						if (this.ᜄ <= 0)
						{
							goto IL_009B;
						}
						num = 6;
					}
				}
				IL_0110:
				IL_013B:
				textRange.Text = text;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x000D3034 File Offset: 0x000D2034
		public int Count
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
				return this.ᜃ.Count;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x000D307C File Offset: 0x000D207C
		internal Paragraph OwnerParagraph
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0077;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							this.ᜀ = this.ᜁ.OwnerParagraph;
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_0075;
					}
					if (this.ᜁ == null)
					{
						break;
					}
					num = 0;
				}
				IL_0075:
				IL_0077:
				return this.ᜀ;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x000D3108 File Offset: 0x000D2108
		internal TextRange StartTextRange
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
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x000D314C File Offset: 0x000D214C
		internal TextRange EndTextRange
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

		// Token: 0x06000CAB RID: 3243 RVA: 0x000D3190 File Offset: 0x000D2190
		public TextSelection(Paragraph para, int startCharPos, int endCharPos)
		{
			this.ᜀ = para;
			if (this.ᜀ.Items.Count == 0)
			{
				return;
			}
			TextRange textRange;
			this.ᜆ = spr\u1AB5.ᜀ(this.ᜀ, startCharPos + 1, out textRange);
			if (textRange == null)
			{
				return;
			}
			this.ᜄ = startCharPos - textRange.StartPos;
			this.ᜁ = textRange;
			this.ᜇ = spr\u1AB5.ᜀ(this.ᜀ, endCharPos, out textRange);
			if (this.ᜇ < this.ᜆ)
			{
				goto IL_0108;
			}
			if (textRange == null)
			{
				goto IL_0108;
			}
			this.ᜅ = endCharPos - textRange.StartPos;
			IL_00A9:
			this.ᜂ = textRange;
			if (this.ᜅ == textRange.TextLength)
			{
				this.ᜅ = -1;
			}
			for (int i = this.ᜆ; i <= this.ᜇ; i++)
			{
				textRange = this.ᜀ.Items[i] as TextRange;
				if (textRange != null)
				{
					this.ᜃ.Add(textRange);
				}
			}
			return;
			IL_0108:
			for (int j = para.Items.Count; j > 0; j--)
			{
				ParagraphBase paragraphBase = para[j - 1];
				if (paragraphBase is TextRange)
				{
					textRange = paragraphBase as TextRange;
					IL_003E:
					this.ᜅ = endCharPos - textRange.StartPos - 1;
					goto IL_00A9;
				}
			}
			goto IL_003E;
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x000D3308 File Offset: 0x000D2308
		public TextRange[] GetRanges()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 4;
					continue;
				case 1:
					goto IL_00BA;
				case 2:
					goto IL_0050;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0097;
					default:
						if (false)
						{
						}
						if (this.ᜅ != -1)
						{
							num = 1;
							continue;
						}
						goto IL_00CD;
					}
					break;
				case 5:
					if (this.ᜄ <= 0)
					{
						num = 0;
						continue;
					}
					goto IL_00BA;
				case 6:
					goto IL_00CB;
				}
				if (this.OwnerParagraph.Items.Count == 0)
				{
					num = 2;
					continue;
				}
				if (true)
				{
				}
				this.ᜀ();
				IL_0097:
				num = 5;
				continue;
				IL_00BA:
				this.ᜆ();
				num = 6;
			}
			IL_0050:
			return null;
			IL_00CB:
			IL_00CD:
			return this.ᜃ.ToArray();
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x000D33F0 File Offset: 0x000D23F0
		public TextRange GetAsOneRange()
		{
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜅ != -1)
					{
						num = 9;
						continue;
					}
					goto IL_0094;
				case 1:
					goto IL_0065;
				case 2:
					goto IL_0140;
				case 3:
					num = 0;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0140;
					default:
						if (false)
						{
						}
						if (this.Count > 1)
						{
							num = 11;
							continue;
						}
						goto IL_01AB;
					}
					break;
				case 5:
					goto IL_0165;
				case 6:
					goto IL_0094;
				case 7:
					if (this.ᜃ.Count <= 1)
					{
						num = 13;
						continue;
					}
					this.ᜃ[1].RemoveSelf();
					this.ᜃ.RemoveAt(1);
					num = 8;
					continue;
				case 8:
					goto IL_0103;
				case 9:
					goto IL_0167;
				case 11:
				{
					string selectedText = this.SelectedText;
					num = 2;
					continue;
				}
				case 12:
					if (this.ᜄ <= 0)
					{
						num = 3;
						continue;
					}
					goto IL_0167;
				case 13:
				{
					string selectedText;
					this.ᜁ.Text = selectedText;
					this.ᜂ = this.ᜁ;
					num = 5;
					continue;
				}
				}
				if (this.OwnerParagraph.Items.Count == 0)
				{
					num = 1;
					continue;
				}
				this.ᜀ();
				num = 12;
				continue;
				IL_0094:
				if (true)
				{
				}
				num = 4;
				continue;
				IL_0103:
				num = 7;
				continue;
				IL_0140:
				goto IL_0103;
				IL_0167:
				this.ᜆ();
				num = 6;
			}
			IL_0065:
			return null;
			IL_0165:
			IL_01AB:
			return this.ᜃ[0];
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x000D35B4 File Offset: 0x000D25B4
		internal int ᜄ()
		{
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜅ != -1)
					{
						num = 8;
						continue;
					}
					goto IL_0091;
				case 1:
					goto IL_015E;
				case 2:
					num = 9;
					continue;
				case 3:
					return 0;
				case 4:
					num = 0;
					continue;
				case 5:
					if (this.ᜄ <= 0)
					{
						num = 4;
						continue;
					}
					goto IL_0160;
				case 7:
					this.ᜁ = null;
					this.ᜂ = this.ᜁ;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return 0;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 8:
					goto IL_0160;
				case 9:
					goto IL_00EC;
				case 10:
					if (this.Count > 0)
					{
						num = 2;
						continue;
					}
					goto IL_01A2;
				case 11:
					goto IL_00EC;
				case 12:
					if (this.ᜃ.Count <= 0)
					{
						num = 7;
						continue;
					}
					this.ᜃ[0].RemoveSelf();
					this.ᜃ.RemoveAt(0);
					num = 11;
					continue;
				case 13:
					goto IL_0091;
				}
				if (this.OwnerParagraph.Items.Count == 0)
				{
					num = 3;
					continue;
				}
				this.ᜀ();
				num = 5;
				continue;
				IL_0091:
				num = 10;
				continue;
				IL_00EC:
				num = 12;
				continue;
				IL_0160:
				if (true)
				{
				}
				this.ᜆ();
				num = 13;
			}
			return 0;
			IL_015E:
			IL_01A2:
			return this.ᜆ;
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x000D376C File Offset: 0x000D276C
		internal void ᜂ()
		{
			int num = 5;
			for (;;)
			{
				IL_0012:
				switch (num)
				{
				case 0:
					goto IL_00CC;
				case 1:
					return;
				case 2:
					goto IL_00CC;
				case 3:
				{
					TextRange[] ranges = this.GetRanges();
					num = 6;
					continue;
				}
				case 4:
				{
					int num2;
					int num3;
					if (num2 >= num3)
					{
						num = 1;
						continue;
					}
					TextRange[] ranges;
					this.ᜈ[num2] = (TextRange)ranges[num2].Clone();
					num2++;
					num = 0;
					continue;
				}
				case 5:
					if (true)
					{
					}
					break;
				case 6:
				{
					TextRange[] ranges;
					while (ranges == null)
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
							num = 7;
							goto IL_0012;
						}
					}
					this.ᜈ = new TextRange[ranges.Length];
					int num2 = 0;
					int num3 = ranges.Length;
					num = 2;
					continue;
				}
				case 7:
					return;
				}
				if (this.ᜈ == null)
				{
					num = 3;
					continue;
				}
				return;
				IL_00CC:
				num = 4;
			}
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x000D3870 File Offset: 0x000D2870
		internal void ᜀ(Paragraph A_0, int A_1, bool A_2, CharacterFormat A_3)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜂ();
					TextRange[] array = this.ᜈ;
					int num = 0;
					int num2 = 4;
					for (;;)
					{
						TextRange textRange2;
						switch (num2)
						{
						case 0:
							goto IL_00EF;
						case 1:
							goto IL_00ED;
						case 2:
						{
							if (num >= array.Length)
							{
								num2 = 5;
								continue;
							}
							TextRange textRange = array[num];
							textRange2 = (TextRange)textRange.Clone();
							num2 = 3;
							continue;
						}
						case 3:
							if (A_2)
							{
								num2 = 1;
								continue;
							}
							goto IL_007B;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00ED;
							default:
								if (false)
								{
								}
								goto IL_00EF;
							}
							break;
						case 5:
							return;
						case 6:
							textRange2.CharacterFormat.ImportContainer(A_3);
							num2 = 8;
							continue;
						case 7:
							if (A_3 != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_007B;
						case 8:
							goto IL_007B;
						}
						break;
						IL_007B:
						if (true)
						{
						}
						A_0.Items.Insert(A_1, textRange2);
						A_1++;
						num++;
						num2 = 0;
						continue;
						IL_00ED:
						num2 = 7;
						continue;
						IL_00EF:
						num2 = 2;
					}
				}
				return;
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x000D39B0 File Offset: 0x000D29B0
		public IEnumerator GetEnumerator()
		{
			string[] array;
			for (;;)
			{
				array = new string[this.Count];
				int num = 0;
				int count = this.Count;
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0049;
					case 1:
						goto IL_0079;
					case 2:
						goto IL_0049;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						array[num] = this[num];
						num++;
						num2 = 2;
						continue;
					}
					break;
					IL_0049:
					num2 = 3;
				}
			}
			IL_0079:
			return array.GetEnumerator();
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x000D3A5C File Offset: 0x000D2A5C
		private void ᜀ()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int count;
					if (this.ᜇ < count)
					{
						num = 6;
						continue;
					}
					goto IL_00B6;
				}
				case 1:
					num = 8;
					continue;
				case 2:
					num = 7;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01AA;
					default:
						if (false)
						{
						}
						goto IL_00B6;
					}
					break;
				case 5:
					goto IL_00D2;
				case 6:
					num = 12;
					continue;
				case 7:
				{
					if (this.ᜂ.Owner != this.OwnerParagraph)
					{
						num = 13;
						continue;
					}
					int count = this.OwnerParagraph.Items.Count;
					goto IL_01AA;
				}
				case 8:
					if (this.ᜁ != this.OwnerParagraph.Items[this.ᜆ])
					{
						num = 9;
						continue;
					}
					goto IL_0065;
				case 9:
					goto IL_008A;
				case 10:
				{
					int count;
					if (this.ᜆ < count)
					{
						num = 1;
						continue;
					}
					goto IL_008A;
				}
				case 11:
					goto IL_0065;
				case 12:
					if (this.ᜂ != this.OwnerParagraph.Items[this.ᜇ])
					{
						num = 3;
						continue;
					}
					return;
				case 13:
					goto IL_0103;
				}
				if (this.ᜁ.Owner == this.OwnerParagraph)
				{
					num = 2;
					continue;
				}
				break;
				IL_0065:
				num = 0;
				continue;
				IL_008A:
				this.ᜆ = this.ᜁ.ឯ();
				if (true)
				{
				}
				num = 11;
				continue;
				IL_00B6:
				this.ᜇ = this.ᜂ.ឯ();
				num = 5;
				continue;
				IL_01AA:
				num = 10;
			}
			IL_00B0:
			throw new InvalidOperationException();
			IL_00D2:
			return;
			IL_0103:
			goto IL_00B0;
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x000D3C38 File Offset: 0x000D2C38
		internal void ᜆ()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.Count == 1)
					{
						num = 2;
						continue;
					}
					goto IL_010E;
				case 2:
					num = 7;
					continue;
				case 3:
					goto IL_029B;
				case 4:
					if (this.ᜉ != null)
					{
						num = 9;
						continue;
					}
					goto IL_029B;
				case 5:
					this.ᜀ(false);
					if (true)
					{
					}
					num = 13;
					continue;
				case 6:
				{
					TextRange textRange = new TextRange(this.OwnerParagraph.Document);
					textRange.Text = this.ᜂ.Text.Substring(this.ᜅ);
					textRange.CharacterFormat.ImportContainer(this.ᜂ.CharacterFormat);
					this.ᜂ.Text = this.ᜂ.Text.Substring(0, this.ᜅ);
					this.OwnerParagraph.Items.Insert(this.ᜇ + 1, textRange);
					num = 8;
					continue;
				}
				case 7:
					if (this.ᜅ >= 0)
					{
						num = 11;
						continue;
					}
					goto IL_010E;
				case 8:
					if (this.ᜉ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0263;
				case 9:
					this.ᜀ(true);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017C;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 10:
					return;
				case 11:
					this.ᜅ -= this.ᜄ;
					num = 15;
					continue;
				case 12:
					goto IL_023C;
				case 13:
					goto IL_017C;
				case 14:
					if (this.ᜅ > 0)
					{
						num = 6;
						continue;
					}
					return;
				case 15:
					goto IL_010E;
				case 16:
				{
					TextRange textRange2 = new TextRange(this.OwnerParagraph.Document);
					textRange2.Text = this.ᜁ.Text.Substring(0, this.ᜄ);
					textRange2.CharacterFormat.ImportContainer(this.ᜁ.CharacterFormat);
					this.ᜁ.Text = this.ᜁ.Text.Substring(this.ᜄ);
					this.OwnerParagraph.Items.Insert(this.ᜆ, textRange2);
					this.ᜆ++;
					this.ᜇ++;
					num = 4;
					continue;
				}
				}
				if (this.ᜄ > 0)
				{
					num = 16;
					continue;
				}
				goto IL_023C;
				IL_010E:
				this.ᜄ = 0;
				num = 12;
				continue;
				IL_023C:
				num = 14;
				continue;
				IL_0263:
				this.ᜅ = -1;
				num = 10;
				continue;
				IL_017C:
				goto IL_0263;
				IL_029B:
				num = 1;
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x000D3F28 File Offset: 0x000D2F28
		private void ᜀ(bool A_0)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch (0)
				{
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0036;
					}
					break;
				}
			}
			IL_0036:
			if (false)
			{
			}
			using (List<TextSelection>.Enumerator enumerator = this.ᜉ.GetEnumerator())
			{
				int num = 23;
				for (;;)
				{
					TextSelection textSelection;
					int num2;
					TextRange textRange;
					int num3;
					TextRange textRange2;
					switch (num)
					{
					case 0:
						num = 12;
						continue;
					case 1:
						textSelection.ᜂ = (TextRange)this.ᜂ.NextSibling;
						textSelection.ᜃ[textSelection.ᜃ.Count - 1] = textSelection.ᜂ;
						num = 6;
						continue;
					case 2:
						num = 10;
						continue;
					case 3:
						num2 = this.ᜄ;
						goto IL_02A9;
					case 4:
						num = 14;
						continue;
					case 5:
						goto IL_0144;
					case 6:
						goto IL_01E6;
					case 8:
						if (!A_0)
						{
							num = 24;
							continue;
						}
						num = 9;
						continue;
					case 9:
						textRange = this.ᜁ;
						goto IL_01C5;
					case 10:
						if (!A_0)
						{
							num = 1;
							continue;
						}
						goto IL_01E6;
					case 11:
						textRange = this.ᜂ;
						goto IL_01C5;
					case 12:
						num2 = this.ᜅ;
						goto IL_02A9;
					case 13:
						if (textSelection.ᜅ >= 0)
						{
							num = 17;
							continue;
						}
						break;
					case 14:
						goto IL_033E;
					case 15:
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						textSelection = enumerator.Current;
						num = 19;
						continue;
					case 16:
						textSelection.ᜁ = (TextRange)this.ᜂ.NextSibling;
						textSelection.ᜃ[0] = textSelection.ᜁ;
						num = 21;
						continue;
					case 17:
						textSelection.ᜅ -= num3;
						num = 7;
						continue;
					case 18:
						num = 26;
						continue;
					case 19:
						if (textSelection != this)
						{
							num = 25;
							continue;
						}
						break;
					case 20:
						if (textSelection.ᜁ == textRange2)
						{
							num = 18;
							continue;
						}
						goto IL_0144;
					case 21:
						goto IL_02F3;
					case 22:
						if (textSelection.ᜂ == textRange2)
						{
							num = 2;
							continue;
						}
						break;
					case 24:
						num = 11;
						continue;
					case 25:
						num = 8;
						continue;
					case 26:
						if (!A_0)
						{
							num = 16;
							continue;
						}
						goto IL_02F3;
					case 27:
						if (!A_0)
						{
							num = 0;
							continue;
						}
						num = 3;
						continue;
					}
					goto IL_00CC;
					IL_0144:
					num = 22;
					continue;
					IL_01C5:
					textRange2 = textRange;
					num = 27;
					continue;
					IL_01E6:
					num = 13;
					continue;
					IL_020C:
					num = 15;
					continue;
					IL_00CC:
					goto IL_020C;
					IL_02A9:
					num3 = num2;
					num = 20;
					continue;
					IL_02F3:
					textSelection.ᜄ -= num3;
					num = 5;
				}
				IL_033E:;
			}
		}

		// Token: 0x04001436 RID: 5174
		private Paragraph ᜀ;

		// Token: 0x04001437 RID: 5175
		private TextRange ᜁ;

		// Token: 0x04001438 RID: 5176
		private TextRange ᜂ;

		// Token: 0x04001439 RID: 5177
		private byte[] \u2593\u0086\u00AF\u00AD;

		// Token: 0x0400143A RID: 5178
		private List<TextRange> ᜃ = new List<TextRange>();

		// Token: 0x0400143B RID: 5179
		private float[] \u2593\u0084\u009B\u0096;

		// Token: 0x0400143C RID: 5180
		private int ᜄ;

		// Token: 0x0400143D RID: 5181
		private int ᜅ;

		// Token: 0x0400143E RID: 5182
		private byte \u25D9\u00AD\u00AC\u009D;

		// Token: 0x0400143F RID: 5183
		private int ᜆ;

		// Token: 0x04001440 RID: 5184
		private byte \u2593\u00A5\u009E\u008A;

		// Token: 0x04001441 RID: 5185
		private int ᜇ;

		// Token: 0x04001442 RID: 5186
		private TextRange[] ᜈ;

		// Token: 0x04001443 RID: 5187
		private long[] \u25D9\u009D\u0085\u0086;

		// Token: 0x04001444 RID: 5188
		private float[] \u2593\u00A8\u0089\u008E;

		// Token: 0x04001445 RID: 5189
		internal spr\u226E ᜉ;
	}
}

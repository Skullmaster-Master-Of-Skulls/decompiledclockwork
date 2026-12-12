using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;

// Token: 0x0200034A RID: 842
internal class spr\u2194
{
	// Token: 0x06002D06 RID: 11526 RVA: 0x002B2770 File Offset: 0x002B1770
	internal HybridDictionary ᜂ()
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
					continue;
				default:
					goto IL_0069;
				}
				break;
			case 1:
				this.ᜆ = new HybridDictionary();
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜆ != null)
			{
				goto IL_0071;
			}
			num = 1;
		}
		IL_0069:
		if (false)
		{
		}
		IL_0071:
		return this.ᜆ;
	}

	// Token: 0x06002D08 RID: 11528 RVA: 0x002B2814 File Offset: 0x002B1814
	public string ᜀ(Document A_0)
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
		this.ᜄ = A_0;
		this.ᜃ = true;
		this.ᜀ();
		this.ᜃ = false;
		return this.ᜁ;
	}

	// Token: 0x06002D09 RID: 11529 RVA: 0x002B2870 File Offset: 0x002B1870
	public void ᜀ(TextWriter A_0, IDocument A_1)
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
		this.ᜀ = A_0;
		this.ᜄ = A_1 as Document;
		this.ᜀ();
	}

	// Token: 0x06002D0A RID: 11530 RVA: 0x002B28C4 File Offset: 0x002B18C4
	public void ᜀ(StreamReader A_0, IDocument A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			string text;
			string[] array;
			for (;;)
			{
				IL_0088:
				text = A_0.ReadToEnd();
				array = text.Split(ClipboardData.b("籵", num).ToCharArray());
				int num2 = 4;
				for (;;)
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
						int num3;
						int num4;
						switch (num2)
						{
						case 0:
							goto IL_0275;
						case 1:
						{
							if (num3 >= num4)
							{
								num2 = 5;
								continue;
							}
							string text2 = array[num3];
							text2 = text2.Trim(ClipboardData.b("筵", num).ToCharArray());
							num2 = 9;
							continue;
						}
						case 2:
							if (num3 + 1 < num4)
							{
								num2 = 16;
								continue;
							}
							goto IL_014A;
						case 3:
							goto IL_01AA;
						case 4:
							if (A_1.LastParagraph == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0275;
						case 5:
							goto IL_01C6;
						case 6:
							goto IL_014A;
						case 7:
							A_1.LastSection.Body.AddParagraph();
							num2 = 6;
							continue;
						case 8:
						{
							if (true)
							{
							}
							string text2;
							((IParagraph)A_1.LastParagraph).AppendText(text2);
							num2 = 2;
							continue;
						}
						case 9:
						{
							string text2;
							if (text2 != string.Empty)
							{
								num2 = 17;
								continue;
							}
							goto IL_014A;
						}
						case 10:
							num2 = 11;
							continue;
						case 11:
							if (A_1.LastSection == null)
							{
								goto IL_017D;
							}
							A_1.LastSection.Body.AddParagraph();
							num2 = 12;
							continue;
						case 12:
							goto IL_0275;
						case 13:
							if (array[num3 + 1] != string.Empty)
							{
								num2 = 7;
								continue;
							}
							goto IL_014A;
						case 14:
							goto IL_01AA;
						case 15:
						{
							string text2;
							if (text2 != ClipboardData.b("筵", num))
							{
								num2 = 8;
								continue;
							}
							goto IL_014A;
						}
						case 16:
							num2 = 13;
							continue;
						case 17:
							num2 = 15;
							continue;
						case 18:
							A_1.CreateMinialDocument();
							num2 = 0;
							continue;
						}
						goto IL_0088;
						IL_014A:
						num3++;
						num2 = 3;
						continue;
						IL_01AA:
						num2 = 1;
						continue;
						IL_0275:
						num3 = 0;
						num4 = array.Length;
						num2 = 14;
						continue;
					}
					}
					IL_017D:
					num2 = 18;
				}
			}
			IL_01C6:
			this.ᜀ(text, array, A_1);
			return;
		}
		}
	}

	// Token: 0x06002D0B RID: 11531 RVA: 0x002B2B68 File Offset: 0x002B1B68
	public void ᜀ(TextReader A_0, IDocument A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			string text;
			string[] array;
			for (;;)
			{
				text = A_0.ReadToEnd();
				array = text.Split(ClipboardData.b("恩", num).ToCharArray());
				int num2 = 3;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_01A7;
					case 1:
						A_1.LastSection.Body.AddParagraph();
						num2 = 10;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0096;
						default:
							if (false)
							{
							}
							A_1.CreateMinialDocument();
							num2 = 14;
							continue;
						}
						break;
					case 3:
						goto IL_0096;
					case 4:
						goto IL_01C3;
					case 5:
					{
						string text2;
						((IParagraph)A_1.LastParagraph).AppendText(text2);
						num2 = 16;
						continue;
					}
					case 6:
					{
						string text2;
						if (text2 != string.Empty)
						{
							num2 = 17;
							continue;
						}
						goto IL_0147;
					}
					case 7:
						num2 = 18;
						continue;
					case 8:
						goto IL_01A7;
					case 9:
						if (array[num3 + 1] != string.Empty)
						{
							num2 = 1;
							continue;
						}
						goto IL_0147;
					case 10:
						goto IL_0147;
					case 11:
					{
						if (num3 >= num4)
						{
							num2 = 4;
							continue;
						}
						if (true)
						{
						}
						string text2 = array[num3];
						text2 = text2.Trim(ClipboardData.b("杩", num).ToCharArray());
						num2 = 6;
						continue;
					}
					case 12:
					{
						string text2;
						if (text2 != ClipboardData.b("杩", num))
						{
							num2 = 5;
							continue;
						}
						goto IL_0147;
					}
					case 13:
						goto IL_0272;
					case 14:
						goto IL_0272;
					case 15:
						num2 = 9;
						continue;
					case 16:
						if (num3 + 1 < num4)
						{
							num2 = 15;
							continue;
						}
						goto IL_0147;
					case 17:
						num2 = 12;
						continue;
					case 18:
						if (A_1.LastSection == null)
						{
							num2 = 2;
							continue;
						}
						A_1.LastSection.Body.AddParagraph();
						num2 = 13;
						continue;
					}
					break;
					IL_0096:
					if (A_1.LastParagraph == null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0272;
					IL_0147:
					num3++;
					num2 = 8;
					continue;
					IL_01A7:
					num2 = 11;
					continue;
					IL_0272:
					num3 = 0;
					num4 = array.Length;
					num2 = 0;
				}
			}
			IL_01C3:
			this.ᜀ(text, array, A_1);
			return;
		}
		}
	}

	// Token: 0x06002D0C RID: 11532 RVA: 0x002B2E08 File Offset: 0x002B1E08
	private void ᜀ(string A_0, string[] A_1, IDocument A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			for (;;)
			{
				for (;;)
				{
					num2 = A_1.Length;
					num3 = 0;
					int num4 = 0;
					int num5 = 2;
					for (;;)
					{
						int num6;
						switch (num5)
						{
						case 0:
							goto IL_0193;
						case 1:
							goto IL_007A;
						case 2:
							goto IL_0166;
						case 3:
						{
							string text;
							if (text != string.Empty)
							{
								num5 = 13;
								continue;
							}
							goto IL_014F;
						}
						case 4:
							goto IL_01C6;
						case 5:
						{
							if (true)
							{
							}
							string text2;
							if (text2 == string.Empty)
							{
								num5 = 4;
								continue;
							}
							string[] array = text2.Split(ClipboardData.b("乭", num).ToCharArray());
							string[] array2 = array;
							num6 = 0;
							num5 = 11;
							continue;
						}
						case 6:
							goto IL_00E3;
						case 7:
							num5 = 5;
							continue;
						case 8:
							goto IL_014F;
						case 9:
						{
							if (num4 >= A_1.Length)
							{
								num5 = 0;
								continue;
							}
							string text2 = A_1[num4];
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num5 = 15;
								continue;
							}
							break;
						}
						case 10:
							goto IL_00E3;
						case 11:
							goto IL_007A;
						case 12:
						{
							string[] array2;
							if (num6 >= array2.Length)
							{
								num5 = 6;
								continue;
							}
							string text = array2[num6];
							num5 = 3;
							continue;
						}
						case 13:
							num3++;
							num5 = 8;
							continue;
						case 14:
							goto IL_0166;
						case 15:
						{
							string text2;
							if (!(text2 == ClipboardData.b("捭", num)))
							{
								num5 = 7;
								continue;
							}
							goto IL_01C6;
						}
						}
						break;
						IL_007A:
						num5 = 12;
						continue;
						IL_00E3:
						num4++;
						num5 = 14;
						continue;
						IL_014F:
						num6++;
						num5 = 1;
						continue;
						IL_0166:
						num5 = 9;
						continue;
						IL_01C6:
						num2--;
						num5 = 10;
					}
				}
			}
			IL_0193:
			A_0 = A_0.Replace(ClipboardData.b("乭", num), string.Empty);
			A_0 = A_0.Replace(ClipboardData.b("摭", num), string.Empty);
			A_0 = A_0.Replace(ClipboardData.b("捭", num), string.Empty);
			A_2.BuiltinDocumentProperties.ParagraphCount = num2;
			A_2.BuiltinDocumentProperties.WordCount = num3;
			A_2.BuiltinDocumentProperties.CharCount = A_0.Length;
			return;
		}
		}
	}

	// Token: 0x06002D0D RID: 11533 RVA: 0x002B30A0 File Offset: 0x002B20A0
	protected void ᜁ(Document A_0)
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
	}

	// Token: 0x06002D0E RID: 11534 RVA: 0x002B30DC File Offset: 0x002B20DC
	protected void ᜀ(IBody A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_0.ChildObjects.Count - 1;
				BodyRegion bodyRegion = null;
				int num2 = 0;
				int num3 = 13;
				for (;;)
				{
					bool flag;
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						num3 = 7;
						continue;
					case 1:
						goto IL_00E8;
					case 2:
						num3 = 6;
						continue;
					case 3:
						goto IL_015A;
					case 4:
						return;
					case 5:
						goto IL_00E8;
					case 6:
						flag = false;
						goto IL_013E;
					case 7:
					{
						DocumentObjectType documentObjectType;
						if (documentObjectType != DocumentObjectType.Table)
						{
							num3 = 12;
							continue;
						}
						this.ᜀ(bodyRegion as ITable);
						num3 = 5;
						continue;
					}
					case 8:
					{
						if (num2 > num)
						{
							num3 = 4;
							continue;
						}
						bodyRegion = A_0.ChildObjects[num2] as BodyRegion;
						DocumentObjectType documentObjectType = bodyRegion.DocumentObjectType;
						num3 = 9;
						continue;
					}
					case 9:
					{
						DocumentObjectType documentObjectType;
						if (documentObjectType != DocumentObjectType.Paragraph)
						{
							num3 = 0;
							continue;
						}
						num3 = 14;
						continue;
					}
					case 10:
						goto IL_00E8;
					case 11:
						flag = true;
						goto IL_013E;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num3 = 10;
							continue;
						}
						break;
					case 13:
						goto IL_015A;
					case 14:
						if (bodyRegion as Paragraph != this.ᜅ)
						{
							num3 = 2;
							continue;
						}
						num3 = 11;
						continue;
					}
					break;
					IL_00E8:
					num2++;
					num3 = 3;
					continue;
					IL_013E:
					bool flag2 = flag;
					this.ᜀ(bodyRegion as IParagraph, flag2);
					num3 = 1;
					continue;
					IL_015A:
					num3 = 8;
				}
			}
			return;
		}
	}

	// Token: 0x06002D0F RID: 11535 RVA: 0x002B32B0 File Offset: 0x002B22B0
	protected void ᜀ(IParagraph A_0, bool A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ(A_0);
				int num = 0;
				int count = A_0.Items.Count;
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007E;
					case 1:
						goto IL_007E;
					case 2:
						goto IL_0150;
					case 3:
					{
						IL_01DB:
						IParagraphBase paragraphBase;
						if ((paragraphBase as Break).BreakType == BreakType.LineBreak)
						{
							num2 = 9;
							continue;
						}
						goto IL_007E;
					}
					case 4:
						return;
					case 5:
						goto IL_007E;
					case 6:
						num2 = 12;
						continue;
					case 7:
					{
						if (num >= count)
						{
							num2 = 6;
							continue;
						}
						IParagraphBase paragraphBase = A_0[num];
						DocumentObjectType documentObjectType = paragraphBase.DocumentObjectType;
						num2 = 10;
						continue;
					}
					case 8:
						this.ᜃ();
						num2 = 4;
						continue;
					case 9:
						this.ᜃ();
						num2 = 1;
						continue;
					case 10:
					{
						DocumentObjectType documentObjectType;
						if (documentObjectType != DocumentObjectType.TextRange)
						{
							num2 = 16;
							continue;
						}
						if (true)
						{
						}
						IParagraphBase paragraphBase;
						this.ᜀ(paragraphBase as ITextRange);
						num2 = 0;
						continue;
					}
					case 11:
						goto IL_0150;
					case 12:
						if (!A_1)
						{
							num2 = 8;
							continue;
						}
						return;
					case 13:
						goto IL_007E;
					case 14:
					{
						DocumentObjectType documentObjectType;
						switch (documentObjectType)
						{
						case DocumentObjectType.TextBox:
						{
							IParagraphBase paragraphBase;
							this.ᜀ((paragraphBase as TextBox).Body);
							num2 = 5;
							continue;
						}
						case DocumentObjectType.Break:
							num2 = 3;
							continue;
						default:
							num2 = 15;
							continue;
						}
						break;
					}
					case 15:
						num2 = 13;
						continue;
					case 16:
						num2 = 14;
						continue;
					}
					break;
					IL_007E:
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01DB;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					IL_0150:
					num2 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x06002D10 RID: 11536 RVA: 0x002B34C4 File Offset: 0x002B24C4
	protected void ᜀ(ITable A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0034;
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			IL_0034:
			IEnumerator enumerator = A_0.Rows.GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0164;
					case 1:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0117;
								case 2:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 4;
										continue;
									}
									TableCell tableCell = (TableCell)enumerator2.Current;
									this.ᜀ(tableCell);
									num = 1;
									continue;
								}
								case 4:
									num = 0;
									continue;
								}
								IL_00D4:
								num = 2;
								continue;
								goto IL_00D4;
							}
							IL_0117:
							break;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0161;
									case 1:
										if (disposable != null)
										{
											num = 2;
											continue;
										}
										goto IL_0163;
									case 2:
										disposable.Dispose();
										num = 0;
										continue;
									}
									break;
								}
							}
							IL_0161:
							IL_0163:;
						}
						goto IL_0164;
					case 2:
						goto IL_0170;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						TableRow tableRow = (TableRow)enumerator.Current;
						IEnumerator enumerator2 = tableRow.Cells.GetEnumerator();
						num = 1;
						continue;
					}
					}
					IL_008D:
					num = 3;
					continue;
					goto IL_008D;
					IL_0164:
					num = 2;
				}
				IL_0170:;
			}
			finally
			{
				if (true)
				{
				}
				for (;;)
				{
					IDisposable disposable2 = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_01BF;
						case 1:
							disposable2.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable2 != null)
							{
								num = 1;
								continue;
							}
							goto IL_01C1;
						}
						break;
					}
				}
				IL_01BF:
				IL_01C1:;
			}
			return;
		}
		}
	}

	// Token: 0x06002D11 RID: 11537 RVA: 0x002B36C8 File Offset: 0x002B26C8
	protected void ᜀ(ISection A_0, bool A_1)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				this.ᜀ.WriteLine("");
				num2 = 5;
				continue;
			case 2:
				goto IL_00CD;
			case 3:
				this.ᜁ += ClipboardData.b("摨慪", num);
				num2 = 2;
				continue;
			case 4:
				if (!A_1)
				{
					num2 = 0;
					continue;
				}
				goto IL_00CF;
			case 5:
				goto IL_006D;
			}
			if (this.ᜃ)
			{
				num2 = 3;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006D;
				default:
					if (false)
					{
					}
					num2 = 4;
					break;
				}
			}
		}
		IL_006D:
		IL_00CD:
		IL_00CF:
		this.ᜂ++;
	}

	// Token: 0x06002D12 RID: 11538 RVA: 0x002B37B4 File Offset: 0x002B27B4
	protected void ᜀ(ITextRange A_0)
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
			if (!this.ᜃ)
			{
				this.ᜀ.Write(A_0.Text);
				return;
			}
			break;
		}
		this.ᜁ += A_0.Text;
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x002B3824 File Offset: 0x002B2824
	protected void ᜀ(IParagraph A_0)
	{
		int num = 16;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_029E;
			case 1:
				goto IL_02A3;
			case 2:
				if (A_0.ListFormat.IsRestartNumbering)
				{
					num2 = 1;
					continue;
				}
				num2 = 15;
				continue;
			case 3:
				num2 = 17;
				continue;
			case 4:
				this.ᜀ(A_0.ListFormat, false);
				num2 = 14;
				continue;
			case 5:
				goto IL_00FD;
			case 6:
				if (A_0.ListFormat.CurrentListStyle.ListType != ListType.Bulleted)
				{
					goto IL_022C;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02A3;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 8:
				if (this.ᜃ)
				{
					num2 = 0;
					continue;
				}
				this.ᜀ.Write(A_0.ListFormat.CurrentListLevel.NumberPrefix + Convert.ToString(this.ᜀ(A_0.ListFormat) + 1) + A_0.ListFormat.CurrentListLevel.NumberSufix + ClipboardData.b("噵塷", num));
				num2 = 16;
				continue;
			case 9:
				goto IL_027D;
			case 10:
				if (this.ᜃ)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				goto IL_030A;
			case 11:
				if (A_0.ListFormat.CurrentListStyle.ListType != ListType.NoList)
				{
					num2 = 13;
					continue;
				}
				return;
			case 12:
				num2 = 6;
				continue;
			case 13:
				num2 = 2;
				continue;
			case 14:
				goto IL_027D;
			case 15:
				if (A_0.ListFormat.ListLevelNumber == 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_027D;
			case 16:
				goto IL_0227;
			case 17:
				if (A_0.ListFormat.CurrentListLevel.PatternType == ListPatternType.Bullet)
				{
					num2 = 18;
					continue;
				}
				goto IL_022C;
			case 18:
				num2 = 10;
				continue;
			}
			if (A_0.ListFormat.CurrentListStyle != null)
			{
				num2 = 12;
				continue;
			}
			return;
			IL_022C:
			num2 = 11;
			continue;
			IL_027D:
			num2 = 8;
			continue;
			IL_02A3:
			this.ᜀ(A_0.ListFormat, true);
			num2 = 9;
		}
		IL_00FD:
		this.ᜁ += ClipboardData.b("屵塷", num);
		return;
		IL_0227:
		return;
		IL_029E:
		string text = this.ᜁ;
		this.ᜁ = string.Concat(new string[]
		{
			text,
			A_0.ListFormat.CurrentListLevel.NumberPrefix,
			Convert.ToString(this.ᜀ(A_0.ListFormat) + 1),
			A_0.ListFormat.CurrentListLevel.NumberSufix,
			ClipboardData.b("噵塷", num)
		});
		return;
		IL_030A:
		this.ᜀ.Write(ClipboardData.b("屵塷", num));
	}

	// Token: 0x06002D14 RID: 11540 RVA: 0x002B3B58 File Offset: 0x002B2B58
	protected void ᜃ()
	{
		int num = 2;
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
			if (this.ᜃ)
			{
				this.ᜁ += ClipboardData.b("敧恩", num);
				return;
			}
			break;
		}
		this.ᜀ.WriteLine("");
	}

	// Token: 0x06002D15 RID: 11541 RVA: 0x002B3BD8 File Offset: 0x002B2BD8
	private void ᜁ()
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
			if (this.ᜄ.LastSection.HeadersFooters.Footer.ChildObjects.Count > 0)
			{
				this.ᜅ = this.ᜄ.LastSection.HeadersFooters.Footer.LastParagraph as Paragraph;
				return;
			}
			break;
		}
		this.ᜅ = this.ᜄ.LastParagraph;
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x002B3C70 File Offset: 0x002B2C70
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Section section = null;
				int num = this.ᜄ.Sections.Count - 1;
				this.ᜁ();
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					bool flag;
					switch (num3)
					{
					case 0:
						goto IL_006B;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0092;
						default:
							if (false)
							{
							}
							goto IL_006B;
						}
						break;
					case 3:
						flag = false;
						goto IL_00D1;
					case 4:
						if (num2 > num)
						{
							num3 = 1;
							continue;
						}
						goto IL_0092;
					case 5:
						flag = true;
						goto IL_00D1;
					case 6:
						if (num2 != num)
						{
							num3 = 7;
							continue;
						}
						num3 = 5;
						continue;
					case 7:
						num3 = 3;
						continue;
					}
					break;
					IL_006B:
					num3 = 4;
					continue;
					IL_0092:
					section = this.ᜄ.Sections[num2];
					num3 = 6;
					continue;
					IL_00D1:
					bool flag2 = flag;
					this.ᜀ(this.ᜀ(section, this.ᜂ));
					this.ᜀ(section.Body);
					this.ᜀ(section, flag2);
					this.ᜀ(this.ᜁ(section, this.ᜂ - 1));
					num2++;
					num3 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x002B3DC4 File Offset: 0x002B2DC4
	private IBody ᜁ(Section A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			for (;;)
			{
				HeaderFooterType headerFooterType;
				HeaderFooter headerFooter;
				HeaderFooterType headerFooterType2;
				switch (num)
				{
				case 0:
					goto IL_0134;
				case 1:
					goto IL_00E3;
				case 2:
				{
					int num2 = A_1 - 1;
					num = 10;
					continue;
				}
				case 3:
					goto IL_0179;
				case 5:
					if (headerFooterType == headerFooter.Type)
					{
						num = 22;
						continue;
					}
					goto IL_00E3;
				case 6:
				{
					int num2;
					num2--;
					num = 1;
					continue;
				}
				case 7:
				{
					int num2;
					if (num2 < 0)
					{
						num = 9;
						continue;
					}
					if (true)
					{
					}
					Section section = this.ᜄ.Sections[num2];
					headerFooter = section.HeadersFooters[headerFooterType];
					num = 0;
					continue;
				}
				case 8:
					headerFooterType2 = HeaderFooterType.FooterOdd;
					goto IL_017B;
				case 9:
					goto IL_0151;
				case 10:
					goto IL_00E3;
				case 11:
					if (A_1 > 0)
					{
						num = 2;
						continue;
					}
					goto IL_0151;
				case 12:
					num = 18;
					continue;
				case 13:
					num = 11;
					continue;
				case 14:
					headerFooterType2 = HeaderFooterType.FooterFirstPage;
					goto IL_017B;
				case 15:
					if (A_0.PageSetup.DifferentFirstPageHeaderFooter)
					{
						num = 3;
						continue;
					}
					goto IL_029A;
				case 16:
					if (A_0.HeadersFooters[headerFooterType].LinkToPrevious)
					{
						num = 13;
						continue;
					}
					goto IL_0151;
				case 17:
					if (headerFooter.LinkToPrevious)
					{
						goto IL_00E3;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0134;
					default:
						if (false)
						{
						}
						num = 19;
						continue;
					}
					break;
				case 18:
					if (headerFooter.LinkToPrevious)
					{
						num = 6;
						continue;
					}
					goto IL_0230;
				case 19:
				{
					Section section;
					A_0.HeadersFooters[headerFooterType] = section.HeadersFooters[headerFooterType];
					num = 21;
					continue;
				}
				case 20:
					num = 8;
					continue;
				case 21:
					goto IL_0151;
				case 22:
					num = 17;
					continue;
				}
				if (!A_0.PageSetup.DifferentFirstPageHeaderFooter)
				{
					num = 20;
					continue;
				}
				num = 14;
				continue;
				IL_00E3:
				num = 7;
				continue;
				IL_0134:
				if (headerFooterType == headerFooter.Type)
				{
					num = 12;
					continue;
				}
				goto IL_0230;
				IL_0151:
				num = 15;
				continue;
				IL_017B:
				headerFooterType = headerFooterType2;
				num = 16;
				continue;
				IL_0230:
				num = 5;
			}
			IL_0179:
			return A_0.HeadersFooters.FirstPageFooter;
			IL_029A:
			return A_0.HeadersFooters.Footer;
		}
		}
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x002B4078 File Offset: 0x002B3078
	private IBody ᜀ(Section A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 10;
			for (;;)
			{
				HeaderFooterType headerFooterType;
				HeaderFooter headerFooter;
				HeaderFooterType headerFooterType2;
				switch (num)
				{
				case 0:
					num = 14;
					continue;
				case 1:
					num = 11;
					continue;
				case 2:
					goto IL_0149;
				case 3:
					goto IL_0171;
				case 4:
				{
					int num2;
					num2--;
					num = 8;
					continue;
				}
				case 5:
				{
					Section section;
					A_0.HeadersFooters[headerFooterType] = section.HeadersFooters[headerFooterType];
					num = 2;
					continue;
				}
				case 6:
					if (headerFooterType == headerFooter.Type)
					{
						num = 0;
						continue;
					}
					goto IL_00E3;
				case 7:
					headerFooterType2 = HeaderFooterType.HeaderOdd;
					goto IL_0173;
				case 8:
					goto IL_00E3;
				case 9:
					goto IL_0149;
				case 11:
					if (A_1 > 0)
					{
						num = 15;
						continue;
					}
					goto IL_0149;
				case 12:
					goto IL_00E3;
				case 13:
					if (A_0.PageSetup.DifferentFirstPageHeaderFooter)
					{
						num = 3;
						continue;
					}
					goto IL_0292;
				case 14:
					if (headerFooter.LinkToPrevious)
					{
						goto IL_00E3;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_012C;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 15:
				{
					int num2 = A_1 - 1;
					num = 12;
					continue;
				}
				case 16:
					if (A_0.HeadersFooters[headerFooterType].LinkToPrevious)
					{
						num = 1;
						continue;
					}
					goto IL_0149;
				case 17:
					goto IL_012C;
				case 18:
				{
					int num2;
					if (num2 < 0)
					{
						num = 9;
						continue;
					}
					Section section = this.ᜄ.Sections[num2];
					headerFooter = section.HeadersFooters[headerFooterType];
					num = 17;
					continue;
				}
				case 19:
					num = 20;
					continue;
				case 20:
					if (headerFooter.LinkToPrevious)
					{
						num = 4;
						continue;
					}
					goto IL_0228;
				case 21:
					num = 7;
					continue;
				case 22:
					headerFooterType2 = HeaderFooterType.HeaderFirstPage;
					goto IL_0173;
				}
				if (!A_0.PageSetup.DifferentFirstPageHeaderFooter)
				{
					num = 21;
					continue;
				}
				num = 22;
				continue;
				IL_00E3:
				num = 18;
				continue;
				IL_012C:
				if (headerFooterType == headerFooter.Type)
				{
					num = 19;
					continue;
				}
				goto IL_0228;
				IL_0149:
				num = 13;
				continue;
				IL_0173:
				headerFooterType = headerFooterType2;
				num = 16;
				continue;
				IL_0228:
				num = 6;
			}
			IL_0171:
			return A_0.HeadersFooters.FirstPageHeader;
			IL_0292:
			if (true)
			{
			}
			return A_0.HeadersFooters.Header;
		}
		}
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x002B432C File Offset: 0x002B332C
	private int ᜀ(ListFormat A_0)
	{
		switch (0)
		{
		default:
		{
			HybridDictionary hybridDictionary;
			for (;;)
			{
				hybridDictionary = this.ᜂ()[A_0.CustomStyleName] as HybridDictionary;
				int num = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0081;
					case 1:
						goto IL_00E2;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (hybridDictionary == null)
							{
								num = 0;
								continue;
							}
							num = 3;
							continue;
						}
						break;
					case 3:
						if (hybridDictionary[A_0.ListLevelNumber] != null)
						{
							num = 1;
							continue;
						}
						goto IL_013A;
					}
					break;
				}
			}
			IL_0081:
			HybridDictionary hybridDictionary2 = new HybridDictionary();
			this.ᜂ().Add(A_0.CustomStyleName, hybridDictionary2);
			ListLevel listLevel = A_0.CurrentListStyle.Levels[A_0.ListLevelNumber];
			hybridDictionary2.Add(A_0.ListLevelNumber, listLevel.StartAt + 1);
			return listLevel.StartAt - 1;
			IL_00E2:
			int num2 = (int)hybridDictionary[A_0.ListLevelNumber];
			hybridDictionary[A_0.ListLevelNumber] = num2 + 1;
			return num2 - 1;
			IL_013A:
			ListLevel listLevel2 = A_0.CurrentListStyle.Levels[A_0.ListLevelNumber];
			hybridDictionary.Add(A_0.ListLevelNumber, listLevel2.StartAt + 1);
			return listLevel2.StartAt - 1;
		}
		}
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x002B44B4 File Offset: 0x002B34B4
	private void ᜀ(ListFormat A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				int num2;
				int[] array;
				HybridDictionary hybridDictionary;
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F5;
					default:
					{
						if (false)
						{
						}
						int count;
						if (num2 >= count)
						{
							num = 5;
							continue;
						}
						num = 2;
						continue;
					}
					}
					break;
				case 2:
					if (!A_1)
					{
						num = 15;
						continue;
					}
					goto IL_01E2;
				case 3:
					if (!A_0.CurrentListStyle.Levels[array[num2]].NoRestartByHigher)
					{
						num = 18;
						continue;
					}
					goto IL_00CA;
				case 4:
					goto IL_0143;
				case 5:
					goto IL_017F;
				case 6:
					goto IL_018C;
				case 7:
					goto IL_0143;
				case 9:
				{
					IEnumerator enumerator;
					if (!enumerator.MoveNext())
					{
						num = 16;
						continue;
					}
					int num3;
					array[num3] = (int)enumerator.Current;
					num3++;
					num = 6;
					continue;
				}
				case 10:
				{
					if (hybridDictionary == null)
					{
						num = 17;
						continue;
					}
					ICollection keys = hybridDictionary.Keys;
					IEnumerator enumerator = keys.GetEnumerator();
					int count = keys.Count;
					array = new int[count];
					int num3 = 0;
					num = 11;
					continue;
				}
				case 11:
					goto IL_018C;
				case 12:
					goto IL_00CA;
				case 13:
					if (array[num2] != 0)
					{
						num = 14;
						continue;
					}
					goto IL_00CA;
				case 14:
					num = 3;
					continue;
				case 15:
					num = 13;
					continue;
				case 16:
					num2 = 0;
					num = 4;
					continue;
				case 17:
					return;
				case 18:
					goto IL_01E2;
				}
				if (this.ᜆ == null)
				{
					num = 0;
					continue;
				}
				hybridDictionary = this.ᜂ()[A_0.CustomStyleName] as HybridDictionary;
				goto IL_00F5;
				IL_00CA:
				num2++;
				num = 7;
				continue;
				IL_00F5:
				num = 10;
				continue;
				IL_0143:
				num = 1;
				continue;
				IL_018C:
				num = 9;
				continue;
				IL_01E2:
				hybridDictionary[array[num2]] = A_0.CurrentListStyle.Levels[array[num2]].StartAt;
				num = 12;
			}
			return;
			IL_017F:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x04002669 RID: 9833
	private TextWriter ᜀ;

	// Token: 0x0400266A RID: 9834
	private string ᜁ = "";

	// Token: 0x0400266B RID: 9835
	private int ᜂ;

	// Token: 0x0400266C RID: 9836
	private bool ᜃ;

	// Token: 0x0400266D RID: 9837
	private Document ᜄ;

	// Token: 0x0400266E RID: 9838
	private Paragraph ᜅ;

	// Token: 0x0400266F RID: 9839
	private HybridDictionary ᜆ;
}

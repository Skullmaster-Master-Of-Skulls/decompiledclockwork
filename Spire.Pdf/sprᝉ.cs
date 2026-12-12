using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000519 RID: 1305
internal class sprᝉ
{
	// Token: 0x0600237E RID: 9086 RVA: 0x001B951C File Offset: 0x001B851C
	public static bool ᜁ(string A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_020F:
			num = 3;
			break;
		default:
			if (false)
			{
			}
			goto IL_0084;
		}
		int num2;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
			{
				char c;
				if (c >= '\u0600')
				{
					goto IL_020F;
				}
				goto IL_00E0;
			}
			case 1:
			{
				char c;
				if (c > 'ۿ')
				{
					num = 5;
					continue;
				}
				return true;
			}
			case 2:
			{
				char c;
				if (c > 'ݿ')
				{
					num = 20;
					continue;
				}
				return true;
			}
			case 3:
				num = 1;
				continue;
			case 4:
				goto IL_0165;
			case 5:
				goto IL_00E0;
			case 6:
			{
				if (num2 >= A_0.Length)
				{
					num = 22;
					continue;
				}
				char c = A_0[num2];
				num = 0;
				continue;
			}
			case 7:
				num = 2;
				continue;
			case 8:
				goto IL_0165;
			case 9:
				goto IL_00B8;
			case 10:
			{
				char c;
				if (c >= 'ݐ')
				{
					num = 7;
					continue;
				}
				goto IL_021F;
			}
			case 11:
			{
				char c;
				if (c > '\ufeff')
				{
					num = 12;
					continue;
				}
				return true;
			}
			case 12:
				goto IL_0142;
			case 13:
			{
				char c;
				if (c >= 'ﭐ')
				{
					num = 23;
					continue;
				}
				goto IL_010E;
			}
			case 14:
			{
				char c;
				if (c >= '\u0590')
				{
					num = 18;
					continue;
				}
				goto IL_00BD;
			}
			case 15:
			{
				char c;
				if (c <= '﷿')
				{
					num = 9;
					continue;
				}
				goto IL_010E;
			}
			case 16:
			{
				char c;
				if (c > '\u05ff')
				{
					num = 17;
					continue;
				}
				return true;
			}
			case 17:
				goto IL_00BD;
			case 18:
				num = 16;
				continue;
			case 19:
				num = 11;
				continue;
			case 20:
				goto IL_021F;
			case 21:
			{
				char c;
				if (c >= 'ﹰ')
				{
					num = 19;
					continue;
				}
				goto IL_0142;
			}
			case 22:
				return false;
			case 23:
				num = 15;
				continue;
			}
			goto IL_0084;
			IL_00BD:
			num = 21;
			continue;
			IL_00E0:
			if (true)
			{
			}
			num = 10;
			continue;
			IL_010E:
			num2++;
			num = 4;
			continue;
			IL_0142:
			num = 13;
			continue;
			IL_0165:
			num = 6;
			continue;
			IL_021F:
			num = 14;
		}
		IL_00B8:
		return true;
		IL_0084:
		num2 = 0;
		num = 8;
		goto IL_001E;
	}

	// Token: 0x0600237F RID: 9087 RVA: 0x001B9770 File Offset: 0x001B8770
	private static string ᜀ(Stack A_0)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.Count <= 0)
					{
						num = 3;
						continue;
					}
					stringBuilder.Append(A_0.Pop());
					num = 2;
					continue;
				case 1:
					if (true)
					{
					}
					goto IL_003A;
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
						goto IL_003A;
					}
					break;
				case 3:
					goto IL_0053;
				}
				break;
				IL_003A:
				num = 0;
			}
		}
		IL_0053:
		return stringBuilder.ToString();
	}

	// Token: 0x06002380 RID: 9088 RVA: 0x001B980C File Offset: 0x001B880C
	internal static ArrayList ᜀ(string A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D4:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
				for (;;)
				{
					string[] array;
					int num3;
					StringBuilder stringBuilder;
					bool flag;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0144;
					case 1:
					{
						Stack stack = new Stack();
						array = A_0.Split(new char[] { ' ' });
						num3 = 0;
						num2 = 0;
						continue;
					}
					case 2:
						if (sprᝉ.ᜁ(A_0))
						{
							goto IL_00D4;
						}
						arrayList.Add(new sprᝉ.ᜀ(A_0, false));
						num2 = 17;
						continue;
					case 3:
						if (num3 != array.Length - 1)
						{
							num2 = 9;
							continue;
						}
						goto IL_010A;
					case 4:
						goto IL_03B9;
					case 5:
						goto IL_0342;
					case 6:
						goto IL_0144;
					case 7:
						goto IL_01FF;
					case 8:
						goto IL_00E5;
					case 9:
						stringBuilder.Append(PdfNamedAction.b("幽", num));
						num2 = 29;
						continue;
					case 10:
					{
						Stack stack;
						arrayList.Add(new sprᝉ.ᜀ(sprᝉ.ᜀ(stack), true));
						num2 = 13;
						continue;
					}
					case 11:
					{
						Stack stack;
						if (stack.Count > 0)
						{
							num2 = 10;
							continue;
						}
						return arrayList;
					}
					case 12:
						if (!flag)
						{
							num2 = 27;
							continue;
						}
						goto IL_0342;
					case 13:
						return arrayList;
					case 14:
						if (num3 != array.Length - 1)
						{
							num2 = 16;
							continue;
						}
						goto IL_01FF;
					case 15:
						flag = true;
						num2 = 14;
						continue;
					case 16:
						stringBuilder.Append(PdfNamedAction.b("幽", num));
						num2 = 7;
						continue;
					case 17:
						return arrayList;
					case 18:
					{
						Stack stack;
						arrayList.Add(new sprᝉ.ᜀ(sprᝉ.ᜀ(stack), true));
						num2 = 8;
						continue;
					}
					case 19:
						if (num3 >= array.Length)
						{
							num2 = 25;
							continue;
						}
						stringBuilder = new StringBuilder();
						num2 = 23;
						continue;
					case 20:
						if (num4 < 0)
						{
							num2 = 28;
							continue;
						}
						stringBuilder.Append(array[num3][num4]);
						num4--;
						num2 = 26;
						continue;
					case 21:
						goto IL_038A;
					case 22:
						goto IL_03B9;
					case 23:
						if (sprᝉ.ᜁ(array[num3]))
						{
							num2 = 15;
							continue;
						}
						stringBuilder.Append(array[num3]);
						num2 = 3;
						continue;
					case 24:
					{
						Stack stack;
						if (stack.Count > 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_00E5;
					}
					case 25:
						num2 = 11;
						continue;
					case 26:
						goto IL_038A;
					case 27:
						num2 = 24;
						continue;
					case 28:
					{
						Stack stack;
						stack.Push(stringBuilder.ToString());
						num2 = 22;
						continue;
					}
					case 29:
						goto IL_010A;
					}
					break;
					IL_00E5:
					arrayList.Add(new sprᝉ.ᜀ(stringBuilder.ToString(), false));
					num2 = 5;
					continue;
					IL_010A:
					flag = false;
					num2 = 4;
					continue;
					IL_0144:
					num2 = 19;
					continue;
					IL_01FF:
					num4 = array[num3].Length - 1;
					num2 = 21;
					continue;
					IL_0342:
					num3++;
					if (true)
					{
					}
					num2 = 6;
					continue;
					IL_038A:
					num2 = 20;
					continue;
					IL_03B9:
					num2 = 12;
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x0200051A RID: 1306
	internal class ᜀ
	{
		// Token: 0x06002382 RID: 9090 RVA: 0x001B9C08 File Offset: 0x001B8C08
		public string ᜁ()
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

		// Token: 0x06002383 RID: 9091 RVA: 0x001B9C4C File Offset: 0x001B8C4C
		public void ᜀ(string A_0)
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
			this.ᜀ = A_0;
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x001B9C90 File Offset: 0x001B8C90
		public bool ᜀ()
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

		// Token: 0x06002385 RID: 9093 RVA: 0x001B9CD4 File Offset: 0x001B8CD4
		public void ᜀ(bool A_0)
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
			this.ᜁ = A_0;
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x001B9D18 File Offset: 0x001B8D18
		internal ᜀ(string A_0, bool A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x04001DE6 RID: 7654
		private string ᜀ;

		// Token: 0x04001DE7 RID: 7655
		private bool ᜁ;
	}
}

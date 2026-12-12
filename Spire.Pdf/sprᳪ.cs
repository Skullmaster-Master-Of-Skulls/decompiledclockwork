using System;
using System.Collections;
using System.Drawing;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Native;

// Token: 0x020006B3 RID: 1715
internal class sprᳪ
{
	// Token: 0x06003245 RID: 12869 RVA: 0x00297908 File Offset: 0x00296908
	private sprᳪ()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003246 RID: 12870 RVA: 0x00297920 File Offset: 0x00296920
	public static string[] ᜅ(string A_0, PdfTrueTypeFont A_1, bool A_2, bool A_3)
	{
		int num = 16;
		int num2 = 4;
		string[] array;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return array;
			case 1:
			{
				if (true)
				{
				}
				bool flag = A_1.Font != null;
				num2 = 10;
				continue;
			}
			case 2:
				if (A_1.Unicode)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005F;
				default:
					if (false)
					{
					}
					array = new string[] { A_0 };
					num2 = 5;
					continue;
				}
				break;
			case 3:
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				array = null;
				num2 = 2;
				continue;
			case 5:
				return array;
			case 6:
				array = sprᳪ.ᜃ(A_0, A_1, A_2, A_3);
				goto IL_005F;
			case 7:
				goto IL_0067;
			case 8:
				goto IL_0050;
			case 9:
				goto IL_00B2;
			case 10:
			{
				bool flag;
				if (flag)
				{
					num2 = 6;
					continue;
				}
				array = sprᳪ.ᜂ(A_0, A_1, A_2, A_3);
				num2 = 0;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 3;
			continue;
			IL_005F:
			num2 = 7;
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("\ue28d憐ﲑ\uf193", num));
		IL_0067:
		return array;
		IL_00B2:
		throw new ArgumentNullException(PdfNamedAction.b("\ue88dﾏﲑ\ue093", num));
	}

	// Token: 0x06003247 RID: 12871 RVA: 0x00297A88 File Offset: 0x00296A88
	internal static string[] ᜄ(string A_0, PdfTrueTypeFont A_1, bool A_2, bool A_3)
	{
		int num = 0;
		int num2 = 10;
		for (;;)
		{
			bool flag;
			bool flag2;
			string[] array;
			switch (num2)
			{
			case 0:
				if (flag)
				{
					num2 = 13;
					continue;
				}
				goto IL_0105;
			case 1:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 15;
					continue;
				}
				num2 = 9;
				continue;
			case 2:
				num2 = 11;
				continue;
			case 3:
				flag2 = false;
				goto IL_014C;
			case 4:
				goto IL_0105;
			case 5:
				IL_0078:
				goto IL_00EA;
			case 6:
				if (array == null)
				{
					num2 = 4;
					continue;
				}
				return array;
			case 7:
				goto IL_0064;
			case 8:
				array = sprᳪ.ᜁ(A_0, A_1, A_2, A_3);
				num2 = 5;
				continue;
			case 9:
				if (A_1.Unicode)
				{
					num2 = 2;
					continue;
				}
				num2 = 3;
				continue;
			case 11:
				flag2 = A_1.Font != null;
				goto IL_014C;
			case 12:
				if (flag)
				{
					num2 = 8;
					continue;
				}
				goto IL_00EA;
			case 13:
				num2 = 6;
				continue;
			case 14:
				return array;
			case 15:
				goto IL_00A9;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 1;
			continue;
			IL_00EA:
			num2 = 0;
			continue;
			IL_014C:
			flag = flag2;
			array = null;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0078;
			default:
				if (false)
				{
				}
				num2 = 12;
				continue;
			}
			IL_0105:
			array = sprᳪ.ᜀ(A_0, A_1, A_2, A_3);
			num2 = 14;
		}
		IL_0064:
		throw new ArgumentNullException(PdfNamedAction.b("ች\ue97f\uec81\ue183", num));
		IL_00A9:
		throw new ArgumentNullException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083", num));
	}

	// Token: 0x06003248 RID: 12872 RVA: 0x00297C48 File Offset: 0x00296C48
	private static bool ᜂ(string A_0)
	{
		int num = 4;
		char c2;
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
				char c;
				switch (num)
				{
				case 0:
					c = '\0';
					goto IL_006B;
				case 1:
					c = A_0[0];
					goto IL_006B;
				case 2:
					if (c2 >= '\0')
					{
						num = 5;
						continue;
					}
					return false;
				case 3:
					goto IL_0055;
				case 5:
					goto IL_0080;
				}
				if (A_0.Length <= 0)
				{
					num = 3;
					continue;
				}
				num = 1;
				continue;
				IL_006B:
				c2 = c;
				num = 2;
				continue;
			}
			}
			IL_0055:
			num = 0;
		}
		IL_0080:
		if (true)
		{
		}
		return c2 < 'ÿ';
	}

	// Token: 0x06003249 RID: 12873 RVA: 0x00297D00 File Offset: 0x00296D00
	private static void ᜀ(string[] A_0, int A_1, int A_2, string[] A_3, int A_4)
	{
		for (;;)
		{
			IL_003E:
			int num = 0;
			int num2 = A_4 - A_2 + 1;
			for (;;)
			{
				IL_0047:
				int num3 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0047;
					default:
						if (false)
						{
						}
						switch (num3)
						{
						case 0:
							goto IL_0051;
						case 1:
							goto IL_0051;
						case 2:
							return;
						case 3:
							if (num >= A_2)
							{
								num3 = 2;
								continue;
							}
							A_3[num2] = A_0[num + A_1];
							num++;
							num2++;
							if (true)
							{
							}
							num3 = 0;
							continue;
						}
						goto IL_003E;
						IL_0051:
						num3 = 3;
						break;
					}
				}
			}
		}
	}

	// Token: 0x0600324A RID: 12874 RVA: 0x00297D9C File Offset: 0x00296D9C
	private static string[] ᜃ(string A_0, PdfTrueTypeFont A_1, bool A_2, bool A_3)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			string[] array3;
			for (;;)
			{
				string[] array;
				string[] array2;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_00C5;
				case 1:
				{
					if (!A_3)
					{
						num2 = 4;
						continue;
					}
					array = sprᳪ.ᜄ(A_0, A_1, A_2, A_3);
					array2 = new string[array.Length];
					num3 = 0;
					int num4 = array.Length;
					num2 = 10;
					continue;
				}
				case 2:
					return array3;
				case 3:
					array3 = array2;
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 4:
					array3 = new string[] { sprᳪ.ᜀ(A_0, A_1, A_2) };
					num2 = 5;
					continue;
				case 5:
					goto IL_009D;
				case 6:
				{
					int num4;
					if (num3 >= num4)
					{
						num2 = 3;
						continue;
					}
					goto IL_0067;
				}
				case 7:
					goto IL_00C0;
				case 9:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					array3 = null;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0067;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 10:
					goto IL_00C5;
				case 11:
					goto IL_0065;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 9;
				continue;
				IL_0067:
				array2[num3] = sprᳪ.ᜀ(A_1, array[num3]);
				num3++;
				num2 = 0;
				continue;
				IL_00C5:
				num2 = 6;
			}
			IL_0065:
			throw new ArgumentNullException(PdfNamedAction.b("\ue18c\ue68eﾐ\uf692", num));
			IL_009D:
			return array3;
			IL_00C0:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb8c\ue08eﾐ\ue792", num));
		}
		}
	}

	// Token: 0x0600324B RID: 12875 RVA: 0x00297F40 File Offset: 0x00296F40
	private static string ᜀ(string A_0, PdfTrueTypeFont A_1, bool A_2)
	{
		int num = 17;
		int num2 = 7;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
			{
				ushort[] array;
				if (array.Length > 0)
				{
					num2 = 11;
					continue;
				}
				goto IL_00B0;
			}
			case 1:
			{
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				ushort[] array = null;
				bool flag = sprᳪ.ᜀ(A_0, A_1, A_2, out array);
				text = null;
				num2 = 2;
				continue;
			}
			case 2:
			{
				bool flag;
				if (flag)
				{
					num2 = 4;
					continue;
				}
				goto IL_00B0;
			}
			case 3:
			{
				ushort[] array;
				if (array != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00B0;
			}
			case 4:
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 5:
				num2 = 0;
				continue;
			case 6:
				return text;
			case 8:
				goto IL_005E;
			case 9:
				goto IL_00AB;
			case 10:
				return text;
			case 11:
			{
				ushort[] array;
				text = sprᳪ.ᜀ(A_1, array);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005E;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			}
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 1;
			continue;
			IL_00B0:
			text = sprᳪ.ᜀ(A_0, A_2);
			text = sprᳪ.ᜀ(A_1, text);
			num2 = 6;
		}
		IL_005E:
		throw new ArgumentNullException(PdfNamedAction.b("\ue38e\uf890ﶒ\uf094", num));
		IL_00AB:
		throw new ArgumentNullException(PdfNamedAction.b("\ue98eﺐﶒ\ue194", num));
	}

	// Token: 0x0600324C RID: 12876 RVA: 0x002980A8 File Offset: 0x002970A8
	private static string[] ᜂ(string A_0, PdfTrueTypeFont A_1, bool A_2, bool A_3)
	{
		int num = 0;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (true)
						{
						}
						string[] array2;
						string[] array = array2;
						num2 = 10;
						continue;
					}
					case 1:
						goto IL_00EC;
					case 2:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 0;
							continue;
						}
						string[] array2;
						array2[num3] = sprᳪ.ᜀ(A_1, array2[num3]);
						num3++;
						num2 = 9;
						continue;
					}
					case 3:
					{
						if (A_3)
						{
							num2 = 7;
							continue;
						}
						string text;
						string[] array = new string[] { sprᳪ.ᜀ(A_1, text) };
						num2 = 8;
						continue;
					}
					case 4:
					{
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						string text = sprᳪ.ᜀ(A_0, A_2);
						string[] array = null;
						num2 = 3;
						continue;
					}
					case 6:
						goto IL_0065;
					case 7:
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						}
						if (false)
						{
						}
						string text;
						string[] array2 = text.Split(null);
						int num4 = array2.Length;
						int num3 = 0;
						num2 = 11;
						continue;
					}
					case 8:
					{
						string[] array;
						return array;
					}
					case 9:
						goto IL_006A;
					case 10:
					{
						string[] array;
						return array;
					}
					case 11:
						goto IL_006A;
					}
					if (A_0 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 4;
					continue;
					IL_006A:
					num2 = 2;
				}
				break;
			}
			}
		}
		IL_0065:
		throw new ArgumentNullException(PdfNamedAction.b("ች\ue97f\uec81\ue183", num));
		IL_00EC:
		throw new ArgumentNullException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083", num));
	}

	// Token: 0x0600324D RID: 12877 RVA: 0x00298250 File Offset: 0x00297250
	private static string ᜀ(string A_0, bool A_1)
	{
		int num = 6;
		int num2 = 3;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1)
				{
					num2 = 5;
					continue;
				}
				text = sprᳪ.ᜀ(A_0);
				num2 = 1;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				default:
					goto IL_00B4;
				}
				break;
			case 2:
				goto IL_003C;
			case 4:
				goto IL_004D;
			case 5:
				if (true)
				{
				}
				text = sprᳪ.ᜁ(A_0);
				num2 = 4;
				continue;
			}
			goto IL_0031;
			IL_0034:
			num2 = 2;
			continue;
			IL_0031:
			if (A_0 == null)
			{
				goto IL_0034;
			}
			text = null;
			num2 = 0;
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\ue883\uef85\ue687\uef89", num));
		IL_004D:
		return text;
		IL_00B4:
		if (false)
		{
		}
		return text;
	}

	// Token: 0x0600324E RID: 12878 RVA: 0x0029831C File Offset: 0x0029731C
	private static string[] ᜀ(string[] A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				string text;
				string[] array;
				int num3;
				int num4;
				int num5;
				int num6;
				int num7;
				int num8;
				switch (num2)
				{
				case 0:
					if (sprᳪ.ᜂ(text))
					{
						num2 = 7;
						continue;
					}
					array[num3] = text;
					num4++;
					num3--;
					num2 = 3;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FE;
					default:
						if (false)
						{
						}
						goto IL_008D;
					}
					break;
				case 2:
					goto IL_0192;
				case 3:
					goto IL_0192;
				case 4:
					return array;
				case 5:
					if (num4 < num5)
					{
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					goto IL_008D;
				case 6:
					text = A_0[num4];
					num2 = 1;
					continue;
				case 7:
					num6 = 0;
					num7 = 1;
					num2 = 18;
					continue;
				case 8:
					if (num4 < num5)
					{
						num2 = 14;
						continue;
					}
					goto IL_011E;
				case 9:
					goto IL_0088;
				case 10:
					goto IL_00FE;
				case 11:
					goto IL_011E;
				case 13:
					if (!sprᳪ.ᜂ(text))
					{
						num2 = 11;
						continue;
					}
					goto IL_0192;
				case 14:
					num2 = 13;
					continue;
				case 15:
					if (num4 >= num5)
					{
						num2 = 4;
						continue;
					}
					num8 = num7;
					num2 = 10;
					continue;
				case 16:
					goto IL_01E2;
				case 17:
					goto IL_0192;
				case 18:
					goto IL_0192;
				case 19:
					num2 = 16;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num5 = A_0.Length;
				array = new string[num5];
				text = null;
				num7 = 0;
				num6 = 0;
				num4 = 0;
				num3 = num5 - 1;
				num2 = 2;
				continue;
				IL_008D:
				num2 = 8;
				continue;
				IL_00FE:
				switch (num8)
				{
				case 0:
					text = A_0[num4];
					num2 = 0;
					continue;
				case 1:
					num6++;
					num4++;
					num2 = 5;
					continue;
				default:
					num2 = 19;
					continue;
				}
				IL_011E:
				sprᳪ.ᜀ(A_0, num4 - num6, num6, array, num3);
				num3 -= num6;
				num7 = 0;
				num2 = 17;
				continue;
				IL_0192:
				num2 = 15;
			}
			IL_0088:
			throw new ArgumentNullException(PdfNamedAction.b("ࡾ\uee80\uf182\ue184\uf486", num));
			IL_01E2:
			throw new PdfException(PdfNamedAction.b("㙾\uef80\uf782\ue084\uf586\ue788\uea8a\ue18c꾎\uf490\ue192\ue794\uf896\ueb98떚", num));
		}
		}
	}

	// Token: 0x0600324F RID: 12879 RVA: 0x002985A8 File Offset: 0x002975A8
	internal static bool ᜀ(string A_0, PdfTrueTypeFont A_1, bool A_2, out ushort[] A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			bool flag;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00FE;
				case 1:
				{
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					if (true)
					{
					}
					A_3 = null;
					spr\u1FAD.ᜅ[] array = null;
					int num3 = 0;
					flag = sprᳪ.ᜀ(A_0, A_2, out array, out num3);
					num2 = 4;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0100;
					default:
						goto IL_00BD;
					}
					break;
				case 3:
				{
					int[] array2 = null;
					int[] array3 = null;
					spr\u1FAD.ᜅ[] array;
					int num3;
					byte[] array4 = sprᳪ.ᜀ(array, num3);
					flag = sprᳪ.ᜀ(array4, num3, out array2, out array3);
					num2 = 6;
					continue;
				}
				case 4:
					if (flag)
					{
						num2 = 3;
						continue;
					}
					return flag;
				case 6:
					if (flag)
					{
						num2 = 7;
						continue;
					}
					return flag;
				case 7:
				{
					spr\u1FAD.ᜅ[] array;
					int num3;
					int[] array2;
					flag = sprᳪ.ᜀ(A_0, array, A_1.Font, num3, array2, out A_3);
					num2 = 0;
					continue;
				}
				case 8:
					goto IL_011B;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				IL_0100:
				num2 = 1;
			}
			IL_00BD:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("ﲏﮑ望\uf395", num));
			IL_00FE:
			return flag;
			IL_011B:
			throw new ArgumentNullException(PdfNamedAction.b("\uf68f\ufd91望\ue295", num));
		}
		}
	}

	// Token: 0x06003250 RID: 12880 RVA: 0x00298714 File Offset: 0x00297714
	private static bool ᜀ(string A_0, bool A_1, out spr\u1FAD.ᜅ[] A_2, out int A_3)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			for (;;)
			{
				if (true)
				{
				}
				int num3;
				spr\u1FAD.ᜄ ᜄ;
				spr\u1FAD.ᜁ ᜁ;
				uint num2;
				uint num4;
				int num6;
				switch (num)
				{
				case 0:
					num2 = spr\u1FAD.ScriptItemize(A_0, A_0.Length, num3, ref ᜄ, ref ᜁ, A_2[0], ref A_3);
					goto IL_01F9;
				case 1:
					if (num4 != 0U)
					{
						num = 14;
						continue;
					}
					goto IL_015D;
				case 2:
					if (num4 == 0U)
					{
						num = 18;
						continue;
					}
					goto IL_01B0;
				case 3:
					ᜁ.ᜀ |= 1;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0127;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 4:
					goto IL_027F;
				case 5:
					goto IL_0133;
				case 6:
					goto IL_0140;
				case 8:
					num = 21;
					continue;
				case 9:
					if (A_1)
					{
						num = 3;
						continue;
					}
					goto IL_027F;
				case 10:
				{
					if (A_0.Length == 0)
					{
						num = 20;
						continue;
					}
					int num5 = 10;
					num4 = 0U;
					num6 = 0;
					num3 = A_0.Length + 1;
					A_3 = 0;
					num = 16;
					continue;
				}
				case 11:
					if (num4 != 0U)
					{
						num = 15;
						continue;
					}
					goto IL_0140;
				case 12:
					if (IntPtr.Size != 8)
					{
						num = 8;
						continue;
					}
					num = 0;
					continue;
				case 13:
					num = 10;
					continue;
				case 14:
					num = 17;
					continue;
				case 15:
					num = 19;
					continue;
				case 16:
					goto IL_01B0;
				case 17:
				{
					int num5;
					if (num6 >= num5)
					{
						goto IL_0127;
					}
					goto IL_015D;
				}
				case 18:
					return true;
				case 19:
					if (num4 == 2147942414U)
					{
						num = 6;
						continue;
					}
					goto IL_01F1;
				case 20:
					goto IL_027A;
				case 21:
					num2 = spr\u1FAD.ScriptItemize(A_0, A_0.Length, num3, ref ᜄ, ref ᜁ, ref A_2[0], ref A_3);
					goto IL_01F9;
				}
				if (A_0 != null)
				{
					num = 13;
					continue;
				}
				goto IL_0138;
				IL_0127:
				num = 5;
				continue;
				IL_0140:
				num = 1;
				continue;
				IL_015D:
				num6++;
				num3 *= 2;
				num = 2;
				continue;
				IL_01B0:
				ᜄ = default(spr\u1FAD.ᜄ);
				ᜁ = default(spr\u1FAD.ᜁ);
				num3 = Math.Max(16, num3);
				A_2 = new spr\u1FAD.ᜅ[num3];
				num = 9;
				continue;
				IL_01F9:
				num4 = num2;
				num = 11;
				continue;
				IL_027F:
				num = 12;
			}
			IL_0133:
			goto IL_01F1;
			IL_0138:
			A_2 = null;
			A_3 = 0;
			return false;
			IL_01F1:
			A_2 = null;
			A_3 = 0;
			return false;
			IL_027A:
			goto IL_0138;
		}
		}
	}

	// Token: 0x06003251 RID: 12881 RVA: 0x002989CC File Offset: 0x002979CC
	private static bool ᜀ(string A_0, spr\u1FAD.ᜅ[] A_1, Font A_2, int A_3, int[] A_4, out ushort[] A_5)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			ArrayList arrayList;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					try
					{
						IntPtr intPtr = A_2.ToHfont();
					}
					catch
					{
						A_2 = new Font(PdfNamedAction.b("입慎\ue389\ued8b\ue28d", num), A_2.Size, A_2.Style);
						IntPtr intPtr = A_2.ToHfont();
					}
					Bitmap bitmap;
					Monitor.Enter(bitmap = sprᳪ.ᜂ);
					num2 = 8;
					continue;
				}
				case 1:
					if (A_1 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0509;
				case 2:
					num2 = 15;
					continue;
				case 3:
					goto IL_0099;
				case 4:
					num2 = 11;
					continue;
				case 5:
					try
					{
						bool flag;
						for (;;)
						{
							int num3 = 0;
							num2 = 14;
							for (;;)
							{
								int num5;
								string text;
								int num7;
								uint num8;
								int num9;
								ushort[] array;
								int num10;
								switch (num2)
								{
								case 0:
									goto IL_0392;
								case 1:
								{
									int num4 = num5;
									A_1[num4].ᜁ.ᜀ = A_1[num4].ᜁ.ᜀ & 64512;
									num2 = 18;
									continue;
								}
								case 2:
									if (true)
									{
									}
									num2 = 15;
									continue;
								case 3:
								{
									if (num3 >= A_3)
									{
										num2 = 10;
										continue;
									}
									num5 = A_4[num3];
									int num6 = A_1[num5 + 1].ᜀ;
									text = A_0.Substring(A_1[num5].ᜀ, num6 - A_1[num5].ᜀ);
									num7 = 0;
									num8 = 0U;
									num9 = 0;
									array = null;
									num10 = 0;
									num2 = 8;
									continue;
								}
								case 4:
									if (num8 != 0U)
									{
										num2 = 11;
										continue;
									}
									goto IL_018D;
								case 5:
									goto IL_037F;
								case 6:
									sprᳪ.ᜀ(arrayList, array, num10);
									num2 = 16;
									continue;
								case 7:
									if (num8 == 0U)
									{
										num2 = 21;
										continue;
									}
									goto IL_020D;
								case 8:
									goto IL_020D;
								case 9:
									if (num8 == 2147942414U)
									{
										num2 = 22;
										continue;
									}
									goto IL_037F;
								case 10:
									num2 = 13;
									continue;
								case 11:
									num2 = 9;
									continue;
								case 12:
									goto IL_0397;
								case 13:
									goto IL_03C5;
								case 14:
									goto IL_0397;
								case 15:
								{
									int num11;
									if (num7 >= num11)
									{
										num2 = 5;
										continue;
									}
									goto IL_01B6;
								}
								case 16:
									goto IL_029D;
								case 17:
									if (num8 != 0U)
									{
										num2 = 2;
										continue;
									}
									goto IL_01B6;
								case 18:
									goto IL_01B6;
								case 19:
									if (num8 == 0U)
									{
										num2 = 6;
										continue;
									}
									goto IL_029D;
								case 20:
									if (num8 == 2147746304U)
									{
										num2 = 1;
										continue;
									}
									num2 = 4;
									continue;
								case 21:
									num2 = 19;
									continue;
								case 22:
									goto IL_018D;
								}
								break;
								IL_018D:
								num2 = 17;
								continue;
								IL_01B6:
								num7++;
								num2 = 7;
								continue;
								IL_020D:
								num9 += text.Length * 3 / 2;
								array = new ushort[num9];
								ushort[] array2 = new ushort[num9];
								spr\u1FAD.ᜂ[] array3 = new spr\u1FAD.ᜂ[num9];
								num10 = 0;
								IntPtr hdc;
								IntPtr zero;
								num8 = spr\u1FAD.ScriptShape(hdc, ref zero, text, text.Length, num9, ref A_1[num5].ᜁ, ref array[0], ref array2[0], ref array3[0], ref num10);
								num2 = 20;
								continue;
								IL_029D:
								num3++;
								num2 = 12;
								continue;
								IL_037F:
								A_5 = null;
								flag = false;
								num2 = 0;
								continue;
								IL_0397:
								num2 = 3;
							}
						}
						IL_0392:
						return flag;
						IL_03C5:
						goto IL_0476;
					}
					finally
					{
						IntPtr hdc;
						IntPtr intPtr2;
						sprᱚ.SelectObject(hdc, intPtr2);
						Graphics graphics;
						graphics.ReleaseHdc(hdc);
						graphics.Dispose();
						graphics = null;
						IntPtr intPtr;
						sprᱚ.DeleteObject(intPtr);
					}
					goto IL_03E9;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0423;
					default:
						if (false)
						{
						}
						if (A_2 != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0509;
					}
					break;
				case 7:
					if (A_0.Length != 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_0509;
				case 8:
				{
					Graphics graphics;
					try
					{
						graphics = Graphics.FromImage(sprᳪ.ᜂ);
						goto IL_0444;
					}
					finally
					{
						Bitmap bitmap;
						Monitor.Exit(bitmap);
					}
					goto IL_0099;
					IL_0444:
					IntPtr hdc = graphics.GetHdc();
					IntPtr intPtr;
					IntPtr intPtr2 = sprᱚ.SelectObject(hdc, intPtr);
					IntPtr zero = IntPtr.Zero;
					int num11 = 10;
					arrayList = new ArrayList();
					num2 = 5;
					continue;
				}
				case 9:
					goto IL_04B3;
				case 10:
					goto IL_0423;
				case 11:
				{
					if (A_4.Length != A_3)
					{
						num2 = 9;
						continue;
					}
					IntPtr intPtr = IntPtr.Zero;
					num2 = 0;
					continue;
				}
				case 12:
					num2 = 7;
					continue;
				case 13:
					if (A_4 != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0509;
				case 15:
					if (A_1.Length >= A_3 + 1)
					{
						num2 = 3;
						continue;
					}
					goto IL_0509;
				case 16:
					goto IL_03E9;
				}
				if (A_0 != null)
				{
					num2 = 12;
					continue;
				}
				goto IL_0509;
				IL_0099:
				num2 = 6;
				continue;
				IL_03E9:
				num2 = 1;
				continue;
				IL_0423:
				num2 = 13;
			}
			IL_0476:
			A_5 = (ushort[])arrayList.ToArray(typeof(ushort));
			return true;
			IL_04B3:
			IL_0509:
			A_5 = null;
			return false;
		}
		}
	}

	// Token: 0x06003252 RID: 12882 RVA: 0x00298F88 File Offset: 0x00297F88
	private static bool ᜀ(byte[] A_0, int A_1, out int[] A_2, out int[] A_3)
	{
		bool flag;
		for (;;)
		{
			A_2 = null;
			A_3 = null;
			flag = false;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					num = 6;
					continue;
				case 2:
					if (A_0 != null)
					{
						num = 1;
						continue;
					}
					return flag;
				case 3:
					flag = false;
					A_2 = null;
					A_3 = null;
					num = 0;
					continue;
				case 4:
					goto IL_00A9;
				case 5:
				{
					uint num2;
					if (num2 != 0U)
					{
						num = 3;
						continue;
					}
					return flag;
				}
				case 6:
					if (A_0.Length != A_1)
					{
						return flag;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A9;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 7:
				{
					A_2 = new int[A_1];
					A_3 = new int[A_1];
					flag = true;
					uint num2 = spr\u1FAD.ScriptLayout(A_1, ref A_0[0], ref A_2[0], ref A_3[0]);
					if (true)
					{
					}
					num = 5;
					continue;
				}
				case 8:
					if (A_1 > 0)
					{
						num = 7;
						continue;
					}
					return flag;
				}
				break;
				IL_00A9:
				num = 8;
			}
		}
		return flag;
	}

	// Token: 0x06003253 RID: 12883 RVA: 0x002990AC File Offset: 0x002980AC
	private static void ᜀ(ArrayList A_0, ushort[] A_1, int A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00AE;
			case 1:
				if (true)
				{
				}
				num = 3;
				continue;
			case 3:
				if (A_1 != null)
				{
					num = 9;
					continue;
				}
				return;
			case 4:
				goto IL_00E6;
			case 5:
			{
				int num2;
				if (num2 >= A_2)
				{
					num = 8;
					continue;
				}
				ushort num3 = A_1[num2];
				A_0.Add(num3);
				num2++;
				num = 7;
				continue;
			}
			case 6:
			{
				if (A_1.Length < A_2)
				{
					num = 4;
					continue;
				}
				int num2 = 0;
				num = 0;
				continue;
			}
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_00AE;
				}
				break;
			case 8:
				return;
			case 9:
				num = 6;
				continue;
			}
			if (A_0 != null)
			{
				num = 1;
				continue;
			}
			break;
			IL_00AE:
			num = 5;
		}
		return;
		IL_00E6:;
	}

	// Token: 0x06003254 RID: 12884 RVA: 0x002991B0 File Offset: 0x002981B0
	private static byte[] ᜀ(spr\u1FAD.ᜅ[] A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				IL_000E:
				if (true)
				{
				}
				for (;;)
				{
					array = null;
					int num = 7;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00ED;
						case 1:
						{
							int num2;
							if (num2 >= A_1)
							{
								num = 2;
								continue;
							}
							spr\u1FAD.ᜁ ᜁ = A_0[num2].ᜁ.ᜁ;
							int num3 = spr\u1FAD.ᜀ((int)ᜁ.ᜀ, 0, 5);
							array[num2] = (byte)num3;
							num2++;
							num = 3;
							continue;
						}
						case 2:
							return array;
						case 3:
							goto IL_00ED;
						case 4:
							num = 5;
							continue;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_000E;
							default:
								if (false)
								{
								}
								if (A_0.Length >= A_1)
								{
									num = 6;
									continue;
								}
								return array;
							}
							break;
						case 6:
						{
							array = new byte[A_1];
							int num2 = 0;
							num = 0;
							continue;
						}
						case 7:
							if (A_0 != null)
							{
								num = 4;
								continue;
							}
							return array;
						}
						break;
						IL_00ED:
						num = 1;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06003255 RID: 12885 RVA: 0x002992CC File Offset: 0x002982CC
	private static string ᜀ(PdfTrueTypeFont A_0, ushort[] A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			char[] array;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 != null)
					{
						A_0.ᜀ(A_1);
						array = new char[A_1.Length];
						int num3 = 0;
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 1:
					goto IL_009E;
				case 2:
				{
					int num3;
					if (num3 >= A_1.Length)
					{
						num2 = 3;
						continue;
					}
					array[num3] = (char)A_1[num3];
					num3++;
					num2 = 7;
					continue;
				}
				case 3:
					goto IL_00BC;
				case 4:
					goto IL_005F;
				case 6:
					goto IL_00FD;
				case 7:
					goto IL_009E;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 0;
				continue;
				IL_009E:
				num2 = 2;
			}
			IL_005F:
			throw new ArgumentNullException(PdfNamedAction.b("\ue88dﾏﲑ\ue093", num));
			IL_00BC:
			string text = new string(array);
			byte[] array2 = sprᡧ.ᜀ(text, false);
			return sprᡧ.ᜂ(array2);
			IL_00FD:
			throw new ArgumentNullException(PdfNamedAction.b("\ue98dﲏ\ueb91\ue493ﺕ\ueb97", num));
		}
		}
	}

	// Token: 0x06003256 RID: 12886 RVA: 0x00299418 File Offset: 0x00298418
	private static string ᜀ(PdfTrueTypeFont A_0, string A_1)
	{
		int num = 1;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0069;
					case 2:
						goto IL_0094;
					case 3:
						if (A_1 == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_00AA;
					}
					if (A_0 == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 3;
					}
				}
				IL_0069:
				throw new ArgumentNullException(PdfNamedAction.b("\u197e\uee80\ued82\uf184", num));
				IL_0094:
				break;
				IL_00AA:
				spr\u203D spr_u203D = A_0.InternalFont as spr\u203D;
				spr\u1F9D spr_u1F9D = spr_u203D.\u1715();
				A_0.ᜀ(A_1);
				string text = spr_u1F9D.ᜂ(A_1);
				byte[] array = sprᡧ.ᜀ(text, false);
				return sprᡧ.ᜂ(array);
			}
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("\u137e\ue880\ued82\ue084", num));
	}

	// Token: 0x06003257 RID: 12887 RVA: 0x00299510 File Offset: 0x00298510
	private static string[] ᜁ(string A_0, PdfTrueTypeFont A_1, bool A_2, bool A_3)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			string[] array2;
			for (;;)
			{
				int num3;
				spr\u20D2 spr_u20D;
				switch (num2)
				{
				case 0:
					num2 = 13;
					continue;
				case 1:
					goto IL_00E4;
				case 2:
					num2 = 4;
					continue;
				case 4:
				{
					ushort[] array;
					if (array.Length <= 0)
					{
						goto IL_0244;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0144;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				}
				case 5:
				{
					if (A_1 == null)
					{
						num2 = 15;
						continue;
					}
					array2 = null;
					ushort[] array = null;
					bool flag = sprᳪ.ᜀ(A_0, A_1, A_2, out array);
					num2 = 14;
					continue;
				}
				case 6:
				{
					char[] array3;
					string text = new string(array3);
					array2 = text.Split(null);
					num2 = 16;
					continue;
				}
				case 7:
					goto IL_00E4;
				case 8:
				{
					spr\u1F9D spr_u1F9D = (A_1.InternalFont as spr\u203D).\u1715();
					ushort[] array;
					char[] array3 = new char[array.Length];
					num3 = 0;
					num2 = 1;
					continue;
				}
				case 9:
					goto IL_0080;
				case 10:
					goto IL_0144;
				case 11:
					goto IL_01B5;
				case 12:
				{
					ushort[] array;
					if (num3 >= array.Length)
					{
						num2 = 6;
						continue;
					}
					int num4 = (int)array[num3];
					spr\u1F9D spr_u1F9D;
					spr_u20D = spr_u1F9D.ᜃ(num4);
					num2 = 10;
					continue;
				}
				case 13:
				{
					ushort[] array;
					if (array != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0244;
				}
				case 14:
				{
					bool flag;
					if (flag)
					{
						num2 = 0;
						continue;
					}
					goto IL_0244;
				}
				case 15:
					goto IL_0123;
				case 16:
					goto IL_017C;
				case 17:
				{
					char c = (char)spr_u20D.ᜂ;
					char[] array3;
					array3[num3] = c;
					num2 = 11;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 5;
				continue;
				IL_00E4:
				num2 = 12;
				continue;
				IL_0144:
				if (!spr_u20D.ᜀ())
				{
					num2 = 17;
					continue;
				}
				IL_01B5:
				num3++;
				num2 = 7;
			}
			IL_0080:
			throw new ArgumentNullException(PdfNamedAction.b("\uea85\ue187\ue489\ue98b", num));
			IL_0123:
			throw new ArgumentNullException(PdfNamedAction.b("\ue085\ue787\ue489\uf88b", num));
			IL_017C:
			IL_0244:
			if (true)
			{
			}
			return array2;
		}
		}
	}

	// Token: 0x06003258 RID: 12888 RVA: 0x0029976C File Offset: 0x0029876C
	private static string ᜁ(string A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 44;
			char[] array2;
			for (;;)
			{
				ushort[] array;
				int num3;
				bool flag;
				char c;
				int num5;
				int num6;
				int num7;
				int num9;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (sprᳪ.ᜂ(array[num3]))
					{
						num2 = 30;
						continue;
					}
					goto IL_03A6;
				case 1:
					goto IL_0589;
				case 2:
					if (!sprᳪ.ᜆ(array[num3]))
					{
						num2 = 10;
						continue;
					}
					goto IL_0572;
				case 3:
					if (!flag)
					{
						num2 = 31;
						continue;
					}
					goto IL_0208;
				case 4:
					goto IL_02B1;
				case 5:
					goto IL_0290;
				case 6:
				{
					ushort num4;
					if (sprᳪ.ᜁ(num4))
					{
						num2 = 21;
						continue;
					}
					goto IL_02B6;
				}
				case 7:
					num2 = 3;
					continue;
				case 8:
					sprᳪ.ᜁ(array2, c, true, ref num5, ref num6);
					flag = true;
					num2 = 19;
					continue;
				case 9:
				{
					int num8;
					if (num7 >= num8)
					{
						num2 = 4;
						continue;
					}
					c = A_0[num7];
					ushort num4 = array[num7];
					num2 = 48;
					continue;
				}
				case 10:
					num2 = 33;
					continue;
				case 11:
					if (sprᳪ.ᜀ(array))
					{
						num2 = 16;
						continue;
					}
					goto IL_05A0;
				case 12:
					goto IL_03A6;
				case 13:
					if (flag)
					{
						num2 = 15;
						continue;
					}
					goto IL_02B6;
				case 14:
					goto IL_0468;
				case 15:
					goto IL_03DA;
				case 16:
				{
					num7 = 0;
					int num8 = array.Length;
					num2 = 20;
					continue;
				}
				case 17:
					if (sprᳪ.ᜀ(c))
					{
						num2 = 42;
						continue;
					}
					num3 = num7;
					num9 = array.Length;
					num2 = 14;
					continue;
				case 18:
				{
					ushort num4;
					if (sprᳪ.ᜅ(num4))
					{
						num2 = 8;
						continue;
					}
					num2 = 39;
					continue;
				}
				case 19:
					if (true)
					{
					}
					goto IL_0589;
				case 20:
					goto IL_0290;
				case 21:
					num2 = 24;
					continue;
				case 22:
					num2 = 23;
					continue;
				case 23:
					if (flag)
					{
						num2 = 37;
						continue;
					}
					goto IL_03A6;
				case 24:
					if (sprᳪ.ᜀ(array, num7))
					{
						num2 = 28;
						continue;
					}
					goto IL_02B6;
				case 25:
					sprᳪ.ᜀ(array2, c, true, ref num5, ref num6);
					flag = false;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03B8;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 26:
					goto IL_03B8;
				case 27:
					if (!sprᳪ.ᜅ(array[num3]))
					{
						num2 = 22;
						continue;
					}
					goto IL_04F8;
				case 28:
					num2 = 13;
					continue;
				case 29:
					goto IL_03A6;
				case 30:
					goto IL_04F8;
				case 31:
					num2 = 38;
					continue;
				case 32:
					if (sprᳪ.ᜂ(array[num3]))
					{
						num2 = 34;
						continue;
					}
					goto IL_0402;
				case 33:
					if (!flag)
					{
						num2 = 47;
						continue;
					}
					goto IL_0402;
				case 34:
					goto IL_0572;
				case 35:
					goto IL_0589;
				case 36:
					goto IL_0589;
				case 37:
					num2 = 0;
					continue;
				case 38:
					if (!flag2)
					{
						num2 = 49;
						continue;
					}
					goto IL_0208;
				case 39:
				{
					ushort num4;
					if (!sprᳪ.ᜃ(num4))
					{
						num2 = 46;
						continue;
					}
					goto IL_03DA;
				}
				case 40:
					goto IL_0589;
				case 41:
					goto IL_0106;
				case 42:
					sprᳪ.ᜀ(array2, c, ref num5, ref num6);
					num2 = 35;
					continue;
				case 43:
					if (num3 >= num9)
					{
						num2 = 7;
						continue;
					}
					num2 = 2;
					continue;
				case 45:
					goto IL_0589;
				case 46:
					num2 = 6;
					continue;
				case 47:
					num2 = 32;
					continue;
				case 48:
				{
					ushort num4;
					if (sprᳪ.ᜆ(num4))
					{
						num2 = 25;
						continue;
					}
					num2 = 18;
					continue;
				}
				case 49:
					sprᳪ.ᜀ(array2, c, true, ref num5, ref num6);
					num2 = 40;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 41;
					continue;
				}
				array2 = A_0.ToCharArray();
				flag = true;
				flag2 = true;
				array = new ushort[A_0.Length];
				spr\u222E.GetStringTypeExW(2048U, StringInfoType.CT_TYPE2, A_0, A_0.Length, array);
				num5 = array.Length - 1;
				num6 = 0;
				num2 = 11;
				continue;
				IL_0208:
				sprᳪ.ᜁ(array2, c, true, ref num5, ref num6);
				num2 = 45;
				continue;
				IL_0290:
				num2 = 9;
				continue;
				IL_02B6:
				num2 = 17;
				continue;
				IL_03A6:
				num3++;
				num2 = 26;
				continue;
				IL_03DA:
				sprᳪ.ᜀ(array2, c, true, ref num5, ref num6);
				num2 = 36;
				continue;
				IL_0402:
				num2 = 27;
				continue;
				IL_0468:
				num2 = 43;
				continue;
				IL_03B8:
				goto IL_0468;
				IL_04F8:
				flag2 = true;
				num3 = num9;
				num2 = 29;
				continue;
				IL_0572:
				flag2 = false;
				num3 = num9;
				num2 = 12;
				continue;
				IL_0589:
				num7++;
				num2 = 5;
			}
			IL_0106:
			throw new ArgumentNullException(PdfNamedAction.b("\uf782\ue084ﾆﶈ", num));
			IL_02B1:
			IL_05A0:
			return new string(array2);
		}
		}
	}

	// Token: 0x06003259 RID: 12889 RVA: 0x00299D24 File Offset: 0x00298D24
	private static string ᜀ(string A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 35;
			char[] array;
			for (;;)
			{
				char c;
				int num4;
				int num5;
				bool flag;
				int num6;
				ushort[] array2;
				int num8;
				int num9;
				bool flag2;
				switch (num2)
				{
				case 0:
				{
					ushort num3;
					if (sprᳪ.ᜅ(num3))
					{
						num2 = 42;
						continue;
					}
					num2 = 31;
					continue;
				}
				case 1:
					sprᳪ.ᜁ(array, c, false, ref num4, ref num5);
					flag = true;
					num2 = 4;
					continue;
				case 2:
					goto IL_0585;
				case 3:
					goto IL_044A;
				case 4:
					goto IL_060B;
				case 5:
					goto IL_060B;
				case 6:
					num2 = 11;
					continue;
				case 7:
					goto IL_05A5;
				case 8:
					if (!flag)
					{
						num2 = 39;
						continue;
					}
					goto IL_015B;
				case 9:
				{
					int num7;
					if (num6 >= num7)
					{
						num2 = 46;
						continue;
					}
					c = A_0[num6];
					ushort num3 = array2[num6];
					num2 = 0;
					continue;
				}
				case 10:
					goto IL_060B;
				case 11:
					if (!flag)
					{
						num2 = 12;
						continue;
					}
					goto IL_012F;
				case 12:
					num2 = 16;
					continue;
				case 13:
					num2 = 18;
					continue;
				case 14:
					sprᳪ.ᜀ(array, c, false, ref num4, ref num5);
					flag = false;
					num2 = 33;
					continue;
				case 15:
					if (!sprᳪ.ᜆ(array2[num8]))
					{
						num2 = 19;
						continue;
					}
					goto IL_0387;
				case 16:
					if (sprᳪ.ᜂ(array2[num8]))
					{
						num2 = 40;
						continue;
					}
					goto IL_012F;
				case 17:
					sprᳪ.ᜀ(array, c, false, ref num4, ref num5);
					num2 = 36;
					continue;
				case 18:
					if (sprᳪ.ᜂ(array2[num8]))
					{
						num2 = 28;
						continue;
					}
					goto IL_044A;
				case 19:
					num2 = 51;
					continue;
				case 20:
					goto IL_0341;
				case 21:
					goto IL_0296;
				case 22:
					if (num8 >= num9)
					{
						num2 = 50;
						continue;
					}
					num2 = 2;
					continue;
				case 23:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					if (true)
					{
					}
					sprᳪ.ᜀ(array, c, false, ref num4, ref num5);
					num4++;
					num5--;
					flag = false;
					num2 = 5;
					continue;
				case 24:
					goto IL_019C;
				case 25:
				{
					ushort num3;
					if (!sprᳪ.ᜃ(num3))
					{
						num2 = 44;
						continue;
					}
					goto IL_0341;
				}
				case 26:
					num2 = 8;
					continue;
				case 27:
					if (sprᳪ.ᜀ(array2, num6))
					{
						num2 = 26;
						continue;
					}
					goto IL_015B;
				case 28:
					goto IL_0387;
				case 29:
					if (sprᳪ.ᜁ(array2, num6))
					{
						num2 = 20;
						continue;
					}
					goto IL_0495;
				case 30:
					sprᳪ.ᜁ(array, c, false, ref num4, ref num5);
					flag = true;
					num2 = 10;
					continue;
				case 31:
				{
					ushort num3;
					if (sprᳪ.ᜆ(num3))
					{
						num2 = 30;
						continue;
					}
					num2 = 25;
					continue;
				}
				case 32:
					num2 = 27;
					continue;
				case 33:
					goto IL_060B;
				case 34:
					goto IL_060B;
				case 36:
					goto IL_060B;
				case 37:
					num2 = 29;
					continue;
				case 38:
					goto IL_0296;
				case 39:
				{
					int num10 = num5 + num4;
					num2 = 7;
					continue;
				}
				case 40:
					goto IL_0658;
				case 41:
					goto IL_060B;
				case 42:
					sprᳪ.ᜀ(array, c, false, ref num4, ref num5);
					flag = false;
					num2 = 34;
					continue;
				case 43:
					goto IL_05A5;
				case 44:
					num2 = 53;
					continue;
				case 45:
				{
					ushort num3;
					if (sprᳪ.ᜀ(num3))
					{
						num2 = 32;
						continue;
					}
					goto IL_015B;
				}
				case 46:
					goto IL_02B7;
				case 47:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0585;
					default:
					{
						if (false)
						{
						}
						num6 = 0;
						int num7 = array2.Length;
						num2 = 21;
						continue;
					}
					}
					break;
				case 48:
					num2 = 49;
					continue;
				case 49:
					if (!flag2)
					{
						num2 = 17;
						continue;
					}
					goto IL_0205;
				case 50:
					num2 = 56;
					continue;
				case 51:
					if (flag)
					{
						num2 = 13;
						continue;
					}
					goto IL_044A;
				case 52:
				{
					int num10;
					if (!sprᳪ.ᜂ(array2[num10 - 1]))
					{
						num2 = 14;
						continue;
					}
					num5++;
					num4--;
					num10--;
					num2 = 43;
					continue;
				}
				case 53:
				{
					ushort num3;
					if (sprᳪ.ᜁ(num3))
					{
						num2 = 37;
						continue;
					}
					goto IL_0495;
				}
				case 54:
					goto IL_012A;
				case 55:
					if (sprᳪ.ᜀ(array2))
					{
						num2 = 47;
						continue;
					}
					goto IL_069B;
				case 56:
					if (!flag)
					{
						num2 = 48;
						continue;
					}
					goto IL_0205;
				case 57:
					goto IL_019C;
				case 58:
					goto IL_044A;
				}
				if (A_0 == null)
				{
					num2 = 54;
					continue;
				}
				array = A_0.ToCharArray();
				flag = true;
				flag2 = true;
				array2 = new ushort[A_0.Length];
				spr\u222E.GetStringTypeExW(2048U, StringInfoType.CT_TYPE2, A_0, A_0.Length, array2);
				num4 = 0;
				num5 = 0;
				num2 = 55;
				continue;
				IL_012F:
				num2 = 15;
				continue;
				IL_015B:
				num8 = num6;
				num9 = array2.Length;
				num2 = 24;
				continue;
				IL_019C:
				num2 = 22;
				continue;
				IL_0205:
				sprᳪ.ᜁ(array, c, false, ref num4, ref num5);
				num2 = 41;
				continue;
				IL_0296:
				num2 = 9;
				continue;
				IL_0341:
				num2 = 23;
				continue;
				IL_0387:
				flag2 = true;
				num8 = num9;
				num2 = 58;
				continue;
				IL_044A:
				num8++;
				num2 = 57;
				continue;
				IL_0495:
				num2 = 45;
				continue;
				IL_0585:
				if (!sprᳪ.ᜄ(array2[num8]))
				{
					num2 = 6;
					continue;
				}
				goto IL_0658;
				IL_05A5:
				num2 = 52;
				continue;
				IL_060B:
				num6++;
				num2 = 38;
				continue;
				IL_0658:
				flag2 = false;
				num8 = num9;
				num2 = 3;
			}
			IL_012A:
			throw new ArgumentNullException(PdfNamedAction.b("\u0b7e\ue480ﮂ\uf184", num));
			IL_02B7:
			IL_069B:
			return new string(array);
		}
		}
	}

	// Token: 0x0600325A RID: 12890 RVA: 0x0029A3D8 File Offset: 0x002993D8
	private static bool ᜁ(ushort[] A_0, int A_1)
	{
		int num = 14;
		int num2 = 3;
		bool flag;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A9;
			case 1:
				goto IL_0048;
			case 2:
				if (A_1 < A_0.Length - 1)
				{
					num2 = 8;
					continue;
				}
				return flag;
			case 4:
				if (A_1 >= 0)
				{
					num2 = 7;
					continue;
				}
				return flag;
			case 5:
				return false;
			case 6:
				if (A_1 + 1 > A_0.Length)
				{
					num2 = 5;
					continue;
				}
				flag = false;
				if (true)
				{
				}
				num2 = 2;
				continue;
			case 7:
				flag = A_0[A_1 + 1] == 3;
				num2 = 0;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AB;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_00AB:
			num2 = 6;
		}
		IL_0048:
		throw new ArgumentNullException(PdfNamedAction.b("\uef8b\ue68d\uf18f\ue091\uf593\uf595\uec97ﾙ\uee9b\udd9d쾟욡솣향", num));
		IL_00A9:
		return flag;
	}

	// Token: 0x0600325B RID: 12891 RVA: 0x0029A4E8 File Offset: 0x002994E8
	private static bool ᜀ(ushort[] A_0, int A_1)
	{
		int num = 8;
		int num2 = 8;
		bool flag;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0050;
			case 1:
				if (A_1 - 1 < 0)
				{
					num2 = 5;
					continue;
				}
				flag = false;
				num2 = 7;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B3;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 3:
				goto IL_00B1;
			case 4:
				flag = A_0[A_1 - 1] == 3;
				num2 = 3;
				continue;
			case 5:
				return false;
			case 6:
				if (A_1 >= 0)
				{
					num2 = 4;
					continue;
				}
				return flag;
			case 7:
				if (A_1 < A_0.Length - 1)
				{
					num2 = 2;
					continue;
				}
				return flag;
			case 8:
				if (true)
				{
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_00B3:
			num2 = 1;
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("\ue585\ue087\ueb89ﺋ\uef8d\uf38f\ue691\uf193\ue495\udb97\uf599\uf89bﮝ펟", num));
		IL_00B1:
		return flag;
	}

	// Token: 0x0600325C RID: 12892 RVA: 0x0029A5F8 File Offset: 0x002995F8
	private static void ᜁ(char[] A_0, char A_1, bool A_2, ref int A_3, ref int A_4)
	{
		int num = 7;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0034;
			case 2:
				goto IL_00AB;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0036;
				default:
					if (false)
					{
					}
					A_3 = (A_2 ? (A_3 - A_4) : (A_3 + A_4));
					A_4 = 0;
					A_0[A_3] = A_1;
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0034:
		IL_0036:
		throw new ArgumentNullException(PdfNamedAction.b("\ue684\ue886\ue788ﶊ\ue88cﶎ\ue590\uf692\uf194펖\uf898\uef9aﲜ", num));
		IL_00AB:
		A_3 = (A_2 ? (A_3 - 1) : (A_3 + 1));
	}

	// Token: 0x0600325D RID: 12893 RVA: 0x0029A6C4 File Offset: 0x002996C4
	private static bool ᜀ(ushort[] A_0)
	{
		int num = 3;
		int num2 = 4;
		for (;;)
		{
			int num3;
			int num4;
			bool flag;
			switch (num2)
			{
			case 0:
				goto IL_0052;
			case 1:
				if (num3 >= num4)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
			case 2:
				goto IL_0050;
			case 3:
				goto IL_0095;
			case 5:
				goto IL_0095;
			case 6:
				return flag;
			case 7:
				if (A_0[num3] != 2)
				{
					num2 = 9;
					continue;
				}
				goto IL_0052;
			case 8:
				return flag;
			case 9:
				if (true)
				{
				}
				num2 = 10;
				continue;
			case 10:
				if (A_0[num3] == 6)
				{
					num2 = 0;
					continue;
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
					num3++;
					num2 = 3;
					continue;
				}
				break;
			}
			IL_0045:
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			flag = false;
			num3 = 0;
			num4 = A_0.Length;
			num2 = 5;
			continue;
			goto IL_0045;
			IL_0052:
			flag = true;
			num2 = 8;
			continue;
			IL_0095:
			num2 = 1;
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("\ue280\ueb82\ue484\uf586\ue888\ue88a歷\uea8e\ue390킒杖\uf396ﲘ\ue89a", num));
	}

	// Token: 0x0600325E RID: 12894 RVA: 0x0029A7F0 File Offset: 0x002997F0
	private static void ᜀ(char[] A_0, char A_1, bool A_2, ref int A_3, ref int A_4)
	{
		int num = 6;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006A;
			case 1:
				if (true)
				{
				}
				goto IL_006A;
			case 2:
				if (!A_2)
				{
					int num3 = A_4;
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0116;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 3:
			{
				int num4;
				if (num4 <= 0)
				{
					num2 = 10;
					continue;
				}
				A_0[A_3 - num4] = A_0[A_3 - num4 + 1];
				num4--;
				num2 = 1;
				continue;
			}
			case 4:
				goto IL_0054;
			case 5:
				goto IL_0107;
			case 6:
			{
				int num3;
				if (num3 <= 0)
				{
					goto IL_0116;
				}
				A_0[num3 + A_3] = A_0[num3 + A_3 - 1];
				num3--;
				num2 = 9;
				continue;
			}
			case 7:
			{
				int num4 = A_4;
				num2 = 0;
				continue;
			}
			case 9:
				goto IL_0107;
			case 10:
				goto IL_008B;
			case 11:
				goto IL_0121;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 2;
			continue;
			IL_006A:
			num2 = 3;
			continue;
			IL_0107:
			num2 = 6;
			continue;
			IL_0116:
			num2 = 11;
		}
		IL_0054:
		throw new ArgumentNullException(PdfNamedAction.b("\ue783\ue985\ue687ﲉ\ue98bﲍ\ue48f\uf791\uf093튕聯\uee99ﶛ", num));
		IL_008B:
		A_0[A_3] = A_1;
		A_4++;
		return;
		IL_0121:
		A_0[A_3] = A_1;
		A_4++;
	}

	// Token: 0x0600325F RID: 12895 RVA: 0x0029A96C File Offset: 0x0029996C
	private static void ᜀ(char[] A_0, char A_1, ref int A_2, ref int A_3)
	{
		int num = 7;
		for (;;)
		{
			IL_0009:
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005E;
				case 1:
					goto IL_0086;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					}
					if (false)
					{
					}
					num2 = 0;
				}
				else
				{
					A_2 -= A_3;
					A_3 = 0;
					num2 = 1;
				}
			}
		}
		IL_005E:
		throw new ArgumentNullException(PdfNamedAction.b("\ue684\ue886\ue788ﶊ\ue88cﶎ\ue590\uf692\uf194펖\uf898\uef9aﲜ", num));
		IL_0086:
		A_0[A_2] = ((A_1 == '(') ? ')' : '(');
		A_2--;
	}

	// Token: 0x06003260 RID: 12896 RVA: 0x0029AA18 File Offset: 0x00299A18
	private static bool ᜆ(ushort A_0)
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
		return A_0 == 1;
	}

	// Token: 0x06003261 RID: 12897 RVA: 0x0029AA58 File Offset: 0x00299A58
	private static bool ᜅ(ushort A_0)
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
			if (A_0 == 2)
			{
				return true;
			}
			break;
		}
		if (true)
		{
		}
		return A_0 == 6;
	}

	// Token: 0x06003262 RID: 12898 RVA: 0x0029AAA0 File Offset: 0x00299AA0
	private static bool ᜄ(ushort A_0)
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
		return A_0 == 2;
	}

	// Token: 0x06003263 RID: 12899 RVA: 0x0029AAE0 File Offset: 0x00299AE0
	private static bool ᜃ(ushort A_0)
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
			if (A_0 == 3)
			{
				return true;
			}
			break;
		}
		return A_0 == 4;
	}

	// Token: 0x06003264 RID: 12900 RVA: 0x0029AB28 File Offset: 0x00299B28
	private static bool ᜂ(ushort A_0)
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
		return A_0 == 3;
	}

	// Token: 0x06003265 RID: 12901 RVA: 0x0029AB68 File Offset: 0x00299B68
	private static bool ᜁ(ushort A_0)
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
		return A_0 == 5;
	}

	// Token: 0x06003266 RID: 12902 RVA: 0x0029ABA8 File Offset: 0x00299BA8
	private static bool ᜀ(ushort A_0)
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
		return A_0 == 10;
	}

	// Token: 0x06003267 RID: 12903 RVA: 0x0029ABE8 File Offset: 0x00299BE8
	private static bool ᜀ(char A_0)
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
			if (A_0 == '(')
			{
				return true;
			}
			break;
		}
		return A_0 == ')';
	}

	// Token: 0x06003268 RID: 12904 RVA: 0x0029AC34 File Offset: 0x00299C34
	private static string[] ᜀ(string A_0, PdfTrueTypeFont A_1, bool A_2, bool A_3)
	{
		int num = 0;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008B;
				}
				if (false)
				{
				}
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A1;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_003C;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("ች\ue97f\uec81\ue183", num));
		IL_008B:
		throw new ArgumentNullException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083", num));
		IL_00A1:
		string text = sprᳪ.ᜀ(A_0, A_2);
		return text.Split(null);
	}

	// Token: 0x06003269 RID: 12905 RVA: 0x0029ACF4 File Offset: 0x00299CF4
	// Note: this type is marked as 'beforefieldinit'.
	static sprᳪ()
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
		sprᳪ.ᜂ = new Bitmap(1, 1);
	}

	// Token: 0x040027C4 RID: 10180
	private const char ᜀ = '(';

	// Token: 0x040027C5 RID: 10181
	private const char ᜁ = ')';

	// Token: 0x040027C6 RID: 10182
	private static Bitmap ᜂ;
}

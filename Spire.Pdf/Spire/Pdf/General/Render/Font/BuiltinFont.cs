using System;
using System.Collections;
using System.Drawing;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E3B RID: 3643
	public class BuiltinFont : Type1Font
	{
		// Token: 0x06006C51 RID: 27729 RVA: 0x00581A04 File Offset: 0x00580A04
		internal BuiltinFont(string A_0, spr\u23E2 A_1)
			: base(A_0, A_1, null)
		{
			this.ᜀ(A_0);
		}

		// Token: 0x06006C52 RID: 27730 RVA: 0x00581A24 File Offset: 0x00580A24
		internal BuiltinFont(string A_0, spr\u23E2 A_1, PDFFontDescriptor A_2)
		{
			int num = 9;
			base..ctor(A_0, A_1, A_2);
			string fontName = A_2.FontName;
			for (int i = 0; i < BuiltinFont.ᜂ.Length; i++)
			{
				if (fontName.Equals(BuiltinFont.ᜂ[i], StringComparison.InvariantCultureIgnoreCase))
				{
					this.ᜀ(fontName);
					return;
				}
			}
			for (int j = 0; j < BuiltinFont.ᜃ.Length; j += 2)
			{
				if (fontName.Equals(BuiltinFont.ᜃ[j], StringComparison.InvariantCultureIgnoreCase))
				{
					this.ᜀ(BuiltinFont.ᜃ[j + 1]);
					return;
				}
			}
			int flags = A_2.Flags;
			FontStyle fontStyle = (((flags & 262144) != 0) ? FontStyle.Bold : FontStyle.Regular);
			if (fontName.IndexOf(PdfNamedAction.b("얆\ue688\ue78a\ue98c", num)) > 0)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (A_2.ItalicAngle != 0)
			{
				goto IL_0154;
			}
			if ((flags & 32) != 0)
			{
				goto IL_0154;
			}
			IL_00E0:
			string text;
			if ((flags & 1) != 0)
			{
				if ((fontStyle & FontStyle.Bold) > FontStyle.Regular && (fontStyle & FontStyle.Italic) > FontStyle.Regular)
				{
					text = PdfNamedAction.b("쒆\ue688ﺊﾌ\ue68e\uf490\ue192뢔햖\uf698\uf79a列킞쎠쾢첤횦\udca8캪", num);
				}
				else if ((fontStyle & FontStyle.Bold) > FontStyle.Regular)
				{
					text = PdfNamedAction.b("쒆\ue688ﺊﾌ\ue68e\uf490\ue192뢔햖\uf698\uf79a列", num);
				}
				else if ((fontStyle & FontStyle.Italic) > FontStyle.Regular)
				{
					text = PdfNamedAction.b("쒆\ue688ﺊﾌ\ue68e\uf490\ue192뢔\ud896ﮘ\uf79a\uf49c\uee9e풠욢", num);
				}
				else
				{
					text = PdfNamedAction.b("쒆\ue688ﺊﾌ\ue68e\uf490\ue192", num);
				}
			}
			else if ((flags & 2) != 0)
			{
				if ((fontStyle & FontStyle.Bold) > FontStyle.Regular && (fontStyle & FontStyle.Italic) > FontStyle.Regular)
				{
					text = PdfNamedAction.b("펆\ue088\ue68a\ue88cﲎ벐톒杖ﮖﶘ튚\ue99cﺞ춠쪢욤", num);
				}
				else if ((fontStyle & FontStyle.Bold) > FontStyle.Regular)
				{
					text = PdfNamedAction.b("펆\ue088\ue68a\ue88cﲎ벐톒杖ﮖﶘ", num);
				}
				else if ((fontStyle & FontStyle.Italic) > FontStyle.Regular)
				{
					text = PdfNamedAction.b("펆\ue088\ue68a\ue88cﲎ벐\uda92\ue194\uf696\uf598\uf29aﺜ", num);
				}
				else
				{
					text = PdfNamedAction.b("펆\ue088\ue68a\ue88cﲎ벐솒杖殺\uf898\uf59a", num);
				}
			}
			else if ((fontStyle & FontStyle.Bold) > FontStyle.Regular && (fontStyle & FontStyle.Italic) > FontStyle.Regular)
			{
				text = PdfNamedAction.b("쾆\uec88\ue78aﮌ\uea8e\ue590朗\uf694\uf696뒘\ud99a\uf29c\uf39e얠\ueca2잤쮦삨\udaaa\ud8ac쪮", num);
			}
			else if ((fontStyle & FontStyle.Bold) > FontStyle.Regular)
			{
				text = PdfNamedAction.b("쾆\uec88\ue78aﮌ\uea8e\ue590朗\uf694\uf696뒘\ud99a\uf29c\uf39e얠", num);
			}
			else if ((fontStyle & FontStyle.Italic) > FontStyle.Regular)
			{
				text = PdfNamedAction.b("쾆\uec88\ue78aﮌ\uea8e\ue590朗\uf694\uf696뒘풚ﾜ\uf39e좠튢키슦", num);
			}
			else
			{
				text = PdfNamedAction.b("쾆\uec88\ue78aﮌ\uea8e\ue590朗\uf694\uf696", num);
			}
			this.ᜀ(text);
			return;
			IL_0154:
			fontStyle |= FontStyle.Italic;
			goto IL_00E0;
		}

		// Token: 0x06006C53 RID: 27731 RVA: 0x00581CE8 File Offset: 0x00580CE8
		private new void ᜀ(string A_0)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				byte[] array;
				int num6;
				int num5;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						BuiltinFont.ᜀ = new Properties();
						BuiltinFont.ᜀ.Load(typeof(BuiltinFont).Assembly.GetFile(PdfNamedAction.b("\uf27f\ue781\uf783ꦅ쪇\ueb89ﾋ\ueb8d횏\ufd91望\ue295\ueb97뒙\uec9b\uec9d쾟튡솣풥\udca7쎩즫\uddad", num)));
						num2 = 14;
						continue;
					case 2:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 4;
							continue;
						}
						Stream file;
						num3 += file.Read(array, num3, num4 - num3);
						num2 = 9;
						continue;
					}
					case 3:
						goto IL_01D9;
					case 4:
					{
						if (true)
						{
						}
						Stream file;
						file.Close();
						num2 = 8;
						continue;
					}
					case 5:
						goto IL_0111;
					case 6:
					{
						if (BuiltinFont.ᜀ.ContainsKey(A_0 + PdfNamedAction.b("깿\uee81\ue183\ue885\uef87ﺉ\ue48b벍", num)))
						{
							num2 = 11;
							continue;
						}
						int num4;
						num5 = num4 - num6;
						num2 = 7;
						continue;
					}
					case 7:
						goto IL_0296;
					case 8:
						if ((array[0] & 255) == 128)
						{
							num2 = 15;
							continue;
						}
						goto IL_0225;
					case 9:
						goto IL_0116;
					case 10:
					{
						if (!BuiltinFont.ᜀ.ContainsKey(A_0 + PdfNamedAction.b("깿\ue481\ued83\uea85\ued87", num)))
						{
							num2 = 12;
							continue;
						}
						string property = BuiltinFont.ᜀ.GetProperty(A_0 + PdfNamedAction.b("깿\ue481\ued83\uea85\ued87", num));
						int num4 = int.Parse(BuiltinFont.ᜀ.GetProperty(A_0 + PdfNamedAction.b("깿\uee81\ue183\ue885\uef87ﺉ\ue48b", num)));
						num6 = 0;
						num5 = 0;
						array = new byte[num4];
						Stream file = typeof(BuiltinFont).Assembly.GetFile(PdfNamedAction.b("\uf27f\ue781\uf783ꦅ", num) + property);
						int num3 = 0;
						num2 = 13;
						continue;
					}
					case 11:
						num5 = int.Parse(BuiltinFont.ᜀ.GetProperty(A_0 + PdfNamedAction.b("깿\uee81\ue183\ue885ﲇ\ue289뺋", num)));
						num2 = 3;
						continue;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0225;
						default:
							goto IL_019E;
						}
						break;
					case 13:
						goto IL_0116;
					case 14:
						goto IL_0143;
					case 15:
						num6 = (int)(array[2] & byte.MaxValue);
						num6 |= (int)(array[3] & byte.MaxValue) << 8;
						num6 |= (int)(array[4] & byte.MaxValue) << 16;
						num6 |= (int)(array[5] & byte.MaxValue) << 24;
						num6 += 6;
						num5 = (int)(array[num6 + 2] & byte.MaxValue);
						num5 |= (int)(array[num6 + 3] & byte.MaxValue) << 8;
						num5 |= (int)(array[num6 + 4] & byte.MaxValue) << 16;
						num5 |= (int)(array[num6 + 5] & byte.MaxValue) << 24;
						num6 += 6;
						num2 = 5;
						continue;
					}
					if (BuiltinFont.ᜀ == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0143;
					IL_0116:
					num2 = 2;
					continue;
					IL_0143:
					num2 = 10;
					continue;
					IL_0225:
					num6 = int.Parse(BuiltinFont.ᜀ.GetProperty(A_0 + PdfNamedAction.b("깿\uee81\ue183\ue885\uef87ﺉ\ue48b뾍", num)));
					num2 = 6;
				}
				IL_0111:
				goto IL_039F;
				IL_019E:
				if (false)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("핿\uec81\uef83\ue885\ue787ﶉ\ue28b꺍튏\uf391\ue793\uf395뢗\udc99\uf39b\uf09d풟颡蒣", num) + A_0);
				IL_01D9:
				IL_0296:
				IL_039F:
				base.ParseFont(array, num6, num5);
				return;
			}
			}
		}

		// Token: 0x06006C54 RID: 27732 RVA: 0x005820A0 File Offset: 0x005810A0
		// Note: this type is marked as 'beforefieldinit'.
		static BuiltinFont()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			BuiltinFont.ᜂ = new string[]
			{
				PdfNamedAction.b("첎ﺐ\ue692\ue794ﺖﲘ\ue99a", num),
				PdfNamedAction.b("첎ﺐ\ue692\ue794ﺖﲘ\ue99a난\udd9e캠쾢솤", num),
				PdfNamedAction.b("첎ﺐ\ue692\ue794ﺖﲘ\ue99a난\udd9e캠쾢솤\ue8a6쮨잪쒬\udeae쒰횲", num),
				PdfNamedAction.b("첎ﺐ\ue692\ue794ﺖﲘ\ue99a난킞쎠쾢첤횦\udca8캪", num),
				PdfNamedAction.b("잎\uf490ﾒ\ue394\uf296\ued98\uf29aﺜﺞ", num),
				PdfNamedAction.b("잎\uf490ﾒ\ue394\uf296\ued98\uf29aﺜﺞ負\ue1a2쪤쮦춨", num),
				PdfNamedAction.b("잎\uf490ﾒ\ue394\uf296\ued98\uf29aﺜﺞ負\ue1a2쪤쮦춨\ue4aa쾬쎮\ud8b0슲살튶", num),
				PdfNamedAction.b("잎\uf490ﾒ\ue394\uf296\ued98\uf29aﺜﺞ負\ueca2잤쮦삨\udaaa\ud8ac쪮", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496뒘즚\uf29c\uf29e삠춢", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496뒘\ud99a\uf29c\uf39e얠", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496뒘\ud99a\uf29c\uf39e얠\ueaa2톤욦얨슪캬", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496뒘튚\ue99cﺞ춠쪢욤", num),
				PdfNamedAction.b("\udc8e\ue890ﺒ\uf794\uf896\uf598", num),
				PdfNamedAction.b("햎\uf090\ue392\uf394펖\uf098\uf59a煮ﶞ삠힢횤", num)
			};
			BuiltinFont.ᜃ = new string[]
			{
				PdfNamedAction.b("캎\ue390朗\uf494ﮖ", num),
				PdfNamedAction.b("잎\uf490ﾒ\ue394\uf296\ued98\uf29aﺜﺞ", num),
				PdfNamedAction.b("캎\ue390朗\uf494ﮖ떘\ud99a\uf29c\uf39e얠", num),
				PdfNamedAction.b("잎\uf490ﾒ\ue394\uf296\ued98\uf29aﺜﺞ負\ue1a2쪤쮦춨", num),
				PdfNamedAction.b("캎\ue390朗\uf494ﮖ떘\ud99a\uf29c\uf39e얠\ueaa2톤욦얨슪캬", num),
				PdfNamedAction.b("잎\uf490ﾒ\ue394\uf296\ued98\uf29aﺜﺞ負\ue1a2쪤쮦춨\ue4aa쾬쎮\ud8b0슲살튶", num),
				PdfNamedAction.b("캎\ue390朗\uf494ﮖ떘튚\ue99cﺞ춠쪢욤", num),
				PdfNamedAction.b("잎\uf490ﾒ\ue394\uf296\ued98\uf29aﺜﺞ負\ueca2잤쮦삨\udaaa\ud8ac쪮", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496힘ﺚ\uea9c춞캠캢쒤즦", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496뒘즚\uf29c\uf29e삠춢", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496힘ﺚ\uea9c춞캠캢쒤즦薨\ue9aa슬쎮햰", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496뒘\ud99a\uf29c\uf39e얠", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496힘ﺚ\uea9c춞캠캢쒤즦薨\ue9aa슬쎮햰者솴횶햸튺\udebc", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496뒘\ud99a\uf29c\uf39e얠\ueaa2톤욦얨슪캬", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496힘ﺚ\uea9c춞캠캢쒤즦薨\ue2aa\ud9ac캮\uddb0\udab2횴", num),
				PdfNamedAction.b("\udb8e\uf890ﺒ\uf094\ue496뒘튚\ue99cﺞ춠쪢욤", num)
			};
		}

		// Token: 0x040056EA RID: 22250
		private int \u25D8\u00A1\u009E\u0096;

		// Token: 0x040056EB RID: 22251
		private new static Properties ᜀ;

		// Token: 0x040056EC RID: 22252
		private new static IDictionary ᜁ;

		// Token: 0x040056ED RID: 22253
		private new static readonly string[] ᜂ;

		// Token: 0x040056EE RID: 22254
		private new static readonly string[] ᜃ;
	}
}

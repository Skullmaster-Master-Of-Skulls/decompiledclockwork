using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy
{
	// Token: 0x02000E6F RID: 3695
	public class PrecinctSizeSpec : ModuleSpec
	{
		// Token: 0x06006D2F RID: 27951 RVA: 0x0058B180 File Offset: 0x0058A180
		public PrecinctSizeSpec(int nt, int nc, byte type, IntegerSpec dls)
			: base(nt, nc, type)
		{
			this.ᜁ = dls;
		}

		// Token: 0x06006D30 RID: 27952 RVA: 0x0058B1A0 File Offset: 0x0058A1A0
		public PrecinctSizeSpec(int nt, int nc, byte type, BlkImgDataSrc imgsrc, IntegerSpec dls, ParameterList pl)
		{
			int num = 7;
			base..ctor(nt, nc, type);
			this.ᜁ = dls;
			bool flag = false;
			string parameter = pl.getParameter(PdfNamedAction.b("욄\uf786麗", num));
			ArrayList[] array = new ArrayList[2];
			array[0] = ArrayList.Synchronized(new ArrayList(10));
			array[0].Add(65535);
			array[1] = ArrayList.Synchronized(new ArrayList(10));
			array[1].Add(65535);
			this.setDefault(array);
			if (parameter == null)
			{
				return;
			}
			spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(parameter);
			byte b = 0;
			bool[] array2 = null;
			bool[] array3 = null;
			bool flag2 = false;
			string text = null;
			string text2;
			for (;;)
			{
				if (!ᜁ.ᜃ())
				{
					if (!flag)
					{
						return;
					}
				}
				if (flag2)
				{
					return;
				}
				ArrayList[] array4 = new ArrayList[2];
				if (!flag)
				{
					text = ᜁ.ᜄ();
				}
				flag = false;
				char c = text[0];
				if (c != 'c')
				{
					if (c == 't')
					{
						array2 = ModuleSpec.parseIdx(text, this.nTiles);
						if (b == 1)
						{
							b = 3;
						}
						else
						{
							b = 2;
						}
					}
					else
					{
						if (!char.IsDigit(text[0]))
						{
							break;
						}
						array4[0] = ArrayList.Synchronized(new ArrayList(10));
						array4[1] = ArrayList.Synchronized(new ArrayList(10));
						do
						{
							int num2;
							int num3;
							try
							{
								num2 = int.Parse(text);
								try
								{
									text = ᜁ.ᜄ();
									goto IL_00B2;
								}
								catch (ArgumentOutOfRangeException)
								{
									text2 = PdfNamedAction.b("ꊄ쒆麗ﮊꪌ꾎ﺐ\ue392\ue194ﺖ\uf698\uf59a붜ꖞ膠삢쪤튦얨쾪趬솮\udeb0잲閴잶\ud8b8즺캼\udabe\ue1c0럂귄ꋆ\ue9c8믊뿌\uaace닐뫒믔듖귘ﳚ껜\uffde雠諢臤鏦臨", num);
									throw new ArgumentException(text2);
								}
								goto IL_0108;
								IL_00B2:
								num3 = int.Parse(text);
								if (num2 == 1 << MathUtil.log2(num2))
								{
									goto IL_0108;
								}
								IL_00CD:
								text2 = PdfNamedAction.b("햄\uf586\uec88\ue88a\ue48c\ue18e\uf290\ue792떔\uf396\uf098\uf69a\uf89c\uf19e튠쪢쪤즦\udaa8讪사\udaae슰잲閴햶\udcb8鮺춼킾뛀ꛂ럄듆\ue9c8\ua4caꯌ\uefce\ue3d0", num);
								throw new ArgumentException(text2);
								IL_0108:
								if (num3 != 1 << MathUtil.log2(num3))
								{
									goto IL_00CD;
								}
								goto IL_0194;
							}
							catch (FormatException)
							{
								text2 = PdfNamedAction.b("ꊄ쒆麗ﮊꪌ꾎ﺐ\ue392\ue194ﺖ\uf698\uf59a붜ꖞ膠힢춤슦覨쪪\udfac좮쒰\udeb2킴\ud9b6춸鮺骼", num) + text + PdfNamedAction.b("ꊄꞆ\uea88\ue48a\uf88c\ue38e\uf590뎒ﮔ\uf896\ued98뮚ﾜ爵膠펢쒤햦\udaa8캪즬膮", num);
								throw new ArgumentException(text2);
							}
							goto IL_014A;
							IL_0194:
							array4[0].Add(num2);
							array4[1].Add(num3);
							if (!ᜁ.ᜃ())
							{
								goto IL_03F8;
							}
							text = ᜁ.ᜄ();
						}
						while (char.IsDigit(text[0]));
						flag = true;
						if (b == 0)
						{
							this.setDefault(array4);
						}
						else if (b == 2)
						{
							for (int i = array2.Length - 1; i >= 0; i--)
							{
								if (array2[i])
								{
									this.setTileDef(i, array4);
								}
							}
						}
						else if (b == 1)
						{
							for (int j = array3.Length - 1; j >= 0; j--)
							{
								if (array3[j])
								{
									this.setCompDef(j, array4);
								}
							}
						}
						else
						{
							for (int i = array2.Length - 1; i >= 0; i--)
							{
								for (int j = array3.Length - 1; j >= 0; j--)
								{
									if (array2[i] && array3[j])
									{
										this.setTileCompVal(i, j, array4);
									}
								}
							}
						}
						b = 0;
						array2 = null;
						array3 = null;
						continue;
						IL_0509:
						flag2 = true;
						continue;
						IL_03F8:
						if (b == 0)
						{
							this.setDefault(array4);
						}
						else if (b == 2)
						{
							for (int i = array2.Length - 1; i >= 0; i--)
							{
								if (array2[i])
								{
									this.setTileDef(i, array4);
								}
							}
						}
						else if (b == 1)
						{
							for (int j = array3.Length - 1; j >= 0; j--)
							{
								if (array3[j])
								{
									this.setCompDef(j, array4);
								}
							}
						}
						else
						{
							for (int i = array2.Length - 1; i >= 0; i--)
							{
								for (int j = array3.Length - 1; j >= 0; j--)
								{
									if (array2[i] && array3[j])
									{
										this.setTileCompVal(i, j, array4);
									}
								}
							}
						}
						IL_014A:
						goto IL_0509;
					}
				}
				else
				{
					array3 = ModuleSpec.parseIdx(text, this.nComp);
					if (b == 2)
					{
						b = 3;
					}
					else
					{
						b = 1;
					}
				}
			}
			text2 = PdfNamedAction.b("임\ue686\ued88ꮊ\uee8c\ue08eﾐ\ue092\ue194\ue596\uec98\uf89a\ue99c\uf69e캠춢薤솦욨\ud9aa趬\udfae킰솲풴\udab6\udcb8쾺\ud8bc춾\ufbc0\ue3c2", num) + text;
			throw new ArgumentException(text2);
		}

		// Token: 0x06006D31 RID: 27953 RVA: 0x0058B6F0 File Offset: 0x0058A6F0
		public virtual int getPPX(int t, int c, int rl)
		{
			switch (0)
			{
			default:
			{
				ArrayList[] array;
				int num3;
				for (;;)
				{
					array = null;
					int num = 7;
					for (;;)
					{
						int num2;
						bool flag;
						bool flag2;
						bool flag3;
						bool flag4;
						switch (num)
						{
						case 0:
							num2 = (int)this.ᜁ.getTileDef(t);
							array = (ArrayList[])this.getTileDef(t);
							num = 19;
							continue;
						case 1:
							if (!flag)
							{
								num = 0;
								continue;
							}
							goto IL_00A2;
						case 2:
							if (!flag2)
							{
								num = 24;
								continue;
							}
							goto IL_00F2;
						case 3:
							goto IL_019E;
						case 4:
							num = 23;
							continue;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_022E;
							default:
								if (false)
								{
								}
								if (array[0].Count > num3)
								{
									num = 3;
									continue;
								}
								goto IL_02EE;
							}
							break;
						case 6:
							goto IL_0158;
						case 7:
							if (t == -1)
							{
								num = 4;
								continue;
							}
							num = 15;
							continue;
						case 8:
							if (flag2)
							{
								goto IL_022E;
							}
							goto IL_029B;
						case 9:
							goto IL_0158;
						case 10:
							if (flag)
							{
								num = 17;
								continue;
							}
							goto IL_00F2;
						case 11:
							if (flag)
							{
								num = 21;
								continue;
							}
							goto IL_029B;
						case 12:
							if (c == -1)
							{
								num = 22;
								continue;
							}
							num = 18;
							continue;
						case 13:
							num = 11;
							continue;
						case 14:
							goto IL_0158;
						case 15:
							flag3 = true;
							goto IL_024B;
						case 16:
							num = 1;
							continue;
						case 17:
							num2 = (int)this.ᜁ.getCompDef(c);
							array = (ArrayList[])this.getCompDef(c);
							num = 6;
							continue;
						case 18:
							flag4 = true;
							goto IL_021D;
						case 19:
							goto IL_0158;
						case 20:
							if (flag2)
							{
								num = 16;
								continue;
							}
							goto IL_00A2;
						case 21:
							num2 = (int)this.ᜁ.getTileCompVal(t, c);
							array = (ArrayList[])this.getTileCompVal(t, c);
							num = 14;
							continue;
						case 22:
							num = 25;
							continue;
						case 23:
							flag3 = false;
							goto IL_024B;
						case 24:
							num = 10;
							continue;
						case 25:
							flag4 = false;
							goto IL_021D;
						}
						break;
						IL_00A2:
						num = 2;
						continue;
						IL_00F2:
						num2 = (int)this.ᜁ.getDefault();
						array = (ArrayList[])this.getDefault();
						if (true)
						{
						}
						num = 9;
						continue;
						IL_0158:
						num3 = num2 - rl;
						num = 5;
						continue;
						IL_021D:
						flag = flag4;
						num = 8;
						continue;
						IL_022E:
						num = 13;
						continue;
						IL_024B:
						flag2 = flag3;
						num = 12;
						continue;
						IL_029B:
						num = 20;
					}
				}
				IL_019E:
				return (int)array[0][num3];
				IL_02EE:
				return (int)array[0][array[0].Count - 1];
			}
			}
		}

		// Token: 0x06006D32 RID: 27954 RVA: 0x0058BA04 File Offset: 0x0058AA04
		public virtual int getPPY(int t, int c, int rl)
		{
			switch (0)
			{
			default:
			{
				ArrayList[] array;
				int num2;
				for (;;)
				{
					array = null;
					int num = 7;
					for (;;)
					{
						bool flag;
						bool flag2;
						bool flag3;
						bool flag4;
						int num3;
						switch (num)
						{
						case 0:
							flag = false;
							goto IL_024B;
						case 1:
							flag2 = false;
							goto IL_021D;
						case 2:
							num = 9;
							continue;
						case 3:
							if (flag3)
							{
								goto IL_022E;
							}
							goto IL_029B;
						case 4:
							if (flag3)
							{
								num = 10;
								continue;
							}
							goto IL_00A2;
						case 5:
							if (flag4)
							{
								num = 19;
								continue;
							}
							goto IL_00F2;
						case 6:
							if (c == -1)
							{
								num = 24;
								continue;
							}
							num = 21;
							continue;
						case 7:
							if (t == -1)
							{
								num = 11;
								continue;
							}
							if (true)
							{
							}
							num = 14;
							continue;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_022E;
							default:
								if (false)
								{
								}
								if (array[1].Count > num2)
								{
									num = 25;
									continue;
								}
								goto IL_02EE;
							}
							break;
						case 9:
							if (flag4)
							{
								num = 22;
								continue;
							}
							goto IL_029B;
						case 10:
							num = 15;
							continue;
						case 11:
							num = 0;
							continue;
						case 12:
							goto IL_0158;
						case 13:
							goto IL_0158;
						case 14:
							flag = true;
							goto IL_024B;
						case 15:
							if (!flag4)
							{
								num = 20;
								continue;
							}
							goto IL_00A2;
						case 16:
							if (!flag3)
							{
								num = 23;
								continue;
							}
							goto IL_00F2;
						case 17:
							goto IL_0158;
						case 18:
							goto IL_0158;
						case 19:
							num3 = (int)this.ᜁ.getCompDef(c);
							array = (ArrayList[])this.getCompDef(c);
							num = 18;
							continue;
						case 20:
							num3 = (int)this.ᜁ.getTileDef(t);
							array = (ArrayList[])this.getTileDef(t);
							num = 17;
							continue;
						case 21:
							flag2 = true;
							goto IL_021D;
						case 22:
							num3 = (int)this.ᜁ.getTileCompVal(t, c);
							array = (ArrayList[])this.getTileCompVal(t, c);
							num = 12;
							continue;
						case 23:
							num = 5;
							continue;
						case 24:
							num = 1;
							continue;
						case 25:
							goto IL_019E;
						}
						break;
						IL_00A2:
						num = 16;
						continue;
						IL_00F2:
						num3 = (int)this.ᜁ.getDefault();
						array = (ArrayList[])this.getDefault();
						num = 13;
						continue;
						IL_0158:
						num2 = num3 - rl;
						num = 8;
						continue;
						IL_021D:
						flag4 = flag2;
						num = 3;
						continue;
						IL_022E:
						num = 2;
						continue;
						IL_024B:
						flag3 = flag;
						num = 6;
						continue;
						IL_029B:
						num = 4;
					}
				}
				IL_019E:
				return (int)array[1][num2];
				IL_02EE:
				return (int)array[1][array[1].Count - 1];
			}
			}
		}

		// Token: 0x04005A22 RID: 23074
		private byte \u2609\u00A1\u008E\u0088;

		// Token: 0x04005A23 RID: 23075
		private const string ᜀ = "Cpp";

		// Token: 0x04005A24 RID: 23076
		private byte[] \u2609\u009B\u00AF\u0088;

		// Token: 0x04005A25 RID: 23077
		private byte[] \u2593\u00A8\u0093\u0083;

		// Token: 0x04005A26 RID: 23078
		private IntegerSpec ᜁ;
	}
}

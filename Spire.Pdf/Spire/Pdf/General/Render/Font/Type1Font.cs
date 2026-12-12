using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E31 RID: 3633
	public class Type1Font : OutlineFont
	{
		// Token: 0x06006BCC RID: 27596 RVA: 0x00573390 File Offset: 0x00572390
		internal Type1Font(string A_0, spr\u23E2 A_1, PDFFontDescriptor A_2)
		{
			int num = 0;
			base..ctor(A_0, A_1, A_2);
			this.ᜇ = new float[100];
			this.ᜈ = 0;
			this.ᜉ = new float[3];
			this.ᜊ = 0;
			this.ᜌ = 0;
			if (A_2 != null && A_2.FontFile != null)
			{
				int num2 = (PDFFontViewer.ᜁ(A_2.FontFile, PdfNamedAction.b("㉽\ue57f\uec81\ue383\uf285\ue087뮉", num)) as spr\u22BC).ᜀ();
				int num3 = (PDFFontViewer.ᜁ(A_2.FontFile, PdfNamedAction.b("㉽\ue57f\uec81\ue383\uf285\ue087뢉", num)) as spr\u22BC).ᜀ();
				((A_2.FontFile as spr\u1736).ᜅ() as sprᩏ).ᜅ();
				this.ᜋ = ((A_2.FontFile as spr\u1736).ᜅ() as sprᩏ).ᜃ();
				this.ParseFont(this.ᜋ, num2, num3);
			}
		}

		// Token: 0x06006BCD RID: 27597 RVA: 0x00573488 File Offset: 0x00572488
		protected internal void ParseFont(byte[] font, int start, int len)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					IL_0078:
					this.ᜅ = new Dictionary<string, FlPoint>();
					array = null;
					int num2 = 7;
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
							Type1Font.PSParser psparser;
							int num4;
							switch (num2)
							{
							case 0:
								goto IL_0164;
							case 1:
								goto IL_024C;
							case 2:
								if (num3 < 0)
								{
									num2 = 4;
									continue;
								}
								psparser.Loc = num3 + 6;
								this.ᜃ = int.Parse(psparser.ReadThing());
								num2 = 9;
								continue;
							case 3:
								goto IL_022F;
							case 4:
								this.ᜃ = 4;
								num2 = 6;
								continue;
							case 5:
								if (true)
								{
								}
								goto IL_0164;
							case 6:
								goto IL_00FD;
							case 7:
								if (this.ᜀ(font, start))
								{
									num2 = 12;
									continue;
								}
								array = this.ᜀ(font, start, start + len, 55665, 4);
								num2 = 14;
								continue;
							case 8:
								if (base.Descriptor != null)
								{
									num2 = 10;
									continue;
								}
								goto IL_02CB;
							case 9:
								goto IL_00FD;
							case 10:
							{
								RectangleF fontBBox = base.Descriptor.FontBBox;
								this.ᜆ.Translate(0f, -base.Descriptor.FontBBox.Height);
								num2 = 3;
								continue;
							}
							case 11:
								this.ᜆ = new Matrix(0.001f, 0f, 0f, 0.001f, 0f, 0f);
								goto IL_01E1;
							case 12:
							{
								byte[] array2 = this.ᜀ(font, start, start + len);
								array = this.ᜀ(array2, 0, array2.Length, 55665, 4);
								num2 = 1;
								continue;
							}
							case 13:
							{
								if (num4 < 0)
								{
									num2 = 11;
									continue;
								}
								Type1Font.PSParser psparser2 = new Type1Font.PSParser(this, font, num4 + 11);
								float[] array3 = psparser2.ReadArray(6);
								this.ᜆ = new Matrix(array3[0], array3[1], array3[2], array3[3], array3[4], array3[5]);
								num2 = 5;
								continue;
							}
							case 14:
								goto IL_024C;
							}
							goto IL_0078;
							IL_00FD:
							this.ᜁ = 4330;
							num4 = this.ᜀ(font, PdfNamedAction.b("삅\ue787\ue489\uf88b쎍\uf18f\ue691\ue693ﾕ\ue097", num));
							num2 = 13;
							continue;
							IL_0164:
							num2 = 8;
							continue;
							IL_024C:
							this.ᜀ = this.ᜂ(font);
							num3 = this.ᜀ(array, PdfNamedAction.b("\uea85\ued87\ue489얋\ud88d", num));
							psparser = new Type1Font.PSParser(this, array, 0);
							num2 = 2;
							continue;
						}
						}
						IL_01E1:
						num2 = 0;
					}
				}
				IL_022F:
				IL_02CB:
				this.ᜂ = this.ᜁ(array);
				this.ᜄ = new Dictionary<string, OutlineData>(this.ᜀ(array));
				return;
			}
			}
		}

		// Token: 0x06006BCE RID: 27598 RVA: 0x00573780 File Offset: 0x00572780
		private string[] ᜂ(byte[] A_0)
		{
			int num = 19;
			string[] array2;
			for (;;)
			{
				byte[][] array = this.ᜀ(A_0, PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num), PdfNamedAction.b("\uf590\uf692\uf394", num));
				array2 = new string[256];
				int num2 = 0;
				int num3 = 9;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (array[num2][0] == 47)
						{
							num3 = 10;
							continue;
						}
						array2[num2] = PDFFontViewer.ᜀ(array[num2]);
						if (true)
						{
						}
						num3 = 6;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0091;
						default:
							goto IL_0154;
						}
						break;
					case 2:
						num3 = 0;
						continue;
					case 3:
						if (array[num2] != null)
						{
							num3 = 2;
							continue;
						}
						array2[num2] = null;
						num3 = 7;
						continue;
					case 4:
						goto IL_010F;
					case 5:
						goto IL_00D4;
					case 6:
						goto IL_010F;
					case 7:
						goto IL_0091;
					case 8:
						if (num2 >= array.Length)
						{
							num3 = 1;
							continue;
						}
						num3 = 3;
						continue;
					case 9:
						goto IL_00D4;
					case 10:
						array2[num2] = PDFFontViewer.ᜀ(array[num2]).Substring(1);
						num3 = 4;
						continue;
					}
					break;
					IL_00D4:
					num3 = 8;
					continue;
					IL_010F:
					num2++;
					num3 = 5;
					continue;
					IL_0091:
					goto IL_010F;
				}
			}
			IL_0154:
			if (false)
			{
			}
			return array2;
		}

		// Token: 0x06006BCF RID: 27599 RVA: 0x005738E8 File Offset: 0x005728E8
		private byte[][] ᜁ(byte[] A_0)
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜀ(A_0, PdfNamedAction.b("튀\uf682\ue784\uf586愈", num), PdfNamedAction.b("\ue880\ued82\ue184\ue286\uf188", num));
		}

		// Token: 0x06006BD0 RID: 27600 RVA: 0x00573950 File Offset: 0x00572950
		private byte[][] ᜀ(byte[] A_0, string A_1, string A_2)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				byte[][] array;
				for (;;)
				{
					int num2 = this.ᜀ(A_0, A_1);
					int num3 = 12;
					for (;;)
					{
						string text2;
						int num4;
						Type1Font.PSParser psparser;
						byte[][] array2;
						int num5;
						byte[] array3;
						switch (num3)
						{
						case 0:
							goto IL_009D;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_018D;
							default:
								goto IL_0274;
							}
							break;
						case 2:
							if (num2 >= array.Length)
							{
								num3 = 1;
								continue;
							}
							goto IL_00F3;
						case 3:
							goto IL_01E6;
						case 4:
						{
							string text;
							if (text.Equals(PdfNamedAction.b("\udb88쾊", num)))
							{
								num3 = 14;
								continue;
							}
							goto IL_01E6;
						}
						case 5:
							num3 = 4;
							continue;
						case 6:
							if (text2.Equals(A_2))
							{
								num3 = 8;
								continue;
							}
							goto IL_01FE;
						case 7:
						{
							string text3;
							num4 = int.Parse(text3);
							string text = psparser.ReadThing();
							num3 = 13;
							continue;
						}
						case 8:
							return array2;
						case 9:
						{
							try
							{
								string text4;
								num5 = int.Parse(text4);
								goto IL_00A2;
							}
							catch (Exception)
							{
								return array2;
							}
							goto IL_00F3;
							IL_00A2:
							string text3 = psparser.ReadThing();
							array3 = PDFFontViewer.ᜀ(text3);
							num3 = 20;
							continue;
						}
						case 10:
							goto IL_01FE;
						case 11:
							goto IL_023D;
						case 12:
						{
							if (num2 < 0)
							{
								num3 = 0;
								continue;
							}
							psparser = new Type1Font.PSParser(this, A_0, num2);
							string text5 = psparser.ReadThing();
							text5 = psparser.ReadThing();
							num3 = 21;
							continue;
						}
						case 13:
						{
							string text;
							if (!text.Equals(PdfNamedAction.b("ꒈ\uf78a", num)))
							{
								num3 = 5;
								continue;
							}
							goto IL_011C;
						}
						case 14:
							goto IL_011C;
						case 15:
							goto IL_01FE;
						case 16:
							array = new byte[FontSupport.standardEncoding.Length][];
							num2 = 0;
							num3 = 17;
							continue;
						case 17:
							goto IL_023D;
						case 18:
							if (text2.Equals(PdfNamedAction.b("\ued88ﺊﶌ", num)))
							{
								num3 = 19;
								continue;
							}
							num3 = 6;
							continue;
						case 19:
						{
							string text4 = psparser.ReadThing();
							num5 = 0;
							num3 = 9;
							continue;
						}
						case 20:
						{
							string text3;
							if (char.IsDigit(text3[0]))
							{
								num3 = 7;
								continue;
							}
							goto IL_01E6;
						}
						case 21:
						{
							string text5;
							if (text5.Equals(PdfNamedAction.b("\uda88ﾊ\uec8c\ue18e\uf590\uf292\ue794\uf396\udc98\uf59aﺜ\uf09e얠쪢쮤삦", num)))
							{
								goto IL_018D;
							}
							int num6 = int.Parse(text5);
							array2 = new byte[num6][];
							num3 = 10;
							continue;
						}
						}
						break;
						IL_00F3:
						array[num2] = PDFFontViewer.ᜀ(FontSupport.GetName(FontSupport.standardEncoding[num2]));
						num2++;
						num3 = 11;
						continue;
						IL_011C:
						psparser.Loc++;
						array3 = psparser.GetNEncodedBytes(num4, this.ᜁ, this.ᜃ);
						num3 = 3;
						continue;
						IL_018D:
						num3 = 16;
						continue;
						IL_01E6:
						array2[num5] = array3;
						num3 = 15;
						continue;
						IL_01FE:
						text2 = psparser.ReadThing();
						num3 = 18;
						continue;
						IL_023D:
						num3 = 2;
					}
				}
				IL_009D:
				if (true)
				{
				}
				return new byte[0][];
				IL_0274:
				if (false)
				{
				}
				return array;
			}
			}
		}

		// Token: 0x06006BD1 RID: 27601 RVA: 0x00573CC4 File Offset: 0x00572CC4
		internal byte[] ᜀ(byte[] A_0, int A_1, int A_2, int A_3, int A_4)
		{
			switch (0)
			{
			default:
			{
				int num = 7;
				byte[] array;
				for (;;)
				{
					int num2;
					int num5;
					int num4;
					int num6;
					int num7;
					switch (num)
					{
					case 0:
						goto IL_00D5;
					case 1:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C2;
						default:
							goto IL_0159;
						}
						break;
					case 2:
						goto IL_00FB;
					case 3:
						goto IL_005F;
					case 4:
						goto IL_00D5;
					case 5:
						goto IL_00C2;
					case 6:
						if (num2 - A_1 - A_4 >= 0)
						{
							num = 5;
							continue;
						}
						goto IL_005F;
					case 8:
					{
						if (num2 >= A_2)
						{
							num = 1;
							continue;
						}
						int num3 = (int)(A_0[num2] & byte.MaxValue);
						num4 = (num3 ^ (num5 >> 8)) & 255;
						num5 = ((num3 + num5) * num6 + num7) & 65535;
						num = 6;
						continue;
					}
					case 9:
						A_4 = 0;
						num = 2;
						continue;
					}
					if (A_2 - A_1 - A_4 < 0)
					{
						num = 9;
						continue;
					}
					goto IL_00FB;
					IL_005F:
					num2++;
					num = 4;
					continue;
					IL_00C2:
					array[num2 - A_1 - A_4] = (byte)num4;
					num = 3;
					continue;
					IL_00D5:
					num = 8;
					continue;
					IL_00FB:
					array = new byte[A_2 - A_1 - A_4];
					num5 = A_3;
					num6 = 52845;
					num7 = 22719;
					num2 = A_1;
					num = 0;
				}
				IL_0159:
				if (false)
				{
				}
				return array;
			}
			}
		}

		// Token: 0x06006BD2 RID: 27602 RVA: 0x00573E34 File Offset: 0x00572E34
		private byte[] ᜀ(byte[] A_0, int A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					array = new byte[(A_2 - A_1) / 2];
					int num = 0;
					int num2 = 0;
					int num3 = A_1;
					int num4 = 18;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_016A;
						case 1:
						{
							char c;
							byte b = (byte)('\n' + (c - 'A'));
							num4 = 12;
							continue;
						}
						case 2:
							num4 = 17;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_028D;
							default:
								if (false)
								{
								}
								num4 = 19;
								continue;
							}
							break;
						case 4:
							goto IL_01ED;
						case 5:
						{
							char c;
							if (c >= 'A')
							{
								num4 = 14;
								continue;
							}
							goto IL_01ED;
						}
						case 6:
						{
							char c;
							byte b = (byte)(c - '0');
							num4 = 7;
							continue;
						}
						case 7:
							goto IL_0092;
						case 8:
						{
							byte b;
							array[num] = (byte)(b << 4);
							num4 = 4;
							continue;
						}
						case 9:
							goto IL_028D;
						case 10:
						{
							if (num3 >= A_2)
							{
								num4 = 13;
								continue;
							}
							char c = (char)(A_0[num3] & byte.MaxValue);
							byte b = 0;
							num4 = 20;
							continue;
						}
						case 11:
						{
							char c;
							if (c <= 'F')
							{
								num4 = 1;
								continue;
							}
							goto IL_01ED;
						}
						case 12:
							goto IL_0092;
						case 13:
							return array;
						case 14:
							num4 = 11;
							continue;
						case 15:
						{
							char c;
							byte b = (byte)('\n' + (c - 'a'));
							num4 = 9;
							continue;
						}
						case 16:
							if (true)
							{
							}
							goto IL_01ED;
						case 17:
						{
							char c;
							if (c <= '9')
							{
								num4 = 6;
								continue;
							}
							goto IL_01B1;
						}
						case 18:
							goto IL_016A;
						case 19:
						{
							char c;
							if (c <= 'f')
							{
								num4 = 15;
								continue;
							}
							goto IL_018E;
						}
						case 20:
						{
							char c;
							if (c >= '0')
							{
								num4 = 2;
								continue;
							}
							goto IL_01B1;
						}
						case 21:
						{
							char c;
							if (c >= 'a')
							{
								num4 = 3;
								continue;
							}
							goto IL_018E;
						}
						case 22:
						{
							if (num2++ % 2 == 0)
							{
								num4 = 8;
								continue;
							}
							byte[] array2 = array;
							int num5 = num++;
							byte b;
							array2[num5] |= b;
							num4 = 16;
							continue;
						}
						}
						break;
						IL_0092:
						num4 = 22;
						continue;
						IL_016A:
						num4 = 10;
						continue;
						IL_018E:
						num4 = 5;
						continue;
						IL_01B1:
						num4 = 21;
						continue;
						IL_01ED:
						num3++;
						num4 = 0;
						continue;
						IL_028D:
						goto IL_0092;
					}
				}
				return array;
			}
			}
		}

		// Token: 0x06006BD3 RID: 27603 RVA: 0x005740D4 File Offset: 0x005730D4
		private bool ᜀ(byte[] A_0, int A_1)
		{
			for (;;)
			{
				int num = A_1;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B2;
					case 1:
					{
						char c;
						if (c >= '0')
						{
							num2 = 11;
							continue;
						}
						goto IL_015E;
					}
					case 2:
						goto IL_0059;
					case 3:
						goto IL_011D;
					case 4:
					{
						char c;
						if (c >= 'A')
						{
							num2 = 8;
							continue;
						}
						return false;
					}
					case 5:
						goto IL_011D;
					case 6:
						num2 = 9;
						continue;
					case 7:
					{
						char c;
						if (c > 'F')
						{
							num2 = 14;
							continue;
						}
						goto IL_00C1;
					}
					case 8:
						num2 = 7;
						continue;
					case 9:
					{
						char c;
						if (c > 'f')
						{
							num2 = 2;
							continue;
						}
						goto IL_00C1;
					}
					case 10:
					{
						char c;
						if (c >= 'a')
						{
							num2 = 6;
							continue;
						}
						goto IL_0059;
					}
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B2;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						break;
					case 12:
						return true;
					case 13:
					{
						char c;
						if (c > '9')
						{
							num2 = 0;
							continue;
						}
						goto IL_00C1;
					}
					case 14:
						goto IL_0118;
					case 15:
					{
						if (num >= A_1 + 4)
						{
							num2 = 12;
							continue;
						}
						char c = (char)(A_0[num] & byte.MaxValue);
						num2 = 1;
						continue;
					}
					}
					break;
					IL_0059:
					num2 = 4;
					continue;
					IL_00C1:
					num++;
					num2 = 3;
					continue;
					IL_011D:
					num2 = 15;
					continue;
					IL_015E:
					num2 = 10;
					continue;
					IL_00B2:
					goto IL_015E;
				}
			}
			return false;
			IL_0118:
			return false;
		}

		// Token: 0x06006BD4 RID: 27604 RVA: 0x00574260 File Offset: 0x00573260
		private int ᜀ(byte[] A_0, string A_1)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DA;
					case 1:
						goto IL_0100;
					case 2:
					{
						int num3;
						if (num3 >= A_1.Length)
						{
							num2 = 12;
							continue;
						}
						num2 = 4;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A0;
						default:
						{
							if (false)
							{
							}
							bool flag = true;
							int num3 = 0;
							num2 = 8;
							continue;
						}
						}
						break;
					case 4:
					{
						int num3;
						if ((char)A_0[num + num3 + 1] != A_1[num3])
						{
							num2 = 7;
							continue;
						}
						num3++;
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_0055;
					case 6:
					{
						bool flag;
						if (flag)
						{
							if (true)
							{
							}
							num2 = 10;
							continue;
						}
						goto IL_00A0;
					}
					case 7:
					{
						bool flag = false;
						num2 = 0;
						continue;
					}
					case 8:
						goto IL_0055;
					case 9:
						goto IL_0100;
					case 10:
						return num;
					case 11:
						return -1;
					case 12:
						goto IL_00DA;
					case 13:
						if (A_0[num] == 47)
						{
							num2 = 3;
							continue;
						}
						goto IL_00A0;
					case 14:
						if (num >= A_0.Length)
						{
							num2 = 11;
							continue;
						}
						num2 = 13;
						continue;
					}
					break;
					IL_0055:
					num2 = 2;
					continue;
					IL_00A0:
					num++;
					num2 = 9;
					continue;
					IL_00DA:
					num2 = 6;
					continue;
					IL_0100:
					num2 = 14;
				}
			}
			return num;
		}

		// Token: 0x06006BD5 RID: 27605 RVA: 0x005743D8 File Offset: 0x005733D8
		private Dictionary<string, OutlineData> ᜀ(byte[] A_0)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01F5:
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					goto IL_006C;
				}
				int num4;
				Dictionary<string, OutlineData> dictionary;
				for (;;)
				{
					IL_0035:
					string text;
					Type1Font.PSParser psparser;
					int num3;
					char c;
					switch (num2)
					{
					case 0:
						if (text.Equals(PdfNamedAction.b("\ued87\ue489\ue88b", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_01D0;
					case 1:
					{
						string text2;
						if (text2.Equals(PdfNamedAction.b("\uda87캉", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_01D0;
					}
					case 2:
						goto IL_01D0;
					case 3:
					{
						num3 = int.Parse(psparser.ReadThing());
						string text2 = psparser.ReadThing();
						num2 = 5;
						continue;
					}
					case 4:
						goto IL_0187;
					case 5:
					{
						string text2;
						if (!text2.Equals(PdfNamedAction.b("ꖇ\uf689", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_0187;
					}
					case 6:
						if (num4 < 0)
						{
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						psparser = new Type1Font.PSParser(this, A_0, num4);
						num2 = 11;
						continue;
					case 7:
						return dictionary;
					case 8:
						num2 = 1;
						continue;
					case 9:
						return dictionary;
					case 10:
						if (c == '/')
						{
							goto IL_01F5;
						}
						num2 = 0;
						continue;
					case 11:
						goto IL_01D0;
					}
					goto IL_006C;
					IL_0187:
					psparser.Loc++;
					byte[] nencodedBytes = psparser.GetNEncodedBytes(num3, this.ᜁ, this.ᜃ);
					dictionary[text.Substring(1)] = OutlineData.GetOutlineFromByteData(nencodedBytes);
					num2 = 2;
					continue;
					IL_01D0:
					text = psparser.ReadThing();
					c = text[0];
					num2 = 10;
				}
				return dictionary;
				IL_006C:
				dictionary = new Dictionary<string, OutlineData>();
				num4 = this.ᜀ(A_0, PdfNamedAction.b("쮇\ue289\ued8bﲍ쎏\ue691\ue693ﾕ\uf697ﶙ\uef9b", num));
				num2 = 6;
				goto IL_0035;
			}
			}
		}

		// Token: 0x06006BD6 RID: 27606 RVA: 0x005745EC File Offset: 0x005735EC
		private float ᜀ()
		{
			float num;
			for (;;)
			{
				for (;;)
				{
					num = 0f;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num = this.ᜇ[--this.ᜈ];
							num2 = 1;
							continue;
						case 1:
							goto IL_0060;
						case 2:
							if (this.ᜈ > 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_0062;
						}
						break;
					}
				}
				IL_0062:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0078;
				}
				IL_0060:
				goto IL_0062;
			}
			IL_0078:
			if (true)
			{
			}
			if (false)
			{
			}
			return num;
		}

		// Token: 0x06006BD7 RID: 27607 RVA: 0x00574680 File Offset: 0x00573680
		private void ᜀ(byte[] A_0, GraphicsPath A_1, FlPoint A_2, FlPoint A_3)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num4;
				for (;;)
				{
					int num2 = 0;
					int num3 = 38;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0EF1;
						case 1:
							A_3.y = this.ᜀ();
							A_3.x = this.ᜀ();
							A_2.y = this.ᜀ();
							A_2.x = this.ᜀ();
							this.ᜈ = 0;
							num3 = 60;
							continue;
						case 2:
							goto IL_0EF1;
						case 3:
							this.ᜇ[this.ᜈ++] = (float)(-(num4 - 251 << 8) - (int)(A_0[num2] & byte.MaxValue) - 108);
							num2++;
							num3 = 71;
							continue;
						case 4:
							if (num4 >= 251)
							{
								num3 = 3;
								continue;
							}
							num3 = 64;
							continue;
						case 5:
							this.ᜈ = 0;
							num3 = 25;
							continue;
						case 6:
							goto IL_0EF1;
						case 7:
						{
							float num5 = this.ᜀ();
							float num6 = this.ᜀ();
							this.ᜇ[this.ᜈ++] = num6 / num5;
							num3 = 47;
							continue;
						}
						case 8:
							goto IL_0EF1;
						case 9:
							if (num4 == 6)
							{
								num3 = 53;
								continue;
							}
							num3 = 13;
							continue;
						case 10:
							if (num4 == 1)
							{
								num3 = 45;
								continue;
							}
							num3 = 22;
							continue;
						case 11:
							goto IL_0EF1;
						case 12:
						{
							int num7;
							switch (num7)
							{
							case 0:
								goto IL_0CE2;
							case 1:
								this.ᜈ = 0;
								num3 = 34;
								continue;
							case 2:
								goto IL_0197;
							case 3:
								this.ᜈ = 0;
								num3 = 29;
								continue;
							case 4:
								A_2.y += this.ᜀ();
								A_1.AddLine(A_2.x, A_2.y, A_2.x, A_2.y);
								this.ᜈ = 0;
								num3 = 6;
								continue;
							case 5:
								A_2.y += this.ᜀ();
								A_2.x += this.ᜀ();
								A_1.AddLine(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y);
								this.ᜈ = 0;
								num3 = 36;
								continue;
							case 6:
								A_2.x += this.ᜀ();
								A_1.AddLine(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y);
								this.ᜈ = 0;
								num3 = 44;
								continue;
							case 7:
								A_2.y += this.ᜀ();
								A_1.AddLine(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y);
								this.ᜈ = 0;
								num3 = 59;
								continue;
							case 8:
							{
								float num8 = this.ᜀ();
								float num9 = this.ᜀ();
								float num10 = this.ᜀ();
								float num11 = this.ᜀ();
								float num12 = this.ᜀ();
								float num13 = this.ᜀ();
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x + num13, A_2.y + num12, A_2.x + num13 + num11, A_2.y + num12 + num10, A_2.x + num13 + num11 + num9, A_2.y + num12 + num10 + num8);
								A_2.x += num13 + num11 + num9;
								A_2.y += num12 + num10 + num8;
								this.ᜈ = 0;
								num3 = 18;
								continue;
							}
							case 9:
								A_1.CloseFigure();
								A_1.StartFigure();
								this.ᜈ = 0;
								num3 = 23;
								continue;
							case 10:
							{
								int num14 = (int)this.ᜀ();
								num3 = 61;
								continue;
							}
							case 11:
								return;
							case 12:
								num4 = (int)(A_0[num2++] & byte.MaxValue);
								num3 = 9;
								continue;
							case 13:
								A_3.x = this.ᜀ();
								A_3.y = 0f;
								A_2.x = this.ᜀ();
								A_2.y = 0f;
								this.ᜈ = 0;
								num3 = 2;
								continue;
							case 14:
								goto IL_0EF1;
							case 15:
							case 16:
							case 17:
							case 18:
							case 19:
							case 20:
								goto IL_0542;
							case 21:
								A_2.y += this.ᜀ();
								A_2.x += this.ᜀ();
								A_1.AddLine(A_2.x, A_2.y, A_2.x, A_2.y);
								this.ᜈ = 0;
								num3 = 41;
								continue;
							case 22:
								A_2.x += this.ᜀ();
								A_1.AddLine(A_2.x, A_2.y, A_2.x, A_2.y);
								this.ᜈ = 0;
								num3 = 24;
								continue;
							case 23:
							case 24:
							case 25:
							case 26:
							case 27:
							case 28:
							case 29:
								goto IL_0998;
							case 30:
							{
								float num9 = this.ᜀ();
								float num10 = this.ᜀ();
								float num11 = this.ᜀ();
								float num12 = this.ᜀ();
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y + num12, A_2.x + num11, A_2.y + num12 + num10, A_2.x + num11 + num9, A_2.y + num12 + num10);
								A_2.x += num11 + num9;
								A_2.y += num12 + num10;
								this.ᜈ = 0;
								num3 = 65;
								continue;
							}
							case 31:
							{
								float num8 = this.ᜀ();
								float num10 = this.ᜀ();
								float num11 = this.ᜀ();
								float num13 = this.ᜀ();
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x + num13, A_2.y, A_2.x + num13 + num11, A_2.y + num10, A_2.x + num13 + num11, A_2.y + num10 + num8);
								A_2.x += num13 + num11;
								A_2.y += num10 + num8;
								this.ᜈ = 0;
								num3 = 14;
								continue;
							}
							default:
								num3 = 43;
								continue;
							}
							break;
						}
						case 13:
							if (num4 == 7)
							{
								num3 = 1;
								continue;
							}
							num3 = 51;
							continue;
						case 14:
							goto IL_0EF1;
						case 15:
						{
							int num15 = (int)this.ᜀ();
							int num16 = (int)this.ᜀ();
							int num17 = num15;
							num3 = 28;
							continue;
						}
						case 16:
							goto IL_0EF1;
						case 17:
							this.ᜇ[this.ᜈ++] = (float)(((int)(A_0[num2] & byte.MaxValue) << 24) + ((int)(A_0[num2 + 1] & byte.MaxValue) << 16) + ((int)(A_0[num2 + 2] & byte.MaxValue) << 8) + (int)(A_0[num2 + 3] & byte.MaxValue));
							num2 += 4;
							num3 = 68;
							continue;
						case 18:
							goto IL_0EF1;
						case 19:
							goto IL_0EF1;
						case 20:
							goto IL_0EF1;
						case 21:
							goto IL_0EF1;
						case 22:
							if (num4 == 2)
							{
								num3 = 5;
								continue;
							}
							num3 = 42;
							continue;
						case 23:
							goto IL_0EF1;
						case 24:
							goto IL_0EF1;
						case 25:
							goto IL_0EF1;
						case 26:
							this.ᜇ[this.ᜈ++] = this.ᜉ[this.ᜊ - 1];
							this.ᜊ--;
							num3 = 69;
							continue;
						case 27:
							if (num4 == 33)
							{
								num3 = 39;
								continue;
							}
							num3 = 54;
							continue;
						case 28:
						{
							int num17;
							if (num17 != 0)
							{
								num3 = 52;
								continue;
							}
							this.ᜉ[this.ᜊ++] = this.ᜀ();
							this.ᜉ[this.ᜊ++] = this.ᜀ();
							this.ᜀ();
							num3 = 33;
							continue;
						}
						case 29:
							goto IL_0EF1;
						case 30:
						{
							int num14;
							this.ᜀ(this.ᜂ[num14], A_1, A_2, A_3);
							num3 = 50;
							continue;
						}
						case 31:
							if (num4 == 255)
							{
								num3 = 17;
								continue;
							}
							num3 = 4;
							continue;
						case 32:
						{
							int num18 = 0;
							num3 = 48;
							continue;
						}
						case 33:
							goto IL_0EF1;
						case 34:
							goto IL_0EF1;
						case 35:
						{
							if (num4 >= 32)
							{
								num3 = 57;
								continue;
							}
							int num7 = num4;
							num3 = 12;
							continue;
						}
						case 36:
							goto IL_0EF1;
						case 37:
							num3 = 55;
							continue;
						case 38:
							goto IL_0EF1;
						case 39:
							A_2.y = this.ᜀ();
							A_2.x = this.ᜀ();
							A_1.AddLine(A_2.x, A_2.y, A_2.x, A_2.y);
							this.ᜈ = 0;
							num3 = 11;
							continue;
						case 40:
							this.ᜈ = 0;
							num3 = 21;
							continue;
						case 41:
							goto IL_0EF1;
						case 42:
							if (num4 == 16)
							{
								num3 = 15;
								continue;
							}
							num3 = 66;
							continue;
						case 43:
							num3 = 8;
							continue;
						case 44:
							goto IL_0EF1;
						case 45:
							this.ᜈ = 0;
							num3 = 20;
							continue;
						case 46:
							goto IL_0AA2;
						case 47:
							goto IL_0EF1;
						case 48:
							goto IL_0AA2;
						case 49:
						{
							int num17;
							if (num17 != 3)
							{
								num3 = 70;
								continue;
							}
							this.ᜉ[this.ᜊ++] = 3f;
							num3 = 16;
							continue;
						}
						case 50:
							goto IL_05A7;
						case 51:
							if (num4 == 12)
							{
								num3 = 7;
								continue;
							}
							num3 = 27;
							continue;
						case 52:
							num3 = 49;
							continue;
						case 53:
						{
							char c = (char)this.ᜀ();
							char c2 = (char)this.ᜀ();
							float num19 = this.ᜀ();
							float num20 = this.ᜀ();
							this.ᜀ(num20, num19, c, c2, A_1);
							this.ᜈ = 0;
							num3 = 0;
							continue;
						}
						case 54:
							if (num4 == 0)
							{
								num3 = 40;
								continue;
							}
							num3 = 10;
							continue;
						case 55:
							goto IL_0EF1;
						case 56:
							if (num2 >= A_0.Length)
							{
								num3 = 73;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0EEC;
							default:
								if (false)
								{
								}
								num4 = (int)(A_0[num2++] & byte.MaxValue);
								num3 = 31;
								continue;
							}
							break;
						case 57:
							this.ᜇ[this.ᜈ++] = (float)(num4 - 139);
							num3 = 19;
							continue;
						case 58:
							goto IL_0EF1;
						case 59:
							goto IL_0EF1;
						case 60:
							goto IL_0EF1;
						case 61:
						{
							int num14;
							if (this.ᜂ[num14] != null)
							{
								num3 = 62;
								continue;
							}
							goto IL_0EF1;
						}
						case 62:
							this.ᜌ++;
							num3 = 72;
							continue;
						case 63:
						{
							int num16;
							int num18;
							if (num18 <= num16)
							{
								num3 = 37;
								continue;
							}
							this.ᜉ[this.ᜊ++] = this.ᜀ();
							num18--;
							num3 = 46;
							continue;
						}
						case 64:
							if (num4 >= 247)
							{
								num3 = 67;
								continue;
							}
							num3 = 35;
							continue;
						case 65:
							goto IL_0EF1;
						case 66:
							if (num4 == 17)
							{
								num3 = 26;
								continue;
							}
							goto IL_0B7E;
						case 67:
							this.ᜇ[this.ᜈ++] = (float)((num4 - 247 << 8) + (int)(A_0[num2] & byte.MaxValue) + 108);
							num2++;
							num3 = 58;
							continue;
						case 68:
							goto IL_0EF1;
						case 69:
							goto IL_0EF1;
						case 70:
							goto IL_0EEC;
						case 71:
							goto IL_0EF1;
						case 72:
							if (this.ᜌ <= 10)
							{
								num3 = 30;
								continue;
							}
							goto IL_05A7;
						case 73:
							return;
						case 74:
							goto IL_0EF1;
						}
						break;
						IL_05A7:
						this.ᜌ--;
						num3 = 74;
						continue;
						IL_0AA2:
						num3 = 63;
						continue;
						IL_0EEC:
						num3 = 32;
						continue;
						IL_0EF1:
						num3 = 56;
					}
				}
				IL_0197:
				if (true)
				{
				}
				throw new Exception(PdfNamedAction.b("욃\ue785\uec87ꪉ\uef8b\ue18dﶏﾑ\uf593\uf895ﲗ몙뒛", num) + num4 + PdfNamedAction.b("궃", num));
				IL_0542:
				throw new Exception(PdfNamedAction.b("욃\ue785\uec87ꪉ\uef8b\ue18dﶏﾑ\uf593\uf895ﲗ몙뒛", num) + num4 + PdfNamedAction.b("궃", num));
				IL_0998:
				throw new Exception(PdfNamedAction.b("욃\ue785\uec87ꪉ\uef8b\ue18dﶏﾑ\uf593\uf895ﲗ몙뒛", num) + num4 + PdfNamedAction.b("궃", num));
				IL_0B7E:
				throw new Exception(PdfNamedAction.b("욃\ue785\uec87ꪉ\uef8b\ue18dﶏﾑ\uf593\uf895ﲗ몙뒛", num) + num4 + PdfNamedAction.b("궃", num));
				IL_0CE2:
				throw new Exception(PdfNamedAction.b("욃\ue785\uec87ꪉ\uef8b\ue18dﶏﾑ\uf593\uf895ﲗ몙뒛", num) + num4 + PdfNamedAction.b("궃", num));
			}
			}
		}

		// Token: 0x06006BD8 RID: 27608 RVA: 0x005755EC File Offset: 0x005745EC
		private void ᜀ(float A_0, float A_1, char A_2, char A_3, GraphicsPath A_4)
		{
			GraphicsPath graphicsPath;
			GraphicsPath graphicsPath2;
			for (;;)
			{
				graphicsPath = this.GetOutline(A_2, this.GetWidth(A_2, null));
				graphicsPath = (GraphicsPath)graphicsPath.Clone();
				try
				{
					Matrix matrix = this.ᜆ.Clone();
					matrix.Invert();
					graphicsPath.Transform(matrix);
					Matrix matrix2 = new Matrix();
					matrix2.Translate(0f, A_1);
					graphicsPath.Transform(matrix2);
					goto IL_0043;
				}
				catch (Exception)
				{
					Matrix matrix3 = new Matrix();
					matrix3.Translate(0f, A_1);
					graphicsPath.Transform(matrix3);
					goto IL_0043;
				}
				goto IL_00BE;
				for (;;)
				{
					IL_0043:
					if (true)
					{
					}
					graphicsPath2 = this.GetOutline(A_3, this.GetWidth(A_3, null));
					graphicsPath2 = (GraphicsPath)graphicsPath2.Clone();
					try
					{
						Matrix matrix4 = this.ᜆ.Clone();
						matrix4.Invert();
						graphicsPath2.Transform(matrix4);
						break;
					}
					catch (Exception)
					{
						break;
					}
				}
				IL_00BE:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00D4;
				}
			}
			IL_00D4:
			if (false)
			{
			}
			A_4.AddPath(graphicsPath2, false);
			A_4.AddPath(graphicsPath, false);
		}

		// Token: 0x06006BD9 RID: 27609 RVA: 0x0057570C File Offset: 0x0057470C
		[MethodImpl(MethodImplOptions.Synchronized)]
		private GraphicsPath ᜀ(byte[] A_0, FlPoint A_1, Matrix A_2)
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
			GraphicsPath graphicsPath = new GraphicsPath();
			FlPoint flPoint = new FlPoint();
			this.ᜈ = 0;
			this.ᜀ(A_0, graphicsPath, flPoint, A_1);
			graphicsPath.Transform(A_2);
			return graphicsPath;
		}

		// Token: 0x06006BDA RID: 27610 RVA: 0x0057576C File Offset: 0x0057476C
		protected internal override GraphicsPath GetOutline(string name, float width)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				FlPoint flPoint;
				GraphicsPath graphicsPath;
				OutlineData outlineData;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_01A1;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A1;
						default:
						{
							if (false)
							{
							}
							PointF pointF = new PointF(flPoint.x / 1000f, flPoint.y / 1000f);
							this.ᜆ.Translate(pointF.X, pointF.Y);
							double num3 = (double)(width / pointF.X);
							Matrix matrix = new Matrix();
							matrix.Scale((float)num3, -1f);
							graphicsPath.Transform(matrix);
							num2 = 8;
							continue;
						}
						}
						break;
					case 2:
					{
						if (outlineData.GraphicPath != null)
						{
							num2 = 7;
							continue;
						}
						byte[] byteData = outlineData.ByteData;
						flPoint = new FlPoint();
						graphicsPath = this.ᜀ(byteData, flPoint, this.ᜆ);
						num2 = 10;
						continue;
					}
					case 4:
						goto IL_00C6;
					case 5:
						goto IL_01CB;
					case 6:
						if (flPoint.x != 0f)
						{
							num2 = 1;
							continue;
						}
						goto IL_0201;
					case 7:
						goto IL_01FC;
					case 8:
						goto IL_0171;
					case 9:
						num2 = 11;
						continue;
					case 10:
						if (width != 0f)
						{
							num2 = 0;
							continue;
						}
						goto IL_0201;
					case 11:
						if (!this.ᜄ.ContainsKey(name))
						{
							num2 = 4;
							continue;
						}
						goto IL_01CB;
					}
					if (name != null)
					{
						num2 = 9;
						continue;
					}
					IL_00C6:
					name = PdfNamedAction.b("ꮄ\ue986\ue688ﾊ\ue98c\uea8e\uf790", num);
					num2 = 5;
					continue;
					IL_01A1:
					num2 = 6;
					continue;
					IL_01CB:
					outlineData = this.ᜄ[name];
					num2 = 2;
				}
				IL_0171:
				goto IL_0201;
				IL_01FC:
				return outlineData.GraphicPath;
				IL_0201:
				this.ᜄ[name] = OutlineData.GetOutlineFromGraphicsPath(graphicsPath);
				this.ᜅ[name] = flPoint;
				return graphicsPath;
			}
			}
		}

		// Token: 0x06006BDB RID: 27611 RVA: 0x0057599C File Offset: 0x0057499C
		protected internal override GraphicsPath GetOutline(char src, float width)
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
			return this.GetOutline(this.ᜀ[(int)(src & 'ÿ')], width);
		}

		// Token: 0x06006BDC RID: 27612 RVA: 0x005759EC File Offset: 0x005749EC
		internal override spr\u2392 GetRenderTTFont()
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
			return spr\u20B9.ᜀ().ᜃ().ᜀ(spr\u25A2.ᜂ(), new spr\u1AD9(this.ᜋ));
		}

		// Token: 0x04005669 RID: 22121
		internal new string[] ᜀ;

		// Token: 0x0400566A RID: 22122
		internal new int ᜁ;

		// Token: 0x0400566B RID: 22123
		internal byte[][] ᜂ;

		// Token: 0x0400566C RID: 22124
		internal int ᜃ;

		// Token: 0x0400566D RID: 22125
		internal IDictionary<string, OutlineData> ᜄ;

		// Token: 0x0400566E RID: 22126
		internal IDictionary<string, FlPoint> ᜅ;

		// Token: 0x0400566F RID: 22127
		internal Matrix ᜆ;

		// Token: 0x04005670 RID: 22128
		internal float[] ᜇ;

		// Token: 0x04005671 RID: 22129
		internal int ᜈ;

		// Token: 0x04005672 RID: 22130
		internal float[] ᜉ;

		// Token: 0x04005673 RID: 22131
		internal int ᜊ;

		// Token: 0x04005674 RID: 22132
		private byte[] ᜋ;

		// Token: 0x04005675 RID: 22133
		internal int ᜌ;

		// Token: 0x02000E32 RID: 3634
		public class PSParser
		{
			// Token: 0x06006BDD RID: 27613 RVA: 0x00575A48 File Offset: 0x00574A48
			public PSParser(Type1Font font, byte[] data_0, int start)
			{
				this.ᜀ = font;
				this.ᜁ = data_0;
				this.ᜂ = start;
				this.ᜃ = PDFFontViewer.ᜀ(this.ᜁ);
			}

			// Token: 0x06006BDE RID: 27614 RVA: 0x00575A84 File Offset: 0x00574A84
			public string ReadThing()
			{
				int num = 8;
				int num2;
				for (;;)
				{
					switch (num)
					{
					case 0:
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
							if (!PDFFontViewer.IsRegularCharacter((int)this.ᜁ[this.ᜂ]))
							{
								goto IL_012E;
							}
							break;
						}
						num = 6;
						continue;
					case 1:
						num2 = this.ᜂ;
						num = 7;
						continue;
					case 2:
						goto IL_00FD;
					case 3:
						if (!PDFFontViewer.IsWhiteSpace((int)this.ᜁ[this.ᜂ]))
						{
							num = 1;
							continue;
						}
						this.ᜂ++;
						num = 4;
						continue;
					case 5:
						if (PDFFontViewer.IsWhiteSpace((int)this.ᜁ[this.ᜂ]))
						{
							num = 2;
							continue;
						}
						this.ᜂ++;
						num = 0;
						continue;
					case 6:
						goto IL_00D0;
					case 7:
						goto IL_00D0;
					}
					goto IL_0034;
					IL_00D0:
					num = 5;
					continue;
					IL_00FF:
					num = 3;
					continue;
					IL_0034:
					goto IL_00FF;
				}
				IL_00FD:
				IL_012E:
				return this.ᜃ.Substring(num2, this.ᜂ - num2);
			}

			// Token: 0x06006BDF RID: 27615 RVA: 0x00575BD8 File Offset: 0x00574BD8
			public float[] ReadArray(int count)
			{
				int num = 19;
				float[] array;
				for (;;)
				{
					array = new float[count];
					int num2 = 0;
					int num3 = 2;
					for (;;)
					{
						string text;
						switch (num3)
						{
						case 0:
							if (text.Length > 0)
							{
								num3 = 7;
								continue;
							}
							goto IL_00B6;
						case 1:
							if (num2 < count)
							{
								text = this.ReadThing();
								num3 = 10;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A1;
							default:
								if (false)
								{
								}
								num3 = 6;
								continue;
							}
							break;
						case 2:
							goto IL_00B6;
						case 3:
							goto IL_0132;
						case 4:
							goto IL_00B6;
						case 5:
							if (text.EndsWith(PdfNamedAction.b("첐", num)))
							{
								num3 = 9;
								continue;
							}
							goto IL_005E;
						case 6:
							return array;
						case 7:
							array[num2++] = float.Parse(text);
							num3 = 4;
							continue;
						case 8:
							goto IL_005E;
						case 9:
							text = text.Substring(0, text.Length - 1);
							if (true)
							{
							}
							num3 = 8;
							continue;
						case 10:
							if (text[0] == '[')
							{
								num3 = 11;
								continue;
							}
							goto IL_0132;
						case 11:
							goto IL_00A1;
						}
						break;
						IL_005E:
						num3 = 0;
						continue;
						IL_00A1:
						text = text.Substring(1);
						num3 = 3;
						continue;
						IL_00B6:
						num3 = 1;
						continue;
						IL_0132:
						num3 = 5;
					}
				}
				return array;
			}

			// Token: 0x17000974 RID: 2420
			// (get) Token: 0x06006BE0 RID: 27616 RVA: 0x00575D4C File Offset: 0x00574D4C
			// (set) Token: 0x06006BE1 RID: 27617 RVA: 0x00575D90 File Offset: 0x00574D90
			public int Loc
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
					if (false)
					{
					}
					if (true)
					{
					}
					this.ᜂ = value;
				}
			}

			// Token: 0x06006BE2 RID: 27618 RVA: 0x00575DD4 File Offset: 0x00574DD4
			public byte[] GetNEncodedBytes(int n, int key, int skip)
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
				byte[] array = this.ᜀ.ᜀ(this.ᜁ, this.ᜂ, this.ᜂ + n, key, skip);
				this.ᜂ += n;
				return array;
			}

			// Token: 0x04005676 RID: 22134
			private int \u25D8ª\u008F\u00B0;

			// Token: 0x04005677 RID: 22135
			private int[] \u2609\u00A9\u00A1\u0099;

			// Token: 0x04005678 RID: 22136
			private Type1Font ᜀ;

			// Token: 0x04005679 RID: 22137
			private bool \u2593\u0095\u009A\u0080;

			// Token: 0x0400567A RID: 22138
			private string \u2460\u008C\u00A3\u009B;

			// Token: 0x0400567B RID: 22139
			internal byte[] ᜁ;

			// Token: 0x0400567C RID: 22140
			private int[] \u2609\u0085\u0091\u00A3;

			// Token: 0x0400567D RID: 22141
			internal int ᜂ;

			// Token: 0x0400567E RID: 22142
			internal string ᜃ;
		}
	}
}

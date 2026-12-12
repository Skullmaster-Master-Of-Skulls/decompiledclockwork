using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k
{
	// Token: 0x02000134 RID: 308
	public class ModuleSpec : ICloneable
	{
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x000B15E0 File Offset: 0x000B05E0
		public virtual ModuleSpec Copy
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
				return (ModuleSpec)this.Clone();
			}
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x000B1628 File Offset: 0x000B0628
		public virtual object Clone()
		{
			int num = 10;
			ModuleSpec moduleSpec;
			try
			{
				switch (0)
				{
				default:
					moduleSpec = (ModuleSpec)base.MemberwiseClone();
					goto IL_0182;
				}
			}
			catch (Exception)
			{
				throw new ApplicationException(PdfNamedAction.b("춇\uf889ﺋ\ue18d\ue28f늑\ue393ﺕﶗ\uf499벛ﶝ첟춡쪣쾥욧충貫\ue3ad\udfaf횱솳\udab5\uddb7\ue9b9첻\udbbdꎿ\ue2c1귃\ua8c5믇뻉귋ꃍ돏럑", num));
			}
			goto IL_003D;
			int num2;
			int num5;
			int num6;
			for (;;)
			{
				IL_003F:
				switch (num2)
				{
				case 0:
					goto IL_0255;
				case 1:
				{
					moduleSpec.tileCompVal = Hashtable.Synchronized(new Hashtable());
					IEnumerator enumerator = this.tileCompVal.Keys.GetEnumerator();
					num2 = 12;
					continue;
				}
				case 2:
				{
					int num3;
					num3++;
					num2 = 3;
					continue;
				}
				case 3:
					goto IL_00CF;
				case 4:
				{
					int num3 = 0;
					goto IL_021C;
				}
				case 5:
				{
					int num3;
					if (num3 < this.nTiles)
					{
						int num4 = 0;
						num2 = 13;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021C;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				}
				case 6:
					if (this.tileDef != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_022D;
				case 7:
					goto IL_011E;
				case 8:
					goto IL_011E;
				case 9:
					num2 = 6;
					continue;
				case 10:
					if (num5 >= this.nTiles)
					{
						num2 = 19;
						continue;
					}
					break;
				case 11:
				{
					IEnumerator enumerator;
					if (!enumerator.MoveNext())
					{
						num2 = 14;
						continue;
					}
					string text = (string)enumerator.Current;
					object obj = this.tileCompVal[text];
					moduleSpec.tileCompVal[text] = obj;
					num2 = 0;
					continue;
				}
				case 12:
					if (true)
					{
					}
					goto IL_0255;
				case 13:
					goto IL_02DC;
				case 14:
					return moduleSpec;
				case 15:
					if (num6 >= this.nTiles)
					{
						num2 = 4;
						continue;
					}
					moduleSpec.specValType[num6] = new byte[this.nComp];
					num6++;
					num2 = 8;
					continue;
				case 16:
				{
					int num4;
					if (num4 >= this.nComp)
					{
						num2 = 2;
						continue;
					}
					int num3;
					moduleSpec.specValType[num3][num4] = this.specValType[num3][num4];
					num4++;
					num2 = 17;
					continue;
				}
				case 17:
					goto IL_02DC;
				case 18:
					moduleSpec.tileDef = new object[this.nTiles];
					num5 = 0;
					num2 = 21;
					continue;
				case 19:
					goto IL_022D;
				case 20:
					goto IL_00CF;
				case 21:
					goto IL_0302;
				case 22:
					goto IL_0302;
				case 23:
					if (this.tileCompVal != null)
					{
						num2 = 1;
						continue;
					}
					return moduleSpec;
				}
				goto IL_00A6;
				IL_00CF:
				num2 = 5;
				continue;
				IL_011E:
				num2 = 15;
				continue;
				IL_021C:
				num2 = 20;
				continue;
				IL_022D:
				num2 = 23;
				continue;
				IL_0255:
				num2 = 11;
				continue;
				IL_02DC:
				num2 = 16;
				continue;
				IL_0302:
				num2 = 10;
			}
			return moduleSpec;
			IL_003D:
			IL_00A6:
			moduleSpec.tileDef[num5] = this.tileDef[num5];
			num5++;
			num2 = 22;
			goto IL_003F;
			IL_0182:
			moduleSpec.specValType = new byte[this.nTiles][];
			num6 = 0;
			num2 = 7;
			goto IL_003F;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x000B199C File Offset: 0x000B099C
		public virtual void rotate90(Coord anT)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					byte[][] array = new byte[this.nTiles][];
					Coord coord = new Coord(anT.y, anT.x);
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_01DA;
						case 1:
							goto IL_03ED;
						case 2:
						{
							int num4;
							if (num4 >= coord.y)
							{
								num3 = 3;
								continue;
							}
							int num5 = 0;
							if (true)
							{
							}
							num3 = 8;
							continue;
						}
						case 3:
						{
							object[] array2;
							this.tileDef = array2;
							num3 = 11;
							continue;
						}
						case 4:
							if (this.tileCompVal.Count > 0)
							{
								num3 = 21;
								continue;
							}
							return;
						case 5:
							goto IL_03ED;
						case 6:
						{
							int num5;
							if (num5 >= coord.x)
							{
								num3 = 14;
								continue;
							}
							int num6 = num5;
							int num4;
							int num7 = coord.y - num4 - 1;
							object[] array2;
							array2[num6 * anT.x + num7] = this.tileDef[num4 * coord.x + num5];
							num5++;
							num3 = 19;
							continue;
						}
						case 7:
						{
							Hashtable hashtable;
							this.tileCompVal = hashtable;
							num3 = 9;
							continue;
						}
						case 8:
							goto IL_01B0;
						case 9:
							return;
						case 10:
							goto IL_0187;
						case 11:
							goto IL_00C2;
						case 12:
							goto IL_0147;
						case 13:
							goto IL_00CE;
						case 14:
						{
							int num4;
							num4++;
							num3 = 5;
							continue;
						}
						case 15:
						{
							int num8;
							if (num8 >= coord.x)
							{
								num3 = 22;
								continue;
							}
							int num6 = num8;
							int num7 = coord.y - num2 - 1;
							array[num6 * anT.x + num7] = this.specValType[num2 * coord.x + num8];
							num8++;
							num3 = 12;
							continue;
						}
						case 16:
							goto IL_0147;
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CE;
							default:
							{
								if (false)
								{
								}
								object[] array2 = new object[this.nTiles];
								int num4 = 0;
								num3 = 1;
								continue;
							}
							}
							break;
						case 18:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num3 = 7;
								continue;
							}
							string text = (string)enumerator.Current;
							object obj = this.tileCompVal[text];
							int num9 = text.IndexOf('t');
							int num10 = text.IndexOf('c');
							int num11 = int.Parse(text.Substring(num9 + 1, num10 - (num9 + 1)));
							int num12 = num11 % coord.x;
							int num13 = num11 / coord.x;
							int num6 = num12;
							int num7 = coord.y - num13 - 1;
							int num14 = num7 + num6 * anT.x;
							Hashtable hashtable;
							hashtable[PdfNamedAction.b("\uf184", num) + num14 + text.Substring(num10)] = obj;
							num3 = 20;
							continue;
						}
						case 19:
							goto IL_01B0;
						case 20:
							goto IL_0187;
						case 21:
						{
							Hashtable hashtable = Hashtable.Synchronized(new Hashtable());
							IEnumerator enumerator = this.tileCompVal.Keys.GetEnumerator();
							num3 = 10;
							continue;
						}
						case 22:
							num2++;
							num3 = 25;
							continue;
						case 23:
						{
							if (num2 >= coord.y)
							{
								num3 = 26;
								continue;
							}
							int num8 = 0;
							num3 = 16;
							continue;
						}
						case 24:
							num3 = 4;
							continue;
						case 25:
							goto IL_01DA;
						case 26:
							this.specValType = array;
							num3 = 27;
							continue;
						case 27:
							if (this.tileDef != null)
							{
								num3 = 17;
								continue;
							}
							goto IL_00C2;
						}
						break;
						IL_00C2:
						num3 = 13;
						continue;
						IL_00CE:
						if (this.tileCompVal != null)
						{
							num3 = 24;
							continue;
						}
						return;
						IL_0147:
						num3 = 15;
						continue;
						IL_0187:
						num3 = 18;
						continue;
						IL_01B0:
						num3 = 6;
						continue;
						IL_01DA:
						num3 = 23;
						continue;
						IL_03ED:
						num3 = 2;
					}
				}
				return;
			}
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x000B1E04 File Offset: 0x000B0E04
		public ModuleSpec(int nt, int nc, byte type)
		{
			this.nTiles = nt;
			this.nComp = nc;
			this.specValType = new byte[nt][];
			for (int i = 0; i < nt; i++)
			{
				this.specValType[i] = new byte[nc];
			}
			switch (type)
			{
			case 0:
				this.specType = 0;
				return;
			case 1:
				this.specType = 1;
				return;
			case 2:
				this.specType = 2;
				return;
			default:
				return;
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x000B1E80 File Offset: 0x000B0E80
		public virtual void setDefault(object value_Renamed)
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
			this.def = value_Renamed;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x000B1EC4 File Offset: 0x000B0EC4
		public virtual object getDefault()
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
			return this.def;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000B1F08 File Offset: 0x000B0F08
		public virtual void setCompDef(int c, object value_Renamed)
		{
			int num = 8;
			int num2 = 0;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009B;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					goto IL_0146;
				case 2:
					goto IL_0109;
				case 3:
					goto IL_0076;
				case 4:
					if (num3 >= this.nTiles)
					{
						num2 = 2;
						continue;
					}
					goto IL_009B;
				case 5:
					goto IL_00EA;
				case 6:
					goto IL_0135;
				case 7:
					goto IL_00EA;
				case 8:
					this.specValType[num3][c] = 1;
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 9:
					this.compDef = new object[this.nComp];
					num2 = 1;
					continue;
				case 10:
					if (this.specValType[num3][c] < 1)
					{
						num2 = 8;
						continue;
					}
					goto IL_0135;
				case 11:
					if (this.compDef == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_0146;
				}
				if (this.specType == 1)
				{
					num2 = 3;
					continue;
				}
				num2 = 11;
				continue;
				IL_009B:
				num2 = 10;
				continue;
				IL_00EA:
				num2 = 4;
				continue;
				IL_0135:
				num3++;
				num2 = 5;
				continue;
				IL_0146:
				num3 = 0;
				num2 = 7;
			}
			IL_0076:
			string text = PdfNamedAction.b("즅\uf887ﺉ\ue58b\ue18dﺏ늑\ue393ﺕ\uf797\ue999鍊뺝횟쎡좣펥춧誩얫\uddad邯閱", num) + value_Renamed + PdfNamedAction.b("ꆅꢇ\ue989\ued8b\ue08dﺏ\ufd91\ue093뚕流ﾙ벛\ued9d킟잡잣쾥캧쎩즫쪭邯풱\udbb3쒵颷\ud9b9펻펽낿귁\uaac3ꏅꛇ뻉뿋\ueecd뇏ꇑ\uf4d3뿕곗龎뗛귝샟菡쓣쇥鳧菩胫语탯鷱髳髵臷\uddf9\udcfb跽烿朁會漅渇按漋⸍缏我怓缕眗琙", num);
			throw new ApplicationException(text);
			IL_0109:
			this.compDef[c] = value_Renamed;
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x000B2094 File Offset: 0x000B1094
		public virtual object getCompDef(int c)
		{
			int num = 9;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 4;
					continue;
				case 2:
					if (this.compDef != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B5;
				case 3:
					goto IL_0082;
				case 4:
					if (this.compDef[c] != null)
					{
						goto IL_00C6;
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
						num2 = 3;
						continue;
					}
					break;
				case 5:
					goto IL_0042;
				}
				IL_0031:
				if (this.specType == 1)
				{
					num2 = 5;
					continue;
				}
				num2 = 2;
				continue;
				goto IL_0031;
			}
			IL_0042:
			if (true)
			{
			}
			throw new ApplicationException(PdfNamedAction.b("캆\ue588\ue78a\ue88c\ue88e\uf090ﾒ떔\ue296\uea98ﺚ붜\uf09e잠莢\ue8a4좦춨\udeaa솬쪮\ue2b0쎲킴풶馸\ud8ba톼\udebe닀냂", num));
			IL_0082:
			IL_00B5:
			return this.getDefault();
			IL_00C6:
			return this.compDef[c];
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x000B2170 File Offset: 0x000B1170
		public virtual void setTileDef(int t, object value_Renamed)
		{
			int num = 1;
			int num2 = 5;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (this.tileDef == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0145;
				case 1:
					goto IL_0108;
				case 2:
					if (this.specValType[t][num3] < 2)
					{
						num2 = 6;
						continue;
					}
					goto IL_0134;
				case 3:
					goto IL_0075;
				case 4:
					goto IL_0145;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0092;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 6:
					this.specValType[t][num3] = 2;
					num2 = 11;
					continue;
				case 7:
					goto IL_00E1;
				case 8:
					this.tileDef = new object[this.nTiles];
					num2 = 4;
					continue;
				case 9:
					goto IL_00E1;
				case 10:
					if (true)
					{
					}
					if (num3 >= this.nComp)
					{
						num2 = 1;
						continue;
					}
					goto IL_0092;
				case 11:
					goto IL_0134;
				}
				if (this.specType == 0)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
				IL_0092:
				num2 = 2;
				continue;
				IL_00E1:
				num2 = 10;
				continue;
				IL_0134:
				num3++;
				num2 = 9;
				continue;
				IL_0145:
				num3 = 0;
				num2 = 7;
			}
			IL_0075:
			string text = PdfNamedAction.b("ま\uf180\uf782\uec84\ue886\ue788ꮊ戴\ue78eﺐ\ue092\uf094랖\uef98漢\uf19c\uea9e쒠莢첤풦覨貪", num) + value_Renamed + PdfNamedAction.b("塾ꆀ\ue082\ue484\ue986\ue788\ue48a歷꾎\uf390\uf692떔\ue496\ue998ﺚﺜ\uf69e잠쪢삤쎦覨춪슬\uddae醰잲\udcb4\udbb6\udcb8좺鶼\udebe닀\ue3c2계돆\ue9c8ꋊ뻌\uefce냐\uf3d2\uf2d4듖뛘뛚규냞迠蛢诤鏦짨蓪菬菮裰퓲헴蓶觸黺黼雾最樂昄✆昈笊礌明縐紒", num);
			throw new ApplicationException(text);
			IL_0108:
			this.tileDef[t] = value_Renamed;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x000B22F8 File Offset: 0x000B12F8
		public virtual object getTileDef(int t)
		{
			int num = 16;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.tileDef[t] != null)
					{
						goto IL_00C5;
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
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_0049;
				case 2:
					goto IL_0081;
				case 3:
					num2 = 0;
					continue;
				case 5:
					if (this.tileDef != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00B4;
				}
				IL_0031:
				if (this.specType == 0)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
				goto IL_0031;
			}
			IL_0049:
			throw new ApplicationException(PdfNamedAction.b("잍ﲏﺑ\uf193\uf195聯\uf699벛\ueb9d펟잡蒣즥캧誩\ue1ab솭풯잱\ud8b3펵\uebb7쪹\ud9bb\uddbd\ue0bfꇁ\ua8c3Ʂ믇막", num));
			IL_0081:
			IL_00B4:
			return this.getDefault();
			IL_00C5:
			return this.tileDef[t];
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x000B23D4 File Offset: 0x000B13D4
		public virtual void setTileCompVal(int t, int c, object value_Renamed)
		{
			int num = 6;
			int num2 = 1;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0085;
				case 2:
				{
					text = PdfNamedAction.b("쮃\uf685ﲇ\ue389\ue38b\ue08d낏\ue591ﲓ秊\ueb97ﾙ벛\ue89d솟캡톣쎥袧쎩\udfab躭鞯", num) + value_Renamed + PdfNamedAction.b("ꎃꚅ\ueb87\ueb89\ue28b\ue08dﾏ\ue691뒓\uf495ﶗ몙\uef9b\uee9d얟송춣삥솧쾩좫躭횯\uddb1욳隵", num);
					int num3 = this.specType;
					num2 = 5;
					continue;
				}
				case 3:
					goto IL_0168;
				case 4:
					goto IL_0128;
				case 5:
				{
					int num3;
					switch (num3)
					{
					case 0:
						text += PdfNamedAction.b("\uf083\uef85\ue487\uef89ﾋ꺍\uf18f\ue191뒓ﾕ\uec97몙\uf59b\ued9d肟쎡蒣膥쮧얩솫\udead\udfaf\udcb1톳\ud8b5첷骹펻킽겿믁\ue3c3\ue6c5믇뫉꧋귍맏듑뷓뗕\uf8d7뗙곛ꫝ觟跡諣", num);
						num2 = 0;
						continue;
					case 1:
						text += PdfNamedAction.b("\ue783\ue985\ue587憎\ue38b\ue08d\uf58fﲑ\ue093\ue595뢗ﮙ\uef9b뺝즟횡蒣쾥\udba7誩춫躭鞯욱\uddb3\udab5\uddb7骹펻킽겿믁\ue3c3\ue6c5믇뫉꧋귍맏듑뷓뗕\uf8d7뗙곛ꫝ觟跡諣", num);
						num2 = 3;
						continue;
					default:
						num2 = 9;
						continue;
					}
					break;
				}
				case 6:
					this.tileCompVal = Hashtable.Synchronized(new Hashtable());
					num2 = 7;
					continue;
				case 7:
					goto IL_00AC;
				case 8:
					goto IL_008F;
				case 9:
					num2 = 8;
					continue;
				}
				if (this.specType != 2)
				{
					num2 = 2;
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
					num2 = 4;
					continue;
				}
				IL_0128:
				if (true)
				{
				}
				if (this.tileCompVal != null)
				{
					goto IL_016D;
				}
				num2 = 6;
			}
			IL_0061:
			throw new ApplicationException(text);
			IL_0085:
			IL_008F:
			goto IL_0061;
			IL_00AC:
			goto IL_016D;
			IL_0168:
			goto IL_0061;
			IL_016D:
			this.specValType[t][c] = 3;
			this.tileCompVal[string.Concat(new object[]
			{
				PdfNamedAction.b("\uf083", num),
				t,
				PdfNamedAction.b("\ue783", num),
				c
			})] = value_Renamed;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x000B25A8 File Offset: 0x000B15A8
		public virtual object getTileCompVal(int t, int c)
		{
			int num = 2;
			if (true)
			{
			}
			if (this.specType != 2)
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
					break;
				}
				throw new ApplicationException(PdfNamedAction.b("쥿\uee81\ue883\ue385\uef87\ueb89\ue08b꺍\ue58f\ue191\uf193뚕\uf797ﲙ벛펝쾟욡톣쪥춧囹\udcab쮭펯銱ힳ\udab5\ud9b7즹쾻", num));
			}
			return this.getSpec(t, c);
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x000B2614 File Offset: 0x000B1614
		protected internal virtual object getSpec(int t, int c)
		{
			int num = 0;
			for (;;)
			{
				IL_0043:
				if (true)
				{
				}
				byte b = this.specValType[t][c];
				int num2 = 1;
				for (;;)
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
						switch (num2)
						{
						case 0:
							goto IL_007C;
						case 1:
							switch (b)
							{
							case 0:
								goto IL_00E8;
							case 1:
								goto IL_0086;
							case 2:
								goto IL_007E;
							case 3:
								goto IL_009B;
							default:
								num2 = 0;
								continue;
							}
							break;
						case 2:
							goto IL_0099;
						}
						goto IL_0043;
					}
					IL_007C:
					num2 = 2;
				}
			}
			IL_007E:
			return this.getTileDef(t);
			IL_0086:
			return this.getCompDef(c);
			IL_0099:
			throw new ArgumentException(PdfNamedAction.b("ぽ\uef7f\uf681ꒃ\uf485\ued87\ue989\ue38b\ue98dﺏﮑ\uee93\uf395ﲗ몙\uef9b\uee9d얟송蒣튥톧\udaa9즫", num));
			IL_009B:
			return this.tileCompVal[string.Concat(new object[]
			{
				PdfNamedAction.b("\u0a7d", num),
				t,
				PdfNamedAction.b("ᵽ", num),
				c
			})];
			IL_00E8:
			return this.getDefault();
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x000B2724 File Offset: 0x000B1724
		public virtual byte getSpecValType(int t, int c)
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
			return this.specValType[t][c];
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x000B276C File Offset: 0x000B176C
		public virtual bool isCompSpecified(int c)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (this.compDef[c] == null)
					{
						num = 2;
						continue;
					}
					goto IL_0062;
				case 2:
					goto IL_0060;
				}
				if (this.compDef == null)
				{
					break;
				}
				if (true)
				{
				}
				num = 0;
			}
			return false;
			IL_0060:
			return false;
			IL_0062:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0060;
			default:
				if (false)
				{
				}
				return true;
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x000B27F8 File Offset: 0x000B17F8
		public virtual bool isTileSpecified(int t)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					goto IL_0060;
				case 3:
					if (this.tileDef[t] == null)
					{
						num = 2;
						continue;
					}
					goto IL_0062;
				}
				if (this.tileDef == null)
				{
					break;
				}
				num = 1;
			}
			IL_003C:
			if (true)
			{
			}
			return false;
			IL_0060:
			goto IL_003C;
			IL_0062:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0060;
			default:
				if (false)
				{
				}
				return true;
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x000B2884 File Offset: 0x000B1884
		public virtual bool isTileCompSpecified(int t, int c)
		{
			int num = 13;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B0;
				case 1:
					num2 = 2;
					continue;
				case 2:
					if (this.tileCompVal[string.Concat(new object[]
					{
						PdfNamedAction.b("ﾊ", num),
						t,
						PdfNamedAction.b("\ue88a", num),
						c
					})] == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B2;
				}
				if (this.tileCompVal == null)
				{
					break;
				}
				num2 = 1;
			}
			return false;
			IL_00B0:
			return false;
			IL_00B2:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00B0;
			default:
				if (false)
				{
				}
				return true;
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x000B2960 File Offset: 0x000B1960
		public static bool[] parseIdx(string word, int maxIdx)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2;
				bool[] array;
				for (;;)
				{
					int length = word.Length;
					char c = word[0];
					num2 = -1;
					int num3 = -1;
					bool flag = false;
					array = new bool[maxIdx];
					int num4 = 1;
					int num5 = 0;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							goto IL_0391;
						case 1:
							if (num4 >= length)
							{
								num5 = 5;
								continue;
							}
							c = word[num4];
							num5 = 2;
							continue;
						case 2:
							if (char.IsDigit(c))
							{
								num5 = 32;
								continue;
							}
							num5 = 40;
							continue;
						case 3:
							num5 = 26;
							continue;
						case 4:
							num5 = 10;
							continue;
						case 5:
							num5 = 22;
							continue;
						case 6:
							goto IL_0269;
						case 7:
							goto IL_0289;
						case 8:
						{
							int num6;
							if (num6 >= num2)
							{
								num5 = 7;
								continue;
							}
							array[num6] = true;
							num6++;
							num5 = 6;
							continue;
						}
						case 9:
							goto IL_01D9;
						case 10:
							if (flag)
							{
								num5 = 18;
								continue;
							}
							goto IL_049A;
						case 11:
							num5 = 38;
							continue;
						case 12:
							if (num2 == -1)
							{
								num5 = 27;
								continue;
							}
							goto IL_01BE;
						case 13:
							goto IL_0110;
						case 14:
							goto IL_038C;
						case 15:
							if (c != ',')
							{
								num5 = 11;
								continue;
							}
							goto IL_033F;
						case 16:
						{
							int num6 = num3 + 1;
							num5 = 17;
							continue;
						}
						case 17:
							goto IL_0269;
						case 18:
						{
							int num7 = num3 + 1;
							num5 = 13;
							continue;
						}
						case 19:
							if (true)
							{
							}
							goto IL_01BE;
						case 20:
							goto IL_00F9;
						case 21:
							num5 = 15;
							continue;
						case 22:
							if (num2 >= 0)
							{
								num5 = 3;
								continue;
							}
							goto IL_0176;
						case 23:
							goto IL_0391;
						case 24:
							goto IL_0110;
						case 25:
							goto IL_0426;
						case 26:
							if (num2 >= maxIdx)
							{
								num5 = 14;
								continue;
							}
							num5 = 34;
							continue;
						case 27:
							num2 = 0;
							num5 = 19;
							continue;
						case 28:
							goto IL_00F9;
						case 29:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03F9;
							default:
							{
								if (false)
								{
								}
								int num7;
								if (num7 >= num2)
								{
									num5 = 37;
									continue;
								}
								array[num7] = true;
								num7++;
								num5 = 24;
								continue;
							}
							}
							break;
						case 30:
							if (num2 >= maxIdx)
							{
								num5 = 25;
								continue;
							}
							num5 = 35;
							continue;
						case 31:
							goto IL_01D9;
						case 32:
							num5 = 12;
							continue;
						case 33:
							goto IL_0243;
						case 34:
							if (flag)
							{
								num5 = 16;
								continue;
							}
							goto IL_04D2;
						case 35:
							if (c == ',')
							{
								num5 = 4;
								continue;
							}
							flag = true;
							goto IL_03F9;
						case 36:
							if (num2 >= 0)
							{
								num5 = 39;
								continue;
							}
							goto IL_028E;
						case 37:
							goto IL_049A;
						case 38:
							if (c != '-')
							{
								num5 = 33;
								continue;
							}
							goto IL_033F;
						case 39:
							num5 = 30;
							continue;
						case 40:
							if (num2 != -1)
							{
								num5 = 21;
								continue;
							}
							goto IL_0325;
						}
						break;
						IL_00F9:
						num4++;
						num5 = 23;
						continue;
						IL_0110:
						num5 = 29;
						continue;
						IL_01BE:
						num2 = num2 * 10 + (int)(c - '0');
						num5 = 28;
						continue;
						IL_01D9:
						array[num2] = true;
						num3 = num2;
						num2 = -1;
						num5 = 20;
						continue;
						IL_0269:
						num5 = 8;
						continue;
						IL_033F:
						num5 = 36;
						continue;
						IL_0391:
						num5 = 1;
						continue;
						IL_03F9:
						num5 = 31;
						continue;
						IL_049A:
						flag = false;
						num5 = 9;
					}
				}
				IL_0176:
				throw new ArgumentException(string.Concat(new object[]
				{
					PdfNamedAction.b("욈ﺊ歷꾎ﺐ\uf592떔\ue596\uf898\uf59a煮爵膠쪢쮤쎦첨펪趬욮\udfb0鎲어횶쮸\udaba킼\udabe뗀ꛂ럄\ue7c6꧈", num),
					word,
					PdfNamedAction.b("꺈ꮊ람꾎", num),
					num2
				}));
				IL_0243:
				goto IL_0325;
				IL_0289:
				goto IL_04D2;
				IL_028E:
				throw new ArgumentException(string.Concat(new object[]
				{
					PdfNamedAction.b("욈ﺊ歷꾎ﺐ\uf592떔\ue596\uf898\uf59a煮爵膠쪢쮤쎦첨펪趬욮\udfb0鎲어횶쮸\udaba킼\udabe뗀ꛂ럄\ue7c6꧈", num),
					word,
					PdfNamedAction.b("꺈ꮊ람꾎", num),
					num2
				}));
				IL_0325:
				throw new ArgumentException(PdfNamedAction.b("쮈\uea8a\ue98c꾎\uf290ﲒﮔ\ue496\ued98\ue99a\ue89cﲞ햠쪢쪤즦覨춪슬\uddae醰쎲풴얶\ud8b8횺\ud8bc쮾꓀뇂ￄ\ue7c6", num) + word);
				IL_038C:
				goto IL_0176;
				IL_0426:
				goto IL_028E;
				IL_04D2:
				array[num2] = true;
				return array;
			}
			}
		}

		// Token: 0x0400091C RID: 2332
		public const byte SPEC_TYPE_COMP = 0;

		// Token: 0x0400091D RID: 2333
		public const byte SPEC_TYPE_TILE = 1;

		// Token: 0x0400091E RID: 2334
		public const byte SPEC_TYPE_TILE_COMP = 2;

		// Token: 0x0400091F RID: 2335
		public const byte SPEC_DEF = 0;

		// Token: 0x04000920 RID: 2336
		public const byte SPEC_COMP_DEF = 1;

		// Token: 0x04000921 RID: 2337
		public const byte SPEC_TILE_DEF = 2;

		// Token: 0x04000922 RID: 2338
		private byte \u25D9\u0088\u0099ª;

		// Token: 0x04000923 RID: 2339
		public const byte SPEC_TILE_COMP = 3;

		// Token: 0x04000924 RID: 2340
		protected internal int specType;

		// Token: 0x04000925 RID: 2341
		protected internal int nTiles;

		// Token: 0x04000926 RID: 2342
		protected internal int nComp;

		// Token: 0x04000927 RID: 2343
		protected internal byte[][] specValType;

		// Token: 0x04000928 RID: 2344
		protected internal object def;

		// Token: 0x04000929 RID: 2345
		protected internal object[] compDef;

		// Token: 0x0400092A RID: 2346
		protected internal object[] tileDef;

		// Token: 0x0400092B RID: 2347
		protected internal Hashtable tileCompVal;
	}
}

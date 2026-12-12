using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k
{
	// Token: 0x0200018C RID: 396
	public class IntegerSpec : ModuleSpec
	{
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x000C1A4C File Offset: 0x000C0A4C
		public virtual int Max
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num;
					for (;;)
					{
						num = (int)this.def;
						int num2 = 0;
						int num3 = 3;
						for (;;)
						{
							int num5;
							switch (num3)
							{
							case 0:
							{
								int num4;
								num = num4;
								num3 = 9;
								continue;
							}
							case 1:
								goto IL_005C;
							case 2:
								if (num2 >= this.nTiles)
								{
									num3 = 10;
									continue;
								}
								num5 = 0;
								num3 = 1;
								continue;
							case 3:
								goto IL_00C6;
							case 4:
							{
								int num4;
								if (num < num4)
								{
									num3 = 0;
									continue;
								}
								goto IL_0081;
							}
							case 5:
							{
								if (num5 >= this.nComp)
								{
									goto IL_006E;
								}
								int num4 = (int)this.getSpec(num2, num5);
								num3 = 4;
								continue;
							}
							case 6:
								goto IL_005C;
							case 7:
								if (true)
								{
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_006E;
								default:
									if (false)
									{
									}
									num2++;
									num3 = 8;
									continue;
								}
								break;
							case 8:
								goto IL_00C6;
							case 9:
								goto IL_0081;
							case 10:
								return num;
							}
							break;
							IL_005C:
							num3 = 5;
							continue;
							IL_006E:
							num3 = 7;
							continue;
							IL_0081:
							num5++;
							num3 = 6;
							continue;
							IL_00C6:
							num3 = 2;
						}
					}
					return num;
				}
				}
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000C1B98 File Offset: 0x000C0B98
		public virtual int Min
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num;
					for (;;)
					{
						num = (int)this.def;
						int num2 = 0;
						int num3 = 1;
						for (;;)
						{
							int num4;
							switch (num3)
							{
							case 0:
								goto IL_005C;
							case 1:
								goto IL_00CC;
							case 2:
								if (num2 >= this.nTiles)
								{
									num3 = 4;
									continue;
								}
								num4 = 0;
								num3 = 10;
								continue;
							case 3:
							{
								if (num4 >= this.nComp)
								{
									goto IL_006E;
								}
								int num5 = (int)this.getSpec(num2, num4);
								num3 = 5;
								continue;
							}
							case 4:
								return num;
							case 5:
							{
								int num5;
								if (num > num5)
								{
									num3 = 7;
									continue;
								}
								goto IL_007C;
							}
							case 6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_006E;
								default:
									if (false)
									{
									}
									num2++;
									num3 = 8;
									continue;
								}
								break;
							case 7:
							{
								int num5;
								num = num5;
								num3 = 9;
								continue;
							}
							case 8:
								goto IL_00CC;
							case 9:
								goto IL_007C;
							case 10:
								goto IL_005C;
							}
							break;
							IL_005C:
							num3 = 3;
							continue;
							IL_006E:
							num3 = 6;
							continue;
							IL_007C:
							if (true)
							{
							}
							num4++;
							num3 = 0;
							continue;
							IL_00CC:
							num3 = 2;
						}
					}
					return num;
				}
				}
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x000C1CEC File Offset: 0x000C0CEC
		public IntegerSpec(int nt, int nc, byte type)
			: base(nt, nc, type)
		{
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000C1D04 File Offset: 0x000C0D04
		public IntegerSpec(int nt, int nc, byte type, ParameterList pl, string optName)
		{
			int num = 17;
			base..ctor(nt, nc, type);
			string text = pl.getParameter(optName);
			int num4;
			if (text != null)
			{
				spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(text);
				byte b = 0;
				bool[] array = null;
				bool[] array2 = null;
				while (ᜁ.ᜃ())
				{
					string text2 = ᜁ.ᜄ();
					char c = text2[0];
					if (c != 'c')
					{
						if (c != 't')
						{
							try
							{
								int num2 = int.Parse(text2);
								goto IL_0149;
							}
							catch (FormatException)
							{
								throw new ArgumentException(PdfNamedAction.b("솎ﺐﶒ떔\ue596ﲘ\uf89a\uf29c\uf89e쾠쪢\udfa4슦춨讪\udbac캮\uddb0욲킴鞶\udfb8풺쾼龾껀돂뇄껆ꛈꗊ\uedcc\ue2ce", num) + optName + PdfNamedAction.b("떎놐", num) + text2);
							}
							goto IL_00EB;
							IL_0149:
							if (b == 0)
							{
								int num2;
								this.setDefault(num2);
							}
							else if (b == 2)
							{
								for (int i = array.Length - 1; i >= 0; i--)
								{
									if (array[i])
									{
										int num2;
										this.setTileDef(i, num2);
									}
								}
							}
							else if (b == 1)
							{
								for (int j = array2.Length - 1; j >= 0; j--)
								{
									if (array2[j])
									{
										int num2;
										this.setCompDef(j, num2);
									}
								}
							}
							else
							{
								for (int k = array.Length - 1; k >= 0; k--)
								{
									for (int l = array2.Length - 1; l >= 0; l--)
									{
										if (array[k] && array2[l])
										{
											int num2;
											this.setTileCompVal(k, l, num2);
										}
									}
								}
							}
							b = 0;
							array = null;
							array2 = null;
							continue;
						}
						array = ModuleSpec.parseIdx(text2, this.nTiles);
						if (b == 1)
						{
							b = 3;
							continue;
						}
						b = 2;
						continue;
					}
					IL_00EB:
					array2 = ModuleSpec.parseIdx(text2, this.nComp);
					if (b == 2)
					{
						b = 3;
					}
					else
					{
						b = 1;
					}
				}
				if (this.getDefault() == null)
				{
					int num3 = 0;
					for (int m = nt - 1; m >= 0; m--)
					{
						for (int n = nc - 1; n >= 0; n--)
						{
							if (this.specValType[m][n] == 0)
							{
								num3++;
							}
						}
					}
					if (num3 != 0)
					{
						text = pl.DefaultParameterList.getParameter(optName);
						try
						{
							this.setDefault(int.Parse(text));
							return;
						}
						catch (FormatException)
						{
							throw new ArgumentException(PdfNamedAction.b("솎ﺐﶒ떔\ue596ﲘ\uf89a\uf29c\uf89e쾠쪢\udfa4슦춨讪\udbac캮\uddb0욲킴鞶\udfb8풺쾼龾껀돂뇄껆ꛈꗊ\uedcc\ue2ce", num) + optName + PdfNamedAction.b("떎놐", num) + text);
						}
					}
					else
					{
						this.setDefault(this.getTileCompVal(0, 0));
						switch (this.specValType[0][0])
						{
						case 1:
							num4 = nt - 1;
							goto IL_0385;
						case 2:
						{
							for (int num5 = nc - 1; num5 >= 0; num5--)
							{
								if (this.specValType[0][num5] == 2)
								{
									this.specValType[0][num5] = 0;
								}
							}
							this.tileDef[0] = null;
							return;
						}
						case 3:
							break;
						default:
							return;
						}
					}
					this.specValType[0][0] = 0;
					this.tileCompVal[PdfNamedAction.b("ﮎꆐ\uf092ꖔ", num)] = null;
				}
				return;
			}
			text = pl.DefaultParameterList.getParameter(optName);
			try
			{
				this.setDefault(int.Parse(text));
				return;
			}
			catch (FormatException)
			{
				throw new ArgumentException(PdfNamedAction.b("솎ﺐﶒ떔\ue596ﲘ\uf89a\uf29c\uf89e쾠쪢\udfa4슦춨讪\udbac캮\uddb0욲킴鞶\udfb8풺쾼龾껀돂뇄껆ꛈꗊ\uedcc\ue2ce", num) + optName + PdfNamedAction.b("떎놐", num) + text);
			}
			IL_0202:
			this.specValType[num4][0] = 0;
			goto IL_03BB;
			IL_0385:
			if (num4 < 0)
			{
				this.compDef[0] = null;
				return;
			}
			if (this.specValType[num4][0] == 1)
			{
				goto IL_0202;
			}
			IL_03BB:
			num4--;
			goto IL_0385;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000C218C File Offset: 0x000C118C
		public virtual int getMaxInComp(int c)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num;
						default:
							if (false)
							{
							}
							goto IL_009C;
						}
						break;
					case 1:
						return num;
					case 2:
					{
						if (num2 >= this.nTiles)
						{
							num3 = 1;
							continue;
						}
						int num4 = (int)this.getSpec(num2, c);
						num3 = 4;
						continue;
					}
					case 3:
						goto IL_0032;
					case 4:
					{
						int num4;
						if (num < num4)
						{
							num3 = 5;
							continue;
						}
						goto IL_0032;
					}
					case 5:
					{
						int num4;
						num = num4;
						num3 = 3;
						continue;
					}
					case 6:
						goto IL_009C;
					}
					break;
					IL_0032:
					num2++;
					num3 = 0;
					continue;
					IL_009C:
					if (true)
					{
					}
					num3 = 2;
				}
			}
			return num;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000C2260 File Offset: 0x000C1260
		public virtual int getMinInComp(int c)
		{
			int num;
			for (;;)
			{
				num = IntegerSpec.MAX_INT;
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num > num4)
						{
							num3 = 2;
							continue;
						}
						goto IL_0036;
					}
					case 1:
						return num;
					case 2:
					{
						int num4;
						num = num4;
						num3 = 5;
						continue;
					}
					case 3:
						goto IL_00A0;
					case 4:
					{
						if (true)
						{
						}
						if (num2 >= this.nTiles)
						{
							num3 = 1;
							continue;
						}
						int num4 = (int)this.getSpec(num2, c);
						num3 = 0;
						continue;
					}
					case 5:
						goto IL_0036;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num;
						default:
							if (false)
							{
							}
							goto IL_00A0;
						}
						break;
					}
					break;
					IL_0036:
					num2++;
					num3 = 6;
					continue;
					IL_00A0:
					num3 = 4;
				}
			}
			return num;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x000C2338 File Offset: 0x000C1338
		public virtual int getMaxInTile(int t)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num2 >= this.nComp)
						{
							num3 = 4;
							continue;
						}
						int num4 = (int)this.getSpec(t, num2);
						num3 = 3;
						continue;
					}
					case 1:
						goto IL_00A4;
					case 2:
					{
						int num4;
						num = num4;
						num3 = 6;
						continue;
					}
					case 3:
					{
						if (true)
						{
						}
						int num4;
						if (num < num4)
						{
							num3 = 2;
							continue;
						}
						goto IL_0032;
					}
					case 4:
						return num;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num;
						default:
							if (false)
							{
							}
							goto IL_00A4;
						}
						break;
					case 6:
						goto IL_0032;
					}
					break;
					IL_0032:
					num2++;
					num3 = 5;
					continue;
					IL_00A4:
					num3 = 0;
				}
			}
			return num;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000C240C File Offset: 0x000C140C
		public virtual int getMinInTile(int t)
		{
			int num;
			for (;;)
			{
				num = IntegerSpec.MAX_INT;
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num;
						default:
							if (false)
							{
							}
							goto IL_00A8;
						}
						break;
					case 1:
					{
						if (num2 >= this.nComp)
						{
							num3 = 4;
							continue;
						}
						int num4 = (int)this.getSpec(t, num2);
						num3 = 2;
						continue;
					}
					case 2:
					{
						int num4;
						if (num > num4)
						{
							num3 = 6;
							continue;
						}
						goto IL_0036;
					}
					case 3:
						goto IL_00A8;
					case 4:
						return num;
					case 5:
						goto IL_0036;
					case 6:
					{
						int num4;
						num = num4;
						num3 = 5;
						continue;
					}
					}
					break;
					IL_0036:
					num2++;
					num3 = 0;
					continue;
					IL_00A8:
					num3 = 1;
				}
			}
			return num;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x000C24E4 File Offset: 0x000C14E4
		// Note: this type is marked as 'beforefieldinit'.
		static IntegerSpec()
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
			IntegerSpec.MAX_INT = int.MaxValue;
		}

		// Token: 0x04000B93 RID: 2963
		private long \u2609\u008B\u008A\u0086;

		// Token: 0x04000B94 RID: 2964
		private string \u25D9\u0097\u00A2\u00A1;

		// Token: 0x04000B95 RID: 2965
		private float[] \u25D8\u0088\u0092\u0086;

		// Token: 0x04000B96 RID: 2966
		private long[] \u2593\u008A\u0081\u0090;

		// Token: 0x04000B97 RID: 2967
		protected internal static int MAX_INT;
	}
}

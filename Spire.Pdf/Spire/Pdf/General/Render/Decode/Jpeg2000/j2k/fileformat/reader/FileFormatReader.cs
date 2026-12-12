using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.fileformat.reader
{
	// Token: 0x02000124 RID: 292
	public class FileFormatReader
	{
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x000AFFE8 File Offset: 0x000AEFE8
		public virtual long[] CodeStreamPos
		{
			get
			{
				long[] array;
				for (;;)
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							int count = this.ᜁ.Count;
							array = new long[count];
							int num = 0;
							int num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0065;
								case 1:
									goto IL_0065;
								case 2:
									return array;
								case 3:
									if (num >= count)
									{
										num2 = 2;
										continue;
									}
									array[num] = (long)((int)this.ᜁ[num]);
									num++;
									num2 = 1;
									continue;
								}
								break;
								IL_0065:
								num2 = 3;
							}
							break;
						}
						}
					}
				}
				return array;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x000B0098 File Offset: 0x000AF098
		public virtual int FirstCodeStreamPos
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
				return (int)this.ᜁ[0];
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x000B00E4 File Offset: 0x000AF0E4
		public virtual int FirstCodeStreamLength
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
				return (int)this.ᜂ[0];
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x000B0130 File Offset: 0x000AF130
		public FileFormatReader(RandomAccessIO in_Renamed)
		{
			this.ᜀ = in_Renamed;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x000B014C File Offset: 0x000AF14C
		public virtual void readFileFormat()
		{
			int num = 1;
			switch (0)
			{
			default:
				for (;;)
				{
					long num2 = 0L;
					bool flag = false;
					bool flag2 = false;
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (this.ᜁ.Count == 0)
							{
								num3 = 1;
								continue;
							}
							return;
						case 1:
							goto IL_007E;
						case 2:
							for (;;)
							{
								try
								{
									num3 = 24;
									for (;;)
									{
										int num5;
										short num6;
										switch (num3)
										{
										case 0:
											goto IL_01DB;
										case 1:
											goto IL_05B6;
										case 2:
											goto IL_03FB;
										case 3:
											goto IL_05B6;
										case 4:
										{
											int num4;
											if (num4 == 1)
											{
												num3 = 48;
												continue;
											}
											num2 = 0L;
											num3 = 28;
											continue;
										}
										case 5:
										{
											int num4;
											int pos;
											if (pos + num4 == this.ᜀ.length())
											{
												num3 = 29;
												continue;
											}
											goto IL_025C;
										}
										case 6:
											num3 = 54;
											continue;
										case 7:
											goto IL_05B6;
										case 8:
										{
											if (num5 != 1920099697)
											{
												num3 = 12;
												continue;
											}
											int num4;
											this.readReaderRequirementsBox(num4);
											num3 = 1;
											continue;
										}
										case 9:
											goto IL_073D;
										case 10:
											goto IL_02A3;
										case 11:
											if (num5 <= 1969843814)
											{
												num3 = 16;
												continue;
											}
											num3 = 22;
											continue;
										case 12:
											num3 = 21;
											continue;
										case 13:
											num3 = 9;
											continue;
										case 14:
											if (num5 <= 1785737832)
											{
												num3 = 58;
												continue;
											}
											num3 = 11;
											continue;
										case 15:
											num3 = 37;
											continue;
										case 16:
											num3 = 8;
											continue;
										case 17:
										{
											if (num5 != 1685074537)
											{
												num3 = 15;
												continue;
											}
											int num4;
											this.readIntPropertyBox(num4);
											num3 = 43;
											continue;
										}
										case 18:
											if (!this.readFileTypeBox())
											{
												num3 = 0;
												continue;
											}
											goto IL_02A3;
										case 19:
											goto IL_05B6;
										case 20:
										{
											if (!flag)
											{
												num3 = 2;
												continue;
											}
											int num4;
											int pos;
											this.readContiguousCodeStreamBox((long)pos, num4, num2);
											num3 = 3;
											continue;
										}
										case 21:
										{
											if (num5 != 1969843814)
											{
												num3 = 36;
												continue;
											}
											int num4;
											this.readUUIDInfoBox(num4);
											num3 = 31;
											continue;
										}
										case 22:
										{
											if (num5 != 1970628964)
											{
												num3 = 30;
												continue;
											}
											int num4;
											this.readUUIDBox(num4);
											num3 = 56;
											continue;
										}
										case 23:
											goto IL_025C;
										case 25:
											if (num5 != 1785737832)
											{
												num3 = 42;
												continue;
											}
											num3 = 51;
											continue;
										case 26:
											goto IL_01FC;
										case 27:
											if (!flag2)
											{
												num3 = 53;
												continue;
											}
											goto IL_02A3;
										case 28:
											goto IL_0472;
										case 29:
											flag2 = true;
											num3 = 23;
											continue;
										case 30:
											num3 = 57;
											continue;
										case 31:
											goto IL_05B6;
										case 32:
											goto IL_05B6;
										case 33:
											goto IL_01FC;
										case 34:
											goto IL_0472;
										case 35:
											num3 = 33;
											continue;
										case 36:
											num3 = 26;
											continue;
										case 37:
											if (num5 != 1785737827)
											{
												num3 = 39;
												continue;
											}
											num3 = 20;
											continue;
										case 38:
											goto IL_01FC;
										case 39:
											num3 = 25;
											continue;
										case 40:
											if (num6 != -177)
											{
												num3 = 50;
												continue;
											}
											this.JP2FFUsed = false;
											this.ᜀ.seek(0);
											num3 = 46;
											continue;
										case 41:
											num3 = 47;
											continue;
										case 42:
											num3 = 38;
											continue;
										case 43:
											goto IL_05B6;
										case 44:
											goto IL_0703;
										case 45:
										{
											int num4;
											if (num4 == 0)
											{
												num3 = 52;
												continue;
											}
											num3 = 4;
											continue;
										}
										case 46:
											goto IL_06CE;
										case 47:
											if (this.ᜀ.readInt() != 218793738)
											{
												num3 = 55;
												continue;
											}
											this.JP2FFUsed = true;
											num3 = 18;
											continue;
										case 48:
											goto IL_0369;
										case 49:
										{
											if (flag2)
											{
												num3 = 13;
												continue;
											}
											int pos = this.ᜀ.Pos;
											int num4 = this.ᜀ.readInt();
											num3 = 5;
											continue;
										}
										case 50:
											goto IL_0628;
										case 51:
										{
											if (flag)
											{
												num3 = 44;
												continue;
											}
											int num4;
											int pos;
											this.readJP2HeaderBox((long)pos, num4, num2);
											flag = true;
											num3 = 32;
											continue;
										}
										case 52:
										{
											flag2 = true;
											int num4 = this.ᜀ.length() - this.ᜀ.Pos;
											num3 = 34;
											continue;
										}
										case 53:
										{
											int num4;
											int pos;
											this.ᜀ.seek(pos + num4);
											num3 = 10;
											continue;
										}
										case 54:
											if (this.ᜀ.readInt() == 1783636000)
											{
												num3 = 41;
												continue;
											}
											goto IL_05EB;
										case 55:
											goto IL_05EB;
										case 56:
											goto IL_05B6;
										case 57:
										{
											if (num5 != 2020437024)
											{
												num3 = 35;
												continue;
											}
											int num4;
											this.readXMLBox(num4);
											num3 = 19;
											continue;
										}
										case 58:
											num3 = 17;
											continue;
										}
										if (this.ᜀ.readInt() == 12)
										{
											num3 = 6;
											continue;
										}
										goto IL_05EB;
										IL_01FC:
										int num7;
										FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("⩾\uef80\ue882\ueb84\ue886ﺈ\ue58a권\ued8eﺐ\ueb92뢔\ue396\ue098\ueb9a\uf89cꖞ膠鎢\udda4", num) + Convert.ToString(num7, 16));
										num3 = 7;
										continue;
										IL_025C:
										num7 = this.ᜀ.readInt();
										num3 = 45;
										continue;
										IL_02A3:
										num3 = 49;
										continue;
										IL_0472:
										num5 = num7;
										num3 = 14;
										continue;
										IL_05B6:
										num3 = 27;
										continue;
										IL_05EB:
										this.ᜀ.seek(0);
										num6 = this.ᜀ.readShort();
										num3 = 40;
									}
									IL_01DB:
									throw new ApplicationException(PdfNamedAction.b("㙾\uef80\uf582\ue484\ueb86\ue088\uef8a권얎손ꆒ떔\uf196\uf098\uf79a\uf89cꖞ膠\ue5a2첤쮦첨讪怜횮솰횲閴햶횸쎺鶼튾\ua8c0냂뛄껆ꟈ곊", num));
									IL_0369:
									num2 = this.ᜀ.readLong();
									throw new IOException(PdfNamedAction.b("㥾\ue880\uef82\ue084Ꞇﶈ\ue48a\ue28c꾎\ufd90ﲒﮔ\uf096래", num));
									IL_03FB:
									throw new ApplicationException(PdfNamedAction.b("㙾\uef80\uf582\ue484\ueb86\ue088\uef8a권얎손ꆒ떔\uf196\uf098\uf79a\uf89cꖞ膠\ue9a2\uf5a4閦\ue1a8캪첬쮮풰솲閴햶횸쎺鶼톾껀럂\ue5c4ꇆꛈ뻊ꏌꯎ\uf1d0뇒냔뇖뛘\ua9da룜\uffdeꋠ賢诤鏦胨質飬胮蓰胲헴银雸鿺飼賾甀焂怄昆搈⬊漌怎椐㌒", num));
									IL_0628:
									throw new ApplicationException(PdfNamedAction.b("㥾\ue880\uef82\ue084Ꞇ\ue088\uf88a권\ue18e\uf490朗\ue194ﾖﲘ\ue99a붜\ue99e삠쾢첤쎦覨\ue1aaﶬ鶮醰햲\udcb4\udbb6\udcb8鮺펼킾돀\ue3c2도ꛆꗈꋊ꧌\uefce鯐菒郔郖律\ue9da\ueddc\uefde퇠쏢蛤裦跨軪黬鯮菰雲铴髶", num));
									IL_06CE:
									return;
									IL_0703:
									throw new ApplicationException(PdfNamedAction.b("㙾\uef80\uf582\ue484\ueb86\ue088\uef8a권얎손ꆒ떔\uf196\uf098\uf79a\uf89cꖞ膠\ueea2키쮦\udda8슪\uddac쎮풰鎲ﾴ\ue7b6许\uf3ba\ud8bc\udebeꗀꛂ럄\ue7c6ꯈ\ua4ca뗌\uaaceꋐ\uf3d2돔룖곘뗚맜", num));
									IL_073D:
									goto IL_0040;
								}
								catch (EndOfStreamException)
								{
									throw new ApplicationException(PdfNamedAction.b("㩾캀얂ꖄ\uf586\uec88\uea8a\uee8c\ue78e\uf490\uf792떔\uf596ﲘﶚ\uf29c\ued9e쒠莢쎤캦잨쾪쒬솮횰鎲\uf6b4\ud8b6ힸ쾺풼\ud8be듀곂냄듆\ue9c8裊ꋌꯎ듐ꃒꇔꗖ볘뫚냜\uffdeꏠ賢鷤", num));
								}
								goto IL_0757;
								IL_0040:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_0056;
								}
							}
							IL_0056:
							if (false)
							{
							}
							num3 = 0;
							continue;
						}
						break;
					}
				}
				IL_007E:
				IL_0757:
				if (true)
				{
				}
				throw new ApplicationException(PdfNamedAction.b("㙾\uef80\uf582\ue484\ueb86\ue088\uef8a권얎손ꆒ떔\uf196\uf098\uf79a\uf89cꖞ膠\ue0a2쪤즦\udda8슪쪬\udaae\udeb0욲운鞶\udab8풺\ud9bc\udabe닀럂럄ꋆ\ua8c8ꛊ\uedcc귎뻐ꯒ\uf5d4뫖냘\ua8da껜뛞迠蓢", num));
			}
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x000B08E8 File Offset: 0x000AF8E8
		public virtual bool readFileTypeBox()
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = false;
					int pos = this.ᜀ.Pos;
					int num2 = this.ᜀ.readInt();
					int num3 = 0;
					for (;;)
					{
						int num5;
						switch (num3)
						{
						case 0:
							if (num2 == 0)
							{
								num3 = 8;
								continue;
							}
							num3 = 13;
							continue;
						case 1:
							return false;
						case 2:
							return false;
						case 3:
							if (this.ᜀ.readInt() == 1785737760)
							{
								num3 = 10;
								continue;
							}
							goto IL_009A;
						case 4:
							goto IL_009A;
						case 5:
							goto IL_0208;
						case 6:
							goto IL_017D;
						case 7:
						{
							if (num2 == 1)
							{
								num3 = 5;
								continue;
							}
							this.ᜀ.readInt();
							this.ᜀ.readInt();
							int num4 = (num2 - 16) / 4;
							num5 = num4;
							num3 = 11;
							continue;
						}
						case 8:
							goto IL_0095;
						case 9:
							if (!flag)
							{
								num3 = 2;
								continue;
							}
							return true;
						case 10:
							if (true)
							{
							}
							flag = true;
							num3 = 4;
							continue;
						case 11:
							goto IL_017D;
						case 12:
							if (num5 <= 0)
							{
								num3 = 14;
								continue;
							}
							num3 = 3;
							continue;
						case 13:
							if (this.ᜀ.readInt() != 1718909296)
							{
								num3 = 1;
								continue;
							}
							num3 = 7;
							continue;
						case 14:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009E;
							default:
								if (false)
								{
								}
								num3 = 9;
								continue;
							}
							break;
						}
						break;
						IL_009E:
						num3 = 6;
						continue;
						IL_009A:
						num5--;
						goto IL_009E;
						IL_017D:
						num3 = 12;
					}
				}
				IL_0095:
				throw new ApplicationException(PdfNamedAction.b("\udf84\ue286ﮈ\ue48aꂌ\ue38e\uf490ﶒ\uf294\ue396\uf198뮚\uf29c咽膠\uf3a2\ud7a4좦쾨슪솬쪮醰\uf1b2\udab4쾶", num));
				IL_0208:
				this.ᜀ.readLong();
				throw new IOException(PdfNamedAction.b("쎄\uee86\ue588\uee8a권ﮎﺐﲒ떔ﮖ\uf698\uf59a煮놞", num));
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x000B0B04 File Offset: 0x000AFB04
		public virtual bool readJP2HeaderBox(long pos, int length, long longLength)
		{
			int num = 12;
			if (length == 0)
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
					break;
				}
				throw new ApplicationException(PdfNamedAction.b("킉\ue98bﲍﾏ뾑\uf893\uf395\uf697ﶙ\ue89b\uf69d肟춡슣蚥\ue2a7睊麫\ue6ad햯펱킳펵쪷骹ﺻ톽뢿", num));
			}
			return true;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x000B0B64 File Offset: 0x000AFB64
		public virtual bool readContiguousCodeStreamBox(long pos, int length, long longLength)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C0:
				this.ᜂ = ArrayList.Synchronized(new ArrayList(10));
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_003C;
			}
			int pos2;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					goto IL_00C0;
				case 1:
					goto IL_0086;
				case 2:
					if (this.ᜂ == null)
					{
						num = 0;
						continue;
					}
					goto IL_00E1;
				case 3:
					if (this.ᜁ == null)
					{
						num = 4;
						continue;
					}
					goto IL_0088;
				case 4:
					this.ᜁ = ArrayList.Synchronized(new ArrayList(10));
					num = 5;
					continue;
				case 5:
					goto IL_0088;
				}
				goto IL_003C;
				IL_0088:
				if (true)
				{
				}
				this.ᜁ.Add(pos2);
				num = 2;
			}
			IL_0086:
			IL_00E1:
			this.ᜂ.Add(length);
			return true;
			IL_003C:
			pos2 = this.ᜀ.Pos;
			num = 3;
			goto IL_001E;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x000B0C68 File Offset: 0x000AFC68
		public virtual void readIntPropertyBox(int length)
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

		// Token: 0x0600099A RID: 2458 RVA: 0x000B0CA4 File Offset: 0x000AFCA4
		public virtual void readXMLBox(int length)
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
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000B0CE0 File Offset: 0x000AFCE0
		public virtual void readUUIDBox(int length)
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
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x000B0D1C File Offset: 0x000AFD1C
		public virtual void readUUIDInfoBox(int length)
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

		// Token: 0x0600099D RID: 2461 RVA: 0x000B0D58 File Offset: 0x000AFD58
		public virtual void readReaderRequirementsBox(int length)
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

		// Token: 0x040008CE RID: 2254
		private RandomAccessIO ᜀ;

		// Token: 0x040008CF RID: 2255
		private int[] \u25D8\u007F\u00A1\u00A1;

		// Token: 0x040008D0 RID: 2256
		private string[] \u2609\u00A0\u0090\u0094;

		// Token: 0x040008D1 RID: 2257
		private string[] \u25D9\u00AF\u0091\u009E;

		// Token: 0x040008D2 RID: 2258
		private ArrayList ᜁ;

		// Token: 0x040008D3 RID: 2259
		private float[] \u2460\u0090\u0092\u0097;

		// Token: 0x040008D4 RID: 2260
		private ArrayList ᜂ;

		// Token: 0x040008D5 RID: 2261
		private int[] \u25D9\u00A5\u009C\u00A4;

		// Token: 0x040008D6 RID: 2262
		public bool JP2FFUsed;
	}
}

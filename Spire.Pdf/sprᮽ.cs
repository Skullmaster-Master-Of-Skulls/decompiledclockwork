using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020007A0 RID: 1952
internal class sprᮽ
{
	// Token: 0x06003B3E RID: 15166 RVA: 0x00301214 File Offset: 0x00300214
	public static void ᜀ(spr\u17D6 A_0, byte[] A_1, byte[] A_2, byte[] A_3, spr\u24AA A_4)
	{
		int num = 15;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				MemoryStream memoryStream = new MemoryStream(A_1);
				try
				{
					MemoryStream memoryStream2 = new MemoryStream(A_2);
					try
					{
						MemoryStream memoryStream3 = new MemoryStream(A_3);
						try
						{
							spr\u25CD spr_u25CD = new spr\u25CD(memoryStream);
							spr\u25CD spr_u25CD2 = new spr\u25CD(memoryStream2);
							spr\u25CD spr_u25CD3 = new spr\u25CD(memoryStream3);
							MemoryStream memoryStream4 = new MemoryStream();
							try
							{
								for (;;)
								{
									spr\u24E2 spr_u24E = new spr\u24E2(memoryStream4);
									sprᾳ sprᾳ = new sprᾳ();
									int num2 = 6;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_00DE;
										case 1:
										{
											spr\u1778 spr_u;
											spr_u.ᜀ(spr_u24E);
											num2 = 4;
											continue;
										}
										case 2:
											goto IL_019F;
										case 3:
										{
											spr\u1778 spr_u;
											if (!spr_u.ᜂ())
											{
												num2 = 1;
												continue;
											}
											goto IL_0106;
										}
										case 4:
											goto IL_0106;
										case 5:
										{
											if (memoryStream.Position >= memoryStream.Length)
											{
												num2 = 7;
												continue;
											}
											sprᾳ.ᜂ().ᜂ((int)memoryStream4.Position);
											spr\u1778 spr_u = sprᮽ.ᜃ(spr_u25CD3, spr_u25CD2, spr_u25CD);
											num2 = 3;
											continue;
										}
										case 6:
											goto IL_00DE;
										case 7:
											sprᾳ.ᜂ().ᜂ((int)memoryStream4.Position);
											sprᾳ.ᜀ();
											A_4.ᜀ(sprᾳ.ᜁ());
											A_0.ᜀ(PdfNamedAction.b("\uea8c\ue38e\ue890\uf592", num), memoryStream4.ToArray());
											A_0.ᜀ(PdfNamedAction.b("\ue18c\ue08e\uf290\uf292", num), sprᾳ.ᜃ());
											num2 = 2;
											continue;
										}
										break;
										IL_00DE:
										num2 = 5;
										continue;
										IL_0106:
										spr\u1CC6.ᜁ(memoryStream4, 4);
										num2 = 0;
									}
								}
								IL_019F:;
							}
							finally
							{
								int num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01DE;
									case 1:
										((IDisposable)memoryStream4).Dispose();
										num2 = 0;
										continue;
									}
									if (memoryStream4 == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_01DE:;
							}
						}
						finally
						{
							int num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_021E;
								case 2:
									((IDisposable)memoryStream3).Dispose();
									num2 = 0;
									continue;
								}
								if (memoryStream3 == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_021E:;
						}
						if (true)
						{
						}
					}
					finally
					{
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0266;
							case 1:
								((IDisposable)memoryStream2).Dispose();
								num2 = 0;
								continue;
							}
							if (memoryStream2 == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_0266:;
					}
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_02A6;
						case 1:
							((IDisposable)memoryStream).Dispose();
							num2 = 0;
							continue;
						}
						if (memoryStream == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_02A6:;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_02BF;
				}
				break;
			}
			}
		}
		IL_02BF:
		if (false)
		{
		}
	}

	// Token: 0x06003B3F RID: 15167 RVA: 0x0030154C File Offset: 0x0030054C
	private static spr\u1778 ᜃ(spr\u25CD A_0, spr\u25CD A_1, spr\u25CD A_2)
	{
		for (;;)
		{
			IL_0018:
			short num = A_2.ᜅ();
			A_2.ᜂ().Position -= 2L;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < 0)
					{
						num2 = 1;
						continue;
					}
					num2 = 3;
					continue;
				case 1:
					num2 = 2;
					continue;
				case 2:
					goto IL_0063;
				case 3:
					goto IL_0051;
				}
				goto IL_0018;
			}
			IL_0063:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0079;
			}
		}
		IL_0051:
		return sprᮽ.ᜁ(A_2, A_1, A_0);
		IL_0079:
		if (true)
		{
		}
		if (false)
		{
		}
		return sprᮽ.ᜂ(A_2, A_1, A_0);
	}

	// Token: 0x06003B40 RID: 15168 RVA: 0x003015F8 File Offset: 0x003005F8
	private static spr\u1778 ᜂ(spr\u25CD A_0, spr\u25CD A_1, spr\u25CD A_2)
	{
		spr\u206D spr_u206D;
		for (;;)
		{
			IL_0014:
			short num = A_0.ᜅ();
			spr_u206D = new spr\u206D();
			spr_u206D.ᜀ = num;
			spr_u206D.ᜂ = A_0.ᜅ();
			spr_u206D.ᜄ = A_0.ᜅ();
			spr_u206D.ᜁ = A_0.ᜅ();
			spr_u206D.ᜃ = A_0.ᜅ();
			spr_u206D.ᜁ(A_0);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					spr_u206D.ᜆ = sprᮽ.ᜀ(A_0, A_1, A_2);
					num2 = 2;
					continue;
				case 1:
					if (spr_u206D.ᜈ)
					{
						num2 = 0;
						continue;
					}
					goto IL_009C;
				case 2:
					goto IL_0092;
				}
				goto IL_0014;
			}
			IL_009C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_00B2;
			}
			IL_0092:
			if (true)
			{
			}
			goto IL_009C;
		}
		IL_00B2:
		if (false)
		{
		}
		return spr_u206D;
	}

	// Token: 0x06003B41 RID: 15169 RVA: 0x003016C8 File Offset: 0x003006C8
	private static spr\u1778 ᜁ(spr\u25CD A_0, spr\u25CD A_1, spr\u25CD A_2)
	{
		switch (0)
		{
		default:
		{
			sprᩎ sprᩎ;
			for (;;)
			{
				short num = A_0.ᜅ();
				sprᩎ = new sprᩎ();
				bool flag = num == short.MaxValue;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= (int)sprᩎ.ᜀ)
						{
							num2 = 9;
							continue;
						}
						int num4;
						num4 += (int)sprᮽ.ᜁ(A_0);
						spr\u2450 spr_u;
						spr_u.ᜂ(num4);
						num3++;
						num2 = 14;
						continue;
					}
					case 1:
						if (!flag)
						{
							num2 = 5;
							continue;
						}
						goto IL_01C2;
					case 2:
						goto IL_009C;
					case 3:
						return sprᩎ;
					case 4:
						goto IL_0295;
					case 5:
						sprᩎ.ᜁ();
						num2 = 13;
						continue;
					case 6:
						if (true)
						{
						}
						if (sprᩎ.ᜀ > 0)
						{
							num2 = 15;
							continue;
						}
						return sprᩎ;
					case 7:
						if (flag)
						{
							num2 = 17;
							continue;
						}
						sprᩎ.ᜀ = num;
						num2 = 11;
						continue;
					case 8:
						num2 = 1;
						continue;
					case 9:
					{
						int num4;
						int num5 = num4 + 1;
						byte[] array = A_0.ᜁ(num5);
						sprᩎ.ᜇ = new sprᯕ[num5];
						int num6 = 0;
						int num7 = 0;
						int num8 = 0;
						num2 = 10;
						continue;
					}
					case 10:
						goto IL_009C;
					case 11:
						goto IL_00F6;
					case 12:
						goto IL_00F6;
					case 13:
						goto IL_01C2;
					case 14:
						goto IL_0295;
					case 15:
					{
						spr\u2450 spr_u = new spr\u2450((int)sprᩎ.ᜀ);
						int num4 = 0;
						int num3 = 0;
						num2 = 4;
						continue;
					}
					case 16:
					{
						int num5;
						int num8;
						if (num8 >= num5)
						{
							goto IL_00B1;
						}
						byte[] array;
						sprᴒ sprᴒ = sprᴒ.ᜀ(A_0, array[num8]);
						int num6;
						num6 += (int)sprᴒ.ᜁ;
						int num7;
						num7 += (int)sprᴒ.ᜂ;
						spr\u2450 spr_u;
						sprᯕ sprᯕ = new sprᯕ((int)sprᴒ.ᜁ, (int)sprᴒ.ᜂ, num6, num7, sprᴒ.ᜀ, spr_u.ᜄ(num8));
						sprᩎ.ᜇ[num8] = sprᯕ;
						num8++;
						num2 = 2;
						continue;
					}
					case 17:
						sprᩎ.ᜀ = A_0.ᜅ();
						sprᩎ.ᜂ = A_0.ᜅ();
						sprᩎ.ᜄ = A_0.ᜅ();
						sprᩎ.ᜁ = A_0.ᜅ();
						sprᩎ.ᜃ = A_0.ᜅ();
						num2 = 12;
						continue;
					}
					break;
					IL_009C:
					num2 = 16;
					continue;
					IL_00B1:
					num2 = 8;
					continue;
					IL_01C2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B1;
					default:
						if (false)
						{
						}
						sprᩎ.ᜆ = sprᮽ.ᜀ(A_0, A_1, A_2);
						num2 = 3;
						continue;
					}
					IL_00F6:
					num2 = 6;
					continue;
					IL_0295:
					num2 = 0;
				}
			}
			return sprᩎ;
		}
		}
	}

	// Token: 0x06003B42 RID: 15170 RVA: 0x003019B8 File Offset: 0x003009B8
	private static byte[] ᜀ(spr\u25CD A_0, spr\u25CD A_1, spr\u25CD A_2)
	{
		byte[] array3;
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
			switch (0)
			{
			default:
			{
				ushort num = sprᮽ.ᜁ(A_0);
				ushort num2 = sprᮽ.ᜁ(A_0);
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					spr\u24E2 spr_u24E = new spr\u24E2(memoryStream);
					short[] array = sprᮽ.ᜀ(A_1, num);
					spr\u22A7.ᜀ(spr_u24E, array);
					byte[] array2 = A_2.ᜁ((int)num2);
					spr_u24E.ᜀ(array2, 0, array2.Length);
					array3 = memoryStream.ToArray();
				}
				finally
				{
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							((IDisposable)memoryStream).Dispose();
							num3 = 1;
							continue;
						case 1:
							goto IL_00C5;
						}
						if (memoryStream == null)
						{
							break;
						}
						num3 = 0;
					}
					IL_00C5:;
				}
				break;
			}
			}
			break;
		}
		return array3;
	}

	// Token: 0x06003B43 RID: 15171 RVA: 0x00301AA0 File Offset: 0x00300AA0
	private static short[] ᜀ(spr\u25CD A_0, ushort A_1)
	{
		switch (0)
		{
		default:
		{
			short[] array;
			for (;;)
			{
				array = new short[(int)A_1];
				int num = 0;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00F1;
					case 1:
					{
						short num3;
						if (num3 == 251)
						{
							if (true)
							{
							}
							num2 = 5;
							continue;
						}
						num2 = 4;
						continue;
					}
					case 2:
						return array;
					case 3:
					{
						short num4 = array[num - 2];
						array[num++] = num4;
						array[num++] = sprᮽ.ᜀ(A_0);
						array[num++] = num4;
						array[num++] = sprᮽ.ᜀ(A_0);
						array[num++] = num4;
						num2 = 0;
						continue;
					}
					case 4:
					{
						short num3;
						if (num3 == 252)
						{
							num2 = 3;
							continue;
						}
						A_0.ᜂ().Position -= 1L;
						array[num++] = sprᮽ.ᜀ(A_0);
						num2 = 6;
						continue;
					}
					case 5:
					{
						short num5 = array[num - 2];
						array[num++] = num5;
						array[num++] = sprᮽ.ᜀ(A_0);
						array[num++] = num5;
						num2 = 7;
						continue;
					}
					case 6:
						goto IL_00F1;
					case 7:
						goto IL_00F1;
					case 8:
						if (num >= (int)A_1)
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
						{
							if (false)
							{
							}
							short num3 = A_0.ᜃ();
							num2 = 1;
							continue;
						}
						}
						break;
					case 9:
						goto IL_00F1;
					}
					break;
					IL_00F1:
					num2 = 8;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06003B44 RID: 15172 RVA: 0x00301C4C File Offset: 0x00300C4C
	private static ushort ᜁ(spr\u25CD A_0)
	{
		short num;
		for (;;)
		{
			num = A_0.ᜃ();
			short num2 = num;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0083;
			default:
			{
				if (false)
				{
				}
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch (num2)
						{
						case 253:
							goto IL_0083;
						case 254:
							goto IL_0097;
						case 255:
							goto IL_0075;
						default:
							num3 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0095;
					case 2:
						num3 = 1;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		IL_0075:
		return (ushort)(A_0.ᜃ() + 253);
		IL_0083:
		return A_0.ᜆ();
		IL_0095:
		return (ushort)num;
		IL_0097:
		return (ushort)(A_0.ᜃ() + 506);
	}

	// Token: 0x06003B45 RID: 15173 RVA: 0x00301D00 File Offset: 0x00300D00
	private static short ᜀ(spr\u25CD A_0)
	{
		switch (0)
		{
		default:
		{
			short num3;
			for (;;)
			{
				short num = A_0.ᜃ();
				int num2 = 8;
				for (;;)
				{
					short num4;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_0127;
					case 1:
						num2 = 11;
						continue;
					case 2:
						return num3;
					case 3:
						num3 = A_0.ᜅ();
						num2 = 9;
						continue;
					case 4:
						goto IL_019D;
					case 5:
						goto IL_0197;
					case 6:
						goto IL_008D;
					case 7:
						if (num != 255)
						{
							num2 = 10;
							continue;
						}
						num2 = 16;
						continue;
					case 8:
						if (num == 253)
						{
							num2 = 3;
							continue;
						}
						num4 = 1;
						num2 = 14;
						continue;
					case 9:
						return num3;
					case 10:
						if (true)
						{
						}
						num2 = 5;
						continue;
					case 11:
						if (num == 254)
						{
							num2 = 6;
							continue;
						}
						num3 = num;
						num2 = 0;
						continue;
					case 12:
						goto IL_0127;
					case 13:
						num4 = -1;
						num = A_0.ᜃ();
						num2 = 4;
						continue;
					case 14:
						if (num == 250)
						{
							num2 = 13;
							continue;
						}
						goto IL_019D;
					case 15:
						if (num == 255)
						{
							goto IL_008D;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0197;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 16:
						num5 = 1;
						goto IL_010B;
					}
					break;
					IL_008D:
					short num6 = A_0.ᜃ();
					num2 = 7;
					continue;
					IL_010B:
					int num7 = num5;
					num3 = (short)((int)num6 + 250 * num7);
					num2 = 12;
					continue;
					IL_0197:
					num5 = 2;
					goto IL_010B;
					IL_0127:
					num3 *= num4;
					num2 = 2;
					continue;
					IL_019D:
					num2 = 15;
				}
			}
			return num3;
		}
		}
	}
}

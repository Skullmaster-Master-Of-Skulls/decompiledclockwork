using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Fonts.EmbeddedOpenType.LzComp;

// Token: 0x02000821 RID: 2081
internal class sprᮼ
{
	// Token: 0x06003F54 RID: 16212 RVA: 0x0032EA3C File Offset: 0x0032DA3C
	public static byte[] ᜀ(byte[] A_0)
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
		return sprᮼ.ᜀ(A_0, LzCompVersion.Version0);
	}

	// Token: 0x06003F55 RID: 16213 RVA: 0x0032EA80 File Offset: 0x0032DA80
	private static byte[] ᜀ(byte[] A_0, LzCompVersion A_1)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num2)
				{
				case 0:
					if (A_0.Length == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0167;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_016E;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_019C;
				case 3:
					try
					{
						byte[] array;
						for (;;)
						{
							spr\u24C4 spr_u24C = new spr\u24C4(memoryStream, true);
							bool flag = false;
							num2 = 3;
							for (;;)
							{
								byte[] array2;
								switch (num2)
								{
								case 0:
									goto IL_0124;
								case 1:
									goto IL_00CD;
								case 2:
									if (flag)
									{
										num2 = 4;
										continue;
									}
									array = array2;
									num2 = 0;
									continue;
								case 3:
									if (A_1 == LzCompVersion.Version0)
									{
										num2 = 5;
										continue;
									}
									goto IL_00D2;
								case 4:
									array = sprῬ.ᜀ(array2);
									num2 = 1;
									continue;
								case 5:
									flag = spr_u24C.ᜂ();
									num2 = 6;
									continue;
								case 6:
									goto IL_00D2;
								}
								break;
								IL_00D2:
								int num3 = (int)spr_u24C.ᜀ(24);
								array2 = sprᮼ.ᜀ(spr_u24C, num3);
								num2 = 2;
							}
						}
						IL_00CD:
						IL_0124:
						return array;
					}
					finally
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_0164;
							case 2:
								((IDisposable)memoryStream).Dispose();
								num2 = 1;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_0164:;
					}
					goto IL_0167;
				case 4:
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				if (A_0 != null)
				{
					num2 = 4;
					continue;
				}
				break;
				IL_016E:
				num2 = 3;
				continue;
				IL_0167:
				memoryStream = new MemoryStream(A_0);
				goto IL_016E;
			}
			IL_019C:
			throw new ArgumentNullException(PdfNamedAction.b("\uf590\uf292\ue194\uf696", num));
		}
		}
	}

	// Token: 0x06003F56 RID: 16214 RVA: 0x0032EC5C File Offset: 0x0032DC5C
	private static byte[] ᜀ(spr\u24C4 A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 0;
				for (;;)
				{
					MemoryStream memoryStream;
					switch (num)
					{
					case 1:
						goto IL_0045;
					case 2:
						try
						{
							byte[] array;
							for (;;)
							{
								spr\u20C2 spr_u20C = new spr\u20C2(A_1);
								num = 0;
								for (;;)
								{
									int num3;
									int num4;
									switch (num)
									{
									case 0:
										goto IL_010B;
									case 1:
										goto IL_010B;
									case 2:
									{
										int num2;
										if (num2 == spr_u20C.ᜆ())
										{
											num = 12;
											continue;
										}
										num = 19;
										continue;
									}
									case 3:
										goto IL_010B;
									case 4:
										goto IL_010B;
									case 5:
									{
										byte b = sprᮼ.ᜀ(spr_u20C, memoryStream, 6);
										memoryStream.WriteByte(b);
										num = 6;
										continue;
									}
									case 6:
										goto IL_010B;
									case 7:
									{
										int num2;
										memoryStream.WriteByte((byte)num2);
										num = 1;
										continue;
									}
									case 8:
										goto IL_0181;
									case 9:
									{
										byte b2 = sprᮼ.ᜀ(spr_u20C, memoryStream, 4);
										memoryStream.WriteByte(b2);
										num = 3;
										continue;
									}
									case 10:
										goto IL_029B;
									case 11:
										array = memoryStream.ToArray();
										num = 10;
										continue;
									case 12:
									{
										byte b3 = sprᮼ.ᜀ(spr_u20C, memoryStream, 2);
										memoryStream.WriteByte(b3);
										num = 4;
										continue;
									}
									case 13:
									{
										int num2;
										if (num2 == spr_u20C.ᜋ())
										{
											num = 5;
											continue;
										}
										num3 = sprᮼ.ᜁ(spr_u20C, A_0, num2);
										num4 = sprᮼ.ᜀ(spr_u20C, A_0, num2);
										num = 15;
										continue;
									}
									case 14:
									{
										if (memoryStream.Position >= (long)A_1)
										{
											num = 11;
											continue;
										}
										int num2 = spr_u20C.ᜅ().ᜀ(A_0);
										num = 16;
										continue;
									}
									case 15:
										if (num4 >= 512)
										{
											num = 17;
											continue;
										}
										goto IL_0181;
									case 16:
									{
										int num2;
										if (num2 < 256)
										{
											num = 7;
											continue;
										}
										num = 2;
										continue;
									}
									case 17:
										num3++;
										num = 8;
										continue;
									case 18:
										goto IL_010B;
									case 19:
									{
										int num2;
										if (num2 == spr_u20C.ᜇ())
										{
											num = 9;
											continue;
										}
										num = 13;
										continue;
									}
									}
									break;
									IL_010B:
									num = 14;
									continue;
									IL_0181:
									byte[] array2 = sprᮼ.ᜀ(spr_u20C, memoryStream, num4 + num3 - 1, num3);
									memoryStream.Write(array2, 0, array2.Length);
									num = 18;
								}
							}
							IL_029B:
							return array;
						}
						finally
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_02DB;
								case 1:
									((IDisposable)memoryStream).Dispose();
									num = 0;
									continue;
								}
								if (memoryStream == null)
								{
									break;
								}
								num = 1;
							}
							IL_02DB:;
						}
						goto IL_02DE;
					}
					if (A_1 == 0)
					{
						num = 1;
						continue;
					}
					IL_02DE:
					memoryStream = new MemoryStream(A_1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000E;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 2;
						break;
					}
				}
			}
			IL_0045:
			return sprὊ.ᜀ;
		}
	}

	// Token: 0x06003F57 RID: 16215 RVA: 0x0032EFA8 File Offset: 0x0032DFA8
	private static byte ᜀ(spr\u20C2 A_0, Stream A_1, int A_2)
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
		byte[] array = sprᮼ.ᜀ(A_0, A_1, A_2, 1);
		return array[0];
	}

	// Token: 0x06003F58 RID: 16216 RVA: 0x0032EFF0 File Offset: 0x0032DFF0
	private static byte[] ᜀ(spr\u20C2 A_0, Stream A_1, int A_2, int A_3)
	{
		int num = 14;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = A_0.ᜈ().Length;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						long num5;
						long num4 = (long)num2 + num5;
						long num6 = Math.Min((long)num2 - num4, (long)A_3);
						byte[] array;
						Array.Copy(A_0.ᜈ(), num4, array, 0L, num6);
						num3 = 9;
						continue;
					}
					case 1:
						if (A_1.Position - (long)A_2 < (long)(-(long)num2))
						{
							num3 = 7;
							continue;
						}
						num3 = 3;
						continue;
					case 2:
					{
						long num5;
						if (num5 < 0L)
						{
							num3 = 0;
							continue;
						}
						goto IL_017D;
					}
					case 3:
						if (A_3 <= A_2)
						{
							byte[] array = new byte[A_3];
							long num5 = A_1.Position - (long)A_2;
							num3 = 2;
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
							num3 = 4;
							continue;
						}
						break;
					case 4:
						goto IL_0122;
					case 5:
					{
						long num5;
						long num7 = Math.Max(0L, num5);
						int num8 = (int)(num5 + (long)A_3 - num7);
						byte[] array2 = sprᮼ.ᜀ(A_1, num7, num8);
						byte[] array;
						Array.Copy(array2, 0, array, A_3 - num8, num8);
						num3 = 8;
						continue;
					}
					case 6:
					{
						long num5;
						if (num5 + (long)A_3 > 0L)
						{
							num3 = 5;
							continue;
						}
						byte[] array;
						return array;
					}
					case 7:
						goto IL_0074;
					case 8:
					{
						byte[] array;
						return array;
					}
					case 9:
						goto IL_017D;
					}
					break;
					IL_017D:
					num3 = 6;
				}
			}
			IL_0074:
			throw new InvalidOperationException(PdfNamedAction.b("얋\ue08d\ue68f\uf391\uf893ﾕﲗ몙ﾛ\uf19d킟\udba1蒣쾥\udca7쾩솫躭\udfaf풱튳억\uddb7캹銻", num));
			IL_0122:
			if (true)
			{
			}
			throw new InvalidOperationException(PdfNamedAction.b("얋\ue08d\ue68f\uf391\uf893ﾕﲗ몙ﾛ\uf19d킟\udba1蒣쾥\udca7쾩솫躭\udcafힱ\udab3통첷특銻", num));
		}
	}

	// Token: 0x06003F59 RID: 16217 RVA: 0x0032F1B4 File Offset: 0x0032E1B4
	private static byte[] ᜀ(Stream A_0, long A_1, int A_2)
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
		long position = A_0.Position;
		byte[] array = new byte[A_2];
		A_0.Position = A_1;
		A_0.Read(array, 0, A_2);
		A_0.Position = position;
		return array;
	}

	// Token: 0x06003F5A RID: 16218 RVA: 0x0032F218 File Offset: 0x0032E218
	private static int ᜁ(spr\u20C2 A_0, spr\u24C4 A_1, int A_2)
	{
		int num2;
		for (;;)
		{
			int num = (A_2 - 256) % 8;
			num2 = 0;
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num = A_0.ᜉ().ᜀ(A_1);
					num3 = 1;
					continue;
				case 1:
					goto IL_0057;
				case 2:
					if (true)
					{
					}
					goto IL_0057;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0097;
					default:
						if (false)
						{
						}
						if ((num & 4) != 0)
						{
							num3 = 0;
							continue;
						}
						goto IL_0097;
					}
					break;
				}
				break;
				IL_0057:
				num2 <<= 2;
				num2 += num & 3;
				num3 = 3;
			}
		}
		IL_0097:
		return num2 + 2;
	}

	// Token: 0x06003F5B RID: 16219 RVA: 0x0032F2C4 File Offset: 0x0032E2C4
	private static int ᜀ(spr\u20C2 A_0, spr\u24C4 A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				for (;;)
				{
					int num = (A_2 - 256) / 8 + 1;
					num2 = 0;
					int num3 = 0;
					int num4 = 3;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_0062;
						case 1:
							goto IL_004C;
						case 2:
						{
							if (num3 >= num)
							{
								num4 = 0;
								continue;
							}
							if (true)
							{
							}
							int num5 = A_0.ᜊ().ᜀ(A_1);
							num2 <<= 3;
							num2 += num5;
							num3++;
							num4 = 1;
							continue;
						}
						case 3:
							goto IL_004C;
						}
						break;
						IL_004C:
						num4 = 2;
					}
				}
				IL_0062:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00A6;
				}
			}
			IL_00A6:
			if (false)
			{
			}
			return num2 + 1;
		}
		}
	}
}

using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Fonts.EmbeddedOpenType;

// Token: 0x0200060F RID: 1551
internal class sprᧀ
{
	// Token: 0x06002C71 RID: 11377 RVA: 0x00222C18 File Offset: 0x00221C18
	public static byte[] ᜂ(byte[] A_0)
	{
		byte[] array;
		try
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
			array = sprᧀ.ᜁ(A_0);
		}
		catch (Exception)
		{
			array = null;
		}
		return array;
	}

	// Token: 0x06002C72 RID: 11378 RVA: 0x00222C74 File Offset: 0x00221C74
	public static byte[] ᜁ(byte[] A_0)
	{
		int num = 12;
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
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					goto IL_04DC;
				case 2:
					num2 = 0;
					continue;
				case 3:
					try
					{
						BinaryReader binaryReader = new BinaryReader(memoryStream);
						try
						{
							byte[] array2;
							for (;;)
							{
								uint num3 = binaryReader.ReadUInt32();
								num2 = 2;
								for (;;)
								{
									byte[] array;
									switch (num2)
									{
									case 0:
									{
										int num4;
										if (sprṝ.ᜁ(num4, 4))
										{
											num2 = 6;
											continue;
										}
										goto IL_042F;
									}
									case 1:
										goto IL_036F;
									case 2:
									{
										if ((ulong)num3 != (ulong)binaryReader.BaseStream.Length)
										{
											num2 = 13;
											continue;
										}
										uint num5 = binaryReader.ReadUInt32();
										EotVersion eotVersion = sprᧀ.ᜀ(binaryReader.ReadInt32());
										num2 = 8;
										continue;
									}
									case 3:
									{
										short num6;
										if (num6 != 20556)
										{
											num2 = 21;
											continue;
										}
										binaryReader.BaseStream.Position += 46L;
										ushort num7 = binaryReader.ReadUInt16();
										binaryReader.BaseStream.Position += (long)(num7 + 2);
										ushort num8 = binaryReader.ReadUInt16();
										binaryReader.BaseStream.Position += (long)(num8 + 2);
										ushort num9 = binaryReader.ReadUInt16();
										binaryReader.BaseStream.Position += (long)(num9 + 2);
										ushort num10 = binaryReader.ReadUInt16();
										binaryReader.BaseStream.Position += (long)((ulong)num10);
										num2 = 16;
										continue;
									}
									case 4:
									{
										binaryReader.BaseStream.Position += 10L;
										ushort num11 = binaryReader.ReadUInt16();
										binaryReader.BaseStream.Position += (long)((ulong)num11);
										binaryReader.BaseStream.Position += 4L;
										uint num12 = binaryReader.ReadUInt32();
										binaryReader.BaseStream.Position += (long)((ulong)num12);
										num2 = 1;
										continue;
									}
									case 5:
									{
										uint num5;
										if (binaryReader.BaseStream.Position + (long)((ulong)num5) != binaryReader.BaseStream.Length)
										{
											num2 = 18;
											continue;
										}
										array = binaryReader.ReadBytes((int)num5);
										num2 = 9;
										continue;
									}
									case 6:
										array = spr\u2163.ᜀ(array);
										num2 = 14;
										continue;
									case 7:
										goto IL_012C;
									case 8:
									{
										EotVersion eotVersion;
										if (eotVersion == EotVersion.Unknown)
										{
											num2 = 15;
											continue;
										}
										int num4 = binaryReader.ReadInt32();
										binaryReader.BaseStream.Position += 18L;
										short num6 = binaryReader.ReadInt16();
										num2 = 3;
										continue;
									}
									case 9:
									{
										int num4;
										if (sprṝ.ᜁ(num4, 268435456))
										{
											num2 = 10;
											continue;
										}
										goto IL_0102;
									}
									case 10:
										sprᧀ.ᜀ(array);
										num2 = 19;
										continue;
									case 11:
										goto IL_043F;
									case 12:
									{
										EotVersion eotVersion;
										if (eotVersion == EotVersion.Version22)
										{
											num2 = 7;
											continue;
										}
										goto IL_036F;
									}
									case 13:
										goto IL_00E9;
									case 14:
										goto IL_042F;
									case 15:
										goto IL_030E;
									case 16:
									{
										EotVersion eotVersion;
										if (eotVersion != EotVersion.Version21)
										{
											num2 = 20;
											continue;
										}
										goto IL_012C;
									}
									case 17:
									{
										EotVersion eotVersion;
										if (eotVersion == EotVersion.Version22)
										{
											num2 = 4;
											continue;
										}
										goto IL_036F;
									}
									case 18:
										goto IL_03A2;
									case 19:
										goto IL_0102;
									case 20:
										num2 = 12;
										continue;
									case 21:
										goto IL_02D9;
									}
									break;
									IL_0102:
									num2 = 0;
									continue;
									IL_012C:
									binaryReader.BaseStream.Position += 2L;
									ushort num13 = binaryReader.ReadUInt16();
									binaryReader.BaseStream.Position += (long)((ulong)num13);
									num2 = 17;
									continue;
									IL_036F:
									num2 = 5;
									continue;
									IL_042F:
									array2 = array;
									num2 = 11;
								}
							}
							IL_00E9:
							throw new InvalidOperationException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏힑\udb93슕뢗ﲙ\uf59b\uf29d얟芡춣향袧쒩쎫\udaad邯쒱햳\udab5톷\udeb9銻", num));
							IL_02D9:
							throw new InvalidOperationException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏힑\udb93슕뢗ﲙ\uf59b\uf29d얟芡춣향袧쒩쎫\udaad邯쒱햳\udab5톷\udeb9銻", num));
							IL_030E:
							throw new InvalidOperationException(PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟\ue7a1\ueba3\uf2a5袧\udca9즫\udcad쎯\udbb1\udbb3\ud8b5隷", num));
							IL_03A2:
							throw new InvalidOperationException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏힑\udb93슕뢗ﲙ\uf59b\uf29d얟芡춣향袧쒩쎫\udaad邯쒱햳\udab5톷\udeb9銻", num));
							IL_043F:
							return array2;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)binaryReader).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_047F;
								}
								if (binaryReader == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_047F:;
						}
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)memoryStream).Dispose();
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
							case 2:
								goto IL_04D9;
							}
							IL_04A0:
							if (memoryStream != null)
							{
								num2 = 0;
								continue;
							}
							break;
							goto IL_04A0;
						}
						IL_04D9:;
					}
					goto IL_04DC;
				case 4:
					goto IL_0519;
				}
				if (A_0 != null)
				{
					num2 = 2;
					continue;
				}
				break;
				IL_04DC:
				memoryStream = new MemoryStream(A_0);
				num2 = 3;
			}
			IL_0519:
			return null;
		}
		}
	}

	// Token: 0x06002C73 RID: 11379 RVA: 0x002231E0 File Offset: 0x002221E0
	private static EotVersion ᜀ(int A_0)
	{
		for (;;)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					num = 3;
					continue;
				case 2:
					switch (A_0)
					{
					case 131073:
						return EotVersion.Version21;
					case 131074:
						return EotVersion.Version22;
					}
					goto IL_0062;
				case 3:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0062;
					default:
						goto IL_0096;
					}
					break;
				case 4:
					if (A_0 != 65536)
					{
						num = 0;
						continue;
					}
					return EotVersion.Version10;
				}
				break;
				IL_0062:
				num = 1;
			}
		}
		return EotVersion.Version21;
		IL_0096:
		if (false)
		{
		}
		return EotVersion.Unknown;
	}

	// Token: 0x06002C74 RID: 11380 RVA: 0x0022328C File Offset: 0x0022228C
	private static void ᜀ(byte[] A_0)
	{
		for (;;)
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 0;
				num2 = 0;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0040;
				case 1:
					return;
				case 2:
					if (num >= A_0.Length)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					A_0[num] ^= 80;
					num++;
					num2 = 3;
					continue;
				case 3:
					goto IL_0040;
				}
				break;
				IL_0040:
				num2 = 2;
			}
		}
	}

	// Token: 0x04002310 RID: 8976
	private const int ᜀ = 4;

	// Token: 0x04002311 RID: 8977
	private const int ᜁ = 268435456;

	// Token: 0x04002312 RID: 8978
	private const short ᜂ = 20556;

	// Token: 0x04002313 RID: 8979
	private const int ᜃ = 65536;

	// Token: 0x04002314 RID: 8980
	private const int ᜄ = 131073;

	// Token: 0x04002315 RID: 8981
	private const int ᜅ = 131074;

	// Token: 0x04002316 RID: 8982
	private const byte ᜆ = 80;
}

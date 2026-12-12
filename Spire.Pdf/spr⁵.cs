using System;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Core;

// Token: 0x0200045B RID: 1115
internal class spr\u2075
{
	// Token: 0x06001C54 RID: 7252 RVA: 0x0015A230 File Offset: 0x00159230
	private spr\u2075()
	{
	}

	// Token: 0x06001C55 RID: 7253 RVA: 0x0015A244 File Offset: 0x00159244
	public static FileFormat \u171B(byte[] A_0)
	{
		int num = 3;
		for (;;)
		{
			Stream stream;
			switch (num)
			{
			case 0:
				try
				{
					return spr\u2075.\u1714(stream);
				}
				finally
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0084;
						case 2:
							((IDisposable)stream).Dispose();
							num = 1;
							continue;
						}
						goto IL_0067;
						IL_006A:
						num = 2;
						continue;
						IL_0067:
						if (stream != null)
						{
							goto IL_006A;
						}
						IL_0084:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006A;
						default:
							goto IL_009A;
						}
					}
					IL_009A:
					if (false)
					{
					}
				}
				goto IL_00A1;
			case 1:
				num = 4;
				continue;
			case 2:
				return FileFormat.Unknown;
			case 4:
				if (A_0.Length == 0)
				{
					num = 2;
					continue;
				}
				goto IL_00A1;
			}
			if (A_0 != null)
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			break;
			IL_00A1:
			stream = new MemoryStream(A_0);
			num = 0;
		}
		return FileFormat.Unknown;
	}

	// Token: 0x06001C56 RID: 7254 RVA: 0x0015A340 File Offset: 0x00159340
	public static FileFormat \u1714(Stream A_0)
	{
		int num = 1;
		long position;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return FileFormat.Unknown;
			case 2:
				if (true)
				{
				}
				num = 4;
				continue;
			case 3:
				goto IL_0052;
			case 4:
				if (A_0.Length == 0L)
				{
					num = 0;
					continue;
				}
				position = A_0.Position;
				num = 3;
				continue;
			}
			if (A_0 == null)
			{
				return FileFormat.Unknown;
			}
			num = 2;
		}
		IL_0052:
		FileFormat fileFormat;
		try
		{
			for (;;)
			{
				bool flag = spr\u2075.ᜄ(A_0);
				A_0.Position = position;
				num = 24;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_01EF;
					case 1:
						fileFormat = FileFormat.Png;
						num = 7;
						continue;
					case 2:
						goto IL_0287;
					case 3:
						goto IL_0332;
					case 4:
						if (flag)
						{
							num = 16;
							continue;
						}
						flag = spr\u2075.ᜅ(A_0);
						A_0.Position = position;
						num = 29;
						continue;
					case 5:
						goto IL_01CB;
					case 6:
						fileFormat = FileFormat.Svg;
						num = 5;
						continue;
					case 7:
						goto IL_01DD;
					case 8:
						fileFormat = FileFormat.Wmf;
						num = 3;
						continue;
					case 9:
						if (flag)
						{
							num = 1;
							continue;
						}
						flag = spr\u2075.ᜇ(A_0);
						A_0.Position = position;
						num = 4;
						continue;
					case 10:
						fileFormat = FileFormat.Emf;
						num = 14;
						continue;
					case 11:
						goto IL_01BB;
					case 12:
						goto IL_03CE;
					case 13:
						if (flag)
						{
							num = 6;
							continue;
						}
						num = 27;
						continue;
					case 14:
						goto IL_018C;
					case 15:
						fileFormat = FileFormat.Pict;
						num = 12;
						continue;
					case 16:
						fileFormat = FileFormat.Bmp;
						num = 21;
						continue;
					case 17:
						if (flag)
						{
							num = 28;
							continue;
						}
						flag = spr\u2075.ᜁ(A_0);
						A_0.Position = position;
						num = 25;
						continue;
					case 18:
						if (flag)
						{
							num = 8;
							continue;
						}
						flag = spr\u2075.ᜂ(A_0);
						A_0.Position = position;
						num = 32;
						continue;
					case 19:
						if (flag)
						{
							num = 30;
							continue;
						}
						flag = spr\u2075.ᜈ(A_0);
						A_0.Position = position;
						num = 9;
						continue;
					case 20:
						fileFormat = FileFormat.Gif;
						num = 31;
						continue;
					case 21:
						goto IL_02F1;
					case 22:
						fileFormat = FileFormat.Wmf;
						num = 0;
						continue;
					case 23:
						if (flag)
						{
							num = 20;
							continue;
						}
						flag = spr\u2075.ᜊ(A_0);
						A_0.Position = position;
						num = 17;
						continue;
					case 24:
						if (flag)
						{
							num = 22;
							continue;
						}
						flag = spr\u2075.ᜃ(A_0);
						A_0.Position = position;
						num = 18;
						continue;
					case 25:
						if (flag)
						{
							num = 11;
							continue;
						}
						flag = spr\u2075.ᜀ(A_0);
						A_0.Position = position;
						num = 13;
						continue;
					case 26:
						goto IL_0275;
					case 27:
						goto IL_03EB;
					case 28:
						fileFormat = FileFormat.Tiff;
						num = 2;
						continue;
					case 29:
						if (flag)
						{
							num = 15;
							continue;
						}
						flag = spr\u2075.ᜆ(A_0);
						A_0.Position = position;
						num = 23;
						continue;
					case 30:
						fileFormat = FileFormat.Jpeg;
						num = 26;
						continue;
					case 31:
						goto IL_03DE;
					case 32:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01BB;
						default:
							if (false)
							{
							}
							if (flag)
							{
								num = 10;
								continue;
							}
							flag = spr\u2075.ᜉ(A_0);
							A_0.Position = position;
							num = 19;
							continue;
						}
						break;
					case 33:
						goto IL_014B;
					}
					break;
					IL_01BB:
					fileFormat = FileFormat.Pdf;
					num = 33;
				}
			}
			IL_014B:
			IL_018C:
			IL_01CB:
			IL_01DD:
			IL_01EF:
			IL_0275:
			IL_0287:
			IL_02F1:
			IL_0332:
			IL_03CE:
			IL_03DE:
			return fileFormat;
			IL_03EB:
			goto IL_0070;
		}
		catch (Exception)
		{
			goto IL_0070;
		}
		return fileFormat;
		IL_0070:
		A_0.Position = position;
		return FileFormat.Unknown;
	}

	// Token: 0x06001C57 RID: 7255 RVA: 0x0015A760 File Offset: 0x00159760
	public static FileFormat ᜁ(string A_0)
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
		return spr\u17D1.ᜀ(Path.GetExtension(A_0));
	}

	// Token: 0x06001C58 RID: 7256 RVA: 0x0015A7A8 File Offset: 0x001597A8
	public static spr\u2481 ᜀ(string A_0)
	{
		FileStream fileStream = new FileStream(A_0, FileMode.Open);
		spr\u2481 spr_u;
		try
		{
			spr_u = spr\u2075.\u1713(fileStream);
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_004C;
				case 2:
					((IDisposable)fileStream).Dispose();
					num = 0;
					continue;
				}
				goto IL_002F;
				IL_0032:
				num = 2;
				continue;
				IL_002F:
				if (fileStream != null)
				{
					goto IL_0032;
				}
				IL_004C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0032;
				default:
					goto IL_0062;
				}
			}
			IL_0062:
			if (false)
			{
			}
		}
		if (true)
		{
		}
		return spr_u;
	}

	// Token: 0x06001C59 RID: 7257 RVA: 0x0015A844 File Offset: 0x00159844
	public static spr\u2481 \u1713(Stream A_0)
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
		return spr\u2075.ᜀ(A_0, spr\u2075.\u1714(A_0));
	}

	// Token: 0x06001C5A RID: 7258 RVA: 0x0015A88C File Offset: 0x0015988C
	public static spr\u2481 \u171A(byte[] A_0)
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
		return spr\u2075.ᜀ(A_0, spr\u2075.\u171B(A_0));
	}

	// Token: 0x06001C5B RID: 7259 RVA: 0x0015A8D4 File Offset: 0x001598D4
	public static spr\u2481 ᜀ(byte[] A_0, FileFormat A_1)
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
		return spr\u2075.ᜀ(new MemoryStream(A_0), A_1);
	}

	// Token: 0x06001C5C RID: 7260 RVA: 0x0015A91C File Offset: 0x0015991C
	public static spr\u2481 ᜀ(Stream A_0, FileFormat A_1)
	{
		long position;
		spr\u2481 spr_u;
		for (;;)
		{
			position = A_0.Position;
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u = spr\u2481.ᜀ(100, 100, 96.0, 96.0);
					num = 8;
					continue;
				case 1:
					goto IL_00A0;
				case 2:
					goto IL_0104;
				case 3:
					goto IL_0089;
				case 4:
					switch (A_1)
					{
					case FileFormat.Emf:
					case FileFormat.Wmf:
						spr_u = spr\u2075.ᜌ(A_0);
						num = 5;
						continue;
					case FileFormat.Pict:
						spr_u = spr\u2075.ᜋ(A_0);
						num = 10;
						continue;
					case FileFormat.Jpeg:
						spr_u = spr\u2075.ᜎ(A_0);
						if (true)
						{
						}
						num = 2;
						continue;
					case FileFormat.Png:
						spr_u = spr\u2075.ᜏ(A_0);
						num = 1;
						continue;
					case FileFormat.Bmp:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							spr_u = spr\u2075.ᜑ(A_0);
							num = 9;
							continue;
						}
						break;
					case FileFormat.Tiff:
						spr_u = spr\u2075.ᜍ(A_0);
						num = 7;
						continue;
					case FileFormat.Gif:
						spr_u = spr\u2075.ᜐ(A_0);
						num = 3;
						continue;
					default:
						num = 6;
						continue;
					}
					break;
				case 5:
					goto IL_00B7;
				case 6:
					num = 0;
					continue;
				case 7:
					goto IL_00CE;
				case 8:
					goto IL_012D;
				case 9:
					goto IL_015D;
				case 10:
					goto IL_0171;
				}
				break;
			}
		}
		IL_0089:
		IL_00A0:
		IL_00B7:
		IL_00CE:
		IL_0104:
		IL_012D:
		IL_015D:
		IL_0171:
		A_0.Position = position;
		return spr_u;
	}

	// Token: 0x06001C5D RID: 7261 RVA: 0x0015AAA4 File Offset: 0x00159AA4
	public static MfMetafileType \u1719(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				MemoryStream memoryStream;
				switch (num)
				{
				case 1:
					goto IL_022A;
				case 2:
					try
					{
						MfMetafileType mfMetafileType;
						for (;;)
						{
							IL_00B0:
							BinaryReader binaryReader = new BinaryReader(memoryStream);
							binaryReader.ReadUInt32();
							uint num2 = binaryReader.ReadUInt32();
							binaryReader.BaseStream.Position = (long)((ulong)num2);
							uint num3 = binaryReader.ReadUInt32();
							num = 6;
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
									switch (num)
									{
									case 0:
									{
										int num4;
										if ((num4 & 1) == 1)
										{
											num = 5;
											continue;
										}
										mfMetafileType = MfMetafileType.EmfPlusOnly;
										num = 7;
										continue;
									}
									case 1:
										goto IL_0107;
									case 2:
									{
										int num5;
										if (num5 != 16385)
										{
											num = 9;
											continue;
										}
										int num4 = (int)binaryReader.ReadUInt16();
										num = 0;
										continue;
									}
									case 3:
										goto IL_0143;
									case 4:
										goto IL_01EA;
									case 5:
										mfMetafileType = MfMetafileType.EmfPlusDual;
										num = 10;
										continue;
									case 6:
									{
										if (num3 != 70U)
										{
											num = 8;
											continue;
										}
										binaryReader.ReadInt32();
										binaryReader.ReadInt32();
										int num6 = binaryReader.ReadInt32();
										num = 12;
										continue;
									}
									case 7:
										goto IL_012F;
									case 8:
										mfMetafileType = MfMetafileType.EmfOnly;
										num = 1;
										continue;
									case 9:
										goto IL_0134;
									case 10:
										goto IL_011B;
									case 11:
									{
										int num5 = (int)binaryReader.ReadUInt16();
										num = 2;
										continue;
									}
									case 12:
									{
										int num6;
										if (num6 == 726027589)
										{
											num = 11;
											continue;
										}
										mfMetafileType = MfMetafileType.EmfOnly;
										num = 4;
										continue;
									}
									}
									goto IL_00B0;
								}
								IL_0134:
								mfMetafileType = MfMetafileType.EmfOnly;
								num = 3;
							}
						}
						IL_0107:
						IL_011B:
						IL_012F:
						IL_0143:
						IL_01EA:
						return mfMetafileType;
					}
					finally
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0227;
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
						IL_0227:;
					}
					goto IL_022A;
				}
				if (spr\u2075.ᜃ(A_0))
				{
					num = 1;
					continue;
				}
				break;
				IL_022A:
				memoryStream = new MemoryStream(A_0);
				num = 2;
			}
			return MfMetafileType.Invalid;
		}
		}
	}

	// Token: 0x06001C5E RID: 7262 RVA: 0x0015AD14 File Offset: 0x00159D14
	public static MfMetafileType \u1718(byte[] A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004E;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				return MfMetafileType.WmfPlaceable;
			case 2:
				return MfMetafileType.Wmf;
			case 3:
				if (spr\u2075.ᜅ(A_0))
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				goto IL_007E;
			}
			goto IL_0046;
			IL_004E:
			num = 2;
			continue;
			IL_0046:
			if (spr\u2075.ᜆ(A_0))
			{
				goto IL_004E;
			}
			num = 3;
		}
		return MfMetafileType.Wmf;
		IL_007E:
		return spr\u2075.\u1719(A_0);
	}

	// Token: 0x06001C5F RID: 7263 RVA: 0x0015ADA8 File Offset: 0x00159DA8
	public static MfMetafileType \u1712(Stream A_0)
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
		A_0.Position = 0L;
		return spr\u2075.\u1718(spr\u1CC6.ᜀ(A_0, 512));
	}

	// Token: 0x06001C60 RID: 7264 RVA: 0x0015ADFC File Offset: 0x00159DFC
	public static byte[] ᜀ(BinaryReader A_0, int A_1)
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
		int num = (int)A_0.BaseStream.Position;
		sprᡅ sprᡅ = new sprᡅ();
		sprᡅ.ᜀ(A_0);
		A_0.BaseStream.Position = (long)num;
		int num2 = sprᡅ.ᜇ + sprᡅ.ᜀ();
		return spr\u2075.ᜀ(A_0, num2, A_1 - num2);
	}

	// Token: 0x06001C61 RID: 7265 RVA: 0x0015AE78 File Offset: 0x00159E78
	public static byte[] ᜀ(BinaryReader A_0, int A_1, int A_2)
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
		int num = (int)A_0.BaseStream.Position;
		sprᡅ sprᡅ = new sprᡅ();
		sprᡅ.ᜀ(A_0);
		byte[] array = A_0.ReadBytes(sprᡅ.ᜀ());
		A_0.BaseStream.Position = (long)(num + A_1);
		return spr\u2075.ᜀ(sprᡅ, array, A_0, A_2);
	}

	// Token: 0x06001C62 RID: 7266 RVA: 0x0015AEF4 File Offset: 0x00159EF4
	internal static byte[] ᜀ(sprᡅ A_0, spr\u2262[] A_1, BinaryReader A_2, int A_3)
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
		return spr\u2075.ᜀ(A_0, spr\u2075.ᜀ(A_1), A_2, A_3);
	}

	// Token: 0x06001C63 RID: 7267 RVA: 0x0015AF40 File Offset: 0x00159F40
	private static byte[] ᜀ(spr\u2262[] A_0)
	{
		byte[] array;
		for (;;)
		{
			IL_003E:
			array = new byte[A_0.Length * 4];
			int num = 0;
			if (true)
			{
			}
			int num2 = 0;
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
						goto IL_005B;
					case 1:
						goto IL_005D;
					case 2:
						return array;
					case 3:
						if (num >= A_0.Length)
						{
							num2 = 2;
							continue;
						}
						array[4 * num] = (byte)A_0[num].ᜄ();
						array[4 * num + 1] = (byte)A_0[num].ᜆ();
						array[4 * num + 2] = (byte)A_0[num].ᜃ();
						array[4 * num + 3] = 0;
						num++;
						num2 = 1;
						continue;
					}
					goto IL_003E;
				}
				IL_005D:
				num2 = 3;
				continue;
				IL_005B:
				goto IL_005D;
			}
		}
		return array;
	}

	// Token: 0x06001C64 RID: 7268 RVA: 0x0015B00C File Offset: 0x0015A00C
	internal static byte[] ᜀ(sprᡅ A_0, byte[] A_1, BinaryReader A_2, int A_3)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num = 14 + A_0.ᜇ + A_1.Length;
			byte[] array = new byte[num + A_3];
			MemoryStream memoryStream = new MemoryStream(array);
			byte[] array2;
			try
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				new spr\u1C8E
				{
					ᜄ = (uint)(num + A_3),
					ᜁ = (uint)num
				}.ᜀ(binaryWriter);
				A_0.ᜀ(binaryWriter);
				binaryWriter.Write(A_1);
				binaryWriter.Flush();
				A_2.Read(array, num, A_3);
				array2 = array;
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_00C8;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num2 = 1;
						continue;
					}
					goto IL_00A9;
					IL_00AC:
					num2 = 2;
					continue;
					IL_00A9:
					if (memoryStream != null)
					{
						goto IL_00AC;
					}
					IL_00C8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AC;
					default:
						goto IL_00DE;
					}
				}
				IL_00DE:
				if (false)
				{
				}
			}
			return array2;
		}
		}
	}

	// Token: 0x06001C65 RID: 7269 RVA: 0x0015B110 File Offset: 0x0015A110
	public static byte[] ᜀ(int A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6, byte[] A_7)
	{
		int num = 16;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0017:
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0312;
					case 1:
						goto IL_02E4;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
						{
							if (false)
							{
							}
							if (A_5 != 1)
							{
								num2 = 1;
								continue;
							}
							int num3 = 62 + A_7.Length * 2;
							byte[] array = new byte[num3];
							MemoryStream memoryStream = new MemoryStream(array);
							num2 = 0;
							continue;
						}
						}
						break;
					case 3:
						goto IL_004E;
					}
					if (A_4 != 1)
					{
						num2 = 3;
					}
					else
					{
						num2 = 2;
					}
				}
			}
			IL_004E:
			throw new InvalidOperationException(PdfNamedAction.b("쮍\ue88f\ue291\uf193\uf595\uec97ﾙ\uf89b뺝醟芡풣쪥즧쒩즫躭\udfaf\udcb1\ud8b3쾵颷특\ud9bb첽ꖿ\uecc1", num));
			IL_0279:
			throw new InvalidOperationException(PdfNamedAction.b("쮍\ue88f\ue291\uf193\uf595\uec97ﾙ\uf89b뺝醟芡욣쾥\udca7誩\udcab쮭슯銱쒳\udfb5삷\udfb9킻麽꾿곁\ua8c3뿅\ue8c7ꋉ꧋볍뗏ﳑ", num));
			IL_02E4:
			if (true)
			{
			}
			goto IL_0279;
			IL_0312:
			try
			{
				byte[] array;
				for (;;)
				{
					MemoryStream memoryStream;
					BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
					spr\u1C8E spr_u1C8E = new spr\u1C8E();
					int num3;
					spr_u1C8E.ᜄ = (uint)num3;
					spr_u1C8E.ᜁ = 62U;
					spr_u1C8E.ᜀ(binaryWriter);
					new sprᡅ
					{
						ᜉ = A_0,
						ᜅ = A_1,
						ᜆ = (ushort)A_4,
						ᜁ = (ushort)A_5,
						ᜊ = A_2,
						ᜋ = A_3
					}.ᜀ(binaryWriter);
					binaryWriter.Write(0);
					binaryWriter.Write(16777215);
					binaryWriter.Flush();
					int num4 = spr\u1CC6.ᜀ((long)A_6, 4);
					int num5 = num4 - A_6;
					int num6 = (int)spr_u1C8E.ᜁ;
					int num7 = A_1 - 1;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0140;
						case 1:
						{
							int num8 = 0;
							num2 = 6;
							continue;
						}
						case 2:
							goto IL_01E8;
						case 3:
						{
							if (num7 < 0)
							{
								num2 = 8;
								continue;
							}
							int num9 = 0;
							num2 = 5;
							continue;
						}
						case 4:
							num7--;
							num2 = 10;
							continue;
						case 5:
							goto IL_01E8;
						case 6:
							goto IL_01C8;
						case 7:
						{
							int num9;
							if (num9 >= A_6)
							{
								num2 = 1;
								continue;
							}
							int num10 = num7 * A_6 + num9;
							array[num6] = A_7[num10];
							num6++;
							num9++;
							num2 = 2;
							continue;
						}
						case 8:
							num2 = 9;
							continue;
						case 9:
							goto IL_0236;
						case 10:
							goto IL_0140;
						case 11:
						{
							int num8;
							if (num8 >= num5)
							{
								num2 = 4;
								continue;
							}
							array[num6] = 0;
							num6++;
							num8++;
							num2 = 12;
							continue;
						}
						case 12:
							goto IL_01C8;
						}
						break;
						IL_0140:
						num2 = 3;
						continue;
						IL_01C8:
						num2 = 11;
						continue;
						IL_01E8:
						num2 = 7;
					}
				}
				IL_0236:
				return array;
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					MemoryStream memoryStream;
					switch (num2)
					{
					case 0:
						goto IL_0276;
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
				IL_0276:;
			}
			goto IL_0279;
		}
	}

	// Token: 0x06001C66 RID: 7270 RVA: 0x0015B454 File Offset: 0x0015A454
	public static spr\u2481 \u1717(byte[] A_0)
	{
		spr\u2481 spr_u;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				spr_u = spr\u2075.ᜑ(memoryStream);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0077;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num = 1;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 2;
				}
				IL_0077:;
			}
			break;
		}
		}
		return spr_u;
	}

	// Token: 0x06001C67 RID: 7271 RVA: 0x0015B4EC File Offset: 0x0015A4EC
	public static spr\u2481 ᜑ(Stream A_0)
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
		A_0.Position = 14L;
		BinaryReader binaryReader = new BinaryReader(A_0);
		sprᡅ sprᡅ = new sprᡅ();
		sprᡅ.ᜀ(binaryReader);
		return spr\u2481.ᜀ(sprᡅ.ᜉ, Math.Abs(sprᡅ.ᜅ), spr\u2075.ᜀ((long)sprᡅ.ᜊ), spr\u2075.ᜀ((long)sprᡅ.ᜋ));
	}

	// Token: 0x06001C68 RID: 7272 RVA: 0x0015B574 File Offset: 0x0015A574
	public static spr\u2481 \u1716(byte[] A_0)
	{
		spr\u2481 spr_u;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				spr_u = spr\u2075.ᜐ(memoryStream);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0077;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 0;
				}
				IL_0077:;
			}
			break;
		}
		}
		return spr_u;
	}

	// Token: 0x06001C69 RID: 7273 RVA: 0x0015B60C File Offset: 0x0015A60C
	public static spr\u2481 ᜐ(Stream A_0)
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
		A_0.Position = 6L;
		BinaryReader binaryReader = new BinaryReader(A_0);
		ushort num = binaryReader.ReadUInt16();
		ushort num2 = binaryReader.ReadUInt16();
		return spr\u2481.ᜀ((int)num, (int)num2, 0.0, 0.0);
	}

	// Token: 0x06001C6A RID: 7274 RVA: 0x0015B680 File Offset: 0x0015A680
	public static spr\u2481 \u1715(byte[] A_0)
	{
		spr\u2481 spr_u;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return spr_u;
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream(A_0);
		try
		{
			spr_u = spr\u2075.ᜏ(memoryStream);
		}
		finally
		{
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					((IDisposable)memoryStream).Dispose();
					num = 2;
					continue;
				case 2:
					goto IL_0077;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 1;
			}
			IL_0077:;
		}
		return spr_u;
	}

	// Token: 0x06001C6B RID: 7275 RVA: 0x0015B718 File Offset: 0x0015A718
	public static spr\u2481 ᜏ(Stream A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			double num4;
			double num5;
			for (;;)
			{
				spr\u25CD spr_u25CD = new spr\u25CD(A_0);
				A_0.Position = 8L;
				num2 = 0;
				num3 = 0;
				num4 = 0.0;
				num5 = 0.0;
				bool flag = false;
				int num6 = 18;
				for (;;)
				{
					uint num8;
					long num9;
					long num10;
					switch (num6)
					{
					case 0:
						num6 = 17;
						continue;
					case 1:
						goto IL_0252;
					case 2:
						goto IL_01B2;
					case 3:
					{
						short num7;
						if (num7 == 1)
						{
							num6 = 12;
							continue;
						}
						goto IL_01B2;
					}
					case 4:
						goto IL_0141;
					case 5:
						goto IL_01EF;
					case 6:
						num6 = 7;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0278;
						default:
						{
							if (false)
							{
							}
							string text;
							if (!(text == PdfNamedAction.b("쒌잎햐솒", num)))
							{
								num6 = 9;
								continue;
							}
							num2 = spr_u25CD.ᜁ();
							num3 = spr_u25CD.ᜁ();
							A_0.Seek(-8L, SeekOrigin.Current);
							num6 = 14;
							continue;
						}
						}
						break;
					case 8:
						num6 = 11;
						continue;
					case 9:
						num6 = 19;
						continue;
					case 10:
						if (!flag)
						{
							num6 = 0;
							continue;
						}
						goto IL_02E5;
					case 11:
					{
						string text;
						if (!(text == PdfNamedAction.b("쒌쪎\udf90힒", num)))
						{
							num6 = 13;
							continue;
						}
						flag = true;
						num6 = 16;
						continue;
					}
					case 12:
						goto IL_0278;
					case 13:
						num6 = 1;
						continue;
					case 14:
						goto IL_0252;
					case 15:
					{
						string text;
						string text2;
						if ((text = text2) != null)
						{
							num6 = 6;
							continue;
						}
						goto IL_0252;
					}
					case 16:
						goto IL_0252;
					case 17:
					{
						if (A_0.Position >= A_0.Length)
						{
							num6 = 5;
							continue;
						}
						num8 = spr_u25CD.ᜄ();
						string text2 = new string(spr_u25CD.ᜀ(4));
						num6 = 15;
						continue;
					}
					case 18:
						goto IL_0141;
					case 19:
					{
						string text;
						if (!(text == PdfNamedAction.b("ﶌ잎좐\ue092", num)))
						{
							num6 = 8;
							continue;
						}
						num9 = (long)((ulong)spr_u25CD.ᜄ());
						num10 = (long)((ulong)spr_u25CD.ᜄ());
						short num7 = spr_u25CD.ᜃ();
						num6 = 3;
						continue;
					}
					case 20:
						goto IL_0252;
					}
					break;
					IL_0141:
					num6 = 10;
					continue;
					IL_01B2:
					flag = true;
					num6 = 20;
					continue;
					IL_0252:
					A_0.Seek((long)((ulong)(num8 + 4U)), SeekOrigin.Current);
					if (true)
					{
					}
					num6 = 4;
					continue;
					IL_0278:
					num4 = spr\u2075.ᜀ(num9);
					num5 = spr\u2075.ᜀ(num10);
					num6 = 2;
				}
			}
			IL_01EF:
			IL_02E5:
			return spr\u2481.ᜀ(num2, num3, num4, num5);
		}
		}
	}

	// Token: 0x06001C6C RID: 7276 RVA: 0x0015BA14 File Offset: 0x0015AA14
	public static spr\u2481 \u1714(byte[] A_0)
	{
		spr\u2481 spr_u;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				spr_u = spr\u2075.ᜎ(memoryStream);
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_006F;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 0;
				}
				IL_006F:;
			}
			break;
		}
		}
		if (true)
		{
		}
		return spr_u;
	}

	// Token: 0x06001C6D RID: 7277 RVA: 0x0015BAAC File Offset: 0x0015AAAC
	public static spr\u2481 ᜎ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u25CD spr_u25CD;
			PointF empty;
			for (;;)
			{
				spr_u25CD = new spr\u25CD(A_0);
				spr_u25CD.ᜆ();
				ushort num = spr_u25CD.ᜆ();
				empty = PointF.Empty;
				int num2 = 4;
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
						if (num != 65476)
						{
							num2 = 1;
							continue;
						}
						goto IL_00F6;
					case 1:
						num2 = 8;
						continue;
					case 2:
						goto IL_00F1;
					case 3:
					{
						ushort num3 = spr_u25CD.ᜆ();
						A_0.Seek((long)(num3 - 2), SeekOrigin.Current);
						num2 = 12;
						continue;
					}
					case 4:
						goto IL_0071;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E5;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if ((num & 65280) != 65280)
							{
								num2 = 11;
								continue;
							}
							goto IL_0071;
						}
						break;
					case 6:
						num2 = 0;
						continue;
					case 7:
						if ((num & 65520) == 65472)
						{
							num2 = 6;
							continue;
						}
						goto IL_00F6;
					case 8:
						if (num != 65484)
						{
							goto IL_00E5;
						}
						goto IL_00F6;
					case 9:
						if (!flag)
						{
							num2 = 3;
							continue;
						}
						goto IL_0149;
					case 10:
						goto IL_0071;
					case 11:
						num = spr\u2075.ᜀ(spr_u25CD);
						num2 = 10;
						continue;
					case 12:
						goto IL_0149;
					}
					break;
					IL_0071:
					num2 = 7;
					continue;
					IL_00E5:
					num2 = 2;
					continue;
					IL_00F6:
					flag = spr\u2075.ᜀ(num, spr_u25CD, ref empty);
					num2 = 9;
					continue;
					IL_0149:
					num = spr_u25CD.ᜆ();
					num2 = 5;
				}
			}
			IL_00F1:
			A_0.Seek(3L, SeekOrigin.Current);
			int num4 = (int)spr_u25CD.ᜆ();
			int num5 = (int)spr_u25CD.ᜆ();
			return spr\u2481.ᜀ(num5, num4, (double)empty.X, (double)empty.Y);
		}
		}
	}

	// Token: 0x06001C6E RID: 7278 RVA: 0x0015BC90 File Offset: 0x0015AC90
	private static bool ᜀ(ushort A_0, spr\u25CD A_1, ref PointF A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0038;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0071;
				default:
					goto IL_0050;
				}
				break;
			case 3:
				goto IL_0071;
			}
			if (true)
			{
			}
			if (A_0 == 65504)
			{
				num = 0;
				continue;
			}
			num = 3;
			continue;
			IL_0071:
			if (A_0 != 65505)
			{
				return false;
			}
			num = 1;
		}
		IL_0038:
		spr\u2075.ᜁ(A_1, ref A_2);
		return true;
		IL_0050:
		if (false)
		{
		}
		spr\u2075.ᜀ(A_1, ref A_2);
		return true;
	}

	// Token: 0x06001C6F RID: 7279 RVA: 0x0015BD2C File Offset: 0x0015AD2C
	private static void ᜁ(spr\u25CD A_0, ref PointF A_1)
	{
		switch (0)
		{
		default:
		{
			ushort num;
			for (;;)
			{
				for (;;)
				{
					num = A_0.ᜆ();
					A_0.ᜂ().Seek(7L, SeekOrigin.Current);
					short num2 = A_0.ᜃ();
					ushort num3 = A_0.ᜆ();
					ushort num4 = A_0.ᜆ();
					short num5 = num2;
					int num6 = 1;
					for (;;)
					{
						switch (num6)
						{
						case 0:
							goto IL_010D;
						case 1:
							switch (num5)
							{
							case 0:
								goto IL_010F;
							case 1:
								if (true)
								{
								}
								A_1 = new PointF((float)num3, (float)num4);
								num6 = 3;
								continue;
							case 2:
								A_1 = new PointF((float)((double)num3 * 2.54), (float)((double)num4 * 2.54));
								num6 = 2;
								continue;
							default:
								num6 = 4;
								continue;
							}
							break;
						case 2:
							goto IL_00B4;
						case 3:
							goto IL_00FF;
						case 4:
							num6 = 0;
							continue;
						}
						break;
					}
				}
				IL_00B4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00CA;
				}
			}
			IL_00CA:
			if (false)
			{
			}
			IL_00FF:
			IL_010D:
			IL_010F:
			A_0.ᜂ().Seek((long)(num - 14), SeekOrigin.Current);
			return;
		}
		}
	}

	// Token: 0x06001C70 RID: 7280 RVA: 0x0015BE5C File Offset: 0x0015AE5C
	private static void ᜀ(spr\u25CD A_0, ref PointF A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			long position;
			ushort num2;
			for (;;)
			{
				position = A_0.ᜂ().Position;
				num2 = A_0.ᜆ();
				string text = new string(A_0.ᜀ(6));
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						spr\u1DA3 spr_u1DA = new spr\u1DA3(A_0);
						if (true)
						{
						}
						num3 = 6;
						continue;
					}
					case 1:
					{
						spr\u1DA3 spr_u1DA;
						if (spr_u1DA.ᜉ() <= 0.0)
						{
							goto IL_0141;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num3 = 5;
							continue;
						}
						break;
					}
					case 2:
						num3 = 1;
						continue;
					case 3:
						if (text.StartsWith(PdfNamedAction.b("춇\uf289\ue58b\ue88d", num)))
						{
							num3 = 0;
							continue;
						}
						goto IL_0141;
					case 4:
						goto IL_00B8;
					case 5:
					{
						spr\u1DA3 spr_u1DA;
						A_1 = new PointF((float)spr_u1DA.ᜆ(), (float)spr_u1DA.ᜉ());
						num3 = 4;
						continue;
					}
					case 6:
					{
						spr\u1DA3 spr_u1DA;
						if (spr_u1DA.ᜆ() > 0.0)
						{
							num3 = 2;
							continue;
						}
						goto IL_0141;
					}
					}
					break;
				}
			}
			IL_00B8:
			IL_0141:
			A_0.ᜂ().Position = position + (long)((ulong)num2);
			return;
		}
		}
	}

	// Token: 0x06001C71 RID: 7281 RVA: 0x0015BFBC File Offset: 0x0015AFBC
	private static ushort ᜀ(spr\u25CD A_0)
	{
		short num;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0043;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num = A_0.ᜃ();
				if ((num & 255) == 255)
				{
					goto IL_0043;
				}
				break;
			}
		}
		IL_0043:
		short num2 = A_0.ᜃ();
		return (ushort)(num << 8) | (ushort)num2;
	}

	// Token: 0x06001C72 RID: 7282 RVA: 0x0015C020 File Offset: 0x0015B020
	public static spr\u2481 \u1713(byte[] A_0)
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
		return spr\u2075.ᜍ(new MemoryStream(A_0));
	}

	// Token: 0x06001C73 RID: 7283 RVA: 0x0015C068 File Offset: 0x0015B068
	public static spr\u2481 ᜍ(Stream A_0)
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
		spr\u1DA3 spr_u1DA = new spr\u1DA3(A_0);
		return spr\u2481.ᜀ(spr_u1DA.ᜈ(), spr_u1DA.ᜇ(), spr_u1DA.ᜆ(), spr_u1DA.ᜉ());
	}

	// Token: 0x06001C74 RID: 7284 RVA: 0x0015C0C8 File Offset: 0x0015B0C8
	public static spr\u2481 \u1712(byte[] A_0)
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
		return spr\u2075.ᜌ(new MemoryStream(A_0));
	}

	// Token: 0x06001C75 RID: 7285 RVA: 0x0015C110 File Offset: 0x0015B110
	public static spr\u2481 ᜌ(Stream A_0)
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
		spr\u2002 spr_u = new spr\u2002(A_0);
		return spr\u2481.ᜀ((int)spr_u.ᜌ().Width, (int)spr_u.ᜌ().Height, (double)spr_u.ᜅ(), (double)spr_u.ᜈ());
	}

	// Token: 0x06001C76 RID: 7286 RVA: 0x0015C184 File Offset: 0x0015B184
	public static spr\u2481 ᜑ(byte[] A_0)
	{
		spr\u2481 spr_u;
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
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				spr_u = spr\u2075.ᜋ(memoryStream);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0077;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 0;
				}
				IL_0077:;
			}
			break;
		}
		}
		return spr_u;
	}

	// Token: 0x06001C77 RID: 7287 RVA: 0x0015C21C File Offset: 0x0015B21C
	public static spr\u2481 ᜋ(Stream A_0)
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
		BinaryReader binaryReader = new BinaryReader(A_0);
		binaryReader.ReadUInt16();
		int num = (int)sprṝ.ᜀ(binaryReader.ReadUInt16());
		int num2 = (int)sprṝ.ᜀ(binaryReader.ReadUInt16());
		int num3 = (int)sprṝ.ᜀ(binaryReader.ReadUInt16());
		int num4 = (int)sprṝ.ᜀ(binaryReader.ReadUInt16());
		int num5 = spr\u1AD4.ᜈ((double)(num4 - num2));
		int num6 = spr\u1AD4.ᜈ((double)(num3 - num));
		return spr\u2481.ᜀ(num2, num, num4, num3, num5, num6);
	}

	// Token: 0x06001C78 RID: 7288 RVA: 0x0015C2BC File Offset: 0x0015B2BC
	public static byte[] ᜀ(byte[] A_0, spr\u2481 A_1)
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
			switch (0)
			{
			}
			break;
		}
		MemoryStream memoryStream = new MemoryStream();
		byte[] array;
		try
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.Unicode);
			int num = 0;
			binaryWriter.Write(52695);
			num ^= 52695;
			binaryWriter.Write(39622);
			num ^= 39622;
			binaryWriter.Write(0);
			num = num;
			binaryWriter.Write((short)A_1.ᜌ());
			num ^= A_1.ᜌ();
			binaryWriter.Write((short)A_1.ᜉ());
			num ^= A_1.ᜉ();
			binaryWriter.Write((short)A_1.ᜐ());
			num ^= A_1.ᜐ();
			binaryWriter.Write((short)A_1.ᜂ());
			num ^= A_1.ᜂ();
			binaryWriter.Write((short)A_1.ᜄ());
			num ^= (int)A_1.ᜄ();
			binaryWriter.Write(0);
			num = num;
			binaryWriter.Write(0);
			num = num;
			binaryWriter.Write((ushort)num);
			binaryWriter.Write(A_0);
			array = memoryStream.ToArray();
		}
		finally
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					((IDisposable)memoryStream).Dispose();
					num2 = 2;
					continue;
				case 2:
					goto IL_0155;
				}
				if (memoryStream == null)
				{
					break;
				}
				num2 = 1;
			}
			IL_0155:;
		}
		return array;
	}

	// Token: 0x06001C79 RID: 7289 RVA: 0x0015C434 File Offset: 0x0015B434
	public static byte[] ᜐ(byte[] A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (spr\u2075.ᜅ(A_0))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			return A_0;
		}
		if (false)
		{
		}
		byte[] array = new byte[A_0.Length - 22];
		Array.Copy(A_0, 22, array, 0, array.Length);
		return array;
	}

	// Token: 0x06001C7A RID: 7290 RVA: 0x0015C498 File Offset: 0x0015B498
	public static byte[] ᜏ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream2;
			BinaryWriter binaryWriter;
			for (;;)
			{
				IL_0023:
				MemoryStream memoryStream = new MemoryStream(A_0);
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				spr\u1C8E spr_u1C8E = new spr\u1C8E();
				spr_u1C8E.ᜀ(binaryReader);
				sprᡅ sprᡅ = new sprᡅ();
				sprᡅ.ᜀ(binaryReader);
				memoryStream.Seek(-40L, SeekOrigin.Current);
				byte[] array = new byte[A_0.Length - 14];
				memoryStream.Read(array, 0, array.Length);
				int num = (array.Length + 26 + 1) / 2;
				memoryStream2 = new MemoryStream();
				binaryWriter = new BinaryWriter(memoryStream2);
				binaryWriter.Write(1);
				binaryWriter.Write(9);
				binaryWriter.Write(768);
				binaryWriter.Write((uint)(30 + num + 4 + 3));
				binaryWriter.Write(0);
				binaryWriter.Write((uint)num);
				binaryWriter.Write(0);
				binaryWriter.Write(4U);
				binaryWriter.Write(259);
				binaryWriter.Write(8);
				binaryWriter.Write(5U);
				binaryWriter.Write(523);
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(5U);
				binaryWriter.Write(524);
				binaryWriter.Write((ushort)(sprᡅ.ᜅ + 1));
				binaryWriter.Write((ushort)(sprᡅ.ᜉ + 1));
				binaryWriter.Write(3U);
				binaryWriter.Write(30);
				binaryWriter.Write(4U);
				binaryWriter.Write(263);
				binaryWriter.Write(4);
				binaryWriter.Write((uint)num);
				binaryWriter.Write(2881);
				binaryWriter.Write(13369376U);
				binaryWriter.Write((ushort)sprᡅ.ᜅ);
				binaryWriter.Write((ushort)sprᡅ.ᜉ);
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write((ushort)sprᡅ.ᜅ);
				binaryWriter.Write((ushort)sprᡅ.ᜉ);
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(array);
				for (;;)
				{
					IL_01F7:
					if (true)
					{
					}
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01F7;
							default:
								if (false)
								{
								}
								binaryWriter.Write(0);
								num2 = 2;
								continue;
							}
							break;
						case 1:
							if (spr\u1CC6.ᜀ((long)array.Length))
							{
								num2 = 0;
								continue;
							}
							goto IL_0261;
						case 2:
							goto IL_025F;
						}
						goto IL_0023;
					}
				}
			}
			IL_025F:
			IL_0261:
			binaryWriter.Write(4U);
			binaryWriter.Write(295);
			binaryWriter.Write(ushort.MaxValue);
			binaryWriter.Write(3U);
			binaryWriter.Write(0);
			binaryWriter.Close();
			return memoryStream2.ToArray();
		}
		}
	}

	// Token: 0x06001C7B RID: 7291 RVA: 0x0015C748 File Offset: 0x0015B748
	public static byte[] ᜁ(int A_0, int A_1)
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
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(1);
		binaryWriter.Write(9);
		binaryWriter.Write(768);
		binaryWriter.Write(26U);
		binaryWriter.Write(0);
		binaryWriter.Write(5U);
		binaryWriter.Write(0);
		binaryWriter.Write(4U);
		binaryWriter.Write(259);
		binaryWriter.Write(8);
		binaryWriter.Write(5U);
		binaryWriter.Write(523);
		binaryWriter.Write(0);
		binaryWriter.Write(0);
		binaryWriter.Write(5U);
		binaryWriter.Write(524);
		binaryWriter.Write((ushort)(A_0 + 1));
		binaryWriter.Write((ushort)(A_1 + 1));
		binaryWriter.Write(3U);
		binaryWriter.Write(0);
		binaryWriter.Close();
		return memoryStream.ToArray();
	}

	// Token: 0x06001C7C RID: 7292 RVA: 0x0015C844 File Offset: 0x0015B844
	public static Graphics ᜀ(Image A_0)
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
		return Graphics.FromImage(A_0);
	}

	// Token: 0x06001C7D RID: 7293 RVA: 0x0015C888 File Offset: 0x0015B888
	public static bool ᜀ(int A_0, int A_1)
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
		return A_0 * A_1 > 20971520;
	}

	// Token: 0x06001C7E RID: 7294 RVA: 0x0015C8D0 File Offset: 0x0015B8D0
	internal static double ᜀ(long A_0)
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
		return (double)A_0 / 39.37007874015748;
	}

	// Token: 0x06001C7F RID: 7295 RVA: 0x0015C918 File Offset: 0x0015B918
	internal static int ᜀ(double A_0)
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
		return (int)(A_0 * 39.37007874015748);
	}

	// Token: 0x06001C80 RID: 7296 RVA: 0x0015C960 File Offset: 0x0015B960
	public static StringCollection ᜎ(byte[] A_0)
	{
		for (;;)
		{
			FileFormat fileFormat = spr\u2075.\u171B(A_0);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					for (;;)
					{
						switch (fileFormat)
						{
						case FileFormat.Emf:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_005B;
							}
							break;
						case FileFormat.Wmf:
							goto IL_0072;
						}
						break;
					}
					num = 2;
					continue;
				case 1:
					goto IL_0081;
				case 2:
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_005B:
		if (false)
		{
		}
		return sprὥ.ᜀ(A_0);
		IL_0072:
		return spr\u24DD.ᜀ(A_0);
		IL_0081:
		return null;
	}

	// Token: 0x06001C81 RID: 7297 RVA: 0x0015C9F4 File Offset: 0x0015B9F4
	public static bool ᜍ(byte[] A_0)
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
		return spr\u1DA3.ᜀ(A_0);
	}

	// Token: 0x06001C82 RID: 7298 RVA: 0x0015CA38 File Offset: 0x0015BA38
	public static bool ᜊ(Stream A_0)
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
		return spr\u1DA3.ᜀ(A_0);
	}

	// Token: 0x06001C83 RID: 7299 RVA: 0x0015CA7C File Offset: 0x0015BA7C
	public static bool ᜌ(byte[] A_0)
	{
		bool flag;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				flag = spr\u2075.ᜉ(memoryStream);
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_0077;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 0;
				}
				IL_0077:;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x06001C84 RID: 7300 RVA: 0x0015CB14 File Offset: 0x0015BB14
	public static bool ᜉ(Stream A_0)
	{
		for (;;)
		{
			BinaryReader binaryReader = new BinaryReader(A_0);
			uint num = (uint)binaryReader.ReadUInt16();
			if (num != 55551U)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			return true;
		}
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06001C85 RID: 7301 RVA: 0x0015CB6C File Offset: 0x0015BB6C
	public static bool ᜋ(byte[] A_0)
	{
		bool flag;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				flag = spr\u2075.ᜈ(memoryStream);
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 1:
						((IDisposable)memoryStream).Dispose();
						num = 0;
						continue;
					}
					if (memoryStream == null)
					{
						goto IL_0079;
					}
					num = 1;
				}
				IL_006F:
				if (true)
				{
				}
				IL_0079:;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x06001C86 RID: 7302 RVA: 0x0015CC04 File Offset: 0x0015BC04
	public static bool ᜈ(Stream A_0)
	{
		for (;;)
		{
			IL_0018:
			BinaryReader binaryReader = new BinaryReader(A_0);
			uint num = binaryReader.ReadUInt32();
			for (;;)
			{
				IL_0026:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0026;
						default:
						{
							if (false)
							{
							}
							if (num != 1196314761U)
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							uint num3 = binaryReader.ReadUInt32();
							num2 = 3;
							continue;
						}
						}
						break;
					case 1:
						return false;
					case 2:
						return false;
					case 3:
					{
						uint num3;
						if (num3 != 169478669U)
						{
							num2 = 1;
							continue;
						}
						return true;
					}
					}
					goto IL_0018;
				}
			}
		}
		return false;
	}

	// Token: 0x06001C87 RID: 7303 RVA: 0x0015CCA8 File Offset: 0x0015BCA8
	public static bool ᜊ(byte[] A_0)
	{
		bool flag;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				flag = spr\u2075.ᜇ(memoryStream);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)memoryStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0077;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 1;
				}
				IL_0077:;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x06001C88 RID: 7304 RVA: 0x0015CD40 File Offset: 0x0015BD40
	public static bool ᜇ(Stream A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				BinaryReader binaryReader = new BinaryReader(A_0);
				uint num = (uint)binaryReader.ReadUInt16();
				int num2 = 21;
				for (;;)
				{
					uint num4;
					uint num6;
					bool flag;
					switch (num2)
					{
					case 0:
					{
						uint num3;
						if (num3 != 0U)
						{
							num2 = 20;
							continue;
						}
						goto IL_01C7;
					}
					case 1:
						num2 = 24;
						continue;
					case 2:
						return false;
					case 3:
						num2 = 7;
						continue;
					case 4:
					{
						if (num4 != 1U)
						{
							num2 = 2;
							continue;
						}
						uint num5 = (uint)binaryReader.ReadUInt16();
						num2 = 25;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02E7;
						default:
						{
							if (false)
							{
							}
							uint num5;
							if (num5 != 8U)
							{
								num2 = 12;
								continue;
							}
							goto IL_02FF;
						}
						}
						break;
					case 6:
						num2 = 5;
						continue;
					case 7:
					{
						uint num5;
						if (num5 != 24U)
						{
							num2 = 15;
							continue;
						}
						goto IL_02FF;
					}
					case 8:
						return false;
					case 9:
						goto IL_02E7;
					case 10:
					{
						uint num5;
						if (num5 != 32U)
						{
							num2 = 8;
							continue;
						}
						goto IL_02FF;
					}
					case 11:
						if (num6 < 16U)
						{
							num2 = 17;
							continue;
						}
						goto IL_0286;
					case 12:
						num2 = 16;
						continue;
					case 13:
						num2 = 11;
						continue;
					case 14:
						goto IL_00E2;
					case 15:
						num2 = 10;
						continue;
					case 16:
					{
						uint num5;
						if (num5 != 16U)
						{
							num2 = 3;
							continue;
						}
						goto IL_02FF;
					}
					case 17:
						return false;
					case 18:
						return false;
					case 19:
						return false;
					case 20:
						num2 = 23;
						continue;
					case 21:
					{
						if (num != 19778U)
						{
							num2 = 19;
							continue;
						}
						uint num3 = binaryReader.ReadUInt32();
						binaryReader.ReadUInt32();
						uint num7 = binaryReader.ReadUInt32();
						num2 = 0;
						continue;
					}
					case 22:
						goto IL_00E2;
					case 23:
					{
						uint num3;
						uint num7;
						if (num7 > num3)
						{
							num2 = 18;
							continue;
						}
						goto IL_01C7;
					}
					case 24:
					{
						uint num5;
						if (num5 != 4U)
						{
							num2 = 6;
							continue;
						}
						goto IL_02FF;
					}
					case 25:
					{
						uint num5;
						if (num5 != 1U)
						{
							num2 = 1;
							continue;
						}
						goto IL_02FF;
					}
					case 26:
						if (flag)
						{
							num2 = 9;
							continue;
						}
						binaryReader.ReadInt32();
						binaryReader.ReadInt32();
						num2 = 14;
						continue;
					case 27:
						if (!flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_0286;
					}
					break;
					IL_00E2:
					num4 = (uint)binaryReader.ReadUInt16();
					num2 = 4;
					continue;
					IL_01C7:
					num6 = binaryReader.ReadUInt32();
					flag = num6 == 12U;
					num2 = 27;
					continue;
					IL_0286:
					num2 = 26;
					continue;
					IL_02E7:
					binaryReader.ReadUInt32();
					num2 = 22;
				}
			}
			return false;
			IL_02FF:
			if (true)
			{
			}
			return true;
		}
	}

	// Token: 0x06001C89 RID: 7305 RVA: 0x0015D058 File Offset: 0x0015C058
	public static bool ᜉ(byte[] A_0)
	{
		bool flag;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				if (true)
				{
				}
				flag = spr\u2075.ᜆ(memoryStream);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0077;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num = 1;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 2;
				}
				IL_0077:;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x06001C8A RID: 7306 RVA: 0x0015D0F0 File Offset: 0x0015C0F0
	public static bool ᜆ(Stream A_0)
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
		BinaryReader binaryReader = new BinaryReader(A_0);
		int num = binaryReader.ReadInt32() & 16777215;
		return num == 4606279;
	}

	// Token: 0x06001C8B RID: 7307 RVA: 0x0015D148 File Offset: 0x0015C148
	public static bool ᜈ(byte[] A_0)
	{
		if (true)
		{
		}
		bool flag;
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
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				flag = spr\u2075.ᜅ(memoryStream);
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_0077;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 0;
				}
				IL_0077:;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x06001C8C RID: 7308 RVA: 0x0015D1E0 File Offset: 0x0015C1E0
	public static bool ᜅ(Stream A_0)
	{
		for (;;)
		{
			BinaryReader binaryReader = new BinaryReader(A_0);
			binaryReader.ReadUInt16();
			binaryReader.ReadUInt16();
			binaryReader.ReadUInt16();
			binaryReader.ReadUInt16();
			binaryReader.ReadUInt16();
			int num = (int)sprṝ.ᜀ(binaryReader.ReadUInt16());
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00D3:
				if (num != 17)
				{
					return false;
				}
				num2 = 4;
				break;
			default:
				if (false)
				{
				}
				num2 = 1;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return true;
				case 1:
					if (num == 273)
					{
						num2 = 2;
						continue;
					}
					num2 = 5;
					continue;
				case 2:
					goto IL_009A;
				case 3:
				{
					int num3;
					if (num3 == 767)
					{
						num2 = 0;
						continue;
					}
					return false;
				}
				case 4:
				{
					int num3 = (int)sprṝ.ᜀ(binaryReader.ReadUInt16());
					num2 = 3;
					continue;
				}
				case 5:
					goto IL_00D3;
				}
				break;
			}
		}
		IL_009A:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x06001C8D RID: 7309 RVA: 0x0015D2E0 File Offset: 0x0015C2E0
	public static bool ᜇ(byte[] A_0)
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
			switch (0)
			{
			}
			break;
		}
		MemoryStream memoryStream = new MemoryStream(A_0);
		bool flag;
		try
		{
			for (;;)
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				uint num = (uint)binaryReader.ReadUInt16();
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0088;
					case 1:
						goto IL_0095;
					case 2:
						if (num != 40U)
						{
							num2 = 3;
							continue;
						}
						flag = true;
						num2 = 1;
						continue;
					case 3:
						flag = false;
						num2 = 0;
						continue;
					}
					break;
				}
			}
			IL_0088:
			IL_0095:;
		}
		finally
		{
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DA;
				case 2:
					((IDisposable)memoryStream).Dispose();
					num2 = 0;
					continue;
				}
				if (memoryStream == null)
				{
					break;
				}
				num2 = 2;
			}
			IL_00DA:;
		}
		return flag;
	}

	// Token: 0x06001C8E RID: 7310 RVA: 0x0015D3DC File Offset: 0x0015C3DC
	public static bool ᜆ(byte[] A_0)
	{
		bool flag;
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
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream(A_0);
			try
			{
				flag = spr\u2075.ᜄ(memoryStream);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0077;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num = 0;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 2;
				}
				IL_0077:;
			}
			break;
		}
		}
		return flag;
	}

	// Token: 0x06001C8F RID: 7311 RVA: 0x0015D474 File Offset: 0x0015C474
	public static bool ᜄ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			for (;;)
			{
				int num2;
				int num4;
				BinaryReader binaryReader;
				switch (num)
				{
				case 0:
					return false;
				case 1:
					if (num2 != 1)
					{
						num = 0;
						continue;
					}
					goto IL_0060;
				case 2:
					goto IL_007E;
				case 4:
					return false;
				case 5:
					return false;
				case 6:
					num = 1;
					continue;
				case 7:
				{
					int num3;
					if (num3 != 0)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					return true;
				}
				case 8:
				{
					if (num4 != 9)
					{
						num = 2;
						continue;
					}
					binaryReader.ReadInt16();
					binaryReader.ReadInt32();
					binaryReader.ReadInt16();
					binaryReader.ReadInt32();
					int num3 = (int)binaryReader.ReadInt16();
					num = 7;
					continue;
				}
				case 9:
					if (num2 != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0060;
				}
				if (A_0.Length < 18L)
				{
					num = 5;
					continue;
				}
				binaryReader = new BinaryReader(A_0);
				num2 = (int)binaryReader.ReadInt16();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					num = 9;
					continue;
				}
				IL_0060:
				num4 = (int)binaryReader.ReadInt16();
				num = 8;
			}
			return false;
			IL_007E:
			return false;
		}
		}
	}

	// Token: 0x06001C90 RID: 7312 RVA: 0x0015D5C4 File Offset: 0x0015C5C4
	public static bool ᜅ(byte[] A_0)
	{
		if (true)
		{
		}
		bool flag;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return flag;
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream(A_0);
		try
		{
			flag = spr\u2075.ᜃ(memoryStream);
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((IDisposable)memoryStream).Dispose();
					num = 1;
					continue;
				case 1:
					goto IL_0077;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 0;
			}
			IL_0077:;
		}
		return flag;
	}

	// Token: 0x06001C91 RID: 7313 RVA: 0x0015D65C File Offset: 0x0015C65C
	public static bool ᜃ(Stream A_0)
	{
		for (;;)
		{
			BinaryReader binaryReader = new BinaryReader(A_0);
			uint num = binaryReader.ReadUInt32();
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005E:
				num2 = (int)binaryReader.ReadInt16();
				num3 = 2;
				break;
			default:
				if (false)
				{
				}
				num3 = 3;
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return false;
				case 1:
					return false;
				case 2:
					if (true)
					{
					}
					if (num2 != 0)
					{
						num3 = 0;
						continue;
					}
					return true;
				case 3:
					if (num != 2596720087U)
					{
						num3 = 1;
						continue;
					}
					goto IL_005E;
				}
				break;
			}
		}
		return false;
	}

	// Token: 0x06001C92 RID: 7314 RVA: 0x0015D6FC File Offset: 0x0015C6FC
	public static bool ᜄ(byte[] A_0)
	{
		if (!spr\u2075.ᜆ(A_0))
		{
			for (;;)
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
					goto IL_0028;
				}
			}
			IL_0028:
			if (false)
			{
			}
			return spr\u2075.ᜅ(A_0);
		}
		return true;
	}

	// Token: 0x06001C93 RID: 7315 RVA: 0x0015D74C File Offset: 0x0015C74C
	public static bool ᜃ(byte[] A_0)
	{
		if (true)
		{
		}
		bool flag;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return flag;
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream(A_0);
		try
		{
			flag = spr\u2075.ᜂ(memoryStream);
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((IDisposable)memoryStream).Dispose();
					num = 1;
					continue;
				case 1:
					goto IL_0077;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 0;
			}
			IL_0077:;
		}
		return flag;
	}

	// Token: 0x06001C94 RID: 7316 RVA: 0x0015D7E4 File Offset: 0x0015C7E4
	public static bool ᜂ(Stream A_0)
	{
		for (;;)
		{
			BinaryReader binaryReader = new BinaryReader(A_0);
			uint num = binaryReader.ReadUInt32();
			uint num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005A:
				binaryReader.BaseStream.Position = 40L;
				num2 = binaryReader.ReadUInt32();
				num3 = 3;
				break;
			default:
				if (false)
				{
				}
				num3 = 1;
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return false;
				case 1:
					if (num != 1U)
					{
						num3 = 2;
						continue;
					}
					goto IL_005A;
				case 2:
					return false;
				case 3:
					if (true)
					{
					}
					if (num2 != 1179469088U)
					{
						num3 = 0;
						continue;
					}
					return true;
				}
				break;
			}
		}
		return false;
	}

	// Token: 0x06001C95 RID: 7317 RVA: 0x0015D894 File Offset: 0x0015C894
	public static bool ᜀ(FileFormat A_0)
	{
		if (A_0 != FileFormat.Wmf)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_001C;
				}
			}
			IL_001C:
			if (false)
			{
			}
			if (true)
			{
			}
			return A_0 == FileFormat.Emf;
		}
		return true;
	}

	// Token: 0x06001C96 RID: 7318 RVA: 0x0015D8DC File Offset: 0x0015C8DC
	public static bool ᜂ(byte[] A_0)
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
		return spr\u2075.ᜀ(spr\u2075.\u171B(A_0));
	}

	// Token: 0x06001C97 RID: 7319 RVA: 0x0015D924 File Offset: 0x0015C924
	public static bool ᜁ(Stream A_0)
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
		return spr\u2075.ᜁ(spr\u1CC6.ᜀ(A_0, 4));
	}

	// Token: 0x06001C98 RID: 7320 RVA: 0x0015D96C File Offset: 0x0015C96C
	public static bool ᜁ(byte[] A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0069;
			case 1:
				if (A_0[0] == 37)
				{
					num = 2;
					continue;
				}
				goto IL_0084;
			case 2:
				if (true)
				{
				}
				num = 6;
				continue;
			case 3:
				if (A_0[2] == 68)
				{
					goto IL_0061;
				}
				goto IL_0084;
			case 5:
				num = 3;
				continue;
			case 6:
				if (A_0[1] == 80)
				{
					num = 5;
					continue;
				}
				goto IL_0084;
			case 7:
				num = 1;
				continue;
			}
			if (A_0 != null)
			{
				num = 7;
				continue;
			}
			return false;
			IL_0061:
			num = 0;
			continue;
			IL_0084:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0061;
			default:
				goto IL_009A;
			}
		}
		IL_0069:
		return A_0[3] == 70;
		IL_009A:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06001C99 RID: 7321 RVA: 0x0015DA44 File Offset: 0x0015CA44
	public static bool ᜀ(byte[] A_0)
	{
		if (true)
		{
		}
		bool flag;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return flag;
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream(A_0);
		try
		{
			flag = spr\u2075.ᜀ(memoryStream);
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((IDisposable)memoryStream).Dispose();
					num = 1;
					continue;
				case 1:
					goto IL_0077;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 0;
			}
			IL_0077:;
		}
		return flag;
	}

	// Token: 0x06001C9A RID: 7322 RVA: 0x0015DADC File Offset: 0x0015CADC
	public static bool ᜀ(Stream A_0)
	{
		int num = 7;
		if (true)
		{
		}
		spr\u2611 spr_u = new spr\u2611(A_0);
		spr_u.ᜌ();
		if (!spr_u.ᜀ(PdfNamedAction.b("름\uf486ﾈ\uec8a", num)))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_004C;
				}
			}
			IL_004C:
			if (false)
			{
			}
			return spr_u.ᜀ(PdfNamedAction.b("름풆\udf88첊", num));
		}
		return true;
	}

	// Token: 0x04001959 RID: 6489
	private const double ᜀ = 39.37007874015748;

	// Token: 0x0400195A RID: 6490
	public const float ᜁ = 96f;

	// Token: 0x0400195B RID: 6491
	public const int ᜂ = 300;
}

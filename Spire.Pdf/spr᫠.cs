using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x020006F2 RID: 1778
internal class spr\u1AE0 : sprẍ
{
	// Token: 0x06003447 RID: 13383 RVA: 0x002ADEE8 File Offset: 0x002ACEE8
	public spr\u1AE0(int A_0, sprά A_1, WarningSourceCore A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x06003448 RID: 13384 RVA: 0x002ADF00 File Offset: 0x002ACF00
	internal override bool ᜀ(byte[] A_0)
	{
		for (;;)
		{
			IL_0014:
			int num;
			FileFormat fileFormat2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006B:
				num = 2;
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				FileFormat fileFormat = spr\u2075.\u171B(A_0);
				fileFormat2 = fileFormat;
				num = 1;
				break;
			}
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008E;
				case 1:
					goto IL_0053;
				case 2:
					num = 0;
					continue;
				}
				goto IL_0014;
			}
			IL_0053:
			switch (fileFormat2)
			{
			case FileFormat.Jpeg:
				goto IL_007C;
			case FileFormat.Png:
				goto IL_0075;
			case FileFormat.Bmp:
				return false;
			case FileFormat.Tiff:
				goto IL_0090;
			}
			goto IL_006B;
		}
		IL_0075:
		return spr\u1AE0.ᜂ(A_0);
		IL_007C:
		return spr\u1AE0.ᜃ(A_0);
		IL_008E:
		return false;
		IL_0090:
		return spr\u1AE0.ᜁ(A_0);
	}

	// Token: 0x06003449 RID: 13385 RVA: 0x002ADFA8 File Offset: 0x002ACFA8
	internal override bool ᜀ(FileFormat A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (A_0)
					{
					case FileFormat.Jpeg:
					case FileFormat.Png:
					case FileFormat.Tiff:
						return true;
					case FileFormat.Bmp:
						return false;
					}
					goto IL_003E;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003E;
					default:
						goto IL_0072;
					}
					break;
				case 2:
					num = 1;
					continue;
				}
				break;
				IL_003E:
				num = 2;
			}
		}
		return true;
		IL_0072:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x0600344A RID: 13386 RVA: 0x002AE030 File Offset: 0x002AD030
	internal static bool ᜃ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream = new MemoryStream(A_0);
			bool flag;
			try
			{
				for (;;)
				{
					spr\u25CD spr_u25CD = new spr\u25CD(memoryStream);
					spr_u25CD.ᜆ();
					ushort num = spr_u25CD.ᜆ();
					int num2 = 5;
					for (;;)
					{
						ushort num4;
						switch (num2)
						{
						case 0:
							if ((num & 65520) == 65472)
							{
								num2 = 9;
								continue;
							}
							goto IL_00A4;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B1;
							default:
								if (false)
								{
								}
								goto IL_00DA;
							}
							break;
						case 2:
						{
							ushort num3 = spr_u25CD.ᜆ();
							memoryStream.Seek((long)(num3 - 2), SeekOrigin.Current);
							num = spr_u25CD.ᜆ();
							num2 = 1;
							continue;
						}
						case 3:
							goto IL_01B1;
						case 4:
							if (num != 65484)
							{
								num2 = 11;
								continue;
							}
							goto IL_00A4;
						case 5:
							goto IL_00DA;
						case 6:
							if (num != 65476)
							{
								num2 = 13;
								continue;
							}
							goto IL_00A4;
						case 7:
							switch (num4)
							{
							case 65504:
							case 65505:
							case 65506:
								goto IL_0127;
							default:
								num2 = 14;
								continue;
							}
							break;
						case 8:
							goto IL_0136;
						case 9:
							num2 = 6;
							continue;
						case 10:
							switch (num4)
							{
							case 65517:
							case 65518:
								goto IL_0127;
							default:
								num2 = 3;
								continue;
							}
							break;
						case 11:
							num2 = 12;
							continue;
						case 12:
							goto IL_01CB;
						case 13:
							num2 = 4;
							continue;
						case 14:
							num2 = 10;
							continue;
						}
						break;
						IL_00A4:
						num4 = num;
						num2 = 7;
						continue;
						IL_00DA:
						num2 = 0;
						continue;
						IL_0127:
						flag = true;
						num2 = 8;
						continue;
						IL_01B1:
						num2 = 2;
					}
				}
				IL_0136:
				return flag;
				IL_01CB:
				return false;
			}
			finally
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_020B;
					case 1:
						((IDisposable)memoryStream).Dispose();
						num2 = 0;
						continue;
					}
					if (memoryStream == null)
					{
						goto IL_0215;
					}
					num2 = 1;
				}
				IL_020B:
				if (true)
				{
				}
				IL_0215:;
			}
			return flag;
		}
		}
	}

	// Token: 0x0600344B RID: 13387 RVA: 0x002AE274 File Offset: 0x002AD274
	internal static bool ᜂ(byte[] A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream = new MemoryStream(A_0);
			bool flag3;
			try
			{
				for (;;)
				{
					spr\u25CD spr_u25CD = new spr\u25CD(memoryStream);
					memoryStream.Position = 8L;
					string text = "";
					string text2 = "";
					bool flag = true;
					int num2 = 9;
					for (;;)
					{
						string text3;
						bool flag2;
						switch (num2)
						{
						case 0:
							goto IL_01F7;
						case 1:
						{
							if (memoryStream.Position > memoryStream.Length - 8L)
							{
								num2 = 3;
								continue;
							}
							uint num3 = spr_u25CD.ᜄ();
							text3 = new string(spr_u25CD.ᜀ(4));
							num2 = 7;
							continue;
						}
						case 2:
							flag2 = text2 == PdfNamedAction.b("쒌쪎\udf90힒", num);
							goto IL_01E9;
						case 3:
							goto IL_0107;
						case 4:
							goto IL_01B8;
						case 5:
							flag2 = false;
							goto IL_01E9;
						case 6:
						{
							uint num3;
							if (memoryStream.Position + (long)((ulong)num3) + 4L <= memoryStream.Length)
							{
								num2 = 11;
								continue;
							}
							goto IL_0107;
						}
						case 7:
							if (flag)
							{
								num2 = 12;
								continue;
							}
							goto IL_0183;
						case 8:
							goto IL_0183;
						case 9:
							goto IL_01B8;
						case 10:
							if (!(text == PdfNamedAction.b("쒌잎햐솒", num)))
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
									num2 = 5;
									continue;
								}
							}
							num2 = 13;
							continue;
						case 11:
						{
							uint num3;
							memoryStream.Seek((long)((ulong)(num3 + 4U)), SeekOrigin.Current);
							num2 = 4;
							continue;
						}
						case 12:
							text = text3;
							flag = false;
							num2 = 8;
							continue;
						case 13:
							num2 = 2;
							continue;
						}
						break;
						IL_0107:
						num2 = 10;
						continue;
						IL_0183:
						text2 = text3;
						num2 = 6;
						continue;
						IL_01B8:
						num2 = 1;
						continue;
						IL_01E9:
						flag3 = flag2;
						num2 = 0;
					}
				}
				IL_01F7:;
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_023C;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_023C:;
			}
			return flag3;
		}
		}
	}

	// Token: 0x0600344C RID: 13388 RVA: 0x002AE4E0 File Offset: 0x002AD4E0
	internal static bool ᜁ(byte[] A_0)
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
		return spr_u1DA.ᜊ();
	}
}

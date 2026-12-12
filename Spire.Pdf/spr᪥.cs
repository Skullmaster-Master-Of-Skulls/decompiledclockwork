using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000464 RID: 1124
internal class spr\u1AA5 : spr\u2094
{
	// Token: 0x06001CD1 RID: 7377 RVA: 0x0015F3B0 File Offset: 0x0015E3B0
	internal spr\u1AA5(Stream A_0, sprᦆ A_1)
	{
		this.ᜁ = A_0;
		this.ᜀ = A_1;
	}

	// Token: 0x06001CD2 RID: 7378 RVA: 0x0015F3D4 File Offset: 0x0015E3D4
	internal void ᜂ()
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
		for (;;)
		{
			spr\u2094 spr_u = sprᤁ.ᜀ(this.ᜁ, this.ᜀ.ᜇ, this.ᜀ.ᜍ, this.ᜀ.ᜅ);
			byte[] array = new byte[512];
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(array), Encoding.Unicode);
			uint num = 0U;
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0142;
				case 1:
					goto IL_00D3;
				case 2:
				{
					int num3;
					if (num3 >= 128)
					{
						num2 = 3;
						continue;
					}
					base.ᜁ(binaryReader.ReadUInt32());
					num3++;
					num2 = 5;
					continue;
				}
				case 3:
					num += 1U;
					num2 = 7;
					continue;
				case 4:
					return;
				case 5:
					goto IL_00D3;
				case 6:
				{
					if ((ulong)num >= (ulong)((long)this.ᜀ.ᜇ))
					{
						num2 = 4;
						continue;
					}
					this.ᜁ.Position = sprᢧ.ᜀ(spr_u.ᜀ(num), true);
					this.ᜁ.Read(array, 0, 512);
					binaryReader.BaseStream.Position = 0L;
					int num3 = 0;
					num2 = 1;
					continue;
				}
				case 7:
					goto IL_0142;
				}
				break;
				IL_00D3:
				num2 = 2;
				continue;
				IL_0142:
				num2 = 6;
			}
		}
	}

	// Token: 0x06001CD3 RID: 7379 RVA: 0x0015F570 File Offset: 0x0015E570
	[Conditional("DEBUG")]
	internal void ᜀ()
	{
		int num = 14;
		StreamWriter streamWriter = new StreamWriter(PdfNamedAction.b("좋뒍첏\uea91몓歹\uf797ﶙ", num));
		try
		{
			for (;;)
			{
				uint num2 = 0U;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00EB;
					case 1:
						if ((ulong)num2 >= (ulong)((long)base.ᜃ()))
						{
							if (true)
							{
							}
							num3 = 2;
							continue;
						}
						streamWriter.WriteLine(string.Format(PdfNamedAction.b("\uf78b뺍\ued8f늑\uef93ꞕ\ue597몙겛\ue69d\udb9f邡麣ﺥ邧\ud7a9", num), num2, base.ᜀ(num2), base.ᜀ(num2)));
						num2 += 1U;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004F;
						default:
							if (false)
							{
							}
							num3 = 3;
							continue;
						}
						break;
					case 2:
						num3 = 0;
						continue;
					case 3:
						goto IL_00B5;
					case 4:
						goto IL_004F;
					}
					break;
					IL_00B5:
					num3 = 1;
					continue;
					IL_004F:
					goto IL_00B5;
				}
			}
			IL_00EB:;
		}
		finally
		{
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					((IDisposable)streamWriter).Dispose();
					num3 = 1;
					continue;
				case 1:
					goto IL_0124;
				}
				if (streamWriter == null)
				{
					break;
				}
				num3 = 0;
			}
			IL_0124:;
		}
	}

	// Token: 0x06001CD4 RID: 7380 RVA: 0x0015F6B4 File Offset: 0x0015E6B4
	internal void ᜁ()
	{
		switch (0)
		{
		default:
		{
			BinaryWriter binaryWriter;
			uint num;
			int num6;
			for (;;)
			{
				MemoryStream memoryStream = base.ᜄ();
				binaryWriter = new BinaryWriter(this.ᜁ, Encoding.Unicode);
				num = sprᢧ.ᜀ(this.ᜁ.Position, true);
				int num2 = base.ᜃ();
				int num3 = spr\u1CC6.ᜁ((long)num2, 128);
				num3 = spr\u1CC6.ᜁ((long)(num2 + num3), 128);
				this.ᜁ.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
				int num4 = 0;
				int num5 = 8;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						goto IL_0105;
					case 1:
						if (num4 >= num3)
						{
							num5 = 5;
							continue;
						}
						binaryWriter.Write(4294967293U);
						num4++;
						num5 = 7;
						continue;
					case 2:
						goto IL_014B;
					case 3:
						if (num6 > 109)
						{
							num5 = 9;
							continue;
						}
						goto IL_0242;
					case 4:
					{
						int num7;
						int num8;
						if (num7 >= num8)
						{
							num5 = 10;
							continue;
						}
						binaryWriter.Write(4294967293U);
						num7++;
						num5 = 0;
						continue;
					}
					case 5:
						goto IL_01EA;
					case 6:
					{
						int num8;
						int num9;
						if (num9 >= num8)
						{
							num5 = 13;
							continue;
						}
						binaryWriter.Write(4294967292U);
						num9++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01EA;
						default:
							if (false)
							{
							}
							num5 = 14;
							continue;
						}
						break;
					}
					case 7:
						goto IL_0128;
					case 8:
						goto IL_0128;
					case 9:
					{
						int num8 = spr\u1CC6.ᜁ((long)(num6 - 109), 127);
						int num7 = 0;
						num5 = 11;
						continue;
					}
					case 10:
					{
						int num9 = 0;
						num5 = 2;
						continue;
					}
					case 11:
						goto IL_0105;
					case 12:
						goto IL_01C5;
					case 13:
					{
						int num8;
						num6 = spr\u1CC6.ᜁ((long)(num2 + num3 + num8), 128);
						num5 = 12;
						continue;
					}
					case 14:
						goto IL_014B;
					}
					break;
					IL_0105:
					num5 = 4;
					continue;
					IL_0128:
					num5 = 1;
					continue;
					IL_014B:
					num5 = 6;
					continue;
					IL_01EA:
					num6 = spr\u1CC6.ᜁ((long)(num2 + num3), 128);
					if (true)
					{
					}
					num5 = 3;
				}
			}
			IL_01C5:
			IL_0242:
			this.ᜀ.ᜇ = num6;
			sprᢧ.ᜀ(binaryWriter);
			sprᤁ.ᜀ(this.ᜁ, num, num6, this.ᜀ);
			return;
		}
		}
	}

	// Token: 0x04001976 RID: 6518
	private new readonly sprᦆ ᜀ;

	// Token: 0x04001977 RID: 6519
	private new readonly Stream ᜁ;
}

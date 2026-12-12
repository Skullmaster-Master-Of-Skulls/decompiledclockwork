using System;
using System.IO;
using Spire.Pdf.General.Paper.Base;

// Token: 0x020006F1 RID: 1777
internal abstract class sprẍ
{
	// Token: 0x06003441 RID: 13377 RVA: 0x002ADAF8 File Offset: 0x002ACAF8
	protected sprẍ(int A_0, sprά A_1, WarningSourceCore A_2)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
	}

	// Token: 0x06003442 RID: 13378 RVA: 0x002ADB28 File Offset: 0x002ACB28
	internal byte[] ᜄ(byte[] A_0)
	{
		if (!this.ᜀ(A_0))
		{
			try
			{
				spr\u2091 spr_u = new spr\u2091(A_0);
				try
				{
					return this.ᜀ(spr_u);
				}
				finally
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0083;
							default:
								if (false)
								{
								}
								((IDisposable)spr_u).Dispose();
								num = 2;
								continue;
							}
							break;
						case 2:
							goto IL_0083;
						}
						if (spr_u == null)
						{
							break;
						}
						num = 1;
					}
					IL_0083:;
				}
			}
			catch
			{
				return spr\u1CC6.ᜁ();
			}
			return A_0;
		}
		if (true)
		{
		}
		return A_0;
	}

	// Token: 0x06003443 RID: 13379 RVA: 0x002ADBE4 File Offset: 0x002ACBE4
	internal byte[] ᜀ(spr\u2091 A_0)
	{
		MemoryStream memoryStream;
		for (;;)
		{
			memoryStream = new MemoryStream();
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00F1;
				case 1:
					goto IL_0144;
				case 2:
					goto IL_012F;
				case 3:
					goto IL_010A;
				case 4:
					if (this.ᜀ(FileFormat.Png))
					{
						num = 10;
						continue;
					}
					goto IL_0067;
				case 5:
					A_0.ᜀ(memoryStream, A_0.ᜎ());
					num = 0;
					continue;
				case 6:
					if (this.ᜀ(A_0.ᜎ()))
					{
						num = 5;
						continue;
					}
					num = 9;
					continue;
				case 7:
					if (true)
					{
					}
					if (A_0.ᜎ() != FileFormat.Unknown)
					{
						num = 8;
						continue;
					}
					goto IL_0146;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_012F;
					default:
						if (false)
						{
						}
						spr\u17D1.ᜁ(A_0.ᜎ());
						num = 3;
						continue;
					}
					break;
				case 9:
					if (A_0.ᜎ() == FileFormat.Gif)
					{
						num = 2;
						continue;
					}
					goto IL_0067;
				case 10:
					A_0.ᜀ(memoryStream, FileFormat.Png);
					num = 1;
					continue;
				}
				break;
				IL_0067:
				A_0.ᜀ(memoryStream, this.ᜀ);
				num = 7;
				continue;
				IL_012F:
				num = 4;
			}
		}
		IL_00F1:
		IL_010A:
		IL_0144:
		IL_0146:
		return spr\u1CC6.ᜀ(memoryStream);
	}

	// Token: 0x06003444 RID: 13380 RVA: 0x002ADD40 File Offset: 0x002ACD40
	internal byte[] ᜀ(byte[] A_0, sprᢕ A_1)
	{
		try
		{
			int num = 1;
			for (;;)
			{
				spr\u2091 spr_u;
				switch (num)
				{
				case 0:
					if (A_1.ᜃ())
					{
						num = 3;
						continue;
					}
					goto IL_00D1;
				case 2:
					num = 0;
					continue;
				case 3:
					goto IL_009C;
				case 4:
					try
					{
						A_0 = this.ᜀ(spr_u);
						goto IL_00D1;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0099;
								default:
									if (false)
									{
									}
									((IDisposable)spr_u).Dispose();
									num = 2;
									continue;
								}
								break;
							case 2:
								goto IL_0099;
							}
							if (spr_u == null)
							{
								break;
							}
							num = 1;
						}
						IL_0099:;
					}
					goto IL_009C;
				case 5:
					goto IL_00DC;
				}
				if (A_1 != null)
				{
					num = 2;
					continue;
				}
				goto IL_00D1;
				IL_009C:
				spr_u = A_1.ᜀ(A_0);
				num = 4;
				continue;
				IL_00D1:
				num = 5;
			}
			IL_00DC:;
		}
		catch (Exception)
		{
		}
		if (true)
		{
		}
		return A_0;
	}

	// Token: 0x06003445 RID: 13381 RVA: 0x002ADE60 File Offset: 0x002ACE60
	internal virtual bool ᜀ(byte[] A_0)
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
		FileFormat fileFormat = spr\u2075.\u171B(A_0);
		return this.ᜀ(fileFormat);
	}

	// Token: 0x06003446 RID: 13382 RVA: 0x002ADEAC File Offset: 0x002ACEAC
	internal virtual bool ᜀ(FileFormat A_0)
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
		return false;
	}

	// Token: 0x0400289B RID: 10395
	private readonly int ᜀ = 95;

	// Token: 0x0400289C RID: 10396
	private readonly sprά ᜁ;

	// Token: 0x0400289D RID: 10397
	private readonly WarningSourceCore ᜂ;
}

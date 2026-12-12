using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000A69 RID: 2665
internal class spr\u206D : spr\u1778
{
	// Token: 0x0600530B RID: 21259 RVA: 0x0042A9F4 File Offset: 0x004299F4
	public new static spr\u206D ᜀ(spr\u25CD A_0)
	{
		int num = 2;
		for (;;)
		{
			spr\u206D spr_u206D = new spr\u206D();
			spr_u206D.ᜀ = A_0.ᜅ();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return spr_u206D;
				case 1:
				{
					ushort num3 = A_0.ᜆ();
					spr_u206D.ᜆ = A_0.ᜁ((int)num3);
					num2 = 0;
					continue;
				}
				case 2:
					if (spr_u206D.ᜀ < 0)
					{
						spr_u206D.ᜂ = A_0.ᜅ();
						spr_u206D.ᜄ = A_0.ᜅ();
						spr_u206D.ᜁ = A_0.ᜅ();
						spr_u206D.ᜃ = A_0.ᜅ();
						spr_u206D.ᜁ(A_0);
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
					}
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 3:
					goto IL_0058;
				case 4:
					if (spr_u206D.ᜈ)
					{
						num2 = 1;
						continue;
					}
					return spr_u206D;
				}
				break;
			}
		}
		IL_0058:
		throw new InvalidOperationException(PdfNamedAction.b("쥿\uec81\uf283\ue785\ue487\ue389\ue88b꺍\uf38f\ufd91望\ue295\uf797\uef99\uee9b\ued9d肟첡톣쮥쪧쾩\udeab肭", num));
	}

	// Token: 0x0600530C RID: 21260 RVA: 0x0042AB14 File Offset: 0x00429B14
	public new void ᜁ(spr\u25CD A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				for (;;)
				{
					spr\u24E2 spr_u24E = new spr\u24E2(memoryStream);
					int num = 1;
					for (;;)
					{
						ushort num2;
						switch (num)
						{
						case 0:
							this.ᜈ = spr\u206D.ᜀ(num2);
							this.ᜇ = memoryStream.ToArray();
							num = 2;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A8;
							default:
								if (false)
								{
								}
								goto IL_0065;
							}
							break;
						case 2:
							goto IL_00E2;
						case 3:
							goto IL_00A8;
						}
						break;
						IL_0065:
						num2 = A_0.ᜆ();
						ushort num3 = A_0.ᜆ();
						byte[] array = A_0.ᜁ(spr\u206D.ᜂ(num2));
						spr_u24E.ᜁ((int)num2);
						spr_u24E.ᜁ((int)num3);
						spr_u24E.ᜀ(array, 0, array.Length);
						num = 3;
						continue;
						IL_00A8:
						if (spr\u206D.ᜁ(num2))
						{
							goto IL_0065;
						}
						num = 0;
					}
				}
				IL_00E2:;
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_011F;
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
				IL_011F:;
			}
			return;
		}
		}
	}

	// Token: 0x0600530D RID: 21261 RVA: 0x0042AC60 File Offset: 0x00429C60
	public override void ᜀ(spr\u24E2 A_0)
	{
		for (;;)
		{
			base.ᜀ(A_0);
			A_0.ᜀ(this.ᜇ, 0, this.ᜇ.Length);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (!this.ᜈ)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					A_0.ᜁ(this.ᜆ.Length);
					A_0.ᜀ(this.ᜆ, 0, this.ᜆ.Length);
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
		}
	}

	// Token: 0x0600530E RID: 21262 RVA: 0x0042AD18 File Offset: 0x00429D18
	private new static int ᜂ(ushort A_0)
	{
		int num = 5;
		int num2;
		for (;;)
		{
			int num3;
			switch (num)
			{
			case 0:
				num = 7;
				continue;
			case 1:
				return num2;
			case 2:
				if (sprṝ.ᜀ(A_0, 64))
				{
					num = 4;
					continue;
				}
				num = 6;
				continue;
			case 3:
				goto IL_0063;
			case 4:
				num2 += 4;
				num = 3;
				continue;
			case 6:
				goto IL_00E2;
			case 7:
				num3 = 2;
				goto IL_010D;
			case 8:
				if (sprṝ.ᜀ(A_0, 8))
				{
					num = 10;
					continue;
				}
				num = 2;
				continue;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E2;
				default:
					goto IL_00C1;
				}
				break;
			case 10:
				num2 += 2;
				num = 1;
				continue;
			case 11:
				num3 = 4;
				goto IL_010D;
			case 12:
				num2 += 8;
				num = 9;
				continue;
			}
			if (!sprṝ.ᜀ(A_0, 1))
			{
				num = 0;
				continue;
			}
			num = 11;
			continue;
			IL_00E2:
			if (sprṝ.ᜀ(A_0, 128))
			{
				num = 12;
				continue;
			}
			break;
			IL_010D:
			num2 = num3;
			if (true)
			{
			}
			num = 8;
		}
		IL_0063:
		return num2;
		IL_00C1:
		if (false)
		{
		}
		return num2;
	}

	// Token: 0x0600530F RID: 21263 RVA: 0x0042AE60 File Offset: 0x00429E60
	private new static bool ᜁ(ushort A_0)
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
		return sprṝ.ᜀ(A_0, 32);
	}

	// Token: 0x06005310 RID: 21264 RVA: 0x0042AEA4 File Offset: 0x00429EA4
	private new static bool ᜀ(ushort A_0)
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
		return sprṝ.ᜀ(A_0, 256);
	}

	// Token: 0x04003B63 RID: 15203
	private new const ushort ᜀ = 1;

	// Token: 0x04003B64 RID: 15204
	private new const ushort ᜁ = 8;

	// Token: 0x04003B65 RID: 15205
	private new const ushort ᜂ = 32;

	// Token: 0x04003B66 RID: 15206
	private new const ushort ᜃ = 64;

	// Token: 0x04003B67 RID: 15207
	private new const ushort ᜄ = 128;

	// Token: 0x04003B68 RID: 15208
	private const ushort ᜅ = 256;

	// Token: 0x04003B69 RID: 15209
	public byte[] ᜆ;

	// Token: 0x04003B6A RID: 15210
	public byte[] ᜇ;

	// Token: 0x04003B6B RID: 15211
	public bool ᜈ;
}

using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000B8A RID: 2954
internal class spr\u2348
{
	// Token: 0x06005C71 RID: 23665 RVA: 0x0049E9F0 File Offset: 0x0049D9F0
	public void ᜀ(spr\u220D A_0)
	{
		for (;;)
		{
			IL_0042:
			A_0.ᜀ().BaseStream.Seek(A_0.ᜈ().\u1739, SeekOrigin.Begin);
			this.ᜀ.ᜉ(A_0.ᜀ());
			int num = 1;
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
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (A_0.ᜈ().ព != 0L)
						{
							goto IL_0087;
						}
						return;
					case 2:
						A_0.ᜀ().BaseStream.Seek(A_0.ᜈ().ផ, SeekOrigin.Begin);
						this.ᜁ.ᜉ(A_0.ᜀ());
						num = 0;
						continue;
					}
					goto IL_0042;
				}
				IL_0087:
				num = 2;
			}
		}
	}

	// Token: 0x06005C72 RID: 23666 RVA: 0x0049EACC File Offset: 0x0049DACC
	public bool ᜀ(string A_0)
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
		return this.ᜂ == A_0;
	}

	// Token: 0x06005C73 RID: 23667 RVA: 0x0049EB14 File Offset: 0x0049DB14
	public int ᜀ(string A_0, string A_1)
	{
		int num = 3;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (num2 == -1)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				goto IL_00B4;
			case 1:
				goto IL_00A1;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0082;
				default:
					goto IL_0047;
				}
				break;
			}
			if (this.ᜀ(A_0))
			{
				num = 2;
				continue;
			}
			num2 = this.ᜀ.ᜀ(A_0);
			IL_0082:
			num = 0;
		}
		IL_0047:
		if (false)
		{
		}
		return this.ᜃ;
		IL_00A1:
		sprᡚ sprᡚ = sprᡚ.ᜀ();
		sprᡚ.ᜁ(A_1);
		sprᡚ.ᜂ(A_0);
		return this.ᜀ.ᜀ().Add(sprᡚ);
		IL_00B4:
		this.ᜂ = A_0;
		this.ᜃ = num2;
		return num2;
	}

	// Token: 0x06005C74 RID: 23668 RVA: 0x0049EBE4 File Offset: 0x0049DBE4
	public int ᜀ(sprᝊ A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0063;
				case 2:
				{
					if (true)
					{
					}
					Stream stream = new MemoryStream();
					Stream stream2 = A_0.ᜊ().\u171C().ᜁ();
					num2 = 4;
					continue;
				}
				case 3:
					if (num3 == -1)
					{
						num2 = 2;
						continue;
					}
					goto IL_008E;
				case 4:
					goto IL_0085;
				}
				if (this.ᜀ(A_0.ᜊ().ᜑ()))
				{
					num2 = 0;
				}
				else
				{
					num3 = this.ᜀ.ᜀ(A_0.ᜊ().ᜑ());
					num2 = 3;
				}
			}
			IL_0063:
			return this.ᜃ;
			IL_0085:
			int num4;
			try
			{
				for (;;)
				{
					Stream stream2;
					spr\u240A.ᜃ ᜃ = spr\u240A.ᜀ(stream2, (uint)stream2.Length);
					num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_020A;
						case 1:
							goto IL_014D;
						case 2:
							num4 = this.ᜀ(PdfNamedAction.b("힂\uec84\uea86\uec88\uf88a권솎\uf490\ue492떔얖\uf698\uf69aﲜ\uf19e", num), "");
							num2 = 1;
							continue;
						case 3:
						{
							if (ᜃ == null)
							{
								num2 = 2;
								continue;
							}
							num3 = this.ᜀ.ᜀ(ᜃ);
							sprᠤ sprᠤ = new sprᠤ();
							sprᠤ.ᜀ(ᜃ.ᜆ == 1);
							sprᠤ.ᜁ(ᜃ.ᜇ > 500U);
							sprᠤ.ᜁ((long)((ulong)(-1)));
							sprᠤ.ᜀ((short)num3);
							Stream stream;
							BinaryWriter binaryWriter = new BinaryWriter(stream);
							ᜃ.ᜀ(binaryWriter);
							stream2.Seek(0L, SeekOrigin.Begin);
							spr\u1CC6.ᜀ(stream2, stream);
							stream.Seek(0L, SeekOrigin.Begin);
							sprᠤ.ᜅ = stream;
							this.ᜁ.ᜀ().Add(sprᠤ);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_020A;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						}
						}
						break;
					}
				}
				IL_014D:
				return num4;
				IL_020A:
				goto IL_008E;
			}
			finally
			{
				num2 = 1;
				for (;;)
				{
					Stream stream2;
					switch (num2)
					{
					case 0:
						((IDisposable)stream2).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_024A;
					}
					if (stream2 == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_024A:;
			}
			return num4;
			IL_008E:
			this.ᜂ = A_0.ᜊ().ᜑ();
			this.ᜃ = num3;
			return num3;
		}
		}
	}

	// Token: 0x06005C75 RID: 23669 RVA: 0x0049EE5C File Offset: 0x0049DE5C
	public void ᜁ(spr\u220D A_0)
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
		A_0.ᜀ(this.ᜀ);
		this.ᜁ.ᜁ(A_0.ᜅ());
		A_0.ᜀ(this.ᜁ);
	}

	// Token: 0x04003FE5 RID: 16357
	internal spr\u262D ᜀ = new spr\u262D();

	// Token: 0x04003FE6 RID: 16358
	private spr\u208F ᜁ = new spr\u208F();

	// Token: 0x04003FE7 RID: 16359
	private string ᜂ = "";

	// Token: 0x04003FE8 RID: 16360
	private int ᜃ = -1;
}

using System;
using System.Collections;
using System.IO;

// Token: 0x0200075E RID: 1886
internal class sprᳰ : sprᲾ
{
	// Token: 0x0600390B RID: 14603 RVA: 0x002E6944 File Offset: 0x002E5944
	internal ArrayList ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x0600390C RID: 14604 RVA: 0x002E6988 File Offset: 0x002E5988
	internal sprᳰ()
	{
		this.ᜀ = new ArrayList();
	}

	// Token: 0x0600390D RID: 14605 RVA: 0x002E69A8 File Offset: 0x002E59A8
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			short num = A_0.ReadInt16();
			long num2 = A_0.BaseStream.Position + (long)num;
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0040;
				case 1:
					if (A_0.BaseStream.Position < num2)
					{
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
							spr\u2279 spr_u = new spr\u2279();
							spr_u.ᜉ(A_0);
							this.ᜀ().Add(spr_u);
							num3 = 3;
							continue;
						}
						}
					}
					num3 = 2;
					continue;
				case 2:
					return;
				case 3:
					goto IL_0040;
				}
				break;
				IL_0040:
				num3 = 1;
			}
		}
	}

	// Token: 0x0600390E RID: 14606 RVA: 0x002E6A64 File Offset: 0x002E5A64
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
		{
			long position = A_0.BaseStream.Position;
			A_0.Write(0);
			IEnumerator enumerator = this.ᜀ().GetEnumerator();
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_009A;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						spr\u2279 spr_u = (spr\u2279)enumerator.Current;
						spr_u.ᜉ(A_0);
						num = 3;
						continue;
					}
					case 4:
						num = 1;
						continue;
					}
					IL_0075:
					num = 2;
					continue;
					goto IL_0075;
				}
				IL_009A:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							for (;;)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_00E7;
								}
							}
							IL_00E7:
							if (false)
							{
							}
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_00FF;
						case 2:
							goto IL_00FD;
						}
						break;
					}
				}
				IL_00FD:
				IL_00FF:;
			}
			if (true)
			{
			}
			long position2 = A_0.BaseStream.Position;
			A_0.BaseStream.Position = position;
			A_0.Write((short)(position2 - position - 2L));
			A_0.BaseStream.Position = position2;
			return;
		}
		}
	}

	// Token: 0x04002A8F RID: 10895
	private new readonly ArrayList ᜀ;
}

using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020006D5 RID: 1749
internal class spr\u25EA : sprᲾ
{
	// Token: 0x060033AE RID: 13230 RVA: 0x002A7ED4 File Offset: 0x002A6ED4
	internal ArrayList ᜂ()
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

	// Token: 0x060033AF RID: 13231 RVA: 0x002A7F18 File Offset: 0x002A6F18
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
		return this.ᜁ;
	}

	// Token: 0x060033B0 RID: 13232 RVA: 0x002A7F5C File Offset: 0x002A6F5C
	internal short ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x060033B1 RID: 13233 RVA: 0x002A7FA0 File Offset: 0x002A6FA0
	internal void ᜀ(short A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060033B2 RID: 13234 RVA: 0x002A7FE4 File Offset: 0x002A6FE4
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			A_0.BaseStream.Position += 511L;
			this.ᜀ(sprῖ.ᜀ(A_0));
			A_0.BaseStream.Position -= 512L;
			short num = 0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					short num3 = 0;
					num2 = 2;
					continue;
				}
				case 1:
					goto IL_00FA;
				case 2:
					goto IL_00FA;
				case 3:
				{
					short num3;
					if (num3 < this.ᜁ())
					{
						this.ᜂ().Add(sprῖ.ᜀ(A_0));
						num3 += 1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
					}
					num2 = 7;
					continue;
				}
				case 4:
					goto IL_0126;
				case 5:
					goto IL_0126;
				case 6:
					if (num > this.ᜁ())
					{
						num2 = 0;
						continue;
					}
					this.ᜀ().Add(sprῖ.ᜂ(A_0));
					num += 1;
					num2 = 5;
					continue;
				case 7:
					return;
				}
				break;
				IL_00FA:
				if (true)
				{
				}
				num2 = 3;
				continue;
				IL_0126:
				num2 = 6;
			}
		}
	}

	// Token: 0x060033B3 RID: 13235 RVA: 0x002A813C File Offset: 0x002A713C
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					short num3;
					if (num3 < 511)
					{
						num2 = 6;
						continue;
					}
					goto IL_01DD;
				}
				case 1:
					goto IL_0070;
				case 3:
				{
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_025E;
							case 3:
								num2 = 1;
								continue;
							case 4:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 3;
									continue;
								}
								long num4 = (long)enumerator.Current;
								sprῖ.ᜀ(A_0, num4);
								num2 = 0;
								continue;
							}
							}
							IL_0238:
							num2 = 4;
							continue;
							goto IL_0238;
						}
						IL_025E:
						goto IL_0075;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (disposable != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_02AB;
								case 1:
									disposable.Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_02A9;
								}
								break;
							}
						}
						IL_02A9:
						IL_02AB:;
					}
					goto IL_02AC;
					IL_0075:
					IEnumerator enumerator2 = this.ᜂ().GetEnumerator();
					num2 = 8;
					continue;
				}
				case 4:
				{
					if (this.ᜂ().Count != (int)this.ᜁ())
					{
						num2 = 5;
						continue;
					}
					long position = A_0.BaseStream.Position;
					IEnumerator enumerator = this.ᜀ().GetEnumerator();
					num2 = 3;
					continue;
				}
				case 5:
					goto IL_0104;
				case 6:
				{
					short num3;
					A_0.Write(new byte[(int)(511 - num3)]);
					num2 = 7;
					continue;
				}
				case 7:
					goto IL_00D1;
				case 8:
				{
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_015F;
								default:
									if (false)
									{
									}
									num2 = 4;
									continue;
								}
								break;
							case 3:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									goto IL_015F;
								}
								short num5 = (short)enumerator2.Current;
								sprῖ.ᜀ(A_0, num5);
								num2 = 0;
								continue;
							}
							case 4:
								goto IL_018F;
							}
							IL_014D:
							num2 = 3;
							continue;
							goto IL_014D;
							IL_015F:
							num2 = 1;
						}
						IL_018F:
						goto IL_02C0;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator2;
							IDisposable disposable2 = enumerator2 as IDisposable;
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									disposable2.Dispose();
									num2 = 1;
									continue;
								case 1:
									goto IL_01DA;
								case 2:
									if (disposable2 != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_01DC;
								}
								break;
							}
						}
						IL_01DA:
						IL_01DC:;
					}
					goto IL_01DD;
					IL_02C0:
					long position;
					short num3 = (short)(A_0.BaseStream.Position - position);
					num2 = 0;
					continue;
				}
				}
				if (this.ᜀ().Count - 1 != this.ᜂ().Count)
				{
					num2 = 1;
				}
				else
				{
					num2 = 4;
				}
			}
			IL_0070:
			goto IL_02AC;
			IL_00D1:
			sprῖ.ᜀ(A_0, this.ᜁ());
			return;
			IL_0104:
			if (true)
			{
			}
			throw new Exception(PdfNamedAction.b("쪊\ue98c\ueb8e놐\uf692\ued94\uf496ﲘ\ueb9a\ue99c\uf69e캠춢", num));
			IL_01DD:
			throw new Exception(PdfNamedAction.b("캊ﾌﶎﺐ\ue192꾔랖\ue998\uf49a\uee9c\uf69e햠쪢쪤즦覨슪\udeac辮우솲\udab4\ud9b6\udeb8", num));
			IL_02AC:
			throw new Exception(PdfNamedAction.b("쪊\ue98c\ueb8e놐\uf692\ued94\uf496ﲘ\ueb9a\ue99c\uf69e캠춢", num));
		}
		}
	}

	// Token: 0x0400285C RID: 10332
	private new readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x0400285D RID: 10333
	private readonly ArrayList ᜁ = new ArrayList();

	// Token: 0x0400285E RID: 10334
	private short ᜂ;
}

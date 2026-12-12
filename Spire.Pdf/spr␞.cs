using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020008BB RID: 2235
internal class spr\u241E : sprᲾ
{
	// Token: 0x06004564 RID: 17764 RVA: 0x0037A5BC File Offset: 0x003795BC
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

	// Token: 0x06004565 RID: 17765 RVA: 0x0037A600 File Offset: 0x00379600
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

	// Token: 0x06004566 RID: 17766 RVA: 0x0037A644 File Offset: 0x00379644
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

	// Token: 0x06004567 RID: 17767 RVA: 0x0037A688 File Offset: 0x00379688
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

	// Token: 0x06004568 RID: 17768 RVA: 0x0037A6CC File Offset: 0x003796CC
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_0044:
			A_0.BaseStream.Position += 511L;
			this.ᜀ(sprῖ.ᜀ(A_0));
			A_0.BaseStream.Position -= 512L;
			short num = 0;
			int num2 = 4;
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
					{
						short num3;
						if (num3 >= this.ᜁ())
						{
							num2 = 3;
							continue;
						}
						sprἙ sprἙ = new sprἙ();
						sprἙ.ᜉ(A_0);
						this.ᜂ().Add(sprἙ);
						num3 += 1;
						num2 = 2;
						continue;
					}
					case 1:
						goto IL_012C;
					case 2:
						goto IL_0100;
					case 3:
						return;
					case 4:
						goto IL_012C;
					case 5:
						goto IL_0100;
					case 6:
						if (num > this.ᜁ())
						{
							num2 = 7;
							continue;
						}
						goto IL_00CD;
					case 7:
					{
						short num3 = 0;
						num2 = 5;
						continue;
					}
					}
					goto IL_0044;
					IL_0100:
					if (true)
					{
					}
					num2 = 0;
					continue;
					IL_012C:
					num2 = 6;
					continue;
				}
				IL_00CD:
				this.ᜀ().Add(sprῖ.ᜂ(A_0));
				num += 1;
				num2 = 1;
			}
		}
	}

	// Token: 0x06004569 RID: 17769 RVA: 0x0037A82C File Offset: 0x0037982C
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 3;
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
					goto IL_01B7;
				}
				case 1:
					goto IL_0070;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BB;
					default:
						goto IL_031B;
					}
					break;
				case 4:
				{
					try
					{
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								num2 = 2;
								continue;
							case 2:
								goto IL_0238;
							case 3:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								long num4 = (long)enumerator.Current;
								sprῖ.ᜀ(A_0, num4);
								num2 = 0;
								continue;
							}
							}
							IL_0212:
							num2 = 3;
							continue;
							goto IL_0212;
						}
						IL_0238:
						goto IL_0075;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									disposable.Dispose();
									num2 = 1;
									continue;
								case 1:
									goto IL_0283;
								case 2:
									if (disposable != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_0285;
								}
								break;
							}
						}
						IL_0283:
						IL_0285:;
					}
					goto IL_0286;
					IL_0075:
					IEnumerator enumerator2 = this.ᜂ().GetEnumerator();
					num2 = 8;
					continue;
				}
				case 5:
				{
					if (this.ᜂ().Count != (int)this.ᜁ())
					{
						num2 = 7;
						continue;
					}
					long position = A_0.BaseStream.Position;
					IEnumerator enumerator = this.ᜀ().GetEnumerator();
					num2 = 4;
					continue;
				}
				case 6:
				{
					if (true)
					{
					}
					short num3;
					A_0.Write(new byte[(int)(511 - num3)]);
					goto IL_00BB;
				}
				case 7:
					goto IL_00FA;
				case 8:
				{
					try
					{
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0169;
							case 2:
								num2 = 0;
								continue;
							case 3:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num2 = 2;
									continue;
								}
								sprἙ sprἙ = (sprἙ)enumerator2.Current;
								sprἙ.ᜉ(A_0);
								num2 = 1;
								continue;
							}
							}
							IL_0143:
							num2 = 3;
							continue;
							goto IL_0143;
						}
						IL_0169:
						goto IL_029A;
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
									goto IL_01B4;
								case 1:
									disposable2.Dispose();
									num2 = 0;
									continue;
								case 2:
									if (disposable2 != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_01B6;
								}
								break;
							}
						}
						IL_01B4:
						IL_01B6:;
					}
					goto IL_01B7;
					IL_029A:
					long position;
					short num3 = (short)(A_0.BaseStream.Position - position);
					num2 = 0;
					continue;
				}
				}
				if (this.ᜀ().Count - 1 != this.ᜂ().Count)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
				IL_00BB:
				num2 = 2;
			}
			IL_0070:
			goto IL_0286;
			IL_00FA:
			throw new Exception(PdfNamedAction.b("쾍\uf48f\uf691뒓\uf395\ue097蓮鍊\uee9d풟쮡쮣좥", num));
			IL_01B7:
			throw new Exception(PdfNamedAction.b("쮍\ue28f\ue091ﮓ\ue495ꊗ몙\uec9b\uf19d펟쮡킣쾥잧쒩貫잭쎯銱쎳쒵ힷ풹\udbbb", num));
			IL_0286:
			throw new Exception(PdfNamedAction.b("쾍\uf48f\uf691뒓\uf395\ue097蓮鍊\uee9d풟쮡쮣좥", num));
			IL_031B:
			if (false)
			{
			}
			sprῖ.ᜀ(A_0, this.ᜁ());
			return;
		}
		}
	}

	// Token: 0x040031B9 RID: 12729
	private new readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x040031BA RID: 12730
	private readonly ArrayList ᜁ = new ArrayList();

	// Token: 0x040031BB RID: 12731
	private short ᜂ;
}

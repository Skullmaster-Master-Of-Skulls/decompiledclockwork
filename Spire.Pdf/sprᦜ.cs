using System;
using System.Collections;
using System.IO;

// Token: 0x0200086B RID: 2155
internal class sprᦜ : sprᱯ
{
	// Token: 0x0600423A RID: 16954 RVA: 0x00356BB4 File Offset: 0x00355BB4
	public sprᦜ(sprᱯ A_0)
		: base(A_0.ᜥ(), 0U, 0U, 0U)
	{
	}

	// Token: 0x0600423B RID: 16955 RVA: 0x00356BD0 File Offset: 0x00355BD0
	internal new void ᜀ(spr\u2435 A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x0600423C RID: 16956 RVA: 0x00356C14 File Offset: 0x00355C14
	public override bool ᜀ(int A_0)
	{
		while (this.ᜀ.ᜈ().ᜀ(A_0))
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
				if (false)
				{
				}
				return base.ᜥ().ᜁ().ᜊ()
					.ᜀ(A_0);
			}
		}
		return false;
	}

	// Token: 0x0600423D RID: 16957 RVA: 0x00356C7C File Offset: 0x00355C7C
	public override sprᠩ ᜁ(int A_0)
	{
		while (this.ᜀ.ᜈ().ᜀ(A_0))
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
				return base.ᜥ().ᜁ().ᜊ()
					.ᜁ(A_0);
			}
		}
		return null;
	}

	// Token: 0x0600423E RID: 16958 RVA: 0x00356CE4 File Offset: 0x00355CE4
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u2545 spr_u = new spr\u2545(base.ᜥ().ᜀ().ᜁ());
			try
			{
				for (;;)
				{
					A_1 = 0U;
					IEnumerator enumerator = this.ᜀ.ᜈ().ᜀ();
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							try
							{
								num = 3;
								for (;;)
								{
									switch (num)
									{
									case 0:
										num = 4;
										continue;
									case 2:
									{
										if (!enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										int num2 = (int)enumerator.Current;
										uint num3 = base.ᜣ().ᜏ().ᜀ()
											.ᜀ(num2);
										uint num4 = base.ᜣ().ᜏ().ᜀ()
											.ᜀ(num2 + 1);
										A_1 += (uint)Math.Abs((long)((ulong)(num4 - num3)));
										num = 1;
										continue;
									}
									case 4:
										goto IL_0106;
									}
									IL_0083:
									num = 2;
									continue;
									goto IL_0083;
								}
								IL_0106:
								goto IL_03BC;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_0151;
										case 1:
											if (disposable != null)
											{
												num = 2;
												continue;
											}
											goto IL_0153;
										case 2:
											disposable.Dispose();
											num = 0;
											continue;
										}
										break;
									}
								}
								IL_0151:
								IL_0153:;
							}
							goto Block_3;
						case 1:
							goto IL_03E0;
						case 2:
							goto IL_0154;
						}
						break;
						IL_03BC:
						MemoryStream memoryStream = new MemoryStream();
						num = 2;
						continue;
						Block_3:
						try
						{
							IL_0154:
							spr\u21CE spr_u21CE = new spr\u21CE(memoryStream, true);
							try
							{
								for (;;)
								{
									byte[] array = new byte[256];
									int num5 = 0;
									num = 7;
									for (;;)
									{
										int num6;
										switch (num)
										{
										case 0:
											base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
											num = 2;
											continue;
										case 1:
											goto IL_02CD;
										case 2:
											goto IL_031C;
										case 3:
											if (this.ᜀ.ᜈ().ᜀ(num5))
											{
												num = 5;
												continue;
											}
											goto IL_02B9;
										case 4:
											if (array.Length < num6)
											{
												num = 10;
												continue;
											}
											goto IL_0295;
										case 5:
										{
											uint num7 = base.ᜣ().ᜏ().ᜀ()
												.ᜀ(num5);
											uint num8 = base.ᜣ().ᜏ().ᜀ()
												.ᜀ(num5 + 1);
											spr_u.ᜀ((long)((ulong)(base.ᜣ().ᜊ().ᜨ() + num7)));
											num6 = (int)Math.Abs((long)((ulong)(num8 - num7)));
											this.ᜀ.ᜍ().ᜏ().ᜀ()
												.ᜀ(num5);
											num = 4;
											continue;
										}
										case 6:
											if (num5 >= base.ᜣ().ᜏ().ᜀ()
												.ᜀ())
											{
												num = 0;
												continue;
											}
											num = 3;
											continue;
										case 7:
											goto IL_02CD;
										case 8:
											goto IL_0295;
										case 9:
											goto IL_02B9;
										case 10:
											array = new byte[num6];
											num = 8;
											continue;
										}
										break;
										IL_0295:
										spr_u.ᜀ(num6, array, 0);
										spr_u21CE.ᜀ(array, num6);
										num = 9;
										continue;
										IL_02B9:
										num5++;
										num = 1;
										continue;
										IL_02CD:
										num = 6;
									}
								}
								IL_031C:;
							}
							finally
							{
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 1:
										((IDisposable)spr_u21CE).Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_035B;
									}
									if (spr_u21CE == null)
									{
										break;
									}
									num = 1;
								}
								IL_035B:;
							}
							goto IL_03D4;
						}
						finally
						{
							for (;;)
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										((IDisposable)memoryStream).Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_039D;
									}
									if (memoryStream == null)
									{
										break;
									}
									num = 0;
								}
								IL_039F:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									goto IL_03B5;
								}
								IL_039D:
								goto IL_039F;
							}
							IL_03B5:
							if (false)
							{
							}
						}
						goto IL_03BC;
						IL_03D4:
						num = 1;
					}
				}
				IL_03E0:;
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)spr_u).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_041D;
					}
					if (spr_u == null)
					{
						break;
					}
					num = 0;
				}
				IL_041D:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0400303E RID: 12350
	private new spr\u2435 ᜀ;
}

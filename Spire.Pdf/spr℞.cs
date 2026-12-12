using System;
using System.Collections;
using System.IO;

// Token: 0x020007CF RID: 1999
internal class spr\u211E : sprᲾ
{
	// Token: 0x06003D83 RID: 15747 RVA: 0x00322E08 File Offset: 0x00321E08
	public ArrayList ᜀ()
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

	// Token: 0x06003D84 RID: 15748 RVA: 0x00322E4C File Offset: 0x00321E4C
	public void ᜀ(ArrayList A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06003D85 RID: 15749 RVA: 0x00322E90 File Offset: 0x00321E90
	protected override void ᜀ(BinaryReader A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ = A_0.ReadInt16();
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 6;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_00A1;
								case 1:
									num2 = 4;
									continue;
								case 3:
								{
									int num3;
									sprΎ sprΎ;
									if (num3 >= sprΎ.ᜅ().Length)
									{
										num2 = 2;
										continue;
									}
									spr\u20EA spr_u20EA = new spr\u20EA();
									spr_u20EA.ᜉ(A_0);
									sprΎ.ᜅ()[num3] = spr_u20EA;
									num3++;
									goto IL_00FA;
								}
								case 4:
									goto IL_0134;
								case 5:
									goto IL_00A1;
								case 6:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00FA;
									default:
										if (false)
										{
										}
										break;
									}
									break;
								case 7:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 1;
										continue;
									}
									sprΎ sprΎ = (sprΎ)enumerator.Current;
									int num3 = 0;
									num2 = 0;
									continue;
								}
								}
								goto IL_009F;
								IL_00A1:
								num2 = 3;
								continue;
								IL_00C0:
								num2 = 7;
								continue;
								IL_009F:
								goto IL_00C0;
								IL_00FA:
								num2 = 5;
							}
							IL_0134:
							return;
						}
						finally
						{
							for (;;)
							{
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
										goto IL_0181;
									case 1:
										disposable.Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_017F;
									}
									break;
								}
							}
							IL_017F:
							IL_0181:;
						}
						goto IL_0182;
					case 1:
						goto IL_0182;
					case 2:
					{
						if (true)
						{
						}
						if (num >= (int)this.ᜀ)
						{
							num2 = 1;
							continue;
						}
						sprΎ sprΎ2 = new sprΎ();
						sprΎ2.ᜉ(A_0);
						this.ᜁ.Add(sprΎ2);
						num++;
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_01CC;
					case 4:
						goto IL_01CC;
					}
					break;
					IL_0182:
					enumerator = this.ᜁ.GetEnumerator();
					num2 = 0;
					continue;
					IL_01CC:
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06003D86 RID: 15750 RVA: 0x003230A4 File Offset: 0x003220A4
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
		{
			A_0.Write(this.ᜀ);
			IEnumerator enumerator = this.ᜁ.GetEnumerator();
			try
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
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 2:
							num = 4;
							continue;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							sprΎ sprΎ = (sprΎ)enumerator.Current;
							sprΎ.ᜉ(A_0);
							num = 0;
							continue;
						}
						case 4:
							goto IL_01C8;
						}
						IL_0185:
						num = 3;
						continue;
						goto IL_0185;
					}
					break;
				}
				}
				IL_01C8:
				goto IL_012F;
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
							goto IL_021A;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_021C;
						case 2:
							if (true)
							{
							}
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_021A:
				IL_021C:;
			}
			return;
			for (;;)
			{
				IL_012F:
				IEnumerator enumerator2 = this.ᜁ.GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 4;
							continue;
						case 1:
							goto IL_005F;
						case 2:
						{
							if (!enumerator2.MoveNext())
							{
								num = 0;
								continue;
							}
							sprΎ sprΎ2 = (sprΎ)enumerator2.Current;
							int num2 = 0;
							num = 1;
							continue;
						}
						case 4:
							goto IL_00E1;
						case 5:
						{
							sprΎ sprΎ2;
							int num2;
							if (num2 >= sprΎ2.ᜅ().Length)
							{
								num = 7;
								continue;
							}
							sprΎ2.ᜅ()[num2].ᜉ(A_0);
							num2++;
							num = 6;
							continue;
						}
						case 6:
							goto IL_005F;
						}
						goto IL_005D;
						IL_005F:
						num = 5;
						continue;
						IL_007E:
						num = 2;
						continue;
						IL_005D:
						goto IL_007E;
					}
					IL_00E1:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable2.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable2 != null)
								{
									num = 0;
									continue;
								}
								goto IL_012E;
							case 2:
								goto IL_012C;
							}
							break;
						}
					}
					IL_012C:
					IL_012E:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x04002C21 RID: 11297
	private new short ᜀ;

	// Token: 0x04002C22 RID: 11298
	private ArrayList ᜁ = new ArrayList();
}

using System;
using System.Collections;
using System.IO;

// Token: 0x02000C4B RID: 3147
internal class sprᳬ : sprᲾ
{
	// Token: 0x0600619A RID: 24986 RVA: 0x004DC038 File Offset: 0x004DB038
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

	// Token: 0x0600619B RID: 24987 RVA: 0x004DC07C File Offset: 0x004DB07C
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

	// Token: 0x0600619C RID: 24988 RVA: 0x004DC0C0 File Offset: 0x004DB0C0
	protected override void ᜀ(BinaryReader A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ = A_0.ReadUInt32();
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if ((long)num >= (long)((ulong)this.ᜀ))
						{
							num2 = 10;
							continue;
						}
						sprṓ sprṓ = new sprṓ();
						sprṓ.ᜉ(A_0);
						this.ᜁ.Add(sprṓ);
						num++;
						num2 = 1;
						continue;
					}
					case 1:
						goto IL_00ED;
					case 2:
					{
						int num3;
						if ((long)num3 >= (long)((ulong)this.ᜀ))
						{
							num2 = 7;
							continue;
						}
						if (true)
						{
						}
						int num4 = 0;
						num2 = 8;
						continue;
					}
					case 3:
						goto IL_0063;
					case 4:
					{
						int num3;
						int num4;
						if (num4 >= (int)((sprṓ)this.ᜁ[num3]).ᜀ())
						{
							num2 = 6;
							continue;
						}
						spr᱗ spr᱗ = new spr᱗();
						spr᱗.ᜉ(A_0);
						((sprṓ)this.ᜁ[num3]).ᜂ()[num4] = spr᱗;
						num4++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 5:
						goto IL_00ED;
					case 6:
					{
						int num3;
						num3++;
						num2 = 11;
						continue;
					}
					case 7:
						return;
					case 8:
						goto IL_0063;
					case 9:
						goto IL_0115;
					case 10:
					{
						this.ᜂ = A_0.ReadUInt32();
						int num3 = 0;
						num2 = 9;
						continue;
					}
					case 11:
						goto IL_0115;
					}
					break;
					IL_0063:
					num2 = 4;
					continue;
					IL_00ED:
					num2 = 0;
					continue;
					IL_0115:
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x0600619D RID: 24989 RVA: 0x004DC28C File Offset: 0x004DB28C
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.Write(this.ᜀ);
				IEnumerator enumerator = this.ᜁ.GetEnumerator();
				int num = 6;
				for (;;)
				{
					int num3;
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 >= (int)((sprṓ)this.ᜁ[num3]).ᜀ())
						{
							num = 3;
							continue;
						}
						((sprṓ)this.ᜁ[num3]).ᜂ()[num2].ᜉ(A_0);
						num2++;
						num = 1;
						continue;
					}
					case 1:
						goto IL_0061;
					case 2:
					{
						if ((long)num3 >= (long)((ulong)this.ᜀ))
						{
							num = 8;
							continue;
						}
						int num2 = 0;
						num = 5;
						continue;
					}
					case 3:
						goto IL_01AB;
					case 4:
						goto IL_00CB;
					case 5:
						goto IL_01CE;
					case 6:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									sprṓ sprṓ = (sprṓ)enumerator.Current;
									sprṓ.ᜉ(A_0);
									num = 1;
									continue;
								}
								case 2:
									goto IL_0161;
								case 4:
									num = 2;
									continue;
								}
								IL_013C:
								num = 0;
								continue;
								goto IL_013C;
							}
							IL_0161:
							goto IL_01D3;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_01A8;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_01AA;
									}
									break;
								}
							}
							IL_01A8:
							IL_01AA:;
						}
						goto IL_01AB;
						IL_01D3:
						A_0.Write(this.ᜂ);
						num3 = 0;
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01CE;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 7:
						goto IL_00CB;
					case 8:
						return;
					}
					break;
					IL_0061:
					num = 0;
					continue;
					IL_00CB:
					num = 2;
					continue;
					IL_01AB:
					num3++;
					num = 7;
					continue;
					IL_01CE:
					goto IL_0061;
				}
			}
			return;
		}
	}

	// Token: 0x040043FC RID: 17404
	private new uint ᜀ;

	// Token: 0x040043FD RID: 17405
	private ArrayList ᜁ = new ArrayList();

	// Token: 0x040043FE RID: 17406
	private uint ᜂ;
}

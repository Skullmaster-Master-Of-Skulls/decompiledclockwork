using System;
using System.Collections;
using System.IO;

// Token: 0x0200085B RID: 2139
internal class sprᱫ : sprᲾ
{
	// Token: 0x060041D7 RID: 16855 RVA: 0x0035035C File Offset: 0x0034F35C
	internal short ᜂ()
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

	// Token: 0x060041D8 RID: 16856 RVA: 0x003503A0 File Offset: 0x0034F3A0
	internal void ᜀ(short A_0)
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

	// Token: 0x060041D9 RID: 16857 RVA: 0x003503E4 File Offset: 0x0034F3E4
	internal ArrayList ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x060041DA RID: 16858 RVA: 0x00350428 File Offset: 0x0034F428
	internal sprᱫ()
	{
		this.ᜁ = new ArrayList();
	}

	// Token: 0x060041DB RID: 16859 RVA: 0x00350448 File Offset: 0x0034F448
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_0018:
			this.ᜀ(sprῖ.ᜀ(A_0));
			long num = A_0.BaseStream.Position + (long)this.ᜂ();
			for (;;)
			{
				IL_0038:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0042;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0038;
						default:
						{
							if (false)
							{
							}
							if (A_0.BaseStream.Position >= num)
							{
								num2 = 3;
								continue;
							}
							spr\u2279 spr_u = new spr\u2279();
							spr_u.ᜉ(A_0);
							this.ᜁ().Add(spr_u);
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						}
						break;
					case 2:
						goto IL_0042;
					case 3:
						return;
					}
					goto IL_0018;
					IL_0042:
					num2 = 1;
				}
			}
		}
	}

	// Token: 0x060041DC RID: 16860 RVA: 0x00350510 File Offset: 0x0034F510
	protected override void ᜀ(BinaryWriter A_0)
	{
		sprῖ.ᜀ(A_0, this.ᜂ());
		IEnumerator enumerator = this.ᜁ().GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007F;
				case 3:
					num = 0;
					continue;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 3;
						continue;
					}
					spr\u2279 spr_u = (spr\u2279)enumerator.Current;
					spr_u.ᜉ(A_0);
					num = 1;
					continue;
				}
				}
				IL_005D:
				num = 4;
				continue;
				goto IL_005D;
			}
			IL_007F:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (disposable == null)
						{
							goto IL_00E5;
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
							num = 1;
							continue;
						}
						break;
					case 1:
						disposable.Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_00E3;
					}
					break;
				}
			}
			IL_00E3:
			IL_00E5:;
		}
	}

	// Token: 0x060041DD RID: 16861 RVA: 0x00350620 File Offset: 0x0034F620
	public override bool ᜀ(object A_0)
	{
		for (;;)
		{
			sprᱫ sprᱫ = A_0 as sprᱫ;
			short num = this.ᜂ();
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (this.ᜁ().Count != sprᱫ.ᜁ().Count)
					{
						num2 = 7;
						continue;
					}
					int num3 = 0;
					num2 = 4;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0129;
					default:
					{
						if (false)
						{
						}
						int num3;
						if (num3 >= this.ᜁ().Count)
						{
							num2 = 8;
							continue;
						}
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					}
					break;
				case 2:
					return false;
				case 3:
				{
					int num3;
					if (!this.ᜁ()[num3].Equals(sprᱫ.ᜁ()[num3]))
					{
						num2 = 2;
						continue;
					}
					num3++;
					num2 = 6;
					continue;
				}
				case 4:
					goto IL_00D3;
				case 5:
					return false;
				case 6:
					goto IL_0129;
				case 7:
					return false;
				case 8:
					return true;
				case 9:
					if (!num.Equals(sprᱫ.ᜂ()))
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				}
				break;
				IL_00D3:
				num2 = 1;
				continue;
				IL_0129:
				goto IL_00D3;
			}
		}
		return false;
	}

	// Token: 0x060041DE RID: 16862 RVA: 0x00350774 File Offset: 0x0034F774
	internal void ᜀ()
	{
		this.ᜀ(0);
		IEnumerator enumerator = this.ᜁ().GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					spr\u2279 spr_u = (spr\u2279)enumerator.Current;
					this.ᜀ(this.ᜂ() + spr_u.ᜁ());
					num = 4;
					continue;
				}
				case 3:
					goto IL_0087;
				}
				IL_0065:
				num = 1;
				continue;
				goto IL_0065;
			}
			IL_0087:;
		}
		finally
		{
			for (;;)
			{
				if (true)
				{
				}
				IDisposable disposable = enumerator as IDisposable;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00EB;
					case 1:
						disposable.Dispose();
						num = 0;
						continue;
					case 2:
						if (disposable == null)
						{
							goto IL_00ED;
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
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_00EB:
			IL_00ED:;
		}
	}

	// Token: 0x04003005 RID: 12293
	private new short ᜀ;

	// Token: 0x04003006 RID: 12294
	private ArrayList ᜁ;
}

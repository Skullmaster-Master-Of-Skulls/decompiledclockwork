using System;
using System.Collections;
using System.Reflection;

// Token: 0x02000966 RID: 2406
[DefaultMember("Item")]
internal class spr\u1FF1 : IEnumerable
{
	// Token: 0x060049CE RID: 18894 RVA: 0x003B4F10 File Offset: 0x003B3F10
	public spr\u1FF1()
	{
		this.ᜀ = new spr\u1FAE();
		this.ᜁ = new sprᨊ();
		this.ᜂ = new spr\u223E();
	}

	// Token: 0x060049CF RID: 18895 RVA: 0x003B4F50 File Offset: 0x003B3F50
	public void ᜄ(sprᥲ A_0)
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
		this.ᜃ.Add(A_0);
		this.ᜁ(A_0);
	}

	// Token: 0x060049D0 RID: 18896 RVA: 0x003B4FA0 File Offset: 0x003B3FA0
	public void ᜃ(sprᥲ A_0)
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
		this.ᜃ.Remove(A_0);
		this.ᜀ(A_0);
	}

	// Token: 0x060049D1 RID: 18897 RVA: 0x003B4FF0 File Offset: 0x003B3FF0
	public void ᜃ()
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
		this.ᜃ.Clear();
		this.ᜀ();
	}

	// Token: 0x060049D2 RID: 18898 RVA: 0x003B503C File Offset: 0x003B403C
	public int ᜁ()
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
		return this.ᜃ.Count;
	}

	// Token: 0x060049D3 RID: 18899 RVA: 0x003B5084 File Offset: 0x003B4084
	private void ᜁ(sprᥲ A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				if (this.ᜀ.Count != 0)
				{
					num = 2;
					continue;
				}
				return;
			case 2:
				goto IL_00ED;
			case 4:
				try
				{
					num = 1;
					for (;;)
					{
						switch (num)
						{
						case 2:
							goto IL_00A7;
						case 3:
							num = 2;
							continue;
						case 4:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							spr\u1B3D spr_u1B3D = (spr\u1B3D)enumerator.Current;
							spr_u1B3D.ᜀ(this, new spr᮲(A_0));
							num = 0;
							continue;
						}
						}
						IL_0085:
						num = 4;
						continue;
						goto IL_0085;
					}
					IL_00A7:
					return;
				}
				finally
				{
					for (;;)
					{
						IEnumerator enumerator;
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
								goto IL_00EA;
							case 2:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_00EC;
							}
							break;
						}
					}
					IL_00EA:
					IL_00EC:;
				}
				goto IL_00ED;
			}
			if (this.ᜀ != null)
			{
				num = 0;
				continue;
			}
			break;
			IL_00ED:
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
				IEnumerator enumerator = this.ᜀ.GetEnumerator();
				if (true)
				{
				}
				num = 4;
				break;
			}
			}
		}
	}

	// Token: 0x060049D4 RID: 18900 RVA: 0x003B5200 File Offset: 0x003B4200
	private void ᜀ(sprᥲ A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00F5;
			case 1:
				if (this.ᜁ.Count != 0)
				{
					num = 0;
					continue;
				}
				return;
			case 3:
				try
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 2:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							spr\u25F2 spr_u25F = (spr\u25F2)enumerator.Current;
							spr_u25F.ᜀ(this, new spr᮲(A_0));
							num = 1;
							continue;
						}
						case 3:
							num = 4;
							continue;
						case 4:
							goto IL_00AF;
						}
						IL_008D:
						num = 2;
						continue;
						goto IL_008D;
					}
					IL_00AF:
					return;
				}
				finally
				{
					for (;;)
					{
						IEnumerator enumerator;
						IDisposable disposable = enumerator as IDisposable;
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00F2;
							case 1:
								disposable.Dispose();
								num = 0;
								continue;
							case 2:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_00F4;
							}
							break;
						}
					}
					IL_00F2:
					IL_00F4:;
				}
				goto IL_00F5;
			case 4:
				if (true)
				{
				}
				num = 1;
				continue;
			}
			if (this.ᜁ != null)
			{
				num = 4;
				continue;
			}
			break;
			IL_00F5:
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
				IEnumerator enumerator = this.ᜁ.GetEnumerator();
				num = 3;
				break;
			}
			}
		}
	}

	// Token: 0x060049D5 RID: 18901 RVA: 0x003B537C File Offset: 0x003B437C
	private void ᜀ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				try
				{
					num = 4;
					for (;;)
					{
						switch (num)
						{
						case 1:
							num = 2;
							continue;
						case 2:
							goto IL_00A9;
						case 3:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							spr\u1FEE spr_u1FEE = (spr\u1FEE)enumerator.Current;
							spr_u1FEE.ᜀ(this);
							num = 0;
							continue;
						}
						}
						IL_0087:
						num = 3;
						continue;
						goto IL_0087;
					}
					IL_00A9:
					return;
				}
				finally
				{
					for (;;)
					{
						IEnumerator enumerator;
						IDisposable disposable = enumerator as IDisposable;
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_00EE;
							case 1:
								goto IL_00EC;
							case 2:
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_00EC:
					IL_00EE:;
				}
				goto IL_00EF;
			case 2:
				goto IL_00EF;
			case 3:
				if (this.ᜂ.Count != 0)
				{
					num = 2;
					continue;
				}
				return;
			}
			if (this.ᜂ != null)
			{
				if (true)
				{
				}
				num = 0;
				continue;
			}
			break;
			IL_00EF:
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
				IEnumerator enumerator = this.ᜂ.GetEnumerator();
				num = 1;
				break;
			}
			}
		}
	}

	// Token: 0x060049D6 RID: 18902 RVA: 0x003B54F0 File Offset: 0x003B44F0
	public bool ᜂ(sprᥲ A_0)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜃ.GetEnumerator();
			goto IL_0028;
			bool flag;
			try
			{
				for (;;)
				{
					IL_0028:
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00DD;
						case 1:
						{
							sprᥲ sprᥲ;
							if (sprᥲ.Equals(A_0))
							{
								num = 6;
								continue;
							}
							break;
						}
						case 2:
							goto IL_00CF;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = 5;
								continue;
							}
							sprᥲ sprᥲ = (sprᥲ)enumerator.Current;
							num = 1;
							continue;
						}
						case 5:
							num = 0;
							continue;
						case 6:
							flag = true;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0028;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						}
						IL_0058:
						if (true)
						{
						}
						num = 3;
						continue;
						goto IL_0058;
					}
				}
				IL_00CF:
				return flag;
				IL_00DD:
				return false;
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
							goto IL_0124;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_0126;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_0124:
				IL_0126:;
			}
			return flag;
		}
		}
	}

	// Token: 0x060049D7 RID: 18903 RVA: 0x003B5638 File Offset: 0x003B4638
	public sprᥲ ᜀ(int A_0)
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
		return (sprᥲ)this.ᜃ[A_0];
	}

	// Token: 0x060049D8 RID: 18904 RVA: 0x003B5684 File Offset: 0x003B4684
	public IEnumerator ᜂ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.ᜃ.GetEnumerator();
	}

	// Token: 0x04003542 RID: 13634
	public spr\u1FAE ᜀ;

	// Token: 0x04003543 RID: 13635
	public sprᨊ ᜁ;

	// Token: 0x04003544 RID: 13636
	public spr\u223E ᜂ;

	// Token: 0x04003545 RID: 13637
	private ArrayList ᜃ = new ArrayList();
}

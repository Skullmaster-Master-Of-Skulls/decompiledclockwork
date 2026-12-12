using System;
using System.Drawing;

// Token: 0x020006B2 RID: 1714
internal class spr\u1B6E
{
	// Token: 0x06003239 RID: 12857 RVA: 0x00297214 File Offset: 0x00296214
	public Graphics ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x0600323A RID: 12858 RVA: 0x00297258 File Offset: 0x00296258
	public spr\u1B6E()
	{
		this.ᜄ = new Bitmap(1, 1);
		this.ᜃ = Graphics.FromImage(this.ᜄ);
		this.ᜁ = new object[256];
		this.ᜂ = new object[256];
	}

	// Token: 0x0600323B RID: 12859 RVA: 0x002972AC File Offset: 0x002962AC
	public void ᜁ()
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
		this.ᜀ();
	}

	// Token: 0x0600323C RID: 12860 RVA: 0x002972F0 File Offset: 0x002962F0
	public Font ᜂ(int A_0)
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
		A_0 &= 255;
		return this.ᜄ(A_0) as Font;
	}

	// Token: 0x0600323D RID: 12861 RVA: 0x00297344 File Offset: 0x00296344
	public Brush ᜀ(int A_0)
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
		A_0 &= 255;
		return this.ᜄ(A_0) as Brush;
	}

	// Token: 0x0600323E RID: 12862 RVA: 0x00297398 File Offset: 0x00296398
	public Pen ᜁ(int A_0)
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
		A_0 &= 255;
		return this.ᜄ(A_0) as Pen;
	}

	// Token: 0x0600323F RID: 12863 RVA: 0x002973EC File Offset: 0x002963EC
	public void ᜀ(int A_0, Pen A_1)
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
		A_0 &= 255;
		this.ᜀ(A_0, A_1);
	}

	// Token: 0x06003240 RID: 12864 RVA: 0x00297438 File Offset: 0x00296438
	public object ᜄ(int A_0)
	{
		object obj;
		for (;;)
		{
			obj = null;
			A_0 &= 255;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (A_0 < 0)
					{
						goto IL_003B;
					}
					goto IL_0045;
				case 1:
					num = 4;
					continue;
				case 2:
					goto IL_0045;
				case 3:
					return obj;
				case 4:
					if (A_0 < this.ᜁ.Length)
					{
						num = 2;
						continue;
					}
					return obj;
				}
				break;
				IL_003B:
				num = 1;
				continue;
				IL_0045:
				obj = this.ᜁ[A_0];
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003B;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
			}
		}
		return obj;
	}

	// Token: 0x06003241 RID: 12865 RVA: 0x002974E4 File Offset: 0x002964E4
	public void ᜀ(int A_0, object A_1)
	{
		for (;;)
		{
			IL_0030:
			A_0 &= 255;
			for (;;)
			{
				IL_0039:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						IDisposable disposable = this.ᜁ[A_0] as IDisposable;
						num = 6;
						continue;
					}
					case 1:
						if (A_0 < this.ᜁ.Length)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						if (A_0 >= 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						if (true)
						{
						}
						num = 7;
						continue;
					case 4:
						num = 1;
						continue;
					case 5:
					{
						IDisposable disposable;
						disposable.Dispose();
						num = 8;
						continue;
					}
					case 6:
					{
						IDisposable disposable;
						if (disposable != null)
						{
							num = 5;
							continue;
						}
						goto IL_00B3;
					}
					case 7:
						if (A_1 != null)
						{
							num = 0;
							continue;
						}
						return;
					case 8:
						goto IL_00B3;
					case 9:
						return;
					}
					goto IL_0030;
					IL_00B3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0039;
					default:
						if (false)
						{
						}
						this.ᜁ[A_0] = A_1;
						num = 9;
						break;
					}
				}
			}
		}
	}

	// Token: 0x06003242 RID: 12866 RVA: 0x00297600 File Offset: 0x00296600
	public object ᜃ(int A_0)
	{
		object obj;
		for (;;)
		{
			obj = null;
			A_0 &= 255;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 < this.ᜂ.Length)
					{
						num = 4;
						continue;
					}
					return obj;
				case 1:
					num = 0;
					continue;
				case 2:
					if (true)
					{
					}
					if (A_0 < 0)
					{
						goto IL_003B;
					}
					goto IL_0045;
				case 3:
					return obj;
				case 4:
					goto IL_0045;
				}
				break;
				IL_003B:
				num = 1;
				continue;
				IL_0045:
				obj = this.ᜂ[A_0];
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003B;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
			}
		}
		return obj;
	}

	// Token: 0x06003243 RID: 12867 RVA: 0x002976AC File Offset: 0x002966AC
	public void ᜁ(int A_0, object A_1)
	{
		for (;;)
		{
			IL_0030:
			A_0 &= 255;
			for (;;)
			{
				IL_0039:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						IDisposable disposable;
						if (disposable != null)
						{
							num = 6;
							continue;
						}
						goto IL_00AB;
					}
					case 1:
					{
						IDisposable disposable = this.ᜂ[A_0] as IDisposable;
						num = 0;
						continue;
					}
					case 2:
						if (A_0 >= 0)
						{
							num = 8;
							continue;
						}
						return;
					case 3:
						goto IL_00AB;
					case 4:
						if (A_0 < this.ᜂ.Length)
						{
							num = 5;
							continue;
						}
						return;
					case 5:
						num = 9;
						continue;
					case 6:
					{
						IDisposable disposable;
						disposable.Dispose();
						num = 3;
						continue;
					}
					case 7:
						goto IL_00DB;
					case 8:
						num = 4;
						continue;
					case 9:
						if (A_1 != null)
						{
							num = 1;
							continue;
						}
						return;
					}
					goto IL_0030;
					IL_00AB:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0039;
					default:
						if (false)
						{
						}
						this.ᜂ[A_0] = A_1;
						num = 7;
						break;
					}
				}
			}
		}
		IL_00DB:
		if (true)
		{
		}
	}

	// Token: 0x06003244 RID: 12868 RVA: 0x002977C8 File Offset: 0x002967C8
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			for (;;)
			{
				IL_0021:
				int num2;
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					num2 = 0;
					int num3 = this.ᜁ.Length;
					num = 4;
					continue;
				}
				case 2:
				{
					IDisposable disposable;
					disposable.Dispose();
					this.ᜁ[num2] = null;
					num = 7;
					continue;
				}
				case 3:
				{
					IDisposable disposable;
					while (disposable != null)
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
							num = 2;
							goto IL_0021;
						}
					}
					goto IL_011C;
				}
				case 4:
					goto IL_0066;
				case 5:
					goto IL_0066;
				case 6:
					if (true)
					{
					}
					break;
				case 7:
					goto IL_011C;
				case 8:
					this.ᜁ = null;
					num = 0;
					continue;
				case 9:
				{
					int num3;
					if (num2 >= num3)
					{
						num = 8;
						continue;
					}
					object obj = this.ᜁ[num2];
					IDisposable disposable = obj as IDisposable;
					num = 3;
					continue;
				}
				}
				if (this.ᜁ != null)
				{
					num = 1;
					continue;
				}
				break;
				IL_0066:
				num = 9;
				continue;
				IL_011C:
				num2++;
				num = 5;
			}
			return;
		}
		}
	}

	// Token: 0x040027BF RID: 10175
	private const int ᜀ = 255;

	// Token: 0x040027C0 RID: 10176
	private object[] ᜁ;

	// Token: 0x040027C1 RID: 10177
	private object[] ᜂ;

	// Token: 0x040027C2 RID: 10178
	private Graphics ᜃ;

	// Token: 0x040027C3 RID: 10179
	private Image ᜄ;
}

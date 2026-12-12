using System;
using System.Collections;
using System.IO;

// Token: 0x02000A33 RID: 2611
internal class sprᦵ : spr\u2035
{
	// Token: 0x060050AF RID: 20655 RVA: 0x00410110 File Offset: 0x0040F110
	public sprᦵ(spr\u2220 A_0)
	{
		this.ᜀ(new ArrayList());
		this.ᜁ(new ArrayList());
		A_0.ᜄ().Add(this);
	}

	// Token: 0x060050B0 RID: 20656 RVA: 0x00410148 File Offset: 0x0040F148
	public ArrayList ᜂ()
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

	// Token: 0x060050B1 RID: 20657 RVA: 0x0041018C File Offset: 0x0040F18C
	public void ᜁ(ArrayList A_0)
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

	// Token: 0x060050B2 RID: 20658 RVA: 0x004101D0 File Offset: 0x0040F1D0
	public ArrayList ᜃ()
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
		return this.ᜀ;
	}

	// Token: 0x060050B3 RID: 20659 RVA: 0x00410214 File Offset: 0x0040F214
	public void ᜀ(ArrayList A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x060050B4 RID: 20660 RVA: 0x00410258 File Offset: 0x0040F258
	public virtual bool ᜀ(object A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprᦵ sprᦵ = A_0 as sprᦵ;
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0120;
					case 1:
					{
						int num2;
						if (num2 >= this.ᜂ().Count)
						{
							num = 12;
							continue;
						}
						num = 7;
						continue;
					}
					case 2:
					{
						int num3;
						if (num3 >= this.ᜃ().Count)
						{
							num = 10;
							continue;
						}
						long num4 = (long)this.ᜃ()[num3];
						num = 11;
						continue;
					}
					case 3:
						return false;
					case 4:
						goto IL_00B0;
					case 5:
						return false;
					case 6:
						goto IL_0120;
					case 7:
					{
						int num2;
						if (!this.ᜂ()[num2].Equals(sprᦵ.ᜂ()[num2]))
						{
							num = 8;
							continue;
						}
						num2++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					case 8:
						return false;
					case 9:
					{
						if (sprᦵ == null)
						{
							num = 5;
							continue;
						}
						int num3 = 0;
						num = 4;
						continue;
					}
					case 10:
					{
						int num2 = 0;
						num = 6;
						continue;
					}
					case 11:
					{
						int num3;
						long num4;
						if (!num4.Equals(sprᦵ.ᜃ()[num3]))
						{
							num = 3;
							continue;
						}
						num3++;
						num = 13;
						continue;
					}
					case 12:
						goto IL_0149;
					case 13:
						goto IL_00B0;
					}
					break;
					IL_00B0:
					num = 2;
					continue;
					IL_0120:
					num = 1;
				}
			}
			return false;
			IL_0149:
			if (true)
			{
			}
			return true;
		}
	}

	// Token: 0x060050B5 RID: 20661 RVA: 0x00410424 File Offset: 0x0040F424
	private void ᜀ()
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
		this.ᜃ().Clear();
		this.ᜂ().Clear();
	}

	// Token: 0x060050B6 RID: 20662 RVA: 0x00410478 File Offset: 0x0040F478
	public ArrayList ᜁ()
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
		return this.ᜃ();
	}

	// Token: 0x060050B7 RID: 20663 RVA: 0x004104BC File Offset: 0x0040F4BC
	internal sprḖ ᜀ(long A_0)
	{
		long num;
		for (;;)
		{
			IL_0014:
			num = (long)this.ᜃ().BinarySearch(A_0);
			for (;;)
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005E;
					case 1:
						num = ~num - 1L;
						if (true)
						{
						}
						num2 = 0;
						continue;
					case 2:
						if (num < 0L)
						{
							num2 = 1;
							continue;
						}
						goto IL_007C;
					}
					goto IL_0014;
				}
				IL_005E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0074;
				}
			}
		}
		IL_0074:
		if (false)
		{
		}
		IL_007C:
		return (sprḖ)this.ᜂ()[(int)num];
	}

	// Token: 0x060050B8 RID: 20664 RVA: 0x00410558 File Offset: 0x0040F558
	public void ᜀ(sprḖ A_0, long A_1)
	{
		for (;;)
		{
			this.ᜂ().Add(A_0);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜃ().Count == 2)
					{
						num = 3;
						continue;
					}
					goto IL_00FB;
				case 1:
					if (!this.ᜂ)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					goto IL_00FB;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008C;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 3:
					goto IL_008C;
				case 4:
					goto IL_008A;
				case 5:
					this.ᜃ().RemoveAt(1);
					this.ᜂ().RemoveAt(0);
					this.ᜂ = true;
					num = 4;
					continue;
				case 6:
					if ((long)this.ᜃ()[1] == 1L)
					{
						num = 5;
						continue;
					}
					goto IL_00FB;
				}
				break;
				IL_008C:
				num = 6;
			}
		}
		IL_008A:
		IL_00FB:
		this.ᜃ().Add(A_1);
	}

	// Token: 0x060050B9 RID: 20665 RVA: 0x00410674 File Offset: 0x0040F674
	public void ᜀ(spr\u220D A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1DC7 spr_u1DC;
			for (;;)
			{
				IL_004D:
				spr_u1DC = new spr\u1DC7(0L);
				int num = 0;
				int num2 = 3;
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
							goto IL_0082;
						case 1:
							if (num >= this.ᜂ().Count)
							{
								num2 = 0;
								continue;
							}
							goto IL_0084;
						case 2:
							goto IL_0062;
						case 3:
							goto IL_0062;
						}
						goto IL_004D;
						IL_0062:
						num2 = 1;
						continue;
					}
					IL_0084:
					if (true)
					{
					}
					spr_u1DC.ᜀ().Add(this.ᜃ()[num]);
					long position = A_0.ᜅ().BaseStream.Position;
					((sprḖ)this.ᜂ()[num]).ᜉ(A_0.ᜅ());
					spr\u2465 spr_u = new spr\u2465();
					spr_u.ᜀ((int)position);
					spr_u1DC.ᜁ().Add(spr_u);
					num++;
					num2 = 2;
				}
			}
			IL_0082:
			spr_u1DC.ᜀ().Add(this.ᜃ()[this.ᜃ().Count - 1]);
			A_0.ᜀ(spr_u1DC);
			return;
		}
		}
	}

	// Token: 0x060050BA RID: 20666 RVA: 0x004107B0 File Offset: 0x0040F7B0
	public void ᜁ(spr\u220D A_0)
	{
		spr\u1DC7 spr_u1DC;
		for (;;)
		{
			this.ᜀ();
			A_0.ᜀ().BaseStream.Seek(A_0.ᜈ().ᜧ, SeekOrigin.Begin);
			spr_u1DC = new spr\u1DC7(A_0.ᜈ().ᜨ);
			spr_u1DC.ᜉ(A_0.ᜀ());
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_006C;
				case 1:
					if (num < spr_u1DC.ᜀ().Count - 1)
					{
						A_0.ᜇ().BaseStream.Position = (long)((spr\u2465)spr_u1DC.ᜁ()[num]).ᜀ();
						sprḖ sprḖ = new sprḖ();
						sprḖ.ᜉ(A_0.ᜇ());
						this.ᜂ().Add(sprḖ);
						this.ᜃ().Add(spr_u1DC.ᜀ()[num]);
						num++;
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AB;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_00AB;
				case 3:
					goto IL_006C;
				}
				break;
				IL_006C:
				num2 = 1;
			}
		}
		IL_00AB:
		this.ᜃ().Add(spr_u1DC.ᜀ()[spr_u1DC.ᜀ().Count - 1]);
	}

	// Token: 0x04003A98 RID: 15000
	private ArrayList ᜀ;

	// Token: 0x04003A99 RID: 15001
	private ArrayList ᜁ;

	// Token: 0x04003A9A RID: 15002
	private bool ᜂ;
}

using System;
using System.Collections;
using System.IO;

// Token: 0x020005B7 RID: 1463
internal class spr\u1A9A : sprᲾ
{
	// Token: 0x06002A3B RID: 10811 RVA: 0x00212810 File Offset: 0x00211810
	internal short ᜁ()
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

	// Token: 0x06002A3C RID: 10812 RVA: 0x00212854 File Offset: 0x00211854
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

	// Token: 0x06002A3D RID: 10813 RVA: 0x00212898 File Offset: 0x00211898
	internal ArrayList ᜃ()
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

	// Token: 0x06002A3E RID: 10814 RVA: 0x002128DC File Offset: 0x002118DC
	internal void ᜁ(ArrayList A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002A3F RID: 10815 RVA: 0x00212920 File Offset: 0x00211920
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
		return this.ᜂ;
	}

	// Token: 0x06002A40 RID: 10816 RVA: 0x00212964 File Offset: 0x00211964
	internal void ᜀ(ArrayList A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002A41 RID: 10817 RVA: 0x002129A8 File Offset: 0x002119A8
	private int ᜀ()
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
		return 3 + this.ᜃ().Count * 2 + this.ᜂ().Count * 20;
	}

	// Token: 0x06002A42 RID: 10818 RVA: 0x00212A04 File Offset: 0x00211A04
	protected override void ᜀ(BinaryReader A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜃ().Clear();
				this.ᜂ().Clear();
				int num = sprῖ.ᜁ(A_0);
				long num2 = A_0.BaseStream.Position + (long)num - 1L;
				this.ᜀ(sprῖ.ᜀ(A_0));
				int num3 = 0;
				int num4 = 4;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_0146;
					case 1:
						return;
					case 2:
						goto IL_00E1;
					case 3:
						num4 = 2;
						continue;
					case 4:
						goto IL_013A;
					case 5:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0146;
						default:
						{
							if (false)
							{
							}
							if (num2 <= A_0.BaseStream.Position)
							{
								num4 = 1;
								continue;
							}
							spr\u20EE spr_u20EE = new spr\u20EE();
							spr_u20EE.ᜉ(A_0);
							this.ᜂ().Add(spr_u20EE);
							num4 = 6;
							continue;
						}
						}
						break;
					case 6:
						goto IL_00E1;
					case 7:
						goto IL_013A;
					}
					break;
					IL_0146:
					if (num3 > (int)this.ᜁ())
					{
						num4 = 3;
						continue;
					}
					this.ᜃ().Add(A_0.ReadInt16());
					num3++;
					num4 = 7;
					continue;
					IL_00E1:
					num4 = 5;
					continue;
					IL_013A:
					num4 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06002A43 RID: 10819 RVA: 0x00212B74 File Offset: 0x00211B74
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
		{
			sprῖ.ᜀ(A_0, this.ᜀ() - 1);
			sprῖ.ᜀ(A_0, this.ᜁ());
			IEnumerator enumerator = this.ᜃ().GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_019F;
					case 1:
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						for (;;)
						{
							short num2 = (short)enumerator.Current;
							A_0.Write(num2);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0185;
							}
						}
						IL_0185:
						if (false)
						{
						}
						num = 4;
						continue;
					case 2:
						num = 0;
						continue;
					}
					IL_0140:
					num = 1;
					continue;
					goto IL_0140;
				}
				IL_019F:
				goto IL_0106;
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
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_01E8;
						case 2:
							goto IL_01E6;
						}
						break;
					}
				}
				IL_01E6:
				IL_01E8:;
			}
			return;
			for (;;)
			{
				IL_0106:
				IEnumerator enumerator2 = this.ᜂ().GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							break;
						case 1:
							goto IL_00B8;
						case 2:
						{
							if (!enumerator2.MoveNext())
							{
								num = 4;
								continue;
							}
							spr\u20EE spr_u20EE = (spr\u20EE)enumerator2.Current;
							spr_u20EE.ᜉ(A_0);
							num = 0;
							continue;
						}
						case 4:
							num = 1;
							continue;
						}
						IL_006B:
						num = 2;
						continue;
						goto IL_006B;
					}
					IL_00B8:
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
								goto IL_0103;
							case 1:
								if (disposable2 != null)
								{
									num = 2;
									continue;
								}
								goto IL_0105;
							case 2:
								disposable2.Dispose();
								num = 0;
								continue;
							}
							break;
						}
					}
					IL_0103:
					IL_0105:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x0400218E RID: 8590
	private new short ᜀ;

	// Token: 0x0400218F RID: 8591
	private ArrayList ᜁ = new ArrayList();

	// Token: 0x04002190 RID: 8592
	private ArrayList ᜂ = new ArrayList();
}

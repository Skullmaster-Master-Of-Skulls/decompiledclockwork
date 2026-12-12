using System;

// Token: 0x02000C5E RID: 3166
internal class sprᰄ
{
	// Token: 0x06006222 RID: 25122 RVA: 0x004E1008 File Offset: 0x004E0008
	public sprᰄ(sprᵵ A_0, spr\u20B2 A_1)
	{
		this.ᜀ = A_1;
		this.ᜁ = A_0;
		this.ᜂ = new sprᢰ(A_1);
	}

	// Token: 0x06006223 RID: 25123 RVA: 0x004E1038 File Offset: 0x004E0038
	internal void ᜀ(spr\u1A18 A_0, byte[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0043:
				spr\u25E0 spr_u25E = new spr\u25E0();
				sprῥ sprῥ = new sprῥ(spr_u25E, A_0.ᜂ(), false);
				spr_u25E.ᜀ(sprῥ);
				spr_u25E.ᜁ(new spr\u19DF(A_1, A_2, A_3));
				for (;;)
				{
					IL_006D:
					int num = 10;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_01EE;
						case 1:
							this.ᜀ.ᜀ(A_0.ᜂ().\u1717 + A_0.ᜁ().ᜂ);
							this.ᜂ.ᜀ(A_0.ᜃ());
							num = 2;
							continue;
						case 2:
							goto IL_01AA;
						case 3:
						{
							spr\u20C8 spr_u20C = new spr\u20C8();
							spr\u1B7D spr_u1B7D = new spr\u1B7D(spr_u20C, A_0.ᜁ());
							spr_u20C.ᜀ(spr_u1B7D);
							byte[] array;
							spr_u20C.ᜁ(new spr\u19DF(array));
							if (true)
							{
							}
							num = 4;
							continue;
						}
						case 4:
							if (A_0.ᜁ().ᜂ != -9223372036854775808L)
							{
								num = 1;
								continue;
							}
							goto IL_0214;
						case 5:
						{
							this.ᜀ.ᜀ(A_0.ᜂ().\u1717);
							byte[] array = new byte[A_0.ᜂ().\u1716];
							int num2 = 0;
							num = 7;
							continue;
						}
						case 6:
							if (A_0.ᜂ().\u1716 > 0L)
							{
								num = 5;
								continue;
							}
							goto IL_0214;
						case 7:
							goto IL_01EE;
						case 8:
						{
							byte[] array;
							int num2;
							if (num2 >= array.Length)
							{
								num = 3;
								continue;
							}
							array[num2] = this.ᜀ.ᜄ();
							num2++;
							num = 0;
							continue;
						}
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_006D;
							default:
								if (false)
								{
								}
								num = 6;
								continue;
							}
							break;
						case 10:
							if (A_0.ᜂ().\u1717 > 0L)
							{
								num = 9;
								continue;
							}
							goto IL_0214;
						}
						goto IL_0043;
						IL_01EE:
						num = 8;
					}
				}
			}
			IL_01AA:
			IL_0214:
			A_0.ᜀ().ᜀ(this.ᜁ.ᜀ((ushort)A_0.ᜃ().ᜅ()));
			return;
		}
	}

	// Token: 0x0400442D RID: 17453
	private spr\u20B2 ᜀ;

	// Token: 0x0400442E RID: 17454
	private sprᵵ ᜁ;

	// Token: 0x0400442F RID: 17455
	private sprᢰ ᜂ;
}

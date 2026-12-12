using System;

// Token: 0x02000AEA RID: 2794
internal class spr\u1941
{
	// Token: 0x0600577B RID: 22395 RVA: 0x0045EB80 File Offset: 0x0045DB80
	public void ᜀ(spr\u24E2 A_0)
	{
		for (;;)
		{
			for (;;)
			{
				A_0.ᜁ(this.ᜀ.Length);
				A_0.ᜀ((byte)this.ᜀ[0].ᜂ);
				A_0.ᜀ((byte)this.ᜀ[this.ᜀ.Length - 1].ᜂ);
				spr\u1DD6[] array = this.ᜀ;
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num < array.Length)
						{
							spr\u1DD6 spr_u1DD = array[num];
							spr_u1DD.ᜀ(A_0);
							num++;
							num2 = 3;
							continue;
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
							num2 = 2;
							continue;
						}
						break;
					case 1:
						if (true)
						{
						}
						goto IL_007C;
					case 2:
						return;
					case 3:
						goto IL_007C;
					}
					break;
					IL_007C:
					num2 = 0;
				}
			}
		}
	}

	// Token: 0x04003DEA RID: 15850
	public spr\u1DD6[] ᜀ;
}

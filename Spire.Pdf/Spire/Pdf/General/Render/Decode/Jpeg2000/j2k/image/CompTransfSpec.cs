using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x02000133 RID: 307
	public class CompTransfSpec : ModuleSpec
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x000B1484 File Offset: 0x000B0484
		public virtual bool CompTransfUsed
		{
			get
			{
				int num = 11;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						goto IL_00A2;
					case 2:
						if ((int)this.tileDef[num2] != 0)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto IL_00C0;
					case 3:
						return false;
					case 4:
						return true;
					case 5:
						num2 = this.nTiles - 1;
						num = 7;
						continue;
					case 6:
						if (this.tileDef != null)
						{
							num = 5;
							continue;
						}
						return false;
					case 7:
						goto IL_00A2;
					case 8:
						if (num2 < 0)
						{
							num = 3;
							continue;
						}
						num = 9;
						continue;
					case 9:
						if (this.tileDef[num2] != null)
						{
							num = 0;
							continue;
						}
						goto IL_00C0;
					case 10:
						return true;
					}
					if ((int)this.def != 0)
					{
						num = 10;
						continue;
					}
					num = 6;
					continue;
					IL_00A2:
					num = 8;
					continue;
					IL_00C0:
					num2--;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
				}
				return true;
			}
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000B15C8 File Offset: 0x000B05C8
		public CompTransfSpec(int nt, int nc, byte type)
			: base(nt, nc, type)
		{
		}
	}
}

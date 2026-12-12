using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E51 RID: 3665
	public class SynWTFilterSpec : ModuleSpec
	{
		// Token: 0x06006CBB RID: 27835 RVA: 0x00585CC4 File Offset: 0x00584CC4
		public SynWTFilterSpec(int nt, int nc, byte type)
			: base(nt, nc, type)
		{
		}

		// Token: 0x06006CBC RID: 27836 RVA: 0x00585CDC File Offset: 0x00584CDC
		public virtual int getWTDataType(int t, int c)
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
			SynWTFilter[][] array = (SynWTFilter[][])this.getSpec(t, c);
			return array[0][0].DataType;
		}

		// Token: 0x06006CBD RID: 27837 RVA: 0x00585D30 File Offset: 0x00584D30
		public virtual SynWTFilter[] getHFilters(int t, int c)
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
			SynWTFilter[][] array = (SynWTFilter[][])this.getSpec(t, c);
			return array[0];
		}

		// Token: 0x06006CBE RID: 27838 RVA: 0x00585D7C File Offset: 0x00584D7C
		public virtual SynWTFilter[] getVFilters(int t, int c)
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
			SynWTFilter[][] array = (SynWTFilter[][])this.getSpec(t, c);
			return array[1];
		}

		// Token: 0x06006CBF RID: 27839 RVA: 0x00585DC8 File Offset: 0x00584DC8
		public override string ToString()
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = "";
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						PdfNamedAction.b("\ue788\udf8a\ue48c\ue38e\uf490\ue092ꢔ", num),
						this.nTiles,
						PdfNamedAction.b("莈\ue58a캌\ue08eﲐ\ue392ꢔ", num),
						this.nComp,
						PdfNamedAction.b("莈膊", num)
					});
					int num2 = 0;
					int num3 = 11;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							int num4;
							SynWTFilter[][] array;
							if (num4 >= array[0].Length)
							{
								num3 = 8;
								continue;
							}
							text = text + PdfNamedAction.b("ꦈ", num) + array[0][num4];
							num4++;
							num3 = 4;
							continue;
						}
						case 1:
						{
							if (true)
							{
							}
							SynWTFilter[][] array;
							int num5;
							if (num5 >= array[1].Length)
							{
								num3 = 5;
								continue;
							}
							text = text + PdfNamedAction.b("ꦈ", num) + array[1][num5];
							num5++;
							goto IL_0131;
						}
						case 2:
							goto IL_02C1;
						case 3:
							num2++;
							num3 = 9;
							continue;
						case 4:
							goto IL_02F2;
						case 5:
						{
							text += PdfNamedAction.b("莈", num);
							int num6;
							num6++;
							num3 = 12;
							continue;
						}
						case 6:
							goto IL_02F2;
						case 7:
						{
							int num6;
							if (num6 >= this.nComp)
							{
								num3 = 3;
								continue;
							}
							SynWTFilter[][] array = (SynWTFilter[][])this.getSpec(num2, num6);
							object obj2 = text;
							text = string.Concat(new object[]
							{
								obj2,
								PdfNamedAction.b("ꆈﾊ람", num),
								num2,
								PdfNamedAction.b("ꖈ\ue88a람", num),
								num6,
								PdfNamedAction.b("ꂈ膊", num)
							});
							text += PdfNamedAction.b("肈쎊람", num);
							int num4 = 0;
							num3 = 6;
							continue;
						}
						case 8:
						{
							text += PdfNamedAction.b("莈芊\udb8c떎", num);
							int num5 = 0;
							num3 = 13;
							continue;
						}
						case 9:
							goto IL_0243;
						case 10:
							return text;
						case 11:
							goto IL_0243;
						case 12:
							goto IL_021D;
						case 13:
							goto IL_02C1;
						case 14:
						{
							if (num2 >= this.nTiles)
							{
								num3 = 10;
								continue;
							}
							int num6 = 0;
							num3 = 15;
							continue;
						}
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0131;
							default:
								if (false)
								{
								}
								goto IL_021D;
							}
							break;
						}
						break;
						IL_0131:
						num3 = 2;
						continue;
						IL_021D:
						num3 = 7;
						continue;
						IL_0243:
						num3 = 14;
						continue;
						IL_02C1:
						num3 = 1;
						continue;
						IL_02F2:
						num3 = 0;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06006CC0 RID: 27840 RVA: 0x005860F8 File Offset: 0x005850F8
		public virtual bool isReversible(int t, int c)
		{
			for (;;)
			{
				SynWTFilter[] hfilters = this.getHFilters(t, c);
				SynWTFilter[] vfilters = this.getVFilters(t, c);
				int num = hfilters.Length - 1;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0080;
					case 1:
						num2 = 5;
						continue;
					case 2:
						if (hfilters[num].Reversible)
						{
							num2 = 1;
							continue;
						}
						return false;
					case 3:
						if (num < 0)
						{
							num2 = 6;
							continue;
						}
						num2 = 2;
						continue;
					case 4:
						goto IL_0080;
					case 5:
						if (!vfilters[num].Reversible)
						{
							num2 = 7;
							continue;
						}
						goto IL_0054;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0054;
						default:
							goto IL_00B0;
						}
						break;
					case 7:
						goto IL_00E3;
					}
					break;
					IL_0054:
					num--;
					num2 = 4;
					continue;
					IL_0080:
					num2 = 3;
				}
			}
			return false;
			IL_00B0:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
			IL_00E3:
			return false;
		}
	}
}

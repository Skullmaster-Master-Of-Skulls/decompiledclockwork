using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color.boxes
{
	// Token: 0x02000D70 RID: 3440
	public sealed class PaletteBox : JP2Box
	{
		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060066F2 RID: 26354 RVA: 0x005326BC File Offset: 0x005316BC
		public int NumEntries
		{
			get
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
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060066F3 RID: 26355 RVA: 0x00532700 File Offset: 0x00531700
		public int NumColumns
		{
			get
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
		}

		// Token: 0x060066F4 RID: 26356 RVA: 0x00532744 File Offset: 0x00531744
		public PaletteBox(RandomAccessIO in_Renamed, int boxStart)
			: base(in_Renamed, boxStart)
		{
			this.ᜀ();
		}

		// Token: 0x060066F5 RID: 26357 RVA: 0x00532760 File Offset: 0x00531760
		internal void ᜀ()
		{
			int num = 17;
			switch (0)
			{
			default:
				for (;;)
				{
					byte[] array = new byte[4];
					this.in_Renamed.seek(this.dataStart);
					this.in_Renamed.readFully(array, 0, 3);
					this.ᜀ = (int)ICCProfile.getShort(array, 0) & 65535;
					this.ᜁ = (int)array[2] & 65535;
					this.ᜂ = new short[this.ᜁ];
					array = new byte[this.ᜁ];
					this.in_Renamed.readFully(array, 0, this.ᜁ);
					int num2 = 0;
					int num3 = 19;
					for (;;)
					{
						int num5;
						int num6;
						int bitDepth;
						int num7;
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_010B;
							default:
								goto IL_03C9;
							}
							break;
						case 1:
						{
							int num4;
							switch (num4)
							{
							case 1:
								this.in_Renamed.readFully(array, 0, 1);
								num5 = (int)array[0];
								num3 = 11;
								continue;
							case 2:
								this.in_Renamed.readFully(array, 0, 2);
								num5 = (int)ICCProfile.getShort(array, 0);
								if (true)
								{
								}
								num3 = 15;
								continue;
							default:
								num3 = 10;
								continue;
							}
							break;
						}
						case 2:
							goto IL_01A3;
						case 3:
							if (num2 >= this.ᜁ)
							{
								num3 = 23;
								continue;
							}
							this.ᜂ[num2] = (short)((int)array[num2] & 4095);
							num2++;
							num3 = 2;
							continue;
						case 4:
							if (num2 >= this.ᜀ)
							{
								num3 = 0;
								continue;
							}
							this.ᜃ[num2] = new int[this.ᜁ];
							num6 = 0;
							num3 = 14;
							continue;
						case 5:
							goto IL_0262;
						case 6:
							num3 = 13;
							continue;
						case 7:
							goto IL_0328;
						case 8:
						{
							if (num6 >= this.ᜁ)
							{
								num3 = 12;
								continue;
							}
							bitDepth = (int)this.getBitDepth(num6);
							bool flag = this.isSigned(num6);
							int num4 = this.ᜀ(num6);
							num3 = 1;
							continue;
						}
						case 9:
						{
							bool flag;
							if (flag)
							{
								num3 = 6;
								continue;
							}
							num7 = (1 << bitDepth) - 1;
							this.ᜃ[num2][num6] = num7 & num5;
							num3 = 20;
							continue;
						}
						case 10:
							num3 = 7;
							continue;
						case 11:
							goto IL_0133;
						case 12:
							num2++;
							num3 = 18;
							continue;
						case 13:
							if ((num5 & (1 << bitDepth - 1)) == 0)
							{
								num3 = 22;
								continue;
							}
							goto IL_010B;
						case 14:
							goto IL_017D;
						case 15:
							goto IL_0133;
						case 16:
							goto IL_017D;
						case 17:
							goto IL_0262;
						case 18:
							goto IL_0277;
						case 19:
							goto IL_01A3;
						case 20:
							goto IL_0262;
						case 21:
							goto IL_0277;
						case 22:
							num7 = (1 << bitDepth) - 1;
							this.ᜃ[num2][num6] = num7 & num5;
							num3 = 5;
							continue;
						case 23:
							this.ᜃ = new int[this.ᜀ * this.ᜁ][];
							array = new byte[2];
							num2 = 0;
							num3 = 21;
							continue;
						}
						break;
						IL_010B:
						num7 = -1 << bitDepth;
						this.ᜃ[num2][num6] = num7 | num5;
						num3 = 17;
						continue;
						IL_0133:
						num3 = 9;
						continue;
						IL_017D:
						num3 = 8;
						continue;
						IL_01A3:
						num3 = 3;
						continue;
						IL_0262:
						num6++;
						num3 = 16;
						continue;
						IL_0277:
						num3 = 4;
					}
				}
				IL_0328:
				throw new ColorSpaceException(PdfNamedAction.b("ﾎ\uf090ﾒ\uf094\ue396\ued98ﺚ\uee9c뾞욠톢삤욦\udda8캪\udfac辮얰\udbb2풴\ud9b6馸誺讼龾ꏀꫂ뇄듆\ue9c8꿊\ua8cc\uaaceꇐ\uf3d2믔룖귘ﯚ껜꫞釠鏢諤闦鷨軪觬", num));
				IL_03C9:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x060066F6 RID: 26358 RVA: 0x00532B48 File Offset: 0x00531B48
		public bool isSigned(int column)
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
			return (this.ᜂ[column] & 128) == 1;
		}

		// Token: 0x060066F7 RID: 26359 RVA: 0x00532B94 File Offset: 0x00531B94
		public bool isUnSigned(int column)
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
			return !this.isSigned(column);
		}

		// Token: 0x060066F8 RID: 26360 RVA: 0x00532BDC File Offset: 0x00531BDC
		public short getBitDepth(int column)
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
			return (this.ᜂ[column] & 127) + 1;
		}

		// Token: 0x060066F9 RID: 26361 RVA: 0x00532C28 File Offset: 0x00531C28
		public int getEntry(int column, int entry)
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
			return this.ᜃ[entry][column];
		}

		// Token: 0x060066FA RID: 26362 RVA: 0x00532C70 File Offset: 0x00531C70
		public override string ToString()
		{
			int num = 10;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("펇\uda89\ued8b\ue28d\uf58f\ue691\ue093\uf395\uda97\uf599\ue49b뺝", num)).Append(PdfNamedAction.b("\ue687\uef89\ue28b揄\ue28fﮑ\uf193\ue595ꖗ몙", num)).Append(Convert.ToString(this.ᜀ)).Append(PdfNamedAction.b("ꒇꪉ\ue28b\ued8dﾏﺑ\ue193ﮕ\uf697\ue999ꆛ뺝", num))
					.Append(Convert.ToString(this.ᜁ))
					.Append(PdfNamedAction.b("ꒇꪉ\uee8b\ue78d\ue48f\uf691\uf193\ue695\uec97\uf299벛\uee9d얟킡蒣얥잧용\ud9ab쎭\udeaf辱钳麵", num));
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 >= this.ᜁ)
						{
							num3 = 4;
							continue;
						}
						num3 = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009F;
						default:
							if (false)
							{
							}
							stringBuilder.Append(this.getBitDepth(num2)).Append(this.isSigned(num2) ? PdfNamedAction.b("\udb87", num) : PdfNamedAction.b("\udd87", num)).Append((num2 < this.ᜁ - 1) ? PdfNamedAction.b("ꒇꪉ", num) : "");
							num2++;
							if (true)
							{
							}
							num3 = 3;
							continue;
						}
						break;
					case 2:
						goto IL_009F;
					case 3:
						goto IL_0155;
					case 4:
						goto IL_0177;
					}
					break;
					IL_0155:
					num3 = 0;
					continue;
					IL_009F:
					goto IL_0155;
				}
			}
			IL_0177:
			return stringBuilder.Append(PdfNamedAction.b("ꆇ힉", num)).ToString();
		}

		// Token: 0x060066FB RID: 26363 RVA: 0x00532E10 File Offset: 0x00531E10
		private int ᜀ(int A_0)
		{
			int bitDepth = (int)this.getBitDepth(A_0);
			if (bitDepth / 8 + bitDepth % 8 != 0)
			{
				if (true)
				{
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
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x060066FC RID: 26364 RVA: 0x00532E64 File Offset: 0x00531E64
		static PaletteBox()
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
			JP2Box.type = 1885564018;
		}

		// Token: 0x04004EBE RID: 20158
		private int ᜀ;

		// Token: 0x04004EBF RID: 20159
		private byte[] \u2609\u008F\u009B\u0090;

		// Token: 0x04004EC0 RID: 20160
		private float[] \u2609\u00A6\u009E\u00AC;

		// Token: 0x04004EC1 RID: 20161
		private int ᜁ;

		// Token: 0x04004EC2 RID: 20162
		private short[] ᜂ;

		// Token: 0x04004EC3 RID: 20163
		private int[][] ᜃ;
	}
}

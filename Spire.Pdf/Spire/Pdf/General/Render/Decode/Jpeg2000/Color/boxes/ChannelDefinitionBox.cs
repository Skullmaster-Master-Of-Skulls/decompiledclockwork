using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color.boxes
{
	// Token: 0x02000D6D RID: 3437
	public sealed class ChannelDefinitionBox : JP2Box
	{
		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060066D0 RID: 26320 RVA: 0x005313C4 File Offset: 0x005303C4
		public int NDefs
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

		// Token: 0x060066D1 RID: 26321 RVA: 0x00531408 File Offset: 0x00530408
		public ChannelDefinitionBox(RandomAccessIO in_Renamed, int boxStart)
			: base(in_Renamed, boxStart)
		{
			this.ᜀ();
		}

		// Token: 0x060066D2 RID: 26322 RVA: 0x00531434 File Offset: 0x00530434
		private void ᜀ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					byte[] array = new byte[8];
					this.in_Renamed.seek(this.dataStart);
					this.in_Renamed.readFully(array, 0, 2);
					this.ᜀ = (int)ICCProfile.getShort(array, 0) & 65535;
					int num = this.dataStart + 2;
					this.in_Renamed.seek(num);
					int num2 = 0;
					if (true)
					{
					}
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							if (num2 >= this.ᜀ)
							{
								num3 = 2;
								continue;
							}
							this.in_Renamed.readFully(array, 0, 6);
							ICCProfile.getShort(array, 0);
							int[] array2 = new int[]
							{
								this.ᜂ(array),
								this.ᜁ(array),
								this.ᜀ(array)
							};
							this.ᜁ[array2[0]] = array2;
							num2++;
							goto IL_0126;
						}
						case 1:
							goto IL_0094;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0126;
							default:
								goto IL_00CB;
							}
							break;
						case 3:
							goto IL_0094;
						}
						break;
						IL_0094:
						num3 = 0;
						continue;
						IL_0126:
						num3 = 3;
					}
				}
				IL_00CB:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x060066D3 RID: 26323 RVA: 0x00531578 File Offset: 0x00530578
		public int getCn(int asoc)
		{
			int[] array;
			for (;;)
			{
				IEnumerator enumerator = this.ᜁ.Keys.GetEnumerator();
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00BE;
					case 1:
						if (true)
						{
						}
						if (asoc == this.ᜀ(array))
						{
							num = 0;
							continue;
						}
						goto IL_0037;
					case 2:
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						array = (int[])this.ᜁ[enumerator.Current];
						num = 1;
						continue;
					case 3:
						goto IL_004F;
					case 4:
						goto IL_0037;
					}
					break;
					IL_0037:
					num = 2;
				}
			}
			IL_004F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return asoc;
			IL_00BE:
			return this.ᜂ(array);
		}

		// Token: 0x060066D4 RID: 26324 RVA: 0x00531648 File Offset: 0x00530648
		public int getTyp(int channel)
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
			int[] array = (int[])this.ᜁ[channel];
			return this.ᜁ(array);
		}

		// Token: 0x060066D5 RID: 26325 RVA: 0x005316A4 File Offset: 0x005306A4
		public int getAsoc(int channel)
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
			int[] array = (int[])this.ᜁ[channel];
			return this.ᜀ(array);
		}

		// Token: 0x060066D6 RID: 26326 RVA: 0x00531700 File Offset: 0x00530700
		public override string ToString()
		{
			int num = 17;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("풎튐ﮒ\uf494練\uf798ﺚ\uf19c\udb9e쒠얢첤즦삨\udfaa쒬삮\udfb0\uf1b2\udab4쾶馸", num)).Append(JP2Box.eol).Append(PdfNamedAction.b("꾎놐", num));
				stringBuilder.Append(PdfNamedAction.b("\ue18e\uf590\uf692\uf394\ue496꒘뮚", num)).Append(Convert.ToString(this.ᜀ));
				IEnumerator enumerator = this.ᜁ.Keys.GetEnumerator();
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A0;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 2;
							continue;
						}
						int[] array = (int[])this.ᜁ[enumerator.Current];
						stringBuilder.Append(JP2Box.eol).Append(PdfNamedAction.b("꾎놐", num)).Append(PdfNamedAction.b("첎ﾐ꺒떔", num))
							.Append(Convert.ToString(this.ᜂ(array)))
							.Append(PdfNamedAction.b("ꎎ놐", num))
							.Append(PdfNamedAction.b("\udb8e\ue890\ue392ꢔ랖", num))
							.Append(Convert.ToString(this.ᜁ(array)))
							.Append(PdfNamedAction.b("ꎎ놐", num))
							.Append(PdfNamedAction.b("캎\ue290ﲒ\uf694ꪖ릘", num))
							.Append(Convert.ToString(this.ᜀ(array)));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A0;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					case 2:
						goto IL_00C1;
					case 3:
						if (true)
						{
						}
						goto IL_00A0;
					}
					break;
					IL_00A0:
					num2 = 1;
				}
			}
			IL_00C1:
			stringBuilder.Append(PdfNamedAction.b("튎", num));
			return stringBuilder.ToString();
		}

		// Token: 0x060066D7 RID: 26327 RVA: 0x005318EC File Offset: 0x005308EC
		private int ᜂ(byte[] A_0)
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
			return (int)ICCProfile.getShort(A_0, 0);
		}

		// Token: 0x060066D8 RID: 26328 RVA: 0x00531930 File Offset: 0x00530930
		private int ᜁ(byte[] A_0)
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
			return (int)ICCProfile.getShort(A_0, 2);
		}

		// Token: 0x060066D9 RID: 26329 RVA: 0x00531974 File Offset: 0x00530974
		private int ᜀ(byte[] A_0)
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
			return (int)ICCProfile.getShort(A_0, 4);
		}

		// Token: 0x060066DA RID: 26330 RVA: 0x005319B8 File Offset: 0x005309B8
		private int ᜂ(int[] A_0)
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
			return A_0[0];
		}

		// Token: 0x060066DB RID: 26331 RVA: 0x005319F8 File Offset: 0x005309F8
		private int ᜁ(int[] A_0)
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
			return A_0[1];
		}

		// Token: 0x060066DC RID: 26332 RVA: 0x00531A38 File Offset: 0x00530A38
		private int ᜀ(int[] A_0)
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
			return A_0[2];
		}

		// Token: 0x060066DD RID: 26333 RVA: 0x00531A78 File Offset: 0x00530A78
		static ChannelDefinitionBox()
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
			JP2Box.type = 1667523942;
		}

		// Token: 0x04004EAB RID: 20139
		private float \u25D8\u0093\u009F\u0082;

		// Token: 0x04004EAC RID: 20140
		private string[] \u2593\u00AB\u0094\u009F;

		// Token: 0x04004EAD RID: 20141
		private int \u2460\u008F\u009D\u0081;

		// Token: 0x04004EAE RID: 20142
		private float[] \u2460\u00A3\u0093\u0085;

		// Token: 0x04004EAF RID: 20143
		private int \u2609\u00AB\u0081\u00A6;

		// Token: 0x04004EB0 RID: 20144
		private int ᜀ;

		// Token: 0x04004EB1 RID: 20145
		private int \u25D9\u00A4\u00A8\u0099;

		// Token: 0x04004EB2 RID: 20146
		private Hashtable ᜁ = Hashtable.Synchronized(new Hashtable());
	}
}

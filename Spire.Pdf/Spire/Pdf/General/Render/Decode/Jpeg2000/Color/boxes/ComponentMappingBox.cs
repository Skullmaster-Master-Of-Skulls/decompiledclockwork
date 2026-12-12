using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color.boxes
{
	// Token: 0x02000D6F RID: 3439
	public sealed class ComponentMappingBox : JP2Box
	{
		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060066E7 RID: 26343 RVA: 0x00532170 File Offset: 0x00531170
		public int NChannels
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

		// Token: 0x060066E8 RID: 26344 RVA: 0x005321B4 File Offset: 0x005311B4
		public ComponentMappingBox(RandomAccessIO in_Renamed, int boxStart)
			: base(in_Renamed, boxStart)
		{
			this.ᜀ();
		}

		// Token: 0x060066E9 RID: 26345 RVA: 0x005321E4 File Offset: 0x005311E4
		internal void ᜀ()
		{
			for (;;)
			{
				this.ᜀ = (this.boxEnd - this.dataStart) / 4;
				this.in_Renamed.seek(this.dataStart);
				int num = this.dataStart;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= this.boxEnd)
						{
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0057;
						default:
						{
							if (false)
							{
							}
							byte[] array = new byte[4];
							this.in_Renamed.readFully(array, 0, 4);
							this.ᜁ.Add(array);
							num += 4;
							num2 = 2;
							continue;
						}
						}
						break;
					case 1:
						if (true)
						{
						}
						goto IL_0057;
					case 2:
						goto IL_0057;
					case 3:
						return;
					}
					break;
					IL_0057:
					num2 = 0;
				}
			}
		}

		// Token: 0x060066EA RID: 26346 RVA: 0x005322BC File Offset: 0x005312BC
		public int getCMP(int channel)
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
			byte[] array = (byte[])this.ᜁ[channel];
			return (int)ICCProfile.getShort(array, 0) & 65535;
		}

		// Token: 0x060066EB RID: 26347 RVA: 0x00532318 File Offset: 0x00531318
		public short getMTYP(int channel)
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
			byte[] array = (byte[])this.ᜁ[channel];
			return (short)(array[2] & byte.MaxValue);
		}

		// Token: 0x060066EC RID: 26348 RVA: 0x00532370 File Offset: 0x00531370
		public short getPCOL(int channel)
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
			byte[] array = (byte[])this.ᜁ[channel];
			return (short)(array[3] & byte.MaxValue);
		}

		// Token: 0x060066ED RID: 26349 RVA: 0x005323C8 File Offset: 0x005313C8
		public override string ToString()
		{
			int num = 19;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("쪐킒杖殺\ue998\uf49a\uf39c爵쾠힢\ue8a4욦\ud9a8\udbaa쒬솮횰\uf1b2\udab4쾶馸", num)).Append(PdfNamedAction.b("놐뎒", num));
				stringBuilder.Append(PdfNamedAction.b("ﾐ킒ﶔ\uf696\uf798\uf59a\uf89c\uf39e튠麢薤", num)).Append(Convert.ToString(this.ᜀ));
				IEnumerator enumerator = this.ᜁ.GetEnumerator();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!enumerator.MoveNext())
						{
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008E;
						default:
						{
							if (false)
							{
							}
							byte[] array = (byte[])enumerator.Current;
							stringBuilder.Append(JP2Box.eol).Append(PdfNamedAction.b("놐뎒", num)).Append(PdfNamedAction.b("튐\ude92얔ꪖ릘", num))
								.Append(Convert.ToString(this.ᜂ(array)))
								.Append(PdfNamedAction.b("붐뎒", num));
							stringBuilder.Append(PdfNamedAction.b("\udc90잒첔잖꒘뮚", num)).Append(Convert.ToString(this.ᜁ(array))).Append(PdfNamedAction.b("붐뎒", num));
							stringBuilder.Append(PdfNamedAction.b("손킒\uda94\udb96꒘뮚", num)).Append(Convert.ToString(this.ᜀ(array)));
							num2 = 2;
							continue;
						}
						}
						break;
					case 1:
						if (true)
						{
						}
						goto IL_008E;
					case 2:
						goto IL_008E;
					case 3:
						goto IL_00B9;
					}
					break;
					IL_008E:
					num2 = 0;
				}
			}
			IL_00B9:
			stringBuilder.Append(PdfNamedAction.b("첐", num));
			return stringBuilder.ToString();
		}

		// Token: 0x060066EE RID: 26350 RVA: 0x0053259C File Offset: 0x0053159C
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
			return (int)ICCProfile.getShort(A_0, 0) & 65535;
		}

		// Token: 0x060066EF RID: 26351 RVA: 0x005325E4 File Offset: 0x005315E4
		private short ᜁ(byte[] A_0)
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
			return (short)(A_0[2] & byte.MaxValue);
		}

		// Token: 0x060066F0 RID: 26352 RVA: 0x0053262C File Offset: 0x0053162C
		private short ᜀ(byte[] A_0)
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
			return (short)(A_0[3] & byte.MaxValue);
		}

		// Token: 0x060066F1 RID: 26353 RVA: 0x00532674 File Offset: 0x00531674
		static ComponentMappingBox()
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
			JP2Box.type = 1668112752;
		}

		// Token: 0x04004EB9 RID: 20153
		private int \u25D8\u00AC\u0091\u00A3;

		// Token: 0x04004EBA RID: 20154
		private float[] \u2460\u00A0\u00B0\u009A;

		// Token: 0x04004EBB RID: 20155
		private long \u2593\u008C\u00A7\u008C;

		// Token: 0x04004EBC RID: 20156
		private int ᜀ;

		// Token: 0x04004EBD RID: 20157
		private ArrayList ᜁ = ArrayList.Synchronized(new ArrayList(10));
	}
}

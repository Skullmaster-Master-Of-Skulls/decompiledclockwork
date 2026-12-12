using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.fileformat.writer
{
	// Token: 0x02000E8C RID: 3724
	public class FileFormatWriter
	{
		// Token: 0x06006DB4 RID: 28084 RVA: 0x00591A60 File Offset: 0x00590A60
		public FileFormatWriter(string filename, int height, int width, int nc, int[] bpc, int clength)
		{
			this.ᜆ = height;
			this.ᜇ = width;
			this.ᜈ = nc;
			this.ᜉ = bpc;
			this.ᜅ = filename;
			this.ᜋ = clength;
			this.ᜊ = false;
			int num = bpc[0];
			for (int i = nc - 1; i > 0; i--)
			{
				if (bpc[i] != num)
				{
					this.ᜊ = true;
				}
			}
		}

		// Token: 0x06006DB5 RID: 28085 RVA: 0x00591AD4 File Offset: 0x00590AD4
		public virtual int writeFileFormat()
		{
			int num = 19;
			try
			{
				this.ᜄ = new BEBufferedRandomAccessFile(this.ᜅ, PdfNamedAction.b("\ue390\ue492뺔", num));
				byte[] array = new byte[this.ᜋ];
				this.ᜄ.readFully(array, 0, this.ᜋ);
				this.ᜄ.seek(0);
				this.ᜄ.writeInt(12);
				this.ᜄ.writeInt(1783636000);
				this.ᜄ.writeInt(218793738);
				this.writeFileTypeBox();
				this.writeJP2HeaderBox();
				this.writeContiguousCodeStreamBox(array);
				this.ᜄ.close();
				goto IL_00E8;
			}
			catch (Exception ex)
			{
				throw new ApplicationException(PdfNamedAction.b("풐\ue192\ue794\uf896\ueb98뮚\uea9c\uf79e좠쾢삤螦\udea8\ud9aa쒬\udbae\ud8b0\uddb2튴鞶\uf3b8\uebba込龾Ꟁꫂ꧄ꋆ\ue9c8귊ꋌ뷎볐닒ꇔￖ\uebd8\uf2da\ue7dc\uffde", num) + ex.Message + PdfNamedAction.b("鮐", num) + ex.StackTrace);
			}
			goto IL_00D4;
			IL_00E8:
			while (!this.ᜊ)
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
					return 85;
				}
			}
			IL_00D4:
			if (true)
			{
			}
			return 85 + this.ᜈ + 8;
		}

		// Token: 0x06006DB6 RID: 28086 RVA: 0x00591C0C File Offset: 0x00590C0C
		public virtual void writeFileTypeBox()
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
			this.ᜄ.writeInt(20);
			this.ᜄ.writeInt(1718909296);
			this.ᜄ.writeInt(1785737760);
			this.ᜄ.writeInt(0);
			this.ᜄ.writeInt(1785737760);
		}

		// Token: 0x06006DB7 RID: 28087 RVA: 0x00591C90 File Offset: 0x00590C90
		public virtual void writeJP2HeaderBox()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜊ)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00EB;
					}
					break;
				case 2:
					goto IL_003E;
				case 3:
					this.writeBitsPerComponentBox();
					num = 1;
					continue;
				case 5:
					goto IL_003E;
				case 6:
					this.ᜄ.writeInt(53 + this.ᜈ);
					num = 5;
					continue;
				}
				IL_002C:
				if (this.ᜊ)
				{
					num = 6;
					continue;
				}
				this.ᜄ.writeInt(45);
				num = 2;
				continue;
				goto IL_002C;
				IL_003E:
				this.ᜄ.writeInt(1785737832);
				this.writeImageHeaderBox();
				this.writeColourSpecificationBox();
				num = 0;
			}
			IL_00EB:
			if (false)
			{
			}
		}

		// Token: 0x06006DB8 RID: 28088 RVA: 0x00591D90 File Offset: 0x00590D90
		public virtual void writeBitsPerComponentBox()
		{
			for (;;)
			{
				this.ᜄ.writeInt(8 + this.ᜈ);
				this.ᜄ.writeInt(1651532643);
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= this.ᜈ)
						{
							num2 = 3;
							continue;
						}
						this.ᜄ.writeByte(this.ᜉ[num] - 1);
						num++;
						num2 = 2;
						continue;
					case 1:
						goto IL_0047;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0047;
						}
						break;
					case 3:
						return;
					}
					break;
					IL_0047:
					num2 = 0;
				}
			}
		}

		// Token: 0x06006DB9 RID: 28089 RVA: 0x00591E54 File Offset: 0x00590E54
		public virtual void writeColourSpecificationBox()
		{
			this.ᜄ.writeInt(15);
			this.ᜄ.writeInt(1668246642);
			this.ᜄ.writeByte(1);
			this.ᜄ.writeByte(0);
			this.ᜄ.writeByte(0);
			if (this.ᜈ <= 1)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜄ.writeInt(17);
					return;
				}
			}
			this.ᜄ.writeInt(16);
		}

		// Token: 0x06006DBA RID: 28090 RVA: 0x00591EF8 File Offset: 0x00590EF8
		public virtual void writeImageHeaderBox()
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F3;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜄ.writeInt(22);
					this.ᜄ.writeInt(1768449138);
					this.ᜄ.writeInt(this.ᜆ);
					this.ᜄ.writeInt(this.ᜇ);
					this.ᜄ.writeShort(this.ᜈ);
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00F3;
						case 1:
							this.ᜄ.writeByte(255);
							num = 0;
							continue;
						case 2:
							if (this.ᜊ)
							{
								num = 1;
								continue;
							}
							this.ᜄ.writeByte(this.ᜉ[0] - 1);
							num = 3;
							continue;
						case 3:
							goto IL_00D6;
						}
						break;
					}
					break;
				}
				}
			}
			IL_00D6:
			IL_00F3:
			this.ᜄ.writeByte(7);
			this.ᜄ.writeByte(1);
			this.ᜄ.writeByte(0);
		}

		// Token: 0x06006DBB RID: 28091 RVA: 0x00592020 File Offset: 0x00591020
		public virtual void writeContiguousCodeStreamBox(byte[] cs)
		{
			for (;;)
			{
				this.ᜄ.writeInt(this.ᜋ + 8);
				this.ᜄ.writeInt(1785737827);
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_004F;
					case 1:
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							goto IL_004F;
						}
						break;
					case 3:
						if (num >= this.ᜋ)
						{
							num2 = 1;
							continue;
						}
						this.ᜄ.writeByte((int)cs[num]);
						num++;
						num2 = 2;
						continue;
					}
					break;
					IL_004F:
					num2 = 3;
				}
			}
		}

		// Token: 0x04005B20 RID: 23328
		private long \u2460ª\u008E\u008F;

		// Token: 0x04005B21 RID: 23329
		private const int ᜀ = 15;

		// Token: 0x04005B22 RID: 23330
		private const int ᜁ = 20;

		// Token: 0x04005B23 RID: 23331
		private long[] \u2460\u0091\u008E\u00AF;

		// Token: 0x04005B24 RID: 23332
		private const int ᜂ = 22;

		// Token: 0x04005B25 RID: 23333
		private const int ᜃ = 8;

		// Token: 0x04005B26 RID: 23334
		private BEBufferedRandomAccessFile ᜄ;

		// Token: 0x04005B27 RID: 23335
		private long \u2593\u0091\u00A6\u00A2;

		// Token: 0x04005B28 RID: 23336
		private string ᜅ;

		// Token: 0x04005B29 RID: 23337
		private int ᜆ;

		// Token: 0x04005B2A RID: 23338
		private int ᜇ;

		// Token: 0x04005B2B RID: 23339
		private int ᜈ;

		// Token: 0x04005B2C RID: 23340
		private int[] ᜉ;

		// Token: 0x04005B2D RID: 23341
		private bool ᜊ;

		// Token: 0x04005B2E RID: 23342
		private string[] \u2593\u0091\u008A\u00A5;

		// Token: 0x04005B2F RID: 23343
		private int \u2460\u0089\u00AD\u00A2;

		// Token: 0x04005B30 RID: 23344
		private int ᜋ;
	}
}

using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CF9 RID: 3321
	public class StreamMsgLogger : MsgLogger
	{
		// Token: 0x060064B8 RID: 25784 RVA: 0x00503E24 File Offset: 0x00502E24
		public StreamMsgLogger(Stream outstr, Stream errstr, int lw)
		{
			this.ᜀ = new StreamWriter(outstr, Encoding.Default)
			{
				AutoFlush = true
			};
			this.ᜁ = new StreamWriter(errstr, Encoding.Default)
			{
				AutoFlush = true
			};
			this.ᜂ = new MsgPrinter(lw);
		}

		// Token: 0x060064B9 RID: 25785 RVA: 0x00503E78 File Offset: 0x00502E78
		public StreamMsgLogger(StreamWriter outstr, StreamWriter errstr, int lw)
		{
			this.ᜀ = new StreamWriter(outstr.BaseStream, outstr.Encoding)
			{
				AutoFlush = true
			};
			this.ᜁ = new StreamWriter(errstr.BaseStream, errstr.Encoding)
			{
				AutoFlush = true
			};
			this.ᜂ = new MsgPrinter(lw);
		}

		// Token: 0x060064BA RID: 25786 RVA: 0x00503ED8 File Offset: 0x00502ED8
		public virtual void printmsg(int sev, string msg)
		{
			int num = 18;
			string text;
			StreamWriter streamWriter;
			for (;;)
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_012C;
					case 1:
						goto IL_00A6;
					case 2:
						goto IL_014F;
					case 3:
						switch (sev)
						{
						case 0:
							text = PdfNamedAction.b("쮏\ude91\udb93톕얗ꂙ벛", num);
							streamWriter = this.ᜀ;
							num2 = 0;
							continue;
						case 1:
							text = PdfNamedAction.b("쮏\udb91\uda93킕힗잙ꚛ뺝", num);
							streamWriter = this.ᜀ;
							num2 = 4;
							continue;
						case 2:
							text = PdfNamedAction.b("쮏양햓쒕횗펙튛\ud99dﶟ颡蒣", num);
							streamWriter = this.ᜁ;
							num2 = 2;
							continue;
						case 3:
							text = PdfNamedAction.b("쮏힑욓쒕힗좙솛꒝肟", num);
							streamWriter = this.ᜁ;
							num2 = 1;
							continue;
						default:
							num2 = 5;
							continue;
						}
						break;
					case 4:
						goto IL_00CC;
					case 5:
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
							break;
						}
						num2 = 6;
						continue;
					case 6:
						goto IL_00DC;
					}
					break;
				}
			}
			IL_00A6:
			IL_00CC:
			goto IL_0151;
			IL_00DC:
			throw new ArgumentException(PdfNamedAction.b("쎏\uf791\ue293\uf395\uea97\uf399\ue89b\ue79d肟", num) + sev + PdfNamedAction.b("낏ﲑﮓ\ue295뢗\uec99ﶛ\uf29d즟욡誣", num));
			IL_012C:
			IL_014F:
			IL_0151:
			this.ᜂ.print(streamWriter, 0, text.Length, text + msg);
			streamWriter.Flush();
		}

		// Token: 0x060064BB RID: 25787 RVA: 0x00504058 File Offset: 0x00503058
		public virtual void println(string str, int flind, int ind)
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
			this.ᜂ.print(this.ᜀ, flind, ind, str);
		}

		// Token: 0x060064BC RID: 25788 RVA: 0x005040A8 File Offset: 0x005030A8
		public virtual void flush()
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
			this.ᜀ.Flush();
		}

		// Token: 0x04004ADC RID: 19164
		private StreamWriter ᜀ;

		// Token: 0x04004ADD RID: 19165
		private string[] \u2460\u0093\u0090\u0094;

		// Token: 0x04004ADE RID: 19166
		private byte \u25D8\u0098\u00AD\u00A9;

		// Token: 0x04004ADF RID: 19167
		private StreamWriter ᜁ;

		// Token: 0x04004AE0 RID: 19168
		private MsgPrinter ᜂ;
	}
}

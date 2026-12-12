using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder
{
	// Token: 0x02000D22 RID: 3362
	public class DecLyrdCBlk : CodedCBlk
	{
		// Token: 0x060065DD RID: 26077 RVA: 0x00516AA8 File Offset: 0x00515AA8
		public override string ToString()
		{
			int num = 11;
			string text;
			for (;;)
			{
				IL_002D:
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0266:
					text += PdfNamedAction.b("ꦈ\uf08a", num);
					num2 = 0;
					num3 = 1;
					break;
				default:
					if (false)
					{
					}
					text = string.Concat(new object[]
					{
						PdfNamedAction.b("쪈\ue48a\ue98c\uea8e\uf590뎒\uf694\uf896ﶘﺚ난ﶞ춠첢욤첦覨莪", num),
						this.m,
						PdfNamedAction.b("ꖈ", num),
						this.n,
						PdfNamedAction.b("ꂈ놊권", num),
						this.skipMSBP,
						PdfNamedAction.b("ꦈ욊\ude8c춎놐\ue092ﺔﺖ\ue998\ueb9a\uf89cﮞ趠莢", num),
						this.dl,
						PdfNamedAction.b("ꦈ\ue98a\uf48cﮎ\uf490\ue092릔랖", num),
						this.nTrunc,
						PdfNamedAction.b("ꦈﾊﾌ搜ﾐ\uf092\uf494\ue396\uf098\uf49a\uf39c뾞토첢첤즦\udda8\ud8aa膬辮", num),
						this.nl,
						PdfNamedAction.b("ꦈ\ue78a\uec8c\uf68e\uf490\ue192\ue694뮖릘\ueb9a\uef9c\uf09e욠톢삤풦\udaa8슪\udbac쪮貰", num),
						this.prog,
						PdfNamedAction.b("ꖈꮊ\uf88c\ue38e\ue990꺒", num),
						this.ulx,
						PdfNamedAction.b("ꖈꮊ\uf88c\ue38e\ue890꺒", num),
						this.uly,
						PdfNamedAction.b("ꖈꮊ戴늎", num),
						this.w,
						PdfNamedAction.b("ꖈꮊ\ue58c늎", num),
						this.h,
						PdfNamedAction.b("ꖈꮊ\ueb8cﮎ\ue190\uda92\uf194\uef96꒘", num),
						this.ftpIdx
					});
					if (true)
					{
					}
					num3 = 6;
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_020E;
					case 1:
						goto IL_0210;
					case 2:
						text += PdfNamedAction.b("ꦈ\uf68a", num);
						num3 = 3;
						continue;
					case 3:
						return text;
					case 4:
						goto IL_0210;
					case 5:
						if (num2 >= this.tsLengths.Length)
						{
							num3 = 2;
							continue;
						}
						text = text + PdfNamedAction.b("ꦈ", num) + this.tsLengths[num2];
						num2++;
						num3 = 4;
						continue;
					case 6:
						if (this.tsLengths != null)
						{
							num3 = 0;
							continue;
						}
						return text;
					}
					goto IL_002D;
					IL_0210:
					num3 = 5;
				}
				IL_020E:
				goto IL_0266;
			}
			return text;
		}

		// Token: 0x04004C13 RID: 19475
		public int ulx;

		// Token: 0x04004C14 RID: 19476
		public int uly;

		// Token: 0x04004C15 RID: 19477
		public int w;

		// Token: 0x04004C16 RID: 19478
		private float[] \u25D8\u0080\u009C\u0095;

		// Token: 0x04004C17 RID: 19479
		private float[] \u25D8\u008D\u0088\u0086;

		// Token: 0x04004C18 RID: 19480
		public int h;

		// Token: 0x04004C19 RID: 19481
		private byte[] \u2609\u009B\u0084\u009D;

		// Token: 0x04004C1A RID: 19482
		private byte[] \u2593\u00A9\u00A8\u009B;

		// Token: 0x04004C1B RID: 19483
		public int dl;

		// Token: 0x04004C1C RID: 19484
		public bool prog;

		// Token: 0x04004C1D RID: 19485
		public int nl;

		// Token: 0x04004C1E RID: 19486
		public int ftpIdx;

		// Token: 0x04004C1F RID: 19487
		public int nTrunc;

		// Token: 0x04004C20 RID: 19488
		private string[] \u2593\u00B0\u009B\u00A3;

		// Token: 0x04004C21 RID: 19489
		public int[] tsLengths;
	}
}

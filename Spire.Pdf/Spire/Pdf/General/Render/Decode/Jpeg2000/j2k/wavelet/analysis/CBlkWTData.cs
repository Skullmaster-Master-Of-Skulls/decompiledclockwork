using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D09 RID: 3337
	public abstract class CBlkWTData
	{
		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x060064D6 RID: 25814
		public abstract int DataType { get; }

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x060064D7 RID: 25815
		// (set) Token: 0x060064D8 RID: 25816
		public abstract object Data { get; set; }

		// Token: 0x060064D9 RID: 25817 RVA: 0x00505B90 File Offset: 0x00504B90
		public override string ToString()
		{
			int num = 9;
			string text;
			for (;;)
			{
				int num2;
				int dataType;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A6:
					text = PdfNamedAction.b("풆\ue188\ue48aﾌﮎ", num);
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					text = "";
					dataType = this.DataType;
					if (true)
					{
					}
					num2 = 6;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00C0;
					case 1:
						goto IL_0105;
					case 2:
						goto IL_00CD;
					case 3:
						num2 = 2;
						continue;
					case 4:
						goto IL_00A4;
					case 5:
						goto IL_00E9;
					case 6:
						switch (dataType)
						{
						case 0:
							text = PdfNamedAction.b("튆\ue788\uf88a\ue48c\ue88eﾐ\uf692\uf194랖\udb98\ue29a\ue99c爵", num);
							num2 = 1;
							continue;
						case 1:
							goto IL_00A6;
						case 2:
							goto IL_0107;
						case 3:
							text = PdfNamedAction.b("캆\ue788ﾊ\ue88c\ue88e\uf490\ue192", num);
							num2 = 4;
							continue;
						case 4:
							text = PdfNamedAction.b("솆\ue588\ue48a\uec8cﮎ", num);
							num2 = 5;
							continue;
						default:
							num2 = 3;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_00A4:
			IL_00C0:
			IL_00CD:
			IL_00E9:
			IL_0105:
			IL_0107:
			return string.Concat(new object[]
			{
				PdfNamedAction.b("\uf286\ue588\uf38a낌", num),
				this.ulx,
				PdfNamedAction.b("ꮆꦈﺊ\ue18c\uf68e겐", num),
				this.uly,
				PdfNamedAction.b("ꮆꦈ\ue28a\ue98c\uf78e겐뮒", num),
				this.m,
				PdfNamedAction.b("ꮆ", num),
				this.n,
				PdfNamedAction.b("꺆ꖈꮊ戴늎", num),
				this.w,
				PdfNamedAction.b("ꮆꦈ\ue38a낌", num),
				this.h,
				PdfNamedAction.b("ꮆꦈ\ue48a\ueb8c\ue98e겐", num),
				this.offset,
				PdfNamedAction.b("ꮆꦈ\uf88a\uee8c\uee8eﾐ\ue492ꢔ", num),
				this.scanw,
				PdfNamedAction.b("ꮆꦈﲊ\ue08cﲎ\uf490삒\uf694\uf696\uf598\uf29a\uf39c\uf89e鲠", num),
				this.wmseScaling,
				PdfNamedAction.b("ꮆꦈ\ue88a\ue28c\ue18e\ue790\uf692\ue794\ue396\udf98漢ﺜ\ueb9e캠톢颤", num),
				this.convertFactor,
				PdfNamedAction.b("ꮆꦈ\uf88a歷\uea8e\ue190삒ﲔ\ued96ﲘꚚ", num),
				this.stepSize,
				PdfNamedAction.b("ꮆꦈﾊ\uf48cﾎ\uf490꺒", num),
				text,
				PdfNamedAction.b("ꮆꦈ\ue68a\uec8c\ue88e\uf390朗\ue194\ue496꒘", num),
				this.magbits,
				PdfNamedAction.b("ꮆꦈ\ue58a\udf8c삎\ud890\uf092杖\uf296ﾘﶚꂜ", num),
				this.nROIcoeff,
				PdfNamedAction.b("ꮆꦈ\ue58a\udf8c삎\ud890\uf192\ue594ꪖ", num),
				this.nROIbp
			});
		}

		// Token: 0x04004B32 RID: 19250
		public int ulx;

		// Token: 0x04004B33 RID: 19251
		public int uly;

		// Token: 0x04004B34 RID: 19252
		public int n;

		// Token: 0x04004B35 RID: 19253
		private string[] \u25D8\u0085\u009A\u00A2;

		// Token: 0x04004B36 RID: 19254
		private int \u2460\u0093\u0081\u0097;

		// Token: 0x04004B37 RID: 19255
		public int m;

		// Token: 0x04004B38 RID: 19256
		public SubbandAn sb;

		// Token: 0x04004B39 RID: 19257
		public int w;

		// Token: 0x04004B3A RID: 19258
		private bool[] \u25D9\u0094\u007F\u008B;

		// Token: 0x04004B3B RID: 19259
		public int h;

		// Token: 0x04004B3C RID: 19260
		public int offset;

		// Token: 0x04004B3D RID: 19261
		public int scanw;

		// Token: 0x04004B3E RID: 19262
		public int magbits;

		// Token: 0x04004B3F RID: 19263
		private bool \u2460\u0084\u00A6\u0086;

		// Token: 0x04004B40 RID: 19264
		public float wmseScaling = 1f;

		// Token: 0x04004B41 RID: 19265
		public double convertFactor = 1.0;

		// Token: 0x04004B42 RID: 19266
		public double stepSize = 1.0;

		// Token: 0x04004B43 RID: 19267
		private long[] \u2593\u00AF\u0090\u00A6;

		// Token: 0x04004B44 RID: 19268
		public int nROIcoeff;

		// Token: 0x04004B45 RID: 19269
		public int nROIbp;
	}
}

using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.input;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi.encoder
{
	// Token: 0x02000195 RID: 405
	public class ROI
	{
		// Token: 0x06000B76 RID: 2934 RVA: 0x000C2C30 File Offset: 0x000C1C30
		public ROI(int comp, ImgReaderPGM maskPGM)
		{
			this.arbShape = true;
			this.rect = false;
			this.comp = comp;
			this.maskPGM = maskPGM;
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x000C2C60 File Offset: 0x000C1C60
		public ROI(int comp, int ulx, int uly, int w, int h)
		{
			this.arbShape = false;
			this.comp = comp;
			this.ulx = ulx;
			this.uly = uly;
			this.w = w;
			this.h = h;
			this.rect = true;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x000C2CA8 File Offset: 0x000C1CA8
		public ROI(int comp, int x, int y, int rad)
		{
			this.arbShape = false;
			this.comp = comp;
			this.x = x;
			this.y = y;
			this.r = rad;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x000C2CE0 File Offset: 0x000C1CE0
		public override string ToString()
		{
			int num = 8;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.rect)
					{
						num2 = 3;
						continue;
					}
					goto IL_0157;
				case 2:
					goto IL_0060;
				case 3:
					goto IL_0138;
				}
				if (this.arbShape)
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
						num2 = 2;
						continue;
					}
				}
				num2 = 0;
			}
			IL_0060:
			return PdfNamedAction.b("풅잇쎉겋轢憐\ue691ﲓ뚕聯\ue899ﺛ\uf79d풟킡얣풥톧誩\udfab욭톯슱톳骵颷\ueab9\ufbbb\uf3bd\ue0bf꓁귃\uaac5귇\uf7c9\ueccb", num) + this.maskPGM;
			IL_0138:
			return string.Concat(new object[]
			{
				PdfNamedAction.b("풅\ued87\ue989\uf88b\uef8dﺏ\uf591\ue193歹聯\ue899벛첝\uef9f\ueba1袣蚥쮧얩솫\udead趯", num),
				this.comp,
				PdfNamedAction.b("ꚅﶇ\ue689\uf48b뎍", num),
				this.ulx,
				PdfNamedAction.b("ꚅﶇ\ue689\uf58b뎍", num),
				this.uly,
				PdfNamedAction.b("ꚅﾇ랉", num),
				this.w,
				PdfNamedAction.b("ꚅ\ue087랉", num),
				this.h
			});
			IL_0157:
			return string.Concat(new object[]
			{
				PdfNamedAction.b("얅\ue187\uf889\uef8bﮍﲏ\uf391\ue693뚕쪗햙햛늝肟芡잣즥얧\udaa9醫", num),
				this.comp,
				PdfNamedAction.b("ꚅ\uf087랉", num),
				this.x,
				PdfNamedAction.b("ꚅ\uf187랉", num),
				this.y,
				PdfNamedAction.b("ꚅ慎\ueb89\ue88b\ue78d\ue58f\ue191ꦓ", num),
				this.r
			});
		}

		// Token: 0x04000BC0 RID: 3008
		public ImgReaderPGM maskPGM;

		// Token: 0x04000BC1 RID: 3009
		public bool arbShape;

		// Token: 0x04000BC2 RID: 3010
		public bool rect;

		// Token: 0x04000BC3 RID: 3011
		public int comp;

		// Token: 0x04000BC4 RID: 3012
		public int ulx;

		// Token: 0x04000BC5 RID: 3013
		private bool[] \u2593ª\u0096\u00A2;

		// Token: 0x04000BC6 RID: 3014
		public int uly;

		// Token: 0x04000BC7 RID: 3015
		public int w;

		// Token: 0x04000BC8 RID: 3016
		public int h;

		// Token: 0x04000BC9 RID: 3017
		private float[] \u25D9\u0097\u0092\u00AF;

		// Token: 0x04000BCA RID: 3018
		public int x;

		// Token: 0x04000BCB RID: 3019
		public int y;

		// Token: 0x04000BCC RID: 3020
		private byte \u2593\u0080\u0098\u0080;

		// Token: 0x04000BCD RID: 3021
		private int \u2609\u0099\u00B0\u0084;

		// Token: 0x04000BCE RID: 3022
		private bool \u2609\u009C\u008D\u00A9;

		// Token: 0x04000BCF RID: 3023
		public int r;
	}
}

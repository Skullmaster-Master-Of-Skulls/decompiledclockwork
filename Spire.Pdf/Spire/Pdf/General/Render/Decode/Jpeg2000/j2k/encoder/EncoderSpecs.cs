using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.forwcomptransf;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder
{
	// Token: 0x02000CEC RID: 3308
	public class EncoderSpecs
	{
		// Token: 0x06006462 RID: 25698 RVA: 0x004FE3D8 File Offset: 0x004FD3D8
		public EncoderSpecs(int nt, int nc, BlkImgDataSrc imgsrc, ParameterList pl)
		{
			int num = 2;
			base..ctor();
			this.nTiles = nt;
			this.nComp = nc;
			this.rois = new MaxShiftSpec(nt, nc, 2);
			pl.checkList('Q', ParameterList.toNameArray(Quantizer.ParameterInfo));
			this.qts = new QuantTypeSpec(nt, nc, 2, pl);
			this.qsss = new QuantStepSizeSpec(nt, nc, 2, pl);
			this.gbs = new GuardBitsSpec(nt, nc, 2, pl);
			this.wfs = new AnWTFilterSpec(nt, nc, 2, this.qts, pl);
			this.dls = new IntegerSpec(nt, nc, 2, pl, PdfNamedAction.b("흿\uee81\ue183\uf085", num));
			this.cts = new ForwCompTransfSpec(nt, nc, 1, this.wfs, pl);
			string[] array = new string[]
			{
				PdfNamedAction.b("\uee7f\ue781\ue583\uf485힇\ue589ﲋ揄", num),
				PdfNamedAction.b("\uec7f\ue381ﺃﾅ힇\ued89\ue38b\ue18d\uf48f", num),
				PdfNamedAction.b("\uec7f\ue381ﺃﾅ", num)
			};
			this.lcs = new StringSpec(nt, nc, 2, PdfNamedAction.b("썿\uee81\ue183\ue885힇\ue989\ued8b\ue28d\uf38f", num), array, pl);
			string[] array2 = new string[]
			{
				PdfNamedAction.b("\uee7f\ue781\ue583\uf485힇\ue589ﲋ揄", num),
				PdfNamedAction.b("\ue57f\ue381\uf783ﾅ", num),
				PdfNamedAction.b("\uf07f\uf081\ue183\ue285\ue187\ue989\uf88b", num),
				PdfNamedAction.b("\ue67f\uf781\ue883\uea85", num)
			};
			this.tts = new StringSpec(nt, nc, 2, PdfNamedAction.b("썿\uf681\ue183\uf485\ue587행\uf88b\uf78d\ue08f\uf791", num), array2, pl);
			string[] array3 = new string[]
			{
				PdfNamedAction.b("\uef7f\uec81", num),
				PdfNamedAction.b("\uef7f\ue481\ue283", num)
			};
			this.sss = new StringSpec(nt, nc, 2, PdfNamedAction.b("썿\uf181\ue183\ue185힇黎\uf58b\ue38d\uf28f\ufd91\uf893", num), array3, pl);
			this.css = new StringSpec(nt, nc, 2, PdfNamedAction.b("썿\ue181\ue583\uf385ﮇ\ueb89\ue08b", num), array3, pl);
			this.rts = new StringSpec(nt, nc, 2, PdfNamedAction.b("썿\uf681\ue183\uf485\ue587\ue389\ue28b\uef8d\ue48f\uf791", num), array3, pl);
			this.mqrs = new StringSpec(nt, nc, 2, PdfNamedAction.b("썿\uf081\ue183\uf585\ued87ﺉ솋\udf8d", num), array3, pl);
			this.bms = new StringSpec(nt, nc, 2, PdfNamedAction.b("썿\ue081ﶃ\uf685\ue987黎ﾋ", num), array3, pl);
			this.cblks = new CBlkSizeSpec(nt, nc, 2, pl);
			this.pss = new PrecinctSizeSpec(nt, nc, 2, imgsrc, this.dls, pl);
			this.sops = new StringSpec(nt, nc, 1, PdfNamedAction.b("큿\uf181\ueb83\uf685", num), array3, pl);
			this.ephs = new StringSpec(nt, nc, 1, PdfNamedAction.b("큿\ue781\uf483\uee85", num), array3, pl);
		}

		// Token: 0x04004A8D RID: 19085
		public MaxShiftSpec rois;

		// Token: 0x04004A8E RID: 19086
		public QuantTypeSpec qts;

		// Token: 0x04004A8F RID: 19087
		public QuantStepSizeSpec qsss;

		// Token: 0x04004A90 RID: 19088
		public GuardBitsSpec gbs;

		// Token: 0x04004A91 RID: 19089
		public AnWTFilterSpec wfs;

		// Token: 0x04004A92 RID: 19090
		private int[] \u2609\u00A0\u0094\u0097;

		// Token: 0x04004A93 RID: 19091
		public CompTransfSpec cts;

		// Token: 0x04004A94 RID: 19092
		public IntegerSpec dls;

		// Token: 0x04004A95 RID: 19093
		public StringSpec lcs;

		// Token: 0x04004A96 RID: 19094
		private bool[] \u2460\u00A2\u008E\u0097;

		// Token: 0x04004A97 RID: 19095
		public StringSpec tts;

		// Token: 0x04004A98 RID: 19096
		private byte[] \u2460\u0099\u00A1\u00A4;

		// Token: 0x04004A99 RID: 19097
		public StringSpec sss;

		// Token: 0x04004A9A RID: 19098
		public StringSpec css;

		// Token: 0x04004A9B RID: 19099
		public StringSpec rts;

		// Token: 0x04004A9C RID: 19100
		public StringSpec mqrs;

		// Token: 0x04004A9D RID: 19101
		private int[] \u25D9\u0081\u008D\u008D;

		// Token: 0x04004A9E RID: 19102
		public StringSpec bms;

		// Token: 0x04004A9F RID: 19103
		public PrecinctSizeSpec pss;

		// Token: 0x04004AA0 RID: 19104
		public StringSpec sops;

		// Token: 0x04004AA1 RID: 19105
		public StringSpec ephs;

		// Token: 0x04004AA2 RID: 19106
		public CBlkSizeSpec cblks;

		// Token: 0x04004AA3 RID: 19107
		public ProgressionSpec pocs;

		// Token: 0x04004AA4 RID: 19108
		public int nTiles;

		// Token: 0x04004AA5 RID: 19109
		private bool \u2593\u00A3\u009F\u008D;

		// Token: 0x04004AA6 RID: 19110
		public int nComp;
	}
}

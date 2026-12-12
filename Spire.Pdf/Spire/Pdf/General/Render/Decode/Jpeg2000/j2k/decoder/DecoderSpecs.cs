using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder
{
	// Token: 0x02000E1F RID: 3615
	public class DecoderSpecs : ICloneable
	{
		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06006B74 RID: 27508 RVA: 0x0056FBB4 File Offset: 0x0056EBB4
		public virtual DecoderSpecs Copy
		{
			get
			{
				int num = 19;
				DecoderSpecs decoderSpecs;
				try
				{
					decoderSpecs = (DecoderSpecs)this.Clone();
					goto IL_006B;
				}
				catch (Exception)
				{
					throw new ApplicationException(PdfNamedAction.b("튐\uf292ﮔ練\uf698\uef9a붜ﲞ춠첢쮤슦覨\udfaa얬쪮醰\uf7b2킴풶횸\udfba\ud8bc춾鋀돂ꃄ꓆뫈\uebca\ua4ccꇎꋐ\ua7d2듔맖뫘뻚", num));
				}
				IL_002C:
				goto IL_0040;
				IL_002E:
				int num2;
				switch (num2)
				{
				case 0:
					break;
				case 1:
					if (this.rois != null)
					{
						goto IL_0128;
					}
					break;
				case 2:
					goto IL_002C;
				default:
					IL_0040:
					if (true)
					{
					}
					decoderSpecs.rois = (MaxShiftSpec)this.rois.Copy;
					num2 = 0;
					goto IL_002E;
				}
				return decoderSpecs;
				IL_006B:
				decoderSpecs.qts = (QuantTypeSpec)this.qts.Copy;
				decoderSpecs.qsss = (QuantStepSizeSpec)this.qsss.Copy;
				decoderSpecs.gbs = (GuardBitsSpec)this.gbs.Copy;
				decoderSpecs.wfs = (SynWTFilterSpec)this.wfs.Copy;
				decoderSpecs.dls = (IntegerSpec)this.dls.Copy;
				decoderSpecs.cts = (CompTransfSpec)this.cts.Copy;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0128:
					num2 = 2;
					goto IL_002E;
				default:
					if (false)
					{
					}
					num2 = 1;
					goto IL_002E;
				}
			}
		}

		// Token: 0x06006B75 RID: 27509 RVA: 0x0056FD0C File Offset: 0x0056ED0C
		public DecoderSpecs(int nt, int nc)
		{
			this.qts = new QuantTypeSpec(nt, nc, 2);
			this.qsss = new QuantStepSizeSpec(nt, nc, 2);
			this.gbs = new GuardBitsSpec(nt, nc, 2);
			this.wfs = new SynWTFilterSpec(nt, nc, 2);
			this.dls = new IntegerSpec(nt, nc, 2);
			this.cts = new CompTransfSpec(nt, nc, 2);
			this.ecopts = new ModuleSpec(nt, nc, 2);
			this.ers = new ModuleSpec(nt, nc, 2);
			this.cblks = new CBlkSizeSpec(nt, nc, 2);
			this.pss = new PrecinctSizeSpec(nt, nc, 2, this.dls);
			this.nls = new IntegerSpec(nt, nc, 1);
			this.pos = new IntegerSpec(nt, nc, 1);
			this.pcs = new ModuleSpec(nt, nc, 1);
			this.sops = new ModuleSpec(nt, nc, 1);
			this.ephs = new ModuleSpec(nt, nc, 1);
			this.pphs = new ModuleSpec(nt, nc, 1);
			this.iccs = new ModuleSpec(nt, nc, 1);
			this.pphs.setDefault(false);
		}

		// Token: 0x06006B76 RID: 27510 RVA: 0x0056FE24 File Offset: 0x0056EE24
		public virtual object Clone()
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
			return null;
		}

		// Token: 0x04005566 RID: 21862
		public ModuleSpec iccs;

		// Token: 0x04005567 RID: 21863
		public MaxShiftSpec rois;

		// Token: 0x04005568 RID: 21864
		public QuantTypeSpec qts;

		// Token: 0x04005569 RID: 21865
		public QuantStepSizeSpec qsss;

		// Token: 0x0400556A RID: 21866
		public GuardBitsSpec gbs;

		// Token: 0x0400556B RID: 21867
		public SynWTFilterSpec wfs;

		// Token: 0x0400556C RID: 21868
		public IntegerSpec dls;

		// Token: 0x0400556D RID: 21869
		public IntegerSpec nls;

		// Token: 0x0400556E RID: 21870
		public IntegerSpec pos;

		// Token: 0x0400556F RID: 21871
		private string[] \u25D9\u00AB\u009C\u0093;

		// Token: 0x04005570 RID: 21872
		public ModuleSpec ecopts;

		// Token: 0x04005571 RID: 21873
		public CompTransfSpec cts;

		// Token: 0x04005572 RID: 21874
		private byte[] \u2593\u0095\u009C\u0085;

		// Token: 0x04005573 RID: 21875
		public ModuleSpec pcs;

		// Token: 0x04005574 RID: 21876
		public ModuleSpec ers;

		// Token: 0x04005575 RID: 21877
		public PrecinctSizeSpec pss;

		// Token: 0x04005576 RID: 21878
		public ModuleSpec sops;

		// Token: 0x04005577 RID: 21879
		public ModuleSpec ephs;

		// Token: 0x04005578 RID: 21880
		public CBlkSizeSpec cblks;

		// Token: 0x04005579 RID: 21881
		private bool[] \u25D9\u0091\u0094\u008D;

		// Token: 0x0400557A RID: 21882
		public ModuleSpec pphs;
	}
}

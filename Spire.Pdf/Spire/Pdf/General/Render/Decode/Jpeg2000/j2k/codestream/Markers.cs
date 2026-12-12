using System;
using System.Runtime.InteropServices;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream
{
	// Token: 0x02000ECF RID: 3791
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Markers
	{
		// Token: 0x04005C90 RID: 23696
		public const short SOC = -177;

		// Token: 0x04005C91 RID: 23697
		private int[] \u25D8\u0087\u0084\u008C;

		// Token: 0x04005C92 RID: 23698
		private string[] \u25D9\u0092\u008F\u008B;

		// Token: 0x04005C93 RID: 23699
		public const short SOT = -112;

		// Token: 0x04005C94 RID: 23700
		public const short SOD = -109;

		// Token: 0x04005C95 RID: 23701
		public const short EOC = -39;

		// Token: 0x04005C96 RID: 23702
		public const short SIZ = -175;

		// Token: 0x04005C97 RID: 23703
		public const int RSIZ_BASELINE = 0;

		// Token: 0x04005C98 RID: 23704
		private bool \u2460\u0083ª\u0086;

		// Token: 0x04005C99 RID: 23705
		public const int RSIZ_ER_FLAG = 1;

		// Token: 0x04005C9A RID: 23706
		public const int RSIZ_ROI = 2;

		// Token: 0x04005C9B RID: 23707
		public const int SSIZ_DEPTH_BITS = 7;

		// Token: 0x04005C9C RID: 23708
		public const int MAX_COMP_BITDEPTH = 38;

		// Token: 0x04005C9D RID: 23709
		public const short COD = -174;

		// Token: 0x04005C9E RID: 23710
		public const short COC = -173;

		// Token: 0x04005C9F RID: 23711
		public const int SCOX_PRECINCT_PARTITION = 1;

		// Token: 0x04005CA0 RID: 23712
		public const int SCOX_USE_SOP = 2;

		// Token: 0x04005CA1 RID: 23713
		public const int SCOX_USE_EPH = 4;

		// Token: 0x04005CA2 RID: 23714
		public const int SCOX_HOR_CB_PART = 8;

		// Token: 0x04005CA3 RID: 23715
		public const int SCOX_VER_CB_PART = 16;

		// Token: 0x04005CA4 RID: 23716
		public const int PRECINCT_PARTITION_DEF_SIZE = 65535;

		// Token: 0x04005CA5 RID: 23717
		public const short RGN = -162;

		// Token: 0x04005CA6 RID: 23718
		public const int SRGN_IMPLICIT = 0;

		// Token: 0x04005CA7 RID: 23719
		public const short QCD = -164;

		// Token: 0x04005CA8 RID: 23720
		public const short QCC = -163;

		// Token: 0x04005CA9 RID: 23721
		public const int SQCX_GB_SHIFT = 5;

		// Token: 0x04005CAA RID: 23722
		public const int SQCX_GB_MSK = 7;

		// Token: 0x04005CAB RID: 23723
		public const int SQCX_NO_QUANTIZATION = 0;

		// Token: 0x04005CAC RID: 23724
		public const int SQCX_SCALAR_DERIVED = 1;

		// Token: 0x04005CAD RID: 23725
		public const int SQCX_SCALAR_EXPOUNDED = 2;

		// Token: 0x04005CAE RID: 23726
		public const int SQCX_EXP_SHIFT = 3;

		// Token: 0x04005CAF RID: 23727
		public const int SQCX_EXP_MASK = 31;

		// Token: 0x04005CB0 RID: 23728
		public const int ERS_SOP = 1;

		// Token: 0x04005CB1 RID: 23729
		public const int ERS_SEG_SYMBOLS = 2;

		// Token: 0x04005CB2 RID: 23730
		public const short POC = -161;

		// Token: 0x04005CB3 RID: 23731
		public const short TLM = -171;

		// Token: 0x04005CB4 RID: 23732
		public const short PLM = -169;

		// Token: 0x04005CB5 RID: 23733
		public const short PLT = -168;

		// Token: 0x04005CB6 RID: 23734
		public const short PPM = -160;

		// Token: 0x04005CB7 RID: 23735
		public const short PPT = -159;

		// Token: 0x04005CB8 RID: 23736
		public const int MAX_LPPT = 65535;

		// Token: 0x04005CB9 RID: 23737
		public const int MAX_LPPM = 65535;

		// Token: 0x04005CBA RID: 23738
		public const short SOP = -111;

		// Token: 0x04005CBB RID: 23739
		public const short SOP_LENGTH = 6;

		// Token: 0x04005CBC RID: 23740
		public const short EPH = -110;

		// Token: 0x04005CBD RID: 23741
		public const short EPH_LENGTH = 2;

		// Token: 0x04005CBE RID: 23742
		public const short CRG = -157;

		// Token: 0x04005CBF RID: 23743
		public const short COM = -156;

		// Token: 0x04005CC0 RID: 23744
		public const short RCOM_GEN_USE = 1;
	}
}

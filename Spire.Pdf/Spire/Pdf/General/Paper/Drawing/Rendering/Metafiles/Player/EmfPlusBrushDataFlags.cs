using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DBE RID: 3518
	internal enum EmfPlusBrushDataFlags
	{
		// Token: 0x04005228 RID: 21032
		BrushDataPath = 1,
		// Token: 0x04005229 RID: 21033
		BrushDataTransform,
		// Token: 0x0400522A RID: 21034
		BrushDataPresetColors = 4,
		// Token: 0x0400522B RID: 21035
		BrushDataBlendFactorsH = 8,
		// Token: 0x0400522C RID: 21036
		BrushDataBlendFactorsV = 16,
		// Token: 0x0400522D RID: 21037
		BrushDataFocusScales = 64,
		// Token: 0x0400522E RID: 21038
		BrushDataIsGammaCorrected = 128,
		// Token: 0x0400522F RID: 21039
		BrushDataDoNotTransform = 256
	}
}

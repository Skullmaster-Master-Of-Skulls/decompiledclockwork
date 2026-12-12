using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DB2 RID: 3506
	internal enum GdiEscape
	{
		// Token: 0x040051A6 RID: 20902
		NewFrame = 1,
		// Token: 0x040051A7 RID: 20903
		AbortDoc,
		// Token: 0x040051A8 RID: 20904
		NextBand,
		// Token: 0x040051A9 RID: 20905
		SetColorTable,
		// Token: 0x040051AA RID: 20906
		GerColorTable,
		// Token: 0x040051AB RID: 20907
		Flushout,
		// Token: 0x040051AC RID: 20908
		DraftMode,
		// Token: 0x040051AD RID: 20909
		QueryEscSupport,
		// Token: 0x040051AE RID: 20910
		SetAbortProc,
		// Token: 0x040051AF RID: 20911
		StartDoc,
		// Token: 0x040051B0 RID: 20912
		EndDoc,
		// Token: 0x040051B1 RID: 20913
		GetPhysPageSize,
		// Token: 0x040051B2 RID: 20914
		GetPrintIngOffset,
		// Token: 0x040051B3 RID: 20915
		GetScalingFactor,
		// Token: 0x040051B4 RID: 20916
		MetaEscapeEnhancedMetafile,
		// Token: 0x040051B5 RID: 20917
		SetPenWidth,
		// Token: 0x040051B6 RID: 20918
		SetCopyCount,
		// Token: 0x040051B7 RID: 20919
		SetPaperSource,
		// Token: 0x040051B8 RID: 20920
		Passthrough,
		// Token: 0x040051B9 RID: 20921
		GetTechnology,
		// Token: 0x040051BA RID: 20922
		SetLineCap,
		// Token: 0x040051BB RID: 20923
		SetLineJoin,
		// Token: 0x040051BC RID: 20924
		SetMiterLimit,
		// Token: 0x040051BD RID: 20925
		BandInfo,
		// Token: 0x040051BE RID: 20926
		DrawPatternRect,
		// Token: 0x040051BF RID: 20927
		GetVectorPenSize,
		// Token: 0x040051C0 RID: 20928
		GetVectorBrushSize,
		// Token: 0x040051C1 RID: 20929
		EnableDuplex,
		// Token: 0x040051C2 RID: 20930
		GetSetPaperBins,
		// Token: 0x040051C3 RID: 20931
		GetSetPrintOrient,
		// Token: 0x040051C4 RID: 20932
		EnumPaperBins,
		// Token: 0x040051C5 RID: 20933
		SetDibScaling,
		// Token: 0x040051C6 RID: 20934
		EpsPrinting,
		// Token: 0x040051C7 RID: 20935
		EnumPaperMetrics,
		// Token: 0x040051C8 RID: 20936
		GetSetPaperMetrics,
		// Token: 0x040051C9 RID: 20937
		PostscriptData = 37,
		// Token: 0x040051CA RID: 20938
		PostscriptIgnore,
		// Token: 0x040051CB RID: 20939
		GetDeviceUnits = 42,
		// Token: 0x040051CC RID: 20940
		GetExtendedTextMetrics = 256,
		// Token: 0x040051CD RID: 20941
		GetPairKernTable = 258,
		// Token: 0x040051CE RID: 20942
		ExtTextOout = 512,
		// Token: 0x040051CF RID: 20943
		GetFaceName,
		// Token: 0x040051D0 RID: 20944
		DownloadFace,
		// Token: 0x040051D1 RID: 20945
		MetafileDriver = 2049,
		// Token: 0x040051D2 RID: 20946
		QueryDibSupport = 3073,
		// Token: 0x040051D3 RID: 20947
		BeginPath = 4096,
		// Token: 0x040051D4 RID: 20948
		ClipToPath,
		// Token: 0x040051D5 RID: 20949
		EndPath,
		// Token: 0x040051D6 RID: 20950
		OpenChannel = 4110,
		// Token: 0x040051D7 RID: 20951
		DownloadHeader,
		// Token: 0x040051D8 RID: 20952
		CloseChannel,
		// Token: 0x040051D9 RID: 20953
		PostscriptPassthrough = 4115,
		// Token: 0x040051DA RID: 20954
		EncapsulatedPostscript,
		// Token: 0x040051DB RID: 20955
		PostscriptIdentify,
		// Token: 0x040051DC RID: 20956
		PostscriptInjection,
		// Token: 0x040051DD RID: 20957
		CheckJpegFormat,
		// Token: 0x040051DE RID: 20958
		CheckPngFormat,
		// Token: 0x040051DF RID: 20959
		GetPsFeatureSetting,
		// Token: 0x040051E0 RID: 20960
		MxdcEscape,
		// Token: 0x040051E1 RID: 20961
		SpclPassthrough2 = 4568
	}
}

using System;

namespace Spire.Pdf.General.Paper.Word.Doc.Structures
{
	// Token: 0x02000E5C RID: 3676
	internal enum SprmEnum
	{
		// Token: 0x040057BB RID: 22459
		sprmCFRMarkDel = 2048,
		// Token: 0x040057BC RID: 22460
		sprmCFRMarkIns,
		// Token: 0x040057BD RID: 22461
		sprmCFFldVanish,
		// Token: 0x040057BE RID: 22462
		sprmCPicLocation = 27139,
		// Token: 0x040057BF RID: 22463
		sprmCIbstRMark = 18436,
		// Token: 0x040057C0 RID: 22464
		sprmCDttmRMark = 26629,
		// Token: 0x040057C1 RID: 22465
		sprmCFData = 2054,
		// Token: 0x040057C2 RID: 22466
		sprmCIdslRMark = 18439,
		// Token: 0x040057C3 RID: 22467
		sprmCSymbol = 27145,
		// Token: 0x040057C4 RID: 22468
		sprmCFOle2 = 2058,
		// Token: 0x040057C5 RID: 22469
		sprmCHighlight = 10764,
		// Token: 0x040057C6 RID: 22470
		sprmCFWebHidden = 2065,
		// Token: 0x040057C7 RID: 22471
		sprmCRsidProp = 26645,
		// Token: 0x040057C8 RID: 22472
		sprmCRsidText,
		// Token: 0x040057C9 RID: 22473
		sprmCRsidRMDel,
		// Token: 0x040057CA RID: 22474
		sprmCFSpecVanish = 2072,
		// Token: 0x040057CB RID: 22475
		sprmCFMathPr = 51226,
		// Token: 0x040057CC RID: 22476
		sprmCIstd = 18992,
		// Token: 0x040057CD RID: 22477
		sprmCIstdPermute = 51761,
		// Token: 0x040057CE RID: 22478
		sprmCPlain = 10803,
		// Token: 0x040057CF RID: 22479
		sprmCKcd,
		// Token: 0x040057D0 RID: 22480
		sprmCFBold = 2101,
		// Token: 0x040057D1 RID: 22481
		sprmCFItalic,
		// Token: 0x040057D2 RID: 22482
		sprmCFStrike,
		// Token: 0x040057D3 RID: 22483
		sprmCFOutline,
		// Token: 0x040057D4 RID: 22484
		sprmCFShadow,
		// Token: 0x040057D5 RID: 22485
		sprmCFSmallCaps,
		// Token: 0x040057D6 RID: 22486
		sprmCFCaps,
		// Token: 0x040057D7 RID: 22487
		sprmCFVanish,
		// Token: 0x040057D8 RID: 22488
		sprmCKul = 10814,
		// Token: 0x040057D9 RID: 22489
		sprmCDxaSpace = 34880,
		// Token: 0x040057DA RID: 22490
		sprmCIco = 10818,
		// Token: 0x040057DB RID: 22491
		sprmCHps = 19011,
		// Token: 0x040057DC RID: 22492
		sprmCHpsPos = 18501,
		// Token: 0x040057DD RID: 22493
		sprmCMajority = 51783,
		// Token: 0x040057DE RID: 22494
		sprmCIss = 10824,
		// Token: 0x040057DF RID: 22495
		sprmCHpsKern = 18507,
		// Token: 0x040057E0 RID: 22496
		sprmCHresi = 18510,
		// Token: 0x040057E1 RID: 22497
		sprmCRgFtc0 = 19023,
		// Token: 0x040057E2 RID: 22498
		sprmCRgFtc1,
		// Token: 0x040057E3 RID: 22499
		sprmCRgFtc2,
		// Token: 0x040057E4 RID: 22500
		sprmCCharScale = 18514,
		// Token: 0x040057E5 RID: 22501
		sprmCFDStrike = 10835,
		// Token: 0x040057E6 RID: 22502
		sprmCFImprint = 2132,
		// Token: 0x040057E7 RID: 22503
		sprmCFSpec,
		// Token: 0x040057E8 RID: 22504
		sprmCFObj,
		// Token: 0x040057E9 RID: 22505
		sprmCPropRMark90 = 51799,
		// Token: 0x040057EA RID: 22506
		sprmCFEmboss = 2136,
		// Token: 0x040057EB RID: 22507
		sprmCSfxText = 10329,
		// Token: 0x040057EC RID: 22508
		sprmCFBiDi = 2138,
		// Token: 0x040057ED RID: 22509
		sprmCFBoldBi = 2140,
		// Token: 0x040057EE RID: 22510
		sprmCFItalicBi,
		// Token: 0x040057EF RID: 22511
		sprmCFtcBi = 19038,
		// Token: 0x040057F0 RID: 22512
		sprmCLidBi = 18527,
		// Token: 0x040057F1 RID: 22513
		sprmCIcoBi = 19040,
		// Token: 0x040057F2 RID: 22514
		sprmCHpsBi,
		// Token: 0x040057F3 RID: 22515
		sprmCDispFldRMark = 51810,
		// Token: 0x040057F4 RID: 22516
		sprmCIbstRMarkDel = 18531,
		// Token: 0x040057F5 RID: 22517
		sprmCDttmRMarkDel = 26724,
		// Token: 0x040057F6 RID: 22518
		sprmCBrc80,
		// Token: 0x040057F7 RID: 22519
		sprmCShd80 = 18534,
		// Token: 0x040057F8 RID: 22520
		sprmCIdslRMarkDel,
		// Token: 0x040057F9 RID: 22521
		sprmCFUsePgsuSettings = 2152,
		// Token: 0x040057FA RID: 22522
		sprmCRgLid0_80 = 18541,
		// Token: 0x040057FB RID: 22523
		sprmCRgLid1_80,
		// Token: 0x040057FC RID: 22524
		sprmCIdctHint = 10351,
		// Token: 0x040057FD RID: 22525
		sprmCCv = 26736,
		// Token: 0x040057FE RID: 22526
		sprmCShd = 51825,
		// Token: 0x040057FF RID: 22527
		sprmCBrc,
		// Token: 0x04005800 RID: 22528
		sprmCRgLid0 = 18547,
		// Token: 0x04005801 RID: 22529
		sprmCRgLid1,
		// Token: 0x04005802 RID: 22530
		sprmCFNoProof = 2165,
		// Token: 0x04005803 RID: 22531
		sprmCFitText = 51830,
		// Token: 0x04005804 RID: 22532
		sprmCCvUl = 26743,
		// Token: 0x04005805 RID: 22533
		sprmCFELayout = 51832,
		// Token: 0x04005806 RID: 22534
		sprmCLbcCRJ = 10361,
		// Token: 0x04005807 RID: 22535
		sprmCFComplexScripts = 2178,
		// Token: 0x04005808 RID: 22536
		sprmCWall = 10883,
		// Token: 0x04005809 RID: 22537
		sprmCCnf = 51845,
		// Token: 0x0400580A RID: 22538
		sprmCNeedFontFixup = 10886,
		// Token: 0x0400580B RID: 22539
		sprmCPbiIBullet = 26759,
		// Token: 0x0400580C RID: 22540
		sprmCPbiGrf = 18568,
		// Token: 0x0400580D RID: 22541
		sprmCPropRMark = 51849,
		// Token: 0x0400580E RID: 22542
		sprmCFSdtVanish = 10896,
		// Token: 0x0400580F RID: 22543
		sprmCHsp = 27154,
		// Token: 0x04005810 RID: 22544
		sprmPIstd = 17920,
		// Token: 0x04005811 RID: 22545
		sprmPIstdPermute = 50689,
		// Token: 0x04005812 RID: 22546
		sprmPIncLvl = 9730,
		// Token: 0x04005813 RID: 22547
		sprmPJc80 = 9219,
		// Token: 0x04005814 RID: 22548
		sprmPFKeep = 9221,
		// Token: 0x04005815 RID: 22549
		sprmPFKeepFollow,
		// Token: 0x04005816 RID: 22550
		sprmPFPageBreakBefore,
		// Token: 0x04005817 RID: 22551
		sprmPIlvl = 9738,
		// Token: 0x04005818 RID: 22552
		sprmPIlfo = 17931,
		// Token: 0x04005819 RID: 22553
		sprmPFNoLineNumb = 9228,
		// Token: 0x0400581A RID: 22554
		sprmPChgTabsPapx = 50701,
		// Token: 0x0400581B RID: 22555
		sprmPDxaRight80 = 33806,
		// Token: 0x0400581C RID: 22556
		sprmPDxaLeft80,
		// Token: 0x0400581D RID: 22557
		sprmPNest80 = 17936,
		// Token: 0x0400581E RID: 22558
		sprmPDxaLeft180 = 33809,
		// Token: 0x0400581F RID: 22559
		sprmPDyaLine = 25618,
		// Token: 0x04005820 RID: 22560
		sprmPDyaBefore = 42003,
		// Token: 0x04005821 RID: 22561
		sprmPDyaAfter,
		// Token: 0x04005822 RID: 22562
		sprmPChgTabs = 50709,
		// Token: 0x04005823 RID: 22563
		sprmPFInTable = 9238,
		// Token: 0x04005824 RID: 22564
		sprmPFTtp,
		// Token: 0x04005825 RID: 22565
		sprmPDxaAbs = 33816,
		// Token: 0x04005826 RID: 22566
		sprmPDyaAbs,
		// Token: 0x04005827 RID: 22567
		sprmPDxaWidth,
		// Token: 0x04005828 RID: 22568
		sprmPPc = 9755,
		// Token: 0x04005829 RID: 22569
		sprmPWr = 9251,
		// Token: 0x0400582A RID: 22570
		sprmPBrcTop80 = 25636,
		// Token: 0x0400582B RID: 22571
		sprmPBrcLeft80,
		// Token: 0x0400582C RID: 22572
		sprmPBrcBottom80,
		// Token: 0x0400582D RID: 22573
		sprmPBrcRight80,
		// Token: 0x0400582E RID: 22574
		sprmPBrcBetween80,
		// Token: 0x0400582F RID: 22575
		sprmPBrcBar80 = 26153,
		// Token: 0x04005830 RID: 22576
		sprmPFNoAutoHyph = 9258,
		// Token: 0x04005831 RID: 22577
		sprmPWHeightAbs = 17451,
		// Token: 0x04005832 RID: 22578
		sprmPDcs,
		// Token: 0x04005833 RID: 22579
		sprmPShd80,
		// Token: 0x04005834 RID: 22580
		sprmPDyaFromText = 33838,
		// Token: 0x04005835 RID: 22581
		sprmPDxaFromText,
		// Token: 0x04005836 RID: 22582
		sprmPFLocked = 9264,
		// Token: 0x04005837 RID: 22583
		sprmPFWidowControl,
		// Token: 0x04005838 RID: 22584
		sprmPFKinsoku = 9267,
		// Token: 0x04005839 RID: 22585
		sprmPFWordWrap,
		// Token: 0x0400583A RID: 22586
		sprmPFOverflowPunct,
		// Token: 0x0400583B RID: 22587
		sprmPFTopLinePunct,
		// Token: 0x0400583C RID: 22588
		sprmPFAutoSpaceDE,
		// Token: 0x0400583D RID: 22589
		sprmPFAutoSpaceDN,
		// Token: 0x0400583E RID: 22590
		sprmPWAlignFont = 17465,
		// Token: 0x0400583F RID: 22591
		sprmPFrameTextFlow,
		// Token: 0x04005840 RID: 22592
		sprmPOutLvl = 9792,
		// Token: 0x04005841 RID: 22593
		sprmPFBiDi = 9281,
		// Token: 0x04005842 RID: 22594
		sprmPFNumRMIns = 9283,
		// Token: 0x04005843 RID: 22595
		sprmPNumRM = 50757,
		// Token: 0x04005844 RID: 22596
		sprmPHugePapx = 26182,
		// Token: 0x04005845 RID: 22597
		sprmPFUsePgsuSettings = 9287,
		// Token: 0x04005846 RID: 22598
		sprmPFAdjustRight,
		// Token: 0x04005847 RID: 22599
		sprmPItap = 26185,
		// Token: 0x04005848 RID: 22600
		sprmPDtap,
		// Token: 0x04005849 RID: 22601
		sprmPFInnerTableCell = 9291,
		// Token: 0x0400584A RID: 22602
		sprmPFInnerTtp,
		// Token: 0x0400584B RID: 22603
		sprmPShd = 50765,
		// Token: 0x0400584C RID: 22604
		sprmPBrcTop,
		// Token: 0x0400584D RID: 22605
		sprmPBrcLeft,
		// Token: 0x0400584E RID: 22606
		sprmPBrcBottom,
		// Token: 0x0400584F RID: 22607
		sprmPBrcRight,
		// Token: 0x04005850 RID: 22608
		sprmPBrcBetween,
		// Token: 0x04005851 RID: 22609
		sprmPBrcBar,
		// Token: 0x04005852 RID: 22610
		sprmPDxcRight = 17493,
		// Token: 0x04005853 RID: 22611
		sprmPDxcLeft,
		// Token: 0x04005854 RID: 22612
		sprmPDxcLeft1,
		// Token: 0x04005855 RID: 22613
		sprmPDylBefore,
		// Token: 0x04005856 RID: 22614
		sprmPDylAfter,
		// Token: 0x04005857 RID: 22615
		sprmPFOpenTch = 9306,
		// Token: 0x04005858 RID: 22616
		sprmPFDyaBeforeAuto,
		// Token: 0x04005859 RID: 22617
		sprmPFDyaAfterAuto,
		// Token: 0x0400585A RID: 22618
		sprmPDxaRight = 33885,
		// Token: 0x0400585B RID: 22619
		sprmPDxaLeft,
		// Token: 0x0400585C RID: 22620
		sprmPNest = 18015,
		// Token: 0x0400585D RID: 22621
		sprmPDxaLeft1 = 33888,
		// Token: 0x0400585E RID: 22622
		sprmPJc = 9313,
		// Token: 0x0400585F RID: 22623
		sprmPFNoAllowOverlap,
		// Token: 0x04005860 RID: 22624
		sprmPWall = 9828,
		// Token: 0x04005861 RID: 22625
		sprmPIpgp = 25701,
		// Token: 0x04005862 RID: 22626
		sprmPCnf = 50790,
		// Token: 0x04005863 RID: 22627
		sprmPRsid = 25703,
		// Token: 0x04005864 RID: 22628
		sprmPIstdListPermute = 50793,
		// Token: 0x04005865 RID: 22629
		sprmPTableProps = 25707,
		// Token: 0x04005866 RID: 22630
		sprmPTIstdInfo = 50796,
		// Token: 0x04005867 RID: 22631
		sprmPFContextualSpacing = 9325,
		// Token: 0x04005868 RID: 22632
		sprmPPropRMark = 50799,
		// Token: 0x04005869 RID: 22633
		sprmPFMirrorIndents = 9328,
		// Token: 0x0400586A RID: 22634
		sprmPTtwo,
		// Token: 0x0400586B RID: 22635
		sprmTJc90 = 21504,
		// Token: 0x0400586C RID: 22636
		sprmTDxaLeft = 38401,
		// Token: 0x0400586D RID: 22637
		sprmTDxaGapHalf,
		// Token: 0x0400586E RID: 22638
		sprmTFCantSplit90 = 13315,
		// Token: 0x0400586F RID: 22639
		sprmTTableHeader,
		// Token: 0x04005870 RID: 22640
		sprmTTableBorders80 = 54789,
		// Token: 0x04005871 RID: 22641
		sprmTDyaRowHeight = 37895,
		// Token: 0x04005872 RID: 22642
		sprmTDefTable = 54792,
		// Token: 0x04005873 RID: 22643
		sprmTDefTableShd80,
		// Token: 0x04005874 RID: 22644
		sprmTTlp = 29706,
		// Token: 0x04005875 RID: 22645
		sprmTFBiDi = 22027,
		// Token: 0x04005876 RID: 22646
		sprmTDefTableShd3rd = 54796,
		// Token: 0x04005877 RID: 22647
		sprmTPc = 13837,
		// Token: 0x04005878 RID: 22648
		sprmTDxaAbs = 37902,
		// Token: 0x04005879 RID: 22649
		sprmTDyaAbs,
		// Token: 0x0400587A RID: 22650
		sprmTDxaFromText,
		// Token: 0x0400587B RID: 22651
		sprmTDyaFromText,
		// Token: 0x0400587C RID: 22652
		sprmTDefTableShd = 54802,
		// Token: 0x0400587D RID: 22653
		sprmTTableBorders,
		// Token: 0x0400587E RID: 22654
		sprmTTableWidth = 62996,
		// Token: 0x0400587F RID: 22655
		sprmTFAutofit = 13845,
		// Token: 0x04005880 RID: 22656
		sprmTDefTableShd2nd = 54806,
		// Token: 0x04005881 RID: 22657
		sprmTWidthBefore = 62999,
		// Token: 0x04005882 RID: 22658
		sprmTWidthAfter,
		// Token: 0x04005883 RID: 22659
		sprmTFKeepFollow = 13849,
		// Token: 0x04005884 RID: 22660
		sprmTBrcTopCv = 54810,
		// Token: 0x04005885 RID: 22661
		sprmTBrcLeftCv,
		// Token: 0x04005886 RID: 22662
		sprmTBrcBottomCv,
		// Token: 0x04005887 RID: 22663
		sprmTBrcRightCv,
		// Token: 0x04005888 RID: 22664
		sprmTDxaFromTextRight = 37918,
		// Token: 0x04005889 RID: 22665
		sprmTDyaFromTextBottom,
		// Token: 0x0400588A RID: 22666
		sprmTSetBrc80 = 54816,
		// Token: 0x0400588B RID: 22667
		sprmTInsert = 30241,
		// Token: 0x0400588C RID: 22668
		sprmTDelete = 22050,
		// Token: 0x0400588D RID: 22669
		sprmTDxaCol = 30243,
		// Token: 0x0400588E RID: 22670
		sprmTMerge = 22052,
		// Token: 0x0400588F RID: 22671
		sprmTSplit,
		// Token: 0x04005890 RID: 22672
		sprmTTextFlow = 30249,
		// Token: 0x04005891 RID: 22673
		sprmTVertMerge = 54827,
		// Token: 0x04005892 RID: 22674
		sprmTVertAlign,
		// Token: 0x04005893 RID: 22675
		sprmTSetShd,
		// Token: 0x04005894 RID: 22676
		sprmTSetShdOdd,
		// Token: 0x04005895 RID: 22677
		sprmTSetBrc,
		// Token: 0x04005896 RID: 22678
		sprmTCellPadding = 54834,
		// Token: 0x04005897 RID: 22679
		sprmTCellSpacingDefault,
		// Token: 0x04005898 RID: 22680
		sprmTCellPaddingDefault,
		// Token: 0x04005899 RID: 22681
		sprmTCellWidth,
		// Token: 0x0400589A RID: 22682
		sprmTFitText = 63030,
		// Token: 0x0400589B RID: 22683
		sprmTFCellNoWrap = 54841,
		// Token: 0x0400589C RID: 22684
		sprmTIstd = 22074,
		// Token: 0x0400589D RID: 22685
		sprmTCellPaddingStyle = 54846,
		// Token: 0x0400589E RID: 22686
		sprmTCellFHideMark = 54850,
		// Token: 0x0400589F RID: 22687
		sprmTSetShdTable = 54880,
		// Token: 0x040058A0 RID: 22688
		sprmTWidthIndent = 63073,
		// Token: 0x040058A1 RID: 22689
		sprmTCellBrcType = 54882,
		// Token: 0x040058A2 RID: 22690
		sprmTFBiDi90 = 22116,
		// Token: 0x040058A3 RID: 22691
		sprmTFNoAllowOverlap = 13413,
		// Token: 0x040058A4 RID: 22692
		sprmTFCantSplit,
		// Token: 0x040058A5 RID: 22693
		sprmTPropRMark = 54887,
		// Token: 0x040058A6 RID: 22694
		sprmTWall = 13928,
		// Token: 0x040058A7 RID: 22695
		sprmTIpgp = 29801,
		// Token: 0x040058A8 RID: 22696
		sprmTCnf = 54890,
		// Token: 0x040058A9 RID: 22697
		sprmTDefTableShdRaw = 54896,
		// Token: 0x040058AA RID: 22698
		sprmTDefTableShdRaw2nd,
		// Token: 0x040058AB RID: 22699
		sprmTDefTableShdRaw3rd,
		// Token: 0x040058AC RID: 22700
		sprmTRsid = 29817,
		// Token: 0x040058AD RID: 22701
		sprmTCellVertAlignStyle = 13436,
		// Token: 0x040058AE RID: 22702
		sprmTCellNoWrapStyle,
		// Token: 0x040058AF RID: 22703
		sprmTCellBrcTopStyle = 54399,
		// Token: 0x040058B0 RID: 22704
		sprmTCellBrcBottomStyle = 54912,
		// Token: 0x040058B1 RID: 22705
		sprmTCellBrcLeftStyle,
		// Token: 0x040058B2 RID: 22706
		sprmTCellBrcRightStyle,
		// Token: 0x040058B3 RID: 22707
		sprmTCellBrcInsideHStyle,
		// Token: 0x040058B4 RID: 22708
		sprmTCellBrcInsideVStyle,
		// Token: 0x040058B5 RID: 22709
		sprmTCellBrcTL2BRStyle,
		// Token: 0x040058B6 RID: 22710
		sprmTCellBrcTR2BLStyle,
		// Token: 0x040058B7 RID: 22711
		sprmTCellShdStyle,
		// Token: 0x040058B8 RID: 22712
		sprmTCHorzBands = 13448,
		// Token: 0x040058B9 RID: 22713
		sprmTCVertBands,
		// Token: 0x040058BA RID: 22714
		sprmTJc = 21642,
		// Token: 0x040058BB RID: 22715
		sprmScnsPgn = 12288,
		// Token: 0x040058BC RID: 22716
		sprmSiHeadingPgn,
		// Token: 0x040058BD RID: 22717
		sprmSDxaColWidth = 61955,
		// Token: 0x040058BE RID: 22718
		sprmSDxaColSpacing,
		// Token: 0x040058BF RID: 22719
		sprmSFEvenlySpaced = 12293,
		// Token: 0x040058C0 RID: 22720
		sprmSFProtected,
		// Token: 0x040058C1 RID: 22721
		sprmSDmBinFirst = 20487,
		// Token: 0x040058C2 RID: 22722
		sprmSDmBinOther,
		// Token: 0x040058C3 RID: 22723
		sprmSBkc = 12297,
		// Token: 0x040058C4 RID: 22724
		sprmSFTitlePage,
		// Token: 0x040058C5 RID: 22725
		sprmSCcolumns = 20491,
		// Token: 0x040058C6 RID: 22726
		sprmSDxaColumns = 36876,
		// Token: 0x040058C7 RID: 22727
		sprmSNfcPgn = 12302,
		// Token: 0x040058C8 RID: 22728
		sprmSFPgnRestart = 12305,
		// Token: 0x040058C9 RID: 22729
		sprmSFEndnote,
		// Token: 0x040058CA RID: 22730
		sprmSLnc,
		// Token: 0x040058CB RID: 22731
		sprmSNLnnMod = 20501,
		// Token: 0x040058CC RID: 22732
		sprmSDxaLnn = 36886,
		// Token: 0x040058CD RID: 22733
		sprmSDyaHdrTop = 45079,
		// Token: 0x040058CE RID: 22734
		sprmSDyaHdrBottom,
		// Token: 0x040058CF RID: 22735
		sprmSLBetween = 12313,
		// Token: 0x040058D0 RID: 22736
		sprmSVjc,
		// Token: 0x040058D1 RID: 22737
		sprmSLnnMin = 20507,
		// Token: 0x040058D2 RID: 22738
		sprmSPgnStart97,
		// Token: 0x040058D3 RID: 22739
		sprmSBOrientation = 12317,
		// Token: 0x040058D4 RID: 22740
		sprmSXaPage = 45087,
		// Token: 0x040058D5 RID: 22741
		sprmSYaPage,
		// Token: 0x040058D6 RID: 22742
		sprmSDxaLeft,
		// Token: 0x040058D7 RID: 22743
		sprmSDxaRight,
		// Token: 0x040058D8 RID: 22744
		sprmSDyaTop = 36899,
		// Token: 0x040058D9 RID: 22745
		sprmSDyaBottom,
		// Token: 0x040058DA RID: 22746
		sprmSDzaGutter = 45093,
		// Token: 0x040058DB RID: 22747
		sprmSDmPaperReq = 20518,
		// Token: 0x040058DC RID: 22748
		sprmSFBiDi = 12840,
		// Token: 0x040058DD RID: 22749
		sprmSFRTLGutter = 12842,
		// Token: 0x040058DE RID: 22750
		sprmSBrcTop80 = 28715,
		// Token: 0x040058DF RID: 22751
		sprmSBrcLeft80,
		// Token: 0x040058E0 RID: 22752
		sprmSBrcBottom80,
		// Token: 0x040058E1 RID: 22753
		sprmSBrcRight80,
		// Token: 0x040058E2 RID: 22754
		sprmSPgbProp = 21039,
		// Token: 0x040058E3 RID: 22755
		sprmSDxtCharSpace = 28720,
		// Token: 0x040058E4 RID: 22756
		sprmSDyaLinePitch = 36913,
		// Token: 0x040058E5 RID: 22757
		sprmSClm = 20530,
		// Token: 0x040058E6 RID: 22758
		sprmSTextFlow,
		// Token: 0x040058E7 RID: 22759
		sprmSBrcTop = 53812,
		// Token: 0x040058E8 RID: 22760
		sprmSBrcLeft,
		// Token: 0x040058E9 RID: 22761
		sprmSBrcBottom,
		// Token: 0x040058EA RID: 22762
		sprmSBrcRight,
		// Token: 0x040058EB RID: 22763
		sprmSWall = 12857,
		// Token: 0x040058EC RID: 22764
		sprmSRsid = 28730,
		// Token: 0x040058ED RID: 22765
		sprmSFpc = 12347,
		// Token: 0x040058EE RID: 22766
		sprmSRncFtn,
		// Token: 0x040058EF RID: 22767
		sprmSRncEdn = 12350,
		// Token: 0x040058F0 RID: 22768
		sprmSNFtn = 20543,
		// Token: 0x040058F1 RID: 22769
		sprmSNfcFtnRef,
		// Token: 0x040058F2 RID: 22770
		sprmSNEdn,
		// Token: 0x040058F3 RID: 22771
		sprmSNfcEdnRef,
		// Token: 0x040058F4 RID: 22772
		sprmSPropRMark = 53827,
		// Token: 0x040058F5 RID: 22773
		sprmSPgnStart = 28740,
		// Token: 0x040058F6 RID: 22774
		sprmPicBrcTop80 = 27650,
		// Token: 0x040058F7 RID: 22775
		sprmPicBrcLeft80,
		// Token: 0x040058F8 RID: 22776
		sprmPicBrcBottom80,
		// Token: 0x040058F9 RID: 22777
		sprmPicBrcRight80,
		// Token: 0x040058FA RID: 22778
		sprmPicBrcTop = 52744,
		// Token: 0x040058FB RID: 22779
		sprmPicBrcLeft,
		// Token: 0x040058FC RID: 22780
		sprmPicBrcBottom,
		// Token: 0x040058FD RID: 22781
		sprmPicBrcRight
	}
}

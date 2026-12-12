using System;
using System.IO;

// Token: 0x0200064B RID: 1611
internal class spr\u1A67 : sprᲾ
{
	// Token: 0x06002E68 RID: 11880 RVA: 0x0024B0E0 File Offset: 0x0024A0E0
	public int ᜃ()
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
		return this.ᜀ;
	}

	// Token: 0x06002E69 RID: 11881 RVA: 0x0024B124 File Offset: 0x0024A124
	public void ᜀ(int A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06002E6A RID: 11882 RVA: 0x0024B168 File Offset: 0x0024A168
	public bool ᜄ()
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
		return this.ᜂ;
	}

	// Token: 0x06002E6B RID: 11883 RVA: 0x0024B1AC File Offset: 0x0024A1AC
	public void ᜁ(bool A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002E6C RID: 11884 RVA: 0x0024B1F0 File Offset: 0x0024A1F0
	public bool ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x06002E6D RID: 11885 RVA: 0x0024B234 File Offset: 0x0024A234
	public void ᜀ(bool A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06002E6E RID: 11886 RVA: 0x0024B278 File Offset: 0x0024A278
	public spr\u1A67.Properties ᜀ()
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
		return (spr\u1A67.Properties)(this.ᜃ() & 65535);
	}

	// Token: 0x06002E6F RID: 11887 RVA: 0x0024B2C0 File Offset: 0x0024A2C0
	public sprᲾ ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x06002E70 RID: 11888 RVA: 0x0024B304 File Offset: 0x0024A304
	public void ᜀ(sprᲾ A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002E71 RID: 11889 RVA: 0x0024B348 File Offset: 0x0024A348
	protected override void ᜀ(BinaryReader A_0)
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
		int num = sprῖ.ᜁ(A_0);
		this.ᜀ(num & 16383);
		this.ᜁ(((num >> 14) & 1) == 1);
		this.ᜀ(((num >> 15) & 1) == 1);
	}

	// Token: 0x06002E72 RID: 11890 RVA: 0x0024B3B8 File Offset: 0x0024A3B8
	protected override void ᜀ(BinaryWriter A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		int num = this.ᜃ() | (this.ᜄ() ? 16384 : 0) | (this.ᜂ() ? 32768 : 0);
		sprῖ.ᜀ(A_0, num);
	}

	// Token: 0x040024B7 RID: 9399
	private new int ᜀ;

	// Token: 0x040024B8 RID: 9400
	private sprᲾ ᜁ;

	// Token: 0x040024B9 RID: 9401
	private bool ᜂ;

	// Token: 0x040024BA RID: 9402
	private bool ᜃ;

	// Token: 0x0200064C RID: 1612
	internal enum Properties
	{
		// Token: 0x040024BC RID: 9404
		hspMaster = 769,
		// Token: 0x040024BD RID: 9405
		cxstyle = 771,
		// Token: 0x040024BE RID: 9406
		bWMode,
		// Token: 0x040024BF RID: 9407
		bWModePureBW,
		// Token: 0x040024C0 RID: 9408
		bWModeBW,
		// Token: 0x040024C1 RID: 9409
		idDiscussAnchor,
		// Token: 0x040024C2 RID: 9410
		dgmLayout = 777,
		// Token: 0x040024C3 RID: 9411
		dgmNodeKind,
		// Token: 0x040024C4 RID: 9412
		dgmLayoutMRU,
		// Token: 0x040024C5 RID: 9413
		equationXML,
		// Token: 0x040024C6 RID: 9414
		ShapeBoolProps = 831,
		// Token: 0x040024C7 RID: 9415
		unused832,
		// Token: 0x040024C8 RID: 9416
		dxyCalloutGap,
		// Token: 0x040024C9 RID: 9417
		spcoa,
		// Token: 0x040024CA RID: 9418
		spcod,
		// Token: 0x040024CB RID: 9419
		dxyCalloutDropSpecified,
		// Token: 0x040024CC RID: 9420
		dxyCalloutLengthSpecified,
		// Token: 0x040024CD RID: 9421
		CalloutBoolProps = 895,
		// Token: 0x040024CE RID: 9422
		wzName,
		// Token: 0x040024CF RID: 9423
		wzDescription,
		// Token: 0x040024D0 RID: 9424
		pihlShape,
		// Token: 0x040024D1 RID: 9425
		pWrapPolygonVertices,
		// Token: 0x040024D2 RID: 9426
		dxWrapDistLeft,
		// Token: 0x040024D3 RID: 9427
		dyWrapDistTop,
		// Token: 0x040024D4 RID: 9428
		dxWrapDistRight,
		// Token: 0x040024D5 RID: 9429
		dyWrapDistBottom,
		// Token: 0x040024D6 RID: 9430
		lidRegroup,
		// Token: 0x040024D7 RID: 9431
		unused906 = 906,
		// Token: 0x040024D8 RID: 9432
		wzTooltip = 909,
		// Token: 0x040024D9 RID: 9433
		wzScript,
		// Token: 0x040024DA RID: 9434
		posh,
		// Token: 0x040024DB RID: 9435
		posrelh,
		// Token: 0x040024DC RID: 9436
		posv,
		// Token: 0x040024DD RID: 9437
		posrelv,
		// Token: 0x040024DE RID: 9438
		pctHR,
		// Token: 0x040024DF RID: 9439
		alignHR,
		// Token: 0x040024E0 RID: 9440
		dxHeightHR,
		// Token: 0x040024E1 RID: 9441
		dxWidthHR,
		// Token: 0x040024E2 RID: 9442
		wzScriptExtAttr,
		// Token: 0x040024E3 RID: 9443
		scriptLang,
		// Token: 0x040024E4 RID: 9444
		wzScriptLangAttr = 922,
		// Token: 0x040024E5 RID: 9445
		borderTopColor,
		// Token: 0x040024E6 RID: 9446
		borderLeftColor,
		// Token: 0x040024E7 RID: 9447
		borderBottomColor,
		// Token: 0x040024E8 RID: 9448
		borderRightColor,
		// Token: 0x040024E9 RID: 9449
		tableProperties,
		// Token: 0x040024EA RID: 9450
		tableRowProperties,
		// Token: 0x040024EB RID: 9451
		wzWebBot = 933,
		// Token: 0x040024EC RID: 9452
		metroBlob = 937,
		// Token: 0x040024ED RID: 9453
		dhgt,
		// Token: 0x040024EE RID: 9454
		GroupShapeBoolProps = 959,
		// Token: 0x040024EF RID: 9455
		pctHoriz = 1984,
		// Token: 0x040024F0 RID: 9456
		pctVert,
		// Token: 0x040024F1 RID: 9457
		pctHorizPos,
		// Token: 0x040024F2 RID: 9458
		pctVertPos,
		// Token: 0x040024F3 RID: 9459
		sizerelh,
		// Token: 0x040024F4 RID: 9460
		sizerelv,
		// Token: 0x040024F5 RID: 9461
		geoLeft = 320,
		// Token: 0x040024F6 RID: 9462
		geoTop,
		// Token: 0x040024F7 RID: 9463
		geoRight,
		// Token: 0x040024F8 RID: 9464
		geoBottom,
		// Token: 0x040024F9 RID: 9465
		shapePath,
		// Token: 0x040024FA RID: 9466
		pVertices,
		// Token: 0x040024FB RID: 9467
		pSegmentInfo,
		// Token: 0x040024FC RID: 9468
		adjustValue,
		// Token: 0x040024FD RID: 9469
		adjust2Value,
		// Token: 0x040024FE RID: 9470
		adjust3Value,
		// Token: 0x040024FF RID: 9471
		adjust4Value,
		// Token: 0x04002500 RID: 9472
		adjust5Value,
		// Token: 0x04002501 RID: 9473
		adjust6Value,
		// Token: 0x04002502 RID: 9474
		adjust7Value,
		// Token: 0x04002503 RID: 9475
		adjust8Value,
		// Token: 0x04002504 RID: 9476
		pConnectionSites = 337,
		// Token: 0x04002505 RID: 9477
		pConnectionSitesDir,
		// Token: 0x04002506 RID: 9478
		xLimo,
		// Token: 0x04002507 RID: 9479
		yLimo,
		// Token: 0x04002508 RID: 9480
		pAdjustHandles,
		// Token: 0x04002509 RID: 9481
		pGuides,
		// Token: 0x0400250A RID: 9482
		pInscribe,
		// Token: 0x0400250B RID: 9483
		cxk,
		// Token: 0x0400250C RID: 9484
		GeomBoolProps = 383,
		// Token: 0x0400250D RID: 9485
		fillType,
		// Token: 0x0400250E RID: 9486
		fillColor,
		// Token: 0x0400250F RID: 9487
		fillOpacity,
		// Token: 0x04002510 RID: 9488
		fillBackColor,
		// Token: 0x04002511 RID: 9489
		fillBackOpacity,
		// Token: 0x04002512 RID: 9490
		fillCrMod,
		// Token: 0x04002513 RID: 9491
		fillBlip,
		// Token: 0x04002514 RID: 9492
		fillBlipName,
		// Token: 0x04002515 RID: 9493
		fillBlipFlags,
		// Token: 0x04002516 RID: 9494
		fillWidth,
		// Token: 0x04002517 RID: 9495
		fillHeight,
		// Token: 0x04002518 RID: 9496
		fillAngle,
		// Token: 0x04002519 RID: 9497
		fillFocus,
		// Token: 0x0400251A RID: 9498
		fillToLeft,
		// Token: 0x0400251B RID: 9499
		fillToTop,
		// Token: 0x0400251C RID: 9500
		fillToRight,
		// Token: 0x0400251D RID: 9501
		fillToBottom,
		// Token: 0x0400251E RID: 9502
		fillRectLeft,
		// Token: 0x0400251F RID: 9503
		fillRectTop,
		// Token: 0x04002520 RID: 9504
		fillRectRight,
		// Token: 0x04002521 RID: 9505
		fillRectBottom,
		// Token: 0x04002522 RID: 9506
		fillDztype,
		// Token: 0x04002523 RID: 9507
		fillShadePreset,
		// Token: 0x04002524 RID: 9508
		fillShadeColors,
		// Token: 0x04002525 RID: 9509
		fillOriginX,
		// Token: 0x04002526 RID: 9510
		fillOriginY,
		// Token: 0x04002527 RID: 9511
		fillShapeOriginX,
		// Token: 0x04002528 RID: 9512
		fillShapeOriginY,
		// Token: 0x04002529 RID: 9513
		fillShadeType,
		// Token: 0x0400252A RID: 9514
		fillColorExt = 414,
		// Token: 0x0400252B RID: 9515
		reserved415,
		// Token: 0x0400252C RID: 9516
		fillColorExtMod,
		// Token: 0x0400252D RID: 9517
		reserved417,
		// Token: 0x0400252E RID: 9518
		fillBackColorExt,
		// Token: 0x0400252F RID: 9519
		reserved419,
		// Token: 0x04002530 RID: 9520
		fillBackColorExtMod,
		// Token: 0x04002531 RID: 9521
		reserved421,
		// Token: 0x04002532 RID: 9522
		reserved422,
		// Token: 0x04002533 RID: 9523
		reserved423,
		// Token: 0x04002534 RID: 9524
		FillStyleBoolProps = 447,
		// Token: 0x04002535 RID: 9525
		lineColor,
		// Token: 0x04002536 RID: 9526
		lineOpacity,
		// Token: 0x04002537 RID: 9527
		lineBackColor,
		// Token: 0x04002538 RID: 9528
		lineCrMod,
		// Token: 0x04002539 RID: 9529
		lineType,
		// Token: 0x0400253A RID: 9530
		lineFillBlip,
		// Token: 0x0400253B RID: 9531
		lineFillBlipName,
		// Token: 0x0400253C RID: 9532
		lineFillBlipFlags,
		// Token: 0x0400253D RID: 9533
		lineFillWidth,
		// Token: 0x0400253E RID: 9534
		lineFillHeight,
		// Token: 0x0400253F RID: 9535
		lineFillDztype,
		// Token: 0x04002540 RID: 9536
		lineWidth,
		// Token: 0x04002541 RID: 9537
		lineMiterLimit,
		// Token: 0x04002542 RID: 9538
		lineStyle,
		// Token: 0x04002543 RID: 9539
		lineDashing,
		// Token: 0x04002544 RID: 9540
		lineDashStyle,
		// Token: 0x04002545 RID: 9541
		lineStartArrowhead,
		// Token: 0x04002546 RID: 9542
		lineEndArrowhead,
		// Token: 0x04002547 RID: 9543
		lineStartArrowWidth,
		// Token: 0x04002548 RID: 9544
		lineStartArrowLength,
		// Token: 0x04002549 RID: 9545
		lineEndArrowWidth,
		// Token: 0x0400254A RID: 9546
		lineEndArrowLength,
		// Token: 0x0400254B RID: 9547
		lineJoinStyle,
		// Token: 0x0400254C RID: 9548
		lineEndCapStyle,
		// Token: 0x0400254D RID: 9549
		lineColorExt = 473,
		// Token: 0x0400254E RID: 9550
		reserved474,
		// Token: 0x0400254F RID: 9551
		lineColorExtMod,
		// Token: 0x04002550 RID: 9552
		reserved476,
		// Token: 0x04002551 RID: 9553
		lineBackColorExt,
		// Token: 0x04002552 RID: 9554
		reserved478,
		// Token: 0x04002553 RID: 9555
		lineBackColorExtMod,
		// Token: 0x04002554 RID: 9556
		reserved480,
		// Token: 0x04002555 RID: 9557
		reserved481,
		// Token: 0x04002556 RID: 9558
		reserved482,
		// Token: 0x04002557 RID: 9559
		LineStyleBoolProps = 511,
		// Token: 0x04002558 RID: 9560
		lineLeftColor = 1344,
		// Token: 0x04002559 RID: 9561
		lineLeftOpacity,
		// Token: 0x0400255A RID: 9562
		lineLeftBackColor,
		// Token: 0x0400255B RID: 9563
		lineLeftCrMod,
		// Token: 0x0400255C RID: 9564
		lineLeftType,
		// Token: 0x0400255D RID: 9565
		lineLeftFillBlip,
		// Token: 0x0400255E RID: 9566
		lineLeftFillBlipName,
		// Token: 0x0400255F RID: 9567
		lineLeftFillBlipFlags,
		// Token: 0x04002560 RID: 9568
		lineLeftFillWidth,
		// Token: 0x04002561 RID: 9569
		lineLeftFillHeight,
		// Token: 0x04002562 RID: 9570
		lineLeftFillDztype,
		// Token: 0x04002563 RID: 9571
		lineLeftWidth,
		// Token: 0x04002564 RID: 9572
		lineLeftMiterLimit,
		// Token: 0x04002565 RID: 9573
		lineLeftStyle,
		// Token: 0x04002566 RID: 9574
		lineLeftDashing,
		// Token: 0x04002567 RID: 9575
		lineLeftDashStyle,
		// Token: 0x04002568 RID: 9576
		lineLeftStartArrowhead,
		// Token: 0x04002569 RID: 9577
		lineLeftEndArrowhead,
		// Token: 0x0400256A RID: 9578
		lineLeftStartArrowWidth,
		// Token: 0x0400256B RID: 9579
		lineLeftStartArrowLength,
		// Token: 0x0400256C RID: 9580
		lineLeftEndArrowWidth,
		// Token: 0x0400256D RID: 9581
		lineLeftEndArrowLength,
		// Token: 0x0400256E RID: 9582
		lineLeftJoinStyle,
		// Token: 0x0400256F RID: 9583
		lineLeftEndCapStyle,
		// Token: 0x04002570 RID: 9584
		lineLeftColorExt = 1369,
		// Token: 0x04002571 RID: 9585
		reserved1370,
		// Token: 0x04002572 RID: 9586
		lineLeftColorExtMod,
		// Token: 0x04002573 RID: 9587
		reserved1372,
		// Token: 0x04002574 RID: 9588
		lineLeftBackColorExt,
		// Token: 0x04002575 RID: 9589
		reserved1374,
		// Token: 0x04002576 RID: 9590
		lineLeftBackColorExtMod,
		// Token: 0x04002577 RID: 9591
		reserved1376,
		// Token: 0x04002578 RID: 9592
		reserved1377,
		// Token: 0x04002579 RID: 9593
		reserved1378,
		// Token: 0x0400257A RID: 9594
		LeftLineStyleBoolProps = 1407,
		// Token: 0x0400257B RID: 9595
		lineTopColor,
		// Token: 0x0400257C RID: 9596
		lineTopOpacity,
		// Token: 0x0400257D RID: 9597
		lineTopBackColor,
		// Token: 0x0400257E RID: 9598
		lineTopCrMod,
		// Token: 0x0400257F RID: 9599
		lineTopType,
		// Token: 0x04002580 RID: 9600
		lineTopFillBlip,
		// Token: 0x04002581 RID: 9601
		lineTopFillBlipName,
		// Token: 0x04002582 RID: 9602
		lineTopFillBlipFlags,
		// Token: 0x04002583 RID: 9603
		lineTopFillWidth,
		// Token: 0x04002584 RID: 9604
		lineTopFillHeight,
		// Token: 0x04002585 RID: 9605
		lineTopFillDztype,
		// Token: 0x04002586 RID: 9606
		lineTopWidth,
		// Token: 0x04002587 RID: 9607
		lineTopMiterLimit,
		// Token: 0x04002588 RID: 9608
		lineTopStyle,
		// Token: 0x04002589 RID: 9609
		lineTopDashing,
		// Token: 0x0400258A RID: 9610
		lineTopDashStyle,
		// Token: 0x0400258B RID: 9611
		lineTopStartArrowhead,
		// Token: 0x0400258C RID: 9612
		lineTopEndArrowhead,
		// Token: 0x0400258D RID: 9613
		lineTopStartArrowWidth,
		// Token: 0x0400258E RID: 9614
		lineTopStartArrowLength,
		// Token: 0x0400258F RID: 9615
		lineTopEndArrowWidth,
		// Token: 0x04002590 RID: 9616
		lineTopEndArrowLength,
		// Token: 0x04002591 RID: 9617
		lineTopJoinStyle,
		// Token: 0x04002592 RID: 9618
		lineTopEndCapStyle,
		// Token: 0x04002593 RID: 9619
		lineTopColorExt,
		// Token: 0x04002594 RID: 9620
		reserved1434 = 1434,
		// Token: 0x04002595 RID: 9621
		lineTopColorExtMod,
		// Token: 0x04002596 RID: 9622
		reserved1436,
		// Token: 0x04002597 RID: 9623
		lineTopBackColorExt,
		// Token: 0x04002598 RID: 9624
		reserved1438,
		// Token: 0x04002599 RID: 9625
		lineTopBackColorExtMod,
		// Token: 0x0400259A RID: 9626
		reserved1440,
		// Token: 0x0400259B RID: 9627
		reserved1441,
		// Token: 0x0400259C RID: 9628
		reserved1442,
		// Token: 0x0400259D RID: 9629
		TopLineStyleProps = 1471,
		// Token: 0x0400259E RID: 9630
		lineRightColor,
		// Token: 0x0400259F RID: 9631
		lineRighOpacity,
		// Token: 0x040025A0 RID: 9632
		lineRightBackColor,
		// Token: 0x040025A1 RID: 9633
		lineRightCrMod,
		// Token: 0x040025A2 RID: 9634
		lineRightType,
		// Token: 0x040025A3 RID: 9635
		lineRightFillBlip,
		// Token: 0x040025A4 RID: 9636
		lineRightFillBlipName,
		// Token: 0x040025A5 RID: 9637
		lineRightFillBlipFlags,
		// Token: 0x040025A6 RID: 9638
		lineRightFillWidth,
		// Token: 0x040025A7 RID: 9639
		lineRightFillHeight,
		// Token: 0x040025A8 RID: 9640
		lineRightFillDztype,
		// Token: 0x040025A9 RID: 9641
		lineRightWidth,
		// Token: 0x040025AA RID: 9642
		lineRightMiterLimit,
		// Token: 0x040025AB RID: 9643
		lineRightStyle,
		// Token: 0x040025AC RID: 9644
		lineRightDashing,
		// Token: 0x040025AD RID: 9645
		lineRightDashStyle,
		// Token: 0x040025AE RID: 9646
		lineRightStartArrowhead,
		// Token: 0x040025AF RID: 9647
		lineRightEndArrowhead,
		// Token: 0x040025B0 RID: 9648
		lineRightStartArrowWidth,
		// Token: 0x040025B1 RID: 9649
		lineRightStartArrowLength,
		// Token: 0x040025B2 RID: 9650
		lineRightEndArrowWidth,
		// Token: 0x040025B3 RID: 9651
		lineRightEndArrowLength,
		// Token: 0x040025B4 RID: 9652
		lineRightJoinStyle,
		// Token: 0x040025B5 RID: 9653
		lineRightEndCapStyle,
		// Token: 0x040025B6 RID: 9654
		lineRightColorExt = 1497,
		// Token: 0x040025B7 RID: 9655
		reserved1498 = 1434,
		// Token: 0x040025B8 RID: 9656
		lineRightColorExtMod = 1499,
		// Token: 0x040025B9 RID: 9657
		reserved1500,
		// Token: 0x040025BA RID: 9658
		lineRightBackColorExt,
		// Token: 0x040025BB RID: 9659
		reserved1502,
		// Token: 0x040025BC RID: 9660
		lineRightBackColorExtMod,
		// Token: 0x040025BD RID: 9661
		reserved1504,
		// Token: 0x040025BE RID: 9662
		reserved1505,
		// Token: 0x040025BF RID: 9663
		reserved1506,
		// Token: 0x040025C0 RID: 9664
		RightLineStyleBoolProps = 1535,
		// Token: 0x040025C1 RID: 9665
		lineBottomColor,
		// Token: 0x040025C2 RID: 9666
		lineBottomOpacity,
		// Token: 0x040025C3 RID: 9667
		lineBottomBackColor,
		// Token: 0x040025C4 RID: 9668
		lineBottomCrMod,
		// Token: 0x040025C5 RID: 9669
		lineBottomType,
		// Token: 0x040025C6 RID: 9670
		lineBottomFillBlip,
		// Token: 0x040025C7 RID: 9671
		lineBottomFillBlipName,
		// Token: 0x040025C8 RID: 9672
		lineBottomFillBlipFlags,
		// Token: 0x040025C9 RID: 9673
		lineBottomFillWidth,
		// Token: 0x040025CA RID: 9674
		lineBottomFillHeight,
		// Token: 0x040025CB RID: 9675
		lineBottomFillDztype,
		// Token: 0x040025CC RID: 9676
		lineBottomWidth,
		// Token: 0x040025CD RID: 9677
		lineBottomMiterLimit,
		// Token: 0x040025CE RID: 9678
		lineBottomStyle,
		// Token: 0x040025CF RID: 9679
		lineBottomDashing,
		// Token: 0x040025D0 RID: 9680
		lineBottomDashStyle,
		// Token: 0x040025D1 RID: 9681
		lineBottomStartArrowhead,
		// Token: 0x040025D2 RID: 9682
		lineBottomEndArrowhead,
		// Token: 0x040025D3 RID: 9683
		lineBottomStartArrowWidth,
		// Token: 0x040025D4 RID: 9684
		lineBottomStartArrowLength,
		// Token: 0x040025D5 RID: 9685
		lineBottomEndArrowWidth,
		// Token: 0x040025D6 RID: 9686
		lineBottomEndArrowLength,
		// Token: 0x040025D7 RID: 9687
		lineBottomJoinStyle,
		// Token: 0x040025D8 RID: 9688
		lineBottomEndCapStyle,
		// Token: 0x040025D9 RID: 9689
		lineBottomColorExt = 1561,
		// Token: 0x040025DA RID: 9690
		reserved1562,
		// Token: 0x040025DB RID: 9691
		lineBottomColorExtMod,
		// Token: 0x040025DC RID: 9692
		reserved1564,
		// Token: 0x040025DD RID: 9693
		lineBottomBackColorExt,
		// Token: 0x040025DE RID: 9694
		reserved1566,
		// Token: 0x040025DF RID: 9695
		lineBottomBackColorExtMod,
		// Token: 0x040025E0 RID: 9696
		reserved1568,
		// Token: 0x040025E1 RID: 9697
		reserved1569,
		// Token: 0x040025E2 RID: 9698
		reserved1570,
		// Token: 0x040025E3 RID: 9699
		BottomLineStyleBoolProps = 1599,
		// Token: 0x040025E4 RID: 9700
		shadowType = 512,
		// Token: 0x040025E5 RID: 9701
		shadowColor,
		// Token: 0x040025E6 RID: 9702
		shadowHighlight,
		// Token: 0x040025E7 RID: 9703
		shadowCrMod,
		// Token: 0x040025E8 RID: 9704
		shadowOpacity,
		// Token: 0x040025E9 RID: 9705
		shadowOffsetX,
		// Token: 0x040025EA RID: 9706
		shadowOffsetY,
		// Token: 0x040025EB RID: 9707
		shadowSecondOffsetX,
		// Token: 0x040025EC RID: 9708
		shadowSecondOffsetY,
		// Token: 0x040025ED RID: 9709
		shadowOriginX = 528,
		// Token: 0x040025EE RID: 9710
		shadowOriginY,
		// Token: 0x040025EF RID: 9711
		shadowColorExt,
		// Token: 0x040025F0 RID: 9712
		reserved531,
		// Token: 0x040025F1 RID: 9713
		shadowColorExtMod,
		// Token: 0x040025F2 RID: 9714
		reserved533,
		// Token: 0x040025F3 RID: 9715
		shadowHighlightExt,
		// Token: 0x040025F4 RID: 9716
		reserved535,
		// Token: 0x040025F5 RID: 9717
		shadowHighlightExtMod,
		// Token: 0x040025F6 RID: 9718
		reserved537,
		// Token: 0x040025F7 RID: 9719
		reserved538,
		// Token: 0x040025F8 RID: 9720
		reserved539,
		// Token: 0x040025F9 RID: 9721
		shadowSoftness,
		// Token: 0x040025FA RID: 9722
		ShadowStyleBoolProps = 575,
		// Token: 0x040025FB RID: 9723
		perspectiveType,
		// Token: 0x040025FC RID: 9724
		perspectiveOffsetX,
		// Token: 0x040025FD RID: 9725
		perspectiveOffsetY,
		// Token: 0x040025FE RID: 9726
		perspectiveScaleXToX,
		// Token: 0x040025FF RID: 9727
		perspectiveScaleYToX,
		// Token: 0x04002600 RID: 9728
		perspectiveScaleXToY,
		// Token: 0x04002601 RID: 9729
		perspectiveScaleYToY,
		// Token: 0x04002602 RID: 9730
		perspectivePerspectiveX,
		// Token: 0x04002603 RID: 9731
		perspectivePerspectiveY,
		// Token: 0x04002604 RID: 9732
		perspectiveWeight,
		// Token: 0x04002605 RID: 9733
		perspectiveOriginX,
		// Token: 0x04002606 RID: 9734
		perspectiveOriginY,
		// Token: 0x04002607 RID: 9735
		PerspectiveStyleBoolProps = 639,
		// Token: 0x04002608 RID: 9736
		c3DSpecularAmt,
		// Token: 0x04002609 RID: 9737
		c3DDiffuseAmt,
		// Token: 0x0400260A RID: 9738
		c3DShininess,
		// Token: 0x0400260B RID: 9739
		c3DEdgeThickness,
		// Token: 0x0400260C RID: 9740
		c3DExtrudeForward,
		// Token: 0x0400260D RID: 9741
		c3DExtrudeBackward,
		// Token: 0x0400260E RID: 9742
		reserved646,
		// Token: 0x0400260F RID: 9743
		c3DExtrusionColor,
		// Token: 0x04002610 RID: 9744
		c3DCrMod,
		// Token: 0x04002611 RID: 9745
		c3DExtrusionColorExt,
		// Token: 0x04002612 RID: 9746
		reserved650,
		// Token: 0x04002613 RID: 9747
		c3DExtrusionColorExtMod,
		// Token: 0x04002614 RID: 9748
		reserved652,
		// Token: 0x04002615 RID: 9749
		reserved653,
		// Token: 0x04002616 RID: 9750
		_3dObjBoolProps = 703,
		// Token: 0x04002617 RID: 9751
		c3DYRotationAngle,
		// Token: 0x04002618 RID: 9752
		c3DXRotationAngle,
		// Token: 0x04002619 RID: 9753
		c3DRotationAxisX,
		// Token: 0x0400261A RID: 9754
		c3DRotationAxisY,
		// Token: 0x0400261B RID: 9755
		c3DRotationAxisZ,
		// Token: 0x0400261C RID: 9756
		c3DRotationAngle,
		// Token: 0x0400261D RID: 9757
		c3DRotationCenterX,
		// Token: 0x0400261E RID: 9758
		c3DRotationCenterY,
		// Token: 0x0400261F RID: 9759
		c3DRotationCenterZ,
		// Token: 0x04002620 RID: 9760
		c3DRenderMode,
		// Token: 0x04002621 RID: 9761
		c3DTolerance,
		// Token: 0x04002622 RID: 9762
		c3DXViewpoint,
		// Token: 0x04002623 RID: 9763
		c3DYViewpoint,
		// Token: 0x04002624 RID: 9764
		c3DZViewpoint,
		// Token: 0x04002625 RID: 9765
		c3DOriginX,
		// Token: 0x04002626 RID: 9766
		c3DOriginY,
		// Token: 0x04002627 RID: 9767
		c3DSkewAngle,
		// Token: 0x04002628 RID: 9768
		c3DSkewAmount,
		// Token: 0x04002629 RID: 9769
		c3DAmbientIntensity,
		// Token: 0x0400262A RID: 9770
		c3DKeyX,
		// Token: 0x0400262B RID: 9771
		c3DKeyY,
		// Token: 0x0400262C RID: 9772
		c3DKeyZ,
		// Token: 0x0400262D RID: 9773
		c3DKeyIntensity,
		// Token: 0x0400262E RID: 9774
		c3DFillX,
		// Token: 0x0400262F RID: 9775
		c3DFillY,
		// Token: 0x04002630 RID: 9776
		c3DFillZ,
		// Token: 0x04002631 RID: 9777
		c3DFillIntensity,
		// Token: 0x04002632 RID: 9778
		_3dStyleBoolProps = 767,
		// Token: 0x04002633 RID: 9779
		dgmt = 1280,
		// Token: 0x04002634 RID: 9780
		dgmStyle,
		// Token: 0x04002635 RID: 9781
		pRelationTbl = 1284,
		// Token: 0x04002636 RID: 9782
		dgmScaleX,
		// Token: 0x04002637 RID: 9783
		dgmScaleY,
		// Token: 0x04002638 RID: 9784
		dgmDefaultFontSize,
		// Token: 0x04002639 RID: 9785
		dgmConstrainBounds,
		// Token: 0x0400263A RID: 9786
		dgmBaseTextScale,
		// Token: 0x0400263B RID: 9787
		dgmBoolProps = 1343,
		// Token: 0x0400263C RID: 9788
		left = 0,
		// Token: 0x0400263D RID: 9789
		top,
		// Token: 0x0400263E RID: 9790
		right,
		// Token: 0x0400263F RID: 9791
		bottom,
		// Token: 0x04002640 RID: 9792
		rotation,
		// Token: 0x04002641 RID: 9793
		gvPage,
		// Token: 0x04002642 RID: 9794
		XFormBoolProps = 63,
		// Token: 0x04002643 RID: 9795
		relLeft = 960,
		// Token: 0x04002644 RID: 9796
		relTop,
		// Token: 0x04002645 RID: 9797
		relRight,
		// Token: 0x04002646 RID: 9798
		relBottom,
		// Token: 0x04002647 RID: 9799
		relRotation,
		// Token: 0x04002648 RID: 9800
		gvRelPage,
		// Token: 0x04002649 RID: 9801
		relXFormBoolProps = 1023,
		// Token: 0x0400264A RID: 9802
		ProtectionBoolProps = 127,
		// Token: 0x0400264B RID: 9803
		lTxid,
		// Token: 0x0400264C RID: 9804
		dxTextLeft,
		// Token: 0x0400264D RID: 9805
		dyTextTop,
		// Token: 0x0400264E RID: 9806
		dxTextRight,
		// Token: 0x0400264F RID: 9807
		dyTextBottom,
		// Token: 0x04002650 RID: 9808
		WrapText,
		// Token: 0x04002651 RID: 9809
		unused134,
		// Token: 0x04002652 RID: 9810
		anchorText,
		// Token: 0x04002653 RID: 9811
		txflTextFlow,
		// Token: 0x04002654 RID: 9812
		cdirFont,
		// Token: 0x04002655 RID: 9813
		hspNext,
		// Token: 0x04002656 RID: 9814
		txdir,
		// Token: 0x04002657 RID: 9815
		unused140,
		// Token: 0x04002658 RID: 9816
		unused141,
		// Token: 0x04002659 RID: 9817
		txBoolProps = 191,
		// Token: 0x0400265A RID: 9818
		gtextUNICODE,
		// Token: 0x0400265B RID: 9819
		gtextAlign = 194,
		// Token: 0x0400265C RID: 9820
		gtextSize,
		// Token: 0x0400265D RID: 9821
		gtextSpacing,
		// Token: 0x0400265E RID: 9822
		gtextFont,
		// Token: 0x0400265F RID: 9823
		gtextCSSFont,
		// Token: 0x04002660 RID: 9824
		gtextBoolProps = 255,
		// Token: 0x04002661 RID: 9825
		cropFromTop,
		// Token: 0x04002662 RID: 9826
		cropFromBottom,
		// Token: 0x04002663 RID: 9827
		cropFromLeft,
		// Token: 0x04002664 RID: 9828
		cropFromRight,
		// Token: 0x04002665 RID: 9829
		pib,
		// Token: 0x04002666 RID: 9830
		pibName,
		// Token: 0x04002667 RID: 9831
		pibFlags,
		// Token: 0x04002668 RID: 9832
		pictureTransparent,
		// Token: 0x04002669 RID: 9833
		pictureContrast,
		// Token: 0x0400266A RID: 9834
		pictureBrightness,
		// Token: 0x0400266B RID: 9835
		pictureId = 267,
		// Token: 0x0400266C RID: 9836
		pictureDblCrMod,
		// Token: 0x0400266D RID: 9837
		pictureFillCrMod,
		// Token: 0x0400266E RID: 9838
		pictureLineCrMod,
		// Token: 0x0400266F RID: 9839
		pibPrint,
		// Token: 0x04002670 RID: 9840
		pibPrintName,
		// Token: 0x04002671 RID: 9841
		pibPrintFlags,
		// Token: 0x04002672 RID: 9842
		movie,
		// Token: 0x04002673 RID: 9843
		pictureTransparentExt = 277,
		// Token: 0x04002674 RID: 9844
		reserved278,
		// Token: 0x04002675 RID: 9845
		pictureTransparentExtMod,
		// Token: 0x04002676 RID: 9846
		reserved280,
		// Token: 0x04002677 RID: 9847
		reserved281,
		// Token: 0x04002678 RID: 9848
		pictureRecolor,
		// Token: 0x04002679 RID: 9849
		pictureRecolorExt,
		// Token: 0x0400267A RID: 9850
		reserved284,
		// Token: 0x0400267B RID: 9851
		pictureRecolorExtMod,
		// Token: 0x0400267C RID: 9852
		reserved286,
		// Token: 0x0400267D RID: 9853
		reserved287,
		// Token: 0x0400267E RID: 9854
		BlipBoolProps = 319,
		// Token: 0x0400267F RID: 9855
		wzLineId = 1026,
		// Token: 0x04002680 RID: 9856
		wzFillId,
		// Token: 0x04002681 RID: 9857
		wzPictureId,
		// Token: 0x04002682 RID: 9858
		wzPathId,
		// Token: 0x04002683 RID: 9859
		wzShadowId,
		// Token: 0x04002684 RID: 9860
		wzPerspectiveId,
		// Token: 0x04002685 RID: 9861
		wzGtextId,
		// Token: 0x04002686 RID: 9862
		wzFormulaeId,
		// Token: 0x04002687 RID: 9863
		wzHandlesId,
		// Token: 0x04002688 RID: 9864
		wzCalloutId,
		// Token: 0x04002689 RID: 9865
		wzLockId,
		// Token: 0x0400268A RID: 9866
		wzTextId,
		// Token: 0x0400268B RID: 9867
		wzThreeDId,
		// Token: 0x0400268C RID: 9868
		wzBoolProps = 1087,
		// Token: 0x0400268D RID: 9869
		webComponentWzHtml = 1664,
		// Token: 0x0400268E RID: 9870
		webComponentWzName,
		// Token: 0x0400268F RID: 9871
		webComponentWzUrl,
		// Token: 0x04002690 RID: 9872
		webComponentBoolProps = 1727,
		// Token: 0x04002691 RID: 9873
		pInkData = 1792,
		// Token: 0x04002692 RID: 9874
		pinkBoolProps = 1855,
		// Token: 0x04002693 RID: 9875
		wzSigSetupId = 1921,
		// Token: 0x04002694 RID: 9876
		wzSigSetupProvId,
		// Token: 0x04002695 RID: 9877
		wzSigSetupSuggSigner,
		// Token: 0x04002696 RID: 9878
		wzSigSetupSuggSigner2,
		// Token: 0x04002697 RID: 9879
		wzSigSetupSuggSignerEmail,
		// Token: 0x04002698 RID: 9880
		wzSigSetupSignInst,
		// Token: 0x04002699 RID: 9881
		wzSigSetupAddlXml,
		// Token: 0x0400269A RID: 9882
		wzSigSetupProvUrl,
		// Token: 0x0400269B RID: 9883
		wzSigBoolProps = 1983
	}
}

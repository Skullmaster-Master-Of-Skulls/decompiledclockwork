using System;

namespace Spire.Xls
{
	/// <summary>
	/// Chart types.
	/// </summary>
	// Token: 0x02000080 RID: 128
	public enum ExcelChartType
	{
		/// <summary>
		/// Represents the column clustered chart type.
		/// </summary>
		// Token: 0x040005B5 RID: 1461
		ColumnClustered,
		/// <summary>
		/// Represents the stacked column chart type.
		/// </summary>
		// Token: 0x040005B6 RID: 1462
		ColumnStacked,
		/// <summary>
		/// Represents the 100% stacked column chart type.
		/// </summary>
		// Token: 0x040005B7 RID: 1463
		Column100PercentStacked,
		/// <summary>
		/// Represents the 3D clustered column chart type.
		/// </summary>
		// Token: 0x040005B8 RID: 1464
		Column3DClustered,
		/// <summary>
		/// Represents the 3D stacked column chart type.
		/// </summary>
		// Token: 0x040005B9 RID: 1465
		Column3DStacked,
		/// <summary>
		/// Represents the 3D 100% stacked column chart type.
		/// </summary>
		// Token: 0x040005BA RID: 1466
		Column3D100PercentStacked,
		/// <summary>
		/// Represents the 3D column chart type.
		/// </summary>
		// Token: 0x040005BB RID: 1467
		Column3D,
		/// <summary>
		/// Represents the clustered bar chart type.
		/// </summary>
		// Token: 0x040005BC RID: 1468
		BarClustered,
		/// <summary>
		/// Represents the stacked bar chart type.
		/// </summary>
		// Token: 0x040005BD RID: 1469
		BarStacked,
		/// <summary>
		/// Represents the 100% stacked bar chart type.
		/// </summary>
		// Token: 0x040005BE RID: 1470
		Bar100PercentStacked,
		/// <summary>
		/// Represents the 3D clustered bar chart type.
		/// </summary>
		// Token: 0x040005BF RID: 1471
		Bar3DClustered,
		/// <summary>
		/// Represents the 3D stacked bar chart type.
		/// </summary>
		// Token: 0x040005C0 RID: 1472
		Bar3DStacked,
		/// <summary>
		/// Represents the 100% 3D stacked bar chart type.
		/// </summary>
		// Token: 0x040005C1 RID: 1473
		Bar3D100PercentStacked,
		/// <summary>
		/// Represents the Line chart type.
		/// </summary>
		// Token: 0x040005C2 RID: 1474
		Line,
		/// <summary>
		/// Represents the stacked line chart type.
		/// </summary>
		// Token: 0x040005C3 RID: 1475
		LineStacked,
		/// <summary>
		/// Represents the 100% stacked line chart type.
		/// </summary>
		// Token: 0x040005C4 RID: 1476
		Line100PercentStacked,
		/// <summary>
		/// Represents the markers line chart type.
		/// </summary>
		// Token: 0x040005C5 RID: 1477
		LineMarkers,
		/// <summary>
		/// Represents the stacked markers line chart type.
		/// </summary>
		// Token: 0x040005C6 RID: 1478
		LineMarkersStacked,
		/// <summary>
		/// Represents the 100% stacked markers line chart type.
		/// </summary>
		// Token: 0x040005C7 RID: 1479
		LineMarkers100PercentStacked,
		/// <summary>
		/// Represents the 3D line chart type.
		/// </summary>
		// Token: 0x040005C8 RID: 1480
		Line3D,
		/// <summary>
		/// Represents the pie chart type.
		/// </summary>
		// Token: 0x040005C9 RID: 1481
		Pie,
		/// <summary>
		/// Represents the 3D pie chart type.
		/// </summary>
		// Token: 0x040005CA RID: 1482
		Pie3D,
		/// <summary>
		/// Represents the pie of pie chart type.
		/// </summary>
		// Token: 0x040005CB RID: 1483
		PieOfPie,
		/// <summary>
		/// Represents the exploded pie chart type.
		/// </summary>
		// Token: 0x040005CC RID: 1484
		PieExploded,
		/// <summary>
		/// Represents the 3D exploded pie chart type.
		/// </summary>
		// Token: 0x040005CD RID: 1485
		Pie3DExploded,
		/// <summary>
		/// Represents the bar pie chart type.
		/// </summary>
		// Token: 0x040005CE RID: 1486
		PieBar,
		/// <summary>
		/// Represents the markers scatter chart type.
		/// </summary>
		// Token: 0x040005CF RID: 1487
		ScatterMarkers,
		/// <summary>
		/// Represents the ScatterSmoothedLineMarkers chart type.
		/// </summary>
		// Token: 0x040005D0 RID: 1488
		ScatterSmoothedLineMarkers,
		/// <summary>
		/// Represents the ScatterSmoothedLine chart type.
		/// </summary>
		// Token: 0x040005D1 RID: 1489
		ScatterSmoothedLine,
		/// <summary>
		/// Represents the ScatterLineMarkers chart type.
		/// </summary>
		// Token: 0x040005D2 RID: 1490
		ScatterLineMarkers,
		/// <summary>
		/// Represents the ScatterLine chart type.
		/// </summary>
		// Token: 0x040005D3 RID: 1491
		ScatterLine,
		/// <summary>
		/// Represents the Area chart type.
		/// </summary>
		// Token: 0x040005D4 RID: 1492
		Area,
		/// <summary>
		/// Represents the AreaStacked chart type.
		/// </summary>
		// Token: 0x040005D5 RID: 1493
		AreaStacked,
		/// <summary>
		/// Represents the Area100PercentStacked chart type.
		/// </summary>
		// Token: 0x040005D6 RID: 1494
		Area100PercentStacked,
		/// <summary>
		/// Represents the Area3D chart type.
		/// </summary>
		// Token: 0x040005D7 RID: 1495
		Area3D,
		/// <summary>
		/// Represents the Area3DStacked chart type.
		/// </summary>
		// Token: 0x040005D8 RID: 1496
		Area3DStacked,
		/// <summary>
		/// Represents the Area3D100PercentStacked chart type.
		/// </summary>
		// Token: 0x040005D9 RID: 1497
		Area3D100PercentStacked,
		/// <summary>
		/// Represents the Doughnut chart type.
		/// </summary>
		// Token: 0x040005DA RID: 1498
		Doughnut,
		/// <summary>
		/// Represents the DoughnutExploded chart type.
		/// </summary>
		// Token: 0x040005DB RID: 1499
		DoughnutExploded,
		/// <summary>
		/// Represents the Radar chart type.
		/// </summary>
		// Token: 0x040005DC RID: 1500
		Radar,
		/// <summary>
		/// Represents the RadarMarkers chart type.
		/// </summary>
		// Token: 0x040005DD RID: 1501
		RadarMarkers,
		/// <summary>
		/// Represents the RadarFilled chart type.
		/// </summary>
		// Token: 0x040005DE RID: 1502
		RadarFilled,
		/// <summary>
		/// Represents the Surface3D chart type.
		/// </summary>
		// Token: 0x040005DF RID: 1503
		Surface3D,
		/// <summary>
		/// Represents the Surface3DNoColor chart type.
		/// </summary>
		// Token: 0x040005E0 RID: 1504
		Surface3DNoColor,
		/// <summary>
		/// Represents the SurfaceContour chart type.
		/// </summary>
		// Token: 0x040005E1 RID: 1505
		SurfaceContour,
		/// <summary>
		/// Represents the SurfaceContourNoColor chart type.
		/// </summary>
		// Token: 0x040005E2 RID: 1506
		SurfaceContourNoColor,
		/// <summary>
		/// Represents the Bubble chart type.
		/// </summary>
		// Token: 0x040005E3 RID: 1507
		Bubble,
		/// <summary>
		/// Represents the Bubble3D chart type.
		/// </summary>
		// Token: 0x040005E4 RID: 1508
		Bubble3D,
		/// <summary>
		/// Represents the StockHighLowClose chart type.
		/// </summary>
		// Token: 0x040005E5 RID: 1509
		StockHighLowClose,
		/// <summary>
		/// Represents the StockOpenHighLowClose chart type.
		/// </summary>
		// Token: 0x040005E6 RID: 1510
		StockOpenHighLowClose,
		/// <summary>
		/// Represents the StockVolumeHighLowClose chart type.
		/// </summary>
		// Token: 0x040005E7 RID: 1511
		StockVolumeHighLowClose,
		/// <summary>
		/// Represents the StockVolumeOpenHighLowClose chart type.
		/// </summary>
		// Token: 0x040005E8 RID: 1512
		StockVolumeOpenHighLowClose,
		/// <summary>
		/// Represents the CylinderClustered chart type.
		/// </summary>
		// Token: 0x040005E9 RID: 1513
		CylinderClustered,
		/// <summary>
		/// Represents the CylinderStacked chart type.
		/// </summary>
		// Token: 0x040005EA RID: 1514
		CylinderStacked,
		/// <summary>
		/// Represents the Cylinder100PercentStacked chart type.
		/// </summary>
		// Token: 0x040005EB RID: 1515
		Cylinder100PercentStacked,
		/// <summary>
		/// Represents the CylinderBarClustered chart type.
		/// </summary>
		// Token: 0x040005EC RID: 1516
		CylinderBarClustered,
		/// <summary>
		/// Represents the CylinderBarStacked chart type.
		/// </summary>
		// Token: 0x040005ED RID: 1517
		CylinderBarStacked,
		/// <summary>
		/// Represents the CylinderBar100PercentStacked chart type.
		/// </summary>
		// Token: 0x040005EE RID: 1518
		CylinderBar100PercentStacked,
		/// <summary>
		/// Represents the Cylinder3DClustered chart type.
		/// </summary>
		// Token: 0x040005EF RID: 1519
		Cylinder3DClustered,
		/// <summary>
		/// Represents the ConeClustered chart type.
		/// </summary>
		// Token: 0x040005F0 RID: 1520
		ConeClustered,
		/// <summary>
		/// Represents the ConeStacked chart type.
		/// </summary>
		// Token: 0x040005F1 RID: 1521
		ConeStacked,
		/// <summary>
		/// Represents the Cone100PercentStacked chart type.
		/// </summary>
		// Token: 0x040005F2 RID: 1522
		Cone100PercentStacked,
		/// <summary>
		/// Represents the ConeBarClustered chart type.
		/// </summary>
		// Token: 0x040005F3 RID: 1523
		ConeBarClustered,
		/// <summary>
		/// Represents the ConeBarStacked chart type.
		/// </summary>
		// Token: 0x040005F4 RID: 1524
		ConeBarStacked,
		/// <summary>
		/// Represents the ConeBar100PercentStacked chart type.
		/// </summary>
		// Token: 0x040005F5 RID: 1525
		ConeBar100PercentStacked,
		/// <summary>
		/// Represents the Cone3DClustered chart type.
		/// </summary>
		// Token: 0x040005F6 RID: 1526
		Cone3DClustered,
		/// <summary>
		/// Represents the PyramidClustered chart type.
		/// </summary>
		// Token: 0x040005F7 RID: 1527
		PyramidClustered,
		/// <summary>
		/// Represents the PyramidStacked chart type.
		/// </summary>
		// Token: 0x040005F8 RID: 1528
		PyramidStacked,
		/// <summary>
		/// Represents the Pyramid100PercentStacked chart type.
		/// </summary>
		// Token: 0x040005F9 RID: 1529
		Pyramid100PercentStacked,
		/// <summary>
		/// Represents the PyramidBarClustered chart type.
		/// </summary>
		// Token: 0x040005FA RID: 1530
		PyramidBarClustered,
		/// <summary>
		/// Represents the PyramidBarStacked chart type.
		/// </summary>
		// Token: 0x040005FB RID: 1531
		PyramidBarStacked,
		/// <summary>
		/// Represents the PyramidBar100PercentStacked chart type.
		/// </summary>
		// Token: 0x040005FC RID: 1532
		PyramidBar100PercentStacked,
		/// <summary>
		/// Represents the Pyramid3DClustered chart type.
		/// </summary>
		// Token: 0x040005FD RID: 1533
		Pyramid3DClustered,
		/// <summary>
		/// Represents the CombinationChart chart types.
		/// </summary>
		// Token: 0x040005FE RID: 1534
		CombinationChart
	}
}

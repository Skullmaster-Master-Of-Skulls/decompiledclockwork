using System;

namespace Spire.Xls
{
	/// <summary>
	/// Predefined colors in excel.
	/// </summary>
	// Token: 0x0200007A RID: 122
	public enum ExcelColors
	{
		/// <summary>
		/// Represents the Black color.
		/// </summary>
		// Token: 0x04000513 RID: 1299
		Black,
		/// <summary>
		/// Represents the White color.
		/// </summary>
		// Token: 0x04000514 RID: 1300
		White,
		/// <summary>
		/// Represents the Red color.
		/// </summary>
		// Token: 0x04000515 RID: 1301
		Red,
		/// <summary>
		/// Represents the LightGreen color.
		/// </summary>
		// Token: 0x04000516 RID: 1302
		LightGreen,
		/// <summary>
		/// Represents the Blue color.
		/// </summary>
		// Token: 0x04000517 RID: 1303
		Blue,
		/// <summary>
		/// Represents the Yellow color.
		/// </summary>
		// Token: 0x04000518 RID: 1304
		Yellow,
		/// <summary>
		/// Represents the Magenta color.
		/// </summary>
		// Token: 0x04000519 RID: 1305
		Magenta,
		/// <summary>
		/// Represents the Cyan color.
		/// </summary>
		// Token: 0x0400051A RID: 1306
		Cyan,
		/// <summary>
		/// No color.
		/// </summary>
		// Token: 0x0400051B RID: 1307
		None = 0,
		/// <summary>
		/// Represents the Aqua color.
		/// </summary>
		// Token: 0x0400051C RID: 1308
		Aqua = 49,
		/// <summary>
		/// Represents the BlackCustom color.
		/// </summary>
		// Token: 0x0400051D RID: 1309
		BlackCustom = 64,
		/// <summary>
		/// Represents the BlueCustom color.
		/// </summary>
		// Token: 0x0400051E RID: 1310
		BlueCustom = 12,
		/// <summary>
		/// Represents the BlueGray color.
		/// </summary>
		// Token: 0x0400051F RID: 1311
		BlueGray = 54,
		/// <summary>
		/// Represents the BrightGreen color.
		/// </summary>
		// Token: 0x04000520 RID: 1312
		BrightGreen = 11,
		/// <summary>
		/// Represents the Brown color.
		/// </summary>
		// Token: 0x04000521 RID: 1313
		Brown = 60,
		/// <summary>
		/// Represents the DarkBlue color.
		/// </summary>
		// Token: 0x04000522 RID: 1314
		DarkBlue = 18,
		/// <summary>
		/// Represents the DarkGreen color.
		/// </summary>
		// Token: 0x04000523 RID: 1315
		DarkGreen = 58,
		/// <summary>
		/// Represents the DarkRed color.
		/// </summary>
		// Token: 0x04000524 RID: 1316
		DarkRed = 16,
		/// <summary>
		/// Represents the DarkTeal color.
		/// </summary>
		// Token: 0x04000525 RID: 1317
		DarkTeal = 56,
		/// <summary>
		/// Represents the DarkYellow color.
		/// </summary>
		// Token: 0x04000526 RID: 1318
		DarkYellow = 19,
		/// <summary>
		/// Represents the Gold color.
		/// </summary>
		// Token: 0x04000527 RID: 1319
		Gold = 51,
		/// <summary>
		/// Represents the Green color.
		/// </summary>
		// Token: 0x04000528 RID: 1320
		Green = 17,
		/// <summary>
		/// Represents the Gray25Percent color.
		/// </summary>
		// Token: 0x04000529 RID: 1321
		Gray25Percent = 22,
		/// <summary>
		/// Represents the Gray40Percent color.
		/// </summary>
		// Token: 0x0400052A RID: 1322
		Gray40Percent = 55,
		/// <summary>
		/// Represents the Gray50Percent color.
		/// </summary>
		// Token: 0x0400052B RID: 1323
		Gray50Percent = 23,
		/// <summary>
		/// Represents the Gray80Percent color.
		/// </summary>
		// Token: 0x0400052C RID: 1324
		Gray80Percent = 63,
		/// <summary>
		/// Represents the Indigo color.
		/// </summary>
		// Token: 0x0400052D RID: 1325
		Indigo = 62,
		/// <summary>
		/// Represents the Lavender color.
		/// </summary>
		// Token: 0x0400052E RID: 1326
		Lavender = 46,
		/// <summary>
		/// Represents the LightBlue color.
		/// </summary>
		// Token: 0x0400052F RID: 1327
		LightBlue = 48,
		/// <summary>
		/// Represents the LightGreen1 color.
		/// </summary>
		// Token: 0x04000530 RID: 1328
		LightGreen1 = 42,
		/// <summary>
		/// Represents the LightOrange color.
		/// </summary>
		// Token: 0x04000531 RID: 1329
		LightOrange = 52,
		/// <summary>
		/// Represents the LightTurquoise color.
		/// </summary>
		// Token: 0x04000532 RID: 1330
		LightTurquoise = 41,
		/// <summary>
		/// Represents the LightYellow color.
		/// </summary>
		// Token: 0x04000533 RID: 1331
		LightYellow = 43,
		/// <summary>
		/// Represents the Lime color.
		/// </summary>
		// Token: 0x04000534 RID: 1332
		Lime = 50,
		/// <summary>
		/// Represents the OliveGreen color.
		/// </summary>
		// Token: 0x04000535 RID: 1333
		OliveGreen = 59,
		/// <summary>
		/// Represents the Orange color.
		/// </summary>
		// Token: 0x04000536 RID: 1334
		Orange = 53,
		/// <summary>
		/// Represents the PaleBlue color.
		/// </summary>
		// Token: 0x04000537 RID: 1335
		PaleBlue = 44,
		/// <summary>
		/// Represents the Pink color.
		/// </summary>
		// Token: 0x04000538 RID: 1336
		Pink = 14,
		/// <summary>
		/// Represents the Plum color.
		/// </summary>
		// Token: 0x04000539 RID: 1337
		Plum = 61,
		/// <summary>
		/// Represents the Red2 color.
		/// </summary>
		// Token: 0x0400053A RID: 1338
		Red2 = 10,
		/// <summary>
		/// Represents the Rose color.
		/// </summary>
		// Token: 0x0400053B RID: 1339
		Rose = 45,
		/// <summary>
		/// Represents the SeaGreen color.
		/// </summary>
		// Token: 0x0400053C RID: 1340
		SeaGreen = 57,
		/// <summary>
		/// Represents the SkyBlue color.
		/// </summary>
		// Token: 0x0400053D RID: 1341
		SkyBlue = 40,
		/// <summary>
		/// Represents the Tan color.
		/// </summary>
		// Token: 0x0400053E RID: 1342
		Tan = 47,
		/// <summary>
		/// Represents the Teal color.
		/// </summary>
		// Token: 0x0400053F RID: 1343
		Teal = 21,
		/// <summary>
		/// Represents the Turquoise color.
		/// </summary>
		// Token: 0x04000540 RID: 1344
		Turquoise = 15,
		/// <summary>
		/// Represents the Violet color.
		/// </summary>
		// Token: 0x04000541 RID: 1345
		Violet = 20,
		/// <summary>
		/// Represents the WhiteCustom color.
		/// </summary>
		// Token: 0x04000542 RID: 1346
		WhiteCustom = 9,
		/// <summary>
		/// Represents the YellowCustom color.
		/// </summary>
		// Token: 0x04000543 RID: 1347
		YellowCustom = 13,
		/// <summary>
		/// Represents the Color0 color.
		/// </summary>
		// Token: 0x04000544 RID: 1348
		Color0 = 8,
		/// <summary>
		/// Represents the Color1 color.
		/// </summary>
		// Token: 0x04000545 RID: 1349
		Color1,
		/// <summary>
		/// Represents the Color2 color.
		/// </summary>
		// Token: 0x04000546 RID: 1350
		Color2,
		/// <summary>
		/// Represents the Color3 color.
		/// </summary>
		// Token: 0x04000547 RID: 1351
		Color3,
		/// <summary>
		/// Represents the Color4 color.
		/// </summary>
		// Token: 0x04000548 RID: 1352
		Color4,
		/// <summary>
		/// Represents the Color5 color.
		/// </summary>
		// Token: 0x04000549 RID: 1353
		Color5,
		/// <summary>
		/// Represents the Color6 color.
		/// </summary>
		// Token: 0x0400054A RID: 1354
		Color6,
		/// <summary>
		/// Represents the Color7 color.
		/// </summary>
		// Token: 0x0400054B RID: 1355
		Color7,
		/// <summary>
		/// Represents the Color8 color.
		/// </summary>
		// Token: 0x0400054C RID: 1356
		Color8,
		/// <summary>
		/// Represents the Color9 color.
		/// </summary>
		// Token: 0x0400054D RID: 1357
		Color9,
		/// <summary>
		/// Represents the Color10 color.
		/// </summary>
		// Token: 0x0400054E RID: 1358
		Color10,
		/// <summary>
		/// Represents the Color11 color.
		/// </summary>
		// Token: 0x0400054F RID: 1359
		Color11,
		/// <summary>
		/// Represents the Color12 color.
		/// </summary>
		// Token: 0x04000550 RID: 1360
		Color12,
		/// <summary>
		/// Represents the Color13 color.
		/// </summary>
		// Token: 0x04000551 RID: 1361
		Color13,
		/// <summary>
		/// Represents the Color14 color.
		/// </summary>
		// Token: 0x04000552 RID: 1362
		Color14,
		/// <summary>
		/// Represents the Color15 color.
		/// </summary>
		// Token: 0x04000553 RID: 1363
		Color15,
		/// <summary>
		/// Represents the Color16 color.
		/// </summary>
		// Token: 0x04000554 RID: 1364
		Color16,
		/// <summary>
		/// Represents the Color17 color.
		/// </summary>
		// Token: 0x04000555 RID: 1365
		Color17,
		/// <summary>
		/// Represents the Color18 color.
		/// </summary>
		// Token: 0x04000556 RID: 1366
		Color18,
		/// <summary>
		/// Represents the Color19 color.
		/// </summary>
		// Token: 0x04000557 RID: 1367
		Color19,
		/// <summary>
		/// Represents the Color20 color.
		/// </summary>
		// Token: 0x04000558 RID: 1368
		Color20,
		/// <summary>
		/// Represents the Color21 color.
		/// </summary>
		// Token: 0x04000559 RID: 1369
		Color21,
		/// <summary>
		/// Represents the Color22 color.
		/// </summary>
		// Token: 0x0400055A RID: 1370
		Color22,
		/// <summary>
		/// Represents the Color23 color.
		/// </summary>
		// Token: 0x0400055B RID: 1371
		Color23,
		/// <summary>
		/// Represents the Color24 color.
		/// </summary>
		// Token: 0x0400055C RID: 1372
		Color24,
		/// <summary>
		/// Represents the Color25 color.
		/// </summary>
		// Token: 0x0400055D RID: 1373
		Color25,
		/// <summary>
		/// Represents the Color26 color.
		/// </summary>
		// Token: 0x0400055E RID: 1374
		Color26,
		/// <summary>
		/// Represents the Color27 color.
		/// </summary>
		// Token: 0x0400055F RID: 1375
		Color27,
		/// <summary>
		/// Represents the Color28 color.
		/// </summary>
		// Token: 0x04000560 RID: 1376
		Color28,
		/// <summary>
		/// Represents the Color29 color.
		/// </summary>
		// Token: 0x04000561 RID: 1377
		Color29,
		/// <summary>
		/// Represents the Color30 color.
		/// </summary>
		// Token: 0x04000562 RID: 1378
		Color30,
		/// <summary>
		/// Represents the Color31 color.
		/// </summary>
		// Token: 0x04000563 RID: 1379
		Color31,
		/// <summary>
		/// Represents the Color32 color.
		/// </summary>
		// Token: 0x04000564 RID: 1380
		Color32,
		/// <summary>
		/// Represents the Color33 color.
		/// </summary>
		// Token: 0x04000565 RID: 1381
		Color33,
		/// <summary>
		/// Represents the Color34 color.
		/// </summary>
		// Token: 0x04000566 RID: 1382
		Color34,
		/// <summary>
		/// Represents the Color35 color.
		/// </summary>
		// Token: 0x04000567 RID: 1383
		Color35,
		/// <summary>
		/// Represents the Color36 color.
		/// </summary>
		// Token: 0x04000568 RID: 1384
		Color36,
		/// <summary>
		/// Represents the Color37 color.
		/// </summary>
		// Token: 0x04000569 RID: 1385
		Color37,
		/// <summary>
		/// Represents the Color38 color.
		/// </summary>
		// Token: 0x0400056A RID: 1386
		Color38,
		/// <summary>
		/// Represents the Color39 color.
		/// </summary>
		// Token: 0x0400056B RID: 1387
		Color39,
		/// <summary>
		/// Represents the Color40 color.
		/// </summary>
		// Token: 0x0400056C RID: 1388
		Color40,
		/// <summary>
		/// Represents the Color41 color.
		/// </summary>
		// Token: 0x0400056D RID: 1389
		Color41,
		/// <summary>
		/// Represents the Color42 color.
		/// </summary>
		// Token: 0x0400056E RID: 1390
		Color42,
		/// <summary>
		/// Represents the Color43 color.
		/// </summary>
		// Token: 0x0400056F RID: 1391
		Color43,
		/// <summary>
		/// Represents the Color44 color.
		/// </summary>
		// Token: 0x04000570 RID: 1392
		Color44,
		/// <summary>
		/// Represents the Color45 color.
		/// </summary>
		// Token: 0x04000571 RID: 1393
		Color45,
		/// <summary>
		/// Represents the Color46 color.
		/// </summary>
		// Token: 0x04000572 RID: 1394
		Color46,
		/// <summary>
		/// Represents the Color47 color.
		/// </summary>
		// Token: 0x04000573 RID: 1395
		Color47,
		/// <summary>
		/// Represents the Color48 color.
		/// </summary>
		// Token: 0x04000574 RID: 1396
		Color48,
		/// <summary>
		/// Represents the Color49 color.
		/// </summary>
		// Token: 0x04000575 RID: 1397
		Color49,
		/// <summary>
		/// Represents the Color50 color.
		/// </summary>
		// Token: 0x04000576 RID: 1398
		Color50,
		/// <summary>
		/// Represents the Color51 color.
		/// </summary>
		// Token: 0x04000577 RID: 1399
		Color51,
		/// <summary>
		/// Represents the Color52 color.
		/// </summary>
		// Token: 0x04000578 RID: 1400
		Color52,
		/// <summary>
		/// Represents the Color53 color.
		/// </summary>
		// Token: 0x04000579 RID: 1401
		Color53,
		/// <summary>
		/// Represents the Color54 color.
		/// </summary>
		// Token: 0x0400057A RID: 1402
		Color54,
		/// <summary>
		/// Represents the Color55 color.
		/// </summary>
		// Token: 0x0400057B RID: 1403
		Color55,
		/// <summary>
		/// Represents the Color56 color.
		/// </summary>
		// Token: 0x0400057C RID: 1404
		Color56
	}
}

using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x02000132 RID: 306
	public interface ImgData
	{
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060009A9 RID: 2473
		int TileWidth { get; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060009AA RID: 2474
		int TileHeight { get; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060009AB RID: 2475
		int NomTileWidth { get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060009AC RID: 2476
		int NomTileHeight { get; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060009AD RID: 2477
		int ImgWidth { get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060009AE RID: 2478
		int ImgHeight { get; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060009AF RID: 2479
		int NumComps { get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060009B0 RID: 2480
		int TileIdx { get; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060009B1 RID: 2481
		int TilePartULX { get; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060009B2 RID: 2482
		int TilePartULY { get; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060009B3 RID: 2483
		int ImgULX { get; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060009B4 RID: 2484
		int ImgULY { get; }

		// Token: 0x060009B5 RID: 2485
		int getCompSubsX(int c);

		// Token: 0x060009B6 RID: 2486
		int getCompSubsY(int c);

		// Token: 0x060009B7 RID: 2487
		int getTileCompWidth(int t, int c);

		// Token: 0x060009B8 RID: 2488
		int getTileCompHeight(int t, int c);

		// Token: 0x060009B9 RID: 2489
		int getCompImgWidth(int c);

		// Token: 0x060009BA RID: 2490
		int getCompImgHeight(int c);

		// Token: 0x060009BB RID: 2491
		int getNomRangeBits(int c);

		// Token: 0x060009BC RID: 2492
		void setTile(int x, int y);

		// Token: 0x060009BD RID: 2493
		void nextTile();

		// Token: 0x060009BE RID: 2494
		Coord getTile(Coord co);

		// Token: 0x060009BF RID: 2495
		int getCompULX(int c);

		// Token: 0x060009C0 RID: 2496
		int getCompULY(int c);

		// Token: 0x060009C1 RID: 2497
		Coord getNumTiles(Coord co);

		// Token: 0x060009C2 RID: 2498
		int getNumTiles();
	}
}

using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E4F RID: 3663
	public interface MultiResImgData
	{
		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06006C9B RID: 27803
		int NomTileWidth { get; }

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06006C9C RID: 27804
		int NomTileHeight { get; }

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06006C9D RID: 27805
		int NumComps { get; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06006C9E RID: 27806
		int TileIdx { get; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06006C9F RID: 27807
		int TilePartULX { get; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06006CA0 RID: 27808
		int TilePartULY { get; }

		// Token: 0x06006CA1 RID: 27809
		int getTileWidth(int rl);

		// Token: 0x06006CA2 RID: 27810
		int getTileHeight(int rl);

		// Token: 0x06006CA3 RID: 27811
		int getImgWidth(int rl);

		// Token: 0x06006CA4 RID: 27812
		int getImgHeight(int rl);

		// Token: 0x06006CA5 RID: 27813
		int getCompSubsX(int c);

		// Token: 0x06006CA6 RID: 27814
		int getCompSubsY(int c);

		// Token: 0x06006CA7 RID: 27815
		int getTileCompWidth(int t, int c, int rl);

		// Token: 0x06006CA8 RID: 27816
		int getTileCompHeight(int t, int c, int rl);

		// Token: 0x06006CA9 RID: 27817
		int getCompImgWidth(int c, int rl);

		// Token: 0x06006CAA RID: 27818
		int getCompImgHeight(int n, int rl);

		// Token: 0x06006CAB RID: 27819
		void setTile(int x, int y);

		// Token: 0x06006CAC RID: 27820
		void nextTile();

		// Token: 0x06006CAD RID: 27821
		Coord getTile(Coord co);

		// Token: 0x06006CAE RID: 27822
		int getResULX(int c, int rl);

		// Token: 0x06006CAF RID: 27823
		int getResULY(int c, int rl);

		// Token: 0x06006CB0 RID: 27824
		int getImgULX(int rl);

		// Token: 0x06006CB1 RID: 27825
		int getImgULY(int rl);

		// Token: 0x06006CB2 RID: 27826
		Coord getNumTiles(Coord co);

		// Token: 0x06006CB3 RID: 27827
		int getNumTiles();

		// Token: 0x06006CB4 RID: 27828
		SubbandSyn getSynSubbandTree(int t, int c);
	}
}

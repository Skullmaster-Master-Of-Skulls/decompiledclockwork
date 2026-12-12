using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000D1E RID: 3358
	public abstract class MultiResImgDataAdapter : MultiResImgData
	{
		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060065A9 RID: 26025 RVA: 0x0050E35C File Offset: 0x0050D35C
		public virtual int NomTileWidth
		{
			get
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
				return this.mressrc.NomTileWidth;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060065AA RID: 26026 RVA: 0x0050E3A4 File Offset: 0x0050D3A4
		public virtual int NomTileHeight
		{
			get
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
				return this.mressrc.NomTileHeight;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060065AB RID: 26027 RVA: 0x0050E3EC File Offset: 0x0050D3EC
		public virtual int NumComps
		{
			get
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
				return this.mressrc.NumComps;
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060065AC RID: 26028 RVA: 0x0050E434 File Offset: 0x0050D434
		public virtual int TileIdx
		{
			get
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
				return this.mressrc.TileIdx;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060065AD RID: 26029 RVA: 0x0050E47C File Offset: 0x0050D47C
		public virtual int TilePartULX
		{
			get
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
				return this.mressrc.TilePartULX;
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060065AE RID: 26030 RVA: 0x0050E4C4 File Offset: 0x0050D4C4
		public virtual int TilePartULY
		{
			get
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
				return this.mressrc.TilePartULY;
			}
		}

		// Token: 0x060065AF RID: 26031 RVA: 0x0050E50C File Offset: 0x0050D50C
		protected internal MultiResImgDataAdapter(MultiResImgData src)
		{
			this.mressrc = src;
		}

		// Token: 0x060065B0 RID: 26032 RVA: 0x0050E528 File Offset: 0x0050D528
		public virtual int getTileWidth(int rl)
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
			return this.mressrc.getTileWidth(rl);
		}

		// Token: 0x060065B1 RID: 26033 RVA: 0x0050E570 File Offset: 0x0050D570
		public virtual int getTileHeight(int rl)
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
			return this.mressrc.getTileHeight(rl);
		}

		// Token: 0x060065B2 RID: 26034 RVA: 0x0050E5B8 File Offset: 0x0050D5B8
		public virtual int getImgWidth(int rl)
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
			return this.mressrc.getImgWidth(rl);
		}

		// Token: 0x060065B3 RID: 26035 RVA: 0x0050E600 File Offset: 0x0050D600
		public virtual int getImgHeight(int rl)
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
			return this.mressrc.getImgHeight(rl);
		}

		// Token: 0x060065B4 RID: 26036 RVA: 0x0050E648 File Offset: 0x0050D648
		public virtual int getCompSubsX(int c)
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
			return this.mressrc.getCompSubsX(c);
		}

		// Token: 0x060065B5 RID: 26037 RVA: 0x0050E690 File Offset: 0x0050D690
		public virtual int getCompSubsY(int c)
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
			return this.mressrc.getCompSubsY(c);
		}

		// Token: 0x060065B6 RID: 26038 RVA: 0x0050E6D8 File Offset: 0x0050D6D8
		public virtual int getTileCompWidth(int t, int c, int rl)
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
			return this.mressrc.getTileCompWidth(t, c, rl);
		}

		// Token: 0x060065B7 RID: 26039 RVA: 0x0050E724 File Offset: 0x0050D724
		public virtual int getTileCompHeight(int t, int c, int rl)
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
			return this.mressrc.getTileCompHeight(t, c, rl);
		}

		// Token: 0x060065B8 RID: 26040 RVA: 0x0050E770 File Offset: 0x0050D770
		public virtual int getCompImgWidth(int c, int rl)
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
			return this.mressrc.getCompImgWidth(c, rl);
		}

		// Token: 0x060065B9 RID: 26041 RVA: 0x0050E7B8 File Offset: 0x0050D7B8
		public virtual int getCompImgHeight(int c, int rl)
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
			return this.mressrc.getCompImgHeight(c, rl);
		}

		// Token: 0x060065BA RID: 26042 RVA: 0x0050E800 File Offset: 0x0050D800
		public virtual void setTile(int x, int y)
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
			this.mressrc.setTile(x, y);
			this.tIdx = this.TileIdx;
		}

		// Token: 0x060065BB RID: 26043 RVA: 0x0050E854 File Offset: 0x0050D854
		public virtual void nextTile()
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
			this.mressrc.nextTile();
			this.tIdx = this.TileIdx;
		}

		// Token: 0x060065BC RID: 26044 RVA: 0x0050E8A8 File Offset: 0x0050D8A8
		public virtual Coord getTile(Coord co)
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
			return this.mressrc.getTile(co);
		}

		// Token: 0x060065BD RID: 26045 RVA: 0x0050E8F0 File Offset: 0x0050D8F0
		public virtual int getResULX(int c, int rl)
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
			return this.mressrc.getResULX(c, rl);
		}

		// Token: 0x060065BE RID: 26046 RVA: 0x0050E938 File Offset: 0x0050D938
		public virtual int getResULY(int c, int rl)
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
			return this.mressrc.getResULY(c, rl);
		}

		// Token: 0x060065BF RID: 26047 RVA: 0x0050E980 File Offset: 0x0050D980
		public virtual int getImgULX(int rl)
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
			return this.mressrc.getImgULX(rl);
		}

		// Token: 0x060065C0 RID: 26048 RVA: 0x0050E9C8 File Offset: 0x0050D9C8
		public virtual int getImgULY(int rl)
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
			return this.mressrc.getImgULY(rl);
		}

		// Token: 0x060065C1 RID: 26049 RVA: 0x0050EA10 File Offset: 0x0050DA10
		public virtual Coord getNumTiles(Coord co)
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
			return this.mressrc.getNumTiles(co);
		}

		// Token: 0x060065C2 RID: 26050 RVA: 0x0050EA58 File Offset: 0x0050DA58
		public virtual int getNumTiles()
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
			return this.mressrc.getNumTiles();
		}

		// Token: 0x060065C3 RID: 26051
		public abstract SubbandSyn getSynSubbandTree(int param1, int param2);

		// Token: 0x04004BB3 RID: 19379
		private bool \u2460\u00A9\u0097\u009B;

		// Token: 0x04004BB4 RID: 19380
		private byte \u2609\u00AC\u008D\u009A;

		// Token: 0x04004BB5 RID: 19381
		private float \u2609\u0089\u0088\u00B0;

		// Token: 0x04004BB6 RID: 19382
		private float \u2593\u00A0\u00A8\u008F;

		// Token: 0x04004BB7 RID: 19383
		protected internal int tIdx;

		// Token: 0x04004BB8 RID: 19384
		private byte[] \u25D8\u009C\u00AB\u00A3;

		// Token: 0x04004BB9 RID: 19385
		protected internal MultiResImgData mressrc;
	}
}

using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x0200003A RID: 58
	public abstract class ImgDataAdapter : ImgData
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0006A530 File Offset: 0x00069530
		public virtual int TileWidth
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
				return this.imgdatasrc.TileWidth;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0006A578 File Offset: 0x00069578
		public virtual int TileHeight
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
				return this.imgdatasrc.TileHeight;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0006A5C0 File Offset: 0x000695C0
		public virtual int NomTileWidth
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
				return this.imgdatasrc.NomTileWidth;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0006A608 File Offset: 0x00069608
		public virtual int NomTileHeight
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
				return this.imgdatasrc.NomTileHeight;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001EE RID: 494 RVA: 0x0006A650 File Offset: 0x00069650
		public virtual int ImgWidth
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
				return this.imgdatasrc.ImgWidth;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0006A698 File Offset: 0x00069698
		public virtual int ImgHeight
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
				return this.imgdatasrc.ImgHeight;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0006A6E0 File Offset: 0x000696E0
		public virtual int NumComps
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
				return this.imgdatasrc.NumComps;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0006A728 File Offset: 0x00069728
		public virtual int TileIdx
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
				return this.imgdatasrc.TileIdx;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0006A770 File Offset: 0x00069770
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
				return this.imgdatasrc.TilePartULX;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0006A7B8 File Offset: 0x000697B8
		public virtual int TilePartULY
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
				return this.imgdatasrc.TilePartULY;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0006A800 File Offset: 0x00069800
		public virtual int ImgULX
		{
			get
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
				return this.imgdatasrc.ImgULX;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0006A848 File Offset: 0x00069848
		public virtual int ImgULY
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
				return this.imgdatasrc.ImgULY;
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0006A890 File Offset: 0x00069890
		protected internal ImgDataAdapter(ImgData src)
		{
			this.imgdatasrc = src;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0006A8AC File Offset: 0x000698AC
		public virtual int getCompSubsX(int c)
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
			return this.imgdatasrc.getCompSubsX(c);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0006A8F4 File Offset: 0x000698F4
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
			return this.imgdatasrc.getCompSubsY(c);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0006A93C File Offset: 0x0006993C
		public virtual int getTileCompWidth(int t, int c)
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
			return this.imgdatasrc.getTileCompWidth(t, c);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0006A984 File Offset: 0x00069984
		public virtual int getTileCompHeight(int t, int c)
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
			return this.imgdatasrc.getTileCompHeight(t, c);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0006A9CC File Offset: 0x000699CC
		public virtual int getCompImgWidth(int c)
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
			return this.imgdatasrc.getCompImgWidth(c);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0006AA14 File Offset: 0x00069A14
		public virtual int getCompImgHeight(int c)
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
			return this.imgdatasrc.getCompImgHeight(c);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0006AA5C File Offset: 0x00069A5C
		public virtual int getNomRangeBits(int c)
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
			return this.imgdatasrc.getNomRangeBits(c);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0006AAA4 File Offset: 0x00069AA4
		public virtual void setTile(int x, int y)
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
			this.imgdatasrc.setTile(x, y);
			this.tIdx = this.TileIdx;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0006AAF8 File Offset: 0x00069AF8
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
			this.imgdatasrc.nextTile();
			this.tIdx = this.TileIdx;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0006AB4C File Offset: 0x00069B4C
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
			return this.imgdatasrc.getTile(co);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0006AB94 File Offset: 0x00069B94
		public virtual int getCompULX(int c)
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
			return this.imgdatasrc.getCompULX(c);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0006ABDC File Offset: 0x00069BDC
		public virtual int getCompULY(int c)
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
			return this.imgdatasrc.getCompULY(c);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0006AC24 File Offset: 0x00069C24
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
			return this.imgdatasrc.getNumTiles(co);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0006AC6C File Offset: 0x00069C6C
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
			return this.imgdatasrc.getNumTiles();
		}

		// Token: 0x04000241 RID: 577
		protected internal int tIdx;

		// Token: 0x04000242 RID: 578
		private int[] \u25D9\u00B0ª\u008B;

		// Token: 0x04000243 RID: 579
		protected internal ImgData imgdatasrc;
	}
}

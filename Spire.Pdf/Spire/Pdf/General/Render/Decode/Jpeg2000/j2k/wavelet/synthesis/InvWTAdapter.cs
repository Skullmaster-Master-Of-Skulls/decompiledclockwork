using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E53 RID: 3667
	public abstract class InvWTAdapter : InvWT
	{
		// Token: 0x170009AA RID: 2474
		// (set) Token: 0x06006CC2 RID: 27842 RVA: 0x005861F0 File Offset: 0x005851F0
		public virtual int ImgResLevel
		{
			set
			{
				int num = 13;
				if (value < 0)
				{
					for (;;)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0037;
						}
					}
					IL_0037:
					if (false)
					{
					}
					throw new ArgumentException(PdfNamedAction.b("\ud98a\ue88cﲎﺐﾒ\ue094\ue396\uf098\uf49a\uf39c뾞춠욢펤슦얨讪쒬솮햰횲춴鞶\udab8\udaba펼톾껀럂\ue5c4ꗆ곈\uebcaꏌ\uaace뛐닒ꇔ뻖꿘뻚\uf3dc", num));
				}
				this.reslvl = value;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06006CC3 RID: 27843 RVA: 0x00586258 File Offset: 0x00585258
		public virtual int TileWidth
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num;
					for (;;)
					{
						IL_004F:
						int tileIdx = this.TileIdx;
						num = 10000;
						int numComps = this.mressrc.NumComps;
						int num2 = 0;
						if (true)
						{
						}
						int num3 = 1;
						for (;;)
						{
							int resLvl;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								switch (num3)
								{
								case 0:
									goto IL_008F;
								case 1:
									goto IL_00D1;
								case 2:
									if (resLvl < num)
									{
										num3 = 0;
										continue;
									}
									goto IL_007E;
								case 3:
									if (num2 >= numComps)
									{
										num3 = 4;
										continue;
									}
									resLvl = this.mressrc.getSynSubbandTree(tileIdx, num2).resLvl;
									num3 = 2;
									continue;
								case 4:
									goto IL_00EE;
								case 5:
									goto IL_007E;
								case 6:
									goto IL_00D1;
								}
								goto IL_004F;
								IL_007E:
								num2++;
								num3 = 6;
								continue;
								IL_00D1:
								num3 = 3;
								continue;
							}
							IL_008F:
							num = resLvl;
							num3 = 5;
						}
					}
					IL_00EE:
					return this.mressrc.getTileWidth(num);
				}
				}
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06006CC4 RID: 27844 RVA: 0x0058636C File Offset: 0x0058536C
		public virtual int TileHeight
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num;
					for (;;)
					{
						IL_004F:
						int tileIdx = this.TileIdx;
						num = 10000;
						int numComps = this.mressrc.NumComps;
						int num2 = 0;
						int num3 = 5;
						for (;;)
						{
							int resLvl;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								switch (num3)
								{
								case 0:
									goto IL_0087;
								case 1:
									goto IL_0076;
								case 2:
									if (resLvl < num)
									{
										num3 = 0;
										continue;
									}
									goto IL_0076;
								case 3:
									goto IL_00EE;
								case 4:
									if (num2 >= numComps)
									{
										num3 = 3;
										continue;
									}
									resLvl = this.mressrc.getSynSubbandTree(tileIdx, num2).resLvl;
									num3 = 2;
									continue;
								case 5:
									goto IL_00C9;
								case 6:
									goto IL_00C9;
								}
								goto IL_004F;
								IL_0076:
								num2++;
								num3 = 6;
								continue;
								IL_00C9:
								if (true)
								{
								}
								num3 = 4;
								continue;
							}
							IL_0087:
							num = resLvl;
							num3 = 1;
						}
					}
					IL_00EE:
					return this.mressrc.getTileHeight(num);
				}
				}
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06006CC5 RID: 27845 RVA: 0x00586480 File Offset: 0x00585480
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
				return this.mressrc.NomTileWidth;
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06006CC6 RID: 27846 RVA: 0x005864C8 File Offset: 0x005854C8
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

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06006CC7 RID: 27847 RVA: 0x00586510 File Offset: 0x00585510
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
				return this.mressrc.getImgWidth(this.reslvl);
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06006CC8 RID: 27848 RVA: 0x0058655C File Offset: 0x0058555C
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
				return this.mressrc.getImgHeight(this.reslvl);
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06006CC9 RID: 27849 RVA: 0x005865A8 File Offset: 0x005855A8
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
				return this.mressrc.NumComps;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06006CCA RID: 27850 RVA: 0x005865F0 File Offset: 0x005855F0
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
				return this.mressrc.TileIdx;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06006CCB RID: 27851 RVA: 0x00586638 File Offset: 0x00585638
		public virtual int ImgULX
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
				return this.mressrc.getImgULX(this.reslvl);
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06006CCC RID: 27852 RVA: 0x00586684 File Offset: 0x00585684
		public virtual int ImgULY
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
				return this.mressrc.getImgULY(this.reslvl);
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06006CCD RID: 27853 RVA: 0x005866D0 File Offset: 0x005856D0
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

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06006CCE RID: 27854 RVA: 0x00586718 File Offset: 0x00585718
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

		// Token: 0x06006CCF RID: 27855 RVA: 0x00586760 File Offset: 0x00585760
		protected internal InvWTAdapter(MultiResImgData src, DecoderSpecs decSpec)
		{
			this.mressrc = src;
			this.decSpec = decSpec;
			this.maxImgRes = decSpec.dls.Min;
		}

		// Token: 0x06006CD0 RID: 27856 RVA: 0x00586794 File Offset: 0x00585794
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
			return this.mressrc.getCompSubsX(c);
		}

		// Token: 0x06006CD1 RID: 27857 RVA: 0x005867DC File Offset: 0x005857DC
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

		// Token: 0x06006CD2 RID: 27858 RVA: 0x00586824 File Offset: 0x00585824
		public virtual int getTileCompWidth(int t, int c)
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
			int resLvl = this.mressrc.getSynSubbandTree(t, c).resLvl;
			return this.mressrc.getTileCompWidth(t, c, resLvl);
		}

		// Token: 0x06006CD3 RID: 27859 RVA: 0x00586880 File Offset: 0x00585880
		public virtual int getTileCompHeight(int t, int c)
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
			int resLvl = this.mressrc.getSynSubbandTree(t, c).resLvl;
			return this.mressrc.getTileCompHeight(t, c, resLvl);
		}

		// Token: 0x06006CD4 RID: 27860 RVA: 0x005868DC File Offset: 0x005858DC
		public virtual int getCompImgWidth(int c)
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
			int minInComp = this.decSpec.dls.getMinInComp(c);
			return this.mressrc.getCompImgWidth(c, minInComp);
		}

		// Token: 0x06006CD5 RID: 27861 RVA: 0x00586938 File Offset: 0x00585938
		public virtual int getCompImgHeight(int c)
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
			int minInComp = this.decSpec.dls.getMinInComp(c);
			return this.mressrc.getCompImgHeight(c, minInComp);
		}

		// Token: 0x06006CD6 RID: 27862 RVA: 0x00586994 File Offset: 0x00585994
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
			this.mressrc.setTile(x, y);
		}

		// Token: 0x06006CD7 RID: 27863 RVA: 0x005869DC File Offset: 0x005859DC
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
		}

		// Token: 0x06006CD8 RID: 27864 RVA: 0x00586A24 File Offset: 0x00585A24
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

		// Token: 0x06006CD9 RID: 27865 RVA: 0x00586A6C File Offset: 0x00585A6C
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
			int tileIdx = this.TileIdx;
			int resLvl = this.mressrc.getSynSubbandTree(tileIdx, c).resLvl;
			return this.mressrc.getResULX(c, resLvl);
		}

		// Token: 0x06006CDA RID: 27866 RVA: 0x00586AD0 File Offset: 0x00585AD0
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
			int tileIdx = this.TileIdx;
			int resLvl = this.mressrc.getSynSubbandTree(tileIdx, c).resLvl;
			return this.mressrc.getResULY(c, resLvl);
		}

		// Token: 0x06006CDB RID: 27867 RVA: 0x00586B34 File Offset: 0x00585B34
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

		// Token: 0x06006CDC RID: 27868 RVA: 0x00586B7C File Offset: 0x00585B7C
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

		// Token: 0x06006CDD RID: 27869 RVA: 0x00586BC4 File Offset: 0x00585BC4
		public virtual SubbandSyn getSynSubbandTree(int t, int c)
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
			return this.mressrc.getSynSubbandTree(t, c);
		}

		// Token: 0x06006CDE RID: 27870
		public abstract bool isReversible(int param1, int param2);

		// Token: 0x06006CDF RID: 27871
		public abstract int getNomRangeBits(int param1);

		// Token: 0x06006CE0 RID: 27872
		public abstract int getImplementationType(int param1);

		// Token: 0x04005789 RID: 22409
		private float \u25D8\u00A0\u00A2\u00A6;

		// Token: 0x0400578A RID: 22410
		protected internal DecoderSpecs decSpec;

		// Token: 0x0400578B RID: 22411
		protected internal MultiResImgData mressrc;

		// Token: 0x0400578C RID: 22412
		protected internal int reslvl;

		// Token: 0x0400578D RID: 22413
		private byte[] \u25D8ª\u0092\u0087;

		// Token: 0x0400578E RID: 22414
		protected internal int maxImgRes;
	}
}

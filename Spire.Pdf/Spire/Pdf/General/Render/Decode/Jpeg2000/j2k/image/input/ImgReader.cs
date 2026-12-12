using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.input
{
	// Token: 0x02000F5B RID: 3931
	public abstract class ImgReader : BlkImgDataSrc
	{
		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06007495 RID: 29845 RVA: 0x005E5378 File Offset: 0x005E4378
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
				return this.w;
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06007496 RID: 29846 RVA: 0x005E53BC File Offset: 0x005E43BC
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
				return this.h;
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06007497 RID: 29847 RVA: 0x005E5400 File Offset: 0x005E4400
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
				return this.w;
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06007498 RID: 29848 RVA: 0x005E5444 File Offset: 0x005E4444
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
				return this.h;
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06007499 RID: 29849 RVA: 0x005E5488 File Offset: 0x005E4488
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
				return this.w;
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x0600749A RID: 29850 RVA: 0x005E54CC File Offset: 0x005E44CC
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
				return this.h;
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x0600749B RID: 29851 RVA: 0x005E5510 File Offset: 0x005E4510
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
				return this.nc;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x0600749C RID: 29852 RVA: 0x005E5554 File Offset: 0x005E4554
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
				return 0;
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x0600749D RID: 29853 RVA: 0x005E5590 File Offset: 0x005E4590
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
				return 0;
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x0600749E RID: 29854 RVA: 0x005E55CC File Offset: 0x005E45CC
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
				return 0;
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x0600749F RID: 29855 RVA: 0x005E5608 File Offset: 0x005E4608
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
				return 0;
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x060074A0 RID: 29856 RVA: 0x005E5644 File Offset: 0x005E4644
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
				return 0;
			}
		}

		// Token: 0x060074A1 RID: 29857
		public abstract void close();

		// Token: 0x060074A2 RID: 29858 RVA: 0x005E5680 File Offset: 0x005E4680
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
			return 1;
		}

		// Token: 0x060074A3 RID: 29859 RVA: 0x005E56BC File Offset: 0x005E46BC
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
			return 1;
		}

		// Token: 0x060074A4 RID: 29860 RVA: 0x005E56F8 File Offset: 0x005E46F8
		public virtual int getTileCompWidth(int t, int c)
		{
			int num = 13;
			while (t == 0)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				return this.w;
			}
			throw new ApplicationException(PdfNamedAction.b("쪊ﺌ\ue48e\uf890ﶒ\uf294랖\uf898뮚\ue99c\uf69e춠욢袤쒦욨욪\uddac삮\udfb0횲\udbb4쎶馸첺풼\udbbe뗀ꯂ\ue5c4ꇆꛈ맊\uedcc껎\uf1d0\ua7d2볔믖볘ﯚ드뇞藠蛢鷤쟦軨駪裬軮藰雲蟴ퟶ跸鏺鳼釾℀㌂┄瀆愈渊缌樎瀐怒㔔挖焘縚漜稞Ġ䨢嘤ܦ䘨䔪䄬嘮ᄰ尲嬴制\u1938伺吼匾⑀", num));
		}

		// Token: 0x060074A5 RID: 29861 RVA: 0x005E575C File Offset: 0x005E475C
		public virtual int getTileCompHeight(int t, int c)
		{
			int num = 16;
			for (;;)
			{
				if (true)
				{
				}
				if (t != 0)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_2;
			}
			throw new ApplicationException(PdfNamedAction.b("쾍\ue38f撚ﶓ\uf895ﾗ몙ﶛ뺝풟쮡좣쎥薧즩쎫쎭삯\uddb1\udab3펵횷캹鲻즽\ua9bfꛁ냃껅\ue8c7곉ꏋ볍\uf0cf돑\uf4d3ꋕ뇗뛙맛ﻝ觟賡胣菥郧쫩诫鳭闯鏱胳鏵諷\udaf9裻雽懿氁␃㘅⠇紉搋欍戏眑甓攕㠗渙琛笝刟䜡У伥嬧\u0a29䌫䀭尯䬱ᐳ夵嘷弹᰻䨽⤿⹁⅃", num));
			Block_2:
			if (false)
			{
			}
			return this.h;
		}

		// Token: 0x060074A6 RID: 29862 RVA: 0x005E57C0 File Offset: 0x005E47C0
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
			return this.w;
		}

		// Token: 0x060074A7 RID: 29863 RVA: 0x005E5804 File Offset: 0x005E4804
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
			return this.h;
		}

		// Token: 0x060074A8 RID: 29864 RVA: 0x005E5848 File Offset: 0x005E4848
		public virtual void setTile(int x, int y)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (y != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006E;
				case 3:
					goto IL_006C;
				}
				IL_002A:
				if (x != 0)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				goto IL_002A;
			}
			IL_0053:
			throw new ArgumentException();
			IL_006C:
			goto IL_0053;
			IL_006E:
			if (true)
			{
			}
		}

		// Token: 0x060074A9 RID: 29865 RVA: 0x005E58CC File Offset: 0x005E48CC
		public virtual void nextTile()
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
			throw new NoNextElementException();
		}

		// Token: 0x060074AA RID: 29866 RVA: 0x005E590C File Offset: 0x005E490C
		public virtual Coord getTile(Coord co)
		{
			while (co == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return new Coord(0, 0);
				}
			}
			co.x = 0;
			co.y = 0;
			return co;
		}

		// Token: 0x060074AB RID: 29867 RVA: 0x005E5964 File Offset: 0x005E4964
		public virtual int getCompULX(int c)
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
			return 0;
		}

		// Token: 0x060074AC RID: 29868 RVA: 0x005E59A0 File Offset: 0x005E49A0
		public virtual int getCompULY(int c)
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
			return 0;
		}

		// Token: 0x060074AD RID: 29869 RVA: 0x005E59DC File Offset: 0x005E49DC
		public virtual Coord getNumTiles(Coord co)
		{
			while (co == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return new Coord(1, 1);
				}
			}
			co.x = 1;
			co.y = 1;
			return co;
		}

		// Token: 0x060074AE RID: 29870 RVA: 0x005E5A34 File Offset: 0x005E4A34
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
			return 1;
		}

		// Token: 0x060074AF RID: 29871
		public abstract bool isOrigSigned(int c);

		// Token: 0x060074B0 RID: 29872
		public abstract int getFixedPoint(int param1);

		// Token: 0x060074B1 RID: 29873
		public abstract DataBlk getInternCompData(DataBlk param1, int param2);

		// Token: 0x060074B2 RID: 29874
		public abstract int getNomRangeBits(int param1);

		// Token: 0x060074B3 RID: 29875
		public abstract DataBlk getCompData(DataBlk param1, int param2);

		// Token: 0x04006040 RID: 24640
		private float \u2609\u009E\u008F\u00AD;

		// Token: 0x04006041 RID: 24641
		protected internal int w;

		// Token: 0x04006042 RID: 24642
		protected internal int h;

		// Token: 0x04006043 RID: 24643
		private byte \u2460\u0090\u0084\u009F;

		// Token: 0x04006044 RID: 24644
		protected internal int nc;
	}
}

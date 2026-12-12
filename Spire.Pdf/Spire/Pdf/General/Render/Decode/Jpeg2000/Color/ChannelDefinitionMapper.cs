using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color
{
	// Token: 0x02000F6E RID: 3950
	public class ChannelDefinitionMapper : ColorSpaceMapper
	{
		// Token: 0x06007525 RID: 29989 RVA: 0x005ED3D0 File Offset: 0x005EC3D0
		public new static BlkImgDataSrc createInstance(BlkImgDataSrc src, ColorSpace csMap)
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
			return new ChannelDefinitionMapper(src, csMap);
		}

		// Token: 0x06007526 RID: 29990 RVA: 0x005ED414 File Offset: 0x005EC414
		protected internal ChannelDefinitionMapper(BlkImgDataSrc src, ColorSpace csMap)
			: base(src, csMap)
		{
		}

		// Token: 0x06007527 RID: 29991 RVA: 0x005ED42C File Offset: 0x005EC42C
		public override DataBlk getCompData(DataBlk out_Renamed, int c)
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
			return this.src.getCompData(out_Renamed, this.csMap.getChannelDefinition(c));
		}

		// Token: 0x06007528 RID: 29992 RVA: 0x005ED480 File Offset: 0x005EC480
		public override DataBlk getInternCompData(DataBlk out_Renamed, int c)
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
			return this.src.getInternCompData(out_Renamed, this.csMap.getChannelDefinition(c));
		}

		// Token: 0x06007529 RID: 29993 RVA: 0x005ED4D4 File Offset: 0x005EC4D4
		public override int getFixedPoint(int c)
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
			return this.src.getFixedPoint(this.csMap.getChannelDefinition(c));
		}

		// Token: 0x0600752A RID: 29994 RVA: 0x005ED528 File Offset: 0x005EC528
		public override int getNomRangeBits(int c)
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
			return this.src.getNomRangeBits(this.csMap.getChannelDefinition(c));
		}

		// Token: 0x0600752B RID: 29995 RVA: 0x005ED57C File Offset: 0x005EC57C
		public override int getCompImgHeight(int c)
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
			return this.src.getCompImgHeight(this.csMap.getChannelDefinition(c));
		}

		// Token: 0x0600752C RID: 29996 RVA: 0x005ED5D0 File Offset: 0x005EC5D0
		public override int getCompImgWidth(int c)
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
			return this.src.getCompImgWidth(this.csMap.getChannelDefinition(c));
		}

		// Token: 0x0600752D RID: 29997 RVA: 0x005ED624 File Offset: 0x005EC624
		public override int getCompSubsX(int c)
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
			return this.src.getCompSubsX(this.csMap.getChannelDefinition(c));
		}

		// Token: 0x0600752E RID: 29998 RVA: 0x005ED678 File Offset: 0x005EC678
		public override int getCompSubsY(int c)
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
			return this.src.getCompSubsY(this.csMap.getChannelDefinition(c));
		}

		// Token: 0x0600752F RID: 29999 RVA: 0x005ED6CC File Offset: 0x005EC6CC
		public override int getCompULX(int c)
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
			return this.src.getCompULX(this.csMap.getChannelDefinition(c));
		}

		// Token: 0x06007530 RID: 30000 RVA: 0x005ED720 File Offset: 0x005EC720
		public override int getCompULY(int c)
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
			return this.src.getCompULY(this.csMap.getChannelDefinition(c));
		}

		// Token: 0x06007531 RID: 30001 RVA: 0x005ED774 File Offset: 0x005EC774
		public override int getTileCompHeight(int t, int c)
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
			return this.src.getTileCompHeight(t, this.csMap.getChannelDefinition(c));
		}

		// Token: 0x06007532 RID: 30002 RVA: 0x005ED7C8 File Offset: 0x005EC7C8
		public override int getTileCompWidth(int t, int c)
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
			return this.src.getTileCompWidth(t, this.csMap.getChannelDefinition(c));
		}

		// Token: 0x06007533 RID: 30003 RVA: 0x005ED81C File Offset: 0x005EC81C
		public override string ToString()
		{
			int num = 11;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("튈좊\ue58c\uee8eﾐﶒ\uf094ﮖ\udd98ﺚﮜ\uf69e쾠쪢톤캦욨얪\ue0ac캮솰쎲킴얶馸햺\udebcힾꃀ귂ꯄꋆꗈ룊\uf0cc\uefce", num)).Append(this.ncomps);
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0054;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							goto IL_0054;
						}
						break;
					case 2:
						goto IL_006D;
					case 3:
						if (num2 >= this.ncomps)
						{
							num3 = 2;
							continue;
						}
						stringBuilder.Append(ColorSpaceMapper.eol).Append(PdfNamedAction.b("ꦈꮊ\uee8c\ue08eﲐ\ue392杖練ﲘ\uf59a\ue99c쒞", num)).Append(num2)
							.Append(PdfNamedAction.b("품ꮊ\ue08c\uee8e\ue190\ue392\uf094\uf396릘\uef9a\uf29c뾞슠쮢쒤즦잨캪솬\uf4ae", num))
							.Append(this.csMap.getChannelDefinition(num2))
							.Append(PdfNamedAction.b("품", num));
						num2++;
						num3 = 1;
						continue;
					}
					break;
					IL_0054:
					num3 = 3;
				}
			}
			IL_006D:
			return stringBuilder.Append(PdfNamedAction.b("품", num)).ToString();
		}
	}
}

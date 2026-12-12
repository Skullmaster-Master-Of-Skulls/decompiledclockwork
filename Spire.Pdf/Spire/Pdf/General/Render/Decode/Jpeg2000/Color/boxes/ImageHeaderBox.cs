using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color.boxes
{
	// Token: 0x02000D6C RID: 3436
	public sealed class ImageHeaderBox : JP2Box
	{
		// Token: 0x060066CC RID: 26316 RVA: 0x0053101C File Offset: 0x0053001C
		public ImageHeaderBox(RandomAccessIO in_Renamed, int boxStart)
			: base(in_Renamed, boxStart)
		{
			this.ᜀ();
		}

		// Token: 0x060066CD RID: 26317 RVA: 0x00531038 File Offset: 0x00530038
		public override string ToString()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("풎\ud890ﺒ\uf494\uf096ﲘ펚\uf89cﺞ얠욢\ud7a4\ue5a6욨펪趬", num)).Append(JP2Box.eol).Append(PdfNamedAction.b("꾎놐", num));
			stringBuilder.Append(PdfNamedAction.b("\ue78e\uf490朗\uf294ﾖ\ued98Ꚛ붜", num)).Append(Convert.ToString(this.ᜀ)).Append(PdfNamedAction.b("ꎎ놐", num));
			stringBuilder.Append(PdfNamedAction.b("\uf88e\uf890\uf792\ue194ﾖ꒘뮚", num)).Append(Convert.ToString(this.ᜁ)).Append(JP2Box.eol)
				.Append(PdfNamedAction.b("꾎놐", num));
			stringBuilder.Append(PdfNamedAction.b("\ue18e\uf290꺒떔", num)).Append(Convert.ToString(this.ᜂ)).Append(PdfNamedAction.b("ꎎ놐", num));
			stringBuilder.Append(PdfNamedAction.b("\ued8e\ue190\uf092ꢔ랖", num)).Append(Convert.ToString(this.ᜃ)).Append(PdfNamedAction.b("ꎎ놐", num));
			stringBuilder.Append(PdfNamedAction.b("\uec8e겐뎒", num)).Append(Convert.ToString(this.ᜄ)).Append(JP2Box.eol)
				.Append(PdfNamedAction.b("꾎놐", num));
			stringBuilder.Append(PdfNamedAction.b("\ue68eﲐ\uf292\uf294\uf296릘\uf89a\uf29c\uf39e캠톢횤\ud7a6좨좪좬辮\ud8b0삲閴", num)).Append(new StringBuilder(this.ᜅ ? PdfNamedAction.b("\ue48eﾐﲒ\ue294練", num) : PdfNamedAction.b("搜ﾐ\uf892ﮔ\uf896\uee98\uf59a", num)).ToString());
			stringBuilder.Append(PdfNamedAction.b("ꎎ놐\ue792ﶔ\uf296릘\uf29a\uf09cﺞ욠욢薤", num)).Append(new StringBuilder(this.ᜆ ? PdfNamedAction.b("\uec8eﺐﶒ\ue194\uf696\uf098\uf59a\uee9c뾞", num) : PdfNamedAction.b("\ueb8eﺐ\uf692\ue694랖\uf798\uf49a\ue99c뾞슠첢쮤펦좨슪쎬辮", num)).ToString()).Append(PdfNamedAction.b("\ue68eﾐ\ue792\uf094ﮖ\uf598ﺚﺜ\ueb9e풠슢즤螦\ud9a8\ud9aa슬\udfae풰솲솴캶", num))
				.Append(PdfNamedAction.b("튎", num));
			return stringBuilder.ToString();
		}

		// Token: 0x060066CE RID: 26318 RVA: 0x005312A4 File Offset: 0x005302A4
		internal void ᜀ()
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
			byte[] array = new byte[14];
			this.in_Renamed.seek(this.dataStart);
			this.in_Renamed.readFully(array, 0, 14);
			this.ᜀ = (long)ICCProfile.getInt(array, 0);
			this.ᜁ = (long)ICCProfile.getInt(array, 4);
			this.ᜂ = (int)ICCProfile.getShort(array, 8);
			this.ᜃ = (short)(array[10] & byte.MaxValue);
			this.ᜄ = (short)(array[11] & byte.MaxValue);
			this.ᜅ = array[12] == 0;
			this.ᜆ = array[13] == 1;
		}

		// Token: 0x060066CF RID: 26319 RVA: 0x0053137C File Offset: 0x0053037C
		static ImageHeaderBox()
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
			JP2Box.type = 69686472;
		}

		// Token: 0x04004EA0 RID: 20128
		private string \u25D8\u0093\u0092\u0092;

		// Token: 0x04004EA1 RID: 20129
		internal long ᜀ;

		// Token: 0x04004EA2 RID: 20130
		internal long ᜁ;

		// Token: 0x04004EA3 RID: 20131
		private float \u2593\u008E\u00AE\u008D;

		// Token: 0x04004EA4 RID: 20132
		internal int ᜂ;

		// Token: 0x04004EA5 RID: 20133
		internal short ᜃ;

		// Token: 0x04004EA6 RID: 20134
		internal short ᜄ;

		// Token: 0x04004EA7 RID: 20135
		internal bool ᜅ;

		// Token: 0x04004EA8 RID: 20136
		private string \u2609\u00A4ª\u008A;

		// Token: 0x04004EA9 RID: 20137
		private int \u25D8\u0083\u008B\u0091;

		// Token: 0x04004EAA RID: 20138
		internal bool ᜆ;
	}
}

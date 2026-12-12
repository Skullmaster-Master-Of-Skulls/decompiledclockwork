using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Lists
{
	/// <summary>
	/// Represents collection of list items.
	/// </summary>
	// Token: 0x0200011C RID: 284
	public class PdfListItemCollection : PdfCollection
	{
		/// <summary>
		/// Gets the PdfListItem from collection at the specified index.
		/// </summary>
		// Token: 0x170002CE RID: 718
		public PdfListItem this[int index]
		{
			get
			{
				int num = 10;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 2:
						goto IL_0092;
					case 3:
						if (index >= base.Count)
						{
							num2 = 2;
							continue;
						}
						goto IL_0094;
					}
					if (true)
					{
					}
					if (index < 0)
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
						num2 = 0;
						break;
					}
				}
				IL_005B:
				throw new IndexOutOfRangeException(PdfNamedAction.b("\udc87\ue289\ue98b꺍憐ﲑ\uf093\uf395\ue097몙\uef9b\uf69d쾟힡좣슥袧좩즫躭\udcafힱ잳억颷캹풻\udfbd꺿\ue2c1귃닅귇Ꟊ\uebcb뷍\uf0cf뇑믓ꏕ뛗껙ﳛ뇝鋟싡解觥髧迩쳫臭苯틱釳蟵跷鿹郻\udefd瓿洁␃㘅", num));
				IL_0092:
				goto IL_005B;
				IL_0094:
				return (PdfListItem)base.List[index];
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000950 RID: 2384 RVA: 0x000AEB20 File Offset: 0x000ADB20
		public PdfListItemCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="items">A string array that contains items separated by the new line character.</param>
		// Token: 0x06000951 RID: 2385 RVA: 0x000AEB34 File Offset: 0x000ADB34
		public PdfListItemCollection(string[] items)
		{
			int num = 19;
			this..ctor();
			if (items == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf890\ue792\uf094殺\uea98", num));
			}
			foreach (string text in items)
			{
				this.Add(text);
			}
		}

		/// <summary>
		/// Adds the specified item.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <returns>The item index in collection.</returns>
		// Token: 0x06000952 RID: 2386 RVA: 0x000AEB8C File Offset: 0x000ADB8C
		public int Add(PdfListItem item)
		{
			int num = 6;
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
				if (item == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\ued83\uf285\ued87\ue789", num));
				}
				break;
			}
			return base.List.Add(item);
		}

		/// <summary>
		/// Adds the specified item.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <param name="itemIndent">The item indent.</param>
		// Token: 0x06000953 RID: 2387 RVA: 0x000AEBF8 File Offset: 0x000ADBF8
		public int Add(PdfListItem item, float itemIndent)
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
			item.TextIndent = itemIndent;
			return this.Add(item);
		}

		/// <summary>
		/// Adds the item with a specified text.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <returns></returns>
		// Token: 0x06000954 RID: 2388 RVA: 0x000AEC44 File Offset: 0x000ADC44
		public PdfListItem Add(string text)
		{
			int num = 11;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (text == null)
				{
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("ﶈ\uee8a\uf58cﮎ", num));
				}
				break;
			}
			PdfListItem pdfListItem = new PdfListItem(text);
			base.List.Add(pdfListItem);
			return pdfListItem;
		}

		/// <summary>
		/// Adds the specified text.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="itemIndent">The item indent.</param>
		/// <returns>List item.</returns>
		// Token: 0x06000955 RID: 2389 RVA: 0x000AECB8 File Offset: 0x000ADCB8
		public PdfListItem Add(string text, float itemIndent)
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
			PdfListItem pdfListItem = this.Add(text);
			pdfListItem.TextIndent = itemIndent;
			return pdfListItem;
		}

		/// <summary>
		/// Adds the specified text.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="font">The font.</param>
		/// <returns>The item index in collection.</returns>
		// Token: 0x06000956 RID: 2390 RVA: 0x000AED04 File Offset: 0x000ADD04
		public PdfListItem Add(string text, PdfFontBase font)
		{
			int num = 16;
			for (;;)
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (font == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00A1;
					case 1:
						goto IL_006F;
					case 2:
						goto IL_0046;
					}
					if (text == null)
					{
						if (true)
						{
						}
						num2 = 2;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_006F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0085;
				}
			}
			IL_0046:
			throw new ArgumentNullException(PdfNamedAction.b("揄\uf58f\uea91\ue093", num));
			IL_0085:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue88dﾏﲑ\ue093", num));
			IL_00A1:
			PdfListItem pdfListItem = new PdfListItem(text, font);
			base.List.Add(pdfListItem);
			return pdfListItem;
		}

		/// <summary>
		/// Adds the specified text.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="font">The font.</param>
		/// <param name="itemIndent">The item indent.</param>
		/// <returns>List item.</returns>
		// Token: 0x06000957 RID: 2391 RVA: 0x000AEDC8 File Offset: 0x000ADDC8
		public PdfListItem Add(string text, PdfFontBase font, float itemIndent)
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
			PdfListItem pdfListItem = this.Add(text, font);
			pdfListItem.TextIndent = itemIndent;
			return pdfListItem;
		}

		/// <summary>
		/// Inserts item at the specified index.
		/// </summary>
		/// <param name="index">The specified index.</param>
		/// <param name="item">The item.</param>
		/// <returns>The item index </returns>
		// Token: 0x06000958 RID: 2392 RVA: 0x000AEE14 File Offset: 0x000ADE14
		public void Insert(int index, PdfListItem item)
		{
			int num = 1;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0078;
					case 1:
						if (index >= base.Count)
						{
							num2 = 3;
							continue;
						}
						num2 = 4;
						continue;
					case 2:
						num2 = 1;
						continue;
					case 3:
						goto IL_00C0;
					case 4:
						if (item == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00D6;
					}
					if (index < 0)
					{
						goto IL_0082;
					}
					num2 = 2;
				}
				IL_0078:
				if (true)
				{
				}
				break;
				IL_0082:
				throw new ArgumentException(PdfNamedAction.b("⭾\ue980\ue682ꖄ\uee86\ue788\uef8a\ue88c\uf78e놐\ue092ﶔ\uf896\uec98\uf79a列뾞쎠욢薤쮦첨\ud8aa\udeac辮얰\udbb2풴\ud9b6馸튺즼\udabe곀\ue4c2뛄\ue7c6\uaac8\ua4ca료ꇎꗐ\uf3d2뫔ꗖ律뛚닜귞蓠쏢諤闦짨軪鳬髮郰鿲헴菶雸\udbfa췼", num), PdfNamedAction.b("ᙾ\uef80\ue782\ue084ﾆ", num));
				IL_00C0:
				goto IL_0082;
				IL_00D6:
				base.List.Insert(index, item);
				return;
			}
			}
			throw new ArgumentNullException(PdfNamedAction.b("ᙾ\uf580\ue682\ue884", num));
		}

		/// <summary>
		/// Inserts the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="item">The item.</param>
		/// <param name="itemIndent">The item indent.</param>
		// Token: 0x06000959 RID: 2393 RVA: 0x000AEF04 File Offset: 0x000ADF04
		public void Insert(int index, PdfListItem item, float itemIndent)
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
			item.TextIndent = itemIndent;
			base.List.Insert(index, item);
		}

		/// <summary>
		/// Removes the specified item from the list.
		/// </summary>
		/// <param name="item">The specified item.</param>
		// Token: 0x0600095A RID: 2394 RVA: 0x000AEF54 File Offset: 0x000ADF54
		public void Remove(PdfListItem item)
		{
			int num = 8;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0094;
					default:
						goto IL_0056;
					}
					break;
				case 1:
					goto IL_003E;
				case 2:
					if (!base.List.Contains(item))
					{
						goto IL_0094;
					}
					goto IL_00BD;
				}
				if (item == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 2;
				continue;
				IL_0094:
				if (true)
				{
				}
				num2 = 0;
			}
			IL_003E:
			throw new ArgumentNullException(PdfNamedAction.b("\uef85ﲇ\uef89\ue18b", num));
			IL_0056:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("튅\ue087\uef89겋\ue28d憐\ue191\ue093뚕ﲗ\uf599鍊\ued9d캟薡킣蚥쮧얩슫\udaad톯\udbb1\udab3隵첷특햻춽\ue0bfꯁ냃ꏅꗇ", num), PdfNamedAction.b("\uef85ﲇ\uef89\ue18b", num));
			IL_00BD:
			base.List.Remove(item);
		}

		/// <summary>
		/// Removes the item at the specified index from the list.
		/// </summary>
		/// <param name="index">he specified index.</param>
		// Token: 0x0600095B RID: 2395 RVA: 0x000AF02C File Offset: 0x000AE02C
		public void RemoveAt(int index)
		{
			int num = 17;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					num2 = 2;
					continue;
				case 2:
					goto IL_0085;
				case 3:
					goto IL_0096;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0085:
					if (index < base.Count)
					{
						goto IL_0098;
					}
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					if (index < 0)
					{
						goto IL_005B;
					}
					num2 = 1;
					break;
				}
			}
			IL_005B:
			throw new ArgumentException(PdfNamedAction.b("\udb8e戀\uf692떔ﺖ\uf798ﾚ\uf89c\ue79e膠킢춤좦\udca8잪즬辮펰횲閴\udbb6\udcb8좺캼龾뗀ꯂ꓄꧆\ue9c8ꋊ만\uaace볐\uf4d2ꛔ\uf7d6뫘듚\ua8dc뇞闠쏢諤闦짨蛪苬鷮铰폲髴藶\ud9f8黺購諾怀漂┄猆昈⬊㴌", num), PdfNamedAction.b("\ue68eﾐ\uf792\uf094\uef96", num));
			IL_0096:
			goto IL_005B;
			IL_0098:
			base.List.RemoveAt(index);
		}

		/// <summary>
		/// Determines the index of a specific item in the list.
		/// </summary>
		/// <param name="item">The item to locate in the list. </param>
		/// <returns>The index of item if found in the list; otherwise, -1. </returns>
		// Token: 0x0600095C RID: 2396 RVA: 0x000AF0E8 File Offset: 0x000AE0E8
		public int IndexOf(PdfListItem item)
		{
			int num = 7;
			while (item == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\uec84\uf386\uec88\ue68a", num));
				}
			}
			return base.List.IndexOf(item);
		}

		/// <summary>
		/// Clears collection.
		/// </summary>
		// Token: 0x0600095D RID: 2397 RVA: 0x000AF154 File Offset: 0x000AE154
		public void Clear()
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
			base.List.Clear();
		}
	}
}

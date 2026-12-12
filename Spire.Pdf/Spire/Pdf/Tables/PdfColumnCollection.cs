using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents the collection of the columns.
	/// </summary>
	// Token: 0x0200010C RID: 268
	public class PdfColumnCollection : PdfCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x170002AD RID: 685
		public PdfColumn this[int index]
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
				return base.List[index] as PdfColumn;
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x000ACDDC File Offset: 0x000ABDDC
		internal PdfColumnCollection()
		{
		}

		/// <summary>
		/// Adds the specified column.
		/// </summary>
		/// <param name="column">The column.</param>
		// Token: 0x060008E2 RID: 2274 RVA: 0x000ACDF0 File Offset: 0x000ABDF0
		public void Add(PdfColumn column)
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
			base.List.Add(column);
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x000ACE38 File Offset: 0x000ABE38
		internal float[] ᜀ(float A_0)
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
			return this.ᜀ(A_0, 0, base.Count - 1);
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x000ACE84 File Offset: 0x000ABE84
		internal float[] ᜀ(float A_0, int A_1, int A_2)
		{
			int num = 18;
			float[] array;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					for (;;)
					{
						int num2 = A_2 - A_1 + 1;
						int num3 = 4;
						for (;;)
						{
							switch (num3)
							{
							case 0:
							{
								int num4;
								if (num4 > A_2)
								{
									if (true)
									{
									}
									num3 = 8;
									continue;
								}
								float width = this[num4].Width;
								array[num4 - A_1] = width;
								float num5;
								num5 += width;
								num4++;
								num3 = 3;
								continue;
							}
							case 1:
								if (A_0 > 0f)
								{
									num3 = 2;
									continue;
								}
								return array;
							case 2:
							{
								float num5;
								float num6 = A_0 / num5;
								int num7 = 0;
								num3 = 7;
								continue;
							}
							case 3:
								goto IL_014B;
							case 4:
							{
								if (num2 > base.Count)
								{
									num3 = 11;
									continue;
								}
								array = new float[num2];
								float num5 = 0f;
								int num4 = A_1;
								num3 = 9;
								continue;
							}
							case 5:
								goto IL_0108;
							case 6:
							{
								int num7;
								if (num7 >= num2)
								{
									num3 = 5;
									continue;
								}
								float num6;
								array[num7] *= num6;
								num7++;
								num3 = 10;
								continue;
							}
							case 7:
								goto IL_00EB;
							case 8:
								num3 = 1;
								continue;
							case 9:
								goto IL_014B;
							case 10:
								goto IL_00EB;
							case 11:
								goto IL_0097;
							}
							break;
							IL_00EB:
							num3 = 6;
							continue;
							IL_014B:
							num3 = 0;
						}
					}
					IL_0097:
					throw new ArgumentException(PdfNamedAction.b("쒏晴\uf193뚕\ueb97\uee99ﶛ\uec9d풟芡얣좥첧誩즫삭풯銱ힳ\ud9b5풷쾹톻킽\ue0bfꯁ\uaac3ꋅꇇ꧉꧋뷍\uf0cf뛑믓돕ꯗ듙ﯛꫝ샟迡藣鋥诧苩싫", num));
					IL_0108:
					break;
				}
				break;
			}
			return array;
		}
	}
}

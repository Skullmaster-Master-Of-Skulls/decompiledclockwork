using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// The collection of the default pens.
	/// </summary>
	// Token: 0x02000EDF RID: 3807
	public sealed class PdfPens
	{
		/// <summary>
		/// Gets the AliceBlue pen.
		/// </summary>
		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06006F44 RID: 28484 RVA: 0x005A484C File Offset: 0x005A384C
		public static PdfPen AliceBlue
		{
			get
			{
				PdfPen pdfPen;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return pdfPen;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen2 = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00E2;
							case 1:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.AliceBlue))
								{
									num = 4;
									continue;
								}
								goto IL_00BA;
							case 2:
								goto IL_00D5;
							case 3:
								goto IL_00BA;
							case 4:
								pdfPen2 = PdfPens.ᜀ[KnownColor.AliceBlue] as PdfPen;
								num = 3;
								continue;
							case 5:
								if (pdfPen2 == null)
								{
									num = 6;
									continue;
								}
								goto IL_00D5;
							case 6:
								pdfPen2 = PdfPens.ᜀ(KnownColor.AliceBlue);
								num = 2;
								continue;
							}
							break;
							IL_00BA:
							num = 5;
							continue;
							IL_00D5:
							pdfPen = pdfPen2;
							num = 0;
						}
					}
					IL_00E2:;
				}
				return pdfPen;
			}
		}

		/// <summary>
		/// Gets the antique white pen.
		/// </summary>
		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06006F45 RID: 28485 RVA: 0x005A4958 File Offset: 0x005A3958
		public static PdfPen AntiqueWhite
		{
			get
			{
				PdfPen pdfPen;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return pdfPen;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen2 = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00BA;
							case 1:
								pdfPen2 = PdfPens.ᜀ(KnownColor.AntiqueWhite);
								num = 3;
								continue;
							case 2:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.AntiqueWhite))
								{
									num = 4;
									continue;
								}
								goto IL_00BA;
							case 3:
								goto IL_00D5;
							case 4:
								pdfPen2 = PdfPens.ᜀ[KnownColor.AntiqueWhite] as PdfPen;
								num = 0;
								continue;
							case 5:
								if (pdfPen2 == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D5;
							case 6:
								goto IL_00E2;
							}
							break;
							IL_00BA:
							num = 5;
							continue;
							IL_00D5:
							pdfPen = pdfPen2;
							num = 6;
						}
					}
					IL_00E2:;
				}
				return pdfPen;
			}
		}

		/// <summary>
		/// Gets the Aqua default pen.
		/// </summary>
		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06006F46 RID: 28486 RVA: 0x005A4A64 File Offset: 0x005A3A64
		public static PdfPen Aqua
		{
			get
			{
				PdfPen pdfPen2;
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
					Dictionary<object, object> dictionary;
					Monitor.Enter(dictionary = PdfPens.ᜀ);
					try
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00DA;
								case 1:
									goto IL_00CD;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Aqua))
									{
										num = 3;
										continue;
									}
									goto IL_00B2;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.Aqua] as PdfPen;
									num = 6;
									continue;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.Aqua);
									num = 1;
									continue;
								case 5:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CD;
								case 6:
									goto IL_00B2;
								}
								break;
								IL_00B2:
								num = 5;
								continue;
								IL_00CD:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00DA:;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(dictionary);
					}
					break;
				}
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Aquamarine default pen.
		/// </summary>
		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06006F47 RID: 28487 RVA: 0x005A4B70 File Offset: 0x005A3B70
		public static PdfPen Aquamarine
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Aquamarine))
									{
										if (true)
										{
										}
										num = 6;
										continue;
									}
									goto IL_00BD;
								case 1:
									goto IL_00E5;
								case 2:
									goto IL_00BD;
								case 3:
									goto IL_00D8;
								case 4:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00D8;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.Aquamarine);
									num = 3;
									continue;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.Aquamarine] as PdfPen;
									num = 2;
									continue;
								}
								break;
								IL_00BD:
								num = 4;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00E5:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Azure default pen.
		/// </summary>
		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06006F48 RID: 28488 RVA: 0x005A4C7C File Offset: 0x005A3C7C
		public static PdfPen Azure
		{
			get
			{
				PdfPen pdfPen;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return pdfPen;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen2 = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00E2;
							case 1:
								goto IL_00D5;
							case 2:
								goto IL_00BA;
							case 3:
								pdfPen2 = PdfPens.ᜀ[KnownColor.Azure] as PdfPen;
								num = 2;
								continue;
							case 4:
								if (pdfPen2 == null)
								{
									num = 6;
									continue;
								}
								goto IL_00D5;
							case 5:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.Azure))
								{
									num = 3;
									continue;
								}
								goto IL_00BA;
							case 6:
								pdfPen2 = PdfPens.ᜀ(KnownColor.Azure);
								num = 1;
								continue;
							}
							break;
							IL_00BA:
							num = 4;
							continue;
							IL_00D5:
							pdfPen = pdfPen2;
							num = 0;
						}
					}
					IL_00E2:;
				}
				return pdfPen;
			}
		}

		/// <summary>
		/// Gets the Beige default pen.
		/// </summary>
		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06006F49 RID: 28489 RVA: 0x005A4D88 File Offset: 0x005A3D88
		public static PdfPen Beige
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E5;
								case 1:
									if (true)
									{
									}
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Beige))
									{
										num = 6;
										continue;
									}
									goto IL_00BD;
								case 2:
									goto IL_00D8;
								case 3:
									goto IL_00BD;
								case 4:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00D8;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.Beige);
									num = 2;
									continue;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.Beige] as PdfPen;
									num = 3;
									continue;
								}
								break;
								IL_00BD:
								num = 4;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00E5:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Bisque default pen.
		/// </summary>
		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06006F4A RID: 28490 RVA: 0x005A4E94 File Offset: 0x005A3E94
		public static PdfPen Bisque
		{
			get
			{
				PdfPen pdfPen2;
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
					Dictionary<object, object> dictionary;
					Monitor.Enter(dictionary = PdfPens.ᜀ);
					try
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Bisque))
									{
										num = 6;
										continue;
									}
									goto IL_00B2;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.Bisque);
									num = 3;
									continue;
								case 2:
									goto IL_00B2;
								case 3:
									goto IL_00CD;
								case 4:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00CD;
								case 5:
									goto IL_00DA;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.Bisque] as PdfPen;
									num = 2;
									continue;
								}
								break;
								IL_00B2:
								num = 4;
								continue;
								IL_00CD:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00DA:;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(dictionary);
					}
					break;
				}
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Black default pen.
		/// </summary>
		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06006F4B RID: 28491 RVA: 0x005A4FA0 File Offset: 0x005A3FA0
		public static PdfPen Black
		{
			get
			{
				PdfPen pdfPen;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return pdfPen;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen2 = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D5;
							case 1:
								pdfPen2 = PdfPens.ᜀ[KnownColor.Black] as PdfPen;
								num = 6;
								continue;
							case 2:
								if (pdfPen2 == null)
								{
									num = 4;
									continue;
								}
								goto IL_00D5;
							case 3:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.Black))
								{
									num = 1;
									continue;
								}
								goto IL_00BA;
							case 4:
								pdfPen2 = PdfPens.ᜀ(KnownColor.Black);
								num = 0;
								continue;
							case 5:
								goto IL_00E2;
							case 6:
								goto IL_00BA;
							}
							break;
							IL_00BA:
							num = 2;
							continue;
							IL_00D5:
							pdfPen = pdfPen2;
							num = 5;
						}
					}
					IL_00E2:;
				}
				return pdfPen;
			}
		}

		/// <summary>
		/// Gets the BlanchedAlmond default pen.
		/// </summary>
		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06006F4C RID: 28492 RVA: 0x005A50AC File Offset: 0x005A40AC
		public static PdfPen BlanchedAlmond
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E2;
								case 1:
									goto IL_00BA;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.BlanchedAlmond))
									{
										num = 6;
										continue;
									}
									goto IL_00BA;
								case 3:
									goto IL_00D5;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.BlanchedAlmond);
									num = 3;
									continue;
								case 5:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00D5;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.BlanchedAlmond] as PdfPen;
									num = 1;
									continue;
								}
								break;
								IL_00BA:
								num = 5;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Blue default pen.
		/// </summary>
		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06006F4D RID: 28493 RVA: 0x005A51B8 File Offset: 0x005A41B8
		public static PdfPen Blue
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0097;
							case 1:
								goto IL_00DB;
							case 2:
								if (true)
								{
								}
								pdfPen = PdfPens.ᜀ(KnownColor.Blue);
								num = 4;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00CE;
								}
								break;
							case 4:
								goto IL_00CE;
							case 5:
								goto IL_003C;
							case 6:
								pdfPen = PdfPens.ᜀ[KnownColor.Blue] as PdfPen;
								num = 0;
								continue;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.Blue))
							{
								num = 6;
								continue;
							}
							IL_0097:
							num = 3;
							continue;
							IL_00CE:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00DB:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the BlueViolet default pen.
		/// </summary>
		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06006F4E RID: 28494 RVA: 0x005A52C4 File Offset: 0x005A42C4
		public static PdfPen BlueViolet
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0044;
							case 1:
								pdfPen = PdfPens.ᜀ(KnownColor.BlueViolet);
								num = 6;
								continue;
							case 2:
								goto IL_00D8;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0044;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00CB;
								}
								break;
							case 4:
								goto IL_0094;
							case 5:
								pdfPen = PdfPens.ᜀ[KnownColor.BlueViolet] as PdfPen;
								num = 4;
								continue;
							case 6:
								goto IL_00CB;
							}
							break;
							IL_0044:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.BlueViolet))
							{
								num = 5;
								continue;
							}
							IL_0094:
							num = 3;
							continue;
							IL_00CB:
							pdfPen2 = pdfPen;
							num = 2;
						}
					}
					IL_00D8:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Brown default pen.
		/// </summary>
		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06006F4F RID: 28495 RVA: 0x005A53D0 File Offset: 0x005A43D0
		public static PdfPen Brown
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D0;
							case 1:
								pdfPen = PdfPens.ᜀ[KnownColor.Brown] as PdfPen;
								num = 5;
								continue;
							case 2:
								goto IL_00C3;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00C3;
								}
								break;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.Brown);
								num = 2;
								continue;
							case 5:
								goto IL_008C;
							case 6:
								goto IL_003C;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.Brown))
							{
								num = 1;
								continue;
							}
							IL_008C:
							num = 3;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 0;
						}
					}
					IL_00D0:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the BurlyWood default pen.
		/// </summary>
		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06006F50 RID: 28496 RVA: 0x005A54DC File Offset: 0x005A44DC
		public static PdfPen BurlyWood
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D0;
							case 1:
								goto IL_00C3;
							case 2:
								goto IL_008C;
							case 3:
								pdfPen = PdfPens.ᜀ(KnownColor.BurlyWood);
								num = 1;
								continue;
							case 4:
								pdfPen = PdfPens.ᜀ[KnownColor.BurlyWood] as PdfPen;
								num = 2;
								continue;
							case 5:
								goto IL_003C;
							case 6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00C3;
								}
								break;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.BurlyWood))
							{
								num = 4;
								continue;
							}
							IL_008C:
							num = 6;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 0;
						}
					}
					IL_00D0:
					if (true)
					{
					}
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the CadetBlue default pen.
		/// </summary>
		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06006F51 RID: 28497 RVA: 0x005A55E8 File Offset: 0x005A45E8
		public static PdfPen CadetBlue
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D8;
							case 1:
								goto IL_0044;
							case 2:
								pdfPen = PdfPens.ᜀ[KnownColor.CadetBlue] as PdfPen;
								num = 5;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0044;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00CB;
								}
								break;
							case 4:
								goto IL_00CB;
							case 5:
								goto IL_0094;
							case 6:
								pdfPen = PdfPens.ᜀ(KnownColor.CadetBlue);
								num = 4;
								continue;
							}
							break;
							IL_0044:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.CadetBlue))
							{
								num = 2;
								continue;
							}
							IL_0094:
							num = 3;
							continue;
							IL_00CB:
							pdfPen2 = pdfPen;
							num = 0;
						}
					}
					IL_00D8:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Chartreuse default pen.
		/// </summary>
		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06006F52 RID: 28498 RVA: 0x005A56F4 File Offset: 0x005A46F4
		public static PdfPen Chartreuse
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_003C;
							case 1:
								goto IL_00C3;
							case 2:
								pdfPen = PdfPens.ᜀ(KnownColor.Chartreuse);
								num = 1;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00C3;
								}
								break;
							case 4:
								goto IL_008C;
							case 5:
								pdfPen = PdfPens.ᜀ[KnownColor.Chartreuse] as PdfPen;
								num = 4;
								continue;
							case 6:
								goto IL_00D0;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.Chartreuse))
							{
								num = 5;
								continue;
							}
							IL_008C:
							num = 3;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00D0:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Chocolate default pen.
		/// </summary>
		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06006F53 RID: 28499 RVA: 0x005A5800 File Offset: 0x005A4800
		public static PdfPen Chocolate
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0094;
							case 1:
								goto IL_00CB;
							case 2:
								goto IL_0044;
							case 3:
								pdfPen = PdfPens.ᜀ(KnownColor.Chocolate);
								num = 1;
								continue;
							case 4:
								pdfPen = PdfPens.ᜀ[KnownColor.Chocolate] as PdfPen;
								num = 0;
								continue;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0044;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00CB;
								}
								break;
							case 6:
								goto IL_00D8;
							}
							break;
							IL_0044:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.Chocolate))
							{
								num = 4;
								continue;
							}
							IL_0094:
							num = 5;
							continue;
							IL_00CB:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00D8:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Coral default pen.
		/// </summary>
		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06006F54 RID: 28500 RVA: 0x005A590C File Offset: 0x005A490C
		public static PdfPen Coral
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D0;
							case 1:
								pdfPen = PdfPens.ᜀ[KnownColor.Coral] as PdfPen;
								num = 2;
								continue;
							case 2:
								goto IL_008C;
							case 3:
								goto IL_00C3;
							case 4:
								goto IL_003C;
							case 5:
								pdfPen = PdfPens.ᜀ(KnownColor.Coral);
								num = 3;
								continue;
							case 6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00C3;
								}
								break;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.Coral))
							{
								num = 1;
								continue;
							}
							IL_008C:
							num = 6;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 0;
						}
					}
					IL_00D0:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the CornflowerBlue default pen.
		/// </summary>
		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06006F55 RID: 28501 RVA: 0x005A5A18 File Offset: 0x005A4A18
		public static PdfPen CornflowerBlue
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_008C;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00C3;
								}
								break;
							case 2:
								pdfPen = PdfPens.ᜀ[KnownColor.CornflowerBlue] as PdfPen;
								num = 0;
								continue;
							case 3:
								goto IL_00C3;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.CornflowerBlue);
								num = 3;
								continue;
							case 5:
								goto IL_003C;
							case 6:
								goto IL_00D0;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.CornflowerBlue))
							{
								num = 2;
								continue;
							}
							IL_008C:
							num = 1;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00D0:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Corn silk default pen.
		/// </summary>
		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06006F56 RID: 28502 RVA: 0x005A5B24 File Offset: 0x005A4B24
		public static PdfPen Cornsilk
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_003C;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00C3;
								}
								break;
							case 2:
								goto IL_00C3;
							case 3:
								pdfPen = PdfPens.ᜀ(KnownColor.Cornsilk);
								num = 2;
								continue;
							case 4:
								pdfPen = PdfPens.ᜀ[KnownColor.Cornsilk] as PdfPen;
								num = 5;
								continue;
							case 5:
								goto IL_008C;
							case 6:
								goto IL_00D0;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.Cornsilk))
							{
								num = 4;
								continue;
							}
							IL_008C:
							num = 1;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00D0:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Crimson default pen.
		/// </summary>
		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06006F57 RID: 28503 RVA: 0x005A5C30 File Offset: 0x005A4C30
		public static PdfPen Crimson
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.Crimson);
								num = 5;
								continue;
							case 1:
								goto IL_003C;
							case 2:
								goto IL_00D8;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00CB;
								}
								break;
							case 4:
								pdfPen = PdfPens.ᜀ[KnownColor.Crimson] as PdfPen;
								num = 6;
								continue;
							case 5:
								goto IL_00CB;
							case 6:
								goto IL_008C;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.Crimson))
							{
								num = 4;
								continue;
							}
							IL_008C:
							num = 3;
							continue;
							IL_00CB:
							pdfPen2 = pdfPen;
							num = 2;
						}
					}
					IL_00D8:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Cyan default pen.
		/// </summary>
		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06006F58 RID: 28504 RVA: 0x005A5D3C File Offset: 0x005A4D3C
		public static PdfPen Cyan
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.Cyan);
								num = 6;
								continue;
							case 1:
								goto IL_003C;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00C3;
								}
								break;
							case 3:
								pdfPen = PdfPens.ᜀ[KnownColor.Cyan] as PdfPen;
								num = 5;
								continue;
							case 4:
								goto IL_00D0;
							case 5:
								goto IL_008C;
							case 6:
								goto IL_00C3;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.Cyan))
							{
								num = 3;
								continue;
							}
							IL_008C:
							num = 2;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 4;
						}
					}
					IL_00D0:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkBlue default pen.
		/// </summary>
		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06006F59 RID: 28505 RVA: 0x005A5E48 File Offset: 0x005A4E48
		public static PdfPen DarkBlue
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0044;
							case 1:
								goto IL_00D8;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0044;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CB;
								}
								break;
							case 3:
								goto IL_00CB;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.DarkBlue);
								num = 3;
								continue;
							case 5:
								goto IL_0094;
							case 6:
								pdfPen = PdfPens.ᜀ[KnownColor.DarkBlue] as PdfPen;
								num = 5;
								continue;
							}
							break;
							IL_0044:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkBlue))
							{
								num = 6;
								continue;
							}
							IL_0094:
							num = 2;
							continue;
							IL_00CB:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00D8:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkCyan default pen.
		/// </summary>
		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06006F5A RID: 28506 RVA: 0x005A5F54 File Offset: 0x005A4F54
		public static PdfPen DarkCyan
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ[KnownColor.DarkCyan] as PdfPen;
								num = 4;
								continue;
							case 1:
								goto IL_0044;
							case 2:
								pdfPen = PdfPens.ᜀ(KnownColor.DarkCyan);
								num = 5;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0044;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00CB;
								}
								break;
							case 4:
								goto IL_0094;
							case 5:
								goto IL_00CB;
							case 6:
								goto IL_00D8;
							}
							break;
							IL_0044:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkCyan))
							{
								num = 0;
								continue;
							}
							IL_0094:
							num = 3;
							continue;
							IL_00CB:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00D8:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkGoldenrod default pen.
		/// </summary>
		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06006F5B RID: 28507 RVA: 0x005A6060 File Offset: 0x005A5060
		public static PdfPen DarkGoldenrod
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.DarkGoldenrod);
								num = 1;
								continue;
							case 1:
								goto IL_00C3;
							case 2:
								goto IL_00D0;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00C3;
								}
								break;
							case 4:
								pdfPen = PdfPens.ᜀ[KnownColor.DarkGoldenrod] as PdfPen;
								num = 5;
								continue;
							case 5:
								goto IL_008C;
							case 6:
								goto IL_003C;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkGoldenrod))
							{
								num = 4;
								continue;
							}
							IL_008C:
							num = 3;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 2;
						}
					}
					IL_00D0:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkGray default pen.
		/// </summary>
		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06006F5C RID: 28508 RVA: 0x005A616C File Offset: 0x005A516C
		public static PdfPen DarkGray
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_008C;
							case 1:
								goto IL_00D0;
							case 2:
								pdfPen = PdfPens.ᜀ(KnownColor.DarkGray);
								num = 5;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00C3;
								}
								break;
							case 4:
								pdfPen = PdfPens.ᜀ[KnownColor.DarkGray] as PdfPen;
								num = 0;
								continue;
							case 5:
								goto IL_00C3;
							case 6:
								goto IL_003C;
							}
							break;
							IL_003C:
							if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkGray))
							{
								num = 4;
								continue;
							}
							IL_008C:
							num = 3;
							continue;
							IL_00C3:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00D0:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkGreen default pen.
		/// </summary>
		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06006F5D RID: 28509 RVA: 0x005A6278 File Offset: 0x005A5278
		public static PdfPen DarkGreen
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkGreen);
									num = 2;
									continue;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkGreen))
									{
										num = 6;
										continue;
									}
									goto IL_00BA;
								case 2:
									goto IL_00D5;
								case 3:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00D5;
								case 4:
									goto IL_00BA;
								case 5:
									goto IL_00E2;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkGreen] as PdfPen;
									num = 4;
									continue;
								}
								break;
								IL_00BA:
								num = 3;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkKhaki default pen.
		/// </summary>
		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06006F5E RID: 28510 RVA: 0x005A6384 File Offset: 0x005A5384
		public static PdfPen DarkKhaki
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D5;
								case 1:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkKhaki] as PdfPen;
									num = 2;
									continue;
								case 2:
									goto IL_00BA;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkKhaki))
									{
										num = 1;
										continue;
									}
									goto IL_00BA;
								case 4:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00D5;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkKhaki);
									num = 0;
									continue;
								case 6:
									goto IL_00E2;
								}
								break;
								IL_00BA:
								num = 4;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkMagenta default pen.
		/// </summary>
		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06006F5F RID: 28511 RVA: 0x005A6490 File Offset: 0x005A5490
		public static PdfPen DarkMagenta
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D5;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkMagenta);
									num = 0;
									continue;
								case 2:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00D5;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkMagenta] as PdfPen;
									num = 4;
									continue;
								case 4:
									goto IL_00BA;
								case 5:
									goto IL_00E2;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkMagenta))
									{
										num = 3;
										continue;
									}
									goto IL_00BA;
								}
								break;
								IL_00BA:
								num = 2;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkOliveGreen default pen.
		/// </summary>
		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06006F60 RID: 28512 RVA: 0x005A659C File Offset: 0x005A559C
		public static PdfPen DarkOliveGreen
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E2;
								case 1:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00D5;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkOliveGreen);
									num = 5;
									continue;
								case 3:
									goto IL_00BA;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkOliveGreen))
									{
										num = 6;
										continue;
									}
									goto IL_00BA;
								case 5:
									goto IL_00D5;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkOliveGreen] as PdfPen;
									num = 3;
									continue;
								}
								break;
								IL_00BA:
								num = 1;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkOrange default pen.
		/// </summary>
		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06006F61 RID: 28513 RVA: 0x005A66A8 File Offset: 0x005A56A8
		public static PdfPen DarkOrange
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00DA;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkOrange))
									{
										num = 6;
										continue;
									}
									goto IL_00B2;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkOrange);
									num = 3;
									continue;
								case 3:
									goto IL_00CD;
								case 4:
									goto IL_00B2;
								case 5:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00CD;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkOrange] as PdfPen;
									num = 4;
									continue;
								}
								break;
								IL_00B2:
								num = 5;
								continue;
								IL_00CD:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00DA:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkOrchid default pen.
		/// </summary>
		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06006F62 RID: 28514 RVA: 0x005A67B4 File Offset: 0x005A57B4
		public static PdfPen DarkOrchid
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkOrchid))
									{
										num = 2;
										continue;
									}
									goto IL_00BA;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkOrchid);
									num = 4;
									continue;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkOrchid] as PdfPen;
									num = 6;
									continue;
								case 3:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00D5;
								case 4:
									goto IL_00D5;
								case 5:
									goto IL_00E2;
								case 6:
									goto IL_00BA;
								}
								break;
								IL_00BA:
								num = 3;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkRed default pen.
		/// </summary>
		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06006F63 RID: 28515 RVA: 0x005A68C0 File Offset: 0x005A58C0
		public static PdfPen DarkRed
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkRed);
									num = 5;
									continue;
								case 1:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00D5;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkRed] as PdfPen;
									num = 4;
									continue;
								case 3:
									goto IL_00E2;
								case 4:
									goto IL_00BA;
								case 5:
									goto IL_00D5;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkRed))
									{
										num = 2;
										continue;
									}
									goto IL_00BA;
								}
								break;
								IL_00BA:
								num = 1;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkSalmon default pen.
		/// </summary>
		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06006F64 RID: 28516 RVA: 0x005A69CC File Offset: 0x005A59CC
		public static PdfPen DarkSalmon
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00BD;
								case 1:
									goto IL_00E5;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkSalmon] as PdfPen;
									num = 0;
									continue;
								case 3:
									goto IL_00D8;
								case 4:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00D8;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkSalmon))
									{
										num = 2;
										continue;
									}
									goto IL_00BD;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkSalmon);
									if (true)
									{
									}
									num = 3;
									continue;
								}
								break;
								IL_00BD:
								num = 4;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00E5:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkSeaGreen default pen.
		/// </summary>
		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06006F65 RID: 28517 RVA: 0x005A6AD8 File Offset: 0x005A5AD8
		public static PdfPen DarkSeaGreen
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D5;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkSeaGreen);
									num = 0;
									continue;
								case 2:
									goto IL_00BA;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkSeaGreen))
									{
										num = 6;
										continue;
									}
									goto IL_00BA;
								case 4:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00D5;
								case 5:
									goto IL_00E2;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkSeaGreen] as PdfPen;
									num = 2;
									continue;
								}
								break;
								IL_00BA:
								num = 4;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkSlateBlue default pen.
		/// </summary>
		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06006F66 RID: 28518 RVA: 0x005A6BE4 File Offset: 0x005A5BE4
		public static PdfPen DarkSlateBlue
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E2;
								case 1:
									goto IL_00D5;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkSlateBlue);
									num = 1;
									continue;
								case 3:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00D5;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkSlateBlue))
									{
										num = 5;
										continue;
									}
									goto IL_00BA;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkSlateBlue] as PdfPen;
									num = 6;
									continue;
								case 6:
									goto IL_00BA;
								}
								break;
								IL_00BA:
								num = 3;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkSlateGray default pen.
		/// </summary>
		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06006F67 RID: 28519 RVA: 0x005A6CF0 File Offset: 0x005A5CF0
		public static PdfPen DarkSlateGray
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkSlateGray);
									num = 6;
									continue;
								case 1:
									goto IL_00BA;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkSlateGray))
									{
										num = 4;
										continue;
									}
									goto IL_00BA;
								case 3:
									goto IL_00E2;
								case 4:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkSlateGray] as PdfPen;
									num = 1;
									continue;
								case 5:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00D5;
								case 6:
									goto IL_00D5;
								}
								break;
								IL_00BA:
								num = 5;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkTurquoise default pen.
		/// </summary>
		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06006F68 RID: 28520 RVA: 0x005A6DFC File Offset: 0x005A5DFC
		public static PdfPen DarkTurquoise
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkTurquoise);
									num = 4;
									continue;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkTurquoise))
									{
										num = 2;
										continue;
									}
									goto IL_00BA;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkTurquoise] as PdfPen;
									num = 6;
									continue;
								case 3:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00D5;
								case 4:
									goto IL_00D5;
								case 5:
									goto IL_00E2;
								case 6:
									goto IL_00BA;
								}
								break;
								IL_00BA:
								num = 3;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DarkViolet default pen.
		/// </summary>
		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06006F69 RID: 28521 RVA: 0x005A6F08 File Offset: 0x005A5F08
		public static PdfPen DarkViolet
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DarkViolet))
									{
										num = 5;
										continue;
									}
									goto IL_00BA;
								case 1:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00D5;
								case 2:
									goto IL_00D5;
								case 3:
									goto IL_00E2;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.DarkViolet);
									num = 2;
									continue;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.DarkViolet] as PdfPen;
									num = 6;
									continue;
								case 6:
									goto IL_00BA;
								}
								break;
								IL_00BA:
								num = 1;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DeepPink default pen.
		/// </summary>
		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06006F6A RID: 28522 RVA: 0x005A7014 File Offset: 0x005A6014
		public static PdfPen DeepPink
		{
			get
			{
				PdfPen pdfPen2;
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
					Dictionary<object, object> dictionary;
					Monitor.Enter(dictionary = PdfPens.ᜀ);
					try
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00B2;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DeepPink))
									{
										num = 2;
										continue;
									}
									goto IL_00B2;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.DeepPink] as PdfPen;
									num = 0;
									continue;
								case 3:
									goto IL_00CD;
								case 4:
									goto IL_00DA;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.DeepPink);
									num = 3;
									continue;
								case 6:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00CD;
								}
								break;
								IL_00B2:
								num = 6;
								continue;
								IL_00CD:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
						IL_00DA:;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(dictionary);
					}
					break;
				}
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DeepSkyBlue default pen.
		/// </summary>
		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06006F6B RID: 28523 RVA: 0x005A7120 File Offset: 0x005A6120
		public static PdfPen DeepSkyBlue
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.DeepSkyBlue);
									num = 1;
									continue;
								case 1:
									goto IL_00D5;
								case 2:
									goto IL_00E2;
								case 3:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00D5;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DeepSkyBlue))
									{
										num = 6;
										continue;
									}
									goto IL_00BA;
								case 5:
									goto IL_00BA;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.DeepSkyBlue] as PdfPen;
									num = 5;
									continue;
								}
								break;
								IL_00BA:
								num = 3;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DimGray default pen.
		/// </summary>
		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06006F6C RID: 28524 RVA: 0x005A722C File Offset: 0x005A622C
		public static PdfPen DimGray
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DimGray))
									{
										num = 5;
										continue;
									}
									goto IL_00BA;
								case 1:
									goto IL_00D5;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.DimGray);
									num = 1;
									continue;
								case 3:
									goto IL_00E2;
								case 4:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00D5;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.DimGray] as PdfPen;
									num = 6;
									continue;
								case 6:
									goto IL_00BA;
								}
								break;
								IL_00BA:
								num = 4;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the DodgerBlue default pen.
		/// </summary>
		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06006F6D RID: 28525 RVA: 0x005A7338 File Offset: 0x005A6338
		public static PdfPen DodgerBlue
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00DA;
								case 1:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CD;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.DodgerBlue] as PdfPen;
									num = 3;
									continue;
								case 3:
									goto IL_00B2;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.DodgerBlue);
									num = 6;
									continue;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.DodgerBlue))
									{
										num = 2;
										continue;
									}
									goto IL_00B2;
								case 6:
									goto IL_00CD;
								}
								break;
								IL_00B2:
								num = 1;
								continue;
								IL_00CD:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00DA:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Firebrick default pen.
		/// </summary>
		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06006F6E RID: 28526 RVA: 0x005A7444 File Offset: 0x005A6444
		public static PdfPen Firebrick
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										goto IL_00AB;
									}
									break;
								case 1:
									pdfPen = PdfPens.ᜀ[KnownColor.Firebrick] as PdfPen;
									num = 0;
									continue;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.Firebrick);
									num = 4;
									continue;
								case 3:
									goto IL_00D3;
								case 4:
									goto IL_00C6;
								case 5:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00C6;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Firebrick))
									{
										num = 1;
										continue;
									}
									goto IL_00AB;
								}
								goto IL_0032;
								IL_00AB:
								num = 5;
								continue;
								IL_00C6:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
					}
					IL_00D3:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the FloralWhite default pen.
		/// </summary>
		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06006F6F RID: 28527 RVA: 0x005A7550 File Offset: 0x005A6550
		public static PdfPen FloralWhite
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_003A:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_003C:
							int num = 1;
							for (;;)
							{
								if (true)
								{
								}
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.FloralWhite);
									num = 2;
									continue;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.FloralWhite))
									{
										num = 3;
										continue;
									}
									goto IL_00B3;
								case 2:
									goto IL_00CE;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.FloralWhite] as PdfPen;
									num = 4;
									continue;
								case 4:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_003C;
									default:
										if (false)
										{
										}
										goto IL_00B3;
									}
									break;
								case 5:
									goto IL_00DB;
								case 6:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00CE;
								}
								goto IL_003A;
								IL_00B3:
								num = 6;
								continue;
								IL_00CE:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
					}
					IL_00DB:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the ForestGreen default pen.
		/// </summary>
		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06006F70 RID: 28528 RVA: 0x005A765C File Offset: 0x005A665C
		public static PdfPen ForestGreen
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										goto IL_00AB;
									}
									break;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.ForestGreen))
									{
										num = 6;
										continue;
									}
									goto IL_00AB;
								case 2:
									goto IL_00C6;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.ForestGreen);
									num = 2;
									continue;
								case 4:
									goto IL_00D3;
								case 5:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00C6;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.ForestGreen] as PdfPen;
									num = 0;
									continue;
								}
								goto IL_0032;
								IL_00AB:
								num = 5;
								continue;
								IL_00C6:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
					}
					IL_00D3:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Fuchsia default pen.
		/// </summary>
		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06006F71 RID: 28529 RVA: 0x005A7768 File Offset: 0x005A6768
		public static PdfPen Fuchsia
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.Fuchsia] as PdfPen;
									num = 6;
									continue;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Fuchsia))
									{
										num = 0;
										continue;
									}
									goto IL_00AB;
								case 2:
									goto IL_00D3;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.Fuchsia);
									num = 5;
									continue;
								case 4:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00C6;
								case 5:
									goto IL_00C6;
								case 6:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										goto IL_00AB;
									}
									break;
								}
								goto IL_0032;
								IL_00AB:
								num = 4;
								continue;
								IL_00C6:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
					}
					IL_00D3:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Gainsborough default pen.
		/// </summary>
		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06006F72 RID: 28530 RVA: 0x005A7874 File Offset: 0x005A6874
		public static PdfPen Gainsboro
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0044:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0046:
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E5;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0046;
									default:
										if (false)
										{
										}
										goto IL_00BD;
									}
									break;
								case 2:
									goto IL_00D8;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Gainsboro))
									{
										num = 4;
										continue;
									}
									goto IL_00BD;
								case 4:
									pdfPen = PdfPens.ᜀ[KnownColor.Gainsboro] as PdfPen;
									num = 1;
									continue;
								case 5:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00D8;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.Gainsboro);
									num = 2;
									continue;
								}
								goto IL_0044;
								IL_00BD:
								num = 5;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
					}
					IL_00E5:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the GhostWhite default pen.
		/// </summary>
		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06006F73 RID: 28531 RVA: 0x005A7980 File Offset: 0x005A6980
		public static PdfPen GhostWhite
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.GhostWhite))
									{
										num = 3;
										continue;
									}
									goto IL_00AB;
								case 1:
									goto IL_00D3;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										goto IL_00AB;
									}
									break;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.GhostWhite] as PdfPen;
									num = 2;
									continue;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.GhostWhite);
									num = 6;
									continue;
								case 5:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00C6;
								case 6:
									goto IL_00C6;
								}
								goto IL_0032;
								IL_00AB:
								num = 5;
								continue;
								IL_00C6:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
					}
					IL_00D3:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Gold default pen.
		/// </summary>
		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06006F74 RID: 28532 RVA: 0x005A7A8C File Offset: 0x005A6A8C
		public static PdfPen Gold
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0044:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0046:
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Gold))
									{
										num = 3;
										continue;
									}
									goto IL_00BD;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0046;
									default:
										if (false)
										{
										}
										goto IL_00BD;
									}
									break;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.Gold);
									num = 5;
									continue;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.Gold] as PdfPen;
									num = 1;
									continue;
								case 4:
									goto IL_00E5;
								case 5:
									goto IL_00D8;
								case 6:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00D8;
								}
								goto IL_0044;
								IL_00BD:
								num = 6;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
					}
					IL_00E5:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Goldenrod default pen.
		/// </summary>
		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06006F75 RID: 28533 RVA: 0x005A7B98 File Offset: 0x005A6B98
		public static PdfPen Goldenrod
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.Goldenrod);
									num = 3;
									continue;
								case 1:
									pdfPen = PdfPens.ᜀ[KnownColor.Goldenrod] as PdfPen;
									num = 6;
									continue;
								case 2:
									goto IL_00D3;
								case 3:
									goto IL_00C6;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Goldenrod))
									{
										num = 1;
										continue;
									}
									goto IL_00AB;
								case 5:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00C6;
								case 6:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										goto IL_00AB;
									}
									break;
								}
								goto IL_0032;
								IL_00AB:
								num = 5;
								continue;
								IL_00C6:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
					}
					IL_00D3:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Gray default pen.
		/// </summary>
		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06006F76 RID: 28534 RVA: 0x005A7CA4 File Offset: 0x005A6CA4
		public static PdfPen Gray
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_003A:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_003C:
							int num = 3;
							for (;;)
							{
								if (true)
								{
								}
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_003C;
									default:
										if (false)
										{
										}
										goto IL_00B3;
									}
									break;
								case 1:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00CE;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.Gray);
									num = 5;
									continue;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Gray))
									{
										num = 6;
										continue;
									}
									goto IL_00B3;
								case 4:
									goto IL_00DB;
								case 5:
									goto IL_00CE;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.Gray] as PdfPen;
									num = 0;
									continue;
								}
								goto IL_003A;
								IL_00B3:
								num = 1;
								continue;
								IL_00CE:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
					}
					IL_00DB:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Green default pen.
		/// </summary>
		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06006F77 RID: 28535 RVA: 0x005A7DB0 File Offset: 0x005A6DB0
		public static PdfPen Green
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.Green);
									num = 6;
									continue;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Green))
									{
										num = 2;
										continue;
									}
									goto IL_00AB;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.Green] as PdfPen;
									num = 5;
									continue;
								case 3:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00C6;
								case 4:
									goto IL_00D3;
								case 5:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										goto IL_00AB;
									}
									break;
								case 6:
									goto IL_00C6;
								}
								goto IL_0032;
								IL_00AB:
								num = 3;
								continue;
								IL_00C6:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
					}
					IL_00D3:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the GreenYellow default pen.
		/// </summary>
		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06006F78 RID: 28536 RVA: 0x005A7EBC File Offset: 0x005A6EBC
		public static PdfPen GreenYellow
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00C6;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										goto IL_00AB;
									}
									break;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.GreenYellow);
									num = 0;
									continue;
								case 3:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00C6;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.GreenYellow))
									{
										num = 5;
										continue;
									}
									goto IL_00AB;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.GreenYellow] as PdfPen;
									num = 1;
									continue;
								case 6:
									goto IL_00D3;
								}
								goto IL_0032;
								IL_00AB:
								num = 3;
								continue;
								IL_00C6:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
					}
					IL_00D3:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Honeydew default pen.
		/// </summary>
		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06006F79 RID: 28537 RVA: 0x005A7FC8 File Offset: 0x005A6FC8
		public static PdfPen Honeydew
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00CE;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.Honeydew);
									num = 0;
									continue;
								case 2:
									goto IL_00DB;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.Honeydew] as PdfPen;
									num = 6;
									continue;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Honeydew))
									{
										num = 3;
										continue;
									}
									goto IL_00B3;
								case 5:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00CE;
								case 6:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										if (true)
										{
										}
										goto IL_00B3;
									}
									break;
								}
								goto IL_0032;
								IL_00B3:
								num = 5;
								continue;
								IL_00CE:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
					}
					IL_00DB:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the HotPink default pen.
		/// </summary>
		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06006F7A RID: 28538 RVA: 0x005A80D4 File Offset: 0x005A70D4
		public static PdfPen HotPink
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0034:
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.HotPink);
									num = 6;
									continue;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0034;
									default:
										if (false)
										{
										}
										goto IL_00AB;
									}
									break;
								case 2:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00C6;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.HotPink] as PdfPen;
									num = 1;
									continue;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.HotPink))
									{
										num = 3;
										continue;
									}
									goto IL_00AB;
								case 5:
									goto IL_00D3;
								case 6:
									goto IL_00C6;
								}
								goto IL_0032;
								IL_00AB:
								num = 2;
								continue;
								IL_00C6:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
					}
					IL_00D3:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the IndianRed default pen.
		/// </summary>
		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06006F7B RID: 28539 RVA: 0x005A81E0 File Offset: 0x005A71E0
		public static PdfPen IndianRed
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0044:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0046:
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D8;
								case 1:
									pdfPen = PdfPens.ᜀ[KnownColor.IndianRed] as PdfPen;
									num = 5;
									continue;
								case 2:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00D8;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.IndianRed);
									num = 0;
									continue;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.IndianRed))
									{
										num = 1;
										continue;
									}
									goto IL_00BD;
								case 5:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0046;
									default:
										if (false)
										{
										}
										goto IL_00BD;
									}
									break;
								case 6:
									goto IL_00E5;
								}
								goto IL_0044;
								IL_00BD:
								num = 2;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
					}
					IL_00E5:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Indigo default pen.
		/// </summary>
		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06006F7C RID: 28540 RVA: 0x005A82EC File Offset: 0x005A72EC
		public static PdfPen Indigo
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						IL_0044:
						PdfPen pdfPen = null;
						for (;;)
						{
							IL_0046:
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00D8;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0046;
									default:
										if (false)
										{
										}
										goto IL_00BD;
									}
									break;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.Indigo] as PdfPen;
									num = 1;
									continue;
								case 3:
									goto IL_00E5;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.Indigo);
									num = 5;
									continue;
								case 5:
									goto IL_00D8;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Indigo))
									{
										num = 2;
										continue;
									}
									goto IL_00BD;
								}
								goto IL_0044;
								IL_00BD:
								num = 0;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
					}
					IL_00E5:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Ivory default pen.
		/// </summary>
		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06006F7D RID: 28541 RVA: 0x005A83F8 File Offset: 0x005A73F8
		public static PdfPen Ivory
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.Ivory);
									num = 6;
									continue;
								case 1:
									pdfPen = PdfPens.ᜀ[KnownColor.Ivory] as PdfPen;
									num = 2;
									continue;
								case 2:
									goto IL_00A8;
								case 3:
									goto IL_00D0;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Ivory))
									{
										num = 1;
										continue;
									}
									goto IL_00A8;
								case 5:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00C3;
								case 6:
									goto IL_00C3;
								}
								break;
								IL_00A8:
								num = 5;
								continue;
								IL_00C3:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00D0:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Khaki default pen.
		/// </summary>
		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06006F7E RID: 28542 RVA: 0x005A8504 File Offset: 0x005A7504
		public static PdfPen Khaki
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D8;
								case 1:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00CB;
								case 2:
									goto IL_00B0;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.Khaki] as PdfPen;
									num = 2;
									continue;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Khaki))
									{
										num = 3;
										continue;
									}
									goto IL_00B0;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.Khaki);
									num = 6;
									continue;
								case 6:
									goto IL_00CB;
								}
								break;
								IL_00B0:
								num = 1;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Lavender default pen.
		/// </summary>
		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06006F7F RID: 28543 RVA: 0x005A8610 File Offset: 0x005A7610
		public static PdfPen Lavender
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D8;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Lavender))
									{
										num = 5;
										continue;
									}
									goto IL_00B0;
								case 2:
									goto IL_00CB;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.Lavender);
									num = 2;
									continue;
								case 4:
									goto IL_00B0;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.Lavender] as PdfPen;
									num = 4;
									continue;
								case 6:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00CB;
								}
								break;
								IL_00B0:
								num = 6;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LavenderBlush default pen.
		/// </summary>
		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06006F80 RID: 28544 RVA: 0x005A871C File Offset: 0x005A771C
		public static PdfPen LavenderBlush
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.LavenderBlush] as PdfPen;
									num = 3;
									continue;
								case 1:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CB;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LavenderBlush))
									{
										num = 0;
										continue;
									}
									goto IL_00B0;
								case 3:
									goto IL_00B0;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.LavenderBlush);
									num = 5;
									continue;
								case 5:
									goto IL_00CB;
								case 6:
									goto IL_00D8;
								}
								break;
								IL_00B0:
								num = 1;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LawnGreen default pen.
		/// </summary>
		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06006F81 RID: 28545 RVA: 0x005A8828 File Offset: 0x005A7828
		public static PdfPen LawnGreen
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00CB;
								case 1:
									goto IL_00B0;
								case 2:
									goto IL_00D8;
								case 3:
									goto IL_00CB;
								case 4:
									pdfPen = PdfPens.ᜀ[KnownColor.LawnGreen] as PdfPen;
									num = 1;
									continue;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.LawnGreen);
									num = 3;
									continue;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LawnGreen))
									{
										num = 4;
										continue;
									}
									goto IL_00B0;
								}
								break;
								IL_00B0:
								num = 0;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LemonChiffon default pen.
		/// </summary>
		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06006F82 RID: 28546 RVA: 0x005A8934 File Offset: 0x005A7934
		public static PdfPen LemonChiffon
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00B0;
								case 1:
									pdfPen = PdfPens.ᜀ[KnownColor.LemonChiffon] as PdfPen;
									num = 0;
									continue;
								case 2:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CB;
								case 3:
									goto IL_00D8;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.LemonChiffon);
									num = 6;
									continue;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LemonChiffon))
									{
										num = 1;
										continue;
									}
									goto IL_00B0;
								case 6:
									goto IL_00CB;
								}
								break;
								IL_00B0:
								num = 2;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightBlue default pen.
		/// </summary>
		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06006F83 RID: 28547 RVA: 0x005A8A40 File Offset: 0x005A7A40
		public static PdfPen LightBlue
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00CB;
								case 1:
									goto IL_00D8;
								case 2:
									goto IL_00CB;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.LightBlue] as PdfPen;
									num = 4;
									continue;
								case 4:
									goto IL_00B0;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightBlue))
									{
										num = 3;
										continue;
									}
									goto IL_00B0;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.LightBlue);
									num = 2;
									continue;
								}
								break;
								IL_00B0:
								num = 0;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightCoral default pen.
		/// </summary>
		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06006F84 RID: 28548 RVA: 0x005A8B4C File Offset: 0x005A7B4C
		public static PdfPen LightCoral
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.LightCoral);
									num = 3;
									continue;
								case 1:
									goto IL_00D8;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightCoral))
									{
										num = 6;
										continue;
									}
									goto IL_00B0;
								case 3:
									goto IL_00CB;
								case 4:
									goto IL_00B0;
								case 5:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00CB;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.LightCoral] as PdfPen;
									num = 4;
									continue;
								}
								break;
								IL_00B0:
								num = 5;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightCyan default pen.
		/// </summary>
		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06006F85 RID: 28549 RVA: 0x005A8C58 File Offset: 0x005A7C58
		public static PdfPen LightCyan
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D8;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightCyan))
									{
										num = 5;
										continue;
									}
									goto IL_00B0;
								case 2:
									goto IL_00B0;
								case 3:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00CB;
								case 4:
									goto IL_00CB;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.LightCyan] as PdfPen;
									num = 2;
									continue;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.LightCyan);
									num = 4;
									continue;
								}
								break;
								IL_00B0:
								num = 3;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightGoldenrodYellow default pen.
		/// </summary>
		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06006F86 RID: 28550 RVA: 0x005A8D64 File Offset: 0x005A7D64
		public static PdfPen LightGoldenrodYellow
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.LightGoldenrodYellow] as PdfPen;
									num = 1;
									continue;
								case 1:
									goto IL_00B0;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.LightGoldenrodYellow);
									num = 3;
									continue;
								case 3:
									goto IL_00CB;
								case 4:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00CB;
								case 5:
									goto IL_00D8;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightGoldenrodYellow))
									{
										num = 0;
										continue;
									}
									goto IL_00B0;
								}
								break;
								IL_00B0:
								num = 4;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightGray default pen.
		/// </summary>
		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06006F87 RID: 28551 RVA: 0x005A8E70 File Offset: 0x005A7E70
		public static PdfPen LightGray
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D8;
								case 1:
									goto IL_00CB;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.LightGray] as PdfPen;
									num = 4;
									continue;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.LightGray);
									num = 1;
									continue;
								case 4:
									goto IL_00B0;
								case 5:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00CB;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightGray))
									{
										num = 2;
										continue;
									}
									goto IL_00B0;
								}
								break;
								IL_00B0:
								num = 5;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightGreen default pen.
		/// </summary>
		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06006F88 RID: 28552 RVA: 0x005A8F7C File Offset: 0x005A7F7C
		public static PdfPen LightGreen
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightGreen))
									{
										num = 5;
										continue;
									}
									goto IL_00B0;
								case 1:
									goto IL_00CB;
								case 2:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00CB;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.LightGreen);
									num = 1;
									continue;
								case 4:
									goto IL_00D8;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.LightGreen] as PdfPen;
									num = 6;
									continue;
								case 6:
									goto IL_00B0;
								}
								break;
								IL_00B0:
								num = 2;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightPink default pen.
		/// </summary>
		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06006F89 RID: 28553 RVA: 0x005A9088 File Offset: 0x005A8088
		public static PdfPen LightPink
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00B0;
								case 1:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00CB;
								case 2:
									goto IL_00CB;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightPink))
									{
										num = 6;
										continue;
									}
									goto IL_00B0;
								case 4:
									goto IL_00D8;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.LightPink);
									num = 2;
									continue;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.LightPink] as PdfPen;
									num = 0;
									continue;
								}
								break;
								IL_00B0:
								num = 1;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightSalmon default pen.
		/// </summary>
		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06006F8A RID: 28554 RVA: 0x005A9194 File Offset: 0x005A8194
		public static PdfPen LightSalmon
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightSalmon))
									{
										num = 3;
										continue;
									}
									goto IL_00B0;
								case 1:
									goto IL_00D8;
								case 2:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CB;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.LightSalmon] as PdfPen;
									num = 5;
									continue;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.LightSalmon);
									num = 6;
									continue;
								case 5:
									goto IL_00B0;
								case 6:
									goto IL_00CB;
								}
								break;
								IL_00B0:
								num = 2;
								continue;
								IL_00CB:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightSeaGreen default pen.
		/// </summary>
		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06006F8B RID: 28555 RVA: 0x005A92A0 File Offset: 0x005A82A0
		public static PdfPen LightSeaGreen
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00C3;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightSeaGreen))
									{
										num = 5;
										continue;
									}
									goto IL_00A8;
								case 2:
									goto IL_00A8;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.LightSeaGreen);
									num = 4;
									continue;
								case 4:
									goto IL_00C3;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.LightSeaGreen] as PdfPen;
									num = 2;
									continue;
								case 6:
									goto IL_00D0;
								}
								break;
								IL_00A8:
								num = 0;
								continue;
								IL_00C3:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
						IL_00D0:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightSkyBlue default pen.
		/// </summary>
		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06006F8C RID: 28556 RVA: 0x005A93AC File Offset: 0x005A83AC
		public static PdfPen LightSkyBlue
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.LightSkyBlue] as PdfPen;
									num = 1;
									continue;
								case 1:
									goto IL_00BA;
								case 2:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00D5;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.LightSkyBlue);
									num = 6;
									continue;
								case 4:
									goto IL_00E2;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.LightSkyBlue))
									{
										num = 0;
										continue;
									}
									goto IL_00BA;
								case 6:
									goto IL_00D5;
								}
								break;
								IL_00BA:
								num = 2;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightSlateGray default pen.
		/// </summary>
		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06006F8D RID: 28557 RVA: 0x005A94B8 File Offset: 0x005A84B8
		public static PdfPen LightSlateGray
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 4;
							break;
						default:
							if (false)
							{
							}
							num = 6;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00C9;
							case 1:
								pdfPen = PdfPens.ᜀ(KnownColor.LightSlateGray);
								num = 0;
								continue;
							case 2:
								goto IL_00AE;
							case 3:
								goto IL_00D6;
							case 4:
								pdfPen = PdfPens.ᜀ[KnownColor.LightSlateGray] as PdfPen;
								num = 2;
								continue;
							case 5:
								if (pdfPen == null)
								{
									num = 1;
									continue;
								}
								goto IL_00C9;
							case 6:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.LightSlateGray))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							}
							break;
							IL_00AE:
							num = 5;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 3;
						}
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightSteelBlue default pen.
		/// </summary>
		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06006F8E RID: 28558 RVA: 0x005A95C8 File Offset: 0x005A85C8
		public static PdfPen LightSteelBlue
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						if (true)
						{
						}
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0073:
							num = 1;
							break;
						default:
							if (false)
							{
							}
							num = 3;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.LightSteelBlue);
								num = 2;
								continue;
							case 1:
								pdfPen = PdfPens.ᜀ[KnownColor.LightSteelBlue] as PdfPen;
								num = 4;
								continue;
							case 2:
								goto IL_00D1;
							case 3:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.LightSteelBlue))
								{
									goto IL_0073;
								}
								goto IL_00B6;
							case 4:
								goto IL_00B6;
							case 5:
								goto IL_00DE;
							case 6:
								if (pdfPen == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D1;
							}
							break;
							IL_00B6:
							num = 6;
							continue;
							IL_00D1:
							pdfPen2 = pdfPen;
							num = 5;
						}
					}
					IL_00DE:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LightYellow default pen.
		/// </summary>
		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06006F8F RID: 28559 RVA: 0x005A96D8 File Offset: 0x005A86D8
		public static PdfPen LightYellow
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 0;
							break;
						default:
							if (false)
							{
							}
							num = 3;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ[KnownColor.LightYellow] as PdfPen;
								num = 6;
								continue;
							case 1:
								goto IL_00C9;
							case 2:
								if (pdfPen == null)
								{
									num = 4;
									continue;
								}
								goto IL_00C9;
							case 3:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.LightYellow))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.LightYellow);
								num = 1;
								continue;
							case 5:
								goto IL_00D6;
							case 6:
								goto IL_00AE;
							}
							break;
							IL_00AE:
							num = 2;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 5;
						}
					}
					IL_00D6:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Lime default pen.
		/// </summary>
		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06006F90 RID: 28560 RVA: 0x005A97E8 File Offset: 0x005A87E8
		public static PdfPen Lime
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 3;
							break;
						default:
							if (false)
							{
							}
							num = 6;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00AE;
							case 1:
								goto IL_00D6;
							case 2:
								pdfPen = PdfPens.ᜀ(KnownColor.Lime);
								num = 4;
								continue;
							case 3:
								pdfPen = PdfPens.ᜀ[KnownColor.Lime] as PdfPen;
								num = 0;
								continue;
							case 4:
								goto IL_00C9;
							case 5:
								if (pdfPen == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 6:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.Lime))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							}
							break;
							IL_00AE:
							num = 5;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00D6:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the LimeGreen default pen.
		/// </summary>
		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06006F91 RID: 28561 RVA: 0x005A98F8 File Offset: 0x005A88F8
		public static PdfPen LimeGreen
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 4;
							break;
						default:
							if (false)
							{
							}
							num = 1;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00AE;
							case 1:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.LimeGreen))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							case 2:
								if (pdfPen == null)
								{
									num = 5;
									continue;
								}
								goto IL_00D1;
							case 3:
								goto IL_00DE;
							case 4:
								pdfPen = PdfPens.ᜀ[KnownColor.LimeGreen] as PdfPen;
								num = 0;
								continue;
							case 5:
								if (true)
								{
								}
								pdfPen = PdfPens.ᜀ(KnownColor.LimeGreen);
								num = 6;
								continue;
							case 6:
								goto IL_00D1;
							}
							break;
							IL_00AE:
							num = 2;
							continue;
							IL_00D1:
							pdfPen2 = pdfPen;
							num = 3;
						}
					}
					IL_00DE:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Linen default pen.
		/// </summary>
		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06006F92 RID: 28562 RVA: 0x005A9A08 File Offset: 0x005A8A08
		public static PdfPen Linen
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0073:
							num = 1;
							break;
						default:
							if (false)
							{
							}
							num = 3;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfPen == null)
								{
									num = 4;
									continue;
								}
								goto IL_00D1;
							case 1:
								pdfPen = PdfPens.ᜀ[KnownColor.Linen] as PdfPen;
								num = 5;
								continue;
							case 2:
								goto IL_00DE;
							case 3:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.Linen))
								{
									goto IL_0073;
								}
								goto IL_00B6;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.Linen);
								num = 6;
								continue;
							case 5:
								goto IL_00B6;
							case 6:
								goto IL_00D1;
							}
							break;
							IL_00B6:
							num = 0;
							continue;
							IL_00D1:
							pdfPen2 = pdfPen;
							num = 2;
						}
					}
					IL_00DE:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Magenta default pen.
		/// </summary>
		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06006F93 RID: 28563 RVA: 0x005A9B18 File Offset: 0x005A8B18
		public static PdfPen Magenta
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 2;
							break;
						default:
							if (false)
							{
							}
							num = 5;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (true)
								{
								}
								pdfPen = PdfPens.ᜀ(KnownColor.Magenta);
								num = 3;
								continue;
							case 1:
								if (pdfPen == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D1;
							case 2:
								pdfPen = PdfPens.ᜀ[KnownColor.Magenta] as PdfPen;
								num = 4;
								continue;
							case 3:
								goto IL_00D1;
							case 4:
								goto IL_00B6;
							case 5:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.Magenta))
								{
									goto IL_006B;
								}
								goto IL_00B6;
							case 6:
								goto IL_00DE;
							}
							break;
							IL_00B6:
							num = 1;
							continue;
							IL_00D1:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00DE:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Maroon default pen.
		/// </summary>
		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06006F94 RID: 28564 RVA: 0x005A9C28 File Offset: 0x005A8C28
		public static PdfPen Maroon
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						if (true)
						{
						}
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0073:
							num = 6;
							break;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfPen == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D1;
							case 1:
								goto IL_00D1;
							case 2:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.Maroon))
								{
									goto IL_0073;
								}
								goto IL_00B6;
							case 3:
								pdfPen = PdfPens.ᜀ(KnownColor.Maroon);
								num = 1;
								continue;
							case 4:
								goto IL_00DE;
							case 5:
								goto IL_00B6;
							case 6:
								pdfPen = PdfPens.ᜀ[KnownColor.Maroon] as PdfPen;
								num = 5;
								continue;
							}
							break;
							IL_00B6:
							num = 0;
							continue;
							IL_00D1:
							pdfPen2 = pdfPen;
							num = 4;
						}
					}
					IL_00DE:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumAquamarine default pen.
		/// </summary>
		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06006F95 RID: 28565 RVA: 0x005A9D38 File Offset: 0x005A8D38
		public static PdfPen MediumAquamarine
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0073:
							num = 2;
							break;
						default:
							if (false)
							{
							}
							num = 5;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.MediumAquamarine);
								num = 6;
								continue;
							case 1:
								goto IL_00DE;
							case 2:
								pdfPen = PdfPens.ᜀ[KnownColor.MediumAquamarine] as PdfPen;
								num = 4;
								continue;
							case 3:
								if (pdfPen == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D1;
							case 4:
								goto IL_00B6;
							case 5:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumAquamarine))
								{
									goto IL_0073;
								}
								goto IL_00B6;
							case 6:
								goto IL_00D1;
							}
							break;
							IL_00B6:
							num = 3;
							continue;
							IL_00D1:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00DE:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumBlue default pen.
		/// </summary>
		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06006F96 RID: 28566 RVA: 0x005A9E48 File Offset: 0x005A8E48
		public static PdfPen MediumBlue
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0073:
							num = 3;
							break;
						default:
							if (false)
							{
							}
							num = 0;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumBlue))
								{
									goto IL_0073;
								}
								goto IL_00B6;
							case 1:
								if (pdfPen == null)
								{
									num = 6;
									continue;
								}
								goto IL_00D1;
							case 2:
								goto IL_00D1;
							case 3:
								pdfPen = PdfPens.ᜀ[KnownColor.MediumBlue] as PdfPen;
								num = 4;
								continue;
							case 4:
								goto IL_00B6;
							case 5:
								goto IL_00DE;
							case 6:
								pdfPen = PdfPens.ᜀ(KnownColor.MediumBlue);
								num = 2;
								continue;
							}
							break;
							IL_00B6:
							num = 1;
							continue;
							IL_00D1:
							pdfPen2 = pdfPen;
							num = 5;
						}
					}
					IL_00DE:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumOrchid default pen.
		/// </summary>
		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06006F97 RID: 28567 RVA: 0x005A9F58 File Offset: 0x005A8F58
		public static PdfPen MediumOrchid
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 5;
							break;
						default:
							if (false)
							{
							}
							num = 6;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.MediumOrchid);
								num = 3;
								continue;
							case 1:
								goto IL_00AE;
							case 2:
								if (pdfPen == null)
								{
									num = 0;
									continue;
								}
								goto IL_00C9;
							case 3:
								goto IL_00C9;
							case 4:
								goto IL_00D6;
							case 5:
								pdfPen = PdfPens.ᜀ[KnownColor.MediumOrchid] as PdfPen;
								num = 1;
								continue;
							case 6:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumOrchid))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							}
							break;
							IL_00AE:
							num = 2;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 4;
						}
					}
					IL_00D6:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumPurple default pen.
		/// </summary>
		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06006F98 RID: 28568 RVA: 0x005AA068 File Offset: 0x005A9068
		public static PdfPen MediumPurple
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 5;
							break;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00AE;
							case 1:
								goto IL_00C9;
							case 2:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumPurple))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							case 3:
								if (pdfPen == null)
								{
									num = 6;
									continue;
								}
								goto IL_00C9;
							case 4:
								goto IL_00D6;
							case 5:
								pdfPen = PdfPens.ᜀ[KnownColor.MediumPurple] as PdfPen;
								num = 0;
								continue;
							case 6:
								pdfPen = PdfPens.ᜀ(KnownColor.MediumPurple);
								num = 1;
								continue;
							}
							break;
							IL_00AE:
							num = 3;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 4;
						}
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumSeaGreen default pen.
		/// </summary>
		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06006F99 RID: 28569 RVA: 0x005AA178 File Offset: 0x005A9178
		public static PdfPen MediumSeaGreen
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 3;
							break;
						default:
							if (false)
							{
							}
							num = 4;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfPen == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 1:
								goto IL_00C9;
							case 2:
								pdfPen = PdfPens.ᜀ(KnownColor.MediumSeaGreen);
								num = 1;
								continue;
							case 3:
								pdfPen = PdfPens.ᜀ[KnownColor.MediumSeaGreen] as PdfPen;
								num = 5;
								continue;
							case 4:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumSeaGreen))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							case 5:
								goto IL_00AE;
							case 6:
								goto IL_00D6;
							}
							break;
							IL_00AE:
							num = 0;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00D6:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumSlateBlue default pen.
		/// </summary>
		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06006F9A RID: 28570 RVA: 0x005AA288 File Offset: 0x005A9288
		public static PdfPen MediumSlateBlue
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 3;
							break;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.MediumSlateBlue);
								num = 1;
								continue;
							case 1:
								goto IL_00C9;
							case 2:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumSlateBlue))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							case 3:
								pdfPen = PdfPens.ᜀ[KnownColor.MediumSlateBlue] as PdfPen;
								num = 4;
								continue;
							case 4:
								goto IL_00AE;
							case 5:
								goto IL_00D6;
							case 6:
								if (pdfPen == null)
								{
									num = 0;
									continue;
								}
								goto IL_00C9;
							}
							break;
							IL_00AE:
							num = 6;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 5;
						}
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumSpringGreen default pen.
		/// </summary>
		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06006F9B RID: 28571 RVA: 0x005AA398 File Offset: 0x005A9398
		public static PdfPen MediumSpringGreen
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_006B:
							num = 5;
							break;
						default:
							if (false)
							{
							}
							num = 3;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00AE;
							case 1:
								if (pdfPen == null)
								{
									num = 4;
									continue;
								}
								goto IL_00C9;
							case 2:
								goto IL_00C9;
							case 3:
								if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumSpringGreen))
								{
									goto IL_006B;
								}
								goto IL_00AE;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.MediumSpringGreen);
								num = 2;
								continue;
							case 5:
								pdfPen = PdfPens.ᜀ[KnownColor.MediumSpringGreen] as PdfPen;
								num = 0;
								continue;
							case 6:
								goto IL_00D6;
							}
							break;
							IL_00AE:
							num = 1;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumTurquoise default pen.
		/// </summary>
		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06006F9C RID: 28572 RVA: 0x005AA4A8 File Offset: 0x005A94A8
		public static PdfPen MediumTurquoise
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0073:
							num = 2;
							break;
						default:
							if (false)
							{
							}
							num = 1;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.MediumTurquoise);
								num = 5;
								continue;
							case 1:
								if (true)
								{
								}
								if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumTurquoise))
								{
									goto IL_0073;
								}
								goto IL_00B6;
							case 2:
								pdfPen = PdfPens.ᜀ[KnownColor.MediumTurquoise] as PdfPen;
								num = 6;
								continue;
							case 3:
								goto IL_00DE;
							case 4:
								if (pdfPen == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D1;
							case 5:
								goto IL_00D1;
							case 6:
								goto IL_00B6;
							}
							break;
							IL_00B6:
							num = 4;
							continue;
							IL_00D1:
							pdfPen2 = pdfPen;
							num = 3;
						}
					}
					IL_00DE:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MediumVioletRed default pen.
		/// </summary>
		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06006F9D RID: 28573 RVA: 0x005AA5B8 File Offset: 0x005A95B8
		public static PdfPen MediumVioletRed
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00C3;
								case 1:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00C3;
								case 2:
									goto IL_00D0;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.MediumVioletRed);
									num = 0;
									continue;
								case 4:
									goto IL_00A8;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.MediumVioletRed))
									{
										num = 6;
										continue;
									}
									goto IL_00A8;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.MediumVioletRed] as PdfPen;
									num = 4;
									continue;
								}
								break;
								IL_00A8:
								num = 1;
								continue;
								IL_00C3:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00D0:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MidnightBlue default pen.
		/// </summary>
		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06006F9E RID: 28574 RVA: 0x005AA6C4 File Offset: 0x005A96C4
		public static PdfPen MidnightBlue
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00BA;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.MidnightBlue))
									{
										num = 2;
										continue;
									}
									goto IL_00BA;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.MidnightBlue] as PdfPen;
									num = 0;
									continue;
								case 3:
									goto IL_00E2;
								case 4:
									goto IL_00D5;
								case 5:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00D5;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.MidnightBlue);
									num = 4;
									continue;
								}
								break;
								IL_00BA:
								num = 5;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MintCream default pen.
		/// </summary>
		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06006F9F RID: 28575 RVA: 0x005AA7D0 File Offset: 0x005A97D0
		public static PdfPen MintCream
		{
			get
			{
				PdfPen pdfPen2;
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
					Dictionary<object, object> dictionary;
					Monitor.Enter(dictionary = PdfPens.ᜀ);
					try
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00DA;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.MintCream))
									{
										num = 2;
										continue;
									}
									goto IL_00B2;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.MintCream] as PdfPen;
									num = 6;
									continue;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.MintCream);
									num = 4;
									continue;
								case 4:
									goto IL_00CD;
								case 5:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00CD;
								case 6:
									goto IL_00B2;
								}
								break;
								IL_00B2:
								num = 5;
								continue;
								IL_00CD:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00DA:;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(dictionary);
					}
					break;
				}
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the MistyRose default pen.
		/// </summary>
		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06006FA0 RID: 28576 RVA: 0x005AA8DC File Offset: 0x005A98DC
		public static PdfPen MistyRose
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D5;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.MistyRose);
									num = 0;
									continue;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.MistyRose))
									{
										num = 6;
										continue;
									}
									goto IL_00BA;
								case 3:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00D5;
								case 4:
									goto IL_00BA;
								case 5:
									goto IL_00E2;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.MistyRose] as PdfPen;
									num = 4;
									continue;
								}
								break;
								IL_00BA:
								num = 3;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Moccasin default pen.
		/// </summary>
		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06006FA1 RID: 28577 RVA: 0x005AA9E8 File Offset: 0x005A99E8
		public static PdfPen Moccasin
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00C3;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Moccasin))
									{
										num = 3;
										continue;
									}
									goto IL_00A8;
								case 2:
									goto IL_00D0;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.Moccasin] as PdfPen;
									num = 6;
									continue;
								case 4:
									goto IL_00C3;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.Moccasin);
									num = 4;
									continue;
								case 6:
									goto IL_00A8;
								}
								break;
								IL_00A8:
								num = 0;
								continue;
								IL_00C3:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00D0:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the NavajoWhite default pen.
		/// </summary>
		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06006FA2 RID: 28578 RVA: 0x005AAAF4 File Offset: 0x005A9AF4
		public static PdfPen NavajoWhite
		{
			get
			{
				PdfPen pdfPen2;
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
					Dictionary<object, object> dictionary;
					Monitor.Enter(dictionary = PdfPens.ᜀ);
					try
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.NavajoWhite] as PdfPen;
									num = 1;
									continue;
								case 1:
									goto IL_00B2;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.NavajoWhite))
									{
										num = 0;
										continue;
									}
									goto IL_00B2;
								case 3:
									goto IL_00DA;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.NavajoWhite);
									num = 5;
									continue;
								case 5:
									goto IL_00CD;
								case 6:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CD;
								}
								break;
								IL_00B2:
								num = 6;
								continue;
								IL_00CD:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00DA:;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(dictionary);
					}
					break;
				}
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Navy default pen.
		/// </summary>
		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06006FA3 RID: 28579 RVA: 0x005AAC00 File Offset: 0x005A9C00
		public static PdfPen Navy
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E5;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.Navy);
									num = 6;
									continue;
								case 2:
									if (true)
									{
									}
									pdfPen = PdfPens.ᜀ[KnownColor.Navy] as PdfPen;
									num = 4;
									continue;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Navy))
									{
										num = 2;
										continue;
									}
									goto IL_00BD;
								case 4:
									goto IL_00BD;
								case 5:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00D8;
								case 6:
									goto IL_00D8;
								}
								break;
								IL_00BD:
								num = 5;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00E5:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the OldLace default pen.
		/// </summary>
		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06006FA4 RID: 28580 RVA: 0x005AAD0C File Offset: 0x005A9D0C
		public static PdfPen OldLace
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00D5;
								case 1:
									goto IL_00BA;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.OldLace);
									num = 3;
									continue;
								case 3:
									goto IL_00D5;
								case 4:
									goto IL_00E2;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.OldLace))
									{
										num = 6;
										continue;
									}
									goto IL_00BA;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.OldLace] as PdfPen;
									num = 1;
									continue;
								}
								break;
								IL_00BA:
								num = 0;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Olive default pen.
		/// </summary>
		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06006FA5 RID: 28581 RVA: 0x005AAE18 File Offset: 0x005A9E18
		public static PdfPen Olive
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.Olive);
									num = 3;
									continue;
								case 1:
									pdfPen = PdfPens.ᜀ[KnownColor.Olive] as PdfPen;
									if (true)
									{
									}
									num = 4;
									continue;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Olive))
									{
										num = 1;
										continue;
									}
									goto IL_00BD;
								case 3:
									goto IL_00D8;
								case 4:
									goto IL_00BD;
								case 5:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00D8;
								case 6:
									goto IL_00E5;
								}
								break;
								IL_00BD:
								num = 5;
								continue;
								IL_00D8:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
						IL_00E5:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the OliveDrab default pen.
		/// </summary>
		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06006FA6 RID: 28582 RVA: 0x005AAF24 File Offset: 0x005A9F24
		public static PdfPen OliveDrab
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.OliveDrab))
									{
										num = 2;
										continue;
									}
									goto IL_00BA;
								case 1:
									goto IL_00D5;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.OliveDrab] as PdfPen;
									num = 4;
									continue;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.OliveDrab);
									num = 1;
									continue;
								case 4:
									goto IL_00BA;
								case 5:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00D5;
								case 6:
									goto IL_00E2;
								}
								break;
								IL_00BA:
								num = 5;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Orange default pen.
		/// </summary>
		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06006FA7 RID: 28583 RVA: 0x005AB030 File Offset: 0x005AA030
		public static PdfPen Orange
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00BA;
								case 1:
									goto IL_00E2;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.Orange);
									num = 4;
									continue;
								case 3:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00D5;
								case 4:
									goto IL_00D5;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.Orange] as PdfPen;
									num = 0;
									continue;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Orange))
									{
										num = 5;
										continue;
									}
									goto IL_00BA;
								}
								break;
								IL_00BA:
								num = 3;
								continue;
								IL_00D5:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00E2:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the OrangeRed default pen.
		/// </summary>
		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06006FA8 RID: 28584 RVA: 0x005AB13C File Offset: 0x005AA13C
		public static PdfPen OrangeRed
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.OrangeRed] as PdfPen;
									num = 3;
									continue;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.OrangeRed))
									{
										num = 0;
										continue;
									}
									goto IL_00C6;
								case 2:
									goto IL_00E1;
								case 3:
									goto IL_00C6;
								case 4:
									goto IL_00EE;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.OrangeRed);
									num = 2;
									continue;
								case 6:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00E1;
								}
								break;
								IL_00C6:
								num = 6;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 4;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Orchid default pen.
		/// </summary>
		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06006FA9 RID: 28585 RVA: 0x005AB254 File Offset: 0x005AA254
		public static PdfPen Orchid
		{
			get
			{
				PdfPen pdfPen2;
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
					Dictionary<object, object> dictionary;
					Monitor.Enter(dictionary = PdfPens.ᜀ);
					try
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.Orchid] as PdfPen;
									num = 2;
									continue;
								case 1:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00D9;
								case 2:
									goto IL_00BE;
								case 3:
									goto IL_00D9;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.Orchid);
									num = 3;
									continue;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Orchid))
									{
										num = 0;
										continue;
									}
									goto IL_00BE;
								case 6:
									goto IL_00E6;
								}
								break;
								IL_00BE:
								num = 1;
								continue;
								IL_00D9:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
						IL_00E6:;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(dictionary);
					}
					break;
				}
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the PaleGoldenrod default pen.
		/// </summary>
		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06006FAA RID: 28586 RVA: 0x005AB36C File Offset: 0x005AA36C
		public static PdfPen PaleGoldenrod
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00C6;
								case 1:
									goto IL_00EE;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.PaleGoldenrod);
									num = 5;
									continue;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.PaleGoldenrod))
									{
										num = 4;
										continue;
									}
									goto IL_00C6;
								case 4:
									pdfPen = PdfPens.ᜀ[KnownColor.PaleGoldenrod] as PdfPen;
									num = 0;
									continue;
								case 5:
									goto IL_00E1;
								case 6:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00E1;
								}
								break;
								IL_00C6:
								num = 6;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the PaleGreen default pen.
		/// </summary>
		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06006FAB RID: 28587 RVA: 0x005AB484 File Offset: 0x005AA484
		public static PdfPen PaleGreen
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.PaleGreen] as PdfPen;
									num = 2;
									continue;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.PaleGreen))
									{
										num = 0;
										continue;
									}
									goto IL_00C6;
								case 2:
									goto IL_00C6;
								case 3:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00E1;
								case 4:
									goto IL_00E1;
								case 5:
									goto IL_00EE;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.PaleGreen);
									num = 4;
									continue;
								}
								break;
								IL_00C6:
								num = 3;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the PaleTurquoise default pen.
		/// </summary>
		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06006FAC RID: 28588 RVA: 0x005AB59C File Offset: 0x005AA59C
		public static PdfPen PaleTurquoise
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ[KnownColor.PaleTurquoise] as PdfPen;
									num = 2;
									continue;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.PaleTurquoise);
									num = 6;
									continue;
								case 2:
									goto IL_00B4;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.PaleTurquoise))
									{
										num = 0;
										continue;
									}
									goto IL_00B4;
								case 4:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00CF;
								case 5:
									goto IL_00DC;
								case 6:
									goto IL_00CF;
								}
								break;
								IL_00B4:
								num = 4;
								continue;
								IL_00CF:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00DC:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the PaleVioletRed default pen.
		/// </summary>
		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06006FAD RID: 28589 RVA: 0x005AB6B4 File Offset: 0x005AA6B4
		public static PdfPen PaleVioletRed
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							if (true)
							{
							}
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00EE;
								case 1:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00E1;
								case 2:
									goto IL_00E1;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.PaleVioletRed);
									num = 2;
									continue;
								case 4:
									pdfPen = PdfPens.ᜀ[KnownColor.PaleVioletRed] as PdfPen;
									num = 6;
									continue;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.PaleVioletRed))
									{
										num = 4;
										continue;
									}
									goto IL_00C6;
								case 6:
									goto IL_00C6;
								}
								break;
								IL_00C6:
								num = 1;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the PapayaWhip default pen.
		/// </summary>
		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06006FAE RID: 28590 RVA: 0x005AB7CC File Offset: 0x005AA7CC
		public static PdfPen PapayaWhip
		{
			get
			{
				PdfPen pdfPen2;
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
					Dictionary<object, object> dictionary;
					Monitor.Enter(dictionary = PdfPens.ᜀ);
					try
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00D9;
								case 1:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.PapayaWhip))
									{
										num = 3;
										continue;
									}
									goto IL_00BE;
								case 2:
									goto IL_00E6;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.PapayaWhip] as PdfPen;
									num = 4;
									continue;
								case 4:
									goto IL_00BE;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.PapayaWhip);
									num = 6;
									continue;
								case 6:
									goto IL_00D9;
								}
								break;
								IL_00BE:
								num = 0;
								continue;
								IL_00D9:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00E6:;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(dictionary);
					}
					break;
				}
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the PeachPuff default pen.
		/// </summary>
		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06006FAF RID: 28591 RVA: 0x005AB8E4 File Offset: 0x005AA8E4
		public static PdfPen PeachPuff
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00EE;
								case 1:
									goto IL_00E1;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.PeachPuff] as PdfPen;
									num = 4;
									continue;
								case 3:
									pdfPen = PdfPens.ᜀ(KnownColor.PeachPuff);
									num = 1;
									continue;
								case 4:
									goto IL_00C6;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.PeachPuff))
									{
										num = 2;
										continue;
									}
									goto IL_00C6;
								case 6:
									if (pdfPen == null)
									{
										num = 3;
										continue;
									}
									goto IL_00E1;
								}
								break;
								IL_00C6:
								num = 6;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Peru default pen.
		/// </summary>
		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06006FB0 RID: 28592 RVA: 0x005AB9FC File Offset: 0x005AA9FC
		public static PdfPen Peru
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00E1;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.Peru);
									num = 5;
									continue;
								case 2:
									goto IL_00EE;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.Peru] as PdfPen;
									num = 6;
									continue;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Peru))
									{
										num = 3;
										continue;
									}
									goto IL_00C6;
								case 5:
									goto IL_00E1;
								case 6:
									goto IL_00C6;
								}
								break;
								IL_00C6:
								num = 0;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Pink default pen.
		/// </summary>
		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06006FB1 RID: 28593 RVA: 0x005ABB14 File Offset: 0x005AAB14
		public static PdfPen Pink
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00E1;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.Pink);
									num = 2;
									continue;
								case 2:
									goto IL_00E1;
								case 3:
									goto IL_00C6;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Pink))
									{
										num = 6;
										continue;
									}
									goto IL_00C6;
								case 5:
									goto IL_00EE;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.Pink] as PdfPen;
									num = 3;
									continue;
								}
								break;
								IL_00C6:
								num = 0;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Plum default pen.
		/// </summary>
		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06006FB2 RID: 28594 RVA: 0x005ABC2C File Offset: 0x005AAC2C
		public static PdfPen Plum
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00E1;
								case 1:
									goto IL_00EE;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.Plum] as PdfPen;
									num = 3;
									continue;
								case 3:
									goto IL_00C6;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Plum))
									{
										num = 2;
										continue;
									}
									goto IL_00C6;
								case 5:
									goto IL_00E1;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.Plum);
									num = 5;
									continue;
								}
								break;
								IL_00C6:
								num = 0;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the PowderBlue default pen.
		/// </summary>
		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06006FB3 RID: 28595 RVA: 0x005ABD44 File Offset: 0x005AAD44
		public static PdfPen PowderBlue
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D9;
								case 1:
									goto IL_00BE;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.PowderBlue] as PdfPen;
									num = 1;
									continue;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.PowderBlue))
									{
										num = 2;
										continue;
									}
									goto IL_00BE;
								case 4:
									if (pdfPen == null)
									{
										num = 5;
										continue;
									}
									goto IL_00D9;
								case 5:
									pdfPen = PdfPens.ᜀ(KnownColor.PowderBlue);
									num = 0;
									continue;
								case 6:
									goto IL_00E6;
								}
								break;
								IL_00BE:
								num = 4;
								continue;
								IL_00D9:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
						IL_00E6:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Purple default pen.
		/// </summary>
		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06006FB4 RID: 28596 RVA: 0x005ABE5C File Offset: 0x005AAE5C
		public static PdfPen Purple
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E1;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.Purple);
									num = 0;
									continue;
								case 2:
									goto IL_00EE;
								case 3:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00E1;
								case 4:
									goto IL_00C6;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.Purple] as PdfPen;
									num = 4;
									continue;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Purple))
									{
										num = 5;
										continue;
									}
									goto IL_00C6;
								}
								break;
								IL_00C6:
								num = 3;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Red default pen.
		/// </summary>
		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06006FB5 RID: 28597 RVA: 0x005ABF74 File Offset: 0x005AAF74
		public static PdfPen Red
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (true)
									{
									}
									pdfPen = PdfPens.ᜀ(KnownColor.Red);
									num = 2;
									continue;
								case 1:
									goto IL_00BE;
								case 2:
									goto IL_00E1;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.Red] as PdfPen;
									num = 1;
									continue;
								case 4:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Red))
									{
										num = 3;
										continue;
									}
									goto IL_00BE;
								case 5:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00E1;
								case 6:
									goto IL_00EE;
								}
								break;
								IL_00BE:
								num = 5;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 6;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the RosyBrown default pen.
		/// </summary>
		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06006FB6 RID: 28598 RVA: 0x005AC08C File Offset: 0x005AB08C
		public static PdfPen RosyBrown
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00EE;
								case 1:
									goto IL_00C6;
								case 2:
									pdfPen = PdfPens.ᜀ(KnownColor.RosyBrown);
									num = 5;
									continue;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.RosyBrown))
									{
										num = 6;
										continue;
									}
									goto IL_00C6;
								case 4:
									if (pdfPen == null)
									{
										num = 2;
										continue;
									}
									goto IL_00E1;
								case 5:
									goto IL_00E1;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.RosyBrown] as PdfPen;
									num = 1;
									continue;
								}
								break;
								IL_00C6:
								num = 4;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the RoyalBlue default pen.
		/// </summary>
		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06006FB7 RID: 28599 RVA: 0x005AC1A4 File Offset: 0x005AB1A4
		public static PdfPen RoyalBlue
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00BE;
								case 1:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00D9;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.RoyalBlue))
									{
										num = 3;
										continue;
									}
									goto IL_00BE;
								case 3:
									pdfPen = PdfPens.ᜀ[KnownColor.RoyalBlue] as PdfPen;
									num = 0;
									continue;
								case 4:
									goto IL_00D9;
								case 5:
									goto IL_00E6;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.RoyalBlue);
									num = 4;
									continue;
								}
								break;
								IL_00BE:
								num = 1;
								continue;
								IL_00D9:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00E6:;
					}
					break;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SaddleBrown default pen.
		/// </summary>
		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06006FB8 RID: 28600 RVA: 0x005AC2BC File Offset: 0x005AB2BC
		public static PdfPen SaddleBrown
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00C6;
								case 1:
									pdfPen = PdfPens.ᜀ[KnownColor.SaddleBrown] as PdfPen;
									num = 0;
									continue;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.SaddleBrown))
									{
										num = 1;
										continue;
									}
									goto IL_00C6;
								case 3:
									goto IL_00E1;
								case 4:
									if (pdfPen == null)
									{
										num = 6;
										continue;
									}
									goto IL_00E1;
								case 5:
									goto IL_00EE;
								case 6:
									pdfPen = PdfPens.ᜀ(KnownColor.SaddleBrown);
									num = 3;
									continue;
								}
								break;
								IL_00C6:
								num = 4;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Salmon default pen.
		/// </summary>
		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06006FB9 RID: 28601 RVA: 0x005AC3D4 File Offset: 0x005AB3D4
		public static PdfPen Salmon
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00EE;
								case 1:
									goto IL_00E1;
								case 2:
									pdfPen = PdfPens.ᜀ[KnownColor.Salmon] as PdfPen;
									num = 6;
									continue;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Salmon))
									{
										num = 2;
										continue;
									}
									goto IL_00C6;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.Salmon);
									num = 1;
									continue;
								case 5:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00E1;
								case 6:
									goto IL_00C6;
								}
								break;
								IL_00C6:
								num = 5;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SandyBrown default pen.
		/// </summary>
		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06006FBA RID: 28602 RVA: 0x005AC4EC File Offset: 0x005AB4EC
		public static PdfPen SandyBrown
		{
			get
			{
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.SandyBrown);
									num = 4;
									continue;
								case 1:
									goto IL_00C6;
								case 2:
									goto IL_00EE;
								case 3:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00E1;
								case 4:
									if (true)
									{
									}
									goto IL_00E1;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.SandyBrown] as PdfPen;
									num = 1;
									continue;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.SandyBrown))
									{
										num = 5;
										continue;
									}
									goto IL_00C6;
								}
								break;
								IL_00C6:
								num = 3;
								continue;
								IL_00E1:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00EE:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SeaGreen default pen.
		/// </summary>
		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06006FBB RID: 28603 RVA: 0x005AC604 File Offset: 0x005AB604
		public static PdfPen SeaGreen
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfPen = PdfPens.ᜀ(KnownColor.SeaGreen);
								num = 1;
								continue;
							case 1:
								goto IL_00DA;
							case 2:
								goto IL_00E7;
							case 3:
								goto IL_007E;
							case 4:
								goto IL_00BF;
							case 5:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.SeaGreen))
								{
									goto IL_00BF;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_007E;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 6:
								if (pdfPen == null)
								{
									num = 0;
									continue;
								}
								goto IL_00DA;
							}
							break;
							IL_007E:
							pdfPen = PdfPens.ᜀ[KnownColor.SeaGreen] as PdfPen;
							num = 4;
							continue;
							IL_00BF:
							num = 6;
							continue;
							IL_00DA:
							pdfPen2 = pdfPen;
							num = 2;
						}
					}
					IL_00E7:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SeaShell default pen.
		/// </summary>
		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06006FBC RID: 28604 RVA: 0x005AC71C File Offset: 0x005AB71C
		public static PdfPen SeaShell
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.SeaShell))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								break;
							case 1:
								goto IL_00B7;
							case 2:
								goto IL_0076;
							case 3:
								if (pdfPen == null)
								{
									num = 6;
									continue;
								}
								goto IL_00D2;
							case 4:
								goto IL_00DF;
							case 5:
								goto IL_00D2;
							case 6:
								pdfPen = PdfPens.ᜀ(KnownColor.SeaShell);
								num = 5;
								continue;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.SeaShell] as PdfPen;
							num = 1;
							continue;
							IL_00B7:
							num = 3;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 4;
						}
					}
					IL_00DF:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Sienna default pen.
		/// </summary>
		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06006FBD RID: 28605 RVA: 0x005AC834 File Offset: 0x005AB834
		public static PdfPen Sienna
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D2;
							case 1:
								goto IL_00DF;
							case 2:
								goto IL_0076;
							case 3:
								goto IL_00B7;
							case 4:
								if (pdfPen == null)
								{
									num = 6;
									continue;
								}
								goto IL_00D2;
							case 5:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Sienna))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								break;
							case 6:
								pdfPen = PdfPens.ᜀ(KnownColor.Sienna);
								num = 0;
								continue;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.Sienna] as PdfPen;
							num = 3;
							continue;
							IL_00B7:
							num = 4;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00DF:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Silver default pen.
		/// </summary>
		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06006FBE RID: 28606 RVA: 0x005AC94C File Offset: 0x005AB94C
		public static PdfPen Silver
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00BF;
							case 1:
								goto IL_00E7;
							case 2:
								pdfPen = PdfPens.ᜀ(KnownColor.Silver);
								num = 5;
								continue;
							case 3:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Silver))
								{
									goto IL_00BF;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_007E;
								default:
									if (false)
									{
									}
									num = 4;
									continue;
								}
								break;
							case 4:
								goto IL_007E;
							case 5:
								goto IL_00DA;
							case 6:
								if (pdfPen == null)
								{
									num = 2;
									continue;
								}
								goto IL_00DA;
							}
							break;
							IL_007E:
							pdfPen = PdfPens.ᜀ[KnownColor.Silver] as PdfPen;
							num = 0;
							continue;
							IL_00BF:
							num = 6;
							continue;
							IL_00DA:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00E7:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SkyBlue default pen.
		/// </summary>
		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06006FBF RID: 28607 RVA: 0x005ACA64 File Offset: 0x005ABA64
		public static PdfPen SkyBlue
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					if (true)
					{
					}
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00BF;
							case 1:
								goto IL_007E;
							case 2:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.SkyBlue))
								{
									goto IL_00BF;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_007E;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							case 3:
								if (pdfPen == null)
								{
									num = 4;
									continue;
								}
								goto IL_00DA;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.SkyBlue);
								num = 6;
								continue;
							case 5:
								goto IL_00E7;
							case 6:
								goto IL_00DA;
							}
							break;
							IL_007E:
							pdfPen = PdfPens.ᜀ[KnownColor.SkyBlue] as PdfPen;
							num = 0;
							continue;
							IL_00BF:
							num = 3;
							continue;
							IL_00DA:
							pdfPen2 = pdfPen;
							num = 5;
						}
					}
					IL_00E7:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SlateBlue default pen.
		/// </summary>
		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06006FC0 RID: 28608 RVA: 0x005ACB7C File Offset: 0x005ABB7C
		public static PdfPen SlateBlue
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D2;
							case 1:
								if (pdfPen == null)
								{
									num = 4;
									continue;
								}
								goto IL_00D2;
							case 2:
								goto IL_00DF;
							case 3:
								goto IL_00B7;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.SlateBlue);
								num = 0;
								continue;
							case 5:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.SlateBlue))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 6;
									continue;
								}
								break;
							case 6:
								goto IL_0076;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.SlateBlue] as PdfPen;
							num = 3;
							continue;
							IL_00B7:
							num = 1;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 2;
						}
					}
					IL_00DF:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SlateGray default pen.
		/// </summary>
		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06006FC1 RID: 28609 RVA: 0x005ACC94 File Offset: 0x005ABC94
		public static PdfPen SlateGray
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B7;
							case 1:
								goto IL_00D2;
							case 2:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.SlateGray))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 4;
									continue;
								}
								break;
							case 3:
								pdfPen = PdfPens.ᜀ(KnownColor.SlateGray);
								num = 1;
								continue;
							case 4:
								goto IL_0076;
							case 5:
								goto IL_00DF;
							case 6:
								if (pdfPen == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D2;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.SlateGray] as PdfPen;
							num = 0;
							continue;
							IL_00B7:
							num = 6;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 5;
						}
					}
					IL_00DF:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Snow default pen.
		/// </summary>
		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06006FC2 RID: 28610 RVA: 0x005ACDAC File Offset: 0x005ABDAC
		public static PdfPen Snow
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						if (true)
						{
						}
						PdfPen pdfPen = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_007E;
							case 1:
								goto IL_00E7;
							case 2:
								goto IL_00DA;
							case 3:
								if (pdfPen == null)
								{
									num = 4;
									continue;
								}
								goto IL_00DA;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.Snow);
								num = 2;
								continue;
							case 5:
								goto IL_00BF;
							case 6:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Snow))
								{
									goto IL_00BF;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_007E;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							}
							break;
							IL_007E:
							pdfPen = PdfPens.ᜀ[KnownColor.Snow] as PdfPen;
							num = 5;
							continue;
							IL_00BF:
							num = 3;
							continue;
							IL_00DA:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00E7:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SpringGreen default pen.
		/// </summary>
		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06006FC3 RID: 28611 RVA: 0x005ACEC4 File Offset: 0x005ABEC4
		public static PdfPen SpringGreen
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.SpringGreen))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							case 1:
								goto IL_0076;
							case 2:
								goto IL_00DF;
							case 3:
								pdfPen = PdfPens.ᜀ(KnownColor.SpringGreen);
								num = 5;
								continue;
							case 4:
								goto IL_00B7;
							case 5:
								goto IL_00D2;
							case 6:
								if (pdfPen == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D2;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.SpringGreen] as PdfPen;
							num = 4;
							continue;
							IL_00B7:
							num = 6;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 2;
						}
					}
					IL_00DF:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the SteelBlue default pen.
		/// </summary>
		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06006FC4 RID: 28612 RVA: 0x005ACFDC File Offset: 0x005ABFDC
		public static PdfPen SteelBlue
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00E7;
							case 1:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.SteelBlue))
								{
									goto IL_00BF;
								}
								if (true)
								{
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_007E;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								break;
							case 2:
								goto IL_007E;
							case 3:
								goto IL_00DA;
							case 4:
								if (pdfPen == null)
								{
									num = 5;
									continue;
								}
								goto IL_00DA;
							case 5:
								pdfPen = PdfPens.ᜀ(KnownColor.SteelBlue);
								num = 3;
								continue;
							case 6:
								goto IL_00BF;
							}
							break;
							IL_007E:
							pdfPen = PdfPens.ᜀ[KnownColor.SteelBlue] as PdfPen;
							num = 6;
							continue;
							IL_00BF:
							num = 4;
							continue;
							IL_00DA:
							pdfPen2 = pdfPen;
							num = 0;
						}
					}
					IL_00E7:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Tan default pen.
		/// </summary>
		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06006FC5 RID: 28613 RVA: 0x005AD0F4 File Offset: 0x005AC0F4
		public static PdfPen Tan
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00DF;
							case 1:
								pdfPen = PdfPens.ᜀ(KnownColor.Tan);
								num = 4;
								continue;
							case 2:
								goto IL_00B7;
							case 3:
								goto IL_0076;
							case 4:
								goto IL_00D2;
							case 5:
								if (pdfPen == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D2;
							case 6:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Tan))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.Tan] as PdfPen;
							num = 2;
							continue;
							IL_00B7:
							num = 5;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 0;
						}
					}
					IL_00DF:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Teal default pen.
		/// </summary>
		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06006FC6 RID: 28614 RVA: 0x005AD20C File Offset: 0x005AC20C
		public static PdfPen Teal
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D2;
							case 1:
								goto IL_00DF;
							case 2:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Teal))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 6;
									continue;
								}
								break;
							case 3:
								pdfPen = PdfPens.ᜀ(KnownColor.Teal);
								num = 0;
								continue;
							case 4:
								goto IL_00B7;
							case 5:
								if (pdfPen == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D2;
							case 6:
								goto IL_0076;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.Teal] as PdfPen;
							num = 4;
							continue;
							IL_00B7:
							num = 5;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00DF:;
				}
				if (true)
				{
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Thistle default pen.
		/// </summary>
		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06006FC7 RID: 28615 RVA: 0x005AD324 File Offset: 0x005AC324
		public static PdfPen Thistle
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B7;
							case 1:
								goto IL_00D2;
							case 2:
								goto IL_0076;
							case 3:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Thistle))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								break;
							case 4:
								if (pdfPen == null)
								{
									num = 6;
									continue;
								}
								goto IL_00D2;
							case 5:
								goto IL_00DF;
							case 6:
								pdfPen = PdfPens.ᜀ(KnownColor.Thistle);
								num = 1;
								continue;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.Thistle] as PdfPen;
							num = 0;
							continue;
							IL_00B7:
							num = 4;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 5;
						}
					}
					IL_00DF:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Tomato default pen.
		/// </summary>
		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06006FC8 RID: 28616 RVA: 0x005AD43C File Offset: 0x005AC43C
		public static PdfPen Tomato
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Tomato))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0076;
								default:
									if (false)
									{
									}
									num = 4;
									continue;
								}
								break;
							case 1:
								goto IL_00D2;
							case 2:
								pdfPen = PdfPens.ᜀ(KnownColor.Tomato);
								num = 1;
								continue;
							case 3:
								goto IL_00B7;
							case 4:
								goto IL_0076;
							case 5:
								if (pdfPen == null)
								{
									num = 2;
									continue;
								}
								goto IL_00D2;
							case 6:
								goto IL_00DF;
							}
							break;
							IL_0076:
							pdfPen = PdfPens.ᜀ[KnownColor.Tomato] as PdfPen;
							num = 3;
							continue;
							IL_00B7:
							num = 5;
							continue;
							IL_00D2:
							pdfPen2 = pdfPen;
							num = 6;
						}
					}
					IL_00DF:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Transparent default pen.
		/// </summary>
		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06006FC9 RID: 28617 RVA: 0x005AD554 File Offset: 0x005AC554
		public static PdfPen Transparent
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfPens.ᜀ);
				PdfPen pdfPen2;
				try
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfPen == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 1:
								goto IL_00AE;
							case 2:
								pdfPen = PdfPens.ᜀ(KnownColor.Transparent);
								num = 6;
								continue;
							case 3:
								goto IL_00D6;
							case 4:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Transparent))
								{
									goto IL_00AE;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0073;
								default:
									if (false)
									{
									}
									num = 5;
									continue;
								}
								break;
							case 5:
								goto IL_0073;
							case 6:
								goto IL_00C9;
							}
							break;
							IL_0073:
							pdfPen = PdfPens.ᜀ[KnownColor.Transparent] as PdfPen;
							num = 1;
							continue;
							IL_00AE:
							num = 0;
							continue;
							IL_00C9:
							pdfPen2 = pdfPen;
							num = 3;
						}
					}
					IL_00D6:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Turquoise default pen.
		/// </summary>
		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06006FCA RID: 28618 RVA: 0x005AD664 File Offset: 0x005AC664
		public static PdfPen Turquoise
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00BF;
							case 1:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Turquoise))
								{
									goto IL_00BF;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_007E;
								default:
									if (false)
									{
									}
									num = 6;
									continue;
								}
								break;
							case 2:
								goto IL_00E7;
							case 3:
								goto IL_00DA;
							case 4:
								pdfPen = PdfPens.ᜀ(KnownColor.Turquoise);
								num = 3;
								continue;
							case 5:
								if (pdfPen == null)
								{
									num = 4;
									continue;
								}
								goto IL_00DA;
							case 6:
								goto IL_007E;
							}
							break;
							IL_007E:
							pdfPen = PdfPens.ᜀ[KnownColor.Turquoise] as PdfPen;
							num = 0;
							continue;
							IL_00BF:
							num = 5;
							continue;
							IL_00DA:
							pdfPen2 = pdfPen;
							num = 2;
						}
					}
					IL_00E7:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Violet default pen.
		/// </summary>
		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06006FCB RID: 28619 RVA: 0x005AD77C File Offset: 0x005AC77C
		public static PdfPen Violet
		{
			get
			{
				PdfPen pdfPen2;
				lock (PdfPens.ᜀ)
				{
					for (;;)
					{
						PdfPen pdfPen = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (!PdfPens.ᜀ.ContainsKey(KnownColor.Violet))
								{
									goto IL_00C1;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0080;
								default:
									if (false)
									{
									}
									num = 4;
									continue;
								}
								break;
							case 1:
								goto IL_00F1;
							case 2:
								if (true)
								{
								}
								pdfPen = PdfPens.ᜀ(KnownColor.Violet);
								num = 5;
								continue;
							case 3:
								if (pdfPen == null)
								{
									num = 2;
									continue;
								}
								goto IL_00E4;
							case 4:
								goto IL_0080;
							case 5:
								goto IL_00E4;
							case 6:
								goto IL_00C1;
							}
							break;
							IL_0080:
							pdfPen = PdfPens.ᜀ[KnownColor.Violet] as PdfPen;
							num = 6;
							continue;
							IL_00C1:
							num = 3;
							continue;
							IL_00E4:
							pdfPen2 = pdfPen;
							num = 1;
						}
					}
					IL_00F1:;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Wheat default pen.
		/// </summary>
		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06006FCC RID: 28620 RVA: 0x005AD894 File Offset: 0x005AC894
		public static PdfPen Wheat
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E4;
								case 1:
									pdfPen = PdfPens.ᜀ(KnownColor.Wheat);
									num = 6;
									continue;
								case 2:
									goto IL_00BC;
								case 3:
									if (pdfPen == null)
									{
										num = 1;
										continue;
									}
									goto IL_00D7;
								case 4:
									pdfPen = PdfPens.ᜀ[KnownColor.Wheat] as PdfPen;
									num = 2;
									continue;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Wheat))
									{
										num = 4;
										continue;
									}
									goto IL_00BC;
								case 6:
									goto IL_00D7;
								}
								break;
								IL_00BC:
								num = 3;
								continue;
								IL_00D7:
								pdfPen2 = pdfPen;
								num = 0;
							}
						}
						IL_00E4:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the White default pen.
		/// </summary>
		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06006FCD RID: 28621 RVA: 0x005AD9AC File Offset: 0x005AC9AC
		public static PdfPen White
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00D7;
								case 1:
									goto IL_00BC;
								case 2:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.White))
									{
										num = 6;
										continue;
									}
									goto IL_00BC;
								case 3:
									goto IL_00D7;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.White);
									num = 3;
									continue;
								case 5:
									goto IL_00E4;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.White] as PdfPen;
									num = 1;
									continue;
								}
								break;
								IL_00BC:
								num = 0;
								continue;
								IL_00D7:
								pdfPen2 = pdfPen;
								num = 5;
							}
						}
						IL_00E4:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the WhiteSmoke default pen.
		/// </summary>
		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06006FCE RID: 28622 RVA: 0x005ADAC4 File Offset: 0x005ACAC4
		public static PdfPen WhiteSmoke
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.WhiteSmoke);
									num = 1;
									continue;
								case 1:
									goto IL_00D7;
								case 2:
									goto IL_00BC;
								case 3:
									goto IL_00E4;
								case 4:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00D7;
								case 5:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.WhiteSmoke))
									{
										num = 6;
										continue;
									}
									goto IL_00BC;
								case 6:
									pdfPen = PdfPens.ᜀ[KnownColor.WhiteSmoke] as PdfPen;
									num = 2;
									continue;
								}
								break;
								IL_00BC:
								num = 4;
								continue;
								IL_00D7:
								pdfPen2 = pdfPen;
								num = 3;
							}
						}
						IL_00E4:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the Yellow default pen.
		/// </summary>
		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06006FCF RID: 28623 RVA: 0x005ADBDC File Offset: 0x005ACBDC
		public static PdfPen Yellow
		{
			get
			{
				PdfPen pdfPen2;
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
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfPen == null)
									{
										num = 4;
										continue;
									}
									goto IL_00D7;
								case 1:
									goto IL_00E4;
								case 2:
									goto IL_00BC;
								case 3:
									goto IL_00D7;
								case 4:
									pdfPen = PdfPens.ᜀ(KnownColor.Yellow);
									num = 3;
									continue;
								case 5:
									pdfPen = PdfPens.ᜀ[KnownColor.Yellow] as PdfPen;
									num = 2;
									continue;
								case 6:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.Yellow))
									{
										num = 5;
										continue;
									}
									goto IL_00BC;
								}
								break;
								IL_00BC:
								num = 0;
								continue;
								IL_00D7:
								pdfPen2 = pdfPen;
								num = 1;
							}
						}
						IL_00E4:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		/// <summary>
		/// Gets the YellowGreen default pen.
		/// </summary>
		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06006FD0 RID: 28624 RVA: 0x005ADCF4 File Offset: 0x005ACCF4
		public static PdfPen YellowGreen
		{
			get
			{
				if (true)
				{
				}
				PdfPen pdfPen2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					lock (PdfPens.ᜀ)
					{
						for (;;)
						{
							PdfPen pdfPen = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfPen = PdfPens.ᜀ(KnownColor.YellowGreen);
									num = 6;
									continue;
								case 1:
									if (pdfPen == null)
									{
										num = 0;
										continue;
									}
									goto IL_00D7;
								case 2:
									goto IL_00E4;
								case 3:
									if (PdfPens.ᜀ.ContainsKey(KnownColor.YellowGreen))
									{
										num = 4;
										continue;
									}
									goto IL_00BC;
								case 4:
									pdfPen = PdfPens.ᜀ[KnownColor.YellowGreen] as PdfPen;
									num = 5;
									continue;
								case 5:
									goto IL_00BC;
								case 6:
									goto IL_00D7;
								}
								break;
								IL_00BC:
								num = 1;
								continue;
								IL_00D7:
								pdfPen2 = pdfPen;
								num = 2;
							}
						}
						IL_00E4:;
					}
					break;
				}
				return pdfPen2;
			}
		}

		// Token: 0x06006FD1 RID: 28625 RVA: 0x005ADE0C File Offset: 0x005ACE0C
		private static PdfPen ᜀ(KnownColor A_0)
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
			Color color = Color.FromKnownColor(A_0);
			new PdfRGBColor(color);
			PdfPen pdfPen = new PdfPen(color, true);
			PdfPens.ᜀ[A_0] = pdfPen;
			return pdfPen;
		}

		// Token: 0x06006FD2 RID: 28626 RVA: 0x005ADE74 File Offset: 0x005ACE74
		private PdfPens()
		{
		}

		// Token: 0x06006FD3 RID: 28627 RVA: 0x005ADE88 File Offset: 0x005ACE88
		// Note: this type is marked as 'beforefieldinit'.
		static PdfPens()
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
			PdfPens.ᜀ = new Dictionary<object, object>();
		}

		// Token: 0x04005D15 RID: 23829
		private long \u25D8\u0095\u009C\u00AD;

		// Token: 0x04005D16 RID: 23830
		private bool \u25D8\u0081\u009F\u00A2;

		// Token: 0x04005D17 RID: 23831
		private long \u2460\u008A\u00A4\u00AF;

		// Token: 0x04005D18 RID: 23832
		private static Dictionary<object, object> ᜀ;
	}
}

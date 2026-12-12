using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the collection of immutable default brushes.
	/// </summary>
	// Token: 0x02000F0E RID: 3854
	public sealed class PdfBrushes
	{
		// Token: 0x0600723D RID: 29245 RVA: 0x005C7CF8 File Offset: 0x005C6CF8
		private PdfBrushes()
		{
		}

		/// <summary>
		/// Gets the AliceBlue brush.
		/// </summary>
		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x0600723E RID: 29246 RVA: 0x005C7D0C File Offset: 0x005C6D0C
		public static PdfBrush AliceBlue
		{
			get
			{
				PdfBrush pdfBrush2;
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
					lock (PdfBrushes.ᜀ)
					{
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.AliceBlue] as PdfBrush;
									num = 3;
									continue;
								case 1:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.AliceBlue))
									{
										num = 0;
										continue;
									}
									goto IL_00B0;
								case 2:
									goto IL_00CB;
								case 3:
									goto IL_00B0;
								case 4:
									if (pdfBrush == null)
									{
										num = 5;
										continue;
									}
									goto IL_00CB;
								case 5:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.AliceBlue);
									num = 2;
									continue;
								case 6:
									goto IL_00D8;
								}
								break;
								IL_00B0:
								num = 4;
								continue;
								IL_00CB:
								pdfBrush2 = pdfBrush;
								num = 6;
							}
						}
						IL_00D8:;
					}
					break;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the antique white brush.
		/// </summary>
		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x0600723F RID: 29247 RVA: 0x005C7E18 File Offset: 0x005C6E18
		public static PdfBrush AntiqueWhite
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D8;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.AntiqueWhite] as PdfBrush;
								num = 4;
								continue;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00CD;
								default:
									if (false)
									{
									}
									goto IL_00CB;
								}
								break;
							case 3:
								if (pdfBrush == null)
								{
									if (true)
									{
									}
									num = 6;
									continue;
								}
								goto IL_00CB;
							case 4:
								goto IL_00A8;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.AntiqueWhite))
								{
									num = 1;
									continue;
								}
								goto IL_00A8;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.AntiqueWhite);
								num = 2;
								continue;
							}
							break;
							IL_00A8:
							num = 3;
							continue;
							IL_00CD:
							num = 0;
							continue;
							IL_00CB:
							pdfBrush2 = pdfBrush;
							goto IL_00CD;
						}
					}
					IL_00D8:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Aqua default brush.
		/// </summary>
		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06007240 RID: 29248 RVA: 0x005C7F24 File Offset: 0x005C6F24
		public static PdfBrush Aqua
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Aqua))
								{
									num = 3;
									continue;
								}
								goto IL_00B2;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00CF;
								default:
									if (false)
									{
									}
									goto IL_00CD;
								}
								break;
							case 2:
								goto IL_00DA;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Aqua] as PdfBrush;
								num = 4;
								continue;
							case 4:
								goto IL_00B2;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Aqua);
								num = 1;
								continue;
							case 6:
								if (pdfBrush == null)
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
							IL_00CF:
							num = 2;
							continue;
							IL_00CD:
							pdfBrush2 = pdfBrush;
							goto IL_00CF;
						}
					}
					IL_00DA:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Aquamarine default brush.
		/// </summary>
		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06007241 RID: 29249 RVA: 0x005C8030 File Offset: 0x005C7030
		public static PdfBrush Aquamarine
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Aquamarine);
								num = 2;
								continue;
							case 1:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00C3;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C5;
								default:
									if (false)
									{
									}
									goto IL_00C3;
								}
								break;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Aquamarine))
								{
									num = 4;
									continue;
								}
								goto IL_00A8;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Aquamarine] as PdfBrush;
								num = 6;
								continue;
							case 5:
								goto IL_00D0;
							case 6:
								goto IL_00A8;
							}
							break;
							IL_00A8:
							num = 1;
							continue;
							IL_00C5:
							num = 5;
							continue;
							IL_00C3:
							pdfBrush2 = pdfBrush;
							goto IL_00C5;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Azure default brush.
		/// </summary>
		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06007242 RID: 29250 RVA: 0x005C813C File Offset: 0x005C713C
		public static PdfBrush Azure
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00CD;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									goto IL_00CB;
								}
								break;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Azure] as PdfBrush;
								num = 4;
								continue;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Azure);
								num = 0;
								continue;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Azure))
								{
									num = 1;
									continue;
								}
								goto IL_00B0;
							case 4:
								goto IL_00B0;
							case 5:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00CB;
							case 6:
								goto IL_00D8;
							}
							break;
							IL_00B0:
							num = 5;
							continue;
							IL_00CD:
							num = 6;
							continue;
							IL_00CB:
							pdfBrush2 = pdfBrush;
							goto IL_00CD;
						}
					}
					IL_00D8:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Beige default brush.
		/// </summary>
		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06007243 RID: 29251 RVA: 0x005C8248 File Offset: 0x005C7248
		public static PdfBrush Beige
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Beige] as PdfBrush;
								num = 5;
								continue;
							case 1:
								if (pdfBrush == null)
								{
									if (true)
									{
									}
									num = 4;
									continue;
								}
								goto IL_00CB;
							case 2:
								goto IL_00D8;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00CD;
								default:
									if (false)
									{
									}
									goto IL_00CB;
								}
								break;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Beige);
								num = 3;
								continue;
							case 5:
								goto IL_00A8;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Beige))
								{
									num = 0;
									continue;
								}
								goto IL_00A8;
							}
							break;
							IL_00A8:
							num = 1;
							continue;
							IL_00CD:
							num = 2;
							continue;
							IL_00CB:
							pdfBrush2 = pdfBrush;
							goto IL_00CD;
						}
					}
					IL_00D8:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Bisque default brush.
		/// </summary>
		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06007244 RID: 29252 RVA: 0x005C8354 File Offset: 0x005C7354
		public static PdfBrush Bisque
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Bisque))
								{
									num = 3;
									continue;
								}
								goto IL_00BA;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D7;
								default:
									if (false)
									{
									}
									goto IL_00D5;
								}
								break;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Bisque);
								num = 1;
								continue;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Bisque] as PdfBrush;
								num = 6;
								continue;
							case 4:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00D5;
							case 5:
								goto IL_00E2;
							case 6:
								goto IL_00BA;
							}
							break;
							IL_00BA:
							num = 4;
							continue;
							IL_00D7:
							num = 5;
							continue;
							IL_00D5:
							pdfBrush2 = pdfBrush;
							goto IL_00D7;
						}
					}
					IL_00E2:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Black default brush.
		/// </summary>
		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06007245 RID: 29253 RVA: 0x005C8460 File Offset: 0x005C7460
		public static PdfBrush Black
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00DB;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Black);
								num = 2;
								continue;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D0;
								default:
									if (false)
									{
									}
									goto IL_00CE;
								}
								break;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Black))
								{
									if (true)
									{
									}
									num = 5;
									continue;
								}
								goto IL_00B3;
							case 4:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00CE;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Black] as PdfBrush;
								num = 6;
								continue;
							case 6:
								goto IL_00B3;
							}
							break;
							IL_00B3:
							num = 4;
							continue;
							IL_00D0:
							num = 0;
							continue;
							IL_00CE:
							pdfBrush2 = pdfBrush;
							goto IL_00D0;
						}
					}
					IL_00DB:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the BlanchedAlmond default brush.
		/// </summary>
		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06007246 RID: 29254 RVA: 0x005C856C File Offset: 0x005C756C
		public static PdfBrush BlanchedAlmond
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00DB;
							case 1:
								goto IL_00B3;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.BlanchedAlmond] as PdfBrush;
								num = 1;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D0;
								default:
									if (false)
									{
									}
									goto IL_00CE;
								}
								break;
							case 4:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00CE;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.BlanchedAlmond))
								{
									num = 2;
									continue;
								}
								goto IL_00B3;
							case 6:
								if (true)
								{
								}
								pdfBrush = PdfBrushes.ᜀ(KnownColor.BlanchedAlmond);
								num = 3;
								continue;
							}
							break;
							IL_00B3:
							num = 4;
							continue;
							IL_00D0:
							num = 0;
							continue;
							IL_00CE:
							pdfBrush2 = pdfBrush;
							goto IL_00D0;
						}
					}
					IL_00DB:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Blue default brush.
		/// </summary>
		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06007247 RID: 29255 RVA: 0x005C8678 File Offset: 0x005C7678
		public static PdfBrush Blue
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Blue))
								{
									num = 4;
									continue;
								}
								goto IL_00BA;
							case 1:
								goto IL_00BA;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D7;
								default:
									if (false)
									{
									}
									goto IL_00D5;
								}
								break;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Blue);
								num = 2;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Blue] as PdfBrush;
								num = 1;
								continue;
							case 5:
								if (pdfBrush == null)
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
							IL_00D7:
							num = 6;
							continue;
							IL_00D5:
							pdfBrush2 = pdfBrush;
							goto IL_00D7;
						}
					}
					IL_00E2:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the BlueViolet default brush.
		/// </summary>
		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06007248 RID: 29256 RVA: 0x005C8784 File Offset: 0x005C7784
		public static PdfBrush BlueViolet
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B2;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.BlueViolet] as PdfBrush;
								num = 0;
								continue;
							case 2:
								goto IL_00DA;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00CF;
								default:
									if (false)
									{
									}
									goto IL_00CD;
								}
								break;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.BlueViolet);
								num = 3;
								continue;
							case 5:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00CD;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.BlueViolet))
								{
									num = 1;
									continue;
								}
								goto IL_00B2;
							}
							break;
							IL_00B2:
							num = 5;
							continue;
							IL_00CF:
							num = 2;
							continue;
							IL_00CD:
							pdfBrush2 = pdfBrush;
							goto IL_00CF;
						}
					}
					IL_00DA:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Brown default brush.
		/// </summary>
		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06007249 RID: 29257 RVA: 0x005C8890 File Offset: 0x005C7890
		public static PdfBrush Brown
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C5;
								default:
									if (false)
									{
									}
									goto IL_00C3;
								}
								break;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Brown] as PdfBrush;
								num = 6;
								continue;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Brown);
								num = 0;
								continue;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Brown))
								{
									num = 1;
									continue;
								}
								goto IL_00A8;
							case 4:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C3;
							case 5:
								goto IL_00D0;
							case 6:
								goto IL_00A8;
							}
							break;
							IL_00A8:
							num = 4;
							continue;
							IL_00C5:
							num = 5;
							continue;
							IL_00C3:
							pdfBrush2 = pdfBrush;
							goto IL_00C5;
						}
					}
					IL_00D0:
					if (true)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the BurlyWood default brush.
		/// </summary>
		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x0600724A RID: 29258 RVA: 0x005C899C File Offset: 0x005C799C
		public static PdfBrush BurlyWood
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.BurlyWood);
								num = 2;
								continue;
							case 1:
								goto IL_00BA;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D7;
								default:
									if (false)
									{
									}
									goto IL_00D5;
								}
								break;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.BurlyWood] as PdfBrush;
								num = 1;
								continue;
							case 4:
								goto IL_00E2;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.BurlyWood))
								{
									num = 3;
									continue;
								}
								goto IL_00BA;
							case 6:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D5;
							}
							break;
							IL_00BA:
							num = 6;
							continue;
							IL_00D7:
							num = 4;
							continue;
							IL_00D5:
							pdfBrush2 = pdfBrush;
							goto IL_00D7;
						}
					}
					IL_00E2:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the CadetBlue default brush.
		/// </summary>
		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x0600724B RID: 29259 RVA: 0x005C8AA8 File Offset: 0x005C7AA8
		public static PdfBrush CadetBlue
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C5;
								default:
									if (false)
									{
									}
									goto IL_00C3;
								}
								break;
							case 1:
								goto IL_00A8;
							case 2:
								goto IL_00D0;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.CadetBlue);
								num = 0;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.CadetBlue] as PdfBrush;
								num = 1;
								continue;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.CadetBlue))
								{
									num = 4;
									continue;
								}
								goto IL_00A8;
							case 6:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00C3;
							}
							break;
							IL_00A8:
							num = 6;
							continue;
							IL_00C5:
							num = 2;
							continue;
							IL_00C3:
							pdfBrush2 = pdfBrush;
							goto IL_00C5;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Chartreuse default brush.
		/// </summary>
		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x0600724C RID: 29260 RVA: 0x005C8BB4 File Offset: 0x005C7BB4
		public static PdfBrush Chartreuse
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D8;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Chartreuse] as PdfBrush;
								num = 5;
								continue;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Chartreuse);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D8;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							case 3:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00D8;
							case 4:
								goto IL_00E5;
							case 5:
								goto IL_00BD;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Chartreuse))
								{
									num = 1;
									continue;
								}
								goto IL_00BD;
							}
							break;
							IL_00BD:
							num = 3;
							continue;
							IL_00D8:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
					}
					IL_00E5:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Chocolate default brush.
		/// </summary>
		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x0600724D RID: 29261 RVA: 0x005C8CC0 File Offset: 0x005C7CC0
		public static PdfBrush Chocolate
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00DD;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Chocolate] as PdfBrush;
								num = 6;
								continue;
							case 2:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Chocolate))
								{
									num = 1;
									continue;
								}
								goto IL_00B5;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Chocolate);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D0;
								default:
									if (false)
									{
									}
									num = 5;
									continue;
								}
								break;
							case 4:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D0;
							case 5:
								goto IL_00D0;
							case 6:
								goto IL_00B5;
							}
							break;
							IL_00B5:
							num = 4;
							continue;
							IL_00D0:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00DD:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Coral default brush.
		/// </summary>
		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x0600724E RID: 29262 RVA: 0x005C8DCC File Offset: 0x005C7DCC
		public static PdfBrush Coral
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00DD;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Coral);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D0;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 2:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Coral))
								{
									num = 6;
									continue;
								}
								goto IL_00B5;
							case 3:
								goto IL_00D0;
							case 4:
								goto IL_00B5;
							case 5:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D0;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Coral] as PdfBrush;
								num = 4;
								continue;
							}
							break;
							IL_00B5:
							num = 5;
							continue;
							IL_00D0:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00DD:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the CornflowerBlue default brush.
		/// </summary>
		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x0600724F RID: 29263 RVA: 0x005C8ED8 File Offset: 0x005C7ED8
		public static PdfBrush CornflowerBlue
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.CornflowerBlue))
								{
									num = 6;
									continue;
								}
								goto IL_00B5;
							case 1:
								goto IL_00D0;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.CornflowerBlue);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D0;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							case 3:
								goto IL_00DD;
							case 4:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00D0;
							case 5:
								goto IL_00B5;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.CornflowerBlue] as PdfBrush;
								num = 5;
								continue;
							}
							break;
							IL_00B5:
							num = 4;
							continue;
							IL_00D0:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00DD:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Corn silk default brush.
		/// </summary>
		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06007250 RID: 29264 RVA: 0x005C8FE4 File Offset: 0x005C7FE4
		public static PdfBrush Cornsilk
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Cornsilk))
								{
									num = 2;
									continue;
								}
								goto IL_00AB;
							case 1:
								goto IL_00CE;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Cornsilk] as PdfBrush;
								num = 5;
								continue;
							case 3:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00CE;
							case 4:
								goto IL_00DB;
							case 5:
								goto IL_00AB;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Cornsilk);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00CE;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							}
							break;
							IL_00AB:
							if (true)
							{
							}
							num = 3;
							continue;
							IL_00CE:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
					}
					IL_00DB:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Crimson default brush.
		/// </summary>
		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06007251 RID: 29265 RVA: 0x005C90F0 File Offset: 0x005C80F0
		public static PdfBrush Crimson
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Crimson);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D0;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Crimson))
								{
									num = 6;
									continue;
								}
								goto IL_00B5;
							case 2:
								goto IL_00B5;
							case 3:
								goto IL_00D0;
							case 4:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D0;
							case 5:
								goto IL_00DD;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Crimson] as PdfBrush;
								num = 2;
								continue;
							}
							break;
							IL_00B5:
							num = 4;
							continue;
							IL_00D0:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00DD:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Cyan default brush.
		/// </summary>
		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06007252 RID: 29266 RVA: 0x005C91FC File Offset: 0x005C81FC
		public static PdfBrush Cyan
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00BD;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Cyan] as PdfBrush;
								num = 0;
								continue;
							case 2:
								goto IL_00E5;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Cyan);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D8;
								default:
									if (false)
									{
									}
									num = 4;
									continue;
								}
								break;
							case 4:
								goto IL_00D8;
							case 5:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D8;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Cyan))
								{
									num = 1;
									continue;
								}
								goto IL_00BD;
							}
							break;
							IL_00BD:
							num = 5;
							continue;
							IL_00D8:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
					}
					IL_00E5:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkBlue default brush.
		/// </summary>
		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06007253 RID: 29267 RVA: 0x005C9308 File Offset: 0x005C8308
		public static PdfBrush DarkBlue
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D8;
							case 1:
								goto IL_00BD;
							case 2:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkBlue))
								{
									num = 6;
									continue;
								}
								goto IL_00BD;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkBlue);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D8;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							case 4:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D8;
							case 5:
								goto IL_00E5;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkBlue] as PdfBrush;
								num = 1;
								continue;
							}
							break;
							IL_00BD:
							num = 4;
							continue;
							IL_00D8:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00E5:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkCyan default brush.
		/// </summary>
		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06007254 RID: 29268 RVA: 0x005C9414 File Offset: 0x005C8414
		public static PdfBrush DarkCyan
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00AB;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkCyan))
								{
									num = 4;
									continue;
								}
								goto IL_00AB;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkCyan);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C6;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 3:
								goto IL_00C6;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkCyan] as PdfBrush;
								num = 0;
								continue;
							case 5:
								goto IL_00D3;
							case 6:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C6;
							}
							break;
							IL_00AB:
							num = 6;
							continue;
							IL_00C6:
							pdfBrush2 = pdfBrush;
							num = 5;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkGoldenrod default brush.
		/// </summary>
		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06007255 RID: 29269 RVA: 0x005C9520 File Offset: 0x005C8520
		public static PdfBrush DarkGoldenrod
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkGoldenrod] as PdfBrush;
								num = 3;
								continue;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkGoldenrod);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C6;
								default:
									if (false)
									{
									}
									num = 4;
									continue;
								}
								break;
							case 2:
								goto IL_00D3;
							case 3:
								goto IL_00AB;
							case 4:
								goto IL_00C6;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkGoldenrod))
								{
									num = 0;
									continue;
								}
								goto IL_00AB;
							case 6:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00C6;
							}
							break;
							IL_00AB:
							num = 6;
							continue;
							IL_00C6:
							pdfBrush2 = pdfBrush;
							num = 2;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkGray default brush.
		/// </summary>
		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06007256 RID: 29270 RVA: 0x005C962C File Offset: 0x005C862C
		public static PdfBrush DarkGray
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00E5;
							case 1:
								goto IL_00BD;
							case 2:
								goto IL_00D8;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkGray);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00D8;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								break;
							case 4:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D8;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkGray))
								{
									num = 6;
									continue;
								}
								goto IL_00BD;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkGray] as PdfBrush;
								num = 1;
								continue;
							}
							break;
							IL_00BD:
							num = 4;
							continue;
							IL_00D8:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00E5:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkGreen default brush.
		/// </summary>
		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06007257 RID: 29271 RVA: 0x005C9738 File Offset: 0x005C8738
		public static PdfBrush DarkGreen
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					if (true)
					{
					}
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkGreen);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00CE;
								default:
									if (false)
									{
									}
									num = 6;
									continue;
								}
								break;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkGreen))
								{
									num = 3;
									continue;
								}
								goto IL_00B3;
							case 2:
								goto IL_00B3;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkGreen] as PdfBrush;
								num = 2;
								continue;
							case 4:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00CE;
							case 5:
								goto IL_00DB;
							case 6:
								goto IL_00CE;
							}
							break;
							IL_00B3:
							num = 4;
							continue;
							IL_00CE:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00DB:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkKhaki default brush.
		/// </summary>
		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06007258 RID: 29272 RVA: 0x005C9844 File Offset: 0x005C8844
		public static PdfBrush DarkKhaki
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00C6;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkKhaki);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C6;
								default:
									if (false)
									{
									}
									num = 5;
									continue;
								}
								break;
							case 2:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkKhaki))
								{
									num = 3;
									continue;
								}
								goto IL_00AB;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkKhaki] as PdfBrush;
								num = 6;
								continue;
							case 4:
								goto IL_00DB;
							case 5:
								goto IL_00C6;
							case 6:
								goto IL_00AB;
							}
							break;
							IL_00AB:
							num = 0;
							continue;
							IL_00C6:
							if (true)
							{
							}
							pdfBrush2 = pdfBrush;
							num = 4;
						}
					}
					IL_00DB:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkMagenta default brush.
		/// </summary>
		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06007259 RID: 29273 RVA: 0x005C9950 File Offset: 0x005C8950
		public static PdfBrush DarkMagenta
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_003A:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00B6:
							num = 6;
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
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkMagenta);
								num = 4;
								continue;
							case 1:
								goto IL_009F;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkMagenta] as PdfBrush;
								num = 1;
								continue;
							case 3:
								goto IL_00DE;
							case 4:
								goto IL_00D1;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkMagenta))
								{
									num = 2;
									continue;
								}
								goto IL_00B6;
							case 6:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D1;
							}
							goto IL_003A;
							IL_00D1:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
						IL_009F:
						goto IL_00B6;
					}
					IL_00DE:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkOliveGreen default brush.
		/// </summary>
		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x0600725A RID: 29274 RVA: 0x005C9A60 File Offset: 0x005C8A60
		public static PdfBrush DarkOliveGreen
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 6;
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
								goto IL_00D6;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkOliveGreen))
								{
									num = 3;
									continue;
								}
								goto IL_00AE;
							case 2:
								goto IL_00C9;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkOliveGreen] as PdfBrush;
								num = 5;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkOliveGreen);
								num = 2;
								continue;
							case 5:
								goto IL_0097;
							case 6:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00C9;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
						IL_0097:
						goto IL_00AE;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkOrange default brush.
		/// </summary>
		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x0600725B RID: 29275 RVA: 0x005C9B70 File Offset: 0x005C8B70
		public static PdfBrush DarkOrange
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 1;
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
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkOrange))
								{
									num = 4;
									continue;
								}
								goto IL_00AE;
							case 1:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00C9;
							case 2:
								goto IL_00C9;
							case 3:
								goto IL_00D6;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkOrange] as PdfBrush;
								num = 6;
								continue;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkOrange);
								num = 2;
								continue;
							case 6:
								goto IL_0097;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
						IL_0097:
						goto IL_00AE;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkOrchid default brush.
		/// </summary>
		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x0600725C RID: 29276 RVA: 0x005C9C80 File Offset: 0x005C8C80
		public static PdfBrush DarkOrchid
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00B6:
							num = 6;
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
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkOrchid);
								num = 2;
								continue;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkOrchid] as PdfBrush;
								num = 4;
								continue;
							case 2:
								goto IL_00D1;
							case 3:
								goto IL_00DE;
							case 4:
								goto IL_009F;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkOrchid))
								{
									if (true)
									{
									}
									num = 1;
									continue;
								}
								goto IL_00B6;
							case 6:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D1;
							}
							goto IL_0032;
							IL_00D1:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
						IL_009F:
						goto IL_00B6;
					}
					IL_00DE:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkRed default brush.
		/// </summary>
		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x0600725D RID: 29277 RVA: 0x005C9D90 File Offset: 0x005C8D90
		public static PdfBrush DarkRed
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_003A:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00B6:
							num = 2;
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
								goto IL_00DE;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkRed] as PdfBrush;
								num = 5;
								continue;
							case 2:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00D1;
							case 3:
								goto IL_00D1;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkRed);
								num = 3;
								continue;
							case 5:
								goto IL_009F;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkRed))
								{
									num = 1;
									continue;
								}
								goto IL_00B6;
							}
							goto IL_003A;
							IL_00D1:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
						IL_009F:
						goto IL_00B6;
					}
					IL_00DE:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkSalmon default brush.
		/// </summary>
		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x0600725E RID: 29278 RVA: 0x005C9EA0 File Offset: 0x005C8EA0
		public static PdfBrush DarkSalmon
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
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
								goto IL_0097;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkSalmon);
								num = 2;
								continue;
							case 2:
								goto IL_00D1;
							case 3:
								if (true)
								{
								}
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D1;
							case 4:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkSalmon))
								{
									num = 5;
									continue;
								}
								goto IL_00AE;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkSalmon] as PdfBrush;
								num = 0;
								continue;
							case 6:
								goto IL_00DE;
							}
							goto IL_0032;
							IL_00D1:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
						IL_0097:
						goto IL_00AE;
					}
					IL_00DE:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkSeaGreen default brush.
		/// </summary>
		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x0600725F RID: 29279 RVA: 0x005C9FB0 File Offset: 0x005C8FB0
		public static PdfBrush DarkSeaGreen
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 3;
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
								goto IL_0097;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkSeaGreen))
								{
									num = 4;
									continue;
								}
								goto IL_00AE;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkSeaGreen);
								num = 6;
								continue;
							case 3:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkSeaGreen] as PdfBrush;
								num = 0;
								continue;
							case 5:
								goto IL_00D6;
							case 6:
								goto IL_00C9;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
						IL_0097:
						goto IL_00AE;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkSlateBlue default brush.
		/// </summary>
		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06007260 RID: 29280 RVA: 0x005CA0C0 File Offset: 0x005C90C0
		public static PdfBrush DarkSlateBlue
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 1;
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
								goto IL_0097;
							case 1:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00C9;
							case 2:
								goto IL_00D6;
							case 3:
								goto IL_00C9;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkSlateBlue);
								num = 3;
								continue;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkSlateBlue))
								{
									num = 6;
									continue;
								}
								goto IL_00AE;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkSlateBlue] as PdfBrush;
								num = 0;
								continue;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
						IL_0097:
						goto IL_00AE;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkSlateGray default brush.
		/// </summary>
		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06007261 RID: 29281 RVA: 0x005CA1D0 File Offset: 0x005C91D0
		public static PdfBrush DarkSlateGray
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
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
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00C9;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkSlateGray] as PdfBrush;
								num = 5;
								continue;
							case 2:
								goto IL_00C9;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkSlateGray))
								{
									num = 1;
									continue;
								}
								goto IL_00AE;
							case 4:
								goto IL_00D6;
							case 5:
								goto IL_0097;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkSlateGray);
								num = 2;
								continue;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
						IL_0097:
						goto IL_00AE;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkTurquoise default brush.
		/// </summary>
		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06007262 RID: 29282 RVA: 0x005CA2E0 File Offset: 0x005C92E0
		public static PdfBrush DarkTurquoise
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 5;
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
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkTurquoise] as PdfBrush;
								num = 3;
								continue;
							case 1:
								goto IL_00D6;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkTurquoise);
								num = 6;
								continue;
							case 3:
								goto IL_0097;
							case 4:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkTurquoise))
								{
									num = 0;
									continue;
								}
								goto IL_00AE;
							case 5:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 6:
								goto IL_00C9;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 1;
						}
						IL_0097:
						goto IL_00AE;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DarkViolet default brush.
		/// </summary>
		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06007263 RID: 29283 RVA: 0x005CA3F0 File Offset: 0x005C93F0
		public static PdfBrush DarkViolet
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_003A:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00B6:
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
							if (true)
							{
							}
							switch (num)
							{
							case 0:
								goto IL_00D1;
							case 1:
								goto IL_009F;
							case 2:
								goto IL_00DE;
							case 3:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00D1;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DarkViolet] as PdfBrush;
								num = 1;
								continue;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DarkViolet);
								num = 0;
								continue;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DarkViolet))
								{
									num = 4;
									continue;
								}
								goto IL_00B6;
							}
							goto IL_003A;
							IL_00D1:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
						IL_009F:
						goto IL_00B6;
					}
					IL_00DE:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DeepPink default brush.
		/// </summary>
		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06007264 RID: 29284 RVA: 0x005CA500 File Offset: 0x005C9500
		public static PdfBrush DeepPink
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 0;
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
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00C9;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DeepPink);
								num = 6;
								continue;
							case 2:
								goto IL_00D6;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DeepPink] as PdfBrush;
								num = 4;
								continue;
							case 4:
								goto IL_0097;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DeepPink))
								{
									num = 3;
									continue;
								}
								goto IL_00AE;
							case 6:
								goto IL_00C9;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
						IL_0097:
						goto IL_00AE;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DeepSkyBlue default brush.
		/// </summary>
		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06007265 RID: 29285 RVA: 0x005CA610 File Offset: 0x005C9610
		public static PdfBrush DeepSkyBlue
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 0;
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
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DeepSkyBlue] as PdfBrush;
								num = 4;
								continue;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DeepSkyBlue);
								num = 3;
								continue;
							case 3:
								goto IL_00C9;
							case 4:
								goto IL_0097;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DeepSkyBlue))
								{
									num = 1;
									continue;
								}
								goto IL_00AE;
							case 6:
								goto IL_00D6;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
						IL_0097:
						goto IL_00AE;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DimGray default brush.
		/// </summary>
		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06007266 RID: 29286 RVA: 0x005CA720 File Offset: 0x005C9720
		public static PdfBrush DimGray
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_003A:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00B6:
							num = 3;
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
								goto IL_00D1;
							case 1:
								goto IL_009F;
							case 2:
								goto IL_00DE;
							case 3:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00D1;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DimGray);
								num = 0;
								continue;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DimGray))
								{
									num = 6;
									continue;
								}
								goto IL_00B6;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DimGray] as PdfBrush;
								num = 1;
								continue;
							}
							goto IL_003A;
							IL_00D1:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
						IL_009F:
						goto IL_00B6;
					}
					IL_00DE:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the DodgerBlue default brush.
		/// </summary>
		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06007267 RID: 29287 RVA: 0x005CA830 File Offset: 0x005C9830
		public static PdfBrush DodgerBlue
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AE:
							num = 3;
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
								pdfBrush = PdfBrushes.ᜀ(KnownColor.DodgerBlue);
								num = 4;
								continue;
							case 1:
								goto IL_00D6;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.DodgerBlue] as PdfBrush;
								num = 6;
								continue;
							case 3:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00C9;
							case 4:
								goto IL_00C9;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.DodgerBlue))
								{
									num = 2;
									continue;
								}
								goto IL_00AE;
							case 6:
								goto IL_0097;
							}
							goto IL_0032;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 1;
						}
						IL_0097:
						goto IL_00AE;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Firebrick default brush.
		/// </summary>
		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06007268 RID: 29288 RVA: 0x005CA940 File Offset: 0x005C9940
		public static PdfBrush Firebrick
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B9;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Firebrick] as PdfBrush;
								num = 2;
								continue;
							case 2:
								goto IL_009E;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_004E;
								default:
									goto IL_00DC;
								}
								break;
							case 4:
								goto IL_004E;
							case 5:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00B9;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Firebrick);
								num = 0;
								continue;
							}
							break;
							IL_004E:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Firebrick))
							{
								num = 1;
								continue;
							}
							IL_009E:
							num = 5;
							continue;
							IL_00B9:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00DC:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the FloralWhite default brush.
		/// </summary>
		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06007269 RID: 29289 RVA: 0x005CAA4C File Offset: 0x005C9A4C
		public static PdfBrush FloralWhite
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B1;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0046;
								default:
									goto IL_00D4;
								}
								break;
							case 2:
								goto IL_0096;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.FloralWhite] as PdfBrush;
								num = 2;
								continue;
							case 4:
								goto IL_0046;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.FloralWhite);
								num = 0;
								continue;
							case 6:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00B1;
							}
							break;
							IL_0046:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.FloralWhite))
							{
								num = 3;
								continue;
							}
							IL_0096:
							num = 6;
							continue;
							IL_00B1:
							pdfBrush2 = pdfBrush;
							num = 1;
						}
					}
					IL_00D4:
					if (false)
					{
					}
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the ForestGreen default brush.
		/// </summary>
		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x0600726A RID: 29290 RVA: 0x005CAB58 File Offset: 0x005C9B58
		public static PdfBrush ForestGreen
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							if (true)
							{
							}
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00B2;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.ForestGreen] as PdfBrush;
								num = 6;
								continue;
							case 2:
								goto IL_00B2;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.ForestGreen);
								num = 2;
								continue;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0044;
								default:
									goto IL_00D5;
								}
								break;
							case 5:
								goto IL_0044;
							case 6:
								goto IL_0097;
							}
							break;
							IL_0044:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.ForestGreen))
							{
								num = 1;
								continue;
							}
							IL_0097:
							num = 0;
							continue;
							IL_00B2:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
					}
					IL_00D5:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Fuchsia default brush.
		/// </summary>
		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x0600726B RID: 29291 RVA: 0x005CAC64 File Offset: 0x005C9C64
		public static PdfBrush Fuchsia
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0046;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Fuchsia);
								num = 2;
								continue;
							case 2:
								goto IL_00B1;
							case 3:
								goto IL_0096;
							case 4:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00B1;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0046;
								default:
									goto IL_00D4;
								}
								break;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Fuchsia] as PdfBrush;
								num = 3;
								continue;
							}
							break;
							IL_0046:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Fuchsia))
							{
								num = 6;
								continue;
							}
							IL_0096:
							num = 4;
							continue;
							IL_00B1:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00D4:
					if (false)
					{
					}
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Gainsborough default brush.
		/// </summary>
		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x0600726C RID: 29292 RVA: 0x005CAD70 File Offset: 0x005C9D70
		public static PdfBrush Gainsboro
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0046;
							case 1:
								goto IL_00B1;
							case 2:
								goto IL_0096;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Gainsboro] as PdfBrush;
								num = 2;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Gainsboro);
								num = 1;
								continue;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0046;
								default:
									goto IL_00D4;
								}
								break;
							case 6:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00B1;
							}
							break;
							IL_0046:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Gainsboro))
							{
								num = 3;
								continue;
							}
							IL_0096:
							num = 6;
							continue;
							IL_00B1:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00D4:
					if (false)
					{
					}
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the GhostWhite default brush.
		/// </summary>
		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x0600726D RID: 29293 RVA: 0x005CAE7C File Offset: 0x005C9E7C
		public static PdfBrush GhostWhite
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0094;
							case 1:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00AF;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.GhostWhite);
								num = 6;
								continue;
							case 3:
								goto IL_003C;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									goto IL_00D2;
								}
								break;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.GhostWhite] as PdfBrush;
								num = 0;
								continue;
							case 6:
								if (true)
								{
								}
								goto IL_00AF;
							}
							break;
							IL_003C:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.GhostWhite))
							{
								num = 5;
								continue;
							}
							IL_0094:
							num = 1;
							continue;
							IL_00AF:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
					}
					IL_00D2:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Gold default brush.
		/// </summary>
		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x0600726E RID: 29294 RVA: 0x005CAF88 File Offset: 0x005C9F88
		public static PdfBrush Gold
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0046;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Gold] as PdfBrush;
								num = 6;
								continue;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0046;
								default:
									goto IL_00D4;
								}
								break;
							case 3:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00B1;
							case 4:
								goto IL_00B1;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Gold);
								num = 4;
								continue;
							case 6:
								goto IL_0096;
							}
							break;
							IL_0046:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Gold))
							{
								num = 1;
								continue;
							}
							IL_0096:
							num = 3;
							continue;
							IL_00B1:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
					}
					IL_00D4:
					if (false)
					{
					}
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Goldenrod default brush.
		/// </summary>
		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600726F RID: 29295 RVA: 0x005CB094 File Offset: 0x005CA094
		public static PdfBrush Goldenrod
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_004E;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Goldenrod] as PdfBrush;
								num = 2;
								continue;
							case 2:
								goto IL_009E;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Goldenrod);
								num = 5;
								continue;
							case 4:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00B9;
							case 5:
								goto IL_00B9;
							case 6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_004E;
								default:
									goto IL_00DC;
								}
								break;
							}
							break;
							IL_004E:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Goldenrod))
							{
								num = 1;
								continue;
							}
							IL_009E:
							num = 4;
							continue;
							IL_00B9:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
					}
					IL_00DC:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Gray default brush.
		/// </summary>
		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06007270 RID: 29296 RVA: 0x005CB1A0 File Offset: 0x005CA1A0
		public static PdfBrush Gray
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00B9;
							case 1:
								goto IL_009E;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_004E;
								default:
									goto IL_00DC;
								}
								break;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Gray);
								num = 4;
								continue;
							case 4:
								goto IL_00B9;
							case 5:
								goto IL_004E;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Gray] as PdfBrush;
								num = 1;
								continue;
							}
							break;
							IL_004E:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Gray))
							{
								num = 6;
								continue;
							}
							IL_009E:
							num = 0;
							continue;
							IL_00B9:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
					}
					IL_00DC:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Green default brush.
		/// </summary>
		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06007271 RID: 29297 RVA: 0x005CB2AC File Offset: 0x005CA2AC
		public static PdfBrush Green
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B1;
							case 1:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00B1;
							case 2:
								goto IL_0096;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Green);
								num = 0;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Green] as PdfBrush;
								num = 2;
								continue;
							case 5:
								goto IL_0046;
							case 6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0046;
								default:
									goto IL_00D4;
								}
								break;
							}
							break;
							IL_0046:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Green))
							{
								num = 4;
								continue;
							}
							IL_0096:
							num = 1;
							continue;
							IL_00B1:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
					}
					IL_00D4:
					if (false)
					{
					}
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the GreenYellow default brush.
		/// </summary>
		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06007272 RID: 29298 RVA: 0x005CB3B8 File Offset: 0x005CA3B8
		public static PdfBrush GreenYellow
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_004E;
							case 1:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00B9;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_004E;
								default:
									goto IL_00DC;
								}
								break;
							case 3:
								goto IL_009E;
							case 4:
								goto IL_00B9;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.GreenYellow] as PdfBrush;
								num = 3;
								continue;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.GreenYellow);
								num = 4;
								continue;
							}
							break;
							IL_004E:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.GreenYellow))
							{
								num = 5;
								continue;
							}
							IL_009E:
							num = 1;
							continue;
							IL_00B9:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
					}
					IL_00DC:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Honeydew default brush.
		/// </summary>
		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06007273 RID: 29299 RVA: 0x005CB4C4 File Offset: 0x005CA4C4
		public static PdfBrush Honeydew
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Honeydew] as PdfBrush;
								num = 1;
								continue;
							case 1:
								goto IL_009E;
							case 2:
								goto IL_004E;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_004E;
								default:
									goto IL_00DC;
								}
								break;
							case 4:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00B9;
							case 5:
								goto IL_00B9;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Honeydew);
								num = 5;
								continue;
							}
							break;
							IL_004E:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Honeydew))
							{
								num = 0;
								continue;
							}
							IL_009E:
							num = 4;
							continue;
							IL_00B9:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00DC:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the HotPink default brush.
		/// </summary>
		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06007274 RID: 29300 RVA: 0x005CB5D0 File Offset: 0x005CA5D0
		public static PdfBrush HotPink
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B2;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.HotPink);
								num = 0;
								continue;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.HotPink] as PdfBrush;
								num = 6;
								continue;
							case 3:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00B2;
							case 4:
								goto IL_003C;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									goto IL_00D5;
								}
								break;
							case 6:
								goto IL_0097;
							}
							break;
							IL_003C:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.HotPink))
							{
								if (true)
								{
								}
								num = 2;
								continue;
							}
							IL_0097:
							num = 3;
							continue;
							IL_00B2:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00D5:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the IndianRed default brush.
		/// </summary>
		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06007275 RID: 29301 RVA: 0x005CB6DC File Offset: 0x005CA6DC
		public static PdfBrush IndianRed
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfBrush == null)
									{
										num = 1;
										continue;
									}
									goto IL_00C3;
								case 1:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.IndianRed);
									num = 5;
									continue;
								case 2:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.IndianRed))
									{
										num = 6;
										continue;
									}
									goto IL_00A8;
								case 3:
									goto IL_00A8;
								case 4:
									goto IL_00D0;
								case 5:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00C3;
									}
									break;
								case 6:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.IndianRed] as PdfBrush;
									num = 3;
									continue;
								}
								break;
								IL_00A8:
								num = 0;
								continue;
								IL_00C3:
								pdfBrush2 = pdfBrush;
								num = 4;
							}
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Indigo default brush.
		/// </summary>
		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06007276 RID: 29302 RVA: 0x005CB7E8 File Offset: 0x005CA7E8
		public static PdfBrush Indigo
		{
			get
			{
				if (true)
				{
				}
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_0016;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0016:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00D8;
								case 1:
									goto IL_00B0;
								case 2:
									if (pdfBrush == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CB;
								case 3:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00CB;
									}
									break;
								case 4:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.Indigo);
									num = 3;
									continue;
								case 5:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Indigo))
									{
										num = 6;
										continue;
									}
									goto IL_00B0;
								case 6:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.Indigo] as PdfBrush;
									num = 1;
									continue;
								}
								break;
								IL_00B0:
								num = 2;
								continue;
								IL_00CB:
								pdfBrush2 = pdfBrush;
								num = 0;
							}
						}
					}
					IL_00D8:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Ivory default brush.
		/// </summary>
		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06007277 RID: 29303 RVA: 0x005CB8F4 File Offset: 0x005CA8F4
		public static PdfBrush Ivory
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 0;
							for (;;)
							{
								if (true)
								{
								}
								switch (num)
								{
								case 0:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Ivory))
									{
										num = 5;
										continue;
									}
									goto IL_00B3;
								case 1:
									goto IL_00B3;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00CE;
									}
									break;
								case 3:
									goto IL_00DB;
								case 4:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.Ivory);
									num = 2;
									continue;
								case 5:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.Ivory] as PdfBrush;
									num = 1;
									continue;
								case 6:
									if (pdfBrush == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CE;
								}
								break;
								IL_00B3:
								num = 6;
								continue;
								IL_00CE:
								pdfBrush2 = pdfBrush;
								num = 3;
							}
						}
					}
					IL_00DB:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Khaki default brush.
		/// </summary>
		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06007278 RID: 29304 RVA: 0x005CBA00 File Offset: 0x005CAA00
		public static PdfBrush Khaki
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.Khaki);
									num = 2;
									continue;
								case 1:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.Khaki] as PdfBrush;
									num = 6;
									continue;
								case 2:
									if (true)
									{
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
										goto IL_00CB;
									}
									break;
								case 3:
									if (pdfBrush == null)
									{
										num = 0;
										continue;
									}
									goto IL_00CB;
								case 4:
									goto IL_00D8;
								case 5:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Khaki))
									{
										num = 1;
										continue;
									}
									goto IL_00B0;
								case 6:
									goto IL_00B0;
								}
								break;
								IL_00B0:
								num = 3;
								continue;
								IL_00CB:
								pdfBrush2 = pdfBrush;
								num = 4;
							}
						}
					}
					IL_00D8:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Lavender default brush.
		/// </summary>
		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06007279 RID: 29305 RVA: 0x005CBB0C File Offset: 0x005CAB0C
		public static PdfBrush Lavender
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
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
										break;
									default:
										if (false)
										{
										}
										goto IL_00CE;
									}
									break;
								case 1:
									if (pdfBrush == null)
									{
										num = 2;
										continue;
									}
									goto IL_00CE;
								case 2:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.Lavender);
									num = 0;
									continue;
								case 3:
									goto IL_00B3;
								case 4:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.Lavender] as PdfBrush;
									num = 3;
									continue;
								case 5:
									goto IL_00DB;
								case 6:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Lavender))
									{
										if (true)
										{
										}
										num = 4;
										continue;
									}
									goto IL_00B3;
								}
								break;
								IL_00B3:
								num = 1;
								continue;
								IL_00CE:
								pdfBrush2 = pdfBrush;
								num = 5;
							}
						}
					}
					IL_00DB:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LavenderBlush default brush.
		/// </summary>
		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x0600727A RID: 29306 RVA: 0x005CBC18 File Offset: 0x005CAC18
		public static PdfBrush LavenderBlush
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LavenderBlush))
									{
										num = 3;
										continue;
									}
									goto IL_00A8;
								case 1:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LavenderBlush);
									num = 5;
									continue;
								case 2:
									goto IL_00D0;
								case 3:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LavenderBlush] as PdfBrush;
									num = 4;
									continue;
								case 4:
									goto IL_00A8;
								case 5:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00C3;
									}
									break;
								case 6:
									if (pdfBrush == null)
									{
										num = 1;
										continue;
									}
									goto IL_00C3;
								}
								break;
								IL_00A8:
								num = 6;
								continue;
								IL_00C3:
								pdfBrush2 = pdfBrush;
								num = 2;
							}
						}
					}
					IL_00D0:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LawnGreen default brush.
		/// </summary>
		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x0600727B RID: 29307 RVA: 0x005CBD24 File Offset: 0x005CAD24
		public static PdfBrush LawnGreen
		{
			get
			{
				if (true)
				{
				}
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_0016;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0016:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfBrush == null)
									{
										num = 6;
										continue;
									}
									goto IL_00CB;
								case 1:
									goto IL_00B0;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00CB;
									}
									break;
								case 3:
									goto IL_00D8;
								case 4:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LawnGreen))
									{
										num = 5;
										continue;
									}
									goto IL_00B0;
								case 5:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LawnGreen] as PdfBrush;
									num = 1;
									continue;
								case 6:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LawnGreen);
									num = 2;
									continue;
								}
								break;
								IL_00B0:
								num = 0;
								continue;
								IL_00CB:
								pdfBrush2 = pdfBrush;
								num = 3;
							}
						}
					}
					IL_00D8:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LemonChiffon default brush.
		/// </summary>
		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x0600727C RID: 29308 RVA: 0x005CBE30 File Offset: 0x005CAE30
		public static PdfBrush LemonChiffon
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LemonChiffon] as PdfBrush;
									num = 2;
									continue;
								case 1:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LemonChiffon);
									num = 5;
									continue;
								case 2:
									goto IL_00A8;
								case 3:
									if (pdfBrush == null)
									{
										num = 1;
										continue;
									}
									goto IL_00C3;
								case 4:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LemonChiffon))
									{
										num = 0;
										continue;
									}
									goto IL_00A8;
								case 5:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00C3;
									}
									break;
								case 6:
									goto IL_00D0;
								}
								break;
								IL_00A8:
								num = 3;
								continue;
								IL_00C3:
								pdfBrush2 = pdfBrush;
								num = 6;
							}
						}
					}
					IL_00D0:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightBlue default brush.
		/// </summary>
		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x0600727D RID: 29309 RVA: 0x005CBF3C File Offset: 0x005CAF3C
		public static PdfBrush LightBlue
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							if (true)
							{
							}
							PdfBrush pdfBrush = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00B3;
								case 1:
									goto IL_00DB;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00CE;
									}
									break;
								case 3:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightBlue))
									{
										num = 6;
										continue;
									}
									goto IL_00B3;
								case 4:
									if (pdfBrush == null)
									{
										num = 5;
										continue;
									}
									goto IL_00CE;
								case 5:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LightBlue);
									num = 2;
									continue;
								case 6:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LightBlue] as PdfBrush;
									num = 0;
									continue;
								}
								break;
								IL_00B3:
								num = 4;
								continue;
								IL_00CE:
								pdfBrush2 = pdfBrush;
								num = 1;
							}
						}
					}
					IL_00DB:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightCoral default brush.
		/// </summary>
		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x0600727E RID: 29310 RVA: 0x005CC048 File Offset: 0x005CB048
		public static PdfBrush LightCoral
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightCoral))
									{
										num = 2;
										continue;
									}
									goto IL_00A8;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00C3;
									}
									break;
								case 2:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LightCoral] as PdfBrush;
									num = 6;
									continue;
								case 3:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LightCoral);
									num = 1;
									continue;
								case 4:
									goto IL_00D0;
								case 5:
									if (pdfBrush == null)
									{
										num = 3;
										continue;
									}
									goto IL_00C3;
								case 6:
									goto IL_00A8;
								}
								break;
								IL_00A8:
								num = 5;
								continue;
								IL_00C3:
								pdfBrush2 = pdfBrush;
								num = 4;
							}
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightCyan default brush.
		/// </summary>
		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x0600727F RID: 29311 RVA: 0x005CC154 File Offset: 0x005CB154
		public static PdfBrush LightCyan
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00C3;
									}
									break;
								case 1:
									goto IL_00D0;
								case 2:
									if (pdfBrush == null)
									{
										num = 4;
										continue;
									}
									goto IL_00C3;
								case 3:
									goto IL_00A8;
								case 4:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LightCyan);
									num = 0;
									continue;
								case 5:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightCyan))
									{
										num = 6;
										continue;
									}
									goto IL_00A8;
								case 6:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LightCyan] as PdfBrush;
									num = 3;
									continue;
								}
								break;
								IL_00A8:
								num = 2;
								continue;
								IL_00C3:
								pdfBrush2 = pdfBrush;
								num = 1;
							}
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightGoldenrodYellow default brush.
		/// </summary>
		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06007280 RID: 29312 RVA: 0x005CC260 File Offset: 0x005CB260
		public static PdfBrush LightGoldenrodYellow
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00CB;
									}
									break;
								case 1:
									goto IL_00D8;
								case 2:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LightGoldenrodYellow] as PdfBrush;
									num = 5;
									continue;
								case 3:
									if (pdfBrush == null)
									{
										num = 6;
										continue;
									}
									goto IL_00CB;
								case 4:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightGoldenrodYellow))
									{
										num = 2;
										continue;
									}
									goto IL_00A8;
								case 5:
									goto IL_00A8;
								case 6:
									if (true)
									{
									}
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LightGoldenrodYellow);
									num = 0;
									continue;
								}
								break;
								IL_00A8:
								num = 3;
								continue;
								IL_00CB:
								pdfBrush2 = pdfBrush;
								num = 1;
							}
						}
					}
					IL_00D8:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightGray default brush.
		/// </summary>
		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06007281 RID: 29313 RVA: 0x005CC36C File Offset: 0x005CB36C
		public static PdfBrush LightGray
		{
			get
			{
				if (true)
				{
				}
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_0016;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0016:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LightGray] as PdfBrush;
									num = 1;
									continue;
								case 1:
									goto IL_00B0;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00CB;
									}
									break;
								case 3:
									if (pdfBrush == null)
									{
										num = 4;
										continue;
									}
									goto IL_00CB;
								case 4:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LightGray);
									num = 2;
									continue;
								case 5:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightGray))
									{
										num = 0;
										continue;
									}
									goto IL_00B0;
								case 6:
									goto IL_00D8;
								}
								break;
								IL_00B0:
								num = 3;
								continue;
								IL_00CB:
								pdfBrush2 = pdfBrush;
								num = 6;
							}
						}
					}
					IL_00D8:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightGreen default brush.
		/// </summary>
		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06007282 RID: 29314 RVA: 0x005CC478 File Offset: 0x005CB478
		public static PdfBrush LightGreen
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							PdfBrush pdfBrush = null;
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
										break;
									default:
										if (true)
										{
										}
										if (false)
										{
										}
										goto IL_00CB;
									}
									break;
								case 1:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightGreen))
									{
										num = 2;
										continue;
									}
									goto IL_00B0;
								case 2:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LightGreen] as PdfBrush;
									num = 6;
									continue;
								case 3:
									if (pdfBrush == null)
									{
										num = 5;
										continue;
									}
									goto IL_00CB;
								case 4:
									goto IL_00D8;
								case 5:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LightGreen);
									num = 0;
									continue;
								case 6:
									goto IL_00B0;
								}
								break;
								IL_00B0:
								num = 3;
								continue;
								IL_00CB:
								pdfBrush2 = pdfBrush;
								num = 4;
							}
						}
					}
					IL_00D8:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightPink default brush.
		/// </summary>
		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06007283 RID: 29315 RVA: 0x005CC584 File Offset: 0x005CB584
		public static PdfBrush LightPink
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_000E;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_000E:
						for (;;)
						{
							if (true)
							{
							}
							PdfBrush pdfBrush = null;
							int num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00B3;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00CE;
									}
									break;
								case 2:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LightPink);
									num = 1;
									continue;
								case 3:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightPink))
									{
										num = 6;
										continue;
									}
									goto IL_00B3;
								case 4:
									if (pdfBrush == null)
									{
										num = 2;
										continue;
									}
									goto IL_00CE;
								case 5:
									goto IL_00DB;
								case 6:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LightPink] as PdfBrush;
									num = 0;
									continue;
								}
								break;
								IL_00B3:
								num = 4;
								continue;
								IL_00CE:
								pdfBrush2 = pdfBrush;
								num = 5;
							}
						}
					}
					IL_00DB:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightSalmon default brush.
		/// </summary>
		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06007284 RID: 29316 RVA: 0x005CC690 File Offset: 0x005CB690
		public static PdfBrush LightSalmon
		{
			get
			{
				if (true)
				{
				}
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				goto IL_0016;
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0016:
						for (;;)
						{
							PdfBrush pdfBrush = null;
							int num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (pdfBrush == null)
									{
										num = 5;
										continue;
									}
									goto IL_00CB;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_00CB;
									}
									break;
								case 2:
									pdfBrush = PdfBrushes.ᜀ[KnownColor.LightSalmon] as PdfBrush;
									num = 3;
									continue;
								case 3:
									goto IL_00B0;
								case 4:
									goto IL_00D8;
								case 5:
									pdfBrush = PdfBrushes.ᜀ(KnownColor.LightSalmon);
									num = 1;
									continue;
								case 6:
									if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightSalmon))
									{
										num = 2;
										continue;
									}
									goto IL_00B0;
								}
								break;
								IL_00B0:
								num = 0;
								continue;
								IL_00CB:
								pdfBrush2 = pdfBrush;
								num = 4;
							}
						}
					}
					IL_00D8:;
				}
				finally
				{
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightSeaGreen default brush.
		/// </summary>
		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06007285 RID: 29317 RVA: 0x005CC79C File Offset: 0x005CB79C
		public static PdfBrush LightSeaGreen
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0044:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AB:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.LightSeaGreen);
							num = 3;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 6;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00DB;
							case 1:
								goto IL_00D9;
							case 2:
								goto IL_00E8;
							case 3:
								goto IL_00DB;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.LightSeaGreen] as PdfBrush;
								num = 5;
								continue;
							case 5:
								goto IL_00C0;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightSeaGreen))
								{
									num = 4;
									continue;
								}
								goto IL_00C0;
							}
							goto IL_0044;
							IL_00C0:
							num = 0;
							continue;
							IL_00DB:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
						IL_00D9:
						goto IL_00AB;
					}
					IL_00E8:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightSkyBlue default brush.
		/// </summary>
		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06007286 RID: 29318 RVA: 0x005CC8AC File Offset: 0x005CB8AC
		public static PdfBrush LightSkyBlue
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.LightSkyBlue);
							num = 3;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 5;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D6;
							case 1:
								goto IL_00AE;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.LightSkyBlue] as PdfBrush;
								num = 1;
								continue;
							case 3:
								goto IL_00C9;
							case 4:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00C9;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightSkyBlue))
								{
									num = 2;
									continue;
								}
								goto IL_00AE;
							case 6:
								goto IL_00C7;
							}
							goto IL_0032;
							IL_00AE:
							num = 4;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
						IL_00C7:
						goto IL_0099;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightSlateGray default brush.
		/// </summary>
		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06007287 RID: 29319 RVA: 0x005CC9BC File Offset: 0x005CB9BC
		public static PdfBrush LightSlateGray
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.LightSlateGray);
							num = 6;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 0;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightSlateGray))
								{
									num = 3;
									continue;
								}
								goto IL_00AE;
							case 1:
								goto IL_00AE;
							case 2:
								goto IL_00D6;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.LightSlateGray] as PdfBrush;
								num = 1;
								continue;
							case 4:
								goto IL_00C7;
							case 5:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00C9;
							case 6:
								goto IL_00C9;
							}
							goto IL_0032;
							IL_00AE:
							num = 5;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightSteelBlue default brush.
		/// </summary>
		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06007288 RID: 29320 RVA: 0x005CCACC File Offset: 0x005CBACC
		public static PdfBrush LightSteelBlue
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.LightSteelBlue);
							num = 3;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 4;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.LightSteelBlue] as PdfBrush;
								num = 1;
								continue;
							case 1:
								goto IL_00AE;
							case 2:
								goto IL_00C7;
							case 3:
								goto IL_00C9;
							case 4:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightSteelBlue))
								{
									num = 0;
									continue;
								}
								goto IL_00AE;
							case 5:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 6:
								goto IL_00D6;
							}
							goto IL_0032;
							IL_00AE:
							num = 5;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
						IL_00C7:
						goto IL_0099;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LightYellow default brush.
		/// </summary>
		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06007289 RID: 29321 RVA: 0x005CCBDC File Offset: 0x005CBBDC
		public static PdfBrush LightYellow
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.LightYellow);
							num = 2;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 3;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.LightYellow] as PdfBrush;
								num = 5;
								continue;
							case 1:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00C9;
							case 2:
								goto IL_00C9;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LightYellow))
								{
									num = 0;
									continue;
								}
								goto IL_00AE;
							case 4:
								goto IL_00C7;
							case 5:
								goto IL_00AE;
							case 6:
								goto IL_00D6;
							}
							goto IL_0032;
							IL_00AE:
							num = 1;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Lime default brush.
		/// </summary>
		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x0600728A RID: 29322 RVA: 0x005CCCEC File Offset: 0x005CBCEC
		public static PdfBrush Lime
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.Lime);
							num = 5;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 3;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00C7;
							case 1:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00C9;
							case 2:
								goto IL_00D6;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Lime))
								{
									num = 6;
									continue;
								}
								goto IL_00AE;
							case 4:
								goto IL_00AE;
							case 5:
								goto IL_00C9;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Lime] as PdfBrush;
								num = 4;
								continue;
							}
							goto IL_0032;
							IL_00AE:
							num = 1;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the LimeGreen default brush.
		/// </summary>
		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x0600728B RID: 29323 RVA: 0x005CCDFC File Offset: 0x005CBDFC
		public static PdfBrush LimeGreen
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00A1:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.LimeGreen);
							num = 4;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 3;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B6;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.LimeGreen] as PdfBrush;
								num = 0;
								continue;
							case 2:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00D1;
							case 3:
								if (true)
								{
								}
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.LimeGreen))
								{
									num = 1;
									continue;
								}
								goto IL_00B6;
							case 4:
								goto IL_00D1;
							case 5:
								goto IL_00DE;
							case 6:
								goto IL_00CF;
							}
							goto IL_0032;
							IL_00B6:
							num = 2;
							continue;
							IL_00D1:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
						IL_00CF:
						goto IL_00A1;
					}
					IL_00DE:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Linen default brush.
		/// </summary>
		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x0600728C RID: 29324 RVA: 0x005CCF0C File Offset: 0x005CBF0C
		public static PdfBrush Linen
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.Linen);
							num = 2;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 1;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D6;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Linen))
								{
									num = 5;
									continue;
								}
								goto IL_00AE;
							case 2:
								goto IL_00C9;
							case 3:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00C9;
							case 4:
								goto IL_00AE;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Linen] as PdfBrush;
								num = 4;
								continue;
							case 6:
								goto IL_00C7;
							}
							goto IL_0032;
							IL_00AE:
							num = 3;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Magenta default brush.
		/// </summary>
		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x0600728D RID: 29325 RVA: 0x005CD01C File Offset: 0x005CC01C
		public static PdfBrush Magenta
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0044:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AB:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.Magenta);
							num = 4;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 1;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00DB;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Magenta))
								{
									num = 5;
									continue;
								}
								goto IL_00C0;
							case 2:
								goto IL_00C0;
							case 3:
								goto IL_00E8;
							case 4:
								goto IL_00DB;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Magenta] as PdfBrush;
								num = 2;
								continue;
							case 6:
								goto IL_00D9;
							}
							goto IL_0044;
							IL_00C0:
							num = 0;
							continue;
							IL_00DB:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
						IL_00D9:
						goto IL_00AB;
					}
					IL_00E8:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Maroon default brush.
		/// </summary>
		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x0600728E RID: 29326 RVA: 0x005CD12C File Offset: 0x005CC12C
		public static PdfBrush Maroon
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.Maroon);
							num = 1;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 2;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00C9;
							case 1:
								goto IL_00C9;
							case 2:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Maroon))
								{
									num = 3;
									continue;
								}
								goto IL_00AE;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Maroon] as PdfBrush;
								num = 4;
								continue;
							case 4:
								goto IL_00AE;
							case 5:
								goto IL_00C7;
							case 6:
								goto IL_00D6;
							}
							goto IL_0032;
							IL_00AE:
							num = 0;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumAquamarine default brush.
		/// </summary>
		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x0600728F RID: 29327 RVA: 0x005CD23C File Offset: 0x005CC23C
		public static PdfBrush MediumAquamarine
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumAquamarine);
							num = 1;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 5;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 1:
								goto IL_00C9;
							case 2:
								goto IL_00C7;
							case 3:
								goto IL_00D6;
							case 4:
								goto IL_00AE;
							case 5:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumAquamarine))
								{
									num = 6;
									continue;
								}
								goto IL_00AE;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumAquamarine] as PdfBrush;
								num = 4;
								continue;
							}
							goto IL_0032;
							IL_00AE:
							num = 0;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumBlue default brush.
		/// </summary>
		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06007290 RID: 29328 RVA: 0x005CD34C File Offset: 0x005CC34C
		public static PdfBrush MediumBlue
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0044:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00AB:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumBlue);
							num = 3;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 6;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00DB;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumBlue] as PdfBrush;
								num = 2;
								continue;
							case 2:
								goto IL_00C0;
							case 3:
								goto IL_00DB;
							case 4:
								goto IL_00E8;
							case 5:
								goto IL_00D9;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumBlue))
								{
									num = 1;
									continue;
								}
								goto IL_00C0;
							}
							goto IL_0044;
							IL_00C0:
							num = 0;
							continue;
							IL_00DB:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
						IL_00D9:
						goto IL_00AB;
					}
					IL_00E8:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumOrchid default brush.
		/// </summary>
		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06007291 RID: 29329 RVA: 0x005CD45C File Offset: 0x005CC45C
		public static PdfBrush MediumOrchid
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumOrchid);
							num = 2;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 1;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00C9;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumOrchid))
								{
									num = 6;
									continue;
								}
								goto IL_00AE;
							case 2:
								goto IL_00C9;
							case 3:
								goto IL_00AE;
							case 4:
								goto IL_00D6;
							case 5:
								goto IL_00C7;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumOrchid] as PdfBrush;
								num = 3;
								continue;
							}
							goto IL_0032;
							IL_00AE:
							num = 0;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumPurple default brush.
		/// </summary>
		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06007292 RID: 29330 RVA: 0x005CD56C File Offset: 0x005CC56C
		public static PdfBrush MediumPurple
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumPurple);
							num = 4;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 0;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumPurple))
								{
									num = 5;
									continue;
								}
								goto IL_00AE;
							case 1:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 2:
								goto IL_00C7;
							case 3:
								goto IL_00AE;
							case 4:
								goto IL_00C9;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumPurple] as PdfBrush;
								num = 3;
								continue;
							case 6:
								goto IL_00D6;
							}
							goto IL_0032;
							IL_00AE:
							num = 1;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumSeaGreen default brush.
		/// </summary>
		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06007293 RID: 29331 RVA: 0x005CD67C File Offset: 0x005CC67C
		public static PdfBrush MediumSeaGreen
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumSeaGreen);
							num = 5;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 6;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumSeaGreen] as PdfBrush;
								num = 2;
								continue;
							case 1:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00C9;
							case 2:
								goto IL_00AE;
							case 3:
								goto IL_00D6;
							case 4:
								goto IL_00C7;
							case 5:
								goto IL_00C9;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumSeaGreen))
								{
									num = 0;
									continue;
								}
								goto IL_00AE;
							}
							goto IL_0032;
							IL_00AE:
							num = 1;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
						IL_00C7:
						goto IL_0099;
					}
					IL_00D6:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumSlateBlue default brush.
		/// </summary>
		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06007294 RID: 29332 RVA: 0x005CD78C File Offset: 0x005CC78C
		public static PdfBrush MediumSlateBlue
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						IL_0032:
						PdfBrush pdfBrush;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumSlateBlue);
							num = 6;
							break;
						default:
							if (false)
							{
							}
							pdfBrush = null;
							num = 0;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumSlateBlue))
								{
									num = 3;
									continue;
								}
								goto IL_00AE;
							case 1:
								goto IL_00AE;
							case 2:
								goto IL_00C7;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumSlateBlue] as PdfBrush;
								num = 1;
								continue;
							case 4:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00C9;
							case 5:
								goto IL_00D6;
							case 6:
								goto IL_00C9;
							}
							goto IL_0032;
							IL_00AE:
							num = 4;
							continue;
							IL_00C9:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
						IL_00C7:
						goto IL_0099;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumSpringGreen default brush.
		/// </summary>
		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06007295 RID: 29333 RVA: 0x005CD89C File Offset: 0x005CC89C
		public static PdfBrush MediumSpringGreen
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009E:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumSpringGreen);
						num = 5;
						break;
					default:
						if (false)
						{
						}
						goto IL_0056;
					}
					for (;;)
					{
						IL_0034:
						switch (num)
						{
						case 0:
							goto IL_00B0;
						case 1:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumSpringGreen] as PdfBrush;
							num = 0;
							continue;
						case 2:
							if (pdfBrush == null)
							{
								num = 4;
								continue;
							}
							goto IL_00CB;
						case 3:
							goto IL_00D8;
						case 4:
							goto IL_00C9;
						case 5:
							goto IL_00CB;
						case 6:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumSpringGreen))
							{
								num = 1;
								continue;
							}
							goto IL_00B0;
						}
						goto IL_0056;
						IL_00B0:
						num = 2;
						continue;
						IL_00CB:
						pdfBrush2 = pdfBrush;
						num = 3;
					}
					IL_00C9:
					goto IL_009E;
					IL_00D8:
					return pdfBrush2;
					IL_0056:
					pdfBrush = null;
					num = 6;
					goto IL_0034;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumTurquoise default brush.
		/// </summary>
		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06007296 RID: 29334 RVA: 0x005CD9A8 File Offset: 0x005CC9A8
		public static PdfBrush MediumTurquoise
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0096:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumTurquoise);
						num = 0;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							goto IL_00C3;
						case 1:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumTurquoise] as PdfBrush;
							num = 5;
							continue;
						case 2:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumTurquoise))
							{
								num = 1;
								continue;
							}
							goto IL_00A8;
						case 3:
							goto IL_00D0;
						case 4:
							if (pdfBrush == null)
							{
								num = 6;
								continue;
							}
							goto IL_00C3;
						case 5:
							goto IL_00A8;
						case 6:
							goto IL_00C1;
						}
						goto IL_004E;
						IL_00A8:
						num = 4;
						continue;
						IL_00C3:
						pdfBrush2 = pdfBrush;
						num = 3;
					}
					IL_00C1:
					goto IL_0096;
					IL_00D0:
					return pdfBrush2;
					IL_004E:
					pdfBrush = null;
					num = 2;
					goto IL_002C;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MediumVioletRed default brush.
		/// </summary>
		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06007297 RID: 29335 RVA: 0x005CDAB4 File Offset: 0x005CCAB4
		public static PdfBrush MediumVioletRed
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009E:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.MediumVioletRed);
						num = 1;
						break;
					default:
						if (false)
						{
						}
						goto IL_0056;
					}
					for (;;)
					{
						IL_0034:
						switch (num)
						{
						case 0:
							goto IL_00D8;
						case 1:
							goto IL_00CB;
						case 2:
							goto IL_00B0;
						case 3:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.MediumVioletRed] as PdfBrush;
							num = 2;
							continue;
						case 4:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							goto IL_00CB;
						case 5:
							goto IL_00C9;
						case 6:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MediumVioletRed))
							{
								num = 3;
								continue;
							}
							goto IL_00B0;
						}
						goto IL_0056;
						IL_00B0:
						num = 4;
						continue;
						IL_00CB:
						pdfBrush2 = pdfBrush;
						num = 0;
					}
					IL_00C9:
					goto IL_009E;
					IL_00D8:
					return pdfBrush2;
					IL_0056:
					pdfBrush = null;
					num = 6;
					goto IL_0034;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MidnightBlue default brush.
		/// </summary>
		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06007298 RID: 29336 RVA: 0x005CDBC0 File Offset: 0x005CCBC0
		public static PdfBrush MidnightBlue
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009E:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.MidnightBlue);
						num = 6;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							goto IL_00DB;
						case 1:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							goto IL_00CE;
						case 2:
							goto IL_00B3;
						case 3:
							if (true)
							{
							}
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MidnightBlue))
							{
								num = 4;
								continue;
							}
							goto IL_00B3;
						case 4:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.MidnightBlue] as PdfBrush;
							num = 2;
							continue;
						case 5:
							goto IL_00CC;
						case 6:
							goto IL_00CE;
						}
						goto IL_004E;
						IL_00B3:
						num = 1;
						continue;
						IL_00CE:
						pdfBrush2 = pdfBrush;
						num = 0;
					}
					IL_00CC:
					goto IL_009E;
					IL_00DB:
					return pdfBrush2;
					IL_004E:
					pdfBrush = null;
					num = 3;
					goto IL_002C;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MintCream default brush.
		/// </summary>
		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06007299 RID: 29337 RVA: 0x005CDCCC File Offset: 0x005CCCCC
		public static PdfBrush MintCream
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0096:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.MintCream);
						num = 1;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							goto IL_00C1;
						case 1:
							goto IL_00C3;
						case 2:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MintCream))
							{
								num = 4;
								continue;
							}
							goto IL_00A8;
						case 3:
							goto IL_00A8;
						case 4:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.MintCream] as PdfBrush;
							num = 3;
							continue;
						case 5:
							goto IL_00D0;
						case 6:
							if (pdfBrush == null)
							{
								num = 0;
								continue;
							}
							goto IL_00C3;
						}
						goto IL_004E;
						IL_00A8:
						num = 6;
						continue;
						IL_00C3:
						pdfBrush2 = pdfBrush;
						num = 5;
					}
					IL_00C1:
					goto IL_0096;
					IL_00D0:
					goto IL_00D9;
					IL_004E:
					pdfBrush = null;
					num = 2;
					goto IL_002C;
				}
				IL_00D9:
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the MistyRose default brush.
		/// </summary>
		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x0600729A RID: 29338 RVA: 0x005CDDD8 File Offset: 0x005CCDD8
		public static PdfBrush MistyRose
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0096:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.MistyRose);
						num = 2;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							goto IL_00D0;
						case 1:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.MistyRose] as PdfBrush;
							num = 4;
							continue;
						case 2:
							goto IL_00C3;
						case 3:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							goto IL_00C3;
						case 4:
							goto IL_00A8;
						case 5:
							goto IL_00C1;
						case 6:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.MistyRose))
							{
								num = 1;
								continue;
							}
							goto IL_00A8;
						}
						goto IL_004E;
						IL_00A8:
						num = 3;
						continue;
						IL_00C3:
						pdfBrush2 = pdfBrush;
						num = 0;
					}
					IL_00C1:
					goto IL_0096;
					IL_00D0:
					return pdfBrush2;
					IL_004E:
					pdfBrush = null;
					num = 6;
					goto IL_002C;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Moccasin default brush.
		/// </summary>
		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x0600729B RID: 29339 RVA: 0x005CDEE4 File Offset: 0x005CCEE4
		public static PdfBrush Moccasin
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009E:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.Moccasin);
						num = 2;
						break;
					default:
						if (false)
						{
						}
						goto IL_0056;
					}
					for (;;)
					{
						IL_0034:
						switch (num)
						{
						case 0:
							goto IL_00D8;
						case 1:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Moccasin))
							{
								num = 5;
								continue;
							}
							goto IL_00B0;
						case 2:
							goto IL_00CB;
						case 3:
							goto IL_00B0;
						case 4:
							if (pdfBrush == null)
							{
								num = 6;
								continue;
							}
							goto IL_00CB;
						case 5:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Moccasin] as PdfBrush;
							num = 3;
							continue;
						case 6:
							goto IL_00C9;
						}
						goto IL_0056;
						IL_00B0:
						num = 4;
						continue;
						IL_00CB:
						pdfBrush2 = pdfBrush;
						num = 0;
					}
					IL_00C9:
					goto IL_009E;
					IL_00D8:
					return pdfBrush2;
					IL_0056:
					pdfBrush = null;
					num = 1;
					goto IL_0034;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the NavajoWhite default brush.
		/// </summary>
		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x0600729C RID: 29340 RVA: 0x005CDFF0 File Offset: 0x005CCFF0
		public static PdfBrush NavajoWhite
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0096:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.NavajoWhite);
						num = 2;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.NavajoWhite] as PdfBrush;
							num = 3;
							continue;
						case 1:
							goto IL_00C1;
						case 2:
							goto IL_00C3;
						case 3:
							goto IL_00A8;
						case 4:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.NavajoWhite))
							{
								num = 0;
								continue;
							}
							goto IL_00A8;
						case 5:
							if (pdfBrush == null)
							{
								num = 1;
								continue;
							}
							goto IL_00C3;
						case 6:
							goto IL_00D0;
						}
						goto IL_004E;
						IL_00A8:
						num = 5;
						continue;
						IL_00C3:
						pdfBrush2 = pdfBrush;
						num = 6;
					}
					IL_00C1:
					goto IL_0096;
					IL_00D0:
					goto IL_00D9;
					IL_004E:
					pdfBrush = null;
					num = 4;
					goto IL_002C;
				}
				IL_00D9:
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Navy default brush.
		/// </summary>
		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x0600729D RID: 29341 RVA: 0x005CE0FC File Offset: 0x005CD0FC
		public static PdfBrush Navy
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0096:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.Navy);
						num = 2;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							goto IL_00C3;
						case 1:
							goto IL_00A8;
						case 2:
							goto IL_00C3;
						case 3:
							goto IL_00D0;
						case 4:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Navy] as PdfBrush;
							num = 1;
							continue;
						case 5:
							goto IL_00C1;
						case 6:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Navy))
							{
								num = 4;
								continue;
							}
							goto IL_00A8;
						}
						goto IL_004E;
						IL_00A8:
						num = 0;
						continue;
						IL_00C3:
						pdfBrush2 = pdfBrush;
						num = 3;
					}
					IL_00C1:
					goto IL_0096;
					IL_00D0:
					return pdfBrush2;
					IL_004E:
					pdfBrush = null;
					num = 6;
					goto IL_002C;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the OldLace default brush.
		/// </summary>
		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600729E RID: 29342 RVA: 0x005CE208 File Offset: 0x005CD208
		public static PdfBrush OldLace
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0096:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.OldLace);
						num = 5;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.OldLace] as PdfBrush;
							num = 6;
							continue;
						case 1:
							goto IL_00D0;
						case 2:
							if (pdfBrush == null)
							{
								num = 3;
								continue;
							}
							goto IL_00C3;
						case 3:
							goto IL_00C1;
						case 4:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.OldLace))
							{
								num = 0;
								continue;
							}
							goto IL_00A8;
						case 5:
							goto IL_00C3;
						case 6:
							goto IL_00A8;
						}
						goto IL_004E;
						IL_00A8:
						num = 2;
						continue;
						IL_00C3:
						pdfBrush2 = pdfBrush;
						num = 1;
					}
					IL_00C1:
					goto IL_0096;
					IL_00D0:
					goto IL_00D9;
					IL_004E:
					pdfBrush = null;
					num = 4;
					goto IL_002C;
				}
				IL_00D9:
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Olive default brush.
		/// </summary>
		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600729F RID: 29343 RVA: 0x005CE314 File Offset: 0x005CD314
		public static PdfBrush Olive
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009E:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.Olive);
						num = 4;
						break;
					default:
						if (false)
						{
						}
						goto IL_0056;
					}
					for (;;)
					{
						IL_0034:
						switch (num)
						{
						case 0:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Olive))
							{
								num = 6;
								continue;
							}
							goto IL_00B0;
						case 1:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							goto IL_00CB;
						case 2:
							goto IL_00D8;
						case 3:
							goto IL_00B0;
						case 4:
							goto IL_00CB;
						case 5:
							goto IL_00C9;
						case 6:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Olive] as PdfBrush;
							num = 3;
							continue;
						}
						goto IL_0056;
						IL_00B0:
						num = 1;
						continue;
						IL_00CB:
						pdfBrush2 = pdfBrush;
						num = 2;
					}
					IL_00C9:
					goto IL_009E;
					IL_00D8:
					return pdfBrush2;
					IL_0056:
					pdfBrush = null;
					num = 0;
					goto IL_0034;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the OliveDrab default brush.
		/// </summary>
		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x060072A0 RID: 29344 RVA: 0x005CE420 File Offset: 0x005CD420
		public static PdfBrush OliveDrab
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009E:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.OliveDrab);
						num = 3;
						break;
					default:
						if (false)
						{
						}
						goto IL_0056;
					}
					for (;;)
					{
						IL_0034:
						switch (num)
						{
						case 0:
							goto IL_00C9;
						case 1:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.OliveDrab] as PdfBrush;
							num = 6;
							continue;
						case 2:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.OliveDrab))
							{
								num = 1;
								continue;
							}
							goto IL_00B0;
						case 3:
							goto IL_00CB;
						case 4:
							goto IL_00D8;
						case 5:
							if (pdfBrush == null)
							{
								num = 0;
								continue;
							}
							goto IL_00CB;
						case 6:
							goto IL_00B0;
						}
						goto IL_0056;
						IL_00B0:
						num = 5;
						continue;
						IL_00CB:
						pdfBrush2 = pdfBrush;
						num = 4;
					}
					IL_00C9:
					goto IL_009E;
					IL_00D8:
					return pdfBrush2;
					IL_0056:
					pdfBrush = null;
					num = 2;
					goto IL_0034;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Orange default brush.
		/// </summary>
		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x060072A1 RID: 29345 RVA: 0x005CE52C File Offset: 0x005CD52C
		public static PdfBrush Orange
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009E:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.Orange);
						num = 2;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							goto IL_00B3;
						case 1:
							goto IL_00CC;
						case 2:
							goto IL_00CE;
						case 3:
							if (pdfBrush == null)
							{
								num = 1;
								continue;
							}
							goto IL_00CE;
						case 4:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Orange))
							{
								num = 5;
								continue;
							}
							goto IL_00B3;
						case 5:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Orange] as PdfBrush;
							num = 0;
							continue;
						case 6:
							goto IL_00DB;
						}
						goto IL_004E;
						IL_00B3:
						num = 3;
						continue;
						IL_00CE:
						pdfBrush2 = pdfBrush;
						num = 6;
					}
					IL_00CC:
					goto IL_009E;
					IL_00DB:
					return pdfBrush2;
					IL_004E:
					pdfBrush = null;
					if (true)
					{
					}
					num = 4;
					goto IL_002C;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the OrangeRed default brush.
		/// </summary>
		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x060072A2 RID: 29346 RVA: 0x005CE638 File Offset: 0x005CD638
		public static PdfBrush OrangeRed
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009C:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.OrangeRed);
						num = 3;
						break;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					for (;;)
					{
						IL_002C:
						switch (num)
						{
						case 0:
							goto IL_00E4;
						case 1:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.OrangeRed] as PdfBrush;
							num = 5;
							continue;
						case 2:
							if (pdfBrush == null)
							{
								num = 4;
								continue;
							}
							goto IL_00CF;
						case 3:
							goto IL_00CF;
						case 4:
							goto IL_00CD;
						case 5:
							goto IL_00B4;
						case 6:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.OrangeRed))
							{
								num = 1;
								continue;
							}
							goto IL_00B4;
						}
						goto IL_004E;
						IL_00B4:
						num = 2;
						continue;
						IL_00CF:
						if (true)
						{
						}
						pdfBrush2 = pdfBrush;
						num = 0;
					}
					IL_00CD:
					goto IL_009C;
					IL_00E4:
					return pdfBrush2;
					IL_004E:
					pdfBrush = null;
					num = 6;
					goto IL_002C;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Orchid default brush.
		/// </summary>
		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x060072A3 RID: 29347 RVA: 0x005CE750 File Offset: 0x005CD750
		public static PdfBrush Orchid
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					PdfBrush pdfBrush;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00A4:
						pdfBrush = PdfBrushes.ᜀ(KnownColor.Orchid);
						num = 1;
						break;
					default:
						if (false)
						{
						}
						goto IL_0056;
					}
					for (;;)
					{
						IL_0034:
						switch (num)
						{
						case 0:
							goto IL_00BC;
						case 1:
							goto IL_00D7;
						case 2:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Orchid] as PdfBrush;
							num = 0;
							continue;
						case 3:
							goto IL_00E4;
						case 4:
							if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Orchid))
							{
								num = 2;
								continue;
							}
							goto IL_00BC;
						case 5:
							goto IL_00D5;
						case 6:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							goto IL_00D7;
						}
						goto IL_0056;
						IL_00BC:
						num = 6;
						continue;
						IL_00D7:
						pdfBrush2 = pdfBrush;
						num = 3;
					}
					IL_00D5:
					goto IL_00A4;
					IL_00E4:
					return pdfBrush2;
					IL_0056:
					pdfBrush = null;
					num = 4;
					goto IL_0034;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the PaleGoldenrod default brush.
		/// </summary>
		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x060072A4 RID: 29348 RVA: 0x005CE868 File Offset: 0x005CD868
		public static PdfBrush PaleGoldenrod
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.PaleGoldenrod);
								num = 4;
								continue;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.PaleGoldenrod] as PdfBrush;
								num = 6;
								continue;
							case 2:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.PaleGoldenrod))
								{
									num = 1;
									continue;
								}
								goto IL_0098;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A3;
								default:
									goto IL_00D6;
								}
								break;
							case 4:
								goto IL_00B3;
							case 5:
								goto IL_00A3;
							case 6:
								goto IL_0098;
							}
							break;
							IL_0098:
							num = 5;
							continue;
							IL_00A3:
							if (pdfBrush == null)
							{
								num = 0;
								continue;
							}
							IL_00B3:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00D6:
					if (false)
					{
					}
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the PaleGreen default brush.
		/// </summary>
		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x060072A5 RID: 29349 RVA: 0x005CE980 File Offset: 0x005CD980
		public static PdfBrush PaleGreen
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.PaleGreen] as PdfBrush;
								num = 5;
								continue;
							case 1:
								goto IL_00BB;
							case 2:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.PaleGreen))
								{
									num = 0;
									continue;
								}
								goto IL_00A0;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00AB;
								default:
									goto IL_00DE;
								}
								break;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.PaleGreen);
								num = 1;
								continue;
							case 5:
								goto IL_00A0;
							case 6:
								goto IL_00AB;
							}
							break;
							IL_00A0:
							num = 6;
							continue;
							IL_00AB:
							if (pdfBrush == null)
							{
								num = 4;
								continue;
							}
							IL_00BB:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00DE:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the PaleTurquoise default brush.
		/// </summary>
		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x060072A6 RID: 29350 RVA: 0x005CEA98 File Offset: 0x005CDA98
		public static PdfBrush PaleTurquoise
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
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
									goto IL_00A3;
								default:
									goto IL_00D6;
								}
								break;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.PaleTurquoise))
								{
									num = 4;
									continue;
								}
								goto IL_0098;
							case 2:
								goto IL_0098;
							case 3:
								goto IL_00A3;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.PaleTurquoise] as PdfBrush;
								num = 2;
								continue;
							case 5:
								goto IL_00B3;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.PaleTurquoise);
								num = 5;
								continue;
							}
							break;
							IL_0098:
							num = 3;
							continue;
							IL_00A3:
							if (pdfBrush == null)
							{
								num = 6;
								continue;
							}
							IL_00B3:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00D6:
					if (false)
					{
					}
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the PaleVioletRed default brush.
		/// </summary>
		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x060072A7 RID: 29351 RVA: 0x005CEBB0 File Offset: 0x005CDBB0
		public static PdfBrush PaleVioletRed
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					if (true)
					{
					}
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00A0;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.PaleVioletRed))
								{
									num = 4;
									continue;
								}
								goto IL_00A0;
							case 2:
								goto IL_00BB;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.PaleVioletRed);
								num = 2;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.PaleVioletRed] as PdfBrush;
								num = 0;
								continue;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00AB;
								default:
									goto IL_00DE;
								}
								break;
							case 6:
								goto IL_00AB;
							}
							break;
							IL_00A0:
							num = 6;
							continue;
							IL_00AB:
							if (pdfBrush == null)
							{
								num = 3;
								continue;
							}
							IL_00BB:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00DE:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the PapayaWhip default brush.
		/// </summary>
		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x060072A8 RID: 29352 RVA: 0x005CECC8 File Offset: 0x005CDCC8
		public static PdfBrush PapayaWhip
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.PapayaWhip);
								num = 6;
								continue;
							case 1:
								goto IL_00A3;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.PapayaWhip] as PdfBrush;
								num = 5;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A3;
								default:
									goto IL_00D6;
								}
								break;
							case 4:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.PapayaWhip))
								{
									num = 2;
									continue;
								}
								goto IL_0098;
							case 5:
								goto IL_0098;
							case 6:
								goto IL_00B3;
							}
							break;
							IL_0098:
							num = 1;
							continue;
							IL_00A3:
							if (pdfBrush == null)
							{
								num = 0;
								continue;
							}
							IL_00B3:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00D6:
					if (false)
					{
					}
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the PeachPuff default brush.
		/// </summary>
		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x060072A9 RID: 29353 RVA: 0x005CEDE0 File Offset: 0x005CDDE0
		public static PdfBrush PeachPuff
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00AB;
								default:
									goto IL_00DE;
								}
								break;
							case 1:
								goto IL_00BB;
							case 2:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.PeachPuff))
								{
									num = 5;
									continue;
								}
								goto IL_00A0;
							case 3:
								goto IL_00AB;
							case 4:
								goto IL_00A0;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.PeachPuff] as PdfBrush;
								num = 4;
								continue;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.PeachPuff);
								num = 1;
								continue;
							}
							break;
							IL_00A0:
							num = 3;
							continue;
							IL_00AB:
							if (pdfBrush == null)
							{
								num = 6;
								continue;
							}
							IL_00BB:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00DE:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Peru default brush.
		/// </summary>
		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x060072AA RID: 29354 RVA: 0x005CEEF8 File Offset: 0x005CDEF8
		public static PdfBrush Peru
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Peru);
								num = 6;
								continue;
							case 1:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Peru] as PdfBrush;
								num = 2;
								continue;
							case 2:
								goto IL_0098;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Peru))
								{
									num = 1;
									continue;
								}
								goto IL_0098;
							case 4:
								goto IL_00A3;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A3;
								default:
									goto IL_00D6;
								}
								break;
							case 6:
								goto IL_00B3;
							}
							break;
							IL_0098:
							num = 4;
							continue;
							IL_00A3:
							if (pdfBrush == null)
							{
								num = 0;
								continue;
							}
							IL_00B3:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00D6:
					if (false)
					{
					}
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Pink default brush.
		/// </summary>
		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x060072AB RID: 29355 RVA: 0x005CF010 File Offset: 0x005CE010
		public static PdfBrush Pink
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Pink))
								{
									num = 4;
									continue;
								}
								goto IL_0098;
							case 1:
								goto IL_00B3;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Pink);
								num = 1;
								continue;
							case 3:
								goto IL_0098;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Pink] as PdfBrush;
								num = 3;
								continue;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A3;
								default:
									goto IL_00D6;
								}
								break;
							case 6:
								goto IL_00A3;
							}
							break;
							IL_0098:
							num = 6;
							continue;
							IL_00A3:
							if (pdfBrush == null)
							{
								num = 2;
								continue;
							}
							IL_00B3:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00D6:
					if (false)
					{
					}
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Plum default brush.
		/// </summary>
		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x060072AC RID: 29356 RVA: 0x005CF128 File Offset: 0x005CE128
		public static PdfBrush Plum
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00AB;
								default:
									goto IL_00DE;
								}
								break;
							case 1:
								goto IL_00AB;
							case 2:
								goto IL_00A0;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Plum))
								{
									num = 4;
									continue;
								}
								goto IL_00A0;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Plum] as PdfBrush;
								num = 2;
								continue;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Plum);
								num = 6;
								continue;
							case 6:
								goto IL_00BB;
							}
							break;
							IL_00A0:
							num = 1;
							continue;
							IL_00AB:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							IL_00BB:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00DE:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the PowderBlue default brush.
		/// </summary>
		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x060072AD RID: 29357 RVA: 0x005CF240 File Offset: 0x005CE240
		public static PdfBrush PowderBlue
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					if (true)
					{
					}
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00AB;
							case 1:
								goto IL_00BB;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00AB;
								default:
									goto IL_00DE;
								}
								break;
							case 3:
								goto IL_00A0;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.PowderBlue] as PdfBrush;
								num = 3;
								continue;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.PowderBlue);
								num = 1;
								continue;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.PowderBlue))
								{
									num = 4;
									continue;
								}
								goto IL_00A0;
							}
							break;
							IL_00A0:
							num = 0;
							continue;
							IL_00AB:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							IL_00BB:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
					}
					IL_00DE:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Purple default brush.
		/// </summary>
		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x060072AE RID: 29358 RVA: 0x005CF358 File Offset: 0x005CE358
		public static PdfBrush Purple
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Purple))
								{
									num = 4;
									continue;
								}
								goto IL_0098;
							case 1:
								goto IL_00A3;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Purple);
								num = 3;
								continue;
							case 3:
								goto IL_00B3;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Purple] as PdfBrush;
								num = 6;
								continue;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A3;
								default:
									goto IL_00D6;
								}
								break;
							case 6:
								goto IL_0098;
							}
							break;
							IL_0098:
							num = 1;
							continue;
							IL_00A3:
							if (pdfBrush == null)
							{
								num = 2;
								continue;
							}
							IL_00B3:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00D6:
					if (false)
					{
					}
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Red default brush.
		/// </summary>
		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x060072AF RID: 29359 RVA: 0x005CF470 File Offset: 0x005CE470
		public static PdfBrush Red
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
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
									goto IL_00A3;
								default:
									goto IL_00D6;
								}
								break;
							case 1:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.Red))
								{
									num = 5;
									continue;
								}
								goto IL_0098;
							case 2:
								goto IL_00B3;
							case 3:
								goto IL_00A3;
							case 4:
								goto IL_0098;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Red] as PdfBrush;
								num = 4;
								continue;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Red);
								num = 2;
								continue;
							}
							break;
							IL_0098:
							num = 3;
							continue;
							IL_00A3:
							if (pdfBrush == null)
							{
								num = 6;
								continue;
							}
							IL_00B3:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00D6:
					if (false)
					{
					}
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the RosyBrown default brush.
		/// </summary>
		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x060072B0 RID: 29360 RVA: 0x005CF588 File Offset: 0x005CE588
		public static PdfBrush RosyBrown
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						if (true)
						{
						}
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00AB;
								default:
									goto IL_00DE;
								}
								break;
							case 1:
								goto IL_00BB;
							case 2:
								goto IL_00A0;
							case 3:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.RosyBrown))
								{
									num = 6;
									continue;
								}
								goto IL_00A0;
							case 4:
								goto IL_00AB;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.RosyBrown);
								num = 1;
								continue;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.RosyBrown] as PdfBrush;
								num = 2;
								continue;
							}
							break;
							IL_00A0:
							num = 4;
							continue;
							IL_00AB:
							if (pdfBrush == null)
							{
								num = 5;
								continue;
							}
							IL_00BB:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00DE:
					if (false)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the RoyalBlue default brush.
		/// </summary>
		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x060072B1 RID: 29361 RVA: 0x005CF6A0 File Offset: 0x005CE6A0
		public static PdfBrush RoyalBlue
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.RoyalBlue] as PdfBrush;
								num = 4;
								continue;
							case 1:
								goto IL_00B3;
							case 2:
								goto IL_00A3;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.RoyalBlue);
								num = 1;
								continue;
							case 4:
								goto IL_0098;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A3;
								default:
									goto IL_00D6;
								}
								break;
							case 6:
								if (PdfBrushes.ᜀ.ContainsKey(KnownColor.RoyalBlue))
								{
									num = 0;
									continue;
								}
								goto IL_0098;
							}
							break;
							IL_0098:
							num = 2;
							continue;
							IL_00A3:
							if (pdfBrush == null)
							{
								num = 3;
								continue;
							}
							IL_00B3:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00D6:
					if (false)
					{
					}
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(dictionary);
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SaddleBrown default brush.
		/// </summary>
		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x060072B2 RID: 29362 RVA: 0x005CF7B8 File Offset: 0x005CE7B8
		public static PdfBrush SaddleBrown
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00DA;
							case 1:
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
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SaddleBrown))
									{
										goto IL_00BF;
									}
									break;
								}
								num = 4;
								continue;
							case 2:
								goto IL_00BF;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SaddleBrown);
								num = 0;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SaddleBrown] as PdfBrush;
								num = 2;
								continue;
							case 5:
								goto IL_00E7;
							case 6:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00DA;
							}
							break;
							IL_00BF:
							num = 6;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Salmon default brush.
		/// </summary>
		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x060072B3 RID: 29363 RVA: 0x005CF8D0 File Offset: 0x005CE8D0
		public static PdfBrush Salmon
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Salmon);
								num = 3;
								continue;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Salmon))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 6;
								continue;
							case 2:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D2;
							case 3:
								goto IL_00D2;
							case 4:
								goto IL_00B7;
							case 5:
								goto IL_00DF;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Salmon] as PdfBrush;
								num = 4;
								continue;
							}
							break;
							IL_00B7:
							num = 2;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00DF:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SandyBrown default brush.
		/// </summary>
		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x060072B4 RID: 29364 RVA: 0x005CF9E8 File Offset: 0x005CE9E8
		public static PdfBrush SandyBrown
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D2;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SandyBrown);
								num = 0;
								continue;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SandyBrown] as PdfBrush;
								num = 3;
								continue;
							case 3:
								goto IL_00B7;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SandyBrown))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 2;
								continue;
							case 5:
								goto IL_00DF;
							case 6:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D2;
							}
							break;
							IL_00B7:
							num = 6;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00DF:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SeaGreen default brush.
		/// </summary>
		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x060072B5 RID: 29365 RVA: 0x005CFB00 File Offset: 0x005CEB00
		public static PdfBrush SeaGreen
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SeaGreen))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 6;
								continue;
							case 1:
								goto IL_00D2;
							case 2:
								goto IL_00DF;
							case 3:
								goto IL_00B7;
							case 4:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00D2;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SeaGreen);
								num = 1;
								continue;
							case 6:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SeaGreen] as PdfBrush;
								num = 3;
								continue;
							}
							break;
							IL_00B7:
							num = 4;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SeaShell default brush.
		/// </summary>
		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x060072B6 RID: 29366 RVA: 0x005CFC18 File Offset: 0x005CEC18
		public static PdfBrush SeaShell
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00DF;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SeaShell))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 5;
								continue;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SeaShell);
								num = 6;
								continue;
							case 3:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00D2;
							case 4:
								goto IL_00B7;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SeaShell] as PdfBrush;
								num = 4;
								continue;
							case 6:
								goto IL_00D2;
							}
							break;
							IL_00B7:
							num = 3;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
							num = 0;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Sienna default brush.
		/// </summary>
		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x060072B7 RID: 29367 RVA: 0x005CFD30 File Offset: 0x005CED30
		public static PdfBrush Sienna
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Sienna))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 2;
								continue;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Sienna);
								num = 6;
								continue;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Sienna] as PdfBrush;
								num = 5;
								continue;
							case 3:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D2;
							case 4:
								goto IL_00DF;
							case 5:
								goto IL_00B7;
							case 6:
								goto IL_00D2;
							}
							break;
							IL_00B7:
							num = 3;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Silver default brush.
		/// </summary>
		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x060072B8 RID: 29368 RVA: 0x005CFE48 File Offset: 0x005CEE48
		public static PdfBrush Silver
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Silver] as PdfBrush;
								num = 6;
								continue;
							case 1:
								goto IL_00E4;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Silver);
								num = 1;
								continue;
							case 3:
								goto IL_00F1;
							case 4:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00E4;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Silver))
									{
										goto IL_00C9;
									}
									break;
								}
								num = 0;
								continue;
							case 6:
								goto IL_00C9;
							}
							break;
							IL_00C9:
							num = 4;
							continue;
							IL_00E4:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00F1:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SkyBlue default brush.
		/// </summary>
		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x060072B9 RID: 29369 RVA: 0x005CFF60 File Offset: 0x005CEF60
		public static PdfBrush SkyBlue
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SkyBlue))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 3;
								continue;
							case 1:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00DA;
							case 2:
								goto IL_00DA;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SkyBlue] as PdfBrush;
								num = 5;
								continue;
							case 4:
								if (true)
								{
								}
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SkyBlue);
								num = 2;
								continue;
							case 5:
								goto IL_00B7;
							case 6:
								goto IL_00E7;
							}
							break;
							IL_00B7:
							num = 1;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SlateBlue default brush.
		/// </summary>
		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x060072BA RID: 29370 RVA: 0x005D0078 File Offset: 0x005CF078
		public static PdfBrush SlateBlue
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00BF;
							case 1:
								goto IL_00DA;
							case 2:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SlateBlue] as PdfBrush;
								num = 0;
								continue;
							case 3:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00DA;
							case 4:
								goto IL_00E7;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SlateBlue);
								num = 1;
								continue;
							case 6:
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
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SlateBlue))
									{
										goto IL_00BF;
									}
									break;
								}
								num = 2;
								continue;
							}
							break;
							IL_00BF:
							num = 3;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SlateGray default brush.
		/// </summary>
		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x060072BB RID: 29371 RVA: 0x005D0190 File Offset: 0x005CF190
		public static PdfBrush SlateGray
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00F1;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SlateGray);
								num = 2;
								continue;
							case 2:
								goto IL_00E4;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SlateGray))
									{
										goto IL_00C9;
									}
									break;
								}
								num = 4;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SlateGray] as PdfBrush;
								num = 6;
								continue;
							case 5:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00E4;
							case 6:
								goto IL_00C9;
							}
							break;
							IL_00C9:
							num = 5;
							continue;
							IL_00E4:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00F1:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Snow default brush.
		/// </summary>
		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060072BC RID: 29372 RVA: 0x005D02A8 File Offset: 0x005CF2A8
		public static PdfBrush Snow
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							if (true)
							{
							}
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Snow] as PdfBrush;
								num = 2;
								continue;
							case 1:
								goto IL_00E7;
							case 2:
								goto IL_00BF;
							case 3:
								goto IL_00DA;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Snow);
								num = 3;
								continue;
							case 5:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Snow))
									{
										goto IL_00BF;
									}
									break;
								}
								num = 0;
								continue;
							case 6:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00DA;
							}
							break;
							IL_00BF:
							num = 6;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 1;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SpringGreen default brush.
		/// </summary>
		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060072BD RID: 29373 RVA: 0x005D03C0 File Offset: 0x005CF3C0
		public static PdfBrush SpringGreen
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00DF;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SpringGreen);
								num = 5;
								continue;
							case 2:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D2;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SpringGreen] as PdfBrush;
								num = 6;
								continue;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SpringGreen))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 3;
								continue;
							case 5:
								goto IL_00D2;
							case 6:
								goto IL_00B7;
							}
							break;
							IL_00B7:
							num = 2;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
							num = 0;
						}
					}
					IL_00DF:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the SteelBlue default brush.
		/// </summary>
		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x060072BE RID: 29374 RVA: 0x005D04D8 File Offset: 0x005CF4D8
		public static PdfBrush SteelBlue
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00E4;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.SteelBlue))
									{
										goto IL_00C9;
									}
									break;
								}
								num = 3;
								continue;
							case 2:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00E4;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.SteelBlue] as PdfBrush;
								num = 6;
								continue;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.SteelBlue);
								num = 0;
								continue;
							case 5:
								goto IL_00F1;
							case 6:
								goto IL_00C9;
							}
							break;
							IL_00C9:
							num = 2;
							continue;
							IL_00E4:
							pdfBrush2 = pdfBrush;
							num = 5;
						}
					}
					IL_00F1:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Tan default brush.
		/// </summary>
		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x060072BF RID: 29375 RVA: 0x005D05F0 File Offset: 0x005CF5F0
		public static PdfBrush Tan
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Tan);
								num = 5;
								continue;
							case 1:
								goto IL_00B7;
							case 2:
								goto IL_00DF;
							case 3:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Tan] as PdfBrush;
								num = 1;
								continue;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Tan))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 3;
								continue;
							case 5:
								goto IL_00D2;
							case 6:
								if (pdfBrush == null)
								{
									num = 0;
									continue;
								}
								goto IL_00D2;
							}
							break;
							IL_00B7:
							num = 6;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Teal default brush.
		/// </summary>
		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x060072C0 RID: 29376 RVA: 0x005D0708 File Offset: 0x005CF708
		public static PdfBrush Teal
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00D2;
							case 1:
								goto IL_00DF;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Teal);
								num = 6;
								continue;
							case 3:
								goto IL_00B7;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Teal))
									{
										goto IL_00B7;
									}
									break;
								}
								num = 5;
								continue;
							case 5:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Teal] as PdfBrush;
								num = 3;
								continue;
							case 6:
								goto IL_00D2;
							}
							break;
							IL_00B7:
							num = 0;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
							num = 1;
						}
					}
					IL_00DF:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Thistle default brush.
		/// </summary>
		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x060072C1 RID: 29377 RVA: 0x005D0820 File Offset: 0x005CF820
		public static PdfBrush Thistle
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00DA;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Thistle);
								num = 5;
								continue;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Thistle))
									{
										goto IL_00BF;
									}
									break;
								}
								num = 4;
								continue;
							case 3:
								goto IL_00E7;
							case 4:
								pdfBrush = PdfBrushes.ᜀ[KnownColor.Thistle] as PdfBrush;
								num = 6;
								continue;
							case 5:
								if (true)
								{
								}
								goto IL_00DA;
							case 6:
								goto IL_00BF;
							}
							break;
							IL_00BF:
							num = 0;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Tomato default brush.
		/// </summary>
		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x060072C2 RID: 29378 RVA: 0x005D0938 File Offset: 0x005CF938
		public static PdfBrush Tomato
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B7;
							case 1:
								goto IL_0078;
							case 2:
								goto IL_00DF;
							case 3:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Tomato))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0078;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							case 4:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Tomato);
								num = 6;
								continue;
							case 5:
								if (pdfBrush == null)
								{
									num = 4;
									continue;
								}
								goto IL_00D2;
							case 6:
								goto IL_00D2;
							}
							break;
							IL_0078:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Tomato] as PdfBrush;
							num = 0;
							continue;
							IL_00B7:
							num = 5;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
					}
					IL_00DF:;
				}
				if (true)
				{
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Transparent default brush.
		/// </summary>
		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x060072C3 RID: 29379 RVA: 0x005D0A50 File Offset: 0x005CFA50
		public static PdfBrush Transparent
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_007D;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Transparent);
								num = 3;
								continue;
							case 2:
								goto IL_00DE;
							case 3:
								goto IL_00D1;
							case 4:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D1;
							case 5:
								goto IL_00B6;
							case 6:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Transparent))
								{
									goto IL_00B6;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_007D;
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
							IL_007D:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Transparent] as PdfBrush;
							num = 5;
							continue;
							IL_00B6:
							num = 4;
							continue;
							IL_00D1:
							pdfBrush2 = pdfBrush;
							num = 2;
						}
					}
					IL_00DE:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Turquoise default brush.
		/// </summary>
		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060072C4 RID: 29380 RVA: 0x005D0B60 File Offset: 0x005CFB60
		public static PdfBrush Turquoise
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00DA;
							case 1:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Turquoise))
								{
									goto IL_00BF;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0078;
								default:
									if (false)
									{
									}
									num = 6;
									continue;
								}
								break;
							case 2:
								if (true)
								{
								}
								goto IL_00DA;
							case 3:
								goto IL_00E7;
							case 4:
								goto IL_00BF;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Turquoise);
								num = 2;
								continue;
							case 6:
								goto IL_0078;
							}
							break;
							IL_0078:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Turquoise] as PdfBrush;
							num = 4;
							continue;
							IL_00BF:
							num = 0;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Violet default brush.
		/// </summary>
		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060072C5 RID: 29381 RVA: 0x005D0C78 File Offset: 0x005CFC78
		public static PdfBrush Violet
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Violet))
								{
									goto IL_00BF;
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
									num = 5;
									continue;
								}
								break;
							case 1:
								goto IL_00BF;
							case 2:
								goto IL_00DA;
							case 3:
								if (pdfBrush == null)
								{
									num = 6;
									continue;
								}
								goto IL_00DA;
							case 4:
								goto IL_00E7;
							case 5:
								goto IL_0080;
							case 6:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Violet);
								num = 2;
								continue;
							}
							break;
							IL_0080:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Violet] as PdfBrush;
							num = 1;
							continue;
							IL_00BF:
							num = 3;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 4;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Wheat default brush.
		/// </summary>
		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060072C6 RID: 29382 RVA: 0x005D0D90 File Offset: 0x005CFD90
		public static PdfBrush Wheat
		{
			get
			{
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00B7;
							case 1:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Wheat))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0078;
								default:
									if (false)
									{
									}
									num = 5;
									continue;
								}
								break;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Wheat);
								num = 6;
								continue;
							case 3:
								goto IL_00DF;
							case 4:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00D2;
							case 5:
								goto IL_0078;
							case 6:
								goto IL_00D2;
							}
							break;
							IL_0078:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Wheat] as PdfBrush;
							num = 0;
							continue;
							IL_00B7:
							num = 4;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
							num = 3;
						}
					}
					IL_00DF:
					if (true)
					{
					}
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the White default brush.
		/// </summary>
		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060072C7 RID: 29383 RVA: 0x005D0EA8 File Offset: 0x005CFEA8
		public static PdfBrush White
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 5;
									continue;
								}
								goto IL_00DA;
							case 1:
								goto IL_00DA;
							case 2:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.White))
								{
									goto IL_00BF;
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
									num = 3;
									continue;
								}
								break;
							case 3:
								goto IL_0080;
							case 4:
								goto IL_00BF;
							case 5:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.White);
								num = 1;
								continue;
							case 6:
								goto IL_00E7;
							}
							break;
							IL_0080:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.White] as PdfBrush;
							num = 4;
							continue;
							IL_00BF:
							num = 0;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 6;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the WhiteSmoke default brush.
		/// </summary>
		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060072C8 RID: 29384 RVA: 0x005D0FC0 File Offset: 0x005CFFC0
		public static PdfBrush WhiteSmoke
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.WhiteSmoke))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0078;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 1:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.WhiteSmoke);
								num = 4;
								continue;
							case 2:
								goto IL_00B7;
							case 3:
								goto IL_0078;
							case 4:
								goto IL_00D2;
							case 5:
								if (pdfBrush == null)
								{
									num = 1;
									continue;
								}
								goto IL_00D2;
							case 6:
								goto IL_00DF;
							}
							break;
							IL_0078:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.WhiteSmoke] as PdfBrush;
							num = 2;
							continue;
							IL_00B7:
							num = 5;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the Yellow default brush.
		/// </summary>
		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060072C9 RID: 29385 RVA: 0x005D10D8 File Offset: 0x005D00D8
		public static PdfBrush Yellow
		{
			get
			{
				Dictionary<object, object> dictionary;
				Monitor.Enter(dictionary = PdfBrushes.ᜀ);
				PdfBrush pdfBrush2;
				try
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 3;
									continue;
								}
								goto IL_00D2;
							case 1:
								goto IL_00D2;
							case 2:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.Yellow))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0078;
								default:
									if (false)
									{
									}
									num = 5;
									continue;
								}
								break;
							case 3:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.Yellow);
								num = 1;
								continue;
							case 4:
								goto IL_00DF;
							case 5:
								goto IL_0078;
							case 6:
								goto IL_00B7;
							}
							break;
							IL_0078:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.Yellow] as PdfBrush;
							num = 6;
							continue;
							IL_00B7:
							num = 0;
							continue;
							IL_00D2:
							pdfBrush2 = pdfBrush;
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
				return pdfBrush2;
			}
		}

		/// <summary>
		/// Gets the YellowGreen default brush.
		/// </summary>
		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x060072CA RID: 29386 RVA: 0x005D11F0 File Offset: 0x005D01F0
		public static PdfBrush YellowGreen
		{
			get
			{
				if (true)
				{
				}
				PdfBrush pdfBrush2;
				lock (PdfBrushes.ᜀ)
				{
					for (;;)
					{
						PdfBrush pdfBrush = null;
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (pdfBrush == null)
								{
									num = 2;
									continue;
								}
								goto IL_00DA;
							case 1:
								goto IL_00E7;
							case 2:
								pdfBrush = PdfBrushes.ᜀ(KnownColor.YellowGreen);
								num = 6;
								continue;
							case 3:
								goto IL_0080;
							case 4:
								goto IL_00BF;
							case 5:
								if (!PdfBrushes.ᜀ.ContainsKey(KnownColor.YellowGreen))
								{
									goto IL_00BF;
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
									num = 3;
									continue;
								}
								break;
							case 6:
								goto IL_00DA;
							}
							break;
							IL_0080:
							pdfBrush = PdfBrushes.ᜀ[KnownColor.YellowGreen] as PdfBrush;
							num = 4;
							continue;
							IL_00BF:
							num = 0;
							continue;
							IL_00DA:
							pdfBrush2 = pdfBrush;
							num = 1;
						}
					}
					IL_00E7:;
				}
				return pdfBrush2;
			}
		}

		// Token: 0x060072CB RID: 29387 RVA: 0x005D1308 File Offset: 0x005D0308
		private static PdfBrush ᜀ(KnownColor A_0)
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
			Color color = Color.FromKnownColor(A_0);
			PdfRGBColor pdfRGBColor = new PdfRGBColor(color);
			PdfBrush pdfBrush = new PdfSolidBrush(pdfRGBColor, true);
			PdfBrushes.ᜀ[color] = pdfBrush;
			return pdfBrush;
		}

		// Token: 0x060072CC RID: 29388 RVA: 0x005D136C File Offset: 0x005D036C
		// Note: this type is marked as 'beforefieldinit'.
		static PdfBrushes()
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
			PdfBrushes.ᜀ = new Dictionary<object, object>();
		}

		// Token: 0x04005E50 RID: 24144
		private string \u25D9\u0091\u009C\u00A1;

		// Token: 0x04005E51 RID: 24145
		private byte \u25D8\u008E\u00A4\u0095;

		// Token: 0x04005E52 RID: 24146
		private static Dictionary<object, object> ᜀ;
	}
}

using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents fast table with few features.
	/// </summary>
	// Token: 0x02000108 RID: 264
	public class PdfTable : PdfLayoutWidget
	{
		/// <summary>
		/// Gets the columns.
		/// </summary>
		/// <value>The table column collection</value>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x000A9690 File Offset: 0x000A8690
		public PdfColumnCollection Columns
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ = this.ᜃ();
						num = 2;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_006A;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜀ != null)
					{
						goto IL_0072;
					}
					num = 0;
				}
				IL_006A:
				if (false)
				{
				}
				IL_0072:
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets the rows.
		/// </summary>
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x000A9718 File Offset: 0x000A8718
		public PdfRowCollection Rows
		{
			get
			{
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
							goto IL_006A;
						}
						break;
					case 2:
						this.ᜁ = this.ᜂ();
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜁ != null)
					{
						goto IL_0072;
					}
					num = 2;
				}
				IL_006A:
				if (false)
				{
				}
				IL_0072:
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Gets or sets the data source.
		/// </summary>
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x000A97A0 File Offset: 0x000A87A0
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x000A97E4 File Offset: 0x000A87E4
		public object DataSource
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
				return this.ᜂ;
			}
			set
			{
				int num = 8;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						this.ᜆ = null;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C9;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 2:
						goto IL_0047;
					case 3:
						if (this.DataSourceType != PdfTableDataSourceType.TableDirect)
						{
							num2 = 6;
							continue;
						}
						return;
					case 4:
						if (this.ᜂ == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0049;
					case 5:
						goto IL_0049;
					case 6:
						this.ᜀ = null;
						num2 = 0;
						continue;
					}
					if (value == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00C9;
					IL_0049:
					num2 = 3;
					continue;
					IL_00C9:
					this.ᜂ = value;
					this.ᜅ = this.ᜀ(value);
					if (true)
					{
					}
					num2 = 4;
				}
				IL_0047:
				throw new ArgumentNullException(PdfNamedAction.b("슅\ue987ﺉ\ued8b\udd8dﾏ\ue791\ue693\uf595ﶗ", num));
			}
		}

		/// <summary>
		/// Gets or sets the data member.
		/// </summary>
		/// <value>The data member.</value>
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x000A98FC File Offset: 0x000A88FC
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x000A9940 File Offset: 0x000A8940
		public string DataMember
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
				return this.ᜆ;
			}
			set
			{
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
							break;
						default:
							goto IL_007C;
						}
						break;
					case 1:
						this.ᜆ = value;
						this.ᜅ = this.ᜀ(this.ᜂ);
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (!(this.ᜂ is DataSet))
					{
						return;
					}
					num = 1;
				}
				IL_007C:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets the datasource type of the PdfLightTable
		/// </summary>
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x000A99D4 File Offset: 0x000A89D4
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x000A9A18 File Offset: 0x000A8A18
		public PdfTableDataSourceType DataSourceType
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
				return this.ᜃ;
			}
			set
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets or sets the properties.
		/// </summary>
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x000A9A5C File Offset: 0x000A8A5C
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x000A9AE0 File Offset: 0x000A8AE0
		public PdfTableStyle Style
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜄ = new PdfTableStyle();
						num = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0069;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜄ != null)
					{
						goto IL_0071;
					}
					num = 0;
				}
				IL_0069:
				if (false)
				{
				}
				IL_0071:
				return this.ᜄ;
			}
			set
			{
				int num = 15;
				if (value != null)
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
						this.ᜄ = value;
						return;
					}
				}
				throw new ArgumentNullException(PdfNamedAction.b("\udd8cﶎﺐ\ue392\uf094\ue596\ued98\uf29a\uf89c\uec9e", num));
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether
		/// PdfLightTable should ignore sorting in data table.
		/// </summary>
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x000A9B44 File Offset: 0x000A8B44
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x000A9BC8 File Offset: 0x000A8BC8
		public bool IgnoreSorting
		{
			get
			{
				bool flag;
				for (;;)
				{
					flag = true;
					int num = 2;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							return flag;
						case 1:
							flag = this.ᜅ.ᜅ();
							num = 0;
							continue;
						case 2:
							if (this.ᜅ == null)
							{
								return flag;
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
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				return flag;
			}
			set
			{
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
							goto IL_006D;
						}
						break;
					case 2:
						this.ᜅ.ᜀ(!value);
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜅ == null)
					{
						return;
					}
					num = 2;
				}
				IL_006D:
				if (false)
				{
				}
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x000A9C4C File Offset: 0x000A8C4C
		internal bool RaiseBeginRowLayout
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
				return this.ᜈ != null;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x000A9C94 File Offset: 0x000A8C94
		internal bool RaiseEndRowLayout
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
				return this.ᜉ != null;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x000A9CDC File Offset: 0x000A8CDC
		internal bool RaiseBeginCellLayout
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
				return this.ᜊ != null;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x000A9D24 File Offset: 0x000A8D24
		internal bool RaiseEndCellLayout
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
				return this.ᜋ != null;
			}
		}

		/// <summary>
		/// Gets a value Indicates whether can cross a page.
		/// </summary>
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x000A9D6C File Offset: 0x000A8D6C
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x000A9DB0 File Offset: 0x000A8DB0
		public bool AllowCrossPages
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
				return this.ᜇ;
			}
			set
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
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// The event raised on starting row lay outing.
		/// </summary>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600087B RID: 2171 RVA: 0x000A9DF4 File Offset: 0x000A8DF4
		// (remove) Token: 0x0600087C RID: 2172 RVA: 0x000A9E88 File Offset: 0x000A8E88
		public event BeginRowLayoutEventHandler BeginRowLayout
		{
			add
			{
				for (;;)
				{
					IL_0014:
					BeginRowLayoutEventHandler beginRowLayoutEventHandler = this.ᜈ;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							BeginRowLayoutEventHandler beginRowLayoutEventHandler2;
							if (beginRowLayoutEventHandler == beginRowLayoutEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0025;
						}
						case 1:
							goto IL_007C;
						case 2:
							goto IL_0025;
						}
						break;
						IL_0025:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0014;
						default:
						{
							if (false)
							{
							}
							BeginRowLayoutEventHandler beginRowLayoutEventHandler2 = beginRowLayoutEventHandler;
							BeginRowLayoutEventHandler beginRowLayoutEventHandler3 = (BeginRowLayoutEventHandler)Delegate.Combine(beginRowLayoutEventHandler2, value);
							beginRowLayoutEventHandler = Interlocked.CompareExchange<BeginRowLayoutEventHandler>(ref this.ᜈ, beginRowLayoutEventHandler3, beginRowLayoutEventHandler2);
							num = 0;
							break;
						}
						}
					}
				}
				IL_007C:
				if (true)
				{
				}
			}
			remove
			{
				for (;;)
				{
					IL_0014:
					if (true)
					{
					}
					BeginRowLayoutEventHandler beginRowLayoutEventHandler = this.ᜈ;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							BeginRowLayoutEventHandler beginRowLayoutEventHandler2;
							if (beginRowLayoutEventHandler == beginRowLayoutEventHandler2)
							{
								num = 2;
								continue;
							}
							goto IL_002D;
						}
						case 1:
							goto IL_002D;
						case 2:
							return;
						}
						break;
						IL_002D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0014;
						default:
						{
							if (false)
							{
							}
							BeginRowLayoutEventHandler beginRowLayoutEventHandler2 = beginRowLayoutEventHandler;
							BeginRowLayoutEventHandler beginRowLayoutEventHandler3 = (BeginRowLayoutEventHandler)Delegate.Remove(beginRowLayoutEventHandler2, value);
							beginRowLayoutEventHandler = Interlocked.CompareExchange<BeginRowLayoutEventHandler>(ref this.ᜈ, beginRowLayoutEventHandler3, beginRowLayoutEventHandler2);
							num = 0;
							break;
						}
						}
					}
				}
			}
		}

		/// <summary>
		/// The event raised on having finished row lay outing.
		/// </summary>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600087D RID: 2173 RVA: 0x000A9F20 File Offset: 0x000A8F20
		// (remove) Token: 0x0600087E RID: 2174 RVA: 0x000A9FB8 File Offset: 0x000A8FB8
		public event EndRowLayoutEventHandler EndRowLayout
		{
			add
			{
				for (;;)
				{
					IL_0014:
					EndRowLayoutEventHandler endRowLayoutEventHandler = this.ᜉ;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0025;
						case 1:
							return;
						case 2:
						{
							EndRowLayoutEventHandler endRowLayoutEventHandler2;
							if (endRowLayoutEventHandler == endRowLayoutEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0025;
						}
						}
						break;
						IL_0025:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0014;
						default:
						{
							if (false)
							{
							}
							if (true)
							{
							}
							EndRowLayoutEventHandler endRowLayoutEventHandler2 = endRowLayoutEventHandler;
							EndRowLayoutEventHandler endRowLayoutEventHandler3 = (EndRowLayoutEventHandler)Delegate.Combine(endRowLayoutEventHandler2, value);
							endRowLayoutEventHandler = Interlocked.CompareExchange<EndRowLayoutEventHandler>(ref this.ᜉ, endRowLayoutEventHandler3, endRowLayoutEventHandler2);
							num = 2;
							break;
						}
						}
					}
				}
			}
			remove
			{
				for (;;)
				{
					IL_0014:
					EndRowLayoutEventHandler endRowLayoutEventHandler = this.ᜉ;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							EndRowLayoutEventHandler endRowLayoutEventHandler2;
							if (endRowLayoutEventHandler == endRowLayoutEventHandler2)
							{
								if (true)
								{
								}
								num = 1;
								continue;
							}
							goto IL_0025;
						}
						case 1:
							return;
						case 2:
							goto IL_0025;
						}
						break;
						IL_0025:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0014;
						default:
						{
							if (false)
							{
							}
							EndRowLayoutEventHandler endRowLayoutEventHandler2 = endRowLayoutEventHandler;
							EndRowLayoutEventHandler endRowLayoutEventHandler3 = (EndRowLayoutEventHandler)Delegate.Remove(endRowLayoutEventHandler2, value);
							endRowLayoutEventHandler = Interlocked.CompareExchange<EndRowLayoutEventHandler>(ref this.ᜉ, endRowLayoutEventHandler3, endRowLayoutEventHandler2);
							num = 0;
							break;
						}
						}
					}
				}
			}
		}

		/// <summary>
		/// The event raised on starting cell lay outing.
		/// </summary>
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600087F RID: 2175 RVA: 0x000AA050 File Offset: 0x000A9050
		// (remove) Token: 0x06000880 RID: 2176 RVA: 0x000AA0E8 File Offset: 0x000A90E8
		public event BeginCellLayoutEventHandler BeginCellLayout
		{
			add
			{
				for (;;)
				{
					IL_001C:
					BeginCellLayoutEventHandler beginCellLayoutEventHandler = this.ᜊ;
					int num = 0;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							goto IL_002D;
						case 1:
							return;
						case 2:
						{
							BeginCellLayoutEventHandler beginCellLayoutEventHandler2;
							if (beginCellLayoutEventHandler == beginCellLayoutEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_002D;
						}
						}
						break;
						IL_002D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001C;
						default:
						{
							if (false)
							{
							}
							BeginCellLayoutEventHandler beginCellLayoutEventHandler2 = beginCellLayoutEventHandler;
							BeginCellLayoutEventHandler beginCellLayoutEventHandler3 = (BeginCellLayoutEventHandler)Delegate.Combine(beginCellLayoutEventHandler2, value);
							beginCellLayoutEventHandler = Interlocked.CompareExchange<BeginCellLayoutEventHandler>(ref this.ᜊ, beginCellLayoutEventHandler3, beginCellLayoutEventHandler2);
							num = 2;
							break;
						}
						}
					}
				}
			}
			remove
			{
				for (;;)
				{
					IL_0014:
					BeginCellLayoutEventHandler beginCellLayoutEventHandler = this.ᜊ;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (true)
							{
							}
							BeginCellLayoutEventHandler beginCellLayoutEventHandler2;
							if (beginCellLayoutEventHandler == beginCellLayoutEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0025;
						}
						case 1:
							return;
						case 2:
							goto IL_0025;
						}
						break;
						IL_0025:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0014;
						default:
						{
							if (false)
							{
							}
							BeginCellLayoutEventHandler beginCellLayoutEventHandler2 = beginCellLayoutEventHandler;
							BeginCellLayoutEventHandler beginCellLayoutEventHandler3 = (BeginCellLayoutEventHandler)Delegate.Remove(beginCellLayoutEventHandler2, value);
							beginCellLayoutEventHandler = Interlocked.CompareExchange<BeginCellLayoutEventHandler>(ref this.ᜊ, beginCellLayoutEventHandler3, beginCellLayoutEventHandler2);
							num = 0;
							break;
						}
						}
					}
				}
			}
		}

		/// <summary>
		/// The event raised on having finished cell layout.
		/// </summary>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000881 RID: 2177 RVA: 0x000AA180 File Offset: 0x000A9180
		// (remove) Token: 0x06000882 RID: 2178 RVA: 0x000AA214 File Offset: 0x000A9214
		public event EndCellLayoutEventHandler EndCellLayout
		{
			add
			{
				for (;;)
				{
					EndCellLayoutEventHandler endCellLayoutEventHandler = this.ᜋ;
					int num = 2;
					for (;;)
					{
						EndCellLayoutEventHandler endCellLayoutEventHandler2;
						switch (num)
						{
						case 0:
							goto IL_0072;
						case 1:
							if (endCellLayoutEventHandler != endCellLayoutEventHandler2)
							{
								goto IL_0025;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 2:
							goto IL_0025;
						}
						break;
						IL_0025:
						endCellLayoutEventHandler2 = endCellLayoutEventHandler;
						EndCellLayoutEventHandler endCellLayoutEventHandler3 = (EndCellLayoutEventHandler)Delegate.Combine(endCellLayoutEventHandler2, value);
						endCellLayoutEventHandler = Interlocked.CompareExchange<EndCellLayoutEventHandler>(ref this.ᜋ, endCellLayoutEventHandler3, endCellLayoutEventHandler2);
						num = 1;
					}
				}
				IL_0072:
				if (true)
				{
				}
			}
			remove
			{
				for (;;)
				{
					EndCellLayoutEventHandler endCellLayoutEventHandler = this.ᜋ;
					int num = 0;
					for (;;)
					{
						EndCellLayoutEventHandler endCellLayoutEventHandler2;
						switch (num)
						{
						case 0:
							goto IL_0025;
						case 1:
							if (endCellLayoutEventHandler != endCellLayoutEventHandler2)
							{
								goto IL_0025;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 2:
							goto IL_0072;
						}
						break;
						IL_0025:
						endCellLayoutEventHandler2 = endCellLayoutEventHandler;
						EndCellLayoutEventHandler endCellLayoutEventHandler3 = (EndCellLayoutEventHandler)Delegate.Remove(endCellLayoutEventHandler2, value);
						endCellLayoutEventHandler = Interlocked.CompareExchange<EndCellLayoutEventHandler>(ref this.ᜋ, endCellLayoutEventHandler3, endCellLayoutEventHandler2);
						num = 1;
					}
				}
				IL_0072:
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// The event raised when the next row data is requested.
		/// </summary>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000883 RID: 2179 RVA: 0x000AA2A8 File Offset: 0x000A92A8
		// (remove) Token: 0x06000884 RID: 2180 RVA: 0x000AA33C File Offset: 0x000A933C
		public event QueryNextRowEventHandler QueryNextRow
		{
			add
			{
				for (;;)
				{
					QueryNextRowEventHandler queryNextRowEventHandler = this.ᜌ;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						QueryNextRowEventHandler queryNextRowEventHandler2;
						switch (num)
						{
						case 0:
							if (queryNextRowEventHandler != queryNextRowEventHandler2)
							{
								goto IL_002D;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						case 1:
							return;
						case 2:
							goto IL_002D;
						}
						break;
						IL_002D:
						queryNextRowEventHandler2 = queryNextRowEventHandler;
						QueryNextRowEventHandler queryNextRowEventHandler3 = (QueryNextRowEventHandler)Delegate.Combine(queryNextRowEventHandler2, value);
						queryNextRowEventHandler = Interlocked.CompareExchange<QueryNextRowEventHandler>(ref this.ᜌ, queryNextRowEventHandler3, queryNextRowEventHandler2);
						num = 0;
					}
				}
			}
			remove
			{
				for (;;)
				{
					QueryNextRowEventHandler queryNextRowEventHandler = this.ᜌ;
					int num = 1;
					for (;;)
					{
						QueryNextRowEventHandler queryNextRowEventHandler2;
						switch (num)
						{
						case 0:
							if (queryNextRowEventHandler != queryNextRowEventHandler2)
							{
								goto IL_0025;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 1:
							goto IL_0025;
						case 2:
							return;
						}
						break;
						IL_0025:
						queryNextRowEventHandler2 = queryNextRowEventHandler;
						QueryNextRowEventHandler queryNextRowEventHandler3 = (QueryNextRowEventHandler)Delegate.Remove(queryNextRowEventHandler2, value);
						queryNextRowEventHandler = Interlocked.CompareExchange<QueryNextRowEventHandler>(ref this.ᜌ, queryNextRowEventHandler3, queryNextRowEventHandler2);
						num = 0;
					}
				}
			}
		}

		/// <summary>
		/// The event raised when the column number is requested.
		/// </summary>
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000885 RID: 2181 RVA: 0x000AA3D0 File Offset: 0x000A93D0
		// (remove) Token: 0x06000886 RID: 2182 RVA: 0x000AA464 File Offset: 0x000A9464
		public event QueryColumnCountEventHandler QueryColumnCount
		{
			add
			{
				for (;;)
				{
					QueryColumnCountEventHandler queryColumnCountEventHandler = this.ᜍ;
					int num = 1;
					for (;;)
					{
						QueryColumnCountEventHandler queryColumnCountEventHandler2;
						switch (num)
						{
						case 0:
							if (queryColumnCountEventHandler != queryColumnCountEventHandler2)
							{
								goto IL_0025;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 1:
							goto IL_0025;
						case 2:
							return;
						}
						break;
						IL_0025:
						queryColumnCountEventHandler2 = queryColumnCountEventHandler;
						QueryColumnCountEventHandler queryColumnCountEventHandler3 = (QueryColumnCountEventHandler)Delegate.Combine(queryColumnCountEventHandler2, value);
						queryColumnCountEventHandler = Interlocked.CompareExchange<QueryColumnCountEventHandler>(ref this.ᜍ, queryColumnCountEventHandler3, queryColumnCountEventHandler2);
						num = 0;
					}
				}
			}
			remove
			{
				for (;;)
				{
					if (true)
					{
					}
					QueryColumnCountEventHandler queryColumnCountEventHandler = this.ᜍ;
					int num = 2;
					for (;;)
					{
						QueryColumnCountEventHandler queryColumnCountEventHandler2;
						switch (num)
						{
						case 0:
							if (queryColumnCountEventHandler != queryColumnCountEventHandler2)
							{
								goto IL_002D;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						case 1:
							return;
						case 2:
							goto IL_002D;
						}
						break;
						IL_002D:
						queryColumnCountEventHandler2 = queryColumnCountEventHandler;
						QueryColumnCountEventHandler queryColumnCountEventHandler3 = (QueryColumnCountEventHandler)Delegate.Remove(queryColumnCountEventHandler2, value);
						queryColumnCountEventHandler = Interlocked.CompareExchange<QueryColumnCountEventHandler>(ref this.ᜍ, queryColumnCountEventHandler3, queryColumnCountEventHandler2);
						num = 0;
					}
				}
			}
		}

		/// <summary>
		/// The event raised when the row number is requested.
		/// </summary>
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000887 RID: 2183 RVA: 0x000AA4F8 File Offset: 0x000A94F8
		// (remove) Token: 0x06000888 RID: 2184 RVA: 0x000AA58C File Offset: 0x000A958C
		public event QueryRowCountEventHandler QueryRowCount
		{
			add
			{
				if (true)
				{
				}
				for (;;)
				{
					QueryRowCountEventHandler queryRowCountEventHandler = this.ᜎ;
					int num = 1;
					for (;;)
					{
						QueryRowCountEventHandler queryRowCountEventHandler2;
						switch (num)
						{
						case 0:
							if (queryRowCountEventHandler != queryRowCountEventHandler2)
							{
								goto IL_002D;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 1:
							goto IL_002D;
						case 2:
							return;
						}
						break;
						IL_002D:
						queryRowCountEventHandler2 = queryRowCountEventHandler;
						QueryRowCountEventHandler queryRowCountEventHandler3 = (QueryRowCountEventHandler)Delegate.Combine(queryRowCountEventHandler2, value);
						queryRowCountEventHandler = Interlocked.CompareExchange<QueryRowCountEventHandler>(ref this.ᜎ, queryRowCountEventHandler3, queryRowCountEventHandler2);
						num = 0;
					}
				}
			}
			remove
			{
				for (;;)
				{
					QueryRowCountEventHandler queryRowCountEventHandler = this.ᜎ;
					int num = 2;
					for (;;)
					{
						QueryRowCountEventHandler queryRowCountEventHandler2;
						switch (num)
						{
						case 0:
							return;
						case 1:
							if (queryRowCountEventHandler != queryRowCountEventHandler2)
							{
								goto IL_0025;
							}
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 2:
							goto IL_0025;
						}
						break;
						IL_0025:
						queryRowCountEventHandler2 = queryRowCountEventHandler;
						QueryRowCountEventHandler queryRowCountEventHandler3 = (QueryRowCountEventHandler)Delegate.Remove(queryRowCountEventHandler2, value);
						queryRowCountEventHandler = Interlocked.CompareExchange<QueryRowCountEventHandler>(ref this.ᜎ, queryRowCountEventHandler3, queryRowCountEventHandler2);
						num = 1;
					}
				}
			}
		}

		/// <summary>
		/// Draws an element on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the element should be printed.</param>
		/// <param name="location">The location of the element.</param>
		/// <param name="width">The width of the table.</param>
		// Token: 0x06000889 RID: 2185 RVA: 0x000AA620 File Offset: 0x000A9620
		public void Draw(PdfCanvas graphics, PointF location, float width)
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
			this.Draw(graphics, location.X, location.Y, width);
		}

		/// <summary>
		/// Draws an element on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the element should be printed.</param>
		/// <param name="x">X co-ordinate of the element.</param>
		/// <param name="y">Y co-ordinate of the element.</param>
		/// <param name="width">The width of the table.</param>
		// Token: 0x0600088A RID: 2186 RVA: 0x000AA674 File Offset: 0x000A9674
		public void Draw(PdfCanvas graphics, float x, float y, float width)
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
			RectangleF rectangleF = new RectangleF(x, y, width, 0f);
			this.Draw(graphics, rectangleF);
		}

		/// <summary>
		/// Draws an element on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the element should be printed.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x0600088B RID: 2187 RVA: 0x000AA6C8 File Offset: 0x000A96C8
		public void Draw(PdfCanvas graphics, RectangleF bounds)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					this.DataSource = this.ᜄ();
					num = 0;
					continue;
				}
				if (true)
				{
				}
				if (this.ᜃ != PdfTableDataSourceType.TableDirect)
				{
					break;
				}
				num = 2;
			}
			IL_0071:
			sprᝧ sprᝧ = new sprᝧ(this);
			sprᝧ.ᜀ(graphics, bounds);
		}

		/// <summary>
		/// Draws the table starting from the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="location">The location.</param>
		/// <returns>The results of the lay outing.</returns>
		// Token: 0x0600088C RID: 2188 RVA: 0x000AA758 File Offset: 0x000A9758
		public PdfTableLayoutResult Draw(PdfNewPage page, PointF location)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					this.DataSource = this.ᜄ();
					num = 0;
					continue;
				}
				if (this.ᜃ != PdfTableDataSourceType.TableDirect)
				{
					break;
				}
				num = 2;
			}
			IL_0071:
			PdfLayoutResult pdfLayoutResult = base.Draw(page, location);
			return (PdfTableLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the table starting from the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="location">The location.</param>
		/// <param name="format">The format.</param>
		/// <returns>The results of the lay outing.</returns>
		// Token: 0x0600088D RID: 2189 RVA: 0x000AA7E8 File Offset: 0x000A97E8
		public PdfTableLayoutResult Draw(PdfNewPage page, PointF location, PdfTableLayoutFormat format)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					this.DataSource = this.ᜄ();
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (true)
				{
				}
				if (this.ᜃ != PdfTableDataSourceType.TableDirect)
				{
					break;
				}
				num = 1;
			}
			IL_0071:
			PdfLayoutResult pdfLayoutResult = base.Draw(page, location, format);
			return (PdfTableLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the table starting from the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="bounds">The bounds.</param>
		/// <returns>The results of the lay outing.</returns>
		// Token: 0x0600088E RID: 2190 RVA: 0x000AA878 File Offset: 0x000A9878
		public PdfTableLayoutResult Draw(PdfNewPage page, RectangleF bounds)
		{
			if (true)
			{
			}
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
						goto IL_0071;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					goto IL_0071;
				case 2:
					this.DataSource = this.ᜄ();
					num = 1;
					continue;
				}
				if (this.ᜃ != PdfTableDataSourceType.TableDirect)
				{
					break;
				}
				num = 2;
			}
			IL_0071:
			PdfLayoutResult pdfLayoutResult = base.Draw(page, bounds);
			return (PdfTableLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the table starting from the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="bounds">The bounds.</param>
		/// <param name="format">The format.</param>
		/// <returns>The results of the lay outing.</returns>
		// Token: 0x0600088F RID: 2191 RVA: 0x000AA908 File Offset: 0x000A9908
		public PdfTableLayoutResult Draw(PdfNewPage page, RectangleF bounds, PdfTableLayoutFormat format)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					this.DataSource = this.ᜄ();
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					break;
				}
				if (this.ᜃ != PdfTableDataSourceType.TableDirect)
				{
					break;
				}
				num = 1;
			}
			IL_0071:
			PdfLayoutResult pdfLayoutResult = base.Draw(page, bounds, format);
			return (PdfTableLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the table starting from the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="x">The x coordinate.</param>
		/// <param name="y">The y coordinate.</param>
		/// <returns>The results of the lay outing.</returns>
		// Token: 0x06000890 RID: 2192 RVA: 0x000AA998 File Offset: 0x000A9998
		public PdfTableLayoutResult Draw(PdfNewPage page, float x, float y)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0069;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0069;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					this.DataSource = this.ᜄ();
					num = 0;
					continue;
				}
				if (this.ᜃ != PdfTableDataSourceType.TableDirect)
				{
					goto IL_0073;
				}
				num = 2;
			}
			IL_0069:
			if (true)
			{
			}
			IL_0073:
			PdfLayoutResult pdfLayoutResult = base.Draw(page, x, y);
			return (PdfTableLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the table starting from the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="x">The x coordinate.</param>
		/// <param name="y">The y coordinate.</param>
		/// <param name="format">The format.</param>
		/// <returns>The results of the lay outing.</returns>
		// Token: 0x06000891 RID: 2193 RVA: 0x000AAA28 File Offset: 0x000A9A28
		public PdfTableLayoutResult Draw(PdfNewPage page, float x, float y, PdfTableLayoutFormat format)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					this.DataSource = this.ᜄ();
					num = 0;
					continue;
				}
				if (this.ᜃ != PdfTableDataSourceType.TableDirect)
				{
					break;
				}
				num = 2;
			}
			IL_0071:
			PdfLayoutResult pdfLayoutResult = base.Draw(page, x, y, format);
			return (PdfTableLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the table starting from the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="x">The x coordinate.</param>
		/// <param name="y">The y coordinate.</param>
		/// <param name="width">The width.</param>
		/// <returns>The results of the lay outing.</returns>
		// Token: 0x06000892 RID: 2194 RVA: 0x000AAABC File Offset: 0x000A9ABC
		public PdfTableLayoutResult Draw(PdfNewPage page, float x, float y, float width)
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
			return this.Draw(page, x, y, width, null);
		}

		/// <summary>
		/// Draws the table starting from the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="x">The x coordinate.</param>
		/// <param name="y">The y coordinate.</param>
		/// <param name="width">The width.</param>
		/// <param name="format">The format.</param>
		/// <returns>The results of the lay outing.</returns>
		// Token: 0x06000893 RID: 2195 RVA: 0x000AAB04 File Offset: 0x000A9B04
		public PdfTableLayoutResult Draw(PdfNewPage page, float x, float y, float width, PdfTableLayoutFormat format)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					this.DataSource = this.ᜄ();
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (this.ᜃ != PdfTableDataSourceType.TableDirect)
				{
					break;
				}
				if (true)
				{
				}
				num = 1;
			}
			IL_0071:
			RectangleF rectangleF = new RectangleF(x, y, width, 0f);
			PdfLayoutResult pdfLayoutResult = base.Draw(page, rectangleF, format);
			return (PdfTableLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws an element on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the element should be printed.</param>
		/// <param name="x">X co-ordinate of the element.</param>
		/// <param name="y">Y co-ordinate of the element.</param>
		// Token: 0x06000894 RID: 2196 RVA: 0x000AABA8 File Offset: 0x000A9BA8
		public override void Draw(PdfCanvas graphics, float x, float y)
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
			SizeF clientSize = graphics.ClientSize;
			clientSize.Width -= x;
			clientSize.Height -= y;
			this.Draw(graphics, x, y, clientSize.Width);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x000AAC18 File Offset: 0x000A9C18
		protected override PdfLayoutResult Layout(PdfLayoutParams param)
		{
			int num = 18;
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
				if (param.Bounds.Width >= 0f)
				{
					sprᝧ sprᝧ = new sprᝧ(this);
					return (PdfTableLayoutResult)sprᝧ.ᜃ(param);
				}
				break;
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("잏ﮑ\uf093\ue295\uf097", num));
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x000AAC9C File Offset: 0x000A9C9C
		protected override void DrawInternal(PdfCanvas graphics)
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
			sprᝧ sprᝧ = new sprᝧ(this);
			sprᝧ.ᜀ(graphics, PointF.Empty);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x000AACEC File Offset: 0x000A9CEC
		internal void ᜀ(BeginRowLayoutEventArgs A_0)
		{
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜈ(this, A_0);
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (!this.RaiseBeginRowLayout)
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000AAD6C File Offset: 0x000A9D6C
		internal void ᜀ(EndRowLayoutEventArgs A_0)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜉ(this, A_0);
					num = 2;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					return;
				}
				if (!this.RaiseEndRowLayout)
				{
					break;
				}
				num = 0;
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000AADEC File Offset: 0x000A9DEC
		internal void ᜀ(BeginCellLayoutEventArgs A_0)
		{
			int num = 0;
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
						return;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					this.ᜊ(this, A_0);
					num = 2;
					continue;
				case 2:
					return;
				}
				if (!this.RaiseBeginCellLayout)
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000AAE6C File Offset: 0x000A9E6C
		internal void ᜀ(EndCellLayoutEventArgs A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					this.ᜋ(this, A_0);
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (!this.RaiseEndCellLayout)
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000AAEEC File Offset: 0x000A9EEC
		internal string[] ᜀ(ref int A_0)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0060;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_0076;
				case 3:
					goto IL_006E;
				}
				if (this.ᜅ == null)
				{
					num = 3;
					continue;
				}
				num = 0;
				continue;
				IL_006E:
				num = 2;
			}
			IL_0060:
			return this.ᜅ.ᜀ(ref A_0);
			IL_0076:
			if (true)
			{
			}
			return this.ᜀ(A_0);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x000AAF84 File Offset: 0x000A9F84
		internal string[] ᜆ()
		{
			string[] array2;
			for (;;)
			{
				PdfColumnCollection columns = this.Columns;
				int num = 11;
				for (;;)
				{
					int num2;
					string[] array;
					switch (num)
					{
					case 0:
						if (columns[num2].ColumnName != null)
						{
							num = 2;
							continue;
						}
						goto IL_00BA;
					case 1:
						if (num2 >= this.ᜅ.ᜈ())
						{
							num = 9;
							continue;
						}
						num = 0;
						continue;
					case 2:
						num = 8;
						continue;
					case 3:
						array = this.ᜅ.ᜇ();
						goto IL_0173;
					case 4:
						goto IL_0105;
					case 5:
						array = null;
						goto IL_0173;
					case 6:
						array2 = new string[this.ᜅ.ᜈ()];
						num = 12;
						continue;
					case 7:
						if (true)
						{
						}
						num = 5;
						continue;
					case 8:
						if (array2 == null)
						{
							num = 6;
							continue;
						}
						goto IL_006B;
					case 9:
						return array2;
					case 10:
						goto IL_0105;
					case 11:
						if (this.ᜅ == null)
						{
							num = 7;
							continue;
						}
						num = 3;
						continue;
					case 12:
						goto IL_006B;
					case 13:
						goto IL_00BA;
					}
					break;
					IL_006B:
					array2[num2] = columns[num2].ColumnName;
					num = 13;
					continue;
					IL_00BA:
					num2++;
					num = 10;
					continue;
					IL_0173:
					array2 = array;
					num2 = 0;
					num = 4;
					continue;
					IL_0105:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006B;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
				}
			}
			return array2;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x000AB118 File Offset: 0x000AA118
		private spr\u2314 ᜀ(object A_0)
		{
			switch (0)
			{
			default:
			{
				spr\u2314 spr_u;
				for (;;)
				{
					for (;;)
					{
						Array array = A_0 as Array;
						DataSet dataSet = A_0 as DataSet;
						DataColumn dataColumn = A_0 as DataColumn;
						DataTable dataTable = A_0 as DataTable;
						DataView dataView = A_0 as DataView;
						IEnumerable enumerable = A_0 as IEnumerable;
						spr_u = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (array != null)
								{
									num = 2;
									continue;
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
									num = 1;
									continue;
								}
								break;
							case 1:
								if (dataColumn != null)
								{
									num = 6;
									continue;
								}
								num = 12;
								continue;
							case 2:
								if (true)
								{
								}
								spr_u = new spr\u2314(array);
								num = 10;
								continue;
							case 3:
								if (dataSet != null)
								{
									num = 14;
									continue;
								}
								num = 9;
								continue;
							case 4:
								return spr_u;
							case 5:
								return spr_u;
							case 6:
								spr_u = new spr\u2314(dataColumn);
								num = 11;
								continue;
							case 7:
								spr_u = new spr\u2314(dataView);
								num = 13;
								continue;
							case 8:
								spr_u = new spr\u2314(dataTable);
								num = 4;
								continue;
							case 9:
								return spr_u;
							case 10:
								return spr_u;
							case 11:
								return spr_u;
							case 12:
								if (dataTable != null)
								{
									num = 8;
									continue;
								}
								num = 15;
								continue;
							case 13:
								return spr_u;
							case 14:
								spr_u = new spr\u2314(dataSet, this.ᜆ);
								num = 5;
								continue;
							case 15:
								if (dataView != null)
								{
									num = 7;
									continue;
								}
								num = 3;
								continue;
							}
							break;
						}
					}
				}
				return spr_u;
			}
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x000AB304 File Offset: 0x000AA304
		private object ᜄ()
		{
			int num = 10;
			object obj;
			try
			{
				switch (0)
				{
				default:
					for (;;)
					{
						DataTable dataTable = new DataTable();
						int num2 = 0;
						int num3 = 3;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								try
								{
									num3 = 4;
									for (;;)
									{
										switch (num3)
										{
										case 0:
										{
											IEnumerator enumerator;
											if (!enumerator.MoveNext())
											{
												num3 = 5;
												continue;
											}
											PdfRow pdfRow = (PdfRow)enumerator.Current;
											num3 = 6;
											continue;
										}
										case 1:
										{
											PdfRow pdfRow;
											dataTable.Rows.Add(pdfRow.Values);
											num3 = 2;
											continue;
										}
										case 3:
											goto IL_01A1;
										case 5:
											num3 = 3;
											continue;
										case 6:
										{
											PdfRow pdfRow;
											if (pdfRow.Values != null)
											{
												num3 = 1;
												continue;
											}
											break;
										}
										}
										IL_0158:
										num3 = 0;
										continue;
										goto IL_0158;
									}
									IL_01A1:
									goto IL_0283;
								}
								finally
								{
									for (;;)
									{
										for (;;)
										{
											IEnumerator enumerator;
											IDisposable disposable = enumerator as IDisposable;
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
												if (false)
												{
												}
												num3 = 0;
												for (;;)
												{
													switch (num3)
													{
													case 0:
														if (disposable != null)
														{
															num3 = 2;
															continue;
														}
														goto IL_020A;
													case 1:
														goto IL_0208;
													case 2:
														disposable.Dispose();
														num3 = 1;
														continue;
													}
													break;
												}
												break;
											}
										}
									}
									IL_0208:
									IL_020A:;
								}
								goto IL_020B;
								IL_0283:
								obj = dataTable;
								num3 = 8;
								continue;
							case 1:
								goto IL_0079;
							case 2:
								dataTable.Columns.Add(this.Columns[num2].ColumnName);
								num3 = 6;
								continue;
							case 3:
								goto IL_0079;
							case 4:
								if (num2 >= this.Columns.Count)
								{
									num3 = 5;
									continue;
								}
								num3 = 9;
								continue;
							case 5:
							{
								IEnumerator enumerator = this.Rows.GetEnumerator();
								num3 = 0;
								continue;
							}
							case 6:
								goto IL_020B;
							case 7:
								goto IL_020B;
							case 8:
								goto IL_0292;
							case 9:
								if (this.Columns[num2].ColumnName != null)
								{
									num3 = 2;
									continue;
								}
								dataTable.Columns.Add(string.Empty);
								num3 = 7;
								continue;
							}
							break;
							IL_0079:
							num3 = 4;
							continue;
							IL_020B:
							this.Columns[num2].Width = this.Columns[num2].Width;
							this.Columns[num2].StringFormat = this.Columns[num2].StringFormat;
							num2++;
							num3 = 1;
						}
					}
					IL_0292:
					break;
				}
			}
			catch (Exception ex)
			{
				throw new PdfException(PdfNamedAction.b("\ud887\ue689\ue98b\uef8d\ue38f\uf791뒓\uf595\uf097ﾙﾛ\uf59d肟햡첣쎥\udca7슩즫\udcad邯욱\udcb3펵颷풹즻펽ꊿꟁ뛃\ue6c5Ꟈ곉\ueccb볍뿏ꗑꟓ\uf6d5뗗믙\ua8db뷝裟蟡韣웥鳧苩觫컭鏯鷱飳菵闷铹\udcfb鷽濿省樃爅☇", num), ex);
			}
			if (true)
			{
			}
			return obj;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x000AB604 File Offset: 0x000AA604
		private PdfColumnCollection ᜃ()
		{
			switch (0)
			{
			default:
			{
				PdfColumnCollection pdfColumnCollection;
				for (;;)
				{
					pdfColumnCollection = new PdfColumnCollection();
					int num = 6;
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							return pdfColumnCollection;
						case 1:
							num2 = this.ᜁ();
							goto IL_00F6;
						case 2:
							goto IL_00A3;
						case 3:
							goto IL_00A1;
						case 4:
						{
							if (num3 >= num4)
							{
								if (true)
								{
								}
								num = 0;
								continue;
							}
							PdfColumn pdfColumn = new PdfColumn(10f);
							pdfColumnCollection.Add(pdfColumn);
							num3++;
							num = 3;
							continue;
						}
						case 5:
							num2 = this.ᜅ.ᜈ();
							goto IL_00F6;
						case 6:
							if (this.ᜅ == null)
							{
								num = 7;
								continue;
							}
							num = 5;
							continue;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A1;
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
						IL_00A3:
						num = 4;
						continue;
						IL_00A1:
						goto IL_00A3;
						IL_00F6:
						num4 = num2;
						num3 = 0;
						num = 2;
					}
				}
				return pdfColumnCollection;
			}
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x000AB71C File Offset: 0x000AA71C
		private PdfRowCollection ᜂ()
		{
			switch (0)
			{
			default:
			{
				PdfRowCollection pdfRowCollection;
				for (;;)
				{
					pdfRowCollection = new PdfRowCollection();
					int num = 2;
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						switch (num)
						{
						case 0:
							goto IL_00A6;
						case 1:
							num2 = this.ᜅ.ᜄ();
							goto IL_00F1;
						case 2:
							if (this.ᜅ == null)
							{
								num = 7;
								continue;
							}
							num = 1;
							continue;
						case 3:
							goto IL_00A4;
						case 4:
						{
							if (num3 >= num4)
							{
								num = 5;
								continue;
							}
							if (true)
							{
							}
							PdfRow pdfRow = new PdfRow();
							pdfRowCollection.Add(pdfRow);
							num3++;
							num = 3;
							continue;
						}
						case 5:
							return pdfRowCollection;
						case 6:
							num2 = this.ᜀ();
							goto IL_00F1;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A4;
							default:
								if (false)
								{
								}
								num = 6;
								continue;
							}
							break;
						}
						break;
						IL_00A6:
						num = 4;
						continue;
						IL_00A4:
						goto IL_00A6;
						IL_00F1:
						num4 = num2;
						num3 = 0;
						num = 0;
					}
				}
				return pdfRowCollection;
			}
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x000AB82C File Offset: 0x000AA82C
		private string[] ᜀ(int A_0)
		{
			string[] array;
			for (;;)
			{
				for (;;)
				{
					if (true)
					{
					}
					array = null;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					if (false)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (this.ᜌ != null)
							{
								num = 2;
								continue;
							}
							return array;
						case 1:
							return array;
						case 2:
						{
							QueryNextRowEventArgs e = new QueryNextRowEventArgs(this.Columns.Count, A_0);
							this.ᜌ(this, e);
							array = e.RowData;
							num = 1;
							continue;
						}
						}
						break;
					}
				}
			}
			return array;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x000AB8CC File Offset: 0x000AA8CC
		private int ᜁ()
		{
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				for (;;)
				{
					int num2 = 0;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num2 < 0)
							{
								num3 = 4;
								continue;
							}
							return num2;
						case 1:
							goto IL_005D;
						case 2:
						{
							QueryColumnCountEventArgs e = new QueryColumnCountEventArgs();
							this.ᜍ(this, e);
							num2 = e.ColumnCount;
							num3 = 1;
							continue;
						}
						case 3:
							if (this.ᜍ != null)
							{
								num3 = 2;
								continue;
							}
							goto IL_005D;
						case 4:
							goto IL_0071;
						}
						break;
						IL_005D:
						num3 = 0;
					}
				}
				IL_0071:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0087;
				}
			}
			IL_0087:
			if (false)
			{
			}
			throw new PdfTableException(PdfNamedAction.b("⩽\ue87f\ue781\uf683\ue385ꢇ\ue389ﾋ꺍ﺏ\ufd91뒓\uf595\uf797\uf699\ue99b\uf39d캟톡誣", num));
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x000AB99C File Offset: 0x000AA99C
		private int ᜀ()
		{
			int num = 10;
			for (;;)
			{
				for (;;)
				{
					int num2 = 0;
					int num3 = 4;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							QueryRowCountEventArgs e = new QueryRowCountEventArgs();
							this.ᜎ(this, e);
							num2 = e.RowCount;
							if (true)
							{
							}
							num3 = 1;
							continue;
						}
						case 1:
							goto IL_0055;
						case 2:
							if (num2 < 0)
							{
								num3 = 3;
								continue;
							}
							return num2;
						case 3:
							goto IL_0069;
						case 4:
							if (this.ᜍ != null)
							{
								num3 = 0;
								continue;
							}
							goto IL_0055;
						}
						break;
						IL_0055:
						num3 = 2;
					}
				}
				IL_0069:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_007F;
				}
			}
			IL_007F:
			if (false)
			{
			}
			throw new PdfTableException(PdfNamedAction.b("\udc87\ue289\ue98bﲍ\uf58f늑ﶓ\ue595뢗\uf499\uf39b뺝\uf29f춡펣향蚧", num));
		}

		// Token: 0x0400082D RID: 2093
		private new PdfColumnCollection ᜀ;

		// Token: 0x0400082E RID: 2094
		private long[] \u2609\u0092\u0098\u00A9;

		// Token: 0x0400082F RID: 2095
		private PdfRowCollection ᜁ;

		// Token: 0x04000830 RID: 2096
		private object ᜂ;

		// Token: 0x04000831 RID: 2097
		private PdfTableDataSourceType ᜃ;

		// Token: 0x04000832 RID: 2098
		private PdfTableStyle ᜄ;

		// Token: 0x04000833 RID: 2099
		private string \u25D8\u00AF\u0083\u00A3;

		// Token: 0x04000834 RID: 2100
		private spr\u2314 ᜅ;

		// Token: 0x04000835 RID: 2101
		private string ᜆ;

		// Token: 0x04000836 RID: 2102
		private bool ᜇ = true;

		// Token: 0x04000837 RID: 2103
		private BeginRowLayoutEventHandler ᜈ;

		// Token: 0x04000838 RID: 2104
		private EndRowLayoutEventHandler ᜉ;

		// Token: 0x04000839 RID: 2105
		private float \u25D8\u00A6\u0091\u007F;

		// Token: 0x0400083A RID: 2106
		private BeginCellLayoutEventHandler ᜊ;

		// Token: 0x0400083B RID: 2107
		private EndCellLayoutEventHandler ᜋ;

		// Token: 0x0400083C RID: 2108
		private float[] \u25D8\u008D\u008E\u0098;

		// Token: 0x0400083D RID: 2109
		private QueryNextRowEventHandler ᜌ;

		// Token: 0x0400083E RID: 2110
		private QueryColumnCountEventHandler ᜍ;

		// Token: 0x0400083F RID: 2111
		private QueryRowCountEventHandler ᜎ;
	}
}

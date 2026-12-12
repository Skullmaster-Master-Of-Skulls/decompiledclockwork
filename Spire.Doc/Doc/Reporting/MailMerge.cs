using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using Spire.CompoundFile.Doc;
using Spire.Doc.Collections;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Doc.Interface;

namespace Spire.Doc.Reporting
{
	// Token: 0x02000102 RID: 258
	public class MailMerge
	{
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00049CB0 File Offset: 0x00048CB0
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00049CF4 File Offset: 0x00048CF4
		public bool ClearFields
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00049D38 File Offset: 0x00048D38
		protected Document Document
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
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to remove paragraphs which contain empty merge fields
		/// </summary>
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00049D7C File Offset: 0x00048D7C
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x00049DC0 File Offset: 0x00048DC0
		public bool HideEmptyParagraphs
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
				return this.ᜈ;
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
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to remove groups which contain empty merge fields
		/// </summary>
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00049E04 File Offset: 0x00048E04
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x00049E48 File Offset: 0x00048E48
		public bool HideEmptyGroup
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
				return this.ᜉ;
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
				this.ᜉ = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00049E8C File Offset: 0x00048E8C
		private Dictionary<string, IRowsEnumerator> NestedEnums
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜌ = new Dictionary<string, IRowsEnumerator>();
						num = 2;
						continue;
					case 2:
						goto IL_006F;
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
					if (this.ᜌ != null)
					{
						break;
					}
					if (true)
					{
					}
					num = 0;
				}
				IL_006F:
				return this.ᜌ;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00049F10 File Offset: 0x00048F10
		private DataSet CurrentDataSet
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 1:
						this.ᜋ = new DataSet();
						num = 0;
						continue;
					}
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
						if (this.ᜋ != null)
						{
							goto IL_0071;
						}
						num = 1;
						break;
					}
				}
				IL_006F:
				IL_0071:
				return this.ᜋ;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00049F94 File Offset: 0x00048F94
		private Regex VariableCommandRegex
		{
			get
			{
				int num = 13;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜍ = new Regex(ClipboardData.b("噲嵴ⱶ❸奺塼≾ꪀꪂꂄ", num));
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_0086;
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
					if (this.ᜍ != null)
					{
						break;
					}
					num2 = 0;
				}
				IL_0086:
				return this.ᜍ;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x0004A030 File Offset: 0x00049030
		private Stack<MailMerge.ᜁ> GroupSelectors
		{
			get
			{
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᜎ = new Stack<MailMerge.ᜁ>();
						num = 2;
						continue;
					case 2:
						goto IL_006F;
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
						if (this.ᜎ != null)
						{
							goto IL_0071;
						}
						num = 1;
						break;
					}
				}
				IL_006F:
				IL_0071:
				return this.ᜎ;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x0004A0B4 File Offset: 0x000490B4
		public Dictionary<string, string> MappedFields
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 1:
						this.ᜑ = new Dictionary<string, string>();
						num = 0;
						continue;
					}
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
						if (this.ᜑ != null)
						{
							goto IL_0071;
						}
						num = 1;
						break;
					}
				}
				IL_006F:
				IL_0071:
				return this.ᜑ;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0004A138 File Offset: 0x00049138
		private Dictionary<string, bool> ClearFieldsState
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_006F;
					case 2:
						this.\u1718 = new Dictionary<string, bool>();
						num = 1;
						continue;
					}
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
						if (this.\u1718 != null)
						{
							goto IL_0071;
						}
						num = 2;
						break;
					}
				}
				IL_006F:
				IL_0071:
				return this.\u1718;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x0004A1BC File Offset: 0x000491BC
		private MailMergeDataSet CurrentDataSetDocIO
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 2:
						this.\u1716 = new MailMergeDataSet();
						num = 0;
						continue;
					}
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
						if (this.\u1716 != null)
						{
							goto IL_0071;
						}
						num = 2;
						break;
					}
				}
				IL_006F:
				IL_0071:
				return this.\u1716;
			}
		}

		/// <summary>
		/// Occurs during mail merge when a text merge field processing.
		/// </summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060006E1 RID: 1761 RVA: 0x0004A240 File Offset: 0x00049240
		// (remove) Token: 0x060006E2 RID: 1762 RVA: 0x0004A2D8 File Offset: 0x000492D8
		public event MergeFieldEventHandler MergeField
		{
			add
			{
				for (;;)
				{
					MergeFieldEventHandler mergeFieldEventHandler = this.\u1719;
					int num = 0;
					for (;;)
					{
						MergeFieldEventHandler mergeFieldEventHandler2;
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
								goto IL_0049;
							}
							break;
						case 1:
							return;
						case 2:
							if (mergeFieldEventHandler == mergeFieldEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0049;
						}
						break;
						IL_0049:
						mergeFieldEventHandler2 = mergeFieldEventHandler;
						MergeFieldEventHandler mergeFieldEventHandler3 = (MergeFieldEventHandler)Delegate.Combine(mergeFieldEventHandler2, value);
						mergeFieldEventHandler = Interlocked.CompareExchange<MergeFieldEventHandler>(ref this.\u1719, mergeFieldEventHandler3, mergeFieldEventHandler2);
						num = 2;
					}
				}
			}
			remove
			{
				if (true)
				{
				}
				for (;;)
				{
					MergeFieldEventHandler mergeFieldEventHandler = this.\u1719;
					int num = 1;
					for (;;)
					{
						MergeFieldEventHandler mergeFieldEventHandler2;
						switch (num)
						{
						case 0:
							if (mergeFieldEventHandler == mergeFieldEventHandler2)
							{
								num = 2;
								continue;
							}
							goto IL_0049;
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
								goto IL_0049;
							}
							break;
						case 2:
							return;
						}
						break;
						IL_0049:
						mergeFieldEventHandler2 = mergeFieldEventHandler;
						MergeFieldEventHandler mergeFieldEventHandler3 = (MergeFieldEventHandler)Delegate.Remove(mergeFieldEventHandler2, value);
						mergeFieldEventHandler = Interlocked.CompareExchange<MergeFieldEventHandler>(ref this.\u1719, mergeFieldEventHandler3, mergeFieldEventHandler2);
						num = 0;
					}
				}
			}
		}

		/// <summary>
		/// Occurs during mail merge when an image merge field processing.
		/// </summary>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060006E3 RID: 1763 RVA: 0x0004A36C File Offset: 0x0004936C
		// (remove) Token: 0x060006E4 RID: 1764 RVA: 0x0004A404 File Offset: 0x00049404
		public event MergeImageFieldEventHandler MergeImageField
		{
			add
			{
				for (;;)
				{
					MergeImageFieldEventHandler mergeImageFieldEventHandler = this.\u171A;
					int num = 2;
					for (;;)
					{
						MergeImageFieldEventHandler mergeImageFieldEventHandler2;
						switch (num)
						{
						case 0:
							return;
						case 1:
							if (mergeImageFieldEventHandler == mergeImageFieldEventHandler2)
							{
								if (true)
								{
								}
								num = 0;
								continue;
							}
							goto IL_0041;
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
								goto IL_0041;
							}
							break;
						}
						break;
						IL_0041:
						mergeImageFieldEventHandler2 = mergeImageFieldEventHandler;
						MergeImageFieldEventHandler mergeImageFieldEventHandler3 = (MergeImageFieldEventHandler)Delegate.Combine(mergeImageFieldEventHandler2, value);
						mergeImageFieldEventHandler = Interlocked.CompareExchange<MergeImageFieldEventHandler>(ref this.\u171A, mergeImageFieldEventHandler3, mergeImageFieldEventHandler2);
						num = 1;
					}
				}
			}
			remove
			{
				for (;;)
				{
					MergeImageFieldEventHandler mergeImageFieldEventHandler = this.\u171A;
					int num = 2;
					for (;;)
					{
						MergeImageFieldEventHandler mergeImageFieldEventHandler2;
						switch (num)
						{
						case 0:
							if (mergeImageFieldEventHandler == mergeImageFieldEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0049;
						case 1:
							return;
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
								goto IL_0049;
							}
							break;
						}
						break;
						IL_0049:
						mergeImageFieldEventHandler2 = mergeImageFieldEventHandler;
						MergeImageFieldEventHandler mergeImageFieldEventHandler3 = (MergeImageFieldEventHandler)Delegate.Remove(mergeImageFieldEventHandler2, value);
						mergeImageFieldEventHandler = Interlocked.CompareExchange<MergeImageFieldEventHandler>(ref this.\u171A, mergeImageFieldEventHandler3, mergeImageFieldEventHandler2);
						num = 0;
					}
				}
			}
		}

		/// <summary>
		/// Occurs during mail merge when group/table processing.
		/// </summary>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060006E5 RID: 1765 RVA: 0x0004A49C File Offset: 0x0004949C
		// (remove) Token: 0x060006E6 RID: 1766 RVA: 0x0004A530 File Offset: 0x00049530
		public event MergeGroupEventHandler MergeGroup
		{
			add
			{
				for (;;)
				{
					MergeGroupEventHandler mergeGroupEventHandler = this.\u171B;
					int num = 0;
					for (;;)
					{
						MergeGroupEventHandler mergeGroupEventHandler2;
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
								goto IL_0041;
							}
							break;
						case 1:
							goto IL_0072;
						case 2:
							if (mergeGroupEventHandler == mergeGroupEventHandler2)
							{
								num = 1;
								continue;
							}
							goto IL_0041;
						}
						break;
						IL_0041:
						mergeGroupEventHandler2 = mergeGroupEventHandler;
						MergeGroupEventHandler mergeGroupEventHandler3 = (MergeGroupEventHandler)Delegate.Combine(mergeGroupEventHandler2, value);
						mergeGroupEventHandler = Interlocked.CompareExchange<MergeGroupEventHandler>(ref this.\u171B, mergeGroupEventHandler3, mergeGroupEventHandler2);
						num = 2;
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
					if (true)
					{
					}
					MergeGroupEventHandler mergeGroupEventHandler = this.\u171B;
					int num = 2;
					for (;;)
					{
						MergeGroupEventHandler mergeGroupEventHandler2;
						switch (num)
						{
						case 0:
							return;
						case 1:
							if (mergeGroupEventHandler == mergeGroupEventHandler2)
							{
								num = 0;
								continue;
							}
							goto IL_0049;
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
								goto IL_0049;
							}
							break;
						}
						break;
						IL_0049:
						mergeGroupEventHandler2 = mergeGroupEventHandler;
						MergeGroupEventHandler mergeGroupEventHandler3 = (MergeGroupEventHandler)Delegate.Remove(mergeGroupEventHandler2, value);
						mergeGroupEventHandler = Interlocked.CompareExchange<MergeGroupEventHandler>(ref this.\u171B, mergeGroupEventHandler3, mergeGroupEventHandler2);
						num = 1;
					}
				}
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0004A5C8 File Offset: 0x000495C8
		internal MailMerge(Document A_0)
		{
			this.ᜀ = A_0;
			this.ᜂ = new SectionCollection();
			this.ᜁ = new MailMerge.ᜁ(new MailMerge.ᜁ.ᜀ(this.ᜅ));
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0004A60C File Offset: 0x0004960C
		public void Execute(string[] fieldNames, string[] fieldValues)
		{
			int num = 12;
			for (;;)
			{
				this.Document.ᜈ = true;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00EF;
					case 1:
						if (fieldNames == null)
						{
							num2 = 8;
							continue;
						}
						num2 = 5;
						continue;
					case 2:
						goto IL_00ED;
					case 3:
						if (this.ᜃ.Length > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_015E;
					case 4:
					{
						int num3 = 0;
						int count = this.Document.Sections.Count;
						num2 = 7;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EF;
						default:
							if (false)
							{
							}
							if (fieldValues == null)
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							this.ᜃ = fieldNames;
							this.ᜄ = fieldValues;
							num2 = 3;
							continue;
						}
						break;
					case 6:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 9;
							continue;
						}
						ISection section = this.Document.Sections[num3];
						this.ᜀ(section, null);
						num3++;
						num2 = 0;
						continue;
					}
					case 7:
						goto IL_00EF;
					case 8:
						goto IL_0058;
					case 9:
						goto IL_0109;
					}
					break;
					IL_00EF:
					num2 = 6;
				}
			}
			IL_0058:
			throw new ArgumentNullException(ClipboardData.b("ᑱᵳ፵ᑷṹ㉻ώ\ued7f\ue781\uf783", num));
			IL_00ED:
			throw new ArgumentNullException(ClipboardData.b("ᑱᵳ፵ᑷṹ⩻ώ\uec7f\uf781\ue183\uf585", num));
			IL_0109:
			IL_015E:
			this.Document.ᜈ = false;
		}

		/// <summary>
		/// Performs mail merge from a DataRow into the document
		/// </summary>
		/// <param name="row"></param>
		// Token: 0x060006E9 RID: 1769 RVA: 0x0004A790 File Offset: 0x00049790
		public void Execute(DataRow row)
		{
			int num = 15;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (false)
			{
			}
			if (row == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(ClipboardData.b("ݴᡶ\u0e78", num));
			}
			IL_0050:
			this.ᜁ(new spr\u1977(row));
		}

		/// <summary>
		/// Performs mail merge operation.
		/// </summary>
		/// <param name="dataSource">IEnumerable data source</param>
		// Token: 0x060006EA RID: 1770 RVA: 0x0004A7FC File Offset: 0x000497FC
		public void Execute(IEnumerable dataSource)
		{
			int num = 8;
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
				if (dataSource == null)
				{
					throw new ArgumentNullException(ClipboardData.b("੭ᅯٱᕳյ\u1777\u0f79\u0e7bᵽ\ue57f", num));
				}
				break;
			}
			MailMergeDataTable mailMergeDataTable = new MailMergeDataTable(string.Empty, dataSource);
			this.ExecuteGroup(mailMergeDataTable);
		}

		/// <summary>
		/// Performs mail merge from a DataTable
		/// </summary>
		/// <param name="table"></param>
		// Token: 0x060006EB RID: 1771 RVA: 0x0004A86C File Offset: 0x0004986C
		public void Execute(DataTable table)
		{
			int num = 15;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (false)
			{
			}
			if (table == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(ClipboardData.b("Ŵᙶ᭸\u177a\u187c", num));
			}
			IL_0050:
			this.ᜁ(new spr\u1977(table));
		}

		/// <summary>
		///  Performs mail merge from a DataView
		/// </summary>
		/// <param name="dataView"></param>
		// Token: 0x060006EC RID: 1772 RVA: 0x0004A8D8 File Offset: 0x000498D8
		public void Execute(DataView dataView)
		{
			int num = 9;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0048;
			}
			if (false)
			{
			}
			if (dataView == null)
			{
				throw new ArgumentNullException(ClipboardData.b("୮ၰݲᑴⅶၸṺ\u0a7c", num));
			}
			IL_0048:
			if (true)
			{
			}
			this.ᜁ(new sprᲯ(dataView));
		}

		/// <summary>
		/// Performs mail merge from
		/// </summary>
		/// <param name="dataReader"></param>
		// Token: 0x060006ED RID: 1773 RVA: 0x0004A944 File Offset: 0x00049944
		public void Execute(OleDbDataReader dataReader)
		{
			int num = 5;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0048;
			}
			if (false)
			{
			}
			if (dataReader == null)
			{
				throw new ArgumentNullException(ClipboardData.b("ཪ౬\u1b6eၰⅲ\u1074ᙶᵸṺ\u0f7c", num));
			}
			IL_0048:
			if (true)
			{
			}
			this.ᜁ(new spr\u22E0(dataReader));
		}

		/// <summary>
		/// Performs mail merge from a DataView
		/// </summary>
		/// <param name="dataReader"></param>
		// Token: 0x060006EE RID: 1774 RVA: 0x0004A9B0 File Offset: 0x000499B0
		public void Execute(IDataReader dataReader)
		{
			int num = 17;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			if (dataReader == null)
			{
				throw new ArgumentNullException(ClipboardData.b("፶ᡸ\u0f7aᱼ\u2d7e\ue480\ue282\ue184\ue286ﮈ", num));
			}
			IL_0050:
			this.ᜁ(new spr\u22E0(dataReader));
		}

		/// <summary>
		/// Performs Mail Merge within a region from a DataTable.
		/// </summary>
		/// <param name="table"></param>
		// Token: 0x060006EF RID: 1775 RVA: 0x0004AA1C File Offset: 0x00049A1C
		public void ExecuteWidthRegion(DataTable table)
		{
			int num = 4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (false)
			{
			}
			if (table == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(ClipboardData.b("ṩ൫౭ᱯ\u1771", num));
			}
			IL_0050:
			this.ᜂ(new spr\u1977(table));
		}

		/// <summary>
		/// Performs Mail Merge within a region from a DataView.
		/// </summary>
		/// <param name="dataView"></param>
		// Token: 0x060006F0 RID: 1776 RVA: 0x0004AA88 File Offset: 0x00049A88
		public void ExecuteWidthRegion(DataView dataView)
		{
			int num = 7;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (false)
			{
			}
			if (dataView == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(ClipboardData.b("६\u0e6eհቲ⍴Ṷᱸ౺", num));
			}
			IL_0050:
			this.ᜂ(new sprᲯ(dataView));
		}

		/// <summary>
		/// Performs Mail Merge within a region from a DataReader.
		/// </summary>
		/// <param name="dataReader"></param>
		// Token: 0x060006F1 RID: 1777 RVA: 0x0004AAF4 File Offset: 0x00049AF4
		public void ExecuteWidthRegion(IDataReader dataReader)
		{
			int num = 1;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			if (dataReader == null)
			{
				throw new ArgumentNullException(ClipboardData.b("\u0366ࡨὪ౬㵮ᑰቲᅴቶ\u0b78", num));
			}
			IL_0050:
			this.ᜂ(new spr\u22E0(dataReader));
		}

		/// <summary>
		/// Performs mail merge operation.
		/// </summary>
		/// <param name="dataSource">MailMergeDataSet</param>
		/// <param name="commands">Commands list</param>
		// Token: 0x060006F2 RID: 1778 RVA: 0x0004AB60 File Offset: 0x00049B60
		public void ExecuteWidthNestedRegion(MailMergeDataSet dataSource, List<DictionaryEntry> filters)
		{
			int num = 11;
			int num2 = 5;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					this.ᜌ.Clear();
					this.ᜌ = null;
					num2 = 6;
					continue;
				case 1:
					this.\u1713.Clear();
					this.\u1713 = null;
					num2 = 4;
					continue;
				case 2:
					goto IL_0100;
				case 3:
					if (this.\u1713 != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_01E8;
				case 4:
					goto IL_01A2;
				case 6:
					goto IL_00B4;
				case 7:
					num2 = 9;
					continue;
				case 8:
					goto IL_01D5;
				case 9:
					if (dataSource.DataSet.Count == 0)
					{
						num2 = 2;
						continue;
					}
					num2 = 8;
					continue;
				case 10:
					if (this.ᜌ != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B4;
				case 11:
				{
					if (filters.Count == 0)
					{
						num2 = 12;
						continue;
					}
					this.ᜀ();
					this.\u1714 = dataSource;
					this.\u1715 = filters;
					DictionaryEntry dictionaryEntry = filters[0];
					this.Document.ᜈ = true;
					this.ᜐ = true;
					this.ᜇ((string)dictionaryEntry.Key);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D5;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				}
				case 12:
					goto IL_01C5;
				case 13:
					num2 = 11;
					continue;
				}
				if (dataSource != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0096;
				IL_00B4:
				num2 = 3;
				continue;
				IL_01D5:
				if (filters == null)
				{
					break;
				}
				num2 = 13;
			}
			IL_0082:
			throw new ArgumentException(ClipboardData.b("ተᱲᡴ\u1a76ᡸᕺ\u197c౾ꆀ\uef82\uec84\uf486ﶈꮊ\ue48cﲎ놐\uf692\uf894\ue796\ued98\ue29a", num));
			IL_0096:
			throw new ArgumentException(ClipboardData.b("ᕰቲŴᙶ⩸Ṻॼ彾\ue880\uf082ꖄ\ue286\ue488ﮊ歷\uf68e", num));
			IL_0100:
			goto IL_0096;
			IL_01A2:
			goto IL_01E8;
			IL_01C5:
			goto IL_0082;
			IL_01E8:
			this.Document.ᜈ = false;
			this.ᜐ = false;
		}

		/// <summary>
		/// Executes nested mailmerge within a region for the specified data.
		/// </summary>
		/// <param name="conn">The Connection.</param>
		/// <param name="commands">The commands.</param>
		// Token: 0x060006F3 RID: 1779 RVA: 0x0004AD68 File Offset: 0x00049D68
		public void ExecuteWidthNestedRegion(DbConnection conn, List<DictionaryEntry> commands)
		{
			int num = 10;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DC;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DC;
					default:
						if (false)
						{
						}
						if (this.ᜋ != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0184;
					}
					break;
				case 3:
					goto IL_0059;
				case 4:
					goto IL_00F7;
				case 5:
					goto IL_0134;
				case 6:
					goto IL_011E;
				case 7:
				{
					if (commands == null)
					{
						num2 = 4;
						continue;
					}
					this.ᜀ();
					this.ᜊ = conn;
					this.ᜏ = commands;
					DictionaryEntry dictionaryEntry = commands[0];
					this.Document.ᜈ = true;
					this.ᜐ = true;
					this.ᜇ((string)dictionaryEntry.Key);
					num2 = 8;
					continue;
				}
				case 8:
					if (this.ᜌ != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0134;
				case 9:
					this.ᜋ.Clear();
					this.ᜋ = null;
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				if (conn == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 7;
				continue;
				IL_00DC:
				this.ᜌ.Clear();
				this.ᜌ = null;
				num2 = 5;
				continue;
				IL_0134:
				num2 = 2;
			}
			IL_0059:
			throw new ArgumentException(ClipboardData.b("፯ᵱ\u1a73ᡵ", num));
			IL_00F7:
			throw new ArgumentException(ClipboardData.b("፯ᵱᥳ᭵\u1977ᑹ\u187bൽ", num));
			IL_011E:
			IL_0184:
			this.Document.ᜈ = false;
			this.ᜐ = false;
		}

		/// <summary>
		/// Executes the nested region.
		/// </summary>
		/// <param name="conn">The connection.</param>
		/// <param name="commands">The commands.</param>
		/// <param name="isSqlConnection">Is sql connection</param>
		// Token: 0x060006F4 RID: 1780 RVA: 0x0004AF0C File Offset: 0x00049F0C
		public void ExecuteWidthNestedRegion(DbConnection conn, List<DictionaryEntry> commands, bool isSqlConnection)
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
			this.\u1712 = isSqlConnection;
			this.ExecuteWidthNestedRegion(conn, commands);
		}

		/// <summary>
		/// Executes the nested region.
		/// </summary>
		/// <param name="dataSet">The data set.</param>
		/// <param name="commands">The commands.</param>
		// Token: 0x060006F5 RID: 1781 RVA: 0x0004AF58 File Offset: 0x00049F58
		public void ExecuteWidthNestedRegion(DataSet dataSet, List<DictionaryEntry> commands)
		{
			int num = 11;
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_013C;
				case 1:
					goto IL_0126;
				case 2:
					if (this.ᜌ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_013C;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E1;
					default:
						if (false)
						{
						}
						if (this.\u1713 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_018C;
					}
					break;
				case 4:
					goto IL_0059;
				case 5:
					this.\u1713.Clear();
					this.\u1713 = null;
					num2 = 1;
					continue;
				case 6:
					goto IL_00E1;
				case 7:
					goto IL_0107;
				case 8:
				{
					if (true)
					{
					}
					if (commands == null)
					{
						num2 = 7;
						continue;
					}
					this.ᜀ();
					this.\u1713 = dataSet.Copy();
					this.ᜏ = commands;
					DictionaryEntry dictionaryEntry = commands[0];
					this.Document.ᜈ = true;
					this.ᜐ = true;
					this.ᜇ((string)dictionaryEntry.Key);
					num2 = 2;
					continue;
				}
				}
				if (dataSet == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 8;
				continue;
				IL_00E1:
				this.ᜌ.Clear();
				this.ᜌ = null;
				num2 = 0;
				continue;
				IL_013C:
				num2 = 3;
			}
			IL_0059:
			throw new ArgumentException(ClipboardData.b("ᕰቲŴᙶ⩸Ṻॼ", num));
			IL_0107:
			throw new ArgumentException(ClipboardData.b("ተᱲᡴ\u1a76ᡸᕺ\u197c౾", num));
			IL_0126:
			IL_018C:
			this.Document.ᜈ = false;
			this.ᜐ = false;
		}

		/// <summary>
		/// Returns a collection of mergefield names found in the document.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060006F6 RID: 1782 RVA: 0x0004B104 File Offset: 0x0004A104
		public string[] GetMergeFieldNames()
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
			List<string> list = new List<string>();
			this.ᜀ(list, null);
			return list.ToArray();
		}

		/// <summary>
		/// Gets the merge field names.
		/// </summary>
		/// <param name="groupName">Name of the region.</param>
		/// <returns></returns>
		// Token: 0x060006F7 RID: 1783 RVA: 0x0004B154 File Offset: 0x0004A154
		public string[] GetMergeFieldNames(string groupName)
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
			List<string> list = new List<string>();
			this.ᜀ(list, groupName);
			return list.ToArray();
		}

		/// <summary>
		/// Gets the merge field names.
		/// </summary>
		/// <param name="groupName">Name of the region.</param>
		/// <returns></returns>
		// Token: 0x060006F8 RID: 1784 RVA: 0x0004B1A4 File Offset: 0x0004A1A4
		public string[] GetMergeGroupNames()
		{
			switch (0)
			{
			default:
			{
				List<string> list;
				for (;;)
				{
					list = new List<string>();
					Stack<EntityEntry> stack = new Stack<EntityEntry>();
					stack.Push(new EntityEntry(this.Document));
					int num = 4;
					for (;;)
					{
						EntityEntry entityEntry;
						MergeField mergeField;
						switch (num)
						{
						case 0:
							goto IL_015F;
						case 1:
							goto IL_01F5;
						case 2:
							if (entityEntry.Current != null)
							{
								num = 16;
								continue;
							}
							goto IL_015F;
						case 3:
							if (stack.Count != 0)
							{
								num = 21;
								continue;
							}
							goto IL_01D1;
						case 4:
							goto IL_021F;
						case 5:
							if (entityEntry.Current.IsComposite)
							{
								num = 13;
								continue;
							}
							goto IL_01FA;
						case 6:
							if (true)
							{
							}
							num = 5;
							continue;
						case 7:
							if (MailMerge.ᜂ(mergeField))
							{
								num = 11;
								continue;
							}
							goto IL_015F;
						case 8:
						{
							ICompositeObject compositeObject;
							if (compositeObject.ChildObjects.Count > 0)
							{
								num = 9;
								continue;
							}
							goto IL_01FA;
						}
						case 9:
						{
							ICompositeObject compositeObject;
							stack.Push(new EntityEntry(compositeObject.ChildObjects[0]));
							num = 15;
							continue;
						}
						case 10:
							goto IL_01D1;
						case 11:
							list.Add(mergeField.FieldName);
							num = 17;
							continue;
						case 12:
							if (entityEntry.Current.DocumentObjectType == DocumentObjectType.MergeField)
							{
								num = 18;
								continue;
							}
							goto IL_015F;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_028D;
							default:
							{
								if (false)
								{
								}
								ICompositeObject compositeObject = entityEntry.Current as ICompositeObject;
								num = 8;
								continue;
							}
							}
							break;
						case 14:
							if (entityEntry.Fetch())
							{
								num = 10;
								continue;
							}
							stack.Pop();
							num = 3;
							continue;
						case 15:
							goto IL_01D1;
						case 16:
							num = 12;
							continue;
						case 17:
							goto IL_015F;
						case 18:
							goto IL_028D;
						case 19:
							if (stack.Count <= 0)
							{
								num = 1;
								continue;
							}
							goto IL_021F;
						case 20:
							if (entityEntry.Current != null)
							{
								num = 6;
								continue;
							}
							goto IL_01FA;
						case 21:
							entityEntry = stack.Peek();
							num = 0;
							continue;
						}
						break;
						IL_015F:
						num = 14;
						continue;
						IL_01D1:
						num = 19;
						continue;
						IL_01FA:
						num = 2;
						continue;
						IL_021F:
						entityEntry = stack.Peek();
						num = 20;
						continue;
						IL_028D:
						mergeField = entityEntry.Current as MergeField;
						num = 7;
					}
				}
				IL_01F5:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0004B474 File Offset: 0x0004A474
		private string[] ᜂ()
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				List<string> list;
				for (;;)
				{
					list = new List<string>();
					Stack<IEnumerator> stack = new Stack<IEnumerator>();
					stack.Push(this.Document.ChildObjects.GetEnumerator());
					int num = 21;
					for (;;)
					{
						IEnumerator enumerator;
						switch (num)
						{
						case 0:
							enumerator = stack.Peek();
							num = 3;
							continue;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 17;
								continue;
							}
							goto IL_02BE;
						case 2:
							goto IL_0137;
						case 3:
							goto IL_0137;
						case 4:
							if (enumerator.MoveNext())
							{
								num = 14;
								continue;
							}
							stack.Pop();
							num = 9;
							continue;
						case 5:
						{
							DocumentObject documentObject;
							if (documentObject != null)
							{
								num = 19;
								continue;
							}
							goto IL_0137;
						}
						case 6:
						{
							MergeField mergeField;
							if (MailMerge.ᜂ(mergeField))
							{
								num = 22;
								continue;
							}
							goto IL_0137;
						}
						case 7:
						{
							DocumentObject documentObject;
							MergeField mergeField = documentObject as MergeField;
							num = 6;
							continue;
						}
						case 8:
							if (stack.Count <= 0)
							{
								num = 23;
								continue;
							}
							goto IL_0292;
						case 9:
							if (stack.Count != 0)
							{
								goto IL_00D0;
							}
							goto IL_01CF;
						case 10:
						{
							DocumentObject documentObject;
							if (documentObject.DocumentObjectType == DocumentObjectType.MergeField)
							{
								num = 7;
								continue;
							}
							goto IL_0137;
						}
						case 11:
						{
							ICompositeObject compositeObject;
							stack.Push(compositeObject.ChildObjects.GetEnumerator());
							num = 20;
							continue;
						}
						case 12:
						{
							ICompositeObject compositeObject;
							if (compositeObject != null)
							{
								num = 15;
								continue;
							}
							goto IL_02BE;
						}
						case 13:
						{
							ICompositeObject compositeObject;
							if (compositeObject.ChildObjects.Count > 0)
							{
								num = 11;
								continue;
							}
							goto IL_02BE;
						}
						case 14:
							goto IL_01CF;
						case 15:
							num = 13;
							continue;
						case 16:
						{
							DocumentObject documentObject = enumerator.Current as DocumentObject;
							num = 5;
							continue;
						}
						case 17:
						{
							ICompositeObject compositeObject = enumerator.Current as ICompositeObject;
							num = 12;
							continue;
						}
						case 18:
							if (enumerator.Current != null)
							{
								num = 16;
								continue;
							}
							goto IL_0137;
						case 19:
							num = 10;
							continue;
						case 20:
							goto IL_01CF;
						case 21:
							goto IL_0292;
						case 22:
						{
							MergeField mergeField;
							list.Add(mergeField.FieldName);
							num = 2;
							continue;
						}
						case 23:
							goto IL_01F3;
						}
						break;
						IL_00D0:
						num = 0;
						continue;
						IL_0137:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D0;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						IL_01CF:
						num = 8;
						continue;
						IL_0292:
						enumerator = stack.Peek();
						num = 1;
						continue;
						IL_02BE:
						num = 18;
					}
				}
				IL_01F3:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0004B770 File Offset: 0x0004A770
		private void ᜀ(List<string> A_0, string A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					Section section = null;
					int num = 0;
					int count = this.Document.Sections.Count;
					int num2;
					int num3;
					int count2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0199:
						if (num >= count)
						{
							num2 = 11;
						}
						else
						{
							section = this.Document.Sections[num];
							num3 = 0;
							count2 = section.Body.Items.Count;
							num2 = 13;
						}
						break;
					default:
						if (false)
						{
						}
						num2 = 12;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_01FE;
						case 1:
						{
							int num4 = 0;
							num2 = 15;
							continue;
						}
						case 2:
						{
							int num4;
							num4++;
							num2 = 3;
							continue;
						}
						case 3:
							goto IL_016E;
						case 4:
							goto IL_018D;
						case 5:
						{
							if (num3 >= count2)
							{
								num2 = 1;
								continue;
							}
							if (true)
							{
							}
							BodyRegion bodyRegion = section.Body.Items[num3];
							this.ᜀ(A_0, bodyRegion, A_1);
							num3++;
							num2 = 8;
							continue;
						}
						case 6:
						{
							int num4;
							if (num4 >= 6)
							{
								num2 = 7;
								continue;
							}
							int num5 = 0;
							int count3 = section.HeadersFooters[num4].Items.Count;
							num2 = 0;
							continue;
						}
						case 7:
							num++;
							num2 = 4;
							continue;
						case 8:
							goto IL_01DB;
						case 9:
							goto IL_0199;
						case 10:
						{
							int num5;
							int count3;
							if (num5 >= count3)
							{
								num2 = 2;
								continue;
							}
							int num4;
							BodyRegion bodyRegion = section.HeadersFooters[num4].Items[num5];
							this.ᜀ(A_0, bodyRegion, A_1);
							num5++;
							num2 = 14;
							continue;
						}
						case 11:
							return;
						case 12:
							goto IL_018D;
						case 13:
							goto IL_01DB;
						case 14:
							goto IL_01FE;
						case 15:
							goto IL_016E;
						}
						break;
						IL_016E:
						num2 = 6;
						continue;
						IL_018D:
						num2 = 9;
						continue;
						IL_01DB:
						num2 = 5;
						continue;
						IL_01FE:
						num2 = 10;
					}
				}
				return;
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0004B9C0 File Offset: 0x0004A9C0
		private void ᜅ(IRowsEnumerator A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_011A:
				num = 8;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_00EE;
				}
				break;
			}
			MailMerge.ᜁ ᜁ;
			bool flag;
			for (;;)
			{
				IL_002F:
				int num2;
				switch (num)
				{
				case 0:
					if (!this.ᜀ(A_0))
					{
						num = 44;
						continue;
					}
					goto IL_0251;
				case 1:
					this.ᜃ(ᜁ);
					num = 45;
					continue;
				case 2:
					goto IL_0289;
				case 3:
				{
					Body body;
					if (body.Items[num2] is Paragraph)
					{
						num = 43;
						continue;
					}
					num = 34;
					continue;
				}
				case 4:
					this.ᜁ.ᜂ().FieldName = string.Empty;
					this.ᜁ.ᜆ().FieldName = string.Empty;
					num = 13;
					continue;
				case 5:
				{
					int num3;
					if (num2 > num3)
					{
						num = 19;
						continue;
					}
					num = 3;
					continue;
				}
				case 6:
					if (this.HideEmptyGroup)
					{
						num = 16;
						continue;
					}
					goto IL_01D4;
				case 7:
				{
					int num4;
					int count;
					if (num4 >= count)
					{
						num = 12;
						continue;
					}
					Table table;
					this.ᜁ(table.Rows[num4]);
					num4++;
					num = 39;
					continue;
				}
				case 8:
					if (ᜁ.ᜄ() != null)
					{
						num = 30;
						continue;
					}
					goto IL_0151;
				case 9:
					goto IL_03F5;
				case 10:
					if (this.HideEmptyGroup)
					{
						num = 1;
						continue;
					}
					goto IL_0129;
				case 11:
				{
					Body body;
					Table table = body.Items[num2] as Table;
					int num4 = 0;
					int count = table.Rows.Count;
					num = 9;
					continue;
				}
				case 12:
					goto IL_028E;
				case 13:
					goto IL_04B1;
				case 14:
					goto IL_01D4;
				case 15:
					if (this.ᜅ)
					{
						num = 24;
						continue;
					}
					goto IL_0151;
				case 16:
					this.ᜃ(ᜁ);
					num = 14;
					continue;
				case 17:
					num = 10;
					continue;
				case 18:
					if (A_0.RowsCount == 0)
					{
						num = 17;
						continue;
					}
					goto IL_0129;
				case 19:
					flag = true;
					num = 18;
					continue;
				case 20:
					if (ᜁ.ᜄ().TextBody.Owner != null)
					{
						num = 25;
						continue;
					}
					goto IL_0151;
				case 21:
					goto IL_0129;
				case 22:
				{
					int num5 = ᜁ.ᜂ().Owner.ឯ();
					int num3 = ᜁ.ᜆ().Owner.ឯ();
					Body body = ᜁ.ᜂ().Owner.Owner as Body;
					num2 = num5;
					num = 42;
					continue;
				}
				case 23:
					this.ᜃ(A_0);
					num = 2;
					continue;
				case 24:
					goto IL_011A;
				case 25:
					num = 36;
					continue;
				case 26:
					if (A_0.RowsCount == 0)
					{
						num = 28;
						continue;
					}
					goto IL_01D4;
				case 27:
					goto IL_028E;
				case 28:
					num = 6;
					continue;
				case 29:
					goto IL_0274;
				case 30:
					if (true)
					{
					}
					num = 20;
					continue;
				case 31:
					if (A_0.RowsCount == 0)
					{
						num = 22;
						continue;
					}
					goto IL_0151;
				case 32:
					if (ᜁ.ᜄ() != null)
					{
						num = 29;
						continue;
					}
					num = 37;
					continue;
				case 33:
					if (this.ᜐ)
					{
						num = 4;
						continue;
					}
					goto IL_04B1;
				case 34:
				{
					Body body;
					if (body.Items[num2] is Table)
					{
						num = 11;
						continue;
					}
					goto IL_028E;
				}
				case 35:
					goto IL_03D0;
				case 36:
					if (ᜁ.ᜄ().TextBody.Owner is Section)
					{
						num = 38;
						continue;
					}
					goto IL_0151;
				case 37:
					if (ᜁ.ᜅ() != null)
					{
						num = 23;
						continue;
					}
					return;
				case 38:
					num = 31;
					continue;
				case 39:
					goto IL_03F5;
				case 40:
					num = 0;
					continue;
				case 41:
					if (!flag)
					{
						num = 40;
						continue;
					}
					goto IL_0251;
				case 42:
					goto IL_03D0;
				case 43:
				{
					Body body;
					this.ᜂ(body.Items[num2] as Paragraph);
					num = 27;
					continue;
				}
				case 44:
					return;
				case 45:
					goto IL_0129;
				}
				goto IL_00EE;
				IL_0129:
				num = 33;
				continue;
				IL_0151:
				num = 26;
				continue;
				IL_01D4:
				this.ᜀ(ᜁ.ᜂ(), true);
				this.ᜀ(ᜁ.ᜆ(), true);
				num = 21;
				continue;
				IL_0251:
				num = 32;
				continue;
				IL_028E:
				num2++;
				num = 35;
				continue;
				IL_03D0:
				num = 5;
				continue;
				IL_03F5:
				num = 7;
				continue;
				IL_04B1:
				num = 41;
			}
			IL_0274:
			this.ᜄ(A_0);
			return;
			IL_0289:
			return;
			IL_00EE:
			flag = false;
			ᜁ = this.ᜁ;
			num = 15;
			goto IL_002F;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0004BF68 File Offset: 0x0004AF68
		private void ᜃ(MailMerge.ᜁ A_0)
		{
			int num = 18;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01A7;
				case 1:
					num2 = 9;
					continue;
				case 3:
					return;
				case 4:
					goto IL_00A7;
				case 5:
					if (A_0.ᜅ() != null)
					{
						num2 = 11;
						continue;
					}
					return;
				case 6:
					this.ᜁ(A_0);
					num2 = 4;
					continue;
				case 7:
					A_0.ᜄ().ItemEndIndex = A_0.ᜄ().ItemStartIndex;
					num2 = 8;
					continue;
				case 8:
					goto IL_015B;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A7;
					default:
						if (false)
						{
						}
						if (A_0.ᜂ().Prefix == ClipboardData.b("ⱷ᭹ṻች\ue57f톁\uf083\ue785慎ﺉ", num))
						{
							num2 = 6;
							continue;
						}
						this.ᜀ(A_0);
						num2 = 0;
						continue;
					}
					break;
				case 10:
					if (A_0.ᜄ() != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_015B;
				case 11:
					A_0.ᜅ().ᜂ = A_0.ᜅ().ᜁ;
					num2 = 3;
					continue;
				case 12:
					goto IL_00A7;
				}
				if (A_0.ᜂ().OwnerParagraph.IsInCell)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				this.ᜂ(A_0);
				num2 = 12;
				continue;
				IL_00A7:
				num2 = 10;
				continue;
				IL_01A7:
				goto IL_00A7;
				IL_015B:
				num2 = 5;
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0004C124 File Offset: 0x0004B124
		private void ᜂ(MailMerge.ᜁ A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				int num2;
				int num3;
				Body body;
				for (;;)
				{
					num = A_0.ᜂ().ឯ();
					num2 = A_0.ᜂ().OwnerParagraph.ឯ();
					num3 = A_0.ᜆ().ឯ();
					int num4 = A_0.ᜆ().OwnerParagraph.ឯ();
					body = A_0.ᜂ().OwnerParagraph.Owner as Body;
					int num5 = 3;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							goto IL_00DF;
						case 1:
							this.ᜀ(body.Items[num2 + 1] as Paragraph, 0, num3 + 1);
							num5 = 11;
							continue;
						case 2:
							goto IL_012C;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B1;
							default:
								if (false)
								{
								}
								if (num2 == num4)
								{
									num5 = 0;
									continue;
								}
								num5 = 6;
								continue;
							}
							break;
						case 4:
							this.ᜀ(body.Items[num2] as Paragraph, num, (body.Items[num2] as Paragraph).Items.Count);
							this.ᜀ(body, num2 + 1, num4);
							num5 = 9;
							continue;
						case 5:
							if (num > 0)
							{
								num5 = 4;
								continue;
							}
							goto IL_00E4;
						case 6:
							if ((body.Items[num2] as Paragraph).Items.Count > 1)
							{
								num5 = 12;
								continue;
							}
							goto IL_00E4;
						case 7:
							goto IL_032A;
						case 8:
							if (num3 == (body.Items[num2 + 1] as Paragraph).Items.Count - 1)
							{
								num5 = 2;
								continue;
							}
							goto IL_01B1;
						case 9:
							if (num3 == (body.Items[num2 + 1] as Paragraph).Items.Count - 1)
							{
								num5 = 7;
								continue;
							}
							num5 = 14;
							continue;
						case 10:
							if ((body.Items[num2 + 1] as Paragraph).Items.Count > 0)
							{
								num5 = 1;
								continue;
							}
							return;
						case 11:
							goto IL_024C;
						case 12:
							num5 = 5;
							continue;
						case 13:
							goto IL_016D;
						case 14:
							if ((body.Items[num2 + 1] as Paragraph).Items.Count > 0)
							{
								num5 = 13;
								continue;
							}
							return;
						}
						break;
						IL_00E4:
						this.ᜀ(body, num2, num4);
						num5 = 8;
						continue;
						IL_01B1:
						if (true)
						{
						}
						num5 = 10;
					}
				}
				IL_00DF:
				this.ᜀ(body.Items[num2] as Paragraph, num, num3);
				return;
				IL_012C:
				body.Items.RemoveAt(num2 + 1);
				return;
				IL_016D:
				this.ᜀ(body.Items[num2 + 1] as Paragraph, 0, num3 + 1);
				return;
				IL_024C:
				return;
				IL_032A:
				body.Items.RemoveAt(num2 + 1);
				return;
			}
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0004C460 File Offset: 0x0004B460
		private void ᜁ(MailMerge.ᜁ A_0)
		{
			switch (0)
			{
			default:
			{
				int num2;
				int cellIndex;
				int cellIndex2;
				int rowIndex;
				int rowIndex2;
				int num4;
				Table table;
				for (;;)
				{
					for (;;)
					{
						int num = A_0.ᜂ().ឯ();
						num2 = A_0.ᜆ().ឯ();
						int num3 = A_0.ᜂ().OwnerParagraph.ឯ();
						cellIndex = (A_0.ᜂ().Owner.Owner as TableCell).GetCellIndex();
						cellIndex2 = (A_0.ᜆ().Owner.Owner as TableCell).GetCellIndex();
						rowIndex = (A_0.ᜂ().Owner.Owner.Owner as TableRow).GetRowIndex();
						rowIndex2 = (A_0.ᜆ().Owner.Owner.Owner as TableRow).GetRowIndex();
						num4 = A_0.ᜆ().OwnerParagraph.ឯ();
						table = A_0.ᜂ().Owner.Owner.Owner.Owner as Table;
						this.ᜁ(A_0, table, num, num3, cellIndex, cellIndex2, rowIndex, rowIndex2);
						int num5 = 3;
						for (;;)
						{
							switch (num5)
							{
							case 0:
								num5 = 4;
								continue;
							case 1:
								goto IL_014B;
							case 2:
								num5 = 9;
								continue;
							case 3:
								if (rowIndex != rowIndex2)
								{
									num5 = 1;
									continue;
								}
								num5 = 7;
								continue;
							case 4:
								if (num2 == (table.Rows[rowIndex].Cells[cellIndex].Items[num4] as Paragraph).Items.Count - 1)
								{
									num5 = 6;
									continue;
								}
								goto IL_0224;
							case 5:
								return;
							case 6:
								goto IL_01A4;
							case 7:
								if (num == 0)
								{
									if (true)
									{
									}
									num5 = 2;
									continue;
								}
								return;
							case 8:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num5 = 10;
									continue;
								}
								break;
							case 9:
								if (num3 == 0)
								{
									num5 = 8;
									continue;
								}
								return;
							case 10:
								if (num4 == table.Rows[rowIndex].Cells[cellIndex].Items.Count - 1)
								{
									num5 = 0;
									continue;
								}
								goto IL_0224;
							}
							break;
							IL_0224:
							this.ᜀ(table.Rows[rowIndex].Cells[cellIndex].Items[num4], 0, num2);
							this.ᜀ(table.Rows[rowIndex].Cells[cellIndex], 0, num4);
							num5 = 5;
						}
					}
				}
				IL_014B:
				this.ᜀ(A_0, table, num2, num4, cellIndex, cellIndex2, rowIndex, rowIndex2);
				return;
				IL_01A4:
				table.Rows.RemoveAt(rowIndex);
				return;
			}
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0004C750 File Offset: 0x0004B750
		private void ᜁ(MailMerge.ᜁ A_0, Table A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7)
		{
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_03FD;
				case 1:
					goto IL_02D1;
				case 2:
					goto IL_02B9;
				case 3:
					if (A_6 == A_7)
					{
						num = 24;
						continue;
					}
					this.ᜀ(A_1.Rows[A_6], A_4 + 1, A_1.Rows[A_6].Cells.Count);
					num = 2;
					continue;
				case 4:
					if (A_6 != A_7)
					{
						if (true)
						{
						}
						num = 13;
						continue;
					}
					num = 11;
					continue;
				case 5:
					goto IL_00E6;
				case 6:
					if (A_6 != A_7)
					{
						num = 10;
						continue;
					}
					num = 15;
					continue;
				case 7:
					goto IL_02B9;
				case 8:
					if (A_4 == A_1.Rows[A_6].Cells.Count - 1)
					{
						num = 19;
						continue;
					}
					this.ᜀ(A_1.Rows[A_6], A_4, A_1.Rows[A_6].Cells.Count - 1);
					num = 12;
					continue;
				case 10:
					goto IL_01E0;
				case 11:
					if (A_4 == A_5)
					{
						num = 0;
						continue;
					}
					goto IL_01E5;
				case 12:
					goto IL_00A1;
				case 13:
					num = 8;
					continue;
				case 14:
					if (A_4 == 0)
					{
						num = 22;
						continue;
					}
					num = 4;
					continue;
				case 15:
					if (A_4 == A_5)
					{
						num = 5;
						continue;
					}
					goto IL_0349;
				case 16:
					goto IL_00A1;
				case 17:
					num = 14;
					continue;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EB;
					default:
						if (false)
						{
						}
						if (A_3 == 0)
						{
							num = 17;
							continue;
						}
						goto IL_0399;
					}
					break;
				case 19:
					A_1.Rows[A_6].Cells.RemoveAt(A_4);
					num = 16;
					continue;
				case 20:
					num = 18;
					continue;
				case 21:
					if (A_6 + 1 < A_7)
					{
						num = 23;
						continue;
					}
					return;
				case 22:
					num = 6;
					continue;
				case 23:
					goto IL_00C2;
				case 24:
					this.ᜀ(A_1.Rows[A_6], A_4 + 1, A_5);
					num = 7;
					continue;
				}
				if (A_2 == 0)
				{
					num = 20;
					continue;
				}
				goto IL_00EB;
				IL_00A1:
				num = 21;
				continue;
				IL_00EB:
				this.ᜀ(A_1.Rows[A_6].Cells[A_4].Items[A_3] as Paragraph, A_2, (A_1.Rows[A_6].Cells[A_4].Items[A_3] as Paragraph).Items.Count);
				this.ᜀ(A_1.Rows[A_6].Cells[A_4], A_3 + 1, A_1.Rows[A_6].Cells[A_4].Items.Count);
				num = 3;
				continue;
				IL_02B9:
				this.ᜀ(A_1, A_6 + 1, A_7);
				num = 1;
			}
			IL_00C2:
			this.ᜀ(A_1, A_6 + 1, A_7);
			return;
			IL_00E6:
			A_1.Rows[A_6].Cells.RemoveAt(A_4);
			return;
			IL_01E0:
			this.ᜀ(A_1, A_6, A_7);
			return;
			IL_01E5:
			this.ᜀ(A_1.Rows[A_6], A_4, A_5);
			return;
			IL_02D1:
			return;
			IL_0349:
			this.ᜀ(A_1.Rows[A_6], A_4, A_5);
			return;
			IL_0399:
			this.ᜀ(A_1.Rows[A_6].Cells[A_4], A_3, A_1.Rows[A_6].Cells[A_4].Items.Count);
			return;
			IL_03FD:
			A_1.Rows[A_6].Cells.RemoveAt(A_4);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0004CBB8 File Offset: 0x0004BBB8
		private void ᜀ(MailMerge.ᜁ A_0, Table A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_5 == A_1.Rows[A_6 + 1].Cells.Count - 1)
					{
						num = 1;
						continue;
					}
					goto IL_004D;
				case 1:
					goto IL_009A;
				case 2:
					if (A_3 == A_1.Rows[A_6 + 1].Cells[A_5].Items.Count - 1)
					{
						num = 7;
						continue;
					}
					goto IL_0119;
				case 3:
					if (true)
					{
					}
					num = 6;
					continue;
				case 4:
					num = 2;
					continue;
				case 6:
					if (A_2 != (A_1.Rows[A_6 + 1].Cells[A_5].Items[A_3] as Paragraph).Items.Count - 1)
					{
						goto IL_01AE;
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
						num = 4;
						continue;
					}
					break;
				case 7:
					num = 0;
					continue;
				}
				if (A_6 == A_7)
				{
					goto IL_01AE;
				}
				num = 3;
			}
			IL_004D:
			this.ᜀ(A_1.Rows[A_6 + 1], 0, A_5 + 1);
			return;
			IL_009A:
			A_1.Rows.RemoveAt(A_6 + 1);
			return;
			IL_0119:
			this.ᜀ(A_1.Rows[A_6 + 1].Cells[A_5], 0, A_3 + 1);
			this.ᜀ(A_1.Rows[A_6 + 1], 0, A_5);
			return;
			IL_01AE:
			this.ᜀ(A_1.Rows[A_6 + 1].Cells[A_5].Items[A_3] as Paragraph, 0, A_2 + 1);
			this.ᜀ(A_1.Rows[A_6 + 1].Cells[A_5], 0, A_3);
			this.ᜀ(A_1.Rows[A_6 + 1], 0, A_5);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0004CDE8 File Offset: 0x0004BDE8
		private void ᜀ(MailMerge.ᜁ A_0)
		{
			switch (0)
			{
			default:
			{
				int num2;
				int num3;
				TableCell tableCell;
				for (;;)
				{
					int num = A_0.ᜂ().ឯ();
					num2 = A_0.ᜂ().OwnerParagraph.ឯ();
					num3 = A_0.ᜆ().ឯ();
					int num4 = A_0.ᜆ().OwnerParagraph.ឯ();
					tableCell = A_0.ᜂ().OwnerParagraph.Owner as TableCell;
					int num5 = 8;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							if (num2 != num4)
							{
								num5 = 17;
								continue;
							}
							num5 = 4;
							continue;
						case 1:
							goto IL_026E;
						case 2:
							goto IL_02F2;
						case 3:
							if (num3 == (tableCell.Items[num2 + 1] as Paragraph).Items.Count - 1)
							{
								num5 = 10;
								continue;
							}
							num5 = 14;
							continue;
						case 4:
							if (true)
							{
							}
							if (num3 == (tableCell.Items[num2] as Paragraph).Items.Count - 1)
							{
								num5 = 7;
								continue;
							}
							num5 = 13;
							continue;
						case 5:
							if (num3 == (tableCell.Items[num2 + 1] as Paragraph).Items.Count - 1)
							{
								num5 = 9;
								continue;
							}
							num5 = 11;
							continue;
						case 6:
							num5 = 12;
							continue;
						case 7:
							goto IL_0241;
						case 8:
							if ((tableCell.Items[num2] as Paragraph).Items.Count > 1)
							{
								num5 = 6;
								continue;
							}
							goto IL_03B8;
						case 9:
							goto IL_01F8;
						case 10:
							goto IL_02B1;
						case 11:
							if ((tableCell.Items[num2 + 1] as Paragraph).Items.Count > 0)
							{
								num5 = 2;
								continue;
							}
							return;
						case 12:
							if (num > 0)
							{
								num5 = 18;
								continue;
							}
							goto IL_03B8;
						case 13:
							if ((tableCell.Items[num2] as Paragraph).Items.Count > 0)
							{
								num5 = 16;
								continue;
							}
							return;
						case 14:
							if ((tableCell.Items[num2 + 1] as Paragraph).Items.Count > 0)
							{
								num5 = 15;
								continue;
							}
							return;
						case 15:
							goto IL_0372;
						case 16:
							this.ᜀ(tableCell.Items[num2] as Paragraph, 0, num3 + 1);
							num5 = 1;
							continue;
						case 17:
							num5 = 3;
							continue;
						case 18:
							this.ᜀ(tableCell.Items[num2] as Paragraph, num, (tableCell.Items[num2] as Paragraph).Items.Count);
							this.ᜀ(tableCell, num2 + 1, num4);
							num5 = 5;
							continue;
						}
						break;
						IL_03B8:
						this.ᜀ(tableCell, num2, num4);
						num5 = 0;
					}
				}
				IL_013F:
				tableCell.Items.RemoveAt(num2 + 1);
				return;
				IL_01F8:
				goto IL_013F;
				IL_0241:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013F;
				default:
					if (false)
					{
					}
					tableCell.Items.RemoveAt(num2);
					return;
				}
				IL_026E:
				return;
				IL_02B1:
				tableCell.Items.RemoveAt(num2 + 1);
				return;
				IL_02F2:
				this.ᜀ(tableCell.Items[num2 + 1] as Paragraph, 0, num3);
				return;
				IL_0372:
				this.ᜀ(tableCell.Items[num2 + 1] as Paragraph, 0, (tableCell.Items[num2 + 1] as Paragraph).Items.Count + 1);
				return;
			}
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0004D1E8 File Offset: 0x0004C1E8
		private void ᜀ(DocumentObject A_0, int A_1, int A_2)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					DocumentObjectType documentObjectType = A_0.DocumentObjectType;
					int num = 15;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00F4;
						case 1:
							num = 9;
							continue;
						case 2:
						{
							int num2;
							if (num2 >= A_2)
							{
								num = 19;
								continue;
							}
							(A_0 as TableRow).Cells.RemoveAt(A_1);
							num2++;
							num = 18;
							continue;
						}
						case 3:
							goto IL_019E;
						case 4:
							goto IL_026B;
						case 5:
							goto IL_028C;
						case 6:
							goto IL_028C;
						case 7:
							if (true)
							{
							}
							goto IL_019E;
						case 8:
							goto IL_01BB;
						case 9:
							switch (documentObjectType)
							{
							case DocumentObjectType.Table:
							{
								int num3 = A_1;
								num = 6;
								continue;
							}
							case DocumentObjectType.TableRow:
							{
								int num2 = A_1;
								num = 14;
								continue;
							}
							case DocumentObjectType.TableCell:
							{
								int num4 = A_1;
								num = 4;
								continue;
							}
							default:
								num = 12;
								continue;
							}
							break;
						case 10:
						{
							int num4;
							if (num4 >= A_2)
							{
								num = 17;
								continue;
							}
							(A_0 as TableCell).Items.RemoveAt(A_1);
							num4++;
							num = 23;
							continue;
						}
						case 11:
							return;
						case 12:
							return;
						case 13:
						{
							int num3;
							if (num3 >= A_2)
							{
								num = 16;
								continue;
							}
							(A_0 as Table).Rows.RemoveAt(A_1);
							num3++;
							num = 5;
							continue;
						}
						case 14:
							goto IL_02B3;
						case 15:
							switch (documentObjectType)
							{
							case DocumentObjectType.Body:
							{
								int num5 = A_1;
								num = 3;
								continue;
							}
							case DocumentObjectType.HeaderFooter:
								return;
							case DocumentObjectType.Paragraph:
							{
								int num6 = A_1;
								num = 20;
								continue;
							}
							default:
								num = 1;
								continue;
							}
							break;
						case 16:
							return;
						case 17:
							return;
						case 18:
							goto IL_02B3;
						case 19:
							return;
						case 20:
							goto IL_00F4;
						case 21:
						{
							int num6;
							if (num6 < A_2)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									(A_0 as Paragraph).Items.RemoveAt(A_1);
									num6++;
									num = 0;
									continue;
								}
							}
							num = 11;
							continue;
						}
						case 22:
						{
							int num5;
							if (num5 >= A_2)
							{
								num = 8;
								continue;
							}
							(A_0 as Body).Items.RemoveAt(A_1);
							num5++;
							num = 7;
							continue;
						}
						case 23:
							goto IL_026B;
						}
						break;
						IL_00F4:
						num = 21;
						continue;
						IL_019E:
						num = 22;
						continue;
						IL_026B:
						num = 10;
						continue;
						IL_028C:
						num = 13;
						continue;
						IL_02B3:
						num = 2;
					}
				}
				return;
				IL_01BB:
				return;
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0004D4CC File Offset: 0x0004C4CC
		private void ᜄ(IRowsEnumerator A_0)
		{
			switch (0)
			{
			default:
			{
				MailMerge.ᜁ ᜁ;
				for (;;)
				{
					ᜁ = this.ᜁ;
					TextBodyPart textBodyPart = new TextBodyPart();
					TextBodySelection textBodySelection = ᜁ.ᜄ();
					textBodyPart.Copy(textBodySelection);
					A_0.Reset();
					int num = 2;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							goto IL_0238;
						case 1:
							if (textBodyPart.BodyItems[textBodyPart.BodyItems.Count - 1] is Paragraph)
							{
								num = 6;
								continue;
							}
							goto IL_0238;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_012E;
							default:
								if (false)
								{
								}
								goto IL_01E2;
							}
							break;
						case 3:
							goto IL_01E2;
						case 4:
							goto IL_0205;
						case 5:
							if (this.\u1713 == null)
							{
								num = 15;
								continue;
							}
							goto IL_021D;
						case 6:
							num2 = (textBodyPart.BodyItems[textBodyPart.BodyItems.Count - 1] as Paragraph).Items.Count - 1;
							num = 0;
							continue;
						case 7:
							if (true)
							{
							}
							if (textBodyPart.BodyItems.Count > 0)
							{
								num = 10;
								continue;
							}
							goto IL_0238;
						case 8:
							goto IL_021D;
						case 9:
							num = 5;
							continue;
						case 10:
							num = 1;
							continue;
						case 11:
							num = 17;
							continue;
						case 12:
							if (this.\u1714 != null)
							{
								num = 8;
								continue;
							}
							goto IL_0298;
						case 13:
							if (textBodySelection.ItemStartIndex == textBodySelection.ItemEndIndex)
							{
								num = 19;
								continue;
							}
							textBodyPart.PasteAt(textBodySelection.TextBody, textBodySelection.ItemEndIndex, textBodySelection.ParagraphItemEndIndex);
							num = 14;
							continue;
						case 14:
							goto IL_00CF;
						case 15:
							num = 12;
							continue;
						case 16:
							goto IL_012E;
						case 17:
							if (this.ᜐ)
							{
								num = 21;
								continue;
							}
							return;
						case 18:
							if (this.ᜊ == null)
							{
								num = 9;
								continue;
							}
							goto IL_021D;
						case 19:
							textBodyPart.PasteAt(textBodySelection.TextBody, textBodySelection.ItemEndIndex, textBodySelection.ParagraphItemEndIndex + 1);
							num = 16;
							continue;
						case 20:
							if (A_0.IsLast)
							{
								num = 11;
								continue;
							}
							num = 13;
							continue;
						case 21:
							goto IL_0368;
						case 22:
							goto IL_0298;
						case 23:
							if (!A_0.NextRow())
							{
								num = 4;
								continue;
							}
							num = 18;
							continue;
						}
						break;
						IL_00CF:
						num2 = 0;
						num = 7;
						continue;
						IL_012E:
						goto IL_00CF;
						IL_01E2:
						num = 23;
						continue;
						IL_021D:
						this.ᜀ(ᜁ.ᜈ(), A_0);
						num = 22;
						continue;
						IL_0238:
						textBodySelection.ᜀ(textBodyPart.BodyItems.Count - 1, num2);
						num = 3;
						continue;
						IL_0298:
						int count = textBodySelection.TextBody.Items.Count;
						this.ᜀ(textBodySelection.TextBody, textBodySelection.ItemStartIndex, textBodySelection.ItemEndIndex, textBodySelection.ParagraphItemStartIndex, textBodySelection.ParagraphItemEndIndex, A_0);
						this.\u1717++;
						textBodySelection.ItemEndIndex += textBodySelection.TextBody.Items.Count - count;
						num = 20;
					}
				}
				IL_0205:
				return;
				IL_0368:
				this.NestedEnums.Remove(ᜁ.ᜈ());
				return;
			}
			}
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0004D874 File Offset: 0x0004C874
		private void ᜃ(IRowsEnumerator A_0)
		{
			switch (0)
			{
			default:
			{
				MailMerge.ᜁ ᜁ;
				int num3;
				for (;;)
				{
					ᜁ = this.ᜁ;
					Table table = ᜁ.ᜅ().ᜀ;
					int num = ᜁ.ᜅ().ᜁ;
					int num2 = ᜁ.ᜅ().ᜂ;
					int count = table.Rows.Count;
					num3 = num;
					int num4 = 0;
					int num5 = 5;
					for (;;)
					{
						int num7;
						TableRow[] array;
						int num8;
						int num9;
						switch (num5)
						{
						case 0:
							goto IL_0272;
						case 1:
							goto IL_0197;
						case 2:
							goto IL_0272;
						case 3:
							A_0.Reset();
							num5 = 21;
							continue;
						case 4:
						{
							int num6;
							if (num6 >= num7)
							{
								num5 = 11;
								continue;
							}
							table.Rows.Insert(num3 + num6, array[num6].Clone());
							num6++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0354;
							default:
								if (false)
								{
								}
								num5 = 0;
								continue;
							}
							break;
						}
						case 5:
							if (this.ᜐ)
							{
								num5 = 15;
								continue;
							}
							goto IL_0197;
						case 6:
							this.NestedEnums.Remove(ᜁ.ᜈ());
							num5 = 9;
							continue;
						case 7:
							goto IL_0107;
						case 8:
							num5 = 22;
							continue;
						case 9:
							goto IL_0102;
						case 10:
							if (true)
							{
							}
							goto IL_0125;
						case 11:
							goto IL_01EE;
						case 12:
							num5 = 17;
							continue;
						case 13:
							if (this.ᜐ)
							{
								num5 = 6;
								continue;
							}
							goto IL_037C;
						case 14:
							goto IL_0211;
						case 15:
							this.ᜁ(num, num2, table);
							num5 = 1;
							continue;
						case 16:
							if (this.ᜊ == null)
							{
								num5 = 8;
								continue;
							}
							goto IL_0107;
						case 17:
							if (this.\u1714 != null)
							{
								num5 = 7;
								continue;
							}
							goto IL_0338;
						case 18:
							goto IL_0338;
						case 19:
							if (!A_0.NextRow())
							{
								num5 = 14;
								continue;
							}
							num5 = 16;
							continue;
						case 20:
							if (num8 > num2)
							{
								num5 = 3;
								continue;
							}
							array[num9] = table.Rows[num8].Clone();
							num9++;
							num8++;
							num5 = 24;
							continue;
						case 21:
							goto IL_01EE;
						case 22:
							if (this.\u1713 == null)
							{
								num5 = 12;
								continue;
							}
							goto IL_0107;
						case 23:
						{
							if (A_0.IsLast)
							{
								num5 = 25;
								continue;
							}
							num3 += num4;
							int num6 = 0;
							num5 = 2;
							continue;
						}
						case 24:
							goto IL_0125;
						case 25:
							num5 = 13;
							continue;
						}
						break;
						IL_0107:
						this.ᜀ(ᜁ.ᜈ(), A_0);
						num5 = 18;
						continue;
						IL_0125:
						num5 = 20;
						continue;
						IL_0197:
						num7 = num2 - num + 1;
						array = new TableRow[num7];
						num9 = 0;
						num8 = num;
						num5 = 10;
						continue;
						IL_01EE:
						num5 = 19;
						continue;
						IL_0272:
						num5 = 4;
						continue;
						IL_0354:
						num5 = 23;
						continue;
						IL_0338:
						num4 = this.ᜀ(table, num3, num7, A_0);
						this.\u1717++;
						goto IL_0354;
					}
				}
				IL_0102:
				IL_0211:
				IL_037C:
				ᜁ.ᜅ().ᜁ = num3;
				return;
			}
			}
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0004DC0C File Offset: 0x0004CC0C
		private void ᜂ(IRowsEnumerator A_0)
		{
			for (;;)
			{
				this.Document.ᜈ = true;
				this.ᜀ();
				int num = 0;
				int count = this.Document.Sections.Count;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005D;
					case 1:
						goto IL_0049;
					case 2:
						goto IL_0049;
					case 3:
						if (num >= count)
						{
							num2 = 0;
							continue;
						}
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
							if (true)
							{
							}
							Section section = this.Document.Sections[num];
							this.ᜀ(section, A_0);
							num++;
							num2 = 2;
							continue;
						}
						}
						break;
					}
					break;
					IL_0049:
					num2 = 3;
				}
			}
			IL_005D:
			this.ᜁ();
			this.Document.ᜈ = false;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0004DCE4 File Offset: 0x0004CCE4
		private void ᜀ(Section A_0, IRowsEnumerator A_1)
		{
			for (;;)
			{
				this.ᜁ.ᜀ(A_0.Body, A_1);
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						Body body;
						if (body.Items.Count > 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0042;
					}
					case 1:
					{
						if (num >= 6)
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
								num2 = 3;
								continue;
							}
						}
						Body body = A_0.HeadersFooters[num];
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_0042;
					case 3:
						return;
					case 4:
						goto IL_00A4;
					case 5:
					{
						Body body;
						this.ᜁ.ᜀ(body, A_1);
						num2 = 2;
						continue;
					}
					case 6:
						goto IL_00A4;
					}
					break;
					IL_0042:
					num++;
					num2 = 4;
					continue;
					IL_00A4:
					num2 = 1;
				}
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0004DDD8 File Offset: 0x0004CDD8
		private void ᜀ(Body A_0, int A_1, int A_2, int A_3, int A_4, IRowsEnumerator A_5)
		{
			int num = 10;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0E57:
				goto IL_0D3F;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					num2 = 66;
					break;
				}
				break;
			}
			string text;
			for (;;)
			{
				IL_0041:
				Paragraph paragraph;
				int num4;
				int num5;
				Field field;
				Field field2;
				int num7;
				int num8;
				int num9;
				int num10;
				int num11;
				switch (num2)
				{
				case 0:
					num2 = 85;
					continue;
				case 1:
				{
					int num3;
					if (num3 > 0)
					{
						num2 = 130;
						continue;
					}
					MergeField mergeField;
					this.ᜀ(mergeField, false);
					num2 = 5;
					continue;
				}
				case 2:
					if (this.ᜈ)
					{
						num2 = 36;
						continue;
					}
					goto IL_0397;
				case 3:
					if (!A_5.IsEnd)
					{
						num2 = 22;
						continue;
					}
					goto IL_072F;
				case 4:
					num2 = 91;
					continue;
				case 5:
					goto IL_04D3;
				case 6:
					if (A_5 != null)
					{
						num2 = 34;
						continue;
					}
					goto IL_0BB1;
				case 7:
				{
					int count = A_0.Items.Count;
					this.GroupSelectors.Push(this.ᜁ);
					this.ᜁ = new MailMerge.ᜁ(new MailMerge.ᜁ.ᜀ(this.ᜅ));
					IRowsEnumerator rowsEnumerator;
					this.ᜁ.ᜀ(A_0, rowsEnumerator);
					int num3 = this.ᜁ.ᜁ();
					num2 = 77;
					continue;
				}
				case 8:
					A_5.NextRow();
					num2 = 51;
					continue;
				case 9:
					goto IL_097A;
				case 10:
				{
					MergeField mergeField;
					if (!MailMerge.ᜁ(mergeField))
					{
						num2 = 109;
						continue;
					}
					goto IL_0929;
				}
				case 11:
					goto IL_0A37;
				case 12:
					goto IL_097A;
				case 13:
					if (paragraph.Items.Count <= num4)
					{
						num2 = 55;
						continue;
					}
					num2 = 103;
					continue;
				case 14:
					this.ClearFieldsState.Add(text, this.ClearFields);
					num2 = 128;
					continue;
				case 15:
					num5 = A_4;
					goto IL_0B9A;
				case 16:
					if (A_5 != null)
					{
						num2 = 47;
						continue;
					}
					goto IL_072F;
				case 17:
					num5 = paragraph.Items.Count - 1;
					goto IL_0B9A;
				case 18:
					if (!A_5.IsEnd)
					{
						num2 = 8;
						continue;
					}
					goto IL_0BB1;
				case 19:
					if (field is IfField)
					{
						num2 = 94;
						continue;
					}
					num2 = 70;
					continue;
				case 20:
					field2 = null;
					goto IL_0A9C;
				case 21:
					this.CurrentDataSetDocIO.ᜀ(text);
					num2 = 48;
					continue;
				case 22:
					A_5.NextRow();
					num2 = 82;
					continue;
				case 23:
					goto IL_084F;
				case 24:
				{
					MergeField mergeField;
					if (mergeField.Prefix.StartsWith(ClipboardData.b("㥯άᕳᅵᵷ", num)))
					{
						num2 = 40;
						continue;
					}
					this.ᜀ(mergeField, A_5);
					num2 = 56;
					continue;
				}
				case 25:
				{
					int num6;
					int count2;
					if (num6 >= count2)
					{
						num2 = 0;
						continue;
					}
					Table table;
					this.ᜀ(table, num6, 1, A_5);
					num6++;
					num2 = 63;
					continue;
				}
				case 26:
					goto IL_0E47;
				case 27:
					this.SendMergeGroup(GroupEventType.GroupEnd, A_5);
					num2 = 90;
					continue;
				case 28:
					num2 = 45;
					continue;
				case 29:
				{
					IRowsEnumerator rowsEnumerator;
					if (rowsEnumerator != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_097A;
				}
				case 30:
					num2 = 86;
					continue;
				case 31:
					if (this.ᜅ)
					{
						num2 = 93;
						continue;
					}
					goto IL_097A;
				case 32:
					goto IL_097A;
				case 33:
					if (field.Type != FieldType.FieldMergeRec)
					{
						num2 = 50;
						continue;
					}
					goto IL_0E07;
				case 34:
					num2 = 18;
					continue;
				case 35:
					num2 = 95;
					continue;
				case 36:
					this.ᜁ(paragraph);
					num2 = 111;
					continue;
				case 37:
					if (paragraph.Items.Count > num4)
					{
						num2 = 28;
						continue;
					}
					goto IL_0A07;
				case 38:
					num2 = 64;
					continue;
				case 39:
					goto IL_097A;
				case 40:
				{
					MergeField mergeField;
					this.ᜀ(mergeField, paragraph, A_5);
					num2 = 44;
					continue;
				}
				case 41:
				{
					if (num7 > num8)
					{
						num2 = 129;
						continue;
					}
					BodyRegion bodyRegion = A_0.Items[num7];
					DocumentObjectType documentObjectType = bodyRegion.DocumentObjectType;
					num2 = 124;
					continue;
				}
				case 42:
					if (A_4 <= -1)
					{
						num2 = 108;
						continue;
					}
					num2 = 15;
					continue;
				case 43:
					if (num7 != 0)
					{
						num2 = 115;
						continue;
					}
					num2 = 105;
					continue;
				case 44:
					goto IL_097A;
				case 45:
					if (paragraph.Items[num4].DocumentObjectType == DocumentObjectType.TextBox)
					{
						num2 = 76;
						continue;
					}
					goto IL_0A07;
				case 46:
				{
					BodyRegion bodyRegion;
					Table table = bodyRegion as Table;
					int num6 = 0;
					int count2 = table.Rows.Count;
					num2 = 80;
					continue;
				}
				case 47:
					num2 = 3;
					continue;
				case 48:
					goto IL_042B;
				case 49:
					if (field.Type == FieldType.FieldMergeSeq)
					{
						num2 = 97;
						continue;
					}
					goto IL_097A;
				case 50:
					num2 = 49;
					continue;
				case 51:
					goto IL_0BB1;
				case 52:
					num9 = 0;
					goto IL_0DA6;
				case 53:
					goto IL_097A;
				case 54:
					this.SendMergeGroup(GroupEventType.GroupStart, A_5);
					num2 = 11;
					continue;
				case 55:
					num2 = 20;
					continue;
				case 56:
					goto IL_097A;
				case 57:
				{
					DocumentObjectType documentObjectType;
					if (documentObjectType == DocumentObjectType.Table)
					{
						num2 = 46;
						continue;
					}
					goto IL_0397;
				}
				case 58:
					num2 = 69;
					continue;
				case 59:
					if (field.Type == FieldType.FieldNextIf)
					{
						num2 = 101;
						continue;
					}
					num2 = 33;
					continue;
				case 60:
					goto IL_04D3;
				case 61:
					goto IL_060C;
				case 62:
				{
					MergeField mergeField;
					text = mergeField.FieldName;
					num2 = 106;
					continue;
				}
				case 63:
					goto IL_082C;
				case 64:
				{
					MergeField mergeField;
					if (mergeField.Domain != A_5.TableName)
					{
						num2 = 4;
						continue;
					}
					goto IL_060C;
				}
				case 65:
					goto IL_0B31;
				case 67:
					if (!this.ClearFieldsState.ContainsKey(text))
					{
						num2 = 14;
						continue;
					}
					this.ClearFieldsState[text] = this.ClearFields;
					num2 = 23;
					continue;
				case 68:
					goto IL_097A;
				case 69:
				{
					MergeField mergeField;
					if (!this.NestedEnums.ContainsKey(mergeField.FieldName))
					{
						num2 = 62;
						continue;
					}
					goto IL_097A;
				}
				case 70:
					if (field.Type == FieldType.FieldNext)
					{
						num2 = 84;
						continue;
					}
					num2 = 59;
					continue;
				case 71:
					if (field != null)
					{
						num2 = 99;
						continue;
					}
					goto IL_097A;
				case 72:
					num2 = 10;
					continue;
				case 73:
				{
					MergeField mergeField;
					if (mergeField.Prefix == ClipboardData.b("㝯q\u1b73\u0375ࡷ⥹ࡻώ\uf27f\uf681", num))
					{
						num2 = 54;
						continue;
					}
					goto IL_0A37;
				}
				case 74:
					num10 += A_5.CurrentRowIndex;
					num2 = 96;
					continue;
				case 75:
				{
					MergeField mergeField;
					if (mergeField.Prefix == ClipboardData.b("㝯q\u1b73\u0375ࡷ㽹ቻ\u1a7d", num))
					{
						num2 = 27;
						continue;
					}
					goto IL_0D7D;
				}
				case 76:
				{
					TextBox textBox = paragraph.Items[num4] as TextBox;
					this.ᜀ(textBox.Body, 0, -1, 0, -1, A_5);
					num2 = 68;
					continue;
				}
				case 77:
				{
					int num3;
					if (num3 == -1)
					{
						num2 = 98;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 78:
					this.CurrentDataSet.Tables.Remove(text);
					num2 = 123;
					continue;
				case 79:
					num2 = 67;
					continue;
				case 80:
					goto IL_082C;
				case 81:
					if (num7 == num8)
					{
						num2 = 88;
						continue;
					}
					goto IL_09A4;
				case 82:
					goto IL_072F;
				case 83:
					goto IL_097A;
				case 84:
					num2 = 16;
					continue;
				case 85:
					goto IL_0397;
				case 86:
				{
					MergeField mergeField;
					if (MailMerge.ᜁ(mergeField))
					{
						num2 = 117;
						continue;
					}
					goto IL_097A;
				}
				case 87:
				{
					MergeField mergeField = field as MergeField;
					text = mergeField.FieldName;
					num2 = 131;
					continue;
				}
				case 88:
					num2 = 42;
					continue;
				case 89:
					goto IL_0B0E;
				case 90:
					if (true)
					{
					}
					goto IL_0D7D;
				case 91:
					if (this.ᜐ)
					{
						num2 = 61;
						continue;
					}
					goto IL_097A;
				case 92:
				{
					MergeField mergeField;
					if (!MailMerge.ᜂ(mergeField))
					{
						num2 = 72;
						continue;
					}
					goto IL_0929;
				}
				case 93:
				{
					MergeField mergeField;
					this.ᜀ(mergeField, true);
					num2 = 53;
					continue;
				}
				case 94:
					this.ᜀ(field as IfField, A_5);
					num2 = 39;
					continue;
				case 95:
				{
					MergeField mergeField;
					if (MailMerge.ᜂ(mergeField))
					{
						num2 = 58;
						continue;
					}
					goto IL_097A;
				}
				case 96:
					goto IL_0867;
				case 97:
					goto IL_0E07;
				case 98:
					goto IL_06B8;
				case 99:
					num2 = 120;
					continue;
				case 100:
					goto IL_0B0E;
				case 101:
					num2 = 116;
					continue;
				case 102:
				{
					MergeField mergeField;
					if (!MailMerge.ᜂ(mergeField))
					{
						num2 = 30;
						continue;
					}
					goto IL_0901;
				}
				case 103:
					field2 = paragraph.Items[num4] as Field;
					goto IL_0A9C;
				case 104:
					A_2 = A_0.Items.Count - 1;
					num2 = 26;
					continue;
				case 105:
					num9 = A_3;
					goto IL_0DA6;
				case 106:
					if (!(text == string.Empty))
					{
						num2 = 121;
						continue;
					}
					goto IL_097A;
				case 107:
					if (A_5 != null)
					{
						num2 = 74;
						continue;
					}
					goto IL_0867;
				case 108:
					goto IL_09A4;
				case 109:
					num2 = 24;
					continue;
				case 110:
					if (this.ᜐ)
					{
						num2 = 35;
						continue;
					}
					num2 = 102;
					continue;
				case 111:
					goto IL_0397;
				case 112:
					goto IL_03A7;
				case 113:
					goto IL_0E57;
				case 114:
				{
					MergeField mergeField;
					if (mergeField.Prefix == ClipboardData.b("⑯፱ᙳ\u1a75ᵷ⥹ࡻώ\uf27f\uf681", num))
					{
						num2 = 79;
						continue;
					}
					IRowsEnumerator rowsEnumerator = this.ᜆ(text);
					num2 = 29;
					continue;
				}
				case 115:
					num2 = 52;
					continue;
				case 116:
					if (field.ᜌ())
					{
						num2 = 122;
						continue;
					}
					goto IL_0BB1;
				case 117:
					goto IL_0901;
				case 118:
					num2 = 57;
					continue;
				case 119:
					if (this.ᜋ != null)
					{
						num2 = 78;
						continue;
					}
					num2 = 126;
					continue;
				case 120:
					if (field is MergeField)
					{
						num2 = 87;
						continue;
					}
					num2 = 19;
					continue;
				case 121:
					num2 = 114;
					continue;
				case 122:
					num2 = 6;
					continue;
				case 123:
					goto IL_042B;
				case 124:
				{
					DocumentObjectType documentObjectType;
					if (documentObjectType != DocumentObjectType.Paragraph)
					{
						num2 = 118;
						continue;
					}
					BodyRegion bodyRegion;
					paragraph = bodyRegion as Paragraph;
					num2 = 43;
					continue;
				}
				case 125:
					goto IL_0B31;
				case 126:
					if (this.\u1716 != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_042B;
				case 127:
					if (num4 > num11)
					{
						num2 = 65;
						continue;
					}
					num2 = 37;
					continue;
				case 128:
					goto IL_084F;
				case 129:
					return;
				case 130:
				{
					int count;
					int num12 = A_0.Items.Count - count;
					int num3;
					num7 += num12 + num3 - 1;
					num8 += num12;
					A_2 = num8;
					num2 = 60;
					continue;
				}
				case 131:
				{
					MergeField mergeField;
					if (mergeField.Domain != null)
					{
						num2 = 38;
						continue;
					}
					goto IL_060C;
				}
				}
				if (A_2 < 0)
				{
					num2 = 104;
					continue;
				}
				goto IL_0E47;
				IL_0397:
				num7++;
				num2 = 112;
				continue;
				IL_042B:
				this.ᜁ = this.GroupSelectors.Pop();
				num2 = 125;
				continue;
				IL_04D3:
				num2 = 119;
				continue;
				IL_060C:
				num2 = 73;
				continue;
				IL_072F:
				this.ᜀ(field, true);
				num2 = 32;
				continue;
				IL_082C:
				num2 = 25;
				continue;
				IL_084F:
				this.ClearFields = false;
				num2 = 83;
				continue;
				IL_0867:
				this.ᜀ(field, num10.ToString());
				num2 = 12;
				continue;
				IL_0901:
				num2 = 31;
				continue;
				IL_0929:
				num2 = 110;
				continue;
				IL_097A:
				num4++;
				num2 = 100;
				continue;
				IL_09A4:
				num2 = 17;
				continue;
				IL_0A07:
				num2 = 13;
				continue;
				IL_0A37:
				num2 = 75;
				continue;
				IL_0A9C:
				field = field2;
				num2 = 71;
				continue;
				IL_0B0E:
				num2 = 127;
				continue;
				IL_0B31:
				num2 = 2;
				continue;
				IL_0B9A:
				num11 = num5;
				int num13;
				num4 = num13;
				num2 = 89;
				continue;
				IL_0BB1:
				paragraph.Items.Remove(field);
				num11 = paragraph.Items.Count - 1;
				num4--;
				num2 = 9;
				continue;
				IL_0D7D:
				num2 = 92;
				continue;
				IL_0DA6:
				num13 = num9;
				num2 = 81;
				continue;
				IL_0E07:
				num10 = 1;
				num2 = 107;
				continue;
				IL_0E47:
				num7 = A_1;
				num8 = A_2;
				num2 = 113;
			}
			IL_03A7:
			goto IL_0D3F;
			IL_06B8:
			throw new ApplicationException(ClipboardData.b("ɯ\u1771፳ή\u1777ᑹ屻屽", num) + text + ClipboardData.b("副剱ᵳյ塷\u1779ᕻൽ\uf37f\ueb81\uea83\ue185ꢇ\ue389\ue28b꺍\ue48f晴\uf193뚕\ueb97\uf599\ue99b\uec9d쎟잡蒣슥잧즩\ud9ab쎭햯\udcb1삳颵", num));
			IL_0D3F:
			num2 = 41;
			goto IL_0041;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0004ED0C File Offset: 0x0004DD0C
		private int ᜀ(Table A_0, int A_1, int A_2, IRowsEnumerator A_3)
		{
			switch (0)
			{
			default:
			{
				int count;
				int num5;
				for (;;)
				{
					count = A_0.Rows.Count;
					int num = A_1 + A_2 - 1;
					TableRow tableRow = null;
					int num2 = A_1;
					int num3 = 0;
					for (;;)
					{
						string text;
						string text2;
						switch (num3)
						{
						case 0:
							goto IL_024B;
						case 1:
							goto IL_0300;
						case 2:
							if (this.ClearFieldsState.ContainsKey(text))
							{
								num3 = 17;
								continue;
							}
							goto IL_0288;
						case 3:
						{
							int num4;
							int count2;
							if (num4 >= count2)
							{
								num3 = 4;
								continue;
							}
							TableCell tableCell = tableRow.Cells[num4];
							this.ᜀ(tableCell, 0, -1, 0, -1, A_3);
							num4++;
							num3 = 8;
							continue;
						}
						case 4:
							goto IL_0321;
						case 5:
							if (!(text2 == text))
							{
								num3 = 10;
								continue;
							}
							goto IL_03F4;
						case 6:
							goto IL_02A7;
						case 7:
						{
							IRowsEnumerator rowsEnumerator;
							if (rowsEnumerator != null)
							{
								num3 = 13;
								continue;
							}
							goto IL_01C9;
						}
						case 8:
							goto IL_0300;
						case 9:
							goto IL_0153;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0321;
							default:
								if (false)
								{
								}
								goto IL_0288;
							}
							break;
						case 11:
							num3 = 18;
							continue;
						case 12:
							if (this.\u1716 != null)
							{
								num3 = 21;
								continue;
							}
							goto IL_0153;
						case 13:
						{
							if (true)
							{
							}
							this.GroupSelectors.Push(this.ᜁ);
							this.ᜁ = new MailMerge.ᜁ(new MailMerge.ᜁ.ᜀ(this.ᜅ));
							IRowsEnumerator rowsEnumerator;
							this.ᜁ.ᜀ(A_0, A_1, num, rowsEnumerator);
							num3 = 27;
							continue;
						}
						case 14:
						{
							if (num2 > num)
							{
								num3 = 11;
								continue;
							}
							tableRow = A_0.Rows[num2];
							int num4 = 0;
							int count2 = tableRow.Cells.Count;
							num3 = 1;
							continue;
						}
						case 15:
							goto IL_0153;
						case 16:
						{
							if (text == null)
							{
								num3 = 6;
								continue;
							}
							int num6;
							num5 = A_0.Rows.Count - num6;
							num += num5;
							A_1 += num5;
							num6 = A_0.Rows.Count;
							IRowsEnumerator rowsEnumerator = this.ᜆ(text);
							num3 = 7;
							continue;
						}
						case 17:
							this.ClearFields = this.ClearFieldsState[text];
							this.ClearFieldsState.Remove(text);
							num3 = 24;
							continue;
						case 18:
							if (this.ᜐ)
							{
								num3 = 19;
								continue;
							}
							goto IL_03F4;
						case 19:
						{
							text = this.ᜀ(A_1, num, A_0);
							int num6 = A_0.Rows.Count;
							num3 = 20;
							continue;
						}
						case 20:
							if (text != null)
							{
								num3 = 25;
								continue;
							}
							goto IL_0288;
						case 21:
							this.CurrentDataSetDocIO.ᜀ(text);
							num3 = 9;
							continue;
						case 22:
							goto IL_01C9;
						case 23:
							this.CurrentDataSet.Tables.Remove(text);
							num3 = 15;
							continue;
						case 24:
							goto IL_0288;
						case 25:
							num3 = 2;
							continue;
						case 26:
							goto IL_024B;
						case 27:
							if (this.ᜋ != null)
							{
								num3 = 23;
								continue;
							}
							num3 = 12;
							continue;
						}
						break;
						IL_0153:
						this.ᜁ = this.GroupSelectors.Pop();
						num3 = 22;
						continue;
						IL_01C9:
						text2 = text;
						text = this.ᜀ(A_1, num, A_0);
						num3 = 5;
						continue;
						IL_024B:
						num3 = 14;
						continue;
						IL_0288:
						num3 = 16;
						continue;
						IL_0300:
						num3 = 3;
						continue;
						IL_0321:
						num2++;
						num3 = 26;
					}
				}
				IL_02A7:
				IL_03F4:
				num5 = A_0.Rows.Count - count;
				return A_2 + num5;
			}
			}
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0004F120 File Offset: 0x0004E120
		private void ᜇ(string A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					for (;;)
					{
						IRowsEnumerator rowsEnumerator = this.ᜆ(A_0);
						int num = 8;
						for (;;)
						{
							switch (num)
							{
							case 0:
								this.CurrentDataSetDocIO.ᜀ(A_0);
								num = 7;
								continue;
							case 1:
								this.ᜁ();
								num = 2;
								continue;
							case 2:
								if (this.ᜋ != null)
								{
									num = 4;
									continue;
								}
								num = 5;
								continue;
							case 3:
								return;
							case 4:
								goto IL_0097;
							case 5:
								if (this.\u1716 != null)
								{
									num = 0;
									continue;
								}
								goto IL_0172;
							case 6:
								goto IL_00FF;
							case 7:
								goto IL_00D4;
							case 8:
							{
								if (rowsEnumerator == null)
								{
									num = 3;
									continue;
								}
								int num2 = 0;
								int count = this.Document.Sections.Count;
								num = 6;
								continue;
							}
							case 9:
								goto IL_00FF;
							case 10:
							{
								int num2;
								int count;
								if (num2 >= count)
								{
									num = 1;
									continue;
								}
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
									Section section = this.Document.Sections[num2];
									this.ᜀ(section, rowsEnumerator);
									num2++;
									num = 9;
									continue;
								}
								}
								break;
							}
							}
							break;
							IL_00FF:
							num = 10;
						}
					}
				}
				return;
				IL_0097:
				this.CurrentDataSet.Tables.Remove(A_0);
				return;
				IL_00D4:
				IL_0172:
				if (true)
				{
				}
				return;
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0004F2A8 File Offset: 0x0004E2A8
		private IRowsEnumerator ᜆ(string A_0)
		{
			switch (0)
			{
			default:
			{
				IRowsEnumerator rowsEnumerator;
				for (;;)
				{
					rowsEnumerator = null;
					object obj = this.ᜅ(A_0);
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0053;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0053;
							default:
							{
								if (false)
								{
								}
								MailMergeDataTable mailMergeDataTable = obj as MailMergeDataTable;
								this.CurrentDataSetDocIO.Add(mailMergeDataTable);
								rowsEnumerator = new spr\u1977(mailMergeDataTable);
								rowsEnumerator.Reset();
								num = 4;
								continue;
							}
							}
							break;
						case 2:
							return rowsEnumerator;
						case 3:
							if (obj is MailMergeDataTable)
							{
								if (true)
								{
								}
								num = 1;
								continue;
							}
							return rowsEnumerator;
						case 4:
							return rowsEnumerator;
						case 5:
							if (obj is DataTable)
							{
								num = 0;
								continue;
							}
							num = 3;
							continue;
						}
						break;
						IL_0053:
						DataTable dataTable = obj as DataTable;
						this.CurrentDataSet.Tables.Add(dataTable);
						rowsEnumerator = new spr\u1977(dataTable);
						rowsEnumerator.Reset();
						num = 2;
					}
				}
				return rowsEnumerator;
			}
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0004F3BC File Offset: 0x0004E3BC
		private void ᜀ(string A_0, IRowsEnumerator A_1)
		{
			if (!this.NestedEnums.ContainsKey(A_0))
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
					break;
				}
				this.NestedEnums.Add(A_0, A_1);
				return;
			}
			this.NestedEnums[A_0] = A_1;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0004F424 File Offset: 0x0004E424
		private object ᜅ(string A_0)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0086;
				case 1:
					goto IL_0038;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0086;
					default:
						if (false)
						{
						}
						if (this.\u1714 != null)
						{
							num = 0;
							continue;
						}
						goto IL_0090;
					}
					break;
				}
				if (true)
				{
				}
				if (this.ᜊ != null)
				{
					num = 1;
				}
				else
				{
					num = 2;
				}
			}
			IL_0038:
			return this.ᜂ(A_0);
			IL_0086:
			return this.ᜀ(A_0, this.\u1714);
			IL_0090:
			return this.ᜁ(A_0);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0004F4C8 File Offset: 0x0004E4C8
		private MailMergeDataTable ᜀ(string A_0, MailMergeDataSet A_1)
		{
			if (true)
			{
			}
			MailMergeDataTable mailMergeDataTable;
			string text;
			for (;;)
			{
				mailMergeDataTable = A_1.ᜁ(A_0);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return mailMergeDataTable;
					case 1:
						if (mailMergeDataTable == null)
						{
							num = 3;
							continue;
						}
						text = this.ᜄ(A_0);
						num = 2;
						continue;
					case 2:
						while (!(text == string.Empty))
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0088;
							}
						}
						num = 0;
						continue;
					case 3:
						goto IL_003B;
					}
					break;
				}
			}
			IL_003B:
			return null;
			IL_0088:
			if (false)
			{
			}
			return mailMergeDataTable.ᜀ(text);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0004F56C File Offset: 0x0004E56C
		private string ᜄ(string A_0)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					DictionaryEntry dictionaryEntry = new DictionaryEntry(string.Empty, string.Empty);
					bool flag = false;
					int num2 = 9;
					for (;;)
					{
						int num4;
						int count2;
						switch (num2)
						{
						case 0:
							goto IL_00B4;
						case 1:
							flag = true;
							num2 = 18;
							continue;
						case 2:
							goto IL_0276;
						case 3:
							flag = true;
							num2 = 7;
							continue;
						case 4:
							if (text.IndexOf(ClipboardData.b("关", num)) == -1)
							{
								num2 = 20;
								continue;
							}
							goto IL_01E2;
						case 5:
							if (flag)
							{
								num2 = 17;
								continue;
							}
							goto IL_02DA;
						case 6:
						{
							int num3;
							int count;
							if (num3 >= count)
							{
								num2 = 16;
								continue;
							}
							dictionaryEntry = this.\u1715[num3];
							num2 = 13;
							continue;
						}
						case 7:
							goto IL_021F;
						case 8:
							if (A_0 == (string)dictionaryEntry.Key)
							{
								num2 = 3;
								continue;
							}
							num4++;
							num2 = 10;
							continue;
						case 9:
							if (this.ᜏ != null)
							{
								num2 = 21;
								continue;
							}
							num2 = 12;
							continue;
						case 10:
							goto IL_0276;
						case 11:
							goto IL_00B4;
						case 12:
							if (this.\u1715 != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_021F;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00AF;
							default:
							{
								if (false)
								{
								}
								if (A_0 == (string)dictionaryEntry.Key)
								{
									num2 = 1;
									continue;
								}
								int num3;
								num3++;
								num2 = 11;
								continue;
							}
							}
							break;
						case 14:
							if (num4 >= count2)
							{
								num2 = 22;
								continue;
							}
							dictionaryEntry = this.ᜏ[num4];
							num2 = 8;
							continue;
						case 15:
							goto IL_021F;
						case 16:
							goto IL_021F;
						case 17:
							text = (string)dictionaryEntry.Value;
							num2 = 4;
							continue;
						case 18:
							goto IL_021F;
						case 19:
						{
							int num3 = 0;
							int count = this.\u1715.Count;
							num2 = 0;
							continue;
						}
						case 20:
							return text;
						case 21:
							goto IL_00AF;
						case 22:
							if (true)
							{
							}
							num2 = 15;
							continue;
						}
						break;
						IL_00AF:
						num4 = 0;
						count2 = this.ᜏ.Count;
						num2 = 2;
						continue;
						IL_00B4:
						num2 = 6;
						continue;
						IL_021F:
						num2 = 5;
						continue;
						IL_0276:
						num2 = 14;
					}
				}
				return text;
				IL_01E2:
				return this.ᜃ(text);
				IL_02DA:
				return null;
			}
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0004F854 File Offset: 0x0004E854
		private string ᜃ(string A_0)
		{
			int num = 0;
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0094:
					MatchCollection matchCollection = this.VariableCommandRegex.Matches(A_0);
					int num2 = 18;
					for (;;)
					{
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
							string text;
							int num3;
							string text2;
							switch (num2)
							{
							case 0:
								goto IL_028A;
							case 1:
							{
								string[] array;
								IRowsEnumerator rowsEnumerator = this.NestedEnums[array[0]];
								num2 = 4;
								continue;
							}
							case 2:
							{
								string[] array;
								DataTable dataTable;
								if (dataTable.Columns.Contains(array[1]))
								{
									num2 = 6;
									continue;
								}
								goto IL_02A3;
							}
							case 3:
							{
								string[] array;
								if (array.Length != 2)
								{
									num2 = 17;
									continue;
								}
								IRowsEnumerator rowsEnumerator = null;
								num2 = 5;
								continue;
							}
							case 4:
								goto IL_026B;
							case 5:
							{
								string[] array;
								if (this.NestedEnums.ContainsKey(array[0]))
								{
									num2 = 1;
									continue;
								}
								goto IL_026B;
							}
							case 6:
								num2 = 19;
								continue;
							case 7:
								if (true)
								{
								}
								text = ClipboardData.b("䅥", num) + text + ClipboardData.b("䅥", num);
								num2 = 11;
								continue;
							case 8:
							{
								string[] array;
								if (this.\u1713.Tables.Contains(array[0]))
								{
									num2 = 14;
									continue;
								}
								goto IL_02A3;
							}
							case 9:
							{
								IRowsEnumerator rowsEnumerator;
								if (rowsEnumerator == null)
								{
									num2 = 0;
									continue;
								}
								string[] array;
								text = rowsEnumerator.GetCellValue(array[1]).ToString();
								num2 = 20;
								continue;
							}
							case 10:
								return A_0;
							case 11:
								goto IL_02A3;
							case 12:
								goto IL_00C4;
							case 13:
								goto IL_023B;
							case 14:
							{
								string[] array;
								DataTable dataTable = this.\u1713.Tables[array[0]];
								num2 = 2;
								continue;
							}
							case 15:
								num2 = 8;
								continue;
							case 16:
								goto IL_023B;
							case 17:
								goto IL_019B;
							case 18:
								goto IL_00AD;
							case 19:
							{
								string[] array;
								DataTable dataTable;
								if (dataTable.Columns[array[1]].DataType.Name == ClipboardData.b("㕥ᱧᡩիmᝯ", num))
								{
									num2 = 7;
									continue;
								}
								goto IL_02A3;
							}
							case 20:
								if (this.\u1713 != null)
								{
									num2 = 15;
									continue;
								}
								goto IL_02A3;
							case 21:
							{
								int count;
								if (num3 >= count)
								{
									num2 = 10;
									continue;
								}
								text2 = matchCollection[num3].Value.Replace(ClipboardData.b("䍥", num), string.Empty);
								char[] array2;
								string[] array = text2.Split(array2);
								num2 = 3;
								continue;
							}
							}
							goto IL_0094;
							IL_023B:
							num2 = 21;
							continue;
							IL_026B:
							num2 = 9;
							continue;
							IL_02A3:
							A_0 = A_0.Replace(ClipboardData.b("䍥", num) + text2 + ClipboardData.b("䍥", num), text);
							num3++;
							num2 = 13;
							continue;
						}
						}
						IL_00AD:
						if (matchCollection.Count == 0)
						{
							num2 = 12;
						}
						else
						{
							char[] array2 = new char[] { '.' };
							string text = null;
							string text2 = null;
							string[] array = null;
							int num3 = 0;
							int count = matchCollection.Count;
							num2 = 16;
						}
					}
				}
				IL_00C4:
				return null;
				IL_019B:
				throw new ArgumentException(ClipboardData.b("㕥ᱧᡩիmᝯ剱ɳ\u1775ᑷ\u0f79\u197b幽\ue27f\ue781\uf083\uf185\ued87\uef89\ue28b꺍랏랑뎓뚕\ueb97\ue399\uf19bﲝ쾟캡힣蚥肧\udca9춫\udcad\ud9af펱횳\udab5\uddb7骹\udfbb톽궿꿁ꗃ\ua8c5곇\ue3c9\ueccbꟍꏏ\uf2d1뫓맕곗龎ꫛ뿝賟诡胣죥", num));
				IL_028A:
				return string.Empty;
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0004FBF8 File Offset: 0x0004EBF8
		private void ᜁ(int A_0, int A_1, Table A_2)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				Dictionary<string, MergeField> dictionary;
				Dictionary<string, MergeField> dictionary2;
				for (;;)
				{
					dictionary = new Dictionary<string, MergeField>();
					dictionary2 = new Dictionary<string, MergeField>();
					MergeField mergeField = null;
					int num2 = A_0;
					int num3 = 7;
					for (;;)
					{
						if (true)
						{
						}
						Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator2;
						switch (num3)
						{
						case 0:
							if (num2 > A_1)
							{
								num3 = 6;
								continue;
							}
							goto IL_02D4;
						case 1:
						{
							Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator = dictionary2.Keys.GetEnumerator();
							num3 = 16;
							continue;
						}
						case 2:
							if (dictionary.Count == 0)
							{
								num3 = 4;
								continue;
							}
							goto IL_01AE;
						case 3:
							if (dictionary.Count > 0)
							{
								num3 = 12;
								continue;
							}
							goto IL_0095;
						case 4:
							num3 = 17;
							continue;
						case 5:
							if (dictionary2.Count == 0)
							{
								num3 = 18;
								continue;
							}
							goto IL_0095;
						case 6:
							num3 = 2;
							continue;
						case 7:
							goto IL_00D1;
						case 8:
							try
							{
								num3 = 4;
								string text;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										goto IL_041E;
									case 2:
										num3 = 0;
										continue;
									case 3:
										if (!dictionary2.ContainsKey(text))
										{
											num3 = 6;
											continue;
										}
										dictionary2.Remove(text);
										num3 = 1;
										continue;
									case 5:
										if (!enumerator2.MoveNext())
										{
											num3 = 2;
											continue;
										}
										text = enumerator2.Current;
										num3 = 3;
										continue;
									case 6:
										goto IL_03B0;
									}
									IL_03EF:
									num3 = 5;
									continue;
									goto IL_03EF;
								}
								IL_03B0:
								throw new ApplicationException(ClipboardData.b("⍶ᡸ\u197aᅼ\u1a7e튀\uf782\ue484\uf586ﶈꮊ\ueb8c\ue68e\uf490ﾒ\uf194랖뮘", num) + text + ClipboardData.b("啶奸ὺቼ\u1a7e\uf280\ued82ꊄ\uf386ꦈ\ue38a\uec8c年\uf490뎒솔\uf696ﮘ\uf79a\uf89c\uda9e쾠잢薤솦삨캪솬쮮醰횲쒴슶킸춺\udcbc펾꓀귂뇄\ue9c6", num));
								IL_041E:
								goto IL_00F6;
							}
							finally
							{
								((IDisposable)enumerator2).Dispose();
							}
							goto IL_0431;
							IL_00F6:
							num3 = 15;
							continue;
						case 9:
							try
							{
								num3 = 1;
								Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator3;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										goto IL_04D6;
									case 2:
										num3 = 0;
										continue;
									case 3:
										if (!enumerator3.MoveNext())
										{
											num3 = 2;
											continue;
										}
										goto IL_047E;
									}
									num3 = 3;
								}
								IL_047E:
								string text2 = enumerator3.Current;
								throw new ApplicationException(ClipboardData.b("⍶ᡸ\u197aᅼ\u1a7e튀\uf782\ue484\uf586ﶈꮊ\ueb8c\ue68e\uf490ﾒ\uf194랖뮘", num) + text2 + ClipboardData.b("啶奸ὺቼ\u1a7e\uf280\ued82ꊄ\uf386ꦈ\ue38a\uec8c年\uf490뎒솔\uf696ﮘ\uf79a\uf89c\uda9e쾠잢薤솦삨캪솬쮮醰횲쒴슶킸춺\udcbc펾꓀귂뇄\ue9c6", num));
								IL_04D6:
								goto IL_0095;
							}
							finally
							{
								Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator3;
								((IDisposable)enumerator3).Dispose();
							}
							goto Block_11;
						case 10:
							goto IL_04E9;
						case 11:
						{
							Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator4 = dictionary2.Keys.GetEnumerator();
							num3 = 13;
							continue;
						}
						case 12:
						{
							Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator3 = dictionary.Keys.GetEnumerator();
							num3 = 9;
							continue;
						}
						case 13:
							try
							{
								num3 = 2;
								Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator4;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										num3 = 3;
										continue;
									case 1:
										if (!enumerator4.MoveNext())
										{
											num3 = 0;
											continue;
										}
										goto IL_0143;
									case 3:
										goto IL_019B;
									}
									num3 = 1;
								}
								IL_0143:
								string text3 = enumerator4.Current;
								throw new ApplicationException(ClipboardData.b("⍶ᡸ\u197aᅼ\u1a7e쒀\ued82\ue184Ꞇ\uef88\ue28a\ue88c\ue38e\uf590뎒랔", num) + text3 + ClipboardData.b("啶奸ὺቼ\u1a7e\uf280\ued82ꊄ\uf386ꦈ\ue38a\uec8c年\uf490뎒솔\uf696ﮘ\uf79a\uf89c첞햠슢\ud7a4펦覨춪쒬쪮\uddb0ힲ閴튶좸캺풼즾ꃀ꿂ꃄ꧆뷈\ue5ca", num));
								IL_019B:
								goto IL_0861;
							}
							finally
							{
								Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator4;
								((IDisposable)enumerator4).Dispose();
							}
							goto IL_01AE;
						case 14:
							goto IL_00D1;
						case 15:
							if (dictionary2.Count > 0)
							{
								num3 = 11;
								continue;
							}
							goto IL_0861;
						case 16:
							try
							{
								num3 = 0;
								Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator;
								for (;;)
								{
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
										case 1:
											goto IL_02B3;
										case 2:
											goto IL_02C1;
										case 3:
											if (!enumerator.MoveNext())
											{
												num3 = 1;
												continue;
											}
											goto IL_0263;
										}
										num3 = 3;
										continue;
									}
									IL_02B3:
									num3 = 2;
								}
								IL_0263:
								string text4 = enumerator.Current;
								throw new ApplicationException(ClipboardData.b("⍶ᡸ\u197aᅼ\u1a7e쒀\ued82\ue184Ꞇ\uef88\ue28a\ue88c\ue38e\uf590뎒랔", num) + text4 + ClipboardData.b("啶奸ὺቼ\u1a7e\uf280\ued82ꊄ\uf386ꦈ\ue38a\uec8c年\uf490뎒솔\uf696ﮘ\uf79a\uf89c첞햠슢\ud7a4펦覨춪쒬쪮\uddb0ힲ閴튶좸캺풼즾ꃀ꿂ꃄ꧆뷈\ue5ca", num));
								IL_02C1:
								goto IL_0095;
							}
							finally
							{
								Dictionary<string, MergeField>.KeyCollection.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_02D4;
						case 17:
							if (dictionary2.Count > 0)
							{
								num3 = 1;
								continue;
							}
							goto IL_0095;
						case 18:
							goto IL_0431;
						}
						break;
						IL_0095:
						enumerator2 = dictionary.Keys.GetEnumerator();
						num3 = 8;
						continue;
						IL_00D1:
						num3 = 0;
						continue;
						IL_01AE:
						num3 = 5;
						continue;
						IL_02D4:
						TableRow tableRow = A_2.Rows[num2];
						IEnumerator enumerator5 = tableRow.Cells.GetEnumerator();
						num3 = 10;
						continue;
						Block_11:
						try
						{
							IL_04E9:
							num3 = 2;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									try
									{
										num3 = 0;
										for (;;)
										{
											switch (num3)
											{
											case 1:
												goto IL_075D;
											case 2:
												goto IL_0769;
											case 3:
											{
												IEnumerator enumerator6;
												if (!enumerator6.MoveNext())
												{
													num3 = 1;
													continue;
												}
												Paragraph paragraph = (Paragraph)enumerator6.Current;
												IEnumerator enumerator7 = paragraph.Items.GetEnumerator();
												num3 = 4;
												continue;
											}
											case 4:
												try
												{
													num3 = 6;
													for (;;)
													{
														switch (num3)
														{
														case 0:
															if (!mergeField.ConvertedToText)
															{
																num3 = 10;
																continue;
															}
															goto IL_06B1;
														case 2:
															num3 = 8;
															continue;
														case 4:
															goto IL_070F;
														case 5:
														{
															IEnumerator enumerator7;
															if (!enumerator7.MoveNext())
															{
																num3 = 15;
																continue;
															}
															ParagraphBase paragraphBase = (ParagraphBase)enumerator7.Current;
															num3 = 13;
															continue;
														}
														case 7:
															if (MailMerge.ᜂ(mergeField))
															{
																num3 = 12;
																continue;
															}
															goto IL_06B1;
														case 8:
															if (!mergeField.ConvertedToText)
															{
																num3 = 9;
																continue;
															}
															break;
														case 9:
															dictionary2.Add(mergeField.FieldName, mergeField);
															num3 = 3;
															continue;
														case 10:
															dictionary.Add(mergeField.FieldName, mergeField);
															num3 = 1;
															continue;
														case 11:
														{
															ParagraphBase paragraphBase;
															mergeField = paragraphBase as MergeField;
															num3 = 7;
															continue;
														}
														case 12:
															num3 = 0;
															continue;
														case 13:
														{
															ParagraphBase paragraphBase;
															if (paragraphBase is MergeField)
															{
																num3 = 11;
																continue;
															}
															break;
														}
														case 14:
															if (MailMerge.ᜁ(mergeField))
															{
																num3 = 2;
																continue;
															}
															break;
														case 15:
															num3 = 4;
															continue;
														}
														IL_0670:
														num3 = 5;
														continue;
														goto IL_0670;
														IL_06B1:
														num3 = 14;
													}
													IL_070F:
													break;
												}
												finally
												{
													for (;;)
													{
														IEnumerator enumerator7;
														IDisposable disposable = enumerator7 as IDisposable;
														num3 = 0;
														for (;;)
														{
															switch (num3)
															{
															case 0:
																if (disposable != null)
																{
																	num3 = 1;
																	continue;
																}
																goto IL_075C;
															case 1:
																disposable.Dispose();
																num3 = 2;
																continue;
															case 2:
																goto IL_075A;
															}
															break;
														}
													}
													IL_075A:
													IL_075C:;
												}
												goto IL_075D;
											}
											IL_053F:
											num3 = 3;
											continue;
											goto IL_053F;
											IL_075D:
											num3 = 2;
										}
										IL_0769:;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator6;
											IDisposable disposable2 = enumerator6 as IDisposable;
											num3 = 0;
											for (;;)
											{
												switch (num3)
												{
												case 0:
													if (disposable2 != null)
													{
														num3 = 2;
														continue;
													}
													goto IL_07B3;
												case 1:
													goto IL_07B1;
												case 2:
													disposable2.Dispose();
													num3 = 1;
													continue;
												}
												break;
											}
										}
										IL_07B1:
										IL_07B3:;
									}
									break;
								case 1:
									num3 = 4;
									continue;
								case 3:
								{
									if (!enumerator5.MoveNext())
									{
										num3 = 1;
										continue;
									}
									TableCell tableCell = (TableCell)enumerator5.Current;
									IEnumerator enumerator6 = tableCell.Paragraphs.GetEnumerator();
									num3 = 0;
									continue;
								}
								case 4:
									goto IL_0813;
								}
								IL_07B4:
								num3 = 3;
								continue;
								goto IL_07B4;
							}
							IL_0813:
							goto IL_0300;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable3 = enumerator5 as IDisposable;
								num3 = 2;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										disposable3.Dispose();
										num3 = 1;
										continue;
									case 1:
										goto IL_085E;
									case 2:
										if (disposable3 != null)
										{
											num3 = 0;
											continue;
										}
										goto IL_0860;
									}
									break;
								}
							}
							IL_085E:
							IL_0860:;
						}
						goto IL_0861;
						IL_0300:
						num2++;
						num3 = 14;
						continue;
						IL_0431:
						num3 = 3;
					}
				}
				IL_0861:
				dictionary.Clear();
				dictionary2.Clear();
				return;
			}
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00050520 File Offset: 0x0004F520
		private void ᜃ(MergeField A_0)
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
			this.ᜀ(A_0, true);
			A_0.FieldName = string.Empty;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00050570 File Offset: 0x0004F570
		private string ᜀ(int A_0, int A_1, Table A_2)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = A_0;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							string text2;
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										TableCell tableCell = (TableCell)enumerator.Current;
										IEnumerator enumerator2 = tableCell.Paragraphs.GetEnumerator();
										num2 = 3;
										continue;
									}
									case 1:
										goto IL_03FD;
									case 3:
										try
										{
											num2 = 1;
											for (;;)
											{
												IEnumerator enumerator2;
												IEnumerator enumerator3;
												switch (num2)
												{
												case 0:
													goto IL_0393;
												case 2:
													if (!enumerator2.MoveNext())
													{
														num2 = 4;
														continue;
													}
													goto IL_0336;
												case 3:
													try
													{
														num2 = 5;
														for (;;)
														{
															string text;
															switch (num2)
															{
															case 0:
															{
																MergeField mergeField;
																if (mergeField.FieldName != string.Empty)
																{
																	num2 = 13;
																	continue;
																}
																break;
															}
															case 1:
																num2 = 0;
																continue;
															case 2:
																num2 = 3;
																continue;
															case 3:
																goto IL_02EB;
															case 4:
																num2 = 14;
																continue;
															case 6:
																text = null;
																goto IL_02CC;
															case 7:
																goto IL_02DA;
															case 8:
															{
																ParagraphBase paragraphBase;
																if (paragraphBase is MergeField)
																{
																	num2 = 12;
																	continue;
																}
																break;
															}
															case 9:
															{
																if (!enumerator3.MoveNext())
																{
																	num2 = 2;
																	continue;
																}
																ParagraphBase paragraphBase = (ParagraphBase)enumerator3.Current;
																num2 = 8;
																continue;
															}
															case 10:
															{
																MergeField mergeField;
																if (MailMerge.ᜂ(mergeField))
																{
																	num2 = 1;
																	continue;
																}
																break;
															}
															case 11:
															{
																string fieldName;
																if (!(fieldName == string.Empty))
																{
																	num2 = 4;
																	continue;
																}
																num2 = 6;
																continue;
															}
															case 12:
															{
																ParagraphBase paragraphBase;
																MergeField mergeField = paragraphBase as MergeField;
																num2 = 10;
																continue;
															}
															case 13:
															{
																ParagraphBase paragraphBase;
																string fieldName = (paragraphBase as MergeField).FieldName;
																num2 = 11;
																continue;
															}
															case 14:
															{
																string fieldName;
																text = fieldName;
																goto IL_02CC;
															}
															}
															IL_01EA:
															num2 = 9;
															continue;
															goto IL_01EA;
															IL_02CC:
															text2 = text;
															num2 = 7;
														}
														IL_02DA:
														return text2;
														IL_02EB:
														break;
													}
													finally
													{
														for (;;)
														{
															IDisposable disposable = enumerator3 as IDisposable;
															num2 = 0;
															for (;;)
															{
																switch (num2)
																{
																case 0:
																	if (disposable != null)
																	{
																		num2 = 2;
																		continue;
																	}
																	goto IL_0335;
																case 1:
																	goto IL_0333;
																case 2:
																	disposable.Dispose();
																	num2 = 1;
																	continue;
																}
																break;
															}
														}
														IL_0333:
														IL_0335:;
													}
													goto IL_0336;
												case 4:
													num2 = 0;
													continue;
												}
												goto IL_016F;
												IL_0336:
												Paragraph paragraph = (Paragraph)enumerator2.Current;
												enumerator3 = paragraph.Items.GetEnumerator();
												num2 = 3;
												continue;
												IL_0361:
												num2 = 2;
												continue;
												IL_016F:
												goto IL_0361;
											}
											IL_0393:
											break;
										}
										finally
										{
											for (;;)
											{
												IL_03AD:
												IDisposable disposable2;
												switch ((1 == 1) ? 1 : 0)
												{
												case 0:
												case 2:
													IL_03F1:
													num2 = 2;
													break;
												default:
												{
													if (false)
													{
													}
													IEnumerator enumerator2;
													disposable2 = enumerator2 as IDisposable;
													num2 = 1;
													break;
												}
												}
												for (;;)
												{
													switch (num2)
													{
													case 0:
														goto IL_03E8;
													case 1:
														if (disposable2 != null)
														{
															num2 = 0;
															continue;
														}
														goto IL_03FC;
													case 2:
														goto IL_03FA;
													}
													goto IL_03AD;
												}
												IL_03E8:
												disposable2.Dispose();
												goto IL_03F1;
											}
											IL_03FA:
											IL_03FC:;
										}
										goto IL_03FD;
									case 4:
										goto IL_0409;
									}
									IL_0126:
									num2 = 0;
									continue;
									goto IL_0126;
									IL_03FD:
									num2 = 4;
								}
								IL_0409:
								goto IL_004F;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable3 = enumerator as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable3.Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_0454;
										case 2:
											if (disposable3 != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_0456;
										}
										break;
									}
								}
								IL_0454:
								IL_0456:;
							}
							return text2;
						}
						case 1:
							goto IL_00AD;
						case 2:
						{
							TableRow tableRow = A_2.Rows[num];
							IEnumerator enumerator = tableRow.Cells.GetEnumerator();
							num2 = 0;
							continue;
						}
						case 3:
							goto IL_00AD;
						case 4:
							if (num < A_2.Rows.Count)
							{
								num2 = 2;
								continue;
							}
							goto IL_004F;
						case 5:
							goto IL_00D4;
						case 6:
							if (true)
							{
							}
							if (num > A_1)
							{
								num2 = 5;
								continue;
							}
							num2 = 4;
							continue;
						}
						break;
						IL_004F:
						num++;
						num2 = 1;
						continue;
						IL_00AD:
						num2 = 6;
					}
				}
				IL_00D4:
				return null;
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00050A24 File Offset: 0x0004FA24
		private DataTable ᜂ(string A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D3:
					goto IL_0093;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					goto IL_0072;
				}
				int num2;
				string text;
				DbCommand dbCommand;
				DbDataAdapter dbDataAdapter;
				DataTable dataTable;
				for (;;)
				{
					IL_0047:
					switch (num2)
					{
					case 0:
						if (text == null)
						{
							num2 = 8;
							continue;
						}
						num2 = 5;
						continue;
					case 1:
						goto IL_00FA;
					case 2:
						goto IL_00D3;
					case 3:
						goto IL_017E;
					case 4:
						if (this.\u1712)
						{
							num2 = 3;
							continue;
						}
						dbCommand = new OleDbCommand(text, this.ᜊ as OleDbConnection);
						dbDataAdapter = new OleDbDataAdapter(dbCommand as OleDbCommand);
						num2 = 7;
						continue;
					case 5:
						if (text == string.Empty)
						{
							num2 = 1;
							continue;
						}
						goto IL_0153;
					case 6:
						goto IL_0153;
					case 7:
						goto IL_014C;
					case 8:
						text = ClipboardData.b("ⅱᅳ\u1a75ᵷ\u1979ࡻ幽ꩿꊁ\ue283\uf485\ue787\ue789겋", num) + A_0;
						num2 = 6;
						continue;
					}
					goto IL_0072;
					IL_0153:
					dataTable = new DataTable(A_0);
					dbDataAdapter = null;
					num2 = 4;
				}
				IL_00FA:
				return null;
				IL_014C:
				goto IL_0093;
				IL_017E:
				goto IL_00A9;
				IL_0072:
				dataTable = null;
				text = this.ᜄ(A_0);
				num2 = 0;
				goto IL_0047;
				try
				{
					IL_0093:
					dbDataAdapter.Fill(dataTable);
					return dataTable;
				}
				catch
				{
					return dataTable;
				}
				IL_00A9:
				dbCommand = new SqlCommand(text, this.ᜊ as SqlConnection);
				dbDataAdapter = new SqlDataAdapter(dbCommand as SqlCommand);
				num2 = 2;
				goto IL_0047;
			}
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00050BC8 File Offset: 0x0004FBC8
		private DataTable ᜁ(string A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					DataTable dataTable = this.\u1713.Tables[A_0];
					int num = 9;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00F2;
						case 1:
						{
							int num2;
							DataRow[] array;
							if (num2 >= array.Length)
							{
								num = 7;
								continue;
							}
							DataRow dataRow = array[num2];
							DataTable dataTable2;
							DataRow dataRow2 = dataTable2.NewRow();
							dataRow2.ItemArray = dataRow.ItemArray;
							dataRow2.RowError = dataRow.RowError;
							dataTable2.Rows.Add(dataRow2);
							num2++;
							num = 6;
							continue;
						}
						case 2:
						{
							try
							{
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_01FC;
										default:
											if (false)
											{
											}
											break;
										}
										break;
									case 1:
										goto IL_01FC;
									case 3:
										goto IL_0205;
									case 4:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										DataColumn dataColumn = (DataColumn)enumerator.Current;
										DataTable dataTable2;
										DataColumn dataColumn2 = dataTable2.Columns.Add(dataColumn.ColumnName);
										dataColumn2.DataType = dataColumn.DataType;
										num = 2;
										continue;
									}
									}
									IL_01DF:
									num = 4;
									continue;
									goto IL_01DF;
									IL_01FC:
									num = 3;
								}
								IL_0205:
								goto IL_0075;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 0:
											if (disposable != null)
											{
												num = 1;
												continue;
											}
											goto IL_0252;
										case 1:
											disposable.Dispose();
											num = 2;
											continue;
										case 2:
											goto IL_0250;
										}
										break;
									}
								}
								IL_0250:
								IL_0252:;
							}
							goto IL_0253;
							IL_0075:
							DataRow[] array2;
							DataRow[] array = array2;
							int num2 = 0;
							num = 4;
							continue;
						}
						case 3:
							goto IL_0070;
						case 4:
							goto IL_00AD;
						case 5:
						{
							string text;
							if (text == null)
							{
								num = 0;
								continue;
							}
							DataRow[] array2 = null;
							num = 8;
							continue;
						}
						case 6:
							goto IL_00AD;
						case 7:
						{
							DataTable dataTable2;
							return dataTable2;
						}
						case 8:
						{
							if (true)
							{
							}
							DataTable dataTable3;
							try
							{
								string text;
								DataRow[] array2 = dataTable.Select(text);
								goto IL_0086;
							}
							catch
							{
								dataTable3 = null;
							}
							return dataTable3;
							IL_0086:
							DataTable dataTable2 = new DataTable(A_0);
							IEnumerator enumerator = dataTable.Columns.GetEnumerator();
							num = 2;
							continue;
						}
						case 9:
						{
							if (dataTable == null)
							{
								num = 3;
								continue;
							}
							string text = this.ᜄ(A_0);
							num = 5;
							continue;
						}
						}
						break;
						IL_00AD:
						num = 1;
					}
				}
				IL_0070:
				goto IL_0253;
				IL_00F2:
				return null;
				IL_0253:
				return null;
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00050E60 File Offset: 0x0004FE60
		protected MergeFieldEventArgs SendMergeField(IMergeField field, object value, IRowsEnumerator rowsEnum)
		{
			MergeFieldEventArgs e;
			for (;;)
			{
				e = new MergeFieldEventArgs(this.Document, rowsEnum.TableName, rowsEnum.CurrentRowIndex, field, value);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0050;
					case 1:
						if (this.\u1719 != null)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						return e;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0050;
						default:
							goto IL_007B;
						}
						break;
					}
					break;
					IL_0050:
					this.\u1719(this, e);
					num = 2;
				}
			}
			IL_007B:
			if (false)
			{
			}
			return e;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00050EFC File Offset: 0x0004FEFC
		protected MergeGroupEventArgs SendMergeGroup(GroupEventType eventType, IRowsEnumerator rowsEnum)
		{
			if (true)
			{
			}
			MergeGroupEventArgs e;
			for (;;)
			{
				e = new MergeGroupEventArgs(this.Document, rowsEnum.TableName, rowsEnum.CurrentRowIndex, eventType);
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
							goto IL_004F;
						default:
							goto IL_007A;
						}
						break;
					case 1:
						goto IL_004F;
					case 2:
						if (this.\u171B != null)
						{
							num = 1;
							continue;
						}
						return e;
					}
					break;
					IL_004F:
					this.\u171B(this, e);
					num = 0;
				}
			}
			IL_007A:
			if (false)
			{
			}
			return e;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00050F98 File Offset: 0x0004FF98
		protected MergeImageFieldEventArgs SendMergeImageField(IMergeField field, object bmp, IRowsEnumerator rowsEnum)
		{
			MergeImageFieldEventArgs e;
			for (;;)
			{
				e = null;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return e;
					case 1:
						this.\u171A(this, e);
						num = 0;
						continue;
					case 2:
						if (this.\u171A != null)
						{
							num = 1;
							continue;
						}
						return e;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0076;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_003B;
						}
						break;
					case 4:
						goto IL_0076;
					case 5:
						if (rowsEnum != null)
						{
							num = 4;
							continue;
						}
						e = new MergeImageFieldEventArgs(this.Document, null, int.MaxValue, field, bmp);
						num = 6;
						continue;
					case 6:
						goto IL_003B;
					}
					break;
					IL_003B:
					num = 2;
					continue;
					IL_0076:
					e = new MergeImageFieldEventArgs(this.Document, rowsEnum.TableName, rowsEnum.CurrentRowIndex, field, bmp);
					num = 3;
				}
			}
			return e;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00051090 File Offset: 0x00050090
		private void ᜁ(IRowsEnumerator A_0)
		{
			int num = 5;
			switch (0)
			{
			default:
				for (;;)
				{
					this.Document.ᜈ = true;
					this.ᜀ();
					int num2 = 19;
					for (;;)
					{
						IWSectionCollection sections;
						switch (num2)
						{
						case 0:
							if (this.ᜅ)
							{
								num2 = 5;
								continue;
							}
							goto IL_019D;
						case 1:
							goto IL_02B5;
						case 2:
							num2 = 0;
							continue;
						case 3:
						{
							int num3 = sections.Count;
							num2 = 14;
							continue;
						}
						case 4:
							goto IL_00B6;
						case 5:
						{
							int num4 = 0;
							int count = sections.Count;
							num2 = 1;
							continue;
						}
						case 6:
							goto IL_00ED;
						case 7:
							goto IL_019D;
						case 8:
						{
							int rowsCount;
							if (rowsCount > 1)
							{
								num2 = 12;
								continue;
							}
							goto IL_01E5;
						}
						case 9:
							goto IL_0236;
						case 10:
						{
							int num5;
							int count2;
							if (num5 >= count2)
							{
								if (true)
								{
								}
								num2 = 3;
								continue;
							}
							this.ᜀ(sections[num5], A_0);
							num5++;
							num2 = 18;
							continue;
						}
						case 11:
							if (A_0.RowsCount == 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_019D;
						case 12:
							this.ᜁ(this.Document);
							num2 = 21;
							continue;
						case 13:
							goto IL_02B5;
						case 14:
							if (!A_0.IsLast)
							{
								num2 = 22;
								continue;
							}
							goto IL_019D;
						case 15:
							num2 = 6;
							continue;
						case 16:
						{
							int num4;
							int count;
							if (num4 >= count)
							{
								num2 = 15;
								continue;
							}
							this.ᜀ(sections[num4], null);
							num4++;
							num2 = 13;
							continue;
						}
						case 17:
							if (!A_0.NextRow())
							{
								num2 = 20;
								continue;
							}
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
								int num3;
								int num5 = num3;
								int count2 = sections.Count;
								break;
							}
							}
							num2 = 9;
							continue;
						case 18:
							goto IL_0236;
						case 19:
						{
							if (A_0 == null)
							{
								num2 = 4;
								continue;
							}
							int rowsCount = A_0.RowsCount;
							int num3 = 0;
							num2 = 8;
							continue;
						}
						case 20:
							goto IL_01BD;
						case 21:
							goto IL_01E5;
						case 22:
							this.ᜀ(this.Document);
							num2 = 7;
							continue;
						}
						break;
						IL_019D:
						num2 = 17;
						continue;
						IL_01E5:
						sections = this.Document.Sections;
						A_0.Reset();
						num2 = 11;
						continue;
						IL_0236:
						num2 = 10;
						continue;
						IL_02B5:
						num2 = 16;
					}
				}
				IL_00B6:
				throw new ArgumentNullException(ClipboardData.b("ᥪɬᡮɰ㙲᭴ɶᑸ", num));
				IL_00ED:
				IL_01BD:
				this.Document.ᜈ = false;
				return;
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00051384 File Offset: 0x00050384
		private void ᜀ(ISection A_0, IRowsEnumerator A_1)
		{
			for (;;)
			{
				this.ᜀ(A_0.Body.Items, A_1);
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						BodyRegionCollection bodyRegionCollection;
						this.ᜀ(bodyRegionCollection, A_1);
						num2 = 5;
						continue;
					}
					case 1:
					{
						BodyRegionCollection bodyRegionCollection;
						if (bodyRegionCollection.Count > 0)
						{
							goto IL_0095;
						}
						goto IL_0042;
					}
					case 2:
					{
						if (num >= 6)
						{
							num2 = 3;
							continue;
						}
						BodyRegionCollection bodyRegionCollection = (BodyRegionCollection)A_0.HeadersFooters[num].ChildObjects;
						num2 = 1;
						continue;
					}
					case 3:
						return;
					case 4:
						goto IL_00AC;
					case 5:
						goto IL_0042;
					case 6:
						goto IL_00AC;
					}
					break;
					IL_0042:
					num++;
					if (true)
					{
					}
					num2 = 4;
					continue;
					IL_0095:
					num2 = 0;
					continue;
					IL_00AC:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0095;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00051478 File Offset: 0x00050478
		private void ᜀ(BodyRegionCollection A_0, IRowsEnumerator A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IBodyRegion bodyRegion = null;
					int num = 0;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							ITable table;
							if (table != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_012B;
						}
						case 1:
							goto IL_00D6;
						case 2:
						{
							ITable table;
							this.ᜀ(table, A_1);
							goto IL_0084;
						}
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0084;
							default:
								if (false)
								{
								}
								goto IL_00D6;
							}
							break;
						case 4:
							return;
						case 5:
							goto IL_012B;
						case 6:
							goto IL_012B;
						case 7:
							if (bodyRegion is ITable)
							{
								num2 = 10;
								continue;
							}
							goto IL_012B;
						case 8:
							if (bodyRegion is IParagraph)
							{
								num2 = 11;
								continue;
							}
							num2 = 7;
							continue;
						case 9:
							if (num >= A_0.Count)
							{
								num2 = 4;
								continue;
							}
							bodyRegion = A_0[num];
							num2 = 8;
							continue;
						case 10:
						{
							ITable table = bodyRegion as ITable;
							num2 = 0;
							continue;
						}
						case 11:
						{
							Paragraph paragraph = bodyRegion as Paragraph;
							this.ᜀ(paragraph, A_1);
							num2 = 6;
							continue;
						}
						}
						break;
						IL_0084:
						num2 = 5;
						continue;
						IL_00D6:
						if (true)
						{
						}
						num2 = 9;
						continue;
						IL_012B:
						num++;
						num2 = 1;
					}
				}
				return;
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x000515E8 File Offset: 0x000505E8
		private void ᜀ(Paragraph A_0, IRowsEnumerator A_1)
		{
			int num = 19;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					int num3 = A_0.Items.Count;
					int num4 = 19;
					for (;;)
					{
						Field field;
						int num5;
						switch (num4)
						{
						case 0:
							if (field.Type == FieldType.FieldNext)
							{
								num4 = 45;
								continue;
							}
							num4 = 35;
							continue;
						case 1:
							if (A_1 != null)
							{
								num4 = 52;
								continue;
							}
							goto IL_01D7;
						case 2:
						{
							MergeField mergeField;
							if (mergeField.Prefix.StartsWith(ClipboardData.b("へᙺᱼ\u187e\ue480", num)))
							{
								num4 = 7;
								continue;
							}
							num4 = 53;
							continue;
						}
						case 3:
							goto IL_034D;
						case 4:
							goto IL_034D;
						case 5:
							goto IL_0334;
						case 6:
							A_1.NextRow();
							num4 = 5;
							continue;
						case 7:
						{
							MergeField mergeField;
							this.ᜀ(mergeField, A_0, A_1);
							num4 = 4;
							continue;
						}
						case 8:
							this.ᜀ(field as IfField, A_1);
							num4 = 49;
							continue;
						case 9:
							goto IL_034D;
						case 10:
							if (field.Type == FieldType.FieldIf)
							{
								num4 = 8;
								continue;
							}
							num4 = 38;
							continue;
						case 11:
							num4 = 2;
							continue;
						case 12:
							if (A_0[num2] is spr\u248F)
							{
								num4 = 30;
								continue;
							}
							goto IL_034D;
						case 13:
							if (A_0[num2] is Field)
							{
								num4 = 25;
								continue;
							}
							num4 = 17;
							continue;
						case 14:
							try
							{
								num4 = 4;
								for (;;)
								{
									switch (num4)
									{
									case 1:
										goto IL_0620;
									case 2:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num4 = 1;
											continue;
										}
										TextBox textBox = (TextBox)enumerator.Current;
										this.ᜀ((BodyRegionCollection)textBox.Body.ChildObjects, A_1);
										num4 = 0;
										continue;
									}
									case 3:
										goto IL_0629;
									case 4:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0620;
										default:
											if (false)
											{
											}
											break;
										}
										break;
									}
									IL_0603:
									num4 = 2;
									continue;
									goto IL_0603;
									IL_0620:
									num4 = 3;
								}
								IL_0629:
								goto IL_034D;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num4 = 1;
									for (;;)
									{
										switch (num4)
										{
										case 0:
											disposable.Dispose();
											num4 = 2;
											continue;
										case 1:
											if (disposable != null)
											{
												num4 = 0;
												continue;
											}
											goto IL_0676;
										case 2:
											goto IL_0674;
										}
										break;
									}
								}
								IL_0674:
								IL_0676:;
							}
							goto IL_0677;
						case 15:
							goto IL_034D;
						case 16:
							this.ᜁ(A_0);
							num4 = 48;
							continue;
						case 17:
							if (A_0[num2] is TextBox)
							{
								num4 = 51;
								continue;
							}
							num4 = 12;
							continue;
						case 18:
							if (true)
							{
							}
							goto IL_01D7;
						case 19:
							goto IL_01F6;
						case 20:
							num4 = 31;
							continue;
						case 21:
							goto IL_034D;
						case 22:
							num4 = 29;
							continue;
						case 23:
							if (A_1 != null)
							{
								num4 = 42;
								continue;
							}
							goto IL_0334;
						case 24:
							goto IL_034D;
						case 25:
							field = A_0[num2] as Field;
							num4 = 0;
							continue;
						case 26:
							num4 = 40;
							continue;
						case 27:
							if (field.Type == FieldType.FieldMergeSeq)
							{
								num4 = 34;
								continue;
							}
							goto IL_034D;
						case 28:
							if ((A_0[num2] as spr\u248F).ᜎ() != null)
							{
								num4 = 46;
								continue;
							}
							goto IL_034D;
						case 29:
							if (A_1 != null)
							{
								num4 = 26;
								continue;
							}
							goto IL_04AF;
						case 30:
							num4 = 28;
							continue;
						case 31:
							if (this.ᜈ)
							{
								num4 = 16;
								continue;
							}
							return;
						case 32:
							if (!A_1.IsEnd)
							{
								num4 = 6;
								continue;
							}
							goto IL_0334;
						case 33:
						{
							if (num2 >= num3)
							{
								num4 = 20;
								continue;
							}
							MergeField mergeField = A_0[num2] as MergeField;
							num4 = 39;
							continue;
						}
						case 34:
							goto IL_03CA;
						case 35:
							if (field.Type == FieldType.FieldNextIf)
							{
								num4 = 50;
								continue;
							}
							num4 = 10;
							continue;
						case 36:
							goto IL_04AF;
						case 37:
							num4 = 27;
							continue;
						case 38:
							if (field.Type != FieldType.FieldMergeRec)
							{
								num4 = 37;
								continue;
							}
							goto IL_03CA;
						case 39:
						{
							MergeField mergeField;
							if (mergeField != null)
							{
								num4 = 11;
								continue;
							}
							num4 = 13;
							continue;
						}
						case 40:
							if (!A_1.IsEnd)
							{
								num4 = 47;
								continue;
							}
							goto IL_04AF;
						case 41:
						{
							MergeField mergeField;
							this.ᜀ(mergeField, A_1);
							num4 = 24;
							continue;
						}
						case 42:
							num4 = 32;
							continue;
						case 43:
							if (field.ᜌ())
							{
								num4 = 22;
								continue;
							}
							goto IL_04AF;
						case 44:
							goto IL_01F6;
						case 45:
							num4 = 23;
							continue;
						case 46:
						{
							IEnumerator enumerator = (A_0[num2] as spr\u248F).ᜎ().GetEnumerator();
							num4 = 14;
							continue;
						}
						case 47:
							A_1.NextRow();
							num4 = 36;
							continue;
						case 48:
							return;
						case 49:
							goto IL_034D;
						case 50:
							num4 = 43;
							continue;
						case 51:
							goto IL_0677;
						case 52:
							num5 += A_1.CurrentRowIndex;
							num4 = 18;
							continue;
						case 53:
						{
							MergeField mergeField;
							if (!mergeField.ConvertedToText)
							{
								num4 = 41;
								continue;
							}
							goto IL_034D;
						}
						}
						break;
						IL_01D7:
						this.ᜀ(field, num5.ToString());
						num4 = 3;
						continue;
						IL_01F6:
						num4 = 33;
						continue;
						IL_0334:
						this.ᜀ(field, true);
						num4 = 21;
						continue;
						IL_034D:
						num2++;
						num4 = 44;
						continue;
						IL_03CA:
						num5 = 1;
						num4 = 1;
						continue;
						IL_04AF:
						A_0.Items.Remove(field);
						num3 = A_0.Items.Count;
						num2--;
						num4 = 15;
						continue;
						IL_0677:
						TextBox textBox2 = A_0[num2] as TextBox;
						this.ᜀ((BodyRegionCollection)textBox2.Body.ChildObjects, A_1);
						num4 = 9;
					}
				}
				return;
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00051CF4 File Offset: 0x00050CF4
		private void ᜀ(ITable A_0, IRowsEnumerator A_1)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					TableRow tableRow = null;
					int num = 0;
					int count = A_0.Rows.Count;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00B0;
						case 1:
						{
							int num3;
							int count2;
							if (num3 >= count2)
							{
								num2 = 7;
								continue;
							}
							TableCell tableCell = tableRow.Cells[num3];
							this.ᜀ((BodyRegionCollection)tableCell.ChildObjects, A_1);
							num3++;
							num2 = 4;
							continue;
						}
						case 2:
							goto IL_00B0;
						case 3:
							return;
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
								goto IL_006B;
							}
							break;
						case 5:
						{
							if (num >= count)
							{
								num2 = 3;
								continue;
							}
							tableRow = A_0.Rows[num];
							int num3 = 0;
							int count2 = tableRow.Cells.Count;
							num2 = 6;
							continue;
						}
						case 6:
							goto IL_006B;
						case 7:
							num++;
							num2 = 0;
							continue;
						}
						break;
						IL_006B:
						num2 = 1;
						continue;
						IL_00B0:
						num2 = 5;
					}
				}
				return;
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00051E2C File Offset: 0x00050E2C
		private void ᜀ(Field A_0, string A_1)
		{
			TextRange textRange;
			for (;;)
			{
				textRange = new TextRange(this.Document);
				Paragraph ownerParagraph = A_0.OwnerParagraph;
				int num = A_0.ឯ();
				ownerParagraph.Items.Remove(A_0);
				ownerParagraph.Items.Insert(num, textRange);
				textRange.CharacterFormat.ImportContainer(A_0.CharacterFormat);
				textRange.CharacterFormat.ᜃ(A_0.CharacterFormat);
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (textRange.CharacterFormat.Sprms.ᜄ(2133))
						{
							num2 = 2;
							continue;
						}
						goto IL_00E5;
					case 1:
						goto IL_00E3;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E3;
						default:
							if (false)
							{
							}
							textRange.CharacterFormat.Sprms.ᜆ(2133);
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_00E3:
			IL_00E5:
			textRange.Text = A_1;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00051F28 File Offset: 0x00050F28
		private void ᜁ()
		{
			for (;;)
			{
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					Field field;
					switch (num2)
					{
					case 0:
						goto IL_0038;
					case 1:
						goto IL_00A4;
					case 2:
						if (num >= this.Document.Fields.Count)
						{
							num2 = 4;
							continue;
						}
						field = this.Document.Fields.ᜀ(num);
						num2 = 5;
						continue;
					case 3:
						goto IL_0050;
					case 4:
						goto IL_00CD;
					case 5:
						if (field.Type != FieldType.FieldMergeRec)
						{
							goto IL_0097;
						}
						goto IL_0050;
					case 6:
						goto IL_00A4;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0097;
						default:
							if (false)
							{
							}
							if (field.Type == FieldType.FieldMergeSeq)
							{
								num2 = 3;
								continue;
							}
							goto IL_0038;
						}
						break;
					case 8:
						num2 = 7;
						continue;
					}
					break;
					IL_0038:
					num++;
					num2 = 1;
					continue;
					IL_0050:
					this.ᜀ(field, this.\u1717.ToString());
					num--;
					num2 = 0;
					continue;
					IL_0097:
					num2 = 8;
					continue;
					IL_00A4:
					num2 = 2;
				}
			}
			IL_00CD:
			if (true)
			{
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00052050 File Offset: 0x00051050
		private void ᜀ(IMergeField A_0, IRowsEnumerator A_1)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					string text;
					object obj;
					bool flag;
					switch (num2)
					{
					case 0:
						obj = A_1.GetCellValue(text);
						num2 = 12;
						continue;
					case 1:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 8;
							continue;
						}
						text = A_1.ColumnNames[num3];
						string text2 = A_0.FieldName.ToUpper();
						string text3 = text.ToUpper();
						num2 = 20;
						continue;
					}
					case 2:
						num2 = 23;
						continue;
					case 3:
						goto IL_00A0;
					case 4:
						goto IL_00F0;
					case 5:
						if (!flag)
						{
							num2 = 22;
							continue;
						}
						goto IL_0168;
					case 6:
					{
						MergeFieldEventArgs e = this.SendMergeField(A_0, obj, A_1);
						A_0.Text = e.Text;
						(A_0 as MergeField).ConvertedToText = true;
						flag = true;
						num2 = 4;
						continue;
					}
					case 7:
						return;
					case 8:
						goto IL_00A5;
					case 9:
					{
						int num3 = 0;
						int num4 = A_1.ColumnNames.Length;
						num2 = 11;
						continue;
					}
					case 11:
						goto IL_0143;
					case 12:
						goto IL_01CD;
					case 13:
						goto IL_02C1;
					case 14:
						if (obj == null)
						{
							num2 = 9;
							continue;
						}
						goto IL_00A5;
					case 15:
						if (this.ᜅ)
						{
							num2 = 21;
							continue;
						}
						return;
					case 16:
						if (text != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_01CD;
					case 17:
						goto IL_0143;
					case 18:
						if (obj != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_00F0;
					case 19:
						goto IL_00A5;
					case 20:
					{
						string text2;
						string text3;
						if (!(text2 == text3))
						{
							num2 = 2;
							continue;
						}
						goto IL_02C1;
					}
					case 21:
						IL_0210:
						goto IL_0168;
					case 22:
						num2 = 15;
						continue;
					case 23:
					{
						string text2;
						string text3;
						if (text2 == ClipboardData.b("噳", num) + text3 + ClipboardData.b("噳", num))
						{
							num2 = 13;
							continue;
						}
						int num3;
						num3++;
						num2 = 17;
						continue;
					}
					}
					if (A_1 == null)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					text = null;
					flag = false;
					obj = null;
					text = this.ᜀ(A_0.FieldName);
					num2 = 16;
					continue;
					IL_00A5:
					num2 = 18;
					continue;
					IL_00F0:
					num2 = 5;
					continue;
					IL_0143:
					num2 = 1;
					continue;
					IL_0168:
					this.ᜀ(A_0, true);
					num2 = 7;
					continue;
					IL_02C1:
					obj = A_1.GetCellValue(text);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0210;
					default:
						if (false)
						{
						}
						num2 = 19;
						continue;
					}
					IL_01CD:
					num2 = 14;
				}
				IL_00A0:
				this.ᜀ(A_0);
				return;
			}
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00052354 File Offset: 0x00051354
		private void ᜀ(IfField A_0, IRowsEnumerator A_1)
		{
			switch (0)
			{
			default:
			{
				int num = 3;
				for (;;)
				{
					int num4;
					switch (num)
					{
					case 0:
						goto IL_0128;
					case 1:
						goto IL_018F;
					case 2:
					{
						int num2;
						int num3;
						if (num2 >= num3)
						{
							num = 4;
							continue;
						}
						string text = A_1.ColumnNames[num2];
						string text2 = text.ToUpper();
						string text3 = string.Empty;
						spr\u23E3 spr_u23E = null;
						num4 = 0;
						int count = A_0.MergeFields.Count;
						num = 1;
						continue;
					}
					case 4:
						return;
					case 5:
						goto IL_018F;
					case 6:
						goto IL_0128;
					case 7:
					{
						string text;
						object cellValue = A_1.GetCellValue(text);
						spr\u23E3 spr_u23E;
						spr_u23E.ᜀ(cellValue.ToString());
						num = 13;
						continue;
					}
					case 8:
					{
						string text2;
						string text3;
						if (text3 == text2)
						{
							num = 7;
							continue;
						}
						goto IL_007F;
					}
					case 9:
					{
						int count;
						if (num4 < count)
						{
							spr\u23E3 spr_u23E = A_0.MergeFields[num4];
							num = 11;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0123;
						default:
							if (false)
							{
							}
							num = 14;
							continue;
						}
						break;
					}
					case 10:
						return;
					case 11:
					{
						spr\u23E3 spr_u23E;
						if (spr_u23E.ᜂ() != null)
						{
							num = 15;
							continue;
						}
						goto IL_007F;
					}
					case 12:
					{
						if (A_1 == null)
						{
							num = 10;
							continue;
						}
						string text = null;
						int num2 = 0;
						int num3 = A_1.ColumnNames.Length;
						num = 0;
						continue;
					}
					case 13:
						goto IL_0123;
					case 14:
					{
						int num2;
						num2++;
						num = 6;
						continue;
					}
					case 15:
					{
						spr\u23E3 spr_u23E;
						string text3 = spr_u23E.ᜂ().ToUpper();
						if (true)
						{
						}
						num = 8;
						continue;
					}
					case 16:
						return;
					}
					if (A_0.MergeFields.Count == 0)
					{
						num = 16;
						continue;
					}
					num = 12;
					continue;
					IL_007F:
					num4++;
					num = 5;
					continue;
					IL_0123:
					goto IL_007F;
					IL_0128:
					num = 2;
					continue;
					IL_018F:
					num = 9;
				}
				return;
			}
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00052588 File Offset: 0x00051588
		private void ᜀ(IMergeField A_0, IParagraph A_1, IRowsEnumerator A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 20;
				MergeImageFieldEventArgs e;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0213;
					default:
					{
						if (false)
						{
						}
						string text;
						object obj;
						bool flag;
						string fieldName;
						switch (num)
						{
						case 0:
							obj = A_2.GetCellValue(text);
							num = 16;
							continue;
						case 1:
							goto IL_013C;
						case 2:
							if (!flag)
							{
								num = 3;
								continue;
							}
							goto IL_0247;
						case 3:
							num = 6;
							continue;
						case 4:
						{
							Image image;
							if (image != null)
							{
								num = 23;
								continue;
							}
							goto IL_013C;
						}
						case 5:
							goto IL_031B;
						case 6:
							if (this.ᜅ)
							{
								num = 29;
								continue;
							}
							return;
						case 7:
							if (this.\u171A == null)
							{
								num = 9;
								continue;
							}
							goto IL_0163;
						case 8:
						{
							int num2;
							int num3;
							if (num2 >= num3)
							{
								num = 27;
								continue;
							}
							text = A_2.ColumnNames[num2];
							num = 14;
							continue;
						}
						case 9:
							goto IL_02A4;
						case 10:
							goto IL_0227;
						case 11:
						{
							Image image = this.ᜀ(obj);
							num = 4;
							continue;
						}
						case 12:
							obj = A_2.GetCellValue(text);
							num = 24;
							continue;
						case 13:
							goto IL_0137;
						case 14:
						{
							if (text.ToUpper() == fieldName.ToUpper())
							{
								num = 0;
								continue;
							}
							int num2;
							num2++;
							num = 5;
							continue;
						}
						case 15:
							if (this.\u171A != null)
							{
								num = 13;
								continue;
							}
							goto IL_02A6;
						case 16:
							goto IL_0185;
						case 17:
							num = 7;
							continue;
						case 18:
							if (A_2 == null)
							{
								num = 22;
								continue;
							}
							goto IL_02A6;
						case 19:
							if (obj == null)
							{
								num = 26;
								continue;
							}
							goto IL_0185;
						case 21:
							if (text != null)
							{
								num = 12;
								continue;
							}
							goto IL_0260;
						case 22:
							num = 15;
							continue;
						case 23:
						{
							Image image;
							obj = image;
							num = 1;
							continue;
						}
						case 24:
							goto IL_0260;
						case 25:
							if (obj != null)
							{
								num = 11;
								continue;
							}
							goto IL_0227;
						case 26:
						{
							int num2 = 0;
							int num3 = A_2.ColumnNames.Length;
							num = 30;
							continue;
						}
						case 27:
							goto IL_0185;
						case 28:
							goto IL_025B;
						case 29:
							if (true)
							{
							}
							goto IL_0247;
						case 30:
							goto IL_031B;
						}
						if (A_2 == null)
						{
							num = 17;
							break;
						}
						goto IL_0163;
						IL_013C:
						e = this.SendMergeImageField(A_0, obj, A_2);
						this.ᜀ(A_0, A_1, e);
						flag = true;
						num = 10;
						break;
						IL_0163:
						num = 18;
						break;
						IL_0185:
						num = 25;
						break;
						IL_0227:
						num = 2;
						break;
						IL_0247:
						this.ᜀ(A_0, true);
						num = 28;
						break;
						IL_0260:
						num = 19;
						break;
						IL_02A6:
						flag = false;
						fieldName = A_0.FieldName;
						text = null;
						obj = null;
						text = this.ᜀ(fieldName);
						num = 21;
						break;
						IL_031B:
						num = 8;
						break;
					}
					}
				}
				IL_0137:
				IL_0213:
				e = this.SendMergeImageField(A_0, null, A_2);
				this.ᜀ(A_0, A_1, e);
				return;
				IL_025B:
				return;
				IL_02A4:
				this.ᜀ(A_0);
				return;
			}
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00052904 File Offset: 0x00051904
		private void ᜀ(IMergeField A_0, IParagraph A_1, MergeImageFieldEventArgs A_2)
		{
			int num = 1;
			for (;;)
			{
				IPicture picture;
				switch (num)
				{
				case 0:
					goto IL_003F;
				case 2:
				{
					int num2 = A_1.Items.IndexOf(A_0);
					A_1.Items.RemoveAt(num2);
					picture = (IPicture)this.Document.CreateParagraphItem(ParagraphItemType.Picture);
					A_1.Items.Insert(num2, picture);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BE;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				}
				case 3:
					if (!A_2.Skip)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (A_2.Image != null)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					goto IL_00BE;
				case 6:
					return;
				}
				if (A_2.UseText)
				{
					num = 0;
					continue;
				}
				num = 3;
				continue;
				IL_00BE:
				picture.LoadImage(A_2.Image);
				num = 6;
			}
			IL_003F:
			if (true)
			{
			}
			A_0.Text = A_2.Text;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00052A24 File Offset: 0x00051A24
		private void ᜀ(IMergeField A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 13;
				MergeFieldEventArgs e;
				for (;;)
				{
					int num2;
					string text;
					switch (num)
					{
					case 0:
					{
						int num3;
						num2 = num3;
						num = 6;
						continue;
					}
					case 1:
						e = new MergeFieldEventArgs(this.Document, "", num2, A_0, this.ᜄ[num2]);
						goto IL_032E;
					case 2:
						if (this.\u1719 != null)
						{
							num = 17;
							continue;
						}
						goto IL_0246;
					case 3:
						if (text != null)
						{
							num = 25;
							continue;
						}
						goto IL_02EE;
					case 4:
						goto IL_02EE;
					case 5:
						goto IL_0274;
					case 6:
						goto IL_00B7;
					case 7:
						goto IL_02EE;
					case 8:
					{
						int num3 = 0;
						num = 29;
						continue;
					}
					case 9:
						goto IL_017B;
					case 10:
						goto IL_0279;
					case 11:
					{
						int num3;
						if (num3 >= this.ᜃ.Length)
						{
							num = 14;
							continue;
						}
						num = 19;
						continue;
					}
					case 12:
						if (this.ᜄ == null)
						{
							num = 21;
							continue;
						}
						goto IL_014C;
					case 14:
						goto IL_00B7;
					case 15:
						if (num2 != -1)
						{
							num = 1;
							continue;
						}
						num = 23;
						continue;
					case 16:
					{
						int num4;
						if (num4 >= this.ᜃ.Length)
						{
							num = 4;
							continue;
						}
						num = 22;
						continue;
					}
					case 17:
						this.\u1719(this, e);
						num = 27;
						continue;
					case 18:
					{
						if (true)
						{
						}
						int num4;
						num2 = num4;
						num = 7;
						continue;
					}
					case 19:
					{
						int num3;
						if (this.ᜃ[num3].ToUpper() == A_0.FieldName.ToUpper())
						{
							num = 0;
							continue;
						}
						num3++;
						num = 9;
						continue;
					}
					case 20:
						goto IL_0279;
					case 21:
						goto IL_02C4;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_032E;
						default:
						{
							if (false)
							{
							}
							int num4;
							if (this.ᜃ[num4].ToUpper() == text.ToUpper())
							{
								num = 18;
								continue;
							}
							num4++;
							num = 10;
							continue;
						}
						}
						break;
					case 23:
						if (this.ᜅ)
						{
							num = 24;
							continue;
						}
						return;
					case 24:
						this.ᜀ(A_0, true);
						num = 5;
						continue;
					case 25:
					{
						int num4 = 0;
						num = 20;
						continue;
					}
					case 26:
						num = 12;
						continue;
					case 27:
						goto IL_0147;
					case 28:
						if (num2 == -1)
						{
							num = 8;
							continue;
						}
						goto IL_00B7;
					case 29:
						goto IL_017B;
					}
					if (this.ᜅ)
					{
						num = 26;
						continue;
					}
					goto IL_014C;
					IL_00B7:
					num = 15;
					continue;
					IL_014C:
					num2 = -1;
					text = this.ᜀ(A_0.FieldName);
					num = 3;
					continue;
					IL_017B:
					num = 11;
					continue;
					IL_0279:
					num = 16;
					continue;
					IL_02EE:
					num = 28;
					continue;
					IL_032E:
					num = 2;
				}
				IL_0147:
				IL_0246:
				A_0.Text = e.Text;
				(A_0 as MergeField).ConvertedToText = true;
				return;
				IL_0274:
				return;
				IL_02C4:
				A_0.Text = "";
				(A_0 as MergeField).ConvertedToText = true;
				return;
			}
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00052DC4 File Offset: 0x00051DC4
		private void ᜁ(Document A_0)
		{
			int num = 17;
			if (A_0 != null)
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
					if (false)
					{
					}
					this.ᜂ.Clear();
					A_0.Sections.ᜀ(this.ᜂ);
					return;
				}
			}
			throw new ArgumentNullException(ClipboardData.b("፶ᙸ\u187aࡼቾ\ue480\ued82\uf184", num));
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00052E40 File Offset: 0x00051E40
		private void ᜀ(Document A_0)
		{
			int num = 4;
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					goto IL_0044;
				case 2:
					return;
				case 3:
					goto IL_00C0;
				case 4:
					goto IL_00C0;
				case 5:
				{
					if (num3 >= count)
					{
						num2 = 2;
						continue;
					}
					ISection section = this.ᜂ[num3];
					A_0.Sections.Add(section.Clone());
					num3++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				}
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num3 = 0;
				count = this.ᜂ.Count;
				num2 = 4;
				continue;
				IL_00C0:
				num2 = 5;
			}
			IL_0044:
			throw new ArgumentNullException(ClipboardData.b("\u0e69\u036b൭կάᅳᡵ౷", num));
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00052F38 File Offset: 0x00051F38
		private Bitmap ᜀ(object A_0)
		{
			int num = 2;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 0:
					try
					{
						return new Bitmap(memoryStream);
					}
					catch
					{
						return null;
					}
					goto IL_0074;
				case 1:
					goto IL_0074;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					Bitmap bitmap;
					return bitmap;
				}
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_0.GetType() == typeof(byte[]))
					{
						num = 1;
						continue;
					}
					goto IL_008A;
				}
				IL_0074:
				memoryStream = new MemoryStream((byte[])A_0);
				num = 0;
			}
			IL_008A:
			return null;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00052FE4 File Offset: 0x00051FE4
		private void ᜀ(List<string> A_0, BodyRegion A_1, string A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 2;
				for (;;)
				{
					int num4;
					int count3;
					MergeField mergeField;
					int num6;
					int count5;
					TextBox textBox;
					switch (num)
					{
					case 0:
						num = 15;
						continue;
					case 1:
					{
						int num2;
						int count;
						if (num2 >= count)
						{
							num = 22;
							continue;
						}
						TableRow tableRow;
						TableCell tableCell = tableRow.Cells[num2];
						int num3 = 0;
						int count2 = tableCell.Paragraphs.Count;
						num = 14;
						continue;
					}
					case 3:
						num = 6;
						continue;
					case 4:
						num = 23;
						continue;
					case 5:
					{
						int num2;
						num2++;
						num = 21;
						continue;
					}
					case 6:
						if (!this.ᜆ)
						{
							num = 4;
							continue;
						}
						goto IL_0123;
					case 7:
					{
						if (num4 >= count3)
						{
							num = 17;
							continue;
						}
						ParagraphBase paragraphBase = (A_1 as Paragraph)[num4];
						num = 8;
						continue;
					}
					case 8:
					{
						ParagraphBase paragraphBase;
						if (paragraphBase is MergeField)
						{
							num = 37;
							continue;
						}
						num = 16;
						continue;
					}
					case 9:
						return;
					case 10:
						goto IL_0292;
					case 11:
						if (mergeField.FieldName == A_2)
						{
							num = 3;
							continue;
						}
						num = 20;
						continue;
					case 12:
					{
						int num3;
						int count2;
						if (num3 >= count2)
						{
							num = 5;
							continue;
						}
						TableCell tableCell;
						BodyRegion bodyRegion = tableCell.Items[num3];
						this.ᜀ(A_0, bodyRegion, A_2);
						num3++;
						num = 42;
						continue;
					}
					case 13:
						goto IL_0498;
					case 14:
						goto IL_0344;
					case 15:
						if (MailMerge.ᜁ(mergeField))
						{
							num = 32;
							continue;
						}
						goto IL_0530;
					case 16:
					{
						ParagraphBase paragraphBase;
						if (paragraphBase is TextBox)
						{
							num = 44;
							continue;
						}
						goto IL_0530;
					}
					case 17:
						return;
					case 18:
						goto IL_0292;
					case 19:
					{
						int num5;
						int count4;
						if (num5 >= count4)
						{
							num = 9;
							continue;
						}
						Table table;
						TableRow tableRow = table.Rows[num5];
						int num2 = 0;
						int count = tableRow.Cells.Count;
						num = 29;
						continue;
					}
					case 20:
						if (A_2 != null)
						{
							num = 35;
							continue;
						}
						goto IL_0498;
					case 21:
						goto IL_031E;
					case 22:
					{
						int num5;
						num5++;
						num = 31;
						continue;
					}
					case 23:
						if (MailMerge.ᜂ(mergeField))
						{
							num = 36;
							continue;
						}
						goto IL_0123;
					case 24:
						if (num6 >= count5)
						{
							num = 43;
							continue;
						}
						this.ᜀ(A_0, textBox.Body.Items[num6], A_2);
						num6++;
						num = 38;
						continue;
					case 25:
						num = 40;
						continue;
					case 26:
						goto IL_0530;
					case 27:
						if (this.ᜇ)
						{
							goto IL_0530;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_038F;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 28:
					{
						Table table = A_1 as Table;
						TableRow tableRow = null;
						TableCell tableCell = null;
						int num5 = 0;
						int count4 = table.Rows.Count;
						num = 30;
						continue;
					}
					case 29:
						goto IL_031E;
					case 30:
						goto IL_0443;
					case 31:
						goto IL_0443;
					case 32:
						this.ᜇ = true;
						this.ᜆ = false;
						num = 26;
						continue;
					case 33:
						goto IL_0530;
					case 34:
						goto IL_0123;
					case 35:
						num = 41;
						continue;
					case 36:
						this.ᜆ = true;
						this.ᜇ = false;
						num = 34;
						continue;
					case 37:
					{
						ParagraphBase paragraphBase;
						mergeField = paragraphBase as MergeField;
						num = 11;
						continue;
					}
					case 38:
						goto IL_0207;
					case 39:
						goto IL_0207;
					case 40:
						if (!this.ᜇ)
						{
							num = 13;
							continue;
						}
						goto IL_0530;
					case 41:
						if (this.ᜆ)
						{
							num = 25;
							continue;
						}
						goto IL_0530;
					case 42:
						goto IL_0344;
					case 43:
						goto IL_0530;
					case 44:
						goto IL_038F;
					}
					if (true)
					{
					}
					if (A_1 is ITable)
					{
						num = 28;
						continue;
					}
					num4 = 0;
					count3 = (A_1 as Paragraph).Items.Count;
					num = 18;
					continue;
					IL_0123:
					num = 27;
					continue;
					IL_0207:
					num = 24;
					continue;
					IL_0292:
					num = 7;
					continue;
					IL_031E:
					num = 1;
					continue;
					IL_0344:
					num = 12;
					continue;
					IL_038F:
					textBox = (TextBox)(A_1 as Paragraph)[num4];
					count5 = textBox.Body.Items.Count;
					num6 = 0;
					num = 39;
					continue;
					IL_0443:
					num = 19;
					continue;
					IL_0498:
					A_0.Add(mergeField.FieldName);
					num = 33;
					continue;
					IL_0530:
					num4++;
					num = 10;
				}
				return;
			}
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00053560 File Offset: 0x00052560
		private static bool ᜂ(MergeField A_0)
		{
			int num = 12;
			string prefix = A_0.Prefix;
			if (prefix == ClipboardData.b("♱ᕳᑵᑷό⽻\u0a7d\ue17f\uf081\uf083", num))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return true;
				}
			}
			if (true)
			{
			}
			return prefix == ClipboardData.b("㕱ٳ\u1975൷\u0a79⽻\u0a7d\ue17f\uf081\uf083", num);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x000535DC File Offset: 0x000525DC
		private static bool ᜁ(MergeField A_0)
		{
			int num = 1;
			string prefix = A_0.Prefix;
			if (prefix == ClipboardData.b("㍦ࡨ४Ŭ੮㑰ᵲᅴ", num))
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
					if (false)
					{
					}
					return true;
				}
			}
			return prefix == ClipboardData.b("\u2066᭨ѪᡬὮ㑰ᵲᅴ", num);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00053658 File Offset: 0x00052658
		private static bool ᜀ(MergeField A_0)
		{
			int num = 18;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string prefix = A_0.Prefix;
			return prefix == ClipboardData.b("ⱷ᭹ṻች\ue57f잁\uea83\ue285", num);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x000536B8 File Offset: 0x000526B8
		private bool ᜀ(IRowsEnumerator A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 14;
				for (;;)
				{
					int num2;
					MailMerge.ᜁ ᜁ;
					switch (num)
					{
					case 0:
						num = 10;
						continue;
					case 1:
						if (this.ᜈ)
						{
							num = 26;
							continue;
						}
						return false;
					case 2:
						goto IL_0212;
					case 3:
					{
						int num3;
						if (num2 > num3)
						{
							num = 12;
							continue;
						}
						num = 8;
						continue;
					}
					case 4:
						goto IL_0237;
					case 5:
						this.ᜁ(ᜁ.ᜄ().TextBody.Items);
						num = 21;
						continue;
					case 6:
						if (this.ᜅ)
						{
							num = 5;
							continue;
						}
						goto IL_02D5;
					case 7:
						this.ᜁ(ᜁ.ᜅ().ᜀ.Rows[num2]);
						num = 2;
						continue;
					case 8:
					{
						int num4;
						if (ᜁ.ᜅ().ᜀ.Rows.Count > num4)
						{
							num = 15;
							continue;
						}
						goto IL_01AA;
					}
					case 9:
						if (ᜁ.ᜅ() != null)
						{
							num = 23;
							continue;
						}
						return false;
					case 10:
						if (!this.ᜈ)
						{
							num = 22;
							continue;
						}
						goto IL_01E3;
					case 11:
						if (this.ᜈ)
						{
							num = 13;
							continue;
						}
						goto IL_01AA;
					case 12:
						goto IL_0256;
					case 13:
						if (true)
						{
						}
						this.ᜀ(ᜁ.ᜅ().ᜀ.Rows[num2]);
						num = 24;
						continue;
					case 15:
						num = 19;
						continue;
					case 16:
						num = 6;
						continue;
					case 17:
						goto IL_01DE;
					case 18:
						if (!this.ᜅ)
						{
							goto IL_0164;
						}
						goto IL_01E3;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0164;
						default:
							if (false)
							{
							}
							if (this.ᜅ)
							{
								num = 7;
								continue;
							}
							goto IL_0212;
						}
						break;
					case 20:
						goto IL_0237;
					case 21:
						goto IL_02D5;
					case 22:
						return true;
					case 23:
					{
						int num4 = ᜁ.ᜅ().ᜁ;
						int num3 = ᜁ.ᜅ().ᜂ;
						num2 = num4;
						num = 20;
						continue;
					}
					case 24:
						goto IL_01AA;
					case 25:
						return true;
					case 26:
						this.ᜀ(ᜁ.ᜄ().TextBody.Items);
						num = 17;
						continue;
					case 27:
						if (ᜁ.ᜄ() != null)
						{
							num = 16;
							continue;
						}
						num = 9;
						continue;
					}
					if (A_0.RowsCount > 0)
					{
						num = 25;
						continue;
					}
					num = 18;
					continue;
					IL_0164:
					num = 0;
					continue;
					IL_01AA:
					num2++;
					num = 4;
					continue;
					IL_01E3:
					ᜁ = this.ᜁ;
					num = 27;
					continue;
					IL_0212:
					num = 11;
					continue;
					IL_0237:
					num = 3;
					continue;
					IL_02D5:
					num = 1;
				}
				return true;
				IL_01DE:
				IL_0256:
				return false;
			}
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00053A1C File Offset: 0x00052A1C
		private void ᜀ(IWSectionCollection A_0)
		{
			for (;;)
			{
				int num = 0;
				int count = A_0.Count;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= count)
						{
							num2 = 2;
							continue;
						}
						this.ᜀ(A_0[num], null);
						num++;
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0047;
						default:
							if (false)
							{
							}
							goto IL_0047;
						}
						break;
					case 2:
						return;
					case 3:
						goto IL_0047;
					}
					break;
					IL_0047:
					num2 = 0;
				}
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00053AB8 File Offset: 0x00052AB8
		private void ᜁ(TableRow A_0)
		{
			for (;;)
			{
				int num = 0;
				int count = A_0.Cells.Count;
				int num2 = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						if (num >= count)
						{
							num2 = 0;
							continue;
						}
						TableCell tableCell = A_0.Cells[num];
						this.ᜁ(tableCell.Items);
						num++;
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_0056;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0056;
						default:
							if (false)
							{
							}
							goto IL_0056;
						}
						break;
					}
					break;
					IL_0056:
					num2 = 1;
				}
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00053B68 File Offset: 0x00052B68
		private void ᜁ(BodyRegionCollection A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					BodyRegion bodyRegion = null;
					int num = 0;
					int count = A_0.Count;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00E8;
						case 1:
							goto IL_00E8;
						case 2:
							goto IL_0133;
						case 3:
							this.ᜂ(bodyRegion as Paragraph);
							num2 = 2;
							continue;
						case 4:
						{
							Table table = bodyRegion as Table;
							int num3 = 0;
							int count2 = table.Rows.Count;
							num2 = 12;
							continue;
						}
						case 5:
							goto IL_0064;
						case 6:
							return;
						case 7:
							if (num >= count)
							{
								num2 = 6;
								continue;
							}
							bodyRegion = A_0[num];
							num2 = 9;
							continue;
						case 8:
							if (bodyRegion is Table)
							{
								if (true)
								{
								}
								num2 = 4;
								continue;
							}
							goto IL_0133;
						case 9:
							if (bodyRegion is Paragraph)
							{
								num2 = 3;
								continue;
							}
							num2 = 8;
							continue;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C0;
							default:
								if (false)
								{
								}
								goto IL_0133;
							}
							break;
						case 11:
						{
							int num3;
							int count2;
							if (num3 >= count2)
							{
								num2 = 10;
								continue;
							}
							Table table;
							this.ᜁ(table.Rows[num3]);
							num3++;
							goto IL_00C0;
						}
						case 12:
							goto IL_0064;
						}
						break;
						IL_0064:
						num2 = 11;
						continue;
						IL_00C0:
						num2 = 5;
						continue;
						IL_00E8:
						num2 = 7;
						continue;
						IL_0133:
						num++;
						num2 = 0;
					}
				}
				return;
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00053D0C File Offset: 0x00052D0C
		private void ᜂ(Paragraph A_0)
		{
			for (;;)
			{
				Field field = null;
				int num = 0;
				int count = A_0.Items.Count;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0121;
					case 1:
						if (true)
						{
						}
						if (field.Type != FieldType.FieldMergeField)
						{
							num2 = 2;
							continue;
						}
						goto IL_017F;
					case 2:
						num2 = 8;
						continue;
					case 3:
						if (A_0.Items[num] is Field)
						{
							num2 = 11;
							continue;
						}
						num2 = 5;
						continue;
					case 4:
						if (num >= count)
						{
							num2 = 9;
							continue;
						}
						num2 = 3;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E0;
						default:
							if (false)
							{
							}
							if (A_0.Items[num] is TextBox)
							{
								num2 = 6;
								continue;
							}
							goto IL_016E;
						}
						break;
					case 6:
						goto IL_00E0;
					case 7:
						goto IL_017F;
					case 8:
						if (field.Type == FieldType.FieldNext)
						{
							num2 = 7;
							continue;
						}
						goto IL_016E;
					case 9:
						return;
					case 10:
						goto IL_016E;
					case 11:
						field = A_0.Items[num] as Field;
						num2 = 1;
						continue;
					case 12:
						goto IL_016E;
					case 13:
						goto IL_0121;
					}
					break;
					IL_00E0:
					this.ᜁ((A_0.Items[num] as TextBox).Body.Items);
					num2 = 10;
					continue;
					IL_0121:
					num2 = 4;
					continue;
					IL_016E:
					num++;
					num2 = 13;
					continue;
					IL_017F:
					this.ᜀ(field, true);
					num2 = 12;
				}
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00053ED0 File Offset: 0x00052ED0
		private void ᜀ(IField A_0, bool A_1)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 7;
					continue;
				case 2:
					num = 9;
					continue;
				case 3:
					goto IL_014D;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B4;
					default:
						if (false)
						{
						}
						if (A_0.Type == FieldType.FieldNext)
						{
							num = 2;
							continue;
						}
						goto IL_0093;
					}
					break;
				case 5:
					goto IL_018F;
				case 6:
					if (!MailMerge.ᜂ(A_0 as MergeField))
					{
						num = 1;
						continue;
					}
					goto IL_014D;
				case 7:
					if (!MailMerge.ᜁ(A_0 as MergeField))
					{
						num = 13;
						continue;
					}
					goto IL_014D;
				case 8:
					if (A_0 is MergeField)
					{
						num = 11;
						continue;
					}
					return;
				case 9:
					if (A_1)
					{
						num = 5;
						continue;
					}
					goto IL_0093;
				case 10:
					goto IL_0164;
				case 11:
					goto IL_00B4;
				case 12:
					if (A_1)
					{
						num = 3;
						continue;
					}
					return;
				case 13:
					num = 12;
					continue;
				case 14:
					return;
				}
				if ((A_0 as Field).ConvertedToText)
				{
					if (true)
					{
					}
					num = 14;
					continue;
				}
				A_0.Text = string.Empty;
				num = 4;
				continue;
				IL_0093:
				num = 8;
				continue;
				IL_00B4:
				num = 6;
				continue;
				IL_014D:
				(A_0 as MergeField).ConvertedToText = true;
				num = 10;
			}
			return;
			IL_0164:
			return;
			IL_018F:
			(A_0 as Field).ConvertedToText = true;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00054070 File Offset: 0x00053070
		private void ᜁ(Paragraph A_0)
		{
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0082;
				case 1:
					num = 3;
					continue;
				case 2:
					num = 6;
					continue;
				case 3:
					if (A_0.Items[0] is MergeField)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
				{
					TableCell tableCell = A_0.Owner as TableCell;
					num = 5;
					continue;
				}
				case 5:
				{
					TableCell tableCell;
					if (tableCell != null)
					{
						num = 0;
						continue;
					}
					goto IL_00B2;
				}
				case 6:
					if (this.ᜀ(A_0))
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					goto IL_013C;
				case 8:
				{
					TableCell tableCell;
					if (tableCell.ChildObjects.Count != 1)
					{
						goto IL_00B2;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0082;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				}
				case 9:
					goto IL_00D6;
				}
				if (A_0.Items.Count > 0)
				{
					num = 1;
					continue;
				}
				break;
				IL_0082:
				num = 8;
				continue;
				IL_00B2:
				if (true)
				{
				}
				A_0.RemoveEmpty = true;
				num = 9;
			}
			IL_00D6:
			return;
			IL_013C:
			A_0.ChildObjects.Clear();
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000541C0 File Offset: 0x000531C0
		private bool ᜀ(Paragraph A_0)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					flag = true;
					int num = 0;
					int num2 = 10;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							DocumentObjectType documentObjectType;
							if (documentObjectType != DocumentObjectType.Picture)
							{
								num2 = 3;
								continue;
							}
							flag = false;
							num2 = 1;
							continue;
						}
						case 1:
							goto IL_009F;
						case 2:
							num2 = 13;
							continue;
						case 3:
							num2 = 8;
							continue;
						case 4:
							goto IL_009F;
						case 5:
							return flag;
						case 6:
							if (true)
							{
							}
							goto IL_0072;
						case 7:
							goto IL_011F;
						case 8:
						{
							DocumentObjectType documentObjectType;
							if (documentObjectType == DocumentObjectType.MergeField)
							{
								num2 = 9;
								continue;
							}
							flag = false;
							num2 = 4;
							continue;
						}
						case 9:
						{
							MergeField mergeField = A_0.Items[num] as MergeField;
							num2 = 14;
							continue;
						}
						case 10:
							goto IL_011F;
						case 11:
							goto IL_009F;
						case 12:
						{
							if (num >= A_0.Items.Count)
							{
								num2 = 5;
								continue;
							}
							ParagraphBase paragraphBase = A_0.Items[num];
							DocumentObjectType documentObjectType = paragraphBase.DocumentObjectType;
							num2 = 0;
							continue;
						}
						case 13:
						{
							MergeField mergeField;
							if (!(mergeField.Text == string.Empty))
							{
								goto IL_0168;
							}
							goto IL_009F;
						}
						case 14:
						{
							MergeField mergeField;
							if (mergeField.ConvertedToText)
							{
								num2 = 2;
								continue;
							}
							goto IL_0072;
						}
						}
						break;
						IL_0072:
						flag = false;
						num2 = 11;
						continue;
						IL_009F:
						num++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0168:
							num2 = 6;
							continue;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						IL_011F:
						num2 = 12;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00054388 File Offset: 0x00053388
		private void ᜀ(TableRow A_0)
		{
			for (;;)
			{
				int num = 0;
				int count = A_0.Cells.Count;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
						{
							if (false)
							{
							}
							if (true)
							{
							}
							if (num >= count)
							{
								num2 = 3;
								continue;
							}
							TableCell tableCell = A_0.Cells[num];
							this.ᜀ(tableCell.Items);
							num++;
							num2 = 2;
							continue;
						}
						}
						break;
					case 1:
						goto IL_0032;
					case 2:
						goto IL_009E;
					case 3:
						return;
					}
					break;
					IL_0032:
					num2 = 0;
					continue;
					IL_009E:
					goto IL_0032;
				}
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00054438 File Offset: 0x00053438
		private void ᜀ(BodyRegionCollection A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					BodyRegion bodyRegion = null;
					int num = 0;
					int num2 = A_0.Count;
					int num3 = 9;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0101;
						case 1:
							IL_0162:
							goto IL_006C;
						case 2:
							return;
						case 3:
							goto IL_0101;
						case 4:
							if (true)
							{
							}
							if (num >= num2)
							{
								num3 = 2;
								continue;
							}
							bodyRegion = A_0[num];
							num3 = 13;
							continue;
						case 5:
							num--;
							num2--;
							num3 = 0;
							continue;
						case 6:
							goto IL_006C;
						case 7:
						{
							Table table = bodyRegion as Table;
							int num4 = 0;
							int count = table.Rows.Count;
							num3 = 6;
							continue;
						}
						case 8:
						{
							int num4;
							int count;
							if (num4 >= count)
							{
								num3 = 3;
								continue;
							}
							Table table;
							this.ᜀ(table.Rows[num4]);
							num4++;
							num3 = 1;
							continue;
						}
						case 9:
							goto IL_0167;
						case 10:
							goto IL_0167;
						case 11:
							num3 = 14;
							continue;
						case 12:
							if (bodyRegion is Table)
							{
								num3 = 7;
								continue;
							}
							goto IL_0101;
						case 13:
							if (bodyRegion is Paragraph)
							{
								num3 = 11;
								continue;
							}
							num3 = 12;
							continue;
						case 14:
							if (this.ᜀ(A_0, num))
							{
								num3 = 5;
								continue;
							}
							goto IL_0101;
						}
						break;
						IL_006C:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0162;
						default:
							if (false)
							{
							}
							num3 = 8;
							continue;
						}
						IL_0101:
						num++;
						num3 = 10;
						continue;
						IL_0167:
						num3 = 4;
					}
				}
				return;
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00054614 File Offset: 0x00053614
		private bool ᜀ(BodyRegionCollection A_0, int A_1)
		{
			Paragraph paragraph;
			for (;;)
			{
				paragraph = A_0[A_1] as Paragraph;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (paragraph.Items.Count > 0)
						{
							num = 3;
							continue;
						}
						return false;
					case 1:
						num = 2;
						continue;
					case 2:
						if (true)
						{
						}
						if (!(paragraph.Items[0] is MergeField))
						{
							return false;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 3:
						num = 5;
						continue;
					case 4:
						goto IL_00AD;
					case 5:
						if (paragraph.Text == string.Empty)
						{
							num = 1;
							continue;
						}
						return false;
					}
					break;
				}
			}
			IL_00AD:
			A_0.Remove(paragraph);
			return true;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000546FC File Offset: 0x000536FC
		private string ᜀ(string A_0)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0073;
					}
					break;
				case 2:
					num = 3;
					continue;
				case 3:
					if (this.ᜑ.ContainsKey(A_0))
					{
						num = 1;
						continue;
					}
					goto IL_0083;
				}
				if (this.ᜑ == null)
				{
					goto IL_0083;
				}
				num = 2;
			}
			IL_0073:
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜑ[A_0];
			IL_0083:
			return null;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00054798 File Offset: 0x00053798
		private void ᜀ()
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
						goto IL_003B;
					default:
						goto IL_0085;
					}
					break;
				case 1:
					this.Document.GrammarSpellingData.ᜀ(null);
					this.Document.GrammarSpellingData.ᜁ(null);
					num = 0;
					continue;
				case 2:
					if (true)
					{
					}
					break;
				}
				goto IL_0024;
				IL_003B:
				num = 1;
				continue;
				IL_0024:
				if (this.Document.GrammarSpellingData != null)
				{
					goto IL_003B;
				}
				return;
			}
			IL_0085:
			if (false)
			{
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00054834 File Offset: 0x00053834
		public void ExecuteGroup(MailMergeDataTable dataSource)
		{
			int num = 7;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (dataSource.GroupName == string.Empty)
					{
						num2 = 3;
						continue;
					}
					goto IL_00A9;
				case 2:
					goto IL_003C;
				case 3:
					goto IL_0093;
				}
				if (dataSource == null)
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
			IL_003C:
			goto IL_0095;
			IL_0093:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0095:
				throw new ArgumentNullException(ClipboardData.b("६\u0e6eհቲٴᡶ౸ॺṼ\u1a7e", num));
			default:
				if (false)
				{
				}
				this.ᜁ(new spr\u1977(dataSource));
				return;
			}
			IL_00A9:
			this.ᜂ(new spr\u1977(dataSource));
		}

		// Token: 0x04000DE5 RID: 3557
		private Document ᜀ;

		// Token: 0x04000DE6 RID: 3558
		private MailMerge.ᜁ ᜁ;

		// Token: 0x04000DE7 RID: 3559
		private SectionCollection ᜂ;

		// Token: 0x04000DE8 RID: 3560
		private string[] ᜃ;

		// Token: 0x04000DE9 RID: 3561
		private string[] ᜄ;

		// Token: 0x04000DEA RID: 3562
		private bool ᜅ = true;

		// Token: 0x04000DEB RID: 3563
		private bool ᜆ;

		// Token: 0x04000DEC RID: 3564
		private bool ᜇ;

		// Token: 0x04000DED RID: 3565
		private bool ᜈ;

		// Token: 0x04000DEE RID: 3566
		private bool ᜉ;

		// Token: 0x04000DEF RID: 3567
		private DbConnection ᜊ;

		// Token: 0x04000DF0 RID: 3568
		private DataSet ᜋ;

		// Token: 0x04000DF1 RID: 3569
		private Dictionary<string, IRowsEnumerator> ᜌ;

		// Token: 0x04000DF2 RID: 3570
		private Regex ᜍ;

		// Token: 0x04000DF3 RID: 3571
		private Stack<MailMerge.ᜁ> ᜎ;

		// Token: 0x04000DF4 RID: 3572
		private List<DictionaryEntry> ᜏ;

		// Token: 0x04000DF5 RID: 3573
		private bool ᜐ;

		// Token: 0x04000DF6 RID: 3574
		private Dictionary<string, string> ᜑ;

		// Token: 0x04000DF7 RID: 3575
		private bool \u1712;

		// Token: 0x04000DF8 RID: 3576
		private DataSet \u1713;

		// Token: 0x04000DF9 RID: 3577
		private MailMergeDataSet \u1714;

		// Token: 0x04000DFA RID: 3578
		private List<DictionaryEntry> \u1715;

		// Token: 0x04000DFB RID: 3579
		private MailMergeDataSet \u1716;

		// Token: 0x04000DFC RID: 3580
		private int \u1717;

		// Token: 0x04000DFD RID: 3581
		private Dictionary<string, bool> \u1718;

		// Token: 0x04000DFE RID: 3582
		private MergeFieldEventHandler \u1719;

		// Token: 0x04000DFF RID: 3583
		private MergeImageFieldEventHandler \u171A;

		// Token: 0x04000E00 RID: 3584
		private MergeGroupEventHandler \u171B;

		// Token: 0x02000103 RID: 259
		internal class ᜁ
		{
			// Token: 0x06000739 RID: 1849 RVA: 0x000548F8 File Offset: 0x000538F8
			internal TextBodySelection ᜄ()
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
				return this.ᜀ;
			}

			// Token: 0x0600073A RID: 1850 RVA: 0x0005493C File Offset: 0x0005393C
			internal MailMerge.ᜀ ᜅ()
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
				return this.ᜁ;
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x00054980 File Offset: 0x00053980
			internal MergeField ᜂ()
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
				return this.ᜄ;
			}

			// Token: 0x0600073C RID: 1852 RVA: 0x000549C4 File Offset: 0x000539C4
			internal MergeField ᜆ()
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
				return this.ᜅ;
			}

			// Token: 0x0600073D RID: 1853 RVA: 0x00054A08 File Offset: 0x00053A08
			internal void ᜂ(MergeField A_0)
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
				this.ᜅ = A_0;
			}

			// Token: 0x0600073E RID: 1854 RVA: 0x00054A4C File Offset: 0x00053A4C
			internal int ᜃ()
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

			// Token: 0x0600073F RID: 1855 RVA: 0x00054A90 File Offset: 0x00053A90
			internal void ᜀ(int A_0)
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
				this.ᜆ = A_0;
			}

			// Token: 0x06000740 RID: 1856 RVA: 0x00054AD4 File Offset: 0x00053AD4
			internal bool ᜇ()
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
				return this.ᜅ != null;
			}

			// Token: 0x06000741 RID: 1857 RVA: 0x00054B1C File Offset: 0x00053B1C
			internal string ᜈ()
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
				return this.ᜌ;
			}

			// Token: 0x06000742 RID: 1858 RVA: 0x00054B60 File Offset: 0x00053B60
			internal int ᜁ()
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
				return this.ᜏ;
			}

			// Token: 0x06000743 RID: 1859 RVA: 0x00054BA4 File Offset: 0x00053BA4
			internal ᜁ(MailMerge.ᜁ.ᜀ A_0)
			{
				this.ᜍ = (MailMerge.ᜁ.ᜀ)Delegate.Combine(this.ᜍ, A_0);
			}

			// Token: 0x06000744 RID: 1860 RVA: 0x00054BF8 File Offset: 0x00053BF8
			private void ᜀ(IRowsEnumerator A_0)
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
				this.ᜀ = null;
				this.ᜁ = null;
				this.ᜄ = null;
				this.ᜅ = null;
				this.ᜆ = 0;
				this.ᜇ = -1;
				this.ᜈ = -1;
				this.ᜉ = -1;
				this.ᜊ = -1;
				this.ᜏ = -1;
				this.ᜎ = A_0;
				this.ᜌ = this.ᜎ.TableName;
			}

			// Token: 0x06000745 RID: 1861 RVA: 0x00054C94 File Offset: 0x00053C94
			private void ᜀ(ICompositeObject A_0)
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
				Stack<string> stack = new Stack<string>();
				this.ᜀ(A_0, stack);
			}

			// Token: 0x06000746 RID: 1862 RVA: 0x00054CE0 File Offset: 0x00053CE0
			private void ᜀ(ICompositeObject A_0, Stack<string> A_1)
			{
				switch (0)
				{
				default:
				{
					if (true)
					{
					}
					IEnumerator enumerator = A_0.ChildObjects.GetEnumerator();
					try
					{
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								A_1.Pop();
								num = 8;
								continue;
							case 1:
							{
								MergeField mergeField;
								mergeField.Domain = A_1.Peek();
								num = 10;
								continue;
							}
							case 2:
							{
								IDocumentObject documentObject;
								if (documentObject is ICompositeObject)
								{
									num = 15;
									continue;
								}
								num = 17;
								continue;
							}
							case 3:
							{
								if (!enumerator.MoveNext())
								{
									num = 9;
									continue;
								}
								IDocumentObject documentObject = (IDocumentObject)enumerator.Current;
								num = 2;
								continue;
							}
							case 4:
							{
								string fieldName;
								if (fieldName == A_1.Peek())
								{
									num = 0;
									continue;
								}
								break;
							}
							case 5:
							{
								MergeField mergeField;
								if (MailMerge.ᜂ(mergeField))
								{
									num = 7;
									continue;
								}
								num = 16;
								continue;
							}
							case 7:
							{
								MergeField mergeField;
								A_1.Push(mergeField.FieldName);
								mergeField.Domain = mergeField.FieldName;
								num = 14;
								continue;
							}
							case 9:
								num = 18;
								continue;
							case 11:
							{
								IDocumentObject documentObject;
								MergeField mergeField = documentObject as MergeField;
								num = 5;
								continue;
							}
							case 13:
							{
								MergeField mergeField;
								string fieldName = mergeField.FieldName;
								mergeField.Domain = fieldName;
								num = 4;
								continue;
							}
							case 15:
							{
								IDocumentObject documentObject;
								this.ᜀ(documentObject as ICompositeObject, A_1);
								num = 12;
								continue;
							}
							case 16:
							{
								MergeField mergeField;
								if (MailMerge.ᜁ(mergeField))
								{
									num = 13;
									continue;
								}
								num = 19;
								continue;
							}
							case 17:
							{
								IDocumentObject documentObject;
								if (documentObject is MergeField)
								{
									num = 11;
									continue;
								}
								break;
							}
							case 18:
								goto IL_0238;
							case 19:
								if (A_1.Count > 0)
								{
									num = 1;
									continue;
								}
								break;
							}
							IL_00F4:
							num = 3;
							continue;
							goto IL_00F4;
						}
						IL_0238:;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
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
										if (disposable == null)
										{
											goto IL_029D;
										}
										break;
									}
									num = 2;
									continue;
								case 1:
									goto IL_029B;
								case 2:
									disposable.Dispose();
									num = 1;
									continue;
								}
								break;
							}
						}
						IL_029B:
						IL_029D:;
					}
					return;
				}
				}
			}

			// Token: 0x06000747 RID: 1863 RVA: 0x00054FB4 File Offset: 0x00053FB4
			internal void ᜀ(Body A_0, IRowsEnumerator A_1)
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
				this.ᜀ(A_0);
				this.ᜀ(A_1);
				this.ᜃ = A_0;
				this.ᜂ = A_0;
				this.ᜀ(this.ᜃ.Items);
			}

			// Token: 0x06000748 RID: 1864 RVA: 0x00055020 File Offset: 0x00054020
			internal void ᜀ(Table A_0, int A_1, int A_2, IRowsEnumerator A_3)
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
				this.ᜀ(A_3);
				this.ᜀ(A_0, A_1, A_2);
			}

			// Token: 0x06000749 RID: 1865 RVA: 0x0005506C File Offset: 0x0005406C
			private void ᜀ(BodyRegionCollection A_0)
			{
				switch (0)
				{
				default:
					for (;;)
					{
						int num = 0;
						int num2 = A_0.Count;
						int num3 = 36;
						for (;;)
						{
							int num4;
							Paragraph paragraph;
							switch (num3)
							{
							case 0:
							{
								ParagraphBase paragraphBase;
								if (paragraphBase is BookmarkEnd)
								{
									num3 = 4;
									continue;
								}
								this.ᜈ = num4;
								num3 = 5;
								continue;
							}
							case 1:
								goto IL_024B;
							case 2:
								goto IL_0466;
							case 3:
								goto IL_04A7;
							case 4:
								goto IL_01FB;
							case 5:
							{
								ParagraphBase paragraphBase;
								if (paragraphBase is TextBox)
								{
									num3 = 14;
									continue;
								}
								this.ᜀ(paragraphBase);
								num3 = 39;
								continue;
							}
							case 6:
								num3 = 35;
								continue;
							case 7:
								goto IL_01DD;
							case 8:
								if (this.ᜁ.ᜁ == this.ᜁ.ᜂ)
								{
									num3 = 9;
									continue;
								}
								goto IL_04A7;
							case 9:
								num2 = A_0.Count;
								num3 = 20;
								continue;
							case 10:
								return;
							case 11:
							{
								BodyRegion bodyRegion;
								if ((bodyRegion as spr\u1AE7).ᜆ() != null)
								{
									num3 = 6;
									continue;
								}
								goto IL_04A7;
							}
							case 12:
								goto IL_04A7;
							case 13:
								if (this.ᜇ())
								{
									num3 = 38;
									continue;
								}
								goto IL_0466;
							case 14:
							{
								this.ᜆ = 0;
								ParagraphBase paragraphBase;
								this.ᜀ((paragraphBase as TextBox).Body.Items);
								this.ᜆ = num;
								num3 = 28;
								continue;
							}
							case 15:
							{
								BodyRegion bodyRegion;
								this.ᜀ((bodyRegion as spr\u1AE7).ᜆ().ᜂ().Items);
								num3 = 12;
								continue;
							}
							case 16:
								num3 = 17;
								continue;
							case 17:
							{
								BodyRegion bodyRegion;
								if ((bodyRegion as spr\u1AE7).ᜆ().ᜂ().Items != null)
								{
									num3 = 15;
									continue;
								}
								goto IL_04A7;
							}
							case 18:
							{
								DocumentObjectType documentObjectType;
								if (documentObjectType != DocumentObjectType.Table)
								{
									num3 = 24;
									continue;
								}
								BodyRegion bodyRegion;
								Table table = (Table)bodyRegion;
								this.ᜀ(table, 0, table.Rows.Count - 1);
								num3 = 19;
								continue;
							}
							case 19:
								goto IL_04A7;
							case 20:
								goto IL_04A7;
							case 21:
								num = this.ᜀ.ItemEndIndex;
								num3 = 40;
								continue;
							case 22:
								num4 = this.ᜀ.ParagraphItemEndIndex;
								num3 = 7;
								continue;
							case 23:
								num3 = 0;
								continue;
							case 24:
								num3 = 33;
								continue;
							case 25:
							{
								if (num >= num2)
								{
									num3 = 10;
									continue;
								}
								BodyRegion bodyRegion = A_0[num];
								this.ᜆ = num;
								DocumentObjectType documentObjectType = bodyRegion.DocumentObjectType;
								num3 = 37;
								continue;
							}
							case 26:
								goto IL_01A8;
							case 27:
								num3 = 3;
								continue;
							case 28:
								goto IL_026F;
							case 29:
								goto IL_0478;
							case 30:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0478;
								default:
									if (false)
									{
									}
									num3 = 18;
									continue;
								}
								break;
							case 31:
								goto IL_0466;
							case 32:
							{
								if (num4 >= paragraph.Items.Count)
								{
									num3 = 27;
									continue;
								}
								ParagraphBase paragraphBase = paragraph.Items[num4];
								num3 = 34;
								continue;
							}
							case 33:
								goto IL_04A2;
							case 34:
							{
								ParagraphBase paragraphBase;
								if (!(paragraphBase is BookmarkStart))
								{
									num3 = 23;
									continue;
								}
								goto IL_01FB;
							}
							case 35:
							{
								BodyRegion bodyRegion;
								if ((bodyRegion as spr\u1AE7).ᜆ().ᜂ() != null)
								{
									num3 = 16;
									continue;
								}
								goto IL_04A7;
							}
							case 36:
								if (true)
								{
								}
								goto IL_024B;
							case 37:
							{
								DocumentObjectType documentObjectType;
								switch (documentObjectType)
								{
								case DocumentObjectType.Paragraph:
								{
									BodyRegion bodyRegion;
									paragraph = (Paragraph)bodyRegion;
									num4 = 0;
									num3 = 26;
									continue;
								}
								case DocumentObjectType.StructureDocumentTag:
									num3 = 11;
									continue;
								default:
									num3 = 30;
									continue;
								}
								break;
							}
							case 38:
								num3 = 41;
								continue;
							case 39:
								goto IL_026F;
							case 40:
								if (this.ᜀ.ItemStartIndex == this.ᜀ.ItemEndIndex)
								{
									num3 = 22;
									continue;
								}
								goto IL_01DD;
							case 41:
								if (this.ᜀ != null)
								{
									num3 = 21;
									continue;
								}
								num3 = 8;
								continue;
							}
							break;
							IL_01A8:
							num3 = 32;
							continue;
							IL_0478:
							goto IL_01A8;
							IL_01DD:
							num2 = A_0.Count;
							this.ᜀ();
							num3 = 31;
							continue;
							IL_01FB:
							paragraph.Items.RemoveAt(num4);
							num4--;
							num3 = 2;
							continue;
							IL_024B:
							num3 = 25;
							continue;
							IL_026F:
							num3 = 13;
							continue;
							IL_0466:
							num4++;
							num3 = 29;
							continue;
							IL_04A7:
							num++;
							num3 = 1;
						}
					}
					return;
					IL_04A2:
					throw new Exception();
				}
			}

			// Token: 0x0600074A RID: 1866 RVA: 0x000555BC File Offset: 0x000545BC
			private void ᜀ(Table A_0, int A_1, int A_2)
			{
				switch (0)
				{
				default:
				{
					int num;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_0081:
						int count;
						if (num >= count)
						{
							num2 = 4;
						}
						else
						{
							TableRow tableRow;
							TableCell tableCell = tableRow.Cells[num];
							this.ᜀ(tableCell.Items);
							num2 = 3;
						}
						break;
					}
					default:
						if (false)
						{
						}
						goto IL_005F;
					}
					int count2;
					int num3;
					for (;;)
					{
						IL_002C:
						switch (num2)
						{
						case 0:
							goto IL_0078;
						case 1:
							A_2 += A_0.Rows.Count - count2;
							num3 = this.ᜁ.ᜁ;
							this.ᜀ();
							num2 = 6;
							continue;
						case 2:
							return;
						case 3:
							if (this.ᜇ())
							{
								num2 = 1;
								continue;
							}
							num++;
							num2 = 0;
							continue;
						case 4:
							goto IL_013F;
						case 5:
						{
							if (num3 > A_2)
							{
								num2 = 2;
								continue;
							}
							TableRow tableRow = A_0.Rows[num3];
							this.ᜊ = num3;
							num = 0;
							int count = tableRow.Cells.Count;
							num2 = 9;
							continue;
						}
						case 6:
							goto IL_013F;
						case 7:
							goto IL_0081;
						case 8:
							goto IL_00E0;
						case 9:
							goto IL_0078;
						case 10:
							goto IL_00E0;
						}
						goto IL_005F;
						IL_0078:
						num2 = 7;
						continue;
						IL_00E0:
						num2 = 5;
						continue;
						IL_013F:
						if (true)
						{
						}
						num3++;
						num2 = 8;
					}
					return;
					IL_005F:
					count2 = A_0.Rows.Count;
					num3 = A_1;
					num2 = 10;
					goto IL_002C;
				}
				}
			}

			// Token: 0x0600074B RID: 1867 RVA: 0x00055754 File Offset: 0x00054754
			private void ᜀ()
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
				this.ᜀ = null;
				this.ᜁ = null;
				this.ᜄ = null;
				this.ᜅ = null;
			}

			// Token: 0x0600074C RID: 1868 RVA: 0x000557AC File Offset: 0x000547AC
			private void ᜀ(ParagraphBase A_0)
			{
				int num = 4;
				MergeField mergeField;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							if (MailMerge.ᜂ(mergeField))
							{
								num = 8;
								continue;
							}
							goto IL_0166;
						case 1:
							goto IL_00BD;
						case 2:
							if (mergeField.FieldName == this.ᜌ)
							{
								num = 3;
								continue;
							}
							goto IL_0166;
						case 3:
							num = 9;
							continue;
						case 5:
							this.ᜀ(mergeField);
							num = 6;
							continue;
						case 6:
							if (this.ᜍ != null)
							{
								num = 11;
								continue;
							}
							goto IL_0166;
						case 7:
							if (MailMerge.ᜁ(mergeField))
							{
								num = 5;
								continue;
							}
							goto IL_0166;
						case 8:
							goto IL_0161;
						case 9:
							if (this.ᜄ == null)
							{
								num = 1;
								continue;
							}
							num = 7;
							continue;
						case 10:
							goto IL_00DB;
						case 11:
							this.ᜍ(this.ᜎ);
							num = 10;
							continue;
						case 12:
							mergeField = A_0 as MergeField;
							num = 2;
							continue;
						}
						if (A_0.DocumentObjectType == DocumentObjectType.MergeField)
						{
							num = 12;
							continue;
						}
						goto IL_0166;
					}
					IL_00BD:
					num = 0;
				}
				IL_00DB:
				goto IL_0166;
				IL_0161:
				this.ᜁ(mergeField);
				return;
				IL_0166:
				if (true)
				{
				}
			}

			// Token: 0x0600074D RID: 1869 RVA: 0x00055928 File Offset: 0x00054928
			private void ᜁ(MergeField A_0)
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
				this.ᜄ = A_0;
				this.ᜂ = A_0.OwnerParagraph.OwnerTextBody;
				this.ᜇ = this.ᜆ;
				this.ᜉ = this.ᜈ;
				this.ᜋ = this.ᜊ;
			}

			// Token: 0x0600074E RID: 1870 RVA: 0x000559A0 File Offset: 0x000549A0
			private void ᜀ(MergeField A_0)
			{
				Body ownerTextBody;
				for (;;)
				{
					this.ᜅ = A_0;
					ownerTextBody = A_0.OwnerParagraph.OwnerTextBody;
					this.ᜏ = this.ᜆ - this.ᜇ + 1;
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 2;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0058;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num = 6;
								continue;
							}
							break;
						case 2:
							if (this.ᜂ.DocumentObjectType == DocumentObjectType.TableCell)
							{
								num = 1;
								continue;
							}
							goto IL_0189;
						case 3:
							if (ownerTextBody.DocumentObjectType == DocumentObjectType.TableCell)
							{
								num = 0;
								continue;
							}
							goto IL_0189;
						case 4:
							goto IL_00AE;
						case 5:
							goto IL_0058;
						case 6:
							if ((this.ᜂ.Owner as TableRow).OwnerTable == (ownerTextBody.Owner as TableRow).OwnerTable)
							{
								num = 4;
								continue;
							}
							goto IL_0189;
						case 7:
							goto IL_006C;
						}
						break;
						IL_0058:
						if (ownerTextBody == this.ᜂ)
						{
							num = 7;
						}
						else
						{
							num = 3;
						}
					}
				}
				IL_006C:
				this.ᜀ = new TextBodySelection(ownerTextBody, this.ᜇ, this.ᜆ, this.ᜉ, this.ᜈ);
				return;
				IL_00AE:
				this.ᜀ(ownerTextBody as TableCell);
				this.ᜁ = new MailMerge.ᜀ(ownerTextBody.Owner.Owner as Table, this.ᜋ, this.ᜊ);
				return;
				IL_0189:
				throw new MailMergeException();
			}

			// Token: 0x0600074F RID: 1871 RVA: 0x00055B3C File Offset: 0x00054B3C
			private void ᜀ(TableCell A_0)
			{
				switch (0)
				{
				default:
					for (;;)
					{
						TableRow tableRow = A_0.OwnerRow;
						bool flag = false;
						IEnumerator enumerator = tableRow.Cells.GetEnumerator();
						int num = 5;
						for (;;)
						{
							switch (num)
							{
							case 0:
								return;
							case 1:
								goto IL_0167;
							case 2:
								goto IL_0281;
							case 3:
								if (!flag)
								{
									if (true)
									{
									}
									num = 0;
									continue;
								}
								goto IL_0281;
							case 4:
								try
								{
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 1:
										{
											IEnumerator enumerator2;
											if (!enumerator2.MoveNext())
											{
												num = 3;
												continue;
											}
											TableCell tableCell = (TableCell)enumerator2.Current;
											num = 6;
											continue;
										}
										case 2:
											flag = true;
											num = 5;
											continue;
										case 3:
											goto IL_010D;
										case 4:
											goto IL_0119;
										case 5:
											goto IL_010D;
										case 6:
											if (A_0.CellFormat.VerticalMerge != CellMerge.None)
											{
												num = 2;
												continue;
											}
											break;
										}
										IL_00B5:
										num = 1;
										continue;
										goto IL_00B5;
										IL_010D:
										num = 4;
									}
									IL_0119:
									goto IL_005E;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator2;
										IDisposable disposable = enumerator2 as IDisposable;
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 0:
												if (disposable != null)
												{
													num = 2;
													continue;
												}
												goto IL_0166;
											case 1:
												goto IL_0164;
											case 2:
												disposable.Dispose();
												num = 1;
												continue;
											}
											break;
										}
									}
									IL_0164:
									IL_0166:;
								}
								goto IL_0167;
								IL_005E:
								num = 8;
								continue;
							case 5:
								try
								{
									num = 5;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_023A;
										case 1:
											if (A_0.CellFormat.VerticalMerge != CellMerge.None)
											{
												switch ((1 == 1) ? 1 : 0)
												{
												case 0:
												case 2:
													break;
												default:
													if (false)
													{
													}
													num = 6;
													continue;
												}
											}
											break;
										case 2:
											goto IL_022E;
										case 3:
										{
											if (!enumerator.MoveNext())
											{
												num = 4;
												continue;
											}
											TableCell tableCell2 = (TableCell)enumerator.Current;
											num = 1;
											continue;
										}
										case 4:
											goto IL_022E;
										case 6:
											flag = true;
											num = 2;
											continue;
										}
										IL_020C:
										num = 3;
										continue;
										goto IL_020C;
										IL_022E:
										num = 0;
									}
									IL_023A:
									goto IL_02A4;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable2 = enumerator as IDisposable;
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 0:
												if (disposable2 != null)
												{
													num = 1;
													continue;
												}
												goto IL_0280;
											case 1:
												disposable2.Dispose();
												num = 2;
												continue;
											case 2:
												goto IL_027E;
											}
											break;
										}
									}
									IL_027E:
									IL_0280:;
								}
								goto IL_0281;
								IL_02A4:
								num = 3;
								continue;
							case 6:
							{
								if (tableRow.NextSibling == null)
								{
									num = 7;
									continue;
								}
								tableRow = tableRow.NextSibling as TableRow;
								flag = false;
								IEnumerator enumerator2 = tableRow.Cells.GetEnumerator();
								num = 4;
								continue;
							}
							case 7:
								goto IL_02A1;
							case 8:
								if (flag)
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
							IL_0167:
							this.ᜊ++;
							num = 2;
							continue;
							IL_0281:
							num = 6;
						}
					}
					IL_02A1:
					return;
				}
			}

			// Token: 0x04000E01 RID: 3585
			private TextBodySelection ᜀ;

			// Token: 0x04000E02 RID: 3586
			private MailMerge.ᜀ ᜁ;

			// Token: 0x04000E03 RID: 3587
			private Body ᜂ;

			// Token: 0x04000E04 RID: 3588
			private Body ᜃ;

			// Token: 0x04000E05 RID: 3589
			private MergeField ᜄ;

			// Token: 0x04000E06 RID: 3590
			private MergeField ᜅ;

			// Token: 0x04000E07 RID: 3591
			private int ᜆ;

			// Token: 0x04000E08 RID: 3592
			private int ᜇ = -1;

			// Token: 0x04000E09 RID: 3593
			private int ᜈ = -1;

			// Token: 0x04000E0A RID: 3594
			private int ᜉ = -1;

			// Token: 0x04000E0B RID: 3595
			private int ᜊ = -1;

			// Token: 0x04000E0C RID: 3596
			private int ᜋ = -1;

			// Token: 0x04000E0D RID: 3597
			private string ᜌ;

			// Token: 0x04000E0E RID: 3598
			private MailMerge.ᜁ.ᜀ ᜍ;

			// Token: 0x04000E0F RID: 3599
			private IRowsEnumerator ᜎ;

			// Token: 0x04000E10 RID: 3600
			private int ᜏ = -1;

			// Token: 0x02000104 RID: 260
			// (Invoke) Token: 0x06000751 RID: 1873
			internal delegate void ᜀ(IRowsEnumerator A_0);
		}

		// Token: 0x02000105 RID: 261
		internal class ᜀ
		{
			// Token: 0x06000754 RID: 1876 RVA: 0x00055E5C File Offset: 0x00054E5C
			internal ᜀ(Table A_0, int A_1, int A_2)
			{
				this.ᜀ = A_0;
				this.ᜁ = A_1;
				this.ᜂ = A_2;
				this.ᜀ();
			}

			// Token: 0x06000755 RID: 1877 RVA: 0x00055E8C File Offset: 0x00054E8C
			private void ᜀ()
			{
				int num = 11;
				int num2 = 3;
				for (;;)
				{
					IL_0013:
					switch (num2)
					{
					case 0:
						goto IL_00A1;
					case 1:
						num2 = 5;
						continue;
					case 2:
						goto IL_00F2;
					case 4:
						if (this.ᜂ >= 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_00F4;
					case 5:
						if (this.ᜁ >= this.ᜀ.Rows.Count)
						{
							num2 = 2;
							continue;
						}
						num2 = 4;
						continue;
					case 6:
						while (this.ᜂ >= this.ᜀ.Rows.Count)
						{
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
								goto IL_0013;
							}
						}
						return;
					case 7:
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					if (this.ᜁ < 0)
					{
						goto IL_0108;
					}
					num2 = 1;
				}
				IL_00A1:
				goto IL_00F4;
				IL_00F2:
				goto IL_0108;
				IL_00F4:
				throw new ArgumentOutOfRangeException(ClipboardData.b("㑰ᵲᅴ╶ᙸ౺㑼ᅾ\ue580\ue682ﶄ", num));
				IL_0108:
				throw new ArgumentOutOfRangeException(ClipboardData.b("≰ݲᑴն൸⥺ቼࡾ좀\ued82\ue184\ue286\uf188", num));
			}

			// Token: 0x04000E11 RID: 3601
			internal Table ᜀ;

			// Token: 0x04000E12 RID: 3602
			internal int ᜁ;

			// Token: 0x04000E13 RID: 3603
			internal int ᜂ;
		}
	}
}

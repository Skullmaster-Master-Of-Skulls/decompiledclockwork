using System;
using Spire.Doc.Interface;

namespace Spire.Doc.Reporting
{
	// Token: 0x02000100 RID: 256
	public class MergeGroupEventArgs : EventArgs
	{
		/// <summary>
		/// Gets the document.
		/// </summary>
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x00049B70 File Offset: 0x00048B70
		public IDocument Document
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
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets the Table Name
		/// </summary>
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00049BB4 File Offset: 0x00048BB4
		public string TableName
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets the Row Index.
		/// </summary>
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00049BF8 File Offset: 0x00048BF8
		public int RowIndex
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
				return this.ᜁ;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00049C3C File Offset: 0x00048C3C
		public GroupEventType EventType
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Represents data during the MergeGroup event.
		/// </summary>
		/// <param name="doc">Document Ojbect</param>
		/// <param name="tableName">Table Name</param>
		/// <param name="rowIndex">Row Index</param>
		/// <param name="eventType">Event Type</param>
		// Token: 0x060006CE RID: 1742 RVA: 0x00049C80 File Offset: 0x00048C80
		public MergeGroupEventArgs(IDocument doc, string tableName, int rowIndex, GroupEventType eventType)
		{
			this.ᜀ = doc;
			this.ᜁ = rowIndex;
			this.ᜂ = tableName;
			this.ᜃ = eventType;
		}

		// Token: 0x04000DDB RID: 3547
		private IDocument ᜀ;

		// Token: 0x04000DDC RID: 3548
		private bool[] \u25D9\u009B\u00A5\u0085;

		// Token: 0x04000DDD RID: 3549
		private float[] \u2593\u0087\u00B0\u0097;

		// Token: 0x04000DDE RID: 3550
		private string[] \u25D9ª\u00B0\u0083;

		// Token: 0x04000DDF RID: 3551
		private string \u2460\u009C\u00AF\u009A;

		// Token: 0x04000DE0 RID: 3552
		private int ᜁ;

		// Token: 0x04000DE1 RID: 3553
		private long[] \u2609\u00A3\u007F\u0096;

		// Token: 0x04000DE2 RID: 3554
		private bool \u25D8\u009C\u00AE\u0091;

		// Token: 0x04000DE3 RID: 3555
		private string ᜂ;

		// Token: 0x04000DE4 RID: 3556
		private GroupEventType ᜃ;
	}
}

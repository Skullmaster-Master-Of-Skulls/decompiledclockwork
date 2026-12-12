using System;
using System.Collections.Generic;

namespace Hangfire.Dashboard
{
	// Token: 0x020000C8 RID: 200
	public class Pager
	{
		// Token: 0x0600052C RID: 1324 RVA: 0x0000E5A8 File Offset: 0x0000C7A8
		public Pager(int from, int perPage, long total)
		{
			this.FromRecord = ((from >= 0) ? from : 0);
			this.RecordsPerPage = ((perPage > 0) ? perPage : 10);
			this.TotalRecordCount = total;
			this.CurrentPage = this.FromRecord / this.RecordsPerPage + 1;
			this.TotalPageCount = (int)Math.Ceiling((double)this.TotalRecordCount / (double)this.RecordsPerPage);
			this.PagerItems = this.GenerateItems();
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0000E63C File Offset: 0x0000C83C
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0000E644 File Offset: 0x0000C844
		public string BasePageUrl { get; set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0000E650 File Offset: 0x0000C850
		public int FromRecord { get; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000E658 File Offset: 0x0000C858
		public int RecordsPerPage { get; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0000E660 File Offset: 0x0000C860
		public int CurrentPage { get; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000E668 File Offset: 0x0000C868
		public int TotalPageCount { get; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0000E670 File Offset: 0x0000C870
		public long TotalRecordCount { get; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0000E678 File Offset: 0x0000C878
		internal ICollection<Pager.Item> PagerItems { get; }

		// Token: 0x06000535 RID: 1333 RVA: 0x0000E680 File Offset: 0x0000C880
		public string PageUrl(int page)
		{
			if (page < 1 || page > this.TotalPageCount)
			{
				return "#";
			}
			return string.Concat(new object[]
			{
				this.BasePageUrl,
				"?from=",
				(page - 1) * this.RecordsPerPage,
				"&count=",
				this.RecordsPerPage
			});
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0000E6F0 File Offset: 0x0000C8F0
		public string RecordsPerPageUrl(int perPage)
		{
			if (perPage <= 0)
			{
				return "#";
			}
			return this.BasePageUrl + "?from=0&count=" + perPage;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0000E718 File Offset: 0x0000C918
		private ICollection<Pager.Item> GenerateItems()
		{
			this._startPageIndex = this.CurrentPage - 3;
			if (this._startPageIndex + 7 > this.TotalPageCount)
			{
				this._startPageIndex = this.TotalPageCount + 1 - 7;
			}
			if (this._startPageIndex < 1)
			{
				this._startPageIndex = 1;
			}
			this._endPageIndex = this._startPageIndex + 7 - 1;
			if (this._endPageIndex > this.TotalPageCount)
			{
				this._endPageIndex = this.TotalPageCount;
			}
			List<Pager.Item> list = new List<Pager.Item>();
			if (this.TotalPageCount == 0)
			{
				return list;
			}
			this.AddPrevious(list);
			if (this._startPageIndex > 1)
			{
				list.Add(new Pager.Item(1, false, Pager.ItemType.Page));
			}
			this.AddMoreBefore(list);
			this.AddPageNumbers(list);
			this.AddMoreAfter(list);
			if (this._endPageIndex < this.TotalPageCount)
			{
				list.Add(new Pager.Item(this.TotalPageCount, false, Pager.ItemType.Page));
			}
			this.AddNext(list);
			return list;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0000E810 File Offset: 0x0000CA10
		private void AddPrevious(ICollection<Pager.Item> results)
		{
			Pager.Item item = new Pager.Item(this.CurrentPage - 1, this.CurrentPage == 1, Pager.ItemType.PrevPage);
			results.Add(item);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0000E840 File Offset: 0x0000CA40
		private void AddMoreBefore(ICollection<Pager.Item> results)
		{
			if (this._startPageIndex > 2)
			{
				int num = this._startPageIndex - 1;
				if (num < 1)
				{
					num = 1;
				}
				Pager.Item item = new Pager.Item(num, false, Pager.ItemType.MorePage);
				results.Add(item);
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0000E880 File Offset: 0x0000CA80
		private void AddMoreAfter(ICollection<Pager.Item> results)
		{
			if (this._endPageIndex < this.TotalPageCount - 1)
			{
				int num = this._startPageIndex + 7;
				if (num > this.TotalPageCount)
				{
					num = this.TotalPageCount;
				}
				Pager.Item item = new Pager.Item(num, false, Pager.ItemType.MorePage);
				results.Add(item);
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
		private void AddPageNumbers(ICollection<Pager.Item> results)
		{
			for (int i = this._startPageIndex; i <= this._endPageIndex; i++)
			{
				Pager.Item item = new Pager.Item(i, false, Pager.ItemType.Page);
				results.Add(item);
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0000E90C File Offset: 0x0000CB0C
		private void AddNext(ICollection<Pager.Item> results)
		{
			Pager.Item item = new Pager.Item(this.CurrentPage + 1, this.CurrentPage >= this.TotalPageCount, Pager.ItemType.NextPage);
			results.Add(item);
		}

		// Token: 0x040001C6 RID: 454
		private const int PageItemsCount = 7;

		// Token: 0x040001C7 RID: 455
		private const int DefaultRecordsPerPage = 10;

		// Token: 0x040001C8 RID: 456
		private int _startPageIndex = 1;

		// Token: 0x040001C9 RID: 457
		private int _endPageIndex = 1;

		// Token: 0x020001C1 RID: 449
		internal class Item
		{
			// Token: 0x06000C0C RID: 3084 RVA: 0x00025050 File Offset: 0x00023250
			public Item(int pageIndex, bool disabled, Pager.ItemType type)
			{
				this.PageIndex = pageIndex;
				this.Disabled = disabled;
				this.Type = type;
			}

			// Token: 0x17000341 RID: 833
			// (get) Token: 0x06000C0D RID: 3085 RVA: 0x00025070 File Offset: 0x00023270
			public int PageIndex { get; }

			// Token: 0x17000342 RID: 834
			// (get) Token: 0x06000C0E RID: 3086 RVA: 0x00025078 File Offset: 0x00023278
			public bool Disabled { get; }

			// Token: 0x17000343 RID: 835
			// (get) Token: 0x06000C0F RID: 3087 RVA: 0x00025080 File Offset: 0x00023280
			public Pager.ItemType Type { get; }
		}

		// Token: 0x020001C2 RID: 450
		internal enum ItemType
		{
			// Token: 0x040003D9 RID: 985
			Page,
			// Token: 0x040003DA RID: 986
			PrevPage,
			// Token: 0x040003DB RID: 987
			NextPage,
			// Token: 0x040003DC RID: 988
			MorePage
		}
	}
}

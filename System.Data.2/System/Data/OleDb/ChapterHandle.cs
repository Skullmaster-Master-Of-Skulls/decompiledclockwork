using System;
using System.Data.ProviderBase;
using System.Runtime.CompilerServices;

namespace System.Data.OleDb
{
	// Token: 0x02000287 RID: 647
	internal sealed class ChapterHandle : WrappedIUnknown
	{
		// Token: 0x06002706 RID: 9990 RVA: 0x00108638 File Offset: 0x00107A38
		internal static ChapterHandle CreateChapterHandle(object chapteredRowset, RowBinding binding, int valueOffset)
		{
			if (chapteredRowset == null || IntPtr.Zero == binding.ReadIntPtr(valueOffset))
			{
				return ChapterHandle.DB_NULL_HCHAPTER;
			}
			return new ChapterHandle(chapteredRowset, binding, valueOffset);
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x0010866C File Offset: 0x00107A6C
		internal static ChapterHandle CreateChapterHandle(IntPtr chapter)
		{
			if (IntPtr.Zero == chapter)
			{
				return ChapterHandle.DB_NULL_HCHAPTER;
			}
			return new ChapterHandle(chapter);
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x00108694 File Offset: 0x00107A94
		private ChapterHandle(IntPtr chapter)
			: base(null)
		{
			this._chapterHandle = chapter;
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x001086B0 File Offset: 0x00107AB0
		private ChapterHandle(object chapteredRowset, RowBinding binding, int valueOffset)
			: base(chapteredRowset)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				this._chapterHandle = binding.InterlockedExchangePointer(valueOffset);
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x0600270A RID: 9994 RVA: 0x001086F8 File Offset: 0x00107AF8
		internal IntPtr HChapter
		{
			get
			{
				return this._chapterHandle;
			}
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x0010870C File Offset: 0x00107B0C
		protected override bool ReleaseHandle()
		{
			IntPtr chapterHandle = this._chapterHandle;
			this._chapterHandle = IntPtr.Zero;
			if (IntPtr.Zero != this.handle && IntPtr.Zero != chapterHandle)
			{
				Bid.Trace("<oledb.IChapteredRowset.ReleaseChapter|API|OLEDB> Chapter=%Id\n", chapterHandle);
				OleDbHResult oleDbHResult = NativeOledbWrapper.IChapteredRowsetReleaseChapter(this.handle, chapterHandle);
				Bid.Trace("<oledb.IChapteredRowset.ReleaseChapter|API|OLEDB|RET> %08X{HRESULT}\n", oleDbHResult);
			}
			return base.ReleaseHandle();
		}

		// Token: 0x040019ED RID: 6637
		internal static readonly ChapterHandle DB_NULL_HCHAPTER = new ChapterHandle(IntPtr.Zero);

		// Token: 0x040019EE RID: 6638
		private IntPtr _chapterHandle;
	}
}

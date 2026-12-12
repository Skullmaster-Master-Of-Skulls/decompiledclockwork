using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.Calendar.DayRender" /> event of the <see cref="T:System.Web.UI.WebControls.Calendar" /> control. This class cannot be inherited.</summary>
	// Token: 0x020003D3 RID: 979
	public sealed class DayRenderEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DayRenderEventArgs" /> class using the specified cell and calendar day.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.TableCell" /> that represents a cell in the <see cref="T:System.Web.UI.WebControls.Calendar" />.</param>
		/// <param name="day">A <see cref="T:System.Web.UI.WebControls.CalendarDay" /> that represents the day to render in the <see cref="T:System.Web.UI.WebControls.Calendar" />.</param>
		// Token: 0x06002F30 RID: 12080 RVA: 0x0009A058 File Offset: 0x00098258
		public DayRenderEventArgs(TableCell cell, CalendarDay day)
		{
			this.day = day;
			this.cell = cell;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DayRenderEventArgs" /> class using the specified cell, calendar day, and selection URL.</summary>
		/// <param name="cell">A <see cref="T:System.Web.UI.WebControls.TableCell" /> that represents a cell in the <see cref="T:System.Web.UI.WebControls.Calendar" />.</param>
		/// <param name="day">A <see cref="T:System.Web.UI.WebControls.CalendarDay" /> that represents the day to render in the <see cref="T:System.Web.UI.WebControls.Calendar" />.</param>
		/// <param name="selectUrl">The script used to post the page back to the server when the user selects the date being rendered.</param>
		// Token: 0x06002F31 RID: 12081 RVA: 0x0009A06E File Offset: 0x0009826E
		public DayRenderEventArgs(TableCell cell, CalendarDay day, string selectUrl)
		{
			this.day = day;
			this.cell = cell;
			this.selectUrl = selectUrl;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.TableCell" /> object that represents the cell being rendered in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.TableCell" /> that represents the cell being rendered in the <see cref="T:System.Web.UI.WebControls.Calendar" />.</returns>
		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06002F32 RID: 12082 RVA: 0x0009A08B File Offset: 0x0009828B
		public TableCell Cell
		{
			get
			{
				return this.cell;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.CalendarDay" /> object that represents the day being rendered in the <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.CalendarDay" /> that represents the day being rendered in the <see cref="T:System.Web.UI.WebControls.Calendar" />.</returns>
		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06002F33 RID: 12083 RVA: 0x0009A093 File Offset: 0x00098293
		public CalendarDay Day
		{
			get
			{
				return this.day;
			}
		}

		/// <summary>Gets the script used to post the page back to the server when the date being rendered is selected in a <see cref="T:System.Web.UI.WebControls.Calendar" /> control.</summary>
		/// <returns>The script used to post the page back to the server when the date being rendered is selected.</returns>
		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x0009A09B File Offset: 0x0009829B
		public string SelectUrl
		{
			get
			{
				return this.selectUrl;
			}
		}

		// Token: 0x0400202C RID: 8236
		private CalendarDay day;

		// Token: 0x0400202D RID: 8237
		private TableCell cell;

		// Token: 0x0400202E RID: 8238
		private string selectUrl;
	}
}

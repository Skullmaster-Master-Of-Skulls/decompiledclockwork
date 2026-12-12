using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the style for the pager of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. This class cannot be inherited.</summary>
	// Token: 0x020003C5 RID: 965
	public sealed class DataGridPagerStyle : TableItemStyle
	{
		// Token: 0x06002E76 RID: 11894 RVA: 0x00098027 File Offset: 0x00096227
		internal DataGridPagerStyle(DataGrid owner)
		{
			this.owner = owner;
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06002E77 RID: 11895 RVA: 0x00098038 File Offset: 0x00096238
		internal bool IsPagerOnBottom
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Bottom || position == PagerPosition.TopAndBottom;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06002E78 RID: 11896 RVA: 0x00098058 File Offset: 0x00096258
		internal bool IsPagerOnTop
		{
			get
			{
				PagerPosition position = this.Position;
				return position == PagerPosition.Top || position == PagerPosition.TopAndBottom;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the pager element displays buttons that link to the next and previous page, or numeric buttons that link directly to a page.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.PagerMode" /> values. The default value is <see langword="NextPrev" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.PagerMode" /> values. </exception>
		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06002E79 RID: 11897 RVA: 0x00098076 File Offset: 0x00096276
		// (set) Token: 0x06002E7A RID: 11898 RVA: 0x0009809C File Offset: 0x0009629C
		[WebCategory("Appearance")]
		[DefaultValue(PagerMode.NextPrev)]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataGridPagerStyle_Mode")]
		public PagerMode Mode
		{
			get
			{
				if (base.IsSet(524288))
				{
					return (PagerMode)base.ViewState["Mode"];
				}
				return PagerMode.NextPrev;
			}
			set
			{
				if (value < PagerMode.NextPrev || value > PagerMode.NumericPages)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["Mode"] = value;
				this.SetBit(524288);
				this.owner.OnPagerChanged();
			}
		}

		/// <summary>Gets or sets the text displayed for the next page button.</summary>
		/// <returns>The text to display for the next page button. The default value is <see langword="&quot;&amp;gt;&quot;" />, which is rendered as the greater than sign (&gt;).</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is less than <see langword="1" />.</exception>
		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06002E7B RID: 11899 RVA: 0x000980E8 File Offset: 0x000962E8
		// (set) Token: 0x06002E7C RID: 11900 RVA: 0x00098112 File Offset: 0x00096312
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&gt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_NextPageText")]
		public string NextPageText
		{
			get
			{
				if (base.IsSet(1048576))
				{
					return (string)base.ViewState["NextPageText"];
				}
				return "&gt;";
			}
			set
			{
				base.ViewState["NextPageText"] = value;
				this.SetBit(1048576);
				this.owner.OnPagerChanged();
			}
		}

		/// <summary>Gets or sets the number of numeric buttons to display concurrently in the pager element of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>The number of numeric buttons to display concurrently in the pager element of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is <see langword="10" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than <see langword="1" />.</exception>
		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06002E7D RID: 11901 RVA: 0x0009813B File Offset: 0x0009633B
		// (set) Token: 0x06002E7E RID: 11902 RVA: 0x00098162 File Offset: 0x00096362
		[WebCategory("Behavior")]
		[DefaultValue(10)]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataGridPagerStyle_PageButtonCount")]
		public int PageButtonCount
		{
			get
			{
				if (base.IsSet(4194304))
				{
					return (int)base.ViewState["PageButtonCount"];
				}
				return 10;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["PageButtonCount"] = value;
				this.SetBit(4194304);
				this.owner.OnPagerChanged();
			}
		}

		/// <summary>Gets or sets the position of the pager element in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.PagerPosition" /> values. The default value is <see langword="Bottom" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.PagerPosition" /> values. </exception>
		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06002E7F RID: 11903 RVA: 0x0009819F File Offset: 0x0009639F
		// (set) Token: 0x06002E80 RID: 11904 RVA: 0x000981C8 File Offset: 0x000963C8
		[WebCategory("Layout")]
		[DefaultValue(PagerPosition.Bottom)]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataGridPagerStyle_Position")]
		public PagerPosition Position
		{
			get
			{
				if (base.IsSet(8388608))
				{
					return (PagerPosition)base.ViewState["Position"];
				}
				return PagerPosition.Bottom;
			}
			set
			{
				if (value < PagerPosition.Bottom || value > PagerPosition.TopAndBottom)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.ViewState["Position"] = value;
				this.SetBit(8388608);
				this.owner.OnPagerChanged();
			}
		}

		/// <summary>Gets or sets the text displayed for the previous page button.</summary>
		/// <returns>The text to display for the previous page button. The default value is <see langword="&quot;&amp;lt;&quot;" />, which is rendered as the less than sign (&lt;).</returns>
		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x00098214 File Offset: 0x00096414
		// (set) Token: 0x06002E82 RID: 11906 RVA: 0x0009823E File Offset: 0x0009643E
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("&lt;")]
		[NotifyParentProperty(true)]
		[WebSysDescription("PagerSettings_PreviousPageText")]
		public string PrevPageText
		{
			get
			{
				if (base.IsSet(2097152))
				{
					return (string)base.ViewState["PrevPageText"];
				}
				return "&lt;";
			}
			set
			{
				base.ViewState["PrevPageText"] = value;
				this.SetBit(2097152);
				this.owner.OnPagerChanged();
			}
		}

		/// <summary>Gets or sets a value indicating whether the pager is displayed in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the pager; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06002E83 RID: 11907 RVA: 0x00098267 File Offset: 0x00096467
		// (set) Token: 0x06002E84 RID: 11908 RVA: 0x0009828D File Offset: 0x0009648D
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[NotifyParentProperty(true)]
		[WebSysDescription("DataGridPagerStyle_Visible")]
		public bool Visible
		{
			get
			{
				return !base.IsSet(16777216) || (bool)base.ViewState["PagerVisible"];
			}
			set
			{
				base.ViewState["PagerVisible"] = value;
				this.SetBit(16777216);
				this.owner.OnPagerChanged();
			}
		}

		/// <summary>Copies the style of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object into this instance of the <see cref="T:System.Web.UI.WebControls.DataGridPagerStyle" /> class.</summary>
		/// <param name="s">The <see cref="T:System.Web.UI.WebControls.Style" /> to copy from. </param>
		// Token: 0x06002E85 RID: 11909 RVA: 0x000982BC File Offset: 0x000964BC
		public override void CopyFrom(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				base.CopyFrom(s);
				if (s is DataGridPagerStyle)
				{
					DataGridPagerStyle dataGridPagerStyle = (DataGridPagerStyle)s;
					if (dataGridPagerStyle.IsSet(524288))
					{
						this.Mode = dataGridPagerStyle.Mode;
					}
					if (dataGridPagerStyle.IsSet(1048576))
					{
						this.NextPageText = dataGridPagerStyle.NextPageText;
					}
					if (dataGridPagerStyle.IsSet(2097152))
					{
						this.PrevPageText = dataGridPagerStyle.PrevPageText;
					}
					if (dataGridPagerStyle.IsSet(4194304))
					{
						this.PageButtonCount = dataGridPagerStyle.PageButtonCount;
					}
					if (dataGridPagerStyle.IsSet(8388608))
					{
						this.Position = dataGridPagerStyle.Position;
					}
					if (dataGridPagerStyle.IsSet(16777216))
					{
						this.Visible = dataGridPagerStyle.Visible;
					}
				}
			}
		}

		/// <summary>Merges the style of the specified <see cref="T:System.Web.UI.WebControls.Style" /> object with this instance of the <see cref="T:System.Web.UI.WebControls.DataGridPagerStyle" /> class.</summary>
		/// <param name="s">The <see cref="T:System.Web.UI.WebControls.Style" /> to merge with. </param>
		// Token: 0x06002E86 RID: 11910 RVA: 0x0009838C File Offset: 0x0009658C
		public override void MergeWith(Style s)
		{
			if (s != null && !s.IsEmpty)
			{
				if (this.IsEmpty)
				{
					this.CopyFrom(s);
					return;
				}
				base.MergeWith(s);
				if (s is DataGridPagerStyle)
				{
					DataGridPagerStyle dataGridPagerStyle = (DataGridPagerStyle)s;
					if (dataGridPagerStyle.IsSet(524288) && !base.IsSet(524288))
					{
						this.Mode = dataGridPagerStyle.Mode;
					}
					if (dataGridPagerStyle.IsSet(1048576) && !base.IsSet(1048576))
					{
						this.NextPageText = dataGridPagerStyle.NextPageText;
					}
					if (dataGridPagerStyle.IsSet(2097152) && !base.IsSet(2097152))
					{
						this.PrevPageText = dataGridPagerStyle.PrevPageText;
					}
					if (dataGridPagerStyle.IsSet(4194304) && !base.IsSet(4194304))
					{
						this.PageButtonCount = dataGridPagerStyle.PageButtonCount;
					}
					if (dataGridPagerStyle.IsSet(8388608) && !base.IsSet(8388608))
					{
						this.Position = dataGridPagerStyle.Position;
					}
					if (dataGridPagerStyle.IsSet(16777216) && !base.IsSet(16777216))
					{
						this.Visible = dataGridPagerStyle.Visible;
					}
				}
			}
		}

		/// <summary>Restores the <see cref="T:System.Web.UI.WebControls.DataGridPagerStyle" /> object to its default values.</summary>
		// Token: 0x06002E87 RID: 11911 RVA: 0x000984B8 File Offset: 0x000966B8
		public override void Reset()
		{
			if (base.IsSet(524288))
			{
				base.ViewState.Remove("Mode");
			}
			if (base.IsSet(1048576))
			{
				base.ViewState.Remove("NextPageText");
			}
			if (base.IsSet(2097152))
			{
				base.ViewState.Remove("PrevPageText");
			}
			if (base.IsSet(4194304))
			{
				base.ViewState.Remove("PageButtonCount");
			}
			if (base.IsSet(8388608))
			{
				base.ViewState.Remove("Position");
			}
			if (base.IsSet(16777216))
			{
				base.ViewState.Remove("PagerVisible");
			}
			base.Reset();
		}

		// Token: 0x04001FF0 RID: 8176
		private const int PROP_MODE = 524288;

		// Token: 0x04001FF1 RID: 8177
		private const int PROP_NEXTPAGETEXT = 1048576;

		// Token: 0x04001FF2 RID: 8178
		private const int PROP_PREVPAGETEXT = 2097152;

		// Token: 0x04001FF3 RID: 8179
		private const int PROP_PAGEBUTTONCOUNT = 4194304;

		// Token: 0x04001FF4 RID: 8180
		private const int PROP_POSITION = 8388608;

		// Token: 0x04001FF5 RID: 8181
		private const int PROP_VISIBLE = 16777216;

		// Token: 0x04001FF6 RID: 8182
		private DataGrid owner;
	}
}

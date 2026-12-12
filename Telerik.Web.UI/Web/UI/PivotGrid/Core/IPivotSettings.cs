using System;
using System.Collections;
using System.ComponentModel;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Represents an interface for controlling pivot settings like group descriptions, aggregate descriptions, etc.
	/// </summary>
	// Token: 0x02000C90 RID: 3216
	public interface IPivotSettings : INotifyPropertyChanged, ISupportInitialize
	{
		/// <summary>
		/// An event that notifies some of the
		/// <see cref="P:Telerik.Web.UI.PivotGrid.Core.IPivotSettings.FilterDescriptions" />,
		/// <see cref="P:Telerik.Web.UI.PivotGrid.Core.IPivotSettings.RowGroupDescriptions" />,
		/// <see cref="P:Telerik.Web.UI.PivotGrid.Core.IPivotSettings.ColumnGroupDescriptions" />,
		/// <see cref="P:Telerik.Web.UI.PivotGrid.Core.IPivotSettings.AggregateDescriptions" />,
		/// <see cref="P:Telerik.Web.UI.PivotGrid.Core.IPivotSettings.AggregatesLevel" />
		/// or <see cref="P:Telerik.Web.UI.PivotGrid.Core.IPivotSettings.AggregatesPosition" /> has changed.
		/// Notifications are raised even in <see cref="M:Telerik.Web.UI.PivotGrid.Core.IPivotSettings.BeginEdit" /> scope.
		/// </summary>
		// Token: 0x14000127 RID: 295
		// (add) Token: 0x060078BC RID: 30908
		// (remove) Token: 0x060078BD RID: 30909
		event EventHandler<EventArgs> DescriptionsChanged;

		/// <summary>
		/// Notifies when this or one of the children is changed.
		/// </summary>
		// Token: 0x14000128 RID: 296
		// (add) Token: 0x060078BE RID: 30910
		// (remove) Token: 0x060078BF RID: 30911
		event EventHandler<SettingsChangedEventArgs> SettingsChanged;

		/// <summary>
		/// Gets the pivot filter descriptions list.
		/// </summary>
		// Token: 0x170026F8 RID: 9976
		// (get) Token: 0x060078C0 RID: 30912
		IList FilterDescriptions { get; }

		/// <summary>
		/// Gets the pivot row group descriptions list.
		/// </summary>
		// Token: 0x170026F9 RID: 9977
		// (get) Token: 0x060078C1 RID: 30913
		IList RowGroupDescriptions { get; }

		/// <summary>
		/// Gets the pivot column group descriptions list.
		/// </summary>
		// Token: 0x170026FA RID: 9978
		// (get) Token: 0x060078C2 RID: 30914
		IList ColumnGroupDescriptions { get; }

		/// <summary>
		/// Gets the pivot aggregate descriptions list.
		/// </summary>
		// Token: 0x170026FB RID: 9979
		// (get) Token: 0x060078C3 RID: 30915
		IList AggregateDescriptions { get; }

		/// <summary>
		/// Gets or sets the position where groups for the aggregates should be placed.
		/// </summary>
		// Token: 0x170026FC RID: 9980
		// (get) Token: 0x060078C4 RID: 30916
		// (set) Token: 0x060078C5 RID: 30917
		int AggregatesLevel { get; set; }

		/// <summary>
		/// Gets or sets a value indicating where the aggregate groups should be positioned.
		/// </summary>
		// Token: 0x170026FD RID: 9981
		// (get) Token: 0x060078C6 RID: 30918
		// (set) Token: 0x060078C7 RID: 30919
		PivotAxis AggregatesPosition { get; set; }

		/// <summary>
		/// Enters the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IPivotSettings" /> in a new editing scope.
		/// Use when applying multiple changes to the pivot settings.
		/// <example>
		/// using(pivotSettings.BeginEdit())
		/// {
		///     // Apply multiple changes to pivotSettings here.
		/// }
		/// </example>
		/// </summary>
		/// <returns>An edit scope token that you must <see cref="M:System.IDisposable.Dispose" /> when you are done with the editing.</returns>
		// Token: 0x060078C8 RID: 30920
		IDisposable BeginEdit();
	}
}

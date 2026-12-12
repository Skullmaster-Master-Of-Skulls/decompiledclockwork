using System;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Property of System.Diagnostics.Process to retrieve.
	/// </summary>
	// Token: 0x020000E7 RID: 231
	public enum ProcessInfoProperty
	{
		/// <summary>
		/// Base Priority.
		/// </summary>
		// Token: 0x040001B5 RID: 437
		BasePriority,
		/// <summary>
		/// Exit Code.
		/// </summary>
		// Token: 0x040001B6 RID: 438
		ExitCode,
		/// <summary>
		/// Exit Time.
		/// </summary>
		// Token: 0x040001B7 RID: 439
		ExitTime,
		/// <summary>
		/// Process Handle.
		/// </summary>
		// Token: 0x040001B8 RID: 440
		Handle,
		/// <summary>
		/// Handle Count.
		/// </summary>
		// Token: 0x040001B9 RID: 441
		HandleCount,
		/// <summary>
		/// Whether process has exited.
		/// </summary>
		// Token: 0x040001BA RID: 442
		HasExited,
		/// <summary>
		/// Process ID.
		/// </summary>
		// Token: 0x040001BB RID: 443
		Id,
		/// <summary>
		/// Machine name.
		/// </summary>
		// Token: 0x040001BC RID: 444
		MachineName,
		/// <summary>
		/// Handle of the main window.
		/// </summary>
		// Token: 0x040001BD RID: 445
		MainWindowHandle,
		/// <summary>
		/// Title of the main window.
		/// </summary>
		// Token: 0x040001BE RID: 446
		MainWindowTitle,
		/// <summary>
		/// Maximum Working Set.
		/// </summary>
		// Token: 0x040001BF RID: 447
		MaxWorkingSet,
		/// <summary>
		/// Minimum Working Set.
		/// </summary>
		// Token: 0x040001C0 RID: 448
		MinWorkingSet,
		/// <summary>
		/// Non-paged System Memory Size.
		/// </summary>
		// Token: 0x040001C1 RID: 449
		NonPagedSystemMemorySize,
		/// <summary>
		/// Non-paged System Memory Size (64-bit).
		/// </summary>
		// Token: 0x040001C2 RID: 450
		NonPagedSystemMemorySize64,
		/// <summary>
		/// Paged Memory Size.
		/// </summary>
		// Token: 0x040001C3 RID: 451
		PagedMemorySize,
		/// <summary>
		/// Paged Memory Size (64-bit)..
		/// </summary>
		// Token: 0x040001C4 RID: 452
		PagedMemorySize64,
		/// <summary>
		/// Paged System Memory Size.
		/// </summary>
		// Token: 0x040001C5 RID: 453
		PagedSystemMemorySize,
		/// <summary>
		/// Paged System Memory Size (64-bit).
		/// </summary>
		// Token: 0x040001C6 RID: 454
		PagedSystemMemorySize64,
		/// <summary>
		/// Peak Paged Memory Size.
		/// </summary>
		// Token: 0x040001C7 RID: 455
		PeakPagedMemorySize,
		/// <summary>
		/// Peak Paged Memory Size (64-bit).
		/// </summary>
		// Token: 0x040001C8 RID: 456
		PeakPagedMemorySize64,
		/// <summary>
		/// Peak Virtual Memory Size.
		/// </summary>
		// Token: 0x040001C9 RID: 457
		PeakVirtualMemorySize,
		/// <summary>
		/// Peak Virtual Memory Size (64-bit)..
		/// </summary>
		// Token: 0x040001CA RID: 458
		PeakVirtualMemorySize64,
		/// <summary>
		/// Peak Working Set Size.
		/// </summary>
		// Token: 0x040001CB RID: 459
		PeakWorkingSet,
		/// <summary>
		/// Peak Working Set Size (64-bit).
		/// </summary>
		// Token: 0x040001CC RID: 460
		PeakWorkingSet64,
		/// <summary>
		/// Whether priority boost is enabled.
		/// </summary>
		// Token: 0x040001CD RID: 461
		PriorityBoostEnabled,
		/// <summary>
		/// Priority Class.
		/// </summary>
		// Token: 0x040001CE RID: 462
		PriorityClass,
		/// <summary>
		/// Private Memory Size.
		/// </summary>
		// Token: 0x040001CF RID: 463
		PrivateMemorySize,
		/// <summary>
		/// Private Memory Size (64-bit).
		/// </summary>
		// Token: 0x040001D0 RID: 464
		PrivateMemorySize64,
		/// <summary>
		/// Privileged Processor Time.
		/// </summary>
		// Token: 0x040001D1 RID: 465
		PrivilegedProcessorTime,
		/// <summary>
		/// Process Name.
		/// </summary>
		// Token: 0x040001D2 RID: 466
		ProcessName,
		/// <summary>
		/// Whether process is responding.
		/// </summary>
		// Token: 0x040001D3 RID: 467
		Responding,
		/// <summary>
		/// Session ID.
		/// </summary>
		// Token: 0x040001D4 RID: 468
		SessionId,
		/// <summary>
		/// Process Start Time.
		/// </summary>
		// Token: 0x040001D5 RID: 469
		StartTime,
		/// <summary>
		/// Total Processor Time.
		/// </summary>
		// Token: 0x040001D6 RID: 470
		TotalProcessorTime,
		/// <summary>
		/// User Processor Time.
		/// </summary>
		// Token: 0x040001D7 RID: 471
		UserProcessorTime,
		/// <summary>
		/// Virtual Memory Size.
		/// </summary>
		// Token: 0x040001D8 RID: 472
		VirtualMemorySize,
		/// <summary>
		/// Virtual Memory Size (64-bit).
		/// </summary>
		// Token: 0x040001D9 RID: 473
		VirtualMemorySize64,
		/// <summary>
		/// Working Set Size.
		/// </summary>
		// Token: 0x040001DA RID: 474
		WorkingSet,
		/// <summary>
		/// Working Set Size (64-bit).
		/// </summary>
		// Token: 0x040001DB RID: 475
		WorkingSet64
	}
}

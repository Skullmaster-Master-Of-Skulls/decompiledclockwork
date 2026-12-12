using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Event arguments during processing of a single file or directory.
	/// </summary>
	// Token: 0x0200005D RID: 93
	public class ProgressEventArgs : EventArgs
	{
		/// <summary>
		/// Initialise a new instance of <see cref="T:ICSharpCode.SharpZipLib.Core.ScanEventArgs" />
		/// </summary>
		/// <param name="name">The file or directory name if known.</param>
		/// <param name="processed">The number of bytes processed so far</param>
		/// <param name="target">The total number of bytes to process, 0 if not known</param>
		// Token: 0x060003EA RID: 1002 RVA: 0x0001622D File Offset: 0x0001522D
		public ProgressEventArgs(string name, long processed, long target)
		{
			this.name_ = name;
			this.processed_ = processed;
			this.target_ = target;
		}

		/// <summary>
		/// The name for this event if known.
		/// </summary>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00016251 File Offset: 0x00015251
		public string Name
		{
			get
			{
				return this.name_;
			}
		}

		/// <summary>
		/// Get set a value indicating wether scanning should continue or not.
		/// </summary>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00016259 File Offset: 0x00015259
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00016261 File Offset: 0x00015261
		public bool ContinueRunning
		{
			get
			{
				return this.continueRunning_;
			}
			set
			{
				this.continueRunning_ = value;
			}
		}

		/// <summary>
		/// Get a percentage representing how much of the <see cref="P:ICSharpCode.SharpZipLib.Core.ProgressEventArgs.Target"></see> has been processed
		/// </summary>
		/// <value>0.0 to 100.0 percent; 0 if target is not known.</value>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001626C File Offset: 0x0001526C
		public float PercentComplete
		{
			get
			{
				float num;
				if (this.target_ <= 0L)
				{
					num = 0f;
				}
				else
				{
					num = (float)this.processed_ / (float)this.target_ * 100f;
				}
				return num;
			}
		}

		/// <summary>
		/// The number of bytes processed so far
		/// </summary>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000162A2 File Offset: 0x000152A2
		public long Processed
		{
			get
			{
				return this.processed_;
			}
		}

		/// <summary>
		/// The number of bytes to process.
		/// </summary>
		/// <remarks>Target may be 0 or negative if the value isnt known.</remarks>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000162AA File Offset: 0x000152AA
		public long Target
		{
			get
			{
				return this.target_;
			}
		}

		// Token: 0x040002C8 RID: 712
		private string name_;

		// Token: 0x040002C9 RID: 713
		private long processed_;

		// Token: 0x040002CA RID: 714
		private long target_;

		// Token: 0x040002CB RID: 715
		private bool continueRunning_ = true;
	}
}

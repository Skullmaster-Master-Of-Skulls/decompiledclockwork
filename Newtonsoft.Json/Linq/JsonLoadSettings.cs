using System;

namespace Newtonsoft.Json.Linq
{
	/// <summary>
	/// Specifies the settings used when loading JSON.
	/// </summary>
	// Token: 0x020000B7 RID: 183
	public class JsonLoadSettings
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Linq.JsonLoadSettings" /> class.
		/// </summary>
		// Token: 0x06000A67 RID: 2663 RVA: 0x00029FD8 File Offset: 0x000281D8
		public JsonLoadSettings()
		{
			this._lineInfoHandling = LineInfoHandling.Load;
			this._commentHandling = CommentHandling.Ignore;
		}

		/// <summary>
		/// Gets or sets how JSON comments are handled when loading JSON.
		/// </summary>
		/// <value>The JSON comment handling.</value>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00029FEE File Offset: 0x000281EE
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x00029FF6 File Offset: 0x000281F6
		public CommentHandling CommentHandling
		{
			get
			{
				return this._commentHandling;
			}
			set
			{
				if (value < CommentHandling.Ignore || value > CommentHandling.Load)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._commentHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how JSON line info is handled when loading JSON.
		/// </summary>
		/// <value>The JSON line info handling.</value>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0002A012 File Offset: 0x00028212
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x0002A01A File Offset: 0x0002821A
		public LineInfoHandling LineInfoHandling
		{
			get
			{
				return this._lineInfoHandling;
			}
			set
			{
				if (value < LineInfoHandling.Ignore || value > LineInfoHandling.Load)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._lineInfoHandling = value;
			}
		}

		// Token: 0x0400035D RID: 861
		private CommentHandling _commentHandling;

		// Token: 0x0400035E RID: 862
		private LineInfoHandling _lineInfoHandling;
	}
}

using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This automatic robot discovery strategy relies on the submission time of the form.
	/// If it is less than a predefined time, then this session is considered to be from a robot.
	/// </summary>
	// Token: 0x020016C5 RID: 5829
	internal class MinimumSubmissionTime : StateManager, IAutoBotDiscoveryStrategy, ISpamProtector
	{
		/// <summary>
		/// Gets an indicator whether the user is validated or not
		/// </summary>
		/// <value></value>
		// Token: 0x170044F3 RID: 17651
		// (get) Token: 0x0600E0F6 RID: 57590 RVA: 0x0031FB51 File Offset: 0x0031DD51
		public bool IsValid
		{
			get
			{
				return this.isValid;
			}
		}

		/// <summary>
		/// Gets or sets the minimum time in which the form should not be submitted.
		/// </summary>
		/// <value>The minimum time in which the form should not be submitted.</value>
		// Token: 0x170044F4 RID: 17652
		// (get) Token: 0x0600E0F7 RID: 57591 RVA: 0x0031FB59 File Offset: 0x0031DD59
		// (set) Token: 0x0600E0F8 RID: 57592 RVA: 0x0031FB7A File Offset: 0x0031DD7A
		public int MinTimeout
		{
			get
			{
				return (int)(base.ViewState["MinTimeout"] ?? 3);
			}
			set
			{
				if (value > 15)
				{
					throw new ArgumentOutOfRangeException("MinTimeout", "Timeout must be less than 15 seconds. Humans aren't that slow!");
				}
				base.ViewState["MinTimeout"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the time this instance was rendered at.
		/// </summary>
		/// <value>The time this instance was rendered at.</value>
		// Token: 0x170044F5 RID: 17653
		// (get) Token: 0x0600E0F9 RID: 57593 RVA: 0x0031FBA7 File Offset: 0x0031DDA7
		// (set) Token: 0x0600E0FA RID: 57594 RVA: 0x0031FBAF File Offset: 0x0031DDAF
		public DateTime RenderedAt
		{
			get
			{
				return this.renderedAt;
			}
			set
			{
				this.renderedAt = value;
			}
		}

		/// <summary>
		/// Adds the child controls.
		/// </summary>
		/// <param name="container">The container.</param>
		// Token: 0x0600E0FB RID: 57595 RVA: 0x0031FBB8 File Offset: 0x0031DDB8
		public void AddChildControls(Control container)
		{
		}

		// Token: 0x170044F6 RID: 17654
		// (get) Token: 0x0600E0FC RID: 57596 RVA: 0x0031FBBA File Offset: 0x0031DDBA
		// (set) Token: 0x0600E0FD RID: 57597 RVA: 0x0031FBDB File Offset: 0x0031DDDB
		public bool Visible
		{
			get
			{
				return (bool)(base.ViewState["Visible"] ?? true);
			}
			set
			{
				base.ViewState["Visible"] = value;
			}
		}

		/// <summary>
		/// Loads the post back data.
		/// </summary>
		/// <param name="container">The container.</param>
		// Token: 0x0600E0FE RID: 57598 RVA: 0x0031FBF3 File Offset: 0x0031DDF3
		public void LoadPostBackData(Control container)
		{
		}

		/// <summary>
		/// Validates the post back data.
		/// </summary>
		// Token: 0x0600E0FF RID: 57599 RVA: 0x0031FBF5 File Offset: 0x0031DDF5
		public void ValidatePostBackData()
		{
			this.isValid = this.renderedAt.AddSeconds((double)this.MinTimeout) < DateTime.Now;
		}

		// Token: 0x0600E100 RID: 57600 RVA: 0x0031FC19 File Offset: 0x0031DE19
		public void PreRenderHandler()
		{
			this.renderedAt = DateTime.Now;
		}

		// Token: 0x04004110 RID: 16656
		private bool isValid = true;

		// Token: 0x04004111 RID: 16657
		private DateTime renderedAt;
	}
}

using System;
using System.ComponentModel;
using System.Design;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides access to get and set option values for a designer.</summary>
	// Token: 0x020002D7 RID: 727
	[ComVisible(true)]
	public class DesignerOptions
	{
		/// <summary>Gets or sets a <see cref="T:System.Drawing.Size" /> representing the dimensions of a grid unit.</summary>
		/// <returns>A <see cref="T:System.Drawing.Size" /> representing the dimensions of a grid unit.</returns>
		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x000AE1D9 File Offset: 0x000AC3D9
		// (set) Token: 0x06001CE1 RID: 7393 RVA: 0x000AE1E4 File Offset: 0x000AC3E4
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDisplayName("DesignerOptions_GridSizeDisplayName")]
		[SRDescription("DesignerOptions_GridSizeDesc")]
		public virtual Size GridSize
		{
			get
			{
				return this.gridSize;
			}
			set
			{
				if (value.Width < 2)
				{
					value.Width = 2;
				}
				if (value.Height < 2)
				{
					value.Height = 2;
				}
				if (value.Width > 200)
				{
					value.Width = 200;
				}
				if (value.Height > 200)
				{
					value.Height = 200;
				}
				this.gridSize = value;
			}
		}

		/// <summary>Gets or sets a value that enables or disables the grid in the designer.</summary>
		/// <returns>
		///   <see langword="true" /> if the grid is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x000AE250 File Offset: 0x000AC450
		// (set) Token: 0x06001CE3 RID: 7395 RVA: 0x000AE258 File Offset: 0x000AC458
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDisplayName("DesignerOptions_ShowGridDisplayName")]
		[SRDescription("DesignerOptions_ShowGridDesc")]
		public virtual bool ShowGrid
		{
			get
			{
				return this.showGrid;
			}
			set
			{
				this.showGrid = value;
			}
		}

		/// <summary>Gets or sets a value that enables or disables whether controls are automatically placed at grid coordinates.</summary>
		/// <returns>
		///   <see langword="true" /> if snapping is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x000AE261 File Offset: 0x000AC461
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x000AE269 File Offset: 0x000AC469
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDisplayName("DesignerOptions_SnapToGridDisplayName")]
		[SRDescription("DesignerOptions_SnapToGridDesc")]
		public virtual bool SnapToGrid
		{
			get
			{
				return this.snapToGrid;
			}
			set
			{
				this.snapToGrid = value;
			}
		}

		/// <summary>Gets or sets a value that enables or disables snaplines in the designer.</summary>
		/// <returns>
		///   <see langword="true" /> if snaplines in the designer are enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x000AE272 File Offset: 0x000AC472
		// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x000AE27A File Offset: 0x000AC47A
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDescription("DesignerOptions_UseSnapLines")]
		public virtual bool UseSnapLines
		{
			get
			{
				return this.useSnapLines;
			}
			set
			{
				this.useSnapLines = value;
			}
		}

		/// <summary>Gets or sets a value that enables or disables smart tags in the designer.</summary>
		/// <returns>
		///   <see langword="true" /> if smart tags in the designer are enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x000AE283 File Offset: 0x000AC483
		// (set) Token: 0x06001CE9 RID: 7401 RVA: 0x000AE28B File Offset: 0x000AC48B
		[SRCategory("DesignerOptions_LayoutSettings")]
		[SRDescription("DesignerOptions_UseSmartTags")]
		public virtual bool UseSmartTags
		{
			get
			{
				return this.useSmartTags;
			}
			set
			{
				this.useSmartTags = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether a designer shows a component's smart tag panel automatically on creation.</summary>
		/// <returns>
		///   <see langword="true" /> to allow a component's smart tag panel to open automatically upon creation; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x000AE294 File Offset: 0x000AC494
		// (set) Token: 0x06001CEB RID: 7403 RVA: 0x000AE29C File Offset: 0x000AC49C
		[SRDisplayName("DesignerOptions_ObjectBoundSmartTagAutoShowDisplayName")]
		[SRCategory("DesignerOptions_ObjectBoundSmartTagSettings")]
		[SRDescription("DesignerOptions_ObjectBoundSmartTagAutoShow")]
		public virtual bool ObjectBoundSmartTagAutoShow
		{
			get
			{
				return this.objectBoundSmartTagAutoShow;
			}
			set
			{
				this.objectBoundSmartTagAutoShow = value;
			}
		}

		/// <summary>Gets or sets a value that enables or disables the component cache.</summary>
		/// <returns>
		///   <see langword="true" /> if the component cache is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x000AE2A5 File Offset: 0x000AC4A5
		// (set) Token: 0x06001CED RID: 7405 RVA: 0x000AE2AD File Offset: 0x000AC4AD
		[SRDisplayName("DesignerOptions_CodeGenDisplay")]
		[SRCategory("DesignerOptions_CodeGenSettings")]
		[SRDescription("DesignerOptions_OptimizedCodeGen")]
		public virtual bool UseOptimizedCodeGeneration
		{
			get
			{
				return this.enableComponentCache;
			}
			set
			{
				this.enableComponentCache = value;
			}
		}

		/// <summary>Gets or sets a value that enables or disables in-place editing for <see cref="T:System.Windows.Forms.ToolStrip" /> controls.</summary>
		/// <returns>
		///   <see langword="true" /> if in-place editing for <see cref="T:System.Windows.Forms.ToolStrip" /> controls is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001CEE RID: 7406 RVA: 0x000AE2B6 File Offset: 0x000AC4B6
		// (set) Token: 0x06001CEF RID: 7407 RVA: 0x000AE2BE File Offset: 0x000AC4BE
		[SRDisplayName("DesignerOptions_EnableInSituEditingDisplay")]
		[SRCategory("DesignerOptions_EnableInSituEditingCat")]
		[SRDescription("DesignerOptions_EnableInSituEditingDesc")]
		[Browsable(false)]
		public virtual bool EnableInSituEditing
		{
			get
			{
				return this.enableInSituEditing;
			}
			set
			{
				this.enableInSituEditing = value;
			}
		}

		// Token: 0x0400171A RID: 5914
		private const int minGridSize = 2;

		// Token: 0x0400171B RID: 5915
		private const int maxGridSize = 200;

		// Token: 0x0400171C RID: 5916
		private bool showGrid = true;

		// Token: 0x0400171D RID: 5917
		private bool snapToGrid = true;

		// Token: 0x0400171E RID: 5918
		private Size gridSize = new Size(8, 8);

		// Token: 0x0400171F RID: 5919
		private bool useSnapLines;

		// Token: 0x04001720 RID: 5920
		private bool useSmartTags;

		// Token: 0x04001721 RID: 5921
		private bool objectBoundSmartTagAutoShow = true;

		// Token: 0x04001722 RID: 5922
		private bool enableComponentCache;

		// Token: 0x04001723 RID: 5923
		private bool enableInSituEditing = true;
	}
}

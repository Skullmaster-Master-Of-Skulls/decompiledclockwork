using System;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Represents the horizontal and vertical line segments that are dynamically created in the user interface (UI) to assist in the design-time layout of controls in a container. This class cannot be inherited.</summary>
	// Token: 0x0200038E RID: 910
	public sealed class SnapLine
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" /> class using the specified snapline type and offset.</summary>
		/// <param name="type">The <see cref="T:System.Windows.Forms.Design.Behavior.SnapLineType" /> to create. Describes the relative position and orientation of the snapline.</param>
		/// <param name="offset">The position of the snapline, in pixels, relative to the upper-left origin of the owning control.</param>
		// Token: 0x06002533 RID: 9523 RVA: 0x000E8C6C File Offset: 0x000E6E6C
		public SnapLine(SnapLineType type, int offset)
			: this(type, offset, null, SnapLinePriority.Low)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" /> class using the specified snapline type, offset, and filter name.</summary>
		/// <param name="type">The <see cref="T:System.Windows.Forms.Design.Behavior.SnapLineType" /> to create. Describes the relative position and orientation of the snapline.</param>
		/// <param name="offset">The position of the snapline, in pixels, relative to the upper-left origin of the owning control.</param>
		/// <param name="filter">A <see cref="T:System.String" /> used to specify a programmer-defined category of snaplines.</param>
		// Token: 0x06002534 RID: 9524 RVA: 0x000E8C78 File Offset: 0x000E6E78
		public SnapLine(SnapLineType type, int offset, string filter)
			: this(type, offset, filter, SnapLinePriority.Low)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" /> class using the specified snapline type, offset, and priority.</summary>
		/// <param name="type">The <see cref="T:System.Windows.Forms.Design.Behavior.SnapLineType" /> to create. Describes the relative position and orientation of the snapline.</param>
		/// <param name="offset">The position of the snapline, in pixels, relative to the upper-left origin of the owning control.</param>
		/// <param name="priority">The <see cref="T:System.Windows.Forms.Design.Behavior.SnapLinePriority" /> of the snapline.</param>
		// Token: 0x06002535 RID: 9525 RVA: 0x000E8C84 File Offset: 0x000E6E84
		public SnapLine(SnapLineType type, int offset, SnapLinePriority priority)
			: this(type, offset, null, priority)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" /> class using the specified snapline type, offset, filter name, and priority.</summary>
		/// <param name="type">The <see cref="T:System.Windows.Forms.Design.Behavior.SnapLineType" /> to create. Describes the relative position and orientation of the snapline.</param>
		/// <param name="offset">The position of the snapline, in pixels, relative to the upper-left origin of the owning control.</param>
		/// <param name="filter">A <see cref="T:System.String" /> used to specify a programmer-defined category of snaplines.</param>
		/// <param name="priority">The <see cref="T:System.Windows.Forms.Design.Behavior.SnapLinePriority" /> of the snapline.</param>
		// Token: 0x06002536 RID: 9526 RVA: 0x000E8C90 File Offset: 0x000E6E90
		public SnapLine(SnapLineType type, int offset, string filter, SnapLinePriority priority)
		{
			this.type = type;
			this.offset = offset;
			this.filter = filter;
			this.priority = priority;
		}

		/// <summary>Gets the programmer-defined filter category associated with this snapline.</summary>
		/// <returns>A <see cref="T:System.String" /> that defines the filter category. The default is <see langword="null" />.</returns>
		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06002537 RID: 9527 RVA: 0x000E8CB5 File Offset: 0x000E6EB5
		public string Filter
		{
			get
			{
				return this.filter;
			}
		}

		/// <summary>Gets a value indicating whether the snapline has a horizontal orientation.</summary>
		/// <returns>
		///   <see langword="true" /> if the snapline is horizontal; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x000E8CBD File Offset: 0x000E6EBD
		public bool IsHorizontal
		{
			get
			{
				return this.type == SnapLineType.Top || this.type == SnapLineType.Bottom || this.type == SnapLineType.Horizontal || this.type == SnapLineType.Baseline;
			}
		}

		/// <summary>Gets a value indicating whether the snapline has a vertical orientation.</summary>
		/// <returns>
		///   <see langword="true" /> if the snapline is vertical; otherwise, <see langword="false" />.</returns>
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06002539 RID: 9529 RVA: 0x000E8CE4 File Offset: 0x000E6EE4
		public bool IsVertical
		{
			get
			{
				return this.type == SnapLineType.Left || this.type == SnapLineType.Right || this.type == SnapLineType.Vertical;
			}
		}

		/// <summary>Gets the number of pixels that the snapline is offset from the origin of the associated control.</summary>
		/// <returns>The offset, in pixels, of the snapline.</returns>
		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x000E8D03 File Offset: 0x000E6F03
		public int Offset
		{
			get
			{
				return this.offset;
			}
		}

		/// <summary>Gets a value indicating the relative importance of the snapline.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.Design.Behavior.SnapLinePriority" /> that represents the priority category of a snapline.</returns>
		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600253B RID: 9531 RVA: 0x000E8D0B File Offset: 0x000E6F0B
		public SnapLinePriority Priority
		{
			get
			{
				return this.priority;
			}
		}

		/// <summary>Gets the type of a snapline, which indicates the general location and orientation.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.Design.Behavior.SnapLineType" /> that represents the orientation and general location, relative to control edges, of a snapline.</returns>
		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x000E8D13 File Offset: 0x000E6F13
		public SnapLineType SnapLineType
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>Adjusts the <see cref="P:System.Windows.Forms.Design.Behavior.SnapLine.Offset" /> property of the snapline.</summary>
		/// <param name="adjustment">The number of pixels to change the snapline offset by.</param>
		// Token: 0x0600253D RID: 9533 RVA: 0x000E8D1B File Offset: 0x000E6F1B
		public void AdjustOffset(int adjustment)
		{
			this.offset += adjustment;
		}

		/// <summary>Returns a value indicating whether the specified <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" /> should snap to another <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" />.</summary>
		/// <param name="line1">The specified <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" />.</param>
		/// <param name="line2">The <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" /> to which the specified <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" /> is expected to snap.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="line1" /> should snap to <paramref name="line2" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600253E RID: 9534 RVA: 0x000E8D2C File Offset: 0x000E6F2C
		public static bool ShouldSnap(SnapLine line1, SnapLine line2)
		{
			if (line1.SnapLineType != line2.SnapLineType)
			{
				return false;
			}
			if (line1.Filter == null && line2.Filter == null)
			{
				return true;
			}
			if (line1.Filter == null || line2.Filter == null)
			{
				return false;
			}
			if (line1.Filter.Contains("Margin"))
			{
				return (line1.Filter.Equals("Margin.Right") && (line2.Filter.Equals("Margin.Left") || line2.Filter.Equals("Padding.Right"))) || (line1.Filter.Equals("Margin.Left") && (line2.Filter.Equals("Margin.Right") || line2.Filter.Equals("Padding.Left"))) || (line1.Filter.Equals("Margin.Top") && (line2.Filter.Equals("Margin.Bottom") || line2.Filter.Equals("Padding.Top"))) || (line1.Filter.Equals("Margin.Bottom") && line2.Filter.Equals("Margin.Top")) || line2.Filter.Equals("Padding.Bottom");
			}
			if (line1.Filter.Contains("Padding"))
			{
				return (line1.Filter.Equals("Padding.Left") && line2.Filter.Equals("Margin.Left")) || (line1.Filter.Equals("Padding.Right") && line2.Filter.Equals("Margin.Right")) || (line1.Filter.Equals("Padding.Top") && line2.Filter.Equals("Margin.Top")) || (line1.Filter.Equals("Padding.Bottom") && line2.Filter.Equals("Margin.Bottom"));
			}
			return line1.Filter.Equals(line2.Filter);
		}

		/// <summary>Returns a string representation of the current snapline.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the current <see cref="T:System.Windows.Forms.Design.Behavior.SnapLine" />.</returns>
		// Token: 0x0600253F RID: 9535 RVA: 0x000E8F24 File Offset: 0x000E7124
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"SnapLine: {type = ",
				this.type.ToString(),
				", offset  = ",
				this.offset.ToString(),
				", priority = ",
				this.priority.ToString(),
				", filter = ",
				(this.filter == null) ? "<null>" : this.filter,
				"}"
			});
		}

		// Token: 0x04001B09 RID: 6921
		private SnapLineType type;

		// Token: 0x04001B0A RID: 6922
		private SnapLinePriority priority;

		// Token: 0x04001B0B RID: 6923
		private int offset;

		// Token: 0x04001B0C RID: 6924
		private string filter;

		// Token: 0x04001B0D RID: 6925
		internal const string Margin = "Margin";

		// Token: 0x04001B0E RID: 6926
		internal const string MarginRight = "Margin.Right";

		// Token: 0x04001B0F RID: 6927
		internal const string MarginLeft = "Margin.Left";

		// Token: 0x04001B10 RID: 6928
		internal const string MarginBottom = "Margin.Bottom";

		// Token: 0x04001B11 RID: 6929
		internal const string MarginTop = "Margin.Top";

		// Token: 0x04001B12 RID: 6930
		internal const string Padding = "Padding";

		// Token: 0x04001B13 RID: 6931
		internal const string PaddingRight = "Padding.Right";

		// Token: 0x04001B14 RID: 6932
		internal const string PaddingLeft = "Padding.Left";

		// Token: 0x04001B15 RID: 6933
		internal const string PaddingBottom = "Padding.Bottom";

		// Token: 0x04001B16 RID: 6934
		internal const string PaddingTop = "Padding.Top";
	}
}

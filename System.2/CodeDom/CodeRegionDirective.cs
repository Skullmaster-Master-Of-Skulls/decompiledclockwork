using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Specifies the name and mode for a code region.</summary>
	// Token: 0x0200064D RID: 1613
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeRegionDirective : CodeDirective
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeRegionDirective" /> class with default values.</summary>
		// Token: 0x06003A91 RID: 14993 RVA: 0x000F3AD4 File Offset: 0x000F1CD4
		public CodeRegionDirective()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeRegionDirective" /> class, specifying its mode and name.</summary>
		/// <param name="regionMode">One of the <see cref="T:System.CodeDom.CodeRegionMode" /> values.</param>
		/// <param name="regionText">The name for the region.</param>
		// Token: 0x06003A92 RID: 14994 RVA: 0x000F3ADC File Offset: 0x000F1CDC
		public CodeRegionDirective(CodeRegionMode regionMode, string regionText)
		{
			this.RegionText = regionText;
			this.regionMode = regionMode;
		}

		/// <summary>Gets or sets the name of the region.</summary>
		/// <returns>The name of the region.</returns>
		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06003A93 RID: 14995 RVA: 0x000F3AF2 File Offset: 0x000F1CF2
		// (set) Token: 0x06003A94 RID: 14996 RVA: 0x000F3B08 File Offset: 0x000F1D08
		public string RegionText
		{
			get
			{
				if (this.regionText != null)
				{
					return this.regionText;
				}
				return string.Empty;
			}
			set
			{
				this.regionText = value;
			}
		}

		/// <summary>Gets or sets the mode for the region directive.</summary>
		/// <returns>One of the <see cref="T:System.CodeDom.CodeRegionMode" /> values. The default is <see cref="F:System.CodeDom.CodeRegionMode.None" />.</returns>
		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06003A95 RID: 14997 RVA: 0x000F3B11 File Offset: 0x000F1D11
		// (set) Token: 0x06003A96 RID: 14998 RVA: 0x000F3B19 File Offset: 0x000F1D19
		public CodeRegionMode RegionMode
		{
			get
			{
				return this.regionMode;
			}
			set
			{
				this.regionMode = value;
			}
		}

		// Token: 0x04002BF4 RID: 11252
		private string regionText;

		// Token: 0x04002BF5 RID: 11253
		private CodeRegionMode regionMode;
	}
}

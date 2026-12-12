using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Manages a collection of user-interface related <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> objects. This class cannot be inherited.</summary>
	// Token: 0x0200036F RID: 879
	public sealed class Adorner
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> class.</summary>
		// Token: 0x060023F5 RID: 9205 RVA: 0x000E04C1 File Offset: 0x000DE6C1
		public Adorner()
		{
			this.glyphs = new GlyphCollection();
			this.enabled = true;
		}

		/// <summary>Gets or sets the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> associated with the <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" />.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> associated with the <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" />.</returns>
		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x060023F6 RID: 9206 RVA: 0x000E04DB File Offset: 0x000DE6DB
		// (set) Token: 0x060023F7 RID: 9207 RVA: 0x000E04E3 File Offset: 0x000DE6E3
		public BehaviorService BehaviorService
		{
			get
			{
				return this.behaviorService;
			}
			set
			{
				this.behaviorService = value;
			}
		}

		/// <summary>Gets or sets a value indicating if the <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> is enabled.</summary>
		/// <returns>
		///   <see langword="true" />, if the <see cref="T:System.Windows.Forms.Design.Behavior.Adorner" /> is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x060023F8 RID: 9208 RVA: 0x000E04EC File Offset: 0x000DE6EC
		// (set) Token: 0x060023F9 RID: 9209 RVA: 0x000E04F4 File Offset: 0x000DE6F4
		public bool Enabled
		{
			get
			{
				return this.EnabledInternal;
			}
			set
			{
				if (value != this.EnabledInternal)
				{
					this.EnabledInternal = value;
					this.Invalidate();
				}
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x060023FA RID: 9210 RVA: 0x000E050C File Offset: 0x000DE70C
		// (set) Token: 0x060023FB RID: 9211 RVA: 0x000E0514 File Offset: 0x000DE714
		internal bool EnabledInternal
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> collection.</summary>
		/// <returns>A collection of <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> objects.</returns>
		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060023FC RID: 9212 RVA: 0x000E051D File Offset: 0x000DE71D
		public GlyphCollection Glyphs
		{
			get
			{
				return this.glyphs;
			}
		}

		/// <summary>Forces the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> to refresh its adorner window.</summary>
		// Token: 0x060023FD RID: 9213 RVA: 0x000E0525 File Offset: 0x000DE725
		public void Invalidate()
		{
			if (this.behaviorService != null)
			{
				this.behaviorService.Invalidate();
			}
		}

		/// <summary>Forces the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> to refresh its adorner window within the given <see cref="T:System.Drawing.Rectangle" />.</summary>
		/// <param name="rectangle">The area to invalidate.</param>
		// Token: 0x060023FE RID: 9214 RVA: 0x000E053A File Offset: 0x000DE73A
		public void Invalidate(Rectangle rectangle)
		{
			if (this.behaviorService != null)
			{
				this.behaviorService.Invalidate(rectangle);
			}
		}

		/// <summary>Forces the <see cref="T:System.Windows.Forms.Design.Behavior.BehaviorService" /> to refresh its adorner window within the given <see cref="T:System.Drawing.Region" />.</summary>
		/// <param name="region">The <see cref="T:System.Drawing.Region" /> to invalidate.</param>
		// Token: 0x060023FF RID: 9215 RVA: 0x000E0550 File Offset: 0x000DE750
		public void Invalidate(Region region)
		{
			if (this.behaviorService != null)
			{
				this.behaviorService.Invalidate(region);
			}
		}

		// Token: 0x04001A46 RID: 6726
		private BehaviorService behaviorService;

		// Token: 0x04001A47 RID: 6727
		private GlyphCollection glyphs;

		// Token: 0x04001A48 RID: 6728
		private bool enabled;
	}
}

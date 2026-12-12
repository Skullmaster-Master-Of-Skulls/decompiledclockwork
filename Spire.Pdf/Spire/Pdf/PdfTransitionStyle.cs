using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Enumeration of possible transition styles when moving to the page from another 
	/// during a presentation
	/// </summary>
	// Token: 0x02000DDA RID: 3546
	public enum PdfTransitionStyle
	{
		/// <summary>
		/// Two lines sweep across the screen, revealing the new page. The lines may be either 
		/// horizontal or vertical and may move inward from the edges of the page or outward 
		/// from the center.
		/// </summary>
		// Token: 0x04005382 RID: 21378
		Split,
		/// <summary>
		/// Multiple lines, evenly spaced across the screen, synchronously sweep in the same 
		/// direction to reveal the new page. The lines may be either horizontal or vertical.
		/// Horizontal lines move downward; vertical lines move to the right.
		/// </summary>
		// Token: 0x04005383 RID: 21379
		Blinds,
		/// <summary>
		/// A rectangular box sweeps inward from the edges of the page or outward from the center,
		/// revealing the new page.
		/// </summary>
		// Token: 0x04005384 RID: 21380
		Box,
		/// <summary>
		/// A single line sweeps across the screen from one edge to the other, revealing the new page.
		/// </summary>
		// Token: 0x04005385 RID: 21381
		Wipe,
		/// <summary>
		/// The old page dissolves gradually to reveal the new one.
		/// </summary>
		// Token: 0x04005386 RID: 21382
		Dissolve,
		/// <summary>
		/// Similar to Dissolve, except that the effect sweeps across the page in a wide band moving from 
		/// one side of the screen to the other.
		/// </summary>
		// Token: 0x04005387 RID: 21383
		Glitter,
		/// <summary>
		/// The new page simply replaces the old one with no special transition effect.
		/// </summary>
		// Token: 0x04005388 RID: 21384
		Replace,
		/// <summary>
		/// Changes are flown out or in, to or from a location that is offscreen.
		/// </summary>
		// Token: 0x04005389 RID: 21385
		Fly,
		/// <summary>
		/// The old page slides off the screen while the new page slides in, pushing the old page out.
		/// </summary>
		// Token: 0x0400538A RID: 21386
		Push,
		/// <summary>
		/// The new page slides on to the screen, covering the old page.
		/// </summary>
		// Token: 0x0400538B RID: 21387
		Cover,
		/// <summary>
		/// The old page slides off the screen, uncovering the new page.
		/// </summary>
		// Token: 0x0400538C RID: 21388
		Uncover,
		/// <summary>
		/// The new page gradually becomes visible through the old one.
		/// </summary>
		// Token: 0x0400538D RID: 21389
		Fade
	}
}

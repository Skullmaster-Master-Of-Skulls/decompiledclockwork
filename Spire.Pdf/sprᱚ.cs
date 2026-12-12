using System;
using System.Drawing;
using System.Runtime.InteropServices;

// Token: 0x020003CF RID: 975
internal sealed class sprᱚ
{
	// Token: 0x060016A8 RID: 5800 RVA: 0x00115870 File Offset: 0x00114870
	private sprᱚ()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060016A9 RID: 5801
	[DllImport("gdi32.dll")]
	internal static extern int AddFontResource(string A_0);

	// Token: 0x060016AA RID: 5802
	[DllImport("gdi32.dll")]
	internal static extern bool RemoveFontResource(string A_0);

	// Token: 0x060016AB RID: 5803
	[DllImport("gdi32.dll")]
	internal static extern IntPtr SelectObject(IntPtr A_0, IntPtr A_1);

	// Token: 0x060016AC RID: 5804
	[DllImport("gdi32.dll")]
	internal static extern int DeleteObject(IntPtr A_0);

	// Token: 0x060016AD RID: 5805
	[DllImport("gdi32.dll")]
	internal static extern uint GetFontData(IntPtr A_0, uint A_1, uint A_2, [In] [Out] byte[] A_3, uint A_4);

	// Token: 0x060016AE RID: 5806
	[DllImport("gdi32.dll", EntryPoint = "GetCharWidth32")]
	internal static extern bool ᜀ(IntPtr A_0, int A_1, int A_2, int[] A_3);

	// Token: 0x060016AF RID: 5807
	[DllImport("gdi32.dll", EntryPoint = "GetTextExtentPoint32")]
	internal static extern bool ᜀ(IntPtr A_0, string A_1, int A_2, ref Size A_3);

	// Token: 0x060016B0 RID: 5808
	[DllImport("gdi32.dll")]
	internal static extern bool GetCharABCWidths(IntPtr A_0, int A_1, int A_2, ref spr\u20DD A_3);

	// Token: 0x060016B1 RID: 5809
	[DllImport("gdi32.dll")]
	internal static extern int SetTextColor(IntPtr A_0, int A_1);

	// Token: 0x060016B2 RID: 5810
	[DllImport("gdi32.dll")]
	internal static extern int SetTextAlign(IntPtr A_0, int A_1);

	// Token: 0x060016B3 RID: 5811
	[DllImport("gdi32.dll")]
	internal static extern int SetBkColor(IntPtr A_0, int A_1);

	// Token: 0x060016B4 RID: 5812
	[DllImport("gdi32.dll")]
	internal static extern IntPtr SaveDC(IntPtr A_0);

	// Token: 0x060016B5 RID: 5813
	[DllImport("gdi32.dll")]
	internal static extern int GetTextColor(IntPtr A_0);

	// Token: 0x060016B6 RID: 5814
	[DllImport("gdi32.dll")]
	internal static extern int GetBkColor(IntPtr A_0);

	// Token: 0x060016B7 RID: 5815
	[DllImport("gdi32.dll")]
	internal static extern int GetTextAlign(IntPtr A_0);

	// Token: 0x060016B8 RID: 5816
	[DllImport("gdi32.dll")]
	internal static extern IntPtr RestoreDC(IntPtr A_0, int A_1);

	// Token: 0x060016B9 RID: 5817
	[DllImport("gdi32.dll")]
	internal static extern IntPtr LPtoDP(IntPtr A_0, [In] [Out] sprᣪ[] A_1, int A_2);

	// Token: 0x060016BA RID: 5818
	[DllImport("gdi32.dll")]
	internal static extern IntPtr DPtoLP(IntPtr A_0, [In] [Out] sprᣪ[] A_1, int A_2);

	// Token: 0x060016BB RID: 5819
	[DllImport("gdi32.dll")]
	internal static extern IntPtr CreateIC(string A_0, string A_1, string A_2, IntPtr A_3);

	// Token: 0x060016BC RID: 5820
	[DllImport("gdi32.dll")]
	internal static extern bool SetWindowExtEx(IntPtr A_0, int A_1, int A_2, ref spr\u193E A_3);

	// Token: 0x060016BD RID: 5821
	[DllImport("gdi32.dll")]
	internal static extern bool SetWindowOrgEx(IntPtr A_0, int A_1, int A_2, ref sprᣪ A_3);

	// Token: 0x060016BE RID: 5822
	[DllImport("gdi32.dll")]
	internal static extern bool SetViewportExtEx(IntPtr A_0, int A_1, int A_2, ref spr\u193E A_3);

	// Token: 0x060016BF RID: 5823
	[DllImport("gdi32.dll")]
	internal static extern bool SetViewportOrgEx(IntPtr A_0, int A_1, int A_2, ref sprᣪ A_3);

	// Token: 0x060016C0 RID: 5824
	[DllImport("gdi32.dll")]
	internal static extern bool ScaleWindowExtEx(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, ref spr\u193E A_5);

	// Token: 0x060016C1 RID: 5825
	[DllImport("gdi32.dll")]
	internal static extern bool ScaleViewportExtEx(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, ref spr\u193E A_5);

	// Token: 0x060016C2 RID: 5826
	[DllImport("gdi32.dll")]
	internal static extern int SetMapMode(IntPtr A_0, int A_1);

	// Token: 0x060016C3 RID: 5827
	[DllImport("gdi32.dll")]
	internal static extern int GetGraphicsMode(IntPtr A_0);

	// Token: 0x060016C4 RID: 5828
	[DllImport("gdi32.dll")]
	internal static extern int GetDeviceCaps(IntPtr A_0, int A_1);

	// Token: 0x060016C5 RID: 5829
	[DllImport("user32.dll")]
	internal static extern IntPtr GetDC(IntPtr A_0);

	// Token: 0x060016C6 RID: 5830
	[DllImport("gdi32.dll")]
	internal static extern IntPtr CreateDC(string A_0, string A_1, string A_2, IntPtr A_3);

	// Token: 0x060016C7 RID: 5831
	[DllImport("gdi32.dll")]
	internal static extern bool DeleteDC(IntPtr A_0);

	// Token: 0x060016C8 RID: 5832
	[DllImport("gdi32.dll")]
	internal static extern bool ModifyWorldTransform(IntPtr A_0, ref spr\u1DC3 A_1, int A_2);

	// Token: 0x060016C9 RID: 5833
	[DllImport("gdi32.dll")]
	internal static extern bool SetWorldTransform(IntPtr A_0, ref spr\u1DC3 A_1);

	// Token: 0x060016CA RID: 5834
	[DllImport("gdi32.dll")]
	internal static extern int GetMapMode(IntPtr A_0);

	// Token: 0x060016CB RID: 5835
	[DllImport("gdi32.dll")]
	internal static extern bool SetMiterLimit(IntPtr A_0, float A_1, out float A_2);

	// Token: 0x060016CC RID: 5836
	[DllImport("gdi32.dll")]
	internal static extern bool GetMiterLimit(IntPtr A_0, out float A_1);

	// Token: 0x060016CD RID: 5837
	[DllImport("gdi32.dll")]
	internal static extern int SetPolyFillMode(IntPtr A_0, int A_1);

	// Token: 0x060016CE RID: 5838
	[DllImport("gdi32.dll")]
	internal static extern int GetPolyFillMode(IntPtr A_0);

	// Token: 0x060016CF RID: 5839
	[DllImport("gdi32.dll")]
	internal static extern int SetGraphicsMode(IntPtr A_0, int A_1);

	// Token: 0x060016D0 RID: 5840
	[DllImport("gdi32.dll")]
	internal static extern bool BeginPath(IntPtr A_0);

	// Token: 0x060016D1 RID: 5841
	[DllImport("gdi32.dll")]
	internal static extern bool MoveToEx(IntPtr A_0, int A_1, int A_2, ref sprᣪ A_3);

	// Token: 0x060016D2 RID: 5842
	[DllImport("gdi32.dll")]
	internal static extern bool LineTo(IntPtr A_0, int A_1, int A_2);

	// Token: 0x060016D3 RID: 5843
	[DllImport("gdi32.dll")]
	internal static extern bool EndPath(IntPtr A_0);

	// Token: 0x060016D4 RID: 5844
	[DllImport("gdi32.dll")]
	internal static extern bool AbortPath(IntPtr A_0);

	// Token: 0x060016D5 RID: 5845
	[DllImport("gdi32.dll")]
	internal static extern bool SelectClipPath(IntPtr A_0, int A_1);

	// Token: 0x060016D6 RID: 5846
	[DllImport("gdi32.dll")]
	internal static extern int SetICMMode(IntPtr A_0, int A_1);

	// Token: 0x060016D7 RID: 5847
	[DllImport("gdi32.dll")]
	internal static extern int GetMetaFileBitsEx(IntPtr A_0, int A_1, byte[] A_2);

	// Token: 0x060016D8 RID: 5848
	[DllImport("gdi32.dll")]
	internal static extern int GetEnhMetaFileBits(IntPtr A_0, int A_1, byte[] A_2);

	// Token: 0x060016D9 RID: 5849
	[DllImport("gdi32.dll")]
	internal static extern IntPtr SetMetaFileBitsEx(uint A_0, byte[] A_1);

	// Token: 0x060016DA RID: 5850
	[DllImport("gdi32.dll")]
	internal static extern uint GetWinMetaFileBits(IntPtr A_0, uint A_1, byte[] A_2, int A_3, IntPtr A_4);

	// Token: 0x060016DB RID: 5851
	[DllImport("gdi32.dll")]
	internal static extern IntPtr CopyMetaFile(IntPtr A_0, string A_1);

	// Token: 0x060016DC RID: 5852
	[DllImport("gdi32.dll")]
	internal static extern IntPtr SetWinMetaFileBits(int A_0, byte[] A_1, IntPtr A_2, ref spr\u2045 A_3);

	// Token: 0x060016DD RID: 5853
	[DllImport("gdi32.dll")]
	internal static extern bool DeleteEnhMetaFile(IntPtr A_0);

	// Token: 0x060016DE RID: 5854
	[DllImport("user32.dll")]
	internal static extern bool GetClientRect(IntPtr A_0, out sprỡ A_1);

	// Token: 0x060016DF RID: 5855
	[DllImport("gdi32.dll")]
	internal static extern int SetArcDirection(IntPtr A_0, int A_1);

	// Token: 0x060016E0 RID: 5856
	[DllImport("gdi32.dll")]
	internal static extern int GetArcDirection(IntPtr A_0);

	// Token: 0x060016E1 RID: 5857
	[DllImport("gdi32.dll")]
	internal static extern int SetBkMode(IntPtr A_0, int A_1);

	// Token: 0x060016E2 RID: 5858
	[DllImport("gdi32.dll")]
	internal static extern bool AngleArc(IntPtr A_0, int A_1, int A_2, int A_3, float A_4, float A_5);

	// Token: 0x060016E3 RID: 5859
	[DllImport("gdi32.dll")]
	internal static extern bool Chord(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, int A_8);

	// Token: 0x060016E4 RID: 5860
	[DllImport("gdi32.dll")]
	internal static extern bool ArcTo(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, int A_8);

	// Token: 0x060016E5 RID: 5861
	[DllImport("gdi32.dll")]
	internal static extern bool Arc(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, int A_8);

	// Token: 0x060016E6 RID: 5862
	[DllImport("gdi32.dll")]
	internal static extern bool CloseFigure(IntPtr A_0);

	// Token: 0x060016E7 RID: 5863
	[DllImport("gdi32.dll")]
	internal static extern bool FillPath(IntPtr A_0);

	// Token: 0x060016E8 RID: 5864
	[DllImport("gdi32.dll")]
	internal static extern bool StrokeAndFillPath(IntPtr A_0);

	// Token: 0x060016E9 RID: 5865
	[DllImport("gdi32.dll")]
	internal static extern bool StrokePath(IntPtr A_0);

	// Token: 0x060016EA RID: 5866
	[DllImport("gdi32.dll")]
	internal static extern int StretchDIBits(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6, int A_7, int A_8, byte[] A_9, [In] ref spr\u1CF8 A_10, int A_11, uint A_12);

	// Token: 0x060016EB RID: 5867
	[DllImport("gdi32.dll")]
	internal static extern bool BitBlt(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, IntPtr A_5, int A_6, int A_7, uint A_8);

	// Token: 0x060016EC RID: 5868
	[DllImport("gdi32.dll")]
	internal static extern int GetDCBrushColor(IntPtr A_0);

	// Token: 0x060016ED RID: 5869
	[DllImport("gdi32.dll")]
	internal static extern int GetDCPenColor(IntPtr A_0);

	// Token: 0x060016EE RID: 5870
	[DllImport("gdi32.dll", EntryPoint = "GetOutlineTextMetrics")]
	internal static extern int ᜀ(IntPtr A_0, int A_1, IntPtr A_2);

	// Token: 0x060016EF RID: 5871
	[DllImport("gdi32.dll")]
	internal static extern int GetOutlineTextMetrics(IntPtr A_0, int A_1, ref spr\u17F7 A_2);

	// Token: 0x060016F0 RID: 5872
	[DllImport("gdi32.dll")]
	internal static extern bool GetTextExtentPoint32(IntPtr A_0, string A_1, int A_2, out spr\u193E A_3);

	// Token: 0x060016F1 RID: 5873
	[DllImport("gdi32.dll")]
	internal static extern bool PolyBezierTo(IntPtr A_0, sprᣪ[] A_1, uint A_2);

	// Token: 0x060016F2 RID: 5874
	[DllImport("gdi32.dll")]
	internal static extern bool PolylineTo(IntPtr A_0, sprᣪ[] A_1, uint A_2);

	// Token: 0x060016F3 RID: 5875
	[DllImport("gdi32.dll")]
	internal static extern IntPtr CreateFontIndirect(ref sprᢱ A_0);

	// Token: 0x060016F4 RID: 5876
	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	internal static extern IntPtr SendMessage(IntPtr A_0, int A_1, IntPtr A_2, IntPtr A_3);

	// Token: 0x060016F5 RID: 5877
	[DllImport("gdi32.dll")]
	internal static extern int SetStretchBltMode(IntPtr A_0, int A_1);

	// Token: 0x060016F6 RID: 5878
	[DllImport("gdi32.dll")]
	internal static extern IntPtr CreateBitmapIndirect(ref spr\u2060 A_0);

	// Token: 0x060016F7 RID: 5879
	[DllImport("gdi32.dll")]
	internal static extern IntPtr CreateDIBitmap(IntPtr A_0, ref sprᢄ A_1, uint A_2, byte[] A_3, ref spr\u1CF8 A_4, uint A_5);

	// Token: 0x060016F8 RID: 5880
	[DllImport("gdi32.dll")]
	internal static extern IntPtr CreateDIBitmap(IntPtr A_0, IntPtr A_1, uint A_2, byte[] A_3, IntPtr A_4, uint A_5);

	// Token: 0x060016F9 RID: 5881
	[DllImport("gdi32.dll")]
	internal static extern bool ExtTextOut(IntPtr A_0, int A_1, int A_2, int A_3, ref sprỡ A_4, string A_5, int A_6, IntPtr A_7);

	// Token: 0x060016FA RID: 5882
	[DllImport("gdi32.dll")]
	internal static extern bool MaskBlt(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, IntPtr A_5, int A_6, int A_7, IntPtr A_8, int A_9, int A_10, uint A_11);

	// Token: 0x060016FB RID: 5883
	[DllImport("gdi32.dll")]
	internal static extern int SetLayout(IntPtr A_0, int A_1);

	// Token: 0x060016FC RID: 5884
	[DllImport("gdi32.dll")]
	internal static extern int SetMetaRgn(IntPtr A_0);
}

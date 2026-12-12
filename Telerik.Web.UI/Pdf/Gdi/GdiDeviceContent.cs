using System;

namespace Telerik.Pdf.Gdi
{
	/// <summary>
	///     A very lightweight wrapper around a Win32 device context
	/// </summary>
	// Token: 0x0200162A RID: 5674
	public class GdiDeviceContent : IDisposable
	{
		/// <summary>
		///     Creates a new device context that matches the desktop display surface
		/// </summary>
		// Token: 0x0600DC9E RID: 56478 RVA: 0x00303681 File Offset: 0x00301881
		public GdiDeviceContent()
		{
			this.hDC = NativeMethods.GetDC(IntPtr.Zero);
		}

		/// <summary>
		///     Invokes <see cref="M:Telerik.Pdf.Gdi.GdiDeviceContent.Dispose" />.
		/// </summary>
		// Token: 0x0600DC9F RID: 56479 RVA: 0x0030369C File Offset: 0x0030189C
		~GdiDeviceContent()
		{
			this.Dispose(false);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x0600DCA0 RID: 56480 RVA: 0x003036CC File Offset: 0x003018CC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		///     Delete the device context freeing the associated memory.
		/// </summary>
		// Token: 0x0600DCA1 RID: 56481 RVA: 0x003036DB File Offset: 0x003018DB
		protected virtual void Dispose(bool disposing)
		{
			if (this.hDC != IntPtr.Zero)
			{
				NativeMethods.DeleteDC(this.hDC);
				this.hDC = IntPtr.Zero;
			}
		}

		/// <summary>
		///     Selects a font into a device context (DC). The new object 
		///     replaces the previous object of the same type. 
		/// </summary>
		/// <param name="font">Handle to object.</param>
		/// <returns>A handle to the object being replaced.</returns>
		// Token: 0x0600DCA2 RID: 56482 RVA: 0x00303706 File Offset: 0x00301906
		public IntPtr SelectFont(GdiFont font)
		{
			return NativeMethods.SelectObject(this.hDC, font.Handle);
		}

		/// <summary>
		///     Gets a handle to an object of the specified type that has been 
		///     selected into this device context. 
		/// </summary>
		// Token: 0x0600DCA3 RID: 56483 RVA: 0x00303719 File Offset: 0x00301919
		public IntPtr GetCurrentObject(GdiDcObject objectType)
		{
			return NativeMethods.GetCurrentObject(this.hDC, objectType);
		}

		/// <summary>
		///     Returns a handle to the underlying device context
		/// </summary>
		// Token: 0x1700438E RID: 17294
		// (get) Token: 0x0600DCA4 RID: 56484 RVA: 0x00303727 File Offset: 0x00301927
		internal IntPtr Handle
		{
			get
			{
				return this.hDC;
			}
		}

		/// <summary>
		///     Pointer to device context created by ::CreateDC()
		/// </summary>
		// Token: 0x04003E3F RID: 15935
		private IntPtr hDC;
	}
}

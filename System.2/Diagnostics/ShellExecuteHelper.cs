using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004F4 RID: 1268
	internal class ShellExecuteHelper
	{
		// Token: 0x06003012 RID: 12306 RVA: 0x000D92CE File Offset: 0x000D74CE
		public ShellExecuteHelper(Microsoft.Win32.NativeMethods.ShellExecuteInfo executeInfo)
		{
			this._executeInfo = executeInfo;
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x000D92E0 File Offset: 0x000D74E0
		public void ShellExecuteFunction()
		{
			if (!(this._succeeded = Microsoft.Win32.NativeMethods.ShellExecuteEx(this._executeInfo)))
			{
				this._errorCode = Marshal.GetLastWin32Error();
			}
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x000D9310 File Offset: 0x000D7510
		public bool ShellExecuteOnSTAThread()
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				ThreadStart threadStart = new ThreadStart(this.ShellExecuteFunction);
				Thread thread = new Thread(threadStart);
				thread.SetApartmentState(ApartmentState.STA);
				thread.Start();
				thread.Join();
			}
			else
			{
				this.ShellExecuteFunction();
			}
			return this._succeeded;
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06003015 RID: 12309 RVA: 0x000D935E File Offset: 0x000D755E
		public int ErrorCode
		{
			get
			{
				return this._errorCode;
			}
		}

		// Token: 0x0400286A RID: 10346
		private Microsoft.Win32.NativeMethods.ShellExecuteInfo _executeInfo;

		// Token: 0x0400286B RID: 10347
		private int _errorCode;

		// Token: 0x0400286C RID: 10348
		private bool _succeeded;
	}
}

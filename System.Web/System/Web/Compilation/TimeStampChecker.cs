using System;
using System.Collections;
using System.IO;
using System.Runtime.Remoting.Messaging;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x02000866 RID: 2150
	internal class TimeStampChecker
	{
		// Token: 0x17001C7A RID: 7290
		// (get) Token: 0x0600657F RID: 25983 RVA: 0x00165540 File Offset: 0x00163740
		private static TimeStampChecker Current
		{
			get
			{
				TimeStampChecker timeStampChecker = (TimeStampChecker)CallContext.GetData("TSC");
				if (timeStampChecker == null)
				{
					timeStampChecker = new TimeStampChecker();
					CallContext.SetData("TSC", timeStampChecker);
				}
				return timeStampChecker;
			}
		}

		// Token: 0x06006580 RID: 25984 RVA: 0x00165572 File Offset: 0x00163772
		internal static void AddFile(string virtualPath, string path)
		{
			TimeStampChecker.Current.AddFileInternal(virtualPath, path);
		}

		// Token: 0x06006581 RID: 25985 RVA: 0x00165580 File Offset: 0x00163780
		private void AddFileInternal(string virtualPath, string path)
		{
			DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
			if (this._timeStamps.Contains(virtualPath))
			{
				DateTime dateTime = (DateTime)this._timeStamps[virtualPath];
				if (dateTime == DateTime.MaxValue)
				{
					return;
				}
				if (dateTime != lastWriteTimeUtc)
				{
					this._timeStamps[virtualPath] = DateTime.MaxValue;
					return;
				}
			}
			else
			{
				this._timeStamps[virtualPath] = lastWriteTimeUtc;
			}
		}

		// Token: 0x06006582 RID: 25986 RVA: 0x001655F4 File Offset: 0x001637F4
		internal static bool CheckFilesStillValid(string key, ICollection virtualPaths)
		{
			return virtualPaths == null || TimeStampChecker.Current.CheckFilesStillValidInternal(key, virtualPaths);
		}

		// Token: 0x06006583 RID: 25987 RVA: 0x00165608 File Offset: 0x00163808
		private bool CheckFilesStillValidInternal(string key, ICollection virtualPaths)
		{
			foreach (object obj in virtualPaths)
			{
				string text = (string)obj;
				if (this._timeStamps.Contains(text))
				{
					string text2 = HostingEnvironment.MapPath(text);
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(text2);
					DateTime dateTime = (DateTime)this._timeStamps[text];
					if (lastWriteTimeUtc != dateTime)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x04003438 RID: 13368
		internal const string CallContextSlotName = "TSC";

		// Token: 0x04003439 RID: 13369
		private Hashtable _timeStamps = new Hashtable(StringComparer.OrdinalIgnoreCase);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Represents a trace writer that writes to memory. When the trace message limit is
	/// reached then old trace messages will be removed as new messages are added.
	/// </summary>
	// Token: 0x02000090 RID: 144
	public class MemoryTraceWriter : ITraceWriter
	{
		/// <summary>
		/// Gets the <see cref="T:System.Diagnostics.TraceLevel" /> that will be used to filter the trace messages passed to the writer.
		/// For example a filter level of <see cref="F:System.Diagnostics.TraceLevel.Info" /> will exclude <see cref="F:System.Diagnostics.TraceLevel.Verbose" /> messages and include <see cref="F:System.Diagnostics.TraceLevel.Info" />,
		/// <see cref="F:System.Diagnostics.TraceLevel.Warning" /> and <see cref="F:System.Diagnostics.TraceLevel.Error" /> messages.
		/// </summary>
		/// <value>
		/// The <see cref="T:System.Diagnostics.TraceLevel" /> that will be used to filter the trace messages passed to the writer.
		/// </value>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x00022F0A File Offset: 0x0002110A
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x00022F12 File Offset: 0x00021112
		public TraceLevel LevelFilter { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.MemoryTraceWriter" /> class.
		/// </summary>
		// Token: 0x060007DC RID: 2012 RVA: 0x00022F1B File Offset: 0x0002111B
		public MemoryTraceWriter()
		{
			this.LevelFilter = TraceLevel.Verbose;
			this._traceMessages = new Queue<string>();
			this._lock = new object();
		}

		/// <summary>
		/// Writes the specified trace level, message and optional exception.
		/// </summary>
		/// <param name="level">The <see cref="T:System.Diagnostics.TraceLevel" /> at which to write this trace.</param>
		/// <param name="message">The trace message.</param>
		/// <param name="ex">The trace exception. This parameter is optional.</param>
		// Token: 0x060007DD RID: 2013 RVA: 0x00022F40 File Offset: 0x00021140
		public void Trace(TraceLevel level, string message, Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(DateTime.Now.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff", CultureInfo.InvariantCulture));
			stringBuilder.Append(" ");
			stringBuilder.Append(level.ToString("g"));
			stringBuilder.Append(" ");
			stringBuilder.Append(message);
			string text = stringBuilder.ToString();
			object @lock = this._lock;
			lock (@lock)
			{
				if (this._traceMessages.Count >= 1000)
				{
					this._traceMessages.Dequeue();
				}
				this._traceMessages.Enqueue(text);
			}
		}

		/// <summary>
		/// Returns an enumeration of the most recent trace messages.
		/// </summary>
		/// <returns>An enumeration of the most recent trace messages.</returns>
		// Token: 0x060007DE RID: 2014 RVA: 0x00023004 File Offset: 0x00021204
		public IEnumerable<string> GetTraceMessages()
		{
			return this._traceMessages;
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> of the most recent trace messages.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> of the most recent trace messages.
		/// </returns>
		// Token: 0x060007DF RID: 2015 RVA: 0x0002300C File Offset: 0x0002120C
		public override string ToString()
		{
			object @lock = this._lock;
			string text2;
			lock (@lock)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in this._traceMessages)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.AppendLine();
					}
					stringBuilder.Append(text);
				}
				text2 = stringBuilder.ToString();
			}
			return text2;
		}

		// Token: 0x040002B1 RID: 689
		private readonly Queue<string> _traceMessages;

		// Token: 0x040002B2 RID: 690
		private readonly object _lock;
	}
}

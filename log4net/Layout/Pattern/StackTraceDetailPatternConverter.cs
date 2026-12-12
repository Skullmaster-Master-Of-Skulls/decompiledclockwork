using System;
using System.Text;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	/// <summary>
	/// Write the caller stack frames to the output
	/// </summary>
	/// <remarks>
	/// <para>
	/// Writes the <see cref="P:log4net.Core.LocationInfo.StackFrames" /> to the output writer, using format:
	/// type3.MethodCall3(type param,...) &gt; type2.MethodCall2(type param,...) &gt; type1.MethodCall1(type param,...)
	/// </para>
	/// </remarks>
	/// <author>Adam Davies</author>
	// Token: 0x020000A1 RID: 161
	internal class StackTraceDetailPatternConverter : StackTracePatternConverter
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x0000F4B4 File Offset: 0x0000D6B4
		internal override string GetMethodInformation(MethodItem method)
		{
			string text = "";
			try
			{
				string text2 = "";
				string[] parameters = method.Parameters;
				StringBuilder stringBuilder = new StringBuilder();
				if (parameters != null && parameters.GetUpperBound(0) > 0)
				{
					for (int i = 0; i <= parameters.GetUpperBound(0); i++)
					{
						stringBuilder.AppendFormat("{0}, ", parameters[i]);
					}
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Remove(stringBuilder.Length - 2, 2);
					text2 = stringBuilder.ToString();
				}
				text = base.GetMethodInformation(method) + "(" + text2 + ")";
			}
			catch (Exception ex)
			{
				LogLog.Error(StackTraceDetailPatternConverter.declaringType, "An exception ocurred while retreiving method information.", ex);
			}
			return text;
		}

		/// <summary>
		/// The fully qualified type of the StackTraceDetailPatternConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000205 RID: 517
		private static readonly Type declaringType = typeof(StackTracePatternConverter);
	}
}

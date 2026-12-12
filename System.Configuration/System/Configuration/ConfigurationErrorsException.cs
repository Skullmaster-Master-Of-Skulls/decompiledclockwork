using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration.Internal;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	/// <summary>The exception that is thrown when a configuration error has occurred.</summary>
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class ConfigurationErrorsException : ConfigurationException
	{
		// Token: 0x060001DD RID: 477 RVA: 0x0000F253 File Offset: 0x0000D453
		private void Init(string filename, int line)
		{
			base.HResult = -2146232062;
			if (line == -1)
			{
				line = 0;
			}
			this._firstFilename = filename;
			this._firstLine = line;
		}

		/// <summary>Initializes a new instance of a <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="message">A message that describes why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		/// <param name="inner">The inner exception that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <param name="filename">The path to the configuration file that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <param name="line">The line number within the configuration file at which this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		// Token: 0x060001DE RID: 478 RVA: 0x0000F275 File Offset: 0x0000D475
		public ConfigurationErrorsException(string message, Exception inner, string filename, int line)
			: base(message, inner)
		{
			this.Init(filename, line);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		// Token: 0x060001DF RID: 479 RVA: 0x0000F288 File Offset: 0x0000D488
		public ConfigurationErrorsException()
			: this(null, null, null, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="message">A message that describes why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		// Token: 0x060001E0 RID: 480 RVA: 0x0000F294 File Offset: 0x0000D494
		public ConfigurationErrorsException(string message)
			: this(message, null, null, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="message">A message that describes why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		/// <param name="inner">The exception that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		// Token: 0x060001E1 RID: 481 RVA: 0x0000F2A0 File Offset: 0x0000D4A0
		public ConfigurationErrorsException(string message, Exception inner)
			: this(message, inner, null, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="message">A message that describes why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		/// <param name="filename">The path to the configuration file that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <param name="line">The line number within the configuration file at which this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		// Token: 0x060001E2 RID: 482 RVA: 0x0000F2AC File Offset: 0x0000D4AC
		public ConfigurationErrorsException(string message, string filename, int line)
			: this(message, null, filename, line)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="message">A message that describes why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> object that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		// Token: 0x060001E3 RID: 483 RVA: 0x0000F2B8 File Offset: 0x0000D4B8
		public ConfigurationErrorsException(string message, XmlNode node)
			: this(message, null, ConfigurationErrorsException.GetUnsafeFilename(node), ConfigurationErrorsException.GetLineNumber(node))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="message">A message that describes why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		/// <param name="inner">The inner exception that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> object that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		// Token: 0x060001E4 RID: 484 RVA: 0x0000F2CE File Offset: 0x0000D4CE
		public ConfigurationErrorsException(string message, Exception inner, XmlNode node)
			: this(message, inner, ConfigurationErrorsException.GetUnsafeFilename(node), ConfigurationErrorsException.GetLineNumber(node))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="message">A message that describes why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> object that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		// Token: 0x060001E5 RID: 485 RVA: 0x0000F2E4 File Offset: 0x0000D4E4
		public ConfigurationErrorsException(string message, XmlReader reader)
			: this(message, null, ConfigurationErrorsException.GetUnsafeFilename(reader), ConfigurationErrorsException.GetLineNumber(reader))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="message">A message that describes why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</param>
		/// <param name="inner">The inner exception that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> object that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		// Token: 0x060001E6 RID: 486 RVA: 0x0000F2FA File Offset: 0x0000D4FA
		public ConfigurationErrorsException(string message, Exception inner, XmlReader reader)
			: this(message, inner, ConfigurationErrorsException.GetUnsafeFilename(reader), ConfigurationErrorsException.GetLineNumber(reader))
		{
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000F310 File Offset: 0x0000D510
		internal ConfigurationErrorsException(string message, IConfigErrorInfo errorInfo)
			: this(message, null, ConfigurationErrorsException.GetUnsafeConfigErrorInfoFilename(errorInfo), ConfigurationErrorsException.GetConfigErrorInfoLineNumber(errorInfo))
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000F326 File Offset: 0x0000D526
		internal ConfigurationErrorsException(string message, Exception inner, IConfigErrorInfo errorInfo)
			: this(message, inner, ConfigurationErrorsException.GetUnsafeConfigErrorInfoFilename(errorInfo), ConfigurationErrorsException.GetConfigErrorInfoLineNumber(errorInfo))
		{
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000F33C File Offset: 0x0000D53C
		internal ConfigurationErrorsException(ConfigurationException e)
			: this(ConfigurationErrorsException.GetBareMessage(e), ConfigurationErrorsException.GetInnerException(e), ConfigurationErrorsException.GetUnsafeFilename(e), ConfigurationErrorsException.GetLineNumber(e))
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000F35C File Offset: 0x0000D55C
		internal ConfigurationErrorsException(ICollection<ConfigurationException> coll)
			: this(ConfigurationErrorsException.GetFirstException(coll))
		{
			if (coll.Count > 1)
			{
				this._errors = new ConfigurationException[coll.Count];
				coll.CopyTo(this._errors, 0);
			}
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000F394 File Offset: 0x0000D594
		internal ConfigurationErrorsException(ArrayList coll)
			: this((ConfigurationException)((coll.Count > 0) ? coll[0] : null))
		{
			if (coll.Count > 1)
			{
				this._errors = new ConfigurationException[coll.Count];
				coll.CopyTo(this._errors, 0);
				foreach (ConfigurationException obj in this._errors)
				{
					ConfigurationException ex = (ConfigurationException)obj;
				}
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000F408 File Offset: 0x0000D608
		private static ConfigurationException GetFirstException(ICollection<ConfigurationException> coll)
		{
			using (IEnumerator<ConfigurationException> enumerator = coll.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000F450 File Offset: 0x0000D650
		private static string GetBareMessage(ConfigurationException e)
		{
			if (e != null)
			{
				return e.BareMessage;
			}
			return null;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000F45D File Offset: 0x0000D65D
		private static Exception GetInnerException(ConfigurationException e)
		{
			if (e != null)
			{
				return e.InnerException;
			}
			return null;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000F46A File Offset: 0x0000D66A
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		private static string GetUnsafeFilename(ConfigurationException e)
		{
			if (e != null)
			{
				return e.Filename;
			}
			return null;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000F477 File Offset: 0x0000D677
		private static int GetLineNumber(ConfigurationException e)
		{
			if (e != null)
			{
				return e.Line;
			}
			return 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationErrorsException" /> class.</summary>
		/// <param name="info">The object that holds the information to deserialize.</param>
		/// <param name="context">Contextual information about the source or destination.</param>
		/// <exception cref="T:System.InvalidOperationException">The current type is not a <see cref="T:System.Configuration.ConfigurationException" /> or a <see cref="T:System.Configuration.ConfigurationErrorsException" />.</exception>
		// Token: 0x060001F1 RID: 497 RVA: 0x0000F484 File Offset: 0x0000D684
		protected ConfigurationErrorsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			string @string = info.GetString("firstFilename");
			int @int = info.GetInt32("firstLine");
			this.Init(@string, @int);
			int int2 = info.GetInt32("count");
			if (int2 != 0)
			{
				this._errors = new ConfigurationException[int2];
				for (int i = 0; i < int2; i++)
				{
					string text = i.ToString(CultureInfo.InvariantCulture);
					string string2 = info.GetString(text + "_errors_type");
					Type type = Type.GetType(string2, true);
					if (type != typeof(ConfigurationException) && type != typeof(ConfigurationErrorsException))
					{
						throw ExceptionUtil.UnexpectedError("ConfigurationErrorsException");
					}
					this._errors[i] = (ConfigurationException)info.GetValue(text + "_errors", type);
				}
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the file name and line number at which this configuration exception occurred.</summary>
		/// <param name="info">The object that holds the information to be serialized.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x060001F2 RID: 498 RVA: 0x0000F56C File Offset: 0x0000D76C
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			int num = 0;
			base.GetObjectData(info, context);
			info.AddValue("firstFilename", this.Filename);
			info.AddValue("firstLine", this.Line);
			if (this._errors != null && this._errors.Length > 1)
			{
				num = this._errors.Length;
				for (int i = 0; i < this._errors.Length; i++)
				{
					string text = i.ToString(CultureInfo.InvariantCulture);
					info.AddValue(text + "_errors", this._errors[i]);
					info.AddValue(text + "_errors_type", this._errors[i].GetType());
				}
			}
			info.AddValue("count", num);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000F624 File Offset: 0x0000D824
		internal void SetFileAndLine(string filename, int line)
		{
			this._firstFilename = filename;
			this._firstLine = Math.Max(line, 0);
		}

		/// <summary>Gets an extended description of why this configuration exception was thrown.</summary>
		/// <returns>An extended description of why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</returns>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000F63C File Offset: 0x0000D83C
		public override string Message
		{
			get
			{
				string filename = this.Filename;
				if (!string.IsNullOrEmpty(filename))
				{
					if (this.Line != 0)
					{
						return string.Concat(new string[]
						{
							this.BareMessage,
							" (",
							filename,
							" line ",
							this.Line.ToString(CultureInfo.CurrentCulture),
							")"
						});
					}
					return this.BareMessage + " (" + filename + ")";
				}
				else
				{
					if (this.Line != 0)
					{
						return this.BareMessage + " (line " + this.Line.ToString("G", CultureInfo.CurrentCulture) + ")";
					}
					return this.BareMessage;
				}
			}
		}

		/// <summary>Gets a description of why this configuration exception was thrown.</summary>
		/// <returns>A description of why this <see cref="T:System.Configuration.ConfigurationErrorsException" /> was thrown.</returns>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000F6FA File Offset: 0x0000D8FA
		public override string BareMessage
		{
			get
			{
				return base.BareMessage;
			}
		}

		/// <summary>Gets the path to the configuration file that caused this configuration exception to be thrown.</summary>
		/// <returns>The path to the configuration file that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> to be thrown.</returns>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000F702 File Offset: 0x0000D902
		public override string Filename
		{
			get
			{
				return ConfigurationErrorsException.SafeFilename(this._firstFilename);
			}
		}

		/// <summary>Gets the line number within the configuration file at which this configuration exception was thrown.</summary>
		/// <returns>The line number within the configuration file at which this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000F70F File Offset: 0x0000D90F
		public override int Line
		{
			get
			{
				return this._firstLine;
			}
		}

		/// <summary>Gets a collection of errors that detail the reasons this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object that contains errors that identify the reasons this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception was thrown.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000F718 File Offset: 0x0000D918
		public ICollection Errors
		{
			get
			{
				if (this._errors != null)
				{
					return this._errors;
				}
				ConfigurationErrorsException ex = new ConfigurationErrorsException(this.BareMessage, base.InnerException, this._firstFilename, this._firstLine);
				return new ConfigurationException[] { ex };
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000F75E File Offset: 0x0000D95E
		internal ICollection<ConfigurationException> ErrorsGeneric
		{
			get
			{
				return (ICollection<ConfigurationException>)this.Errors;
			}
		}

		/// <summary>Gets the line number within the configuration file that the internal <see cref="T:System.Xml.XmlNode" /> object represented when this configuration exception was thrown.</summary>
		/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> object that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <returns>The line number within the configuration file that contains the <see cref="T:System.Xml.XmlNode" /> object being parsed when this configuration exception was thrown.</returns>
		// Token: 0x060001FA RID: 506 RVA: 0x0000F76B File Offset: 0x0000D96B
		public static int GetLineNumber(XmlNode node)
		{
			return ConfigurationErrorsException.GetConfigErrorInfoLineNumber(node as IConfigErrorInfo);
		}

		/// <summary>Gets the path to the configuration file from which the internal <see cref="T:System.Xml.XmlNode" /> object was loaded when this configuration exception was thrown.</summary>
		/// <param name="node">The <see cref="T:System.Xml.XmlNode" /> object that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <returns>The path to the configuration file from which the internal <see cref="T:System.Xml.XmlNode" /> object was loaded when this configuration exception was thrown.</returns>
		// Token: 0x060001FB RID: 507 RVA: 0x0000F778 File Offset: 0x0000D978
		public static string GetFilename(XmlNode node)
		{
			return ConfigurationErrorsException.SafeFilename(ConfigurationErrorsException.GetUnsafeFilename(node));
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000F785 File Offset: 0x0000D985
		private static string GetUnsafeFilename(XmlNode node)
		{
			return ConfigurationErrorsException.GetUnsafeConfigErrorInfoFilename(node as IConfigErrorInfo);
		}

		/// <summary>Gets the line number within the configuration file that the internal <see cref="T:System.Xml.XmlReader" /> object was processing when this configuration exception was thrown.</summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> object that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <returns>The line number within the configuration file that the <see cref="T:System.Xml.XmlReader" /> object was accessing when the exception occurred.</returns>
		// Token: 0x060001FD RID: 509 RVA: 0x0000F76B File Offset: 0x0000D96B
		public static int GetLineNumber(XmlReader reader)
		{
			return ConfigurationErrorsException.GetConfigErrorInfoLineNumber(reader as IConfigErrorInfo);
		}

		/// <summary>Gets the path to the configuration file that the internal <see cref="T:System.Xml.XmlReader" /> was reading when this configuration exception was thrown.</summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> object that caused this <see cref="T:System.Configuration.ConfigurationErrorsException" /> exception to be thrown.</param>
		/// <returns>The path of the configuration file the internal <see cref="T:System.Xml.XmlReader" /> object was accessing when the exception occurred.</returns>
		// Token: 0x060001FE RID: 510 RVA: 0x0000F792 File Offset: 0x0000D992
		public static string GetFilename(XmlReader reader)
		{
			return ConfigurationErrorsException.SafeFilename(ConfigurationErrorsException.GetUnsafeFilename(reader));
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000F785 File Offset: 0x0000D985
		private static string GetUnsafeFilename(XmlReader reader)
		{
			return ConfigurationErrorsException.GetUnsafeConfigErrorInfoFilename(reader as IConfigErrorInfo);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000F79F File Offset: 0x0000D99F
		private static int GetConfigErrorInfoLineNumber(IConfigErrorInfo errorInfo)
		{
			if (errorInfo != null)
			{
				return errorInfo.LineNumber;
			}
			return 0;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000F7AC File Offset: 0x0000D9AC
		private static string GetUnsafeConfigErrorInfoFilename(IConfigErrorInfo errorInfo)
		{
			if (errorInfo != null)
			{
				return errorInfo.Filename;
			}
			return null;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000F7BC File Offset: 0x0000D9BC
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		private static string ExtractFileNameWithAssert(string filename)
		{
			string fullPath = Path.GetFullPath(filename);
			return Path.GetFileName(fullPath);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000F7D8 File Offset: 0x0000D9D8
		internal static string SafeFilename(string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				return filename;
			}
			if (StringUtil.StartsWithIgnoreCase(filename, "http:"))
			{
				return filename;
			}
			try
			{
				if (!Path.IsPathRooted(filename))
				{
					return filename;
				}
			}
			catch
			{
				return null;
			}
			try
			{
				string fullPath = Path.GetFullPath(filename);
			}
			catch (SecurityException)
			{
				try
				{
					filename = ConfigurationErrorsException.ExtractFileNameWithAssert(filename);
				}
				catch
				{
					filename = null;
				}
			}
			catch
			{
				filename = null;
			}
			return filename;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000F86C File Offset: 0x0000DA6C
		internal static string AlwaysSafeFilename(string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				return filename;
			}
			if (StringUtil.StartsWithIgnoreCase(filename, "http:"))
			{
				return filename;
			}
			try
			{
				if (!Path.IsPathRooted(filename))
				{
					return filename;
				}
			}
			catch
			{
				return null;
			}
			try
			{
				filename = ConfigurationErrorsException.ExtractFileNameWithAssert(filename);
			}
			catch
			{
				filename = null;
			}
			return filename;
		}

		// Token: 0x040001C0 RID: 448
		private const string HTTP_PREFIX = "http:";

		// Token: 0x040001C1 RID: 449
		private const string SERIALIZATION_PARAM_FILENAME = "firstFilename";

		// Token: 0x040001C2 RID: 450
		private const string SERIALIZATION_PARAM_LINE = "firstLine";

		// Token: 0x040001C3 RID: 451
		private const string SERIALIZATION_PARAM_ERROR_COUNT = "count";

		// Token: 0x040001C4 RID: 452
		private const string SERIALIZATION_PARAM_ERROR_DATA = "_errors";

		// Token: 0x040001C5 RID: 453
		private const string SERIALIZATION_PARAM_ERROR_TYPE = "_errors_type";

		// Token: 0x040001C6 RID: 454
		private string _firstFilename;

		// Token: 0x040001C7 RID: 455
		private int _firstLine;

		// Token: 0x040001C8 RID: 456
		private ConfigurationException[] _errors;
	}
}

using System;
using System.Resources;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Xml.XPath
{
	/// <summary>Provides the exception thrown when an error occurs while processing an XPath expression. </summary>
	// Token: 0x020002E2 RID: 738
	[Serializable]
	public class XPathException : SystemException
	{
		/// <summary>Uses the information in the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects to initialize a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains all the properties of an <see cref="T:System.Xml.XPath.XPathException" />. </param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object. </param>
		// Token: 0x06002C32 RID: 11314 RVA: 0x000E8F4C File Offset: 0x000E714C
		protected XPathException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.res = (string)info.GetValue("res", typeof(string));
			this.args = (string[])info.GetValue("args", typeof(string[]));
			string text = null;
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "version")
				{
					text = (string)serializationEntry.Value;
				}
			}
			if (text == null)
			{
				this.message = XPathException.CreateMessage(this.res, this.args);
				return;
			}
			this.message = null;
		}

		/// <summary>Streams all the <see cref="T:System.Xml.XPath.XPathException" /> properties into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class for the specified <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x06002C33 RID: 11315 RVA: 0x000E8FFD File Offset: 0x000E71FD
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("res", this.res);
			info.AddValue("args", this.args);
			info.AddValue("version", "2.0");
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class.</summary>
		// Token: 0x06002C34 RID: 11316 RVA: 0x000E9039 File Offset: 0x000E7239
		public XPathException()
			: this(string.Empty, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class with the specified exception message.</summary>
		/// <param name="message">The description of the error condition.</param>
		// Token: 0x06002C35 RID: 11317 RVA: 0x000E9047 File Offset: 0x000E7247
		public XPathException(string message)
			: this(message, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XPath.XPathException" /> class using the specified exception message and <see cref="T:System.Exception" /> object.</summary>
		/// <param name="message">The description of the error condition. </param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> that threw the <see cref="T:System.Xml.XPath.XPathException" />, if any. This value can be <see langword="null" />. </param>
		// Token: 0x06002C36 RID: 11318 RVA: 0x000E9051 File Offset: 0x000E7251
		public XPathException(string message, Exception innerException)
			: this("Xml_UserException", new string[] { message }, innerException)
		{
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000E9069 File Offset: 0x000E7269
		internal static XPathException Create(string res)
		{
			return new XPathException(res, null);
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x000E9072 File Offset: 0x000E7272
		internal static XPathException Create(string res, string arg)
		{
			return new XPathException(res, new string[] { arg });
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x000E9084 File Offset: 0x000E7284
		internal static XPathException Create(string res, string arg, string arg2)
		{
			return new XPathException(res, new string[] { arg, arg2 });
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x000E909A File Offset: 0x000E729A
		internal static XPathException Create(string res, string arg, Exception innerException)
		{
			return new XPathException(res, new string[] { arg }, innerException);
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x000E90AD File Offset: 0x000E72AD
		private XPathException(string res, string[] args)
			: this(res, args, null)
		{
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x000E90B8 File Offset: 0x000E72B8
		private XPathException(string res, string[] args, Exception inner)
			: base(XPathException.CreateMessage(res, args), inner)
		{
			base.HResult = -2146231997;
			this.res = res;
			this.args = args;
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x000E90E4 File Offset: 0x000E72E4
		private static string CreateMessage(string res, string[] args)
		{
			string text2;
			try
			{
				string text = Res.GetString(res, args);
				if (text == null)
				{
					text = "UNKNOWN(" + res + ")";
				}
				text2 = text;
			}
			catch (MissingManifestResourceException)
			{
				text2 = "UNKNOWN(" + res + ")";
			}
			return text2;
		}

		/// <summary>Gets the description of the error condition for this exception.</summary>
		/// <returns>The <see langword="string" /> description of the error condition for this exception.</returns>
		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002C3E RID: 11326 RVA: 0x000E9138 File Offset: 0x000E7338
		public override string Message
		{
			get
			{
				if (this.message != null)
				{
					return this.message;
				}
				return base.Message;
			}
		}

		// Token: 0x0400134C RID: 4940
		private string res;

		// Token: 0x0400134D RID: 4941
		private string[] args;

		// Token: 0x0400134E RID: 4942
		private string message;
	}
}

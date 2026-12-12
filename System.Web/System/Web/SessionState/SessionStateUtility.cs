using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Web.SessionState
{
	/// <summary>Provides helper methods used by session-state modules and session-state store providers to manage session information for an ASP.NET application. This class cannot be inherited.</summary>
	// Token: 0x02000135 RID: 309
	public static class SessionStateUtility
	{
		/// <summary>Gets or sets a serialization surrogate selector that is used for session serialization customization.</summary>
		/// <returns>A serialization surrogate selector.</returns>
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x00034629 File Offset: 0x00032829
		// (set) Token: 0x06001285 RID: 4741 RVA: 0x00034630 File Offset: 0x00032830
		public static ISurrogateSelector SerializationSurrogateSelector
		{
			[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
			get;
			[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
			set;
		}

		/// <summary>Executes the Session_OnEnd event defined in the Global.asax file for the ASP.NET application.</summary>
		/// <param name="session">The <see cref="T:System.Web.SessionState.IHttpSessionState" /> implementation instance for the session that has ended.</param>
		/// <param name="eventSource">The event source object to supply to the <see langword="Session_OnEnd" /> event.</param>
		/// <param name="eventArgs">The <see cref="T:System.EventArgs" /> object to supply to the <see langword="Session_OnEnd" /> event.</param>
		// Token: 0x06001286 RID: 4742 RVA: 0x00034638 File Offset: 0x00032838
		public static void RaiseSessionEnd(IHttpSessionState session, object eventSource, EventArgs eventArgs)
		{
			HttpApplicationFactory.EndSession(new HttpSessionState(session), eventSource, eventArgs);
		}

		/// <summary>Applies the session data to the context for the current request.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> object to which to add the <see cref="T:System.Web.SessionState.HttpSessionState" /> object.</param>
		/// <param name="container">The <see cref="T:System.Web.SessionState.IHttpSessionState" /> implementation instance to add to the specified HTTP context.</param>
		/// <exception cref="T:System.Web.HttpException">An <see cref="T:System.Web.SessionState.HttpSessionState" /> object for the current session has already been added to the specified <paramref name="context" />.</exception>
		// Token: 0x06001287 RID: 4743 RVA: 0x00034648 File Offset: 0x00032848
		public static void AddHttpSessionStateToContext(HttpContext context, IHttpSessionState container)
		{
			HttpSessionState httpSessionState = new HttpSessionState(container);
			try
			{
				context.Items.Add("AspSession", httpSessionState);
			}
			catch (ArgumentException)
			{
				throw new HttpException(SR.GetString("Cant_have_multiple_session_module"));
			}
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00034690 File Offset: 0x00032890
		internal static void AddHttpSessionStateModuleToContext(HttpContext context, SessionStateModule module, bool delayed)
		{
			context.AddHttpSessionStateModule(module, delayed);
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x0003469A File Offset: 0x0003289A
		internal static void RemoveHttpSessionStateFromContext(HttpContext context, bool delayed)
		{
			if (!delayed)
			{
				context.Items.Remove("AspSession");
			}
			context.RemoveHttpSessionStateModule();
		}

		/// <summary>Removes session data from the specified context.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> from which to remove session data.</param>
		// Token: 0x0600128A RID: 4746 RVA: 0x000346B5 File Offset: 0x000328B5
		public static void RemoveHttpSessionStateFromContext(HttpContext context)
		{
			SessionStateUtility.RemoveHttpSessionStateFromContext(context, false);
		}

		/// <summary>Retrieves session data from the context for the current request.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> from which to retrieve session data.</param>
		/// <returns>An <see cref="T:System.Web.SessionState.IHttpSessionState" /> implementation instance populated with session data from the current request.</returns>
		// Token: 0x0600128B RID: 4747 RVA: 0x000346BE File Offset: 0x000328BE
		public static IHttpSessionState GetHttpSessionStateFromContext(HttpContext context)
		{
			return context.Session.Container;
		}

		/// <summary>Gets a reference to the static objects collection for the specified context.</summary>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> from which to get the static objects collection.</param>
		/// <returns>An <see cref="T:System.Web.HttpStaticObjectsCollection" /> collection populated with the <see cref="P:System.Web.SessionState.HttpSessionState.StaticObjects" /> property value for the specified <see cref="T:System.Web.HttpContext" />.</returns>
		// Token: 0x0600128C RID: 4748 RVA: 0x000346CB File Offset: 0x000328CB
		public static HttpStaticObjectsCollection GetSessionStaticObjects(HttpContext context)
		{
			return context.Application.SessionStaticObjects.Clone();
		}

		/// <summary>Gets a value which indicates whether the session state is required for the specified <see cref="T:System.Web.HttpContext" />.</summary>
		/// <param name="context">Specifies the <see cref="T:System.Web.HttpContext" /> to check.</param>
		/// <returns>
		///   <see langword="true" /> if the session state is required; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600128D RID: 4749 RVA: 0x000346DD File Offset: 0x000328DD
		public static bool IsSessionStateRequired(HttpContext context)
		{
			return context.RequiresSessionState;
		}

		/// <summary>Gets a value which indicates whether the session state is read-only for the specified <see cref="T:System.Web.HttpContext" />.</summary>
		/// <param name="context">Specifies the <see cref="T:System.Web.HttpContext" /> to check.</param>
		/// <returns>
		///   <see langword="true" /> if the session state is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600128E RID: 4750 RVA: 0x000346E5 File Offset: 0x000328E5
		public static bool IsSessionStateReadOnly(HttpContext context)
		{
			return context.ReadOnlySessionState;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x000346ED File Offset: 0x000328ED
		internal static SessionStateStoreData CreateLegitStoreData(HttpContext context, ISessionStateItemCollection sessionItems, HttpStaticObjectsCollection staticObjects, int timeout)
		{
			if (sessionItems == null)
			{
				sessionItems = new SessionStateItemCollection();
			}
			if (staticObjects == null && context != null)
			{
				staticObjects = SessionStateUtility.GetSessionStaticObjects(context);
			}
			return new SessionStateStoreData(sessionItems, staticObjects, timeout);
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00034710 File Offset: 0x00032910
		[SecurityPermission(SecurityAction.Assert, SerializationFormatter = true)]
		internal static void Serialize(SessionStateStoreData item, Stream stream)
		{
			bool flag = true;
			bool flag2 = true;
			BinaryWriter binaryWriter = new BinaryWriter(stream);
			binaryWriter.Write(item.Timeout);
			if (item.Items == null || item.Items.Count == 0)
			{
				flag = false;
			}
			binaryWriter.Write(flag);
			if (item.StaticObjects == null || item.StaticObjects.NeverAccessed)
			{
				flag2 = false;
			}
			binaryWriter.Write(flag2);
			if (flag)
			{
				((SessionStateItemCollection)item.Items).Serialize(binaryWriter);
			}
			if (flag2)
			{
				item.StaticObjects.Serialize(binaryWriter);
			}
			binaryWriter.Write(byte.MaxValue);
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000347A0 File Offset: 0x000329A0
		[SecurityPermission(SecurityAction.Assert, SerializationFormatter = true)]
		internal static SessionStateStoreData Deserialize(HttpContext context, Stream stream)
		{
			int num;
			SessionStateItemCollection sessionStateItemCollection;
			HttpStaticObjectsCollection httpStaticObjectsCollection;
			try
			{
				BinaryReader binaryReader = new BinaryReader(stream);
				num = binaryReader.ReadInt32();
				bool flag = binaryReader.ReadBoolean();
				bool flag2 = binaryReader.ReadBoolean();
				if (flag)
				{
					sessionStateItemCollection = SessionStateItemCollection.Deserialize(binaryReader);
				}
				else
				{
					sessionStateItemCollection = new SessionStateItemCollection();
				}
				if (flag2)
				{
					httpStaticObjectsCollection = HttpStaticObjectsCollection.Deserialize(binaryReader);
				}
				else
				{
					httpStaticObjectsCollection = SessionStateUtility.GetSessionStaticObjects(context);
				}
				byte b = binaryReader.ReadByte();
				if (b != 255)
				{
					throw new HttpException(SR.GetString("Invalid_session_state"));
				}
			}
			catch (EndOfStreamException)
			{
				throw new HttpException(SR.GetString("Invalid_session_state"));
			}
			return new SessionStateStoreData(sessionStateItemCollection, httpStaticObjectsCollection, num);
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00034844 File Offset: 0x00032A44
		internal static void SerializeStoreData(SessionStateStoreData item, int initialStreamSize, out byte[] buf, out int length, bool compressionEnabled)
		{
			using (MemoryStream memoryStream = new MemoryStream(initialStreamSize))
			{
				SessionStateUtility.Serialize(item, memoryStream);
				if (compressionEnabled)
				{
					byte[] buffer = memoryStream.GetBuffer();
					int num = (int)memoryStream.Length;
					memoryStream.SetLength(0L);
					using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Compress, true))
					{
						deflateStream.Write(buffer, 0, num);
					}
					memoryStream.WriteByte(byte.MaxValue);
				}
				buf = memoryStream.GetBuffer();
				length = (int)memoryStream.Length;
			}
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x000348DC File Offset: 0x00032ADC
		internal static SessionStateStoreData DeserializeStoreData(HttpContext context, Stream stream, bool compressionEnabled)
		{
			if (compressionEnabled)
			{
				using (DeflateStream deflateStream = new DeflateStream(stream, CompressionMode.Decompress, true))
				{
					return SessionStateUtility.Deserialize(context, deflateStream);
				}
			}
			return SessionStateUtility.Deserialize(context, stream);
		}

		// Token: 0x04001472 RID: 5234
		internal const string SESSION_KEY = "AspSession";
	}
}

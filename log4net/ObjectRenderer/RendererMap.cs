using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Util;

namespace log4net.ObjectRenderer
{
	/// <summary>
	/// Map class objects to an <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Maintains a mapping between types that require special
	/// rendering and the <see cref="T:log4net.ObjectRenderer.IObjectRenderer" /> that
	/// is used to render them.
	/// </para>
	/// <para>
	/// The <see cref="M:FindAndRender(object)" /> method is used to render an
	/// <c>object</c> using the appropriate renderers defined in this map.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000B8 RID: 184
	public class RendererMap
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Default constructor.
		/// </para>
		/// </remarks>
		// Token: 0x06000535 RID: 1333 RVA: 0x00010AA2 File Offset: 0x0000ECA2
		public RendererMap()
		{
			this.m_map = Hashtable.Synchronized(new Hashtable());
		}

		/// <summary>
		/// Render <paramref name="obj" /> using the appropriate renderer.
		/// </summary>
		/// <param name="obj">the object to render to a string</param>
		/// <returns>the object rendered as a string</returns>
		/// <remarks>
		/// <para>
		/// This is a convenience method used to render an object to a string.
		/// The alternative method <see cref="M:FindAndRender(object,TextWriter)" />
		/// should be used when streaming output to a <see cref="T:System.IO.TextWriter" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000536 RID: 1334 RVA: 0x00010AC8 File Offset: 0x0000ECC8
		public string FindAndRender(object obj)
		{
			string text = obj as string;
			if (text != null)
			{
				return text;
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.FindAndRender(obj, stringWriter);
			return stringWriter.ToString();
		}

		/// <summary>
		/// Render <paramref name="obj" /> using the appropriate renderer.
		/// </summary>
		/// <param name="obj">the object to render to a string</param>
		/// <param name="writer">The writer to render to</param>
		/// <remarks>
		/// <para>
		/// Find the appropriate renderer for the type of the
		/// <paramref name="obj" /> parameter. This is accomplished by calling the
		/// <see cref="M:Get(Type)" /> method. Once a renderer is found, it is
		/// applied on the object <paramref name="obj" /> and the result is returned
		/// as a <see cref="T:System.String" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000537 RID: 1335 RVA: 0x00010AFC File Offset: 0x0000ECFC
		public void FindAndRender(object obj, TextWriter writer)
		{
			if (obj == null)
			{
				writer.Write(SystemInfo.NullText);
				return;
			}
			string text = obj as string;
			if (text != null)
			{
				writer.Write(text);
				return;
			}
			try
			{
				this.Get(obj.GetType()).RenderObject(this, obj, writer);
			}
			catch (Exception ex)
			{
				LogLog.Error(RendererMap.declaringType, "Exception while rendering object of type [" + obj.GetType().FullName + "]", ex);
				string text2 = "";
				if (obj != null && obj.GetType() != null)
				{
					text2 = obj.GetType().FullName;
				}
				writer.Write("<log4net.Error>Exception rendering object type [" + text2 + "]");
				if (ex != null)
				{
					string text3 = null;
					try
					{
						text3 = ex.ToString();
					}
					catch
					{
					}
					writer.Write("<stackTrace>" + text3 + "</stackTrace>");
				}
				writer.Write("</log4net.Error>");
			}
		}

		/// <summary>
		/// Gets the renderer for the specified object type
		/// </summary>
		/// <param name="obj">the object to lookup the renderer for</param>
		/// <returns>the renderer for <paramref name="obj" /></returns>
		/// <remarks>
		/// <param>
		/// Gets the renderer for the specified object type.
		/// </param>
		/// <param>
		/// Syntactic sugar method that calls <see cref="M:Get(Type)" /> 
		/// with the type of the object parameter.
		/// </param>
		/// </remarks>
		// Token: 0x06000538 RID: 1336 RVA: 0x00010BF4 File Offset: 0x0000EDF4
		public IObjectRenderer Get(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			return this.Get(obj.GetType());
		}

		/// <summary>
		/// Gets the renderer for the specified type
		/// </summary>
		/// <param name="type">the type to lookup the renderer for</param>
		/// <returns>the renderer for the specified type</returns>
		/// <remarks>
		/// <para>
		/// Returns the renderer for the specified type.
		/// If no specific renderer has been defined the
		/// <see cref="P:log4net.ObjectRenderer.RendererMap.DefaultRenderer" /> will be returned.
		/// </para>
		/// </remarks>
		// Token: 0x06000539 RID: 1337 RVA: 0x00010C08 File Offset: 0x0000EE08
		public IObjectRenderer Get(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			IObjectRenderer objectRenderer = (IObjectRenderer)this.m_cache[type];
			if (objectRenderer == null)
			{
				Type type2 = type;
				while (type2 != null)
				{
					objectRenderer = this.SearchTypeAndInterfaces(type2);
					if (objectRenderer != null)
					{
						break;
					}
					type2 = type2.BaseType;
				}
				if (objectRenderer == null)
				{
					objectRenderer = RendererMap.s_defaultRenderer;
				}
				this.m_cache[type] = objectRenderer;
			}
			return objectRenderer;
		}

		/// <summary>
		/// Internal function to recursively search interfaces
		/// </summary>
		/// <param name="type">the type to lookup the renderer for</param>
		/// <returns>the renderer for the specified type</returns>
		// Token: 0x0600053A RID: 1338 RVA: 0x00010C78 File Offset: 0x0000EE78
		private IObjectRenderer SearchTypeAndInterfaces(Type type)
		{
			IObjectRenderer objectRenderer = (IObjectRenderer)this.m_map[type];
			if (objectRenderer != null)
			{
				return objectRenderer;
			}
			foreach (Type type2 in type.GetInterfaces())
			{
				objectRenderer = this.SearchTypeAndInterfaces(type2);
				if (objectRenderer != null)
				{
					return objectRenderer;
				}
			}
			return null;
		}

		/// <summary>
		/// Get the default renderer instance
		/// </summary>
		/// <value>the default renderer</value>
		/// <remarks>
		/// <para>
		/// Get the default renderer
		/// </para>
		/// </remarks>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00010CCC File Offset: 0x0000EECC
		public IObjectRenderer DefaultRenderer
		{
			get
			{
				return RendererMap.s_defaultRenderer;
			}
		}

		/// <summary>
		/// Clear the map of renderers
		/// </summary>
		/// <remarks>
		/// <para>
		/// Clear the custom renderers defined by using
		/// <see cref="M:log4net.ObjectRenderer.RendererMap.Put(System.Type,log4net.ObjectRenderer.IObjectRenderer)" />. The <see cref="P:log4net.ObjectRenderer.RendererMap.DefaultRenderer" />
		/// cannot be removed.
		/// </para>
		/// </remarks>
		// Token: 0x0600053C RID: 1340 RVA: 0x00010CD3 File Offset: 0x0000EED3
		public void Clear()
		{
			this.m_map.Clear();
			this.m_cache.Clear();
		}

		/// <summary>
		/// Register an <see cref="T:log4net.ObjectRenderer.IObjectRenderer" /> for <paramref name="typeToRender" />. 
		/// </summary>
		/// <param name="typeToRender">the type that will be rendered by <paramref name="renderer" /></param>
		/// <param name="renderer">the renderer for <paramref name="typeToRender" /></param>
		/// <remarks>
		/// <para>
		/// Register an object renderer for a specific source type.
		/// This renderer will be returned from a call to <see cref="M:Get(Type)" />
		/// specifying the same <paramref name="typeToRender" /> as an argument.
		/// </para>
		/// </remarks>
		// Token: 0x0600053D RID: 1341 RVA: 0x00010CEB File Offset: 0x0000EEEB
		public void Put(Type typeToRender, IObjectRenderer renderer)
		{
			this.m_cache.Clear();
			if (typeToRender == null)
			{
				throw new ArgumentNullException("typeToRender");
			}
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer");
			}
			this.m_map[typeToRender] = renderer;
		}

		// Token: 0x04000235 RID: 565
		private static readonly Type declaringType = typeof(RendererMap);

		// Token: 0x04000236 RID: 566
		private Hashtable m_map;

		// Token: 0x04000237 RID: 567
		private Hashtable m_cache = new Hashtable();

		// Token: 0x04000238 RID: 568
		private static IObjectRenderer s_defaultRenderer = new DefaultRenderer();
	}
}

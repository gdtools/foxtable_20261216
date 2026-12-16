using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// HTTP服务端
	/// </summary>
	// Token: 0x020001EC RID: 492
	[o_00__("A0143")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class HttpListenter
	{
		// Token: 0x0600186C RID: 6252 RVA: 0x000ACBA4 File Offset: 0x000AADA4
		public HttpListenter()
		{
			this.o_O_00O_.oO_. = new Queue<RequestEventArgs>();
			this.OO._0O. = new Queue<RequestEventArgs>();
			this.o_O_00O_.oO_. = new List<RequestEventArgs>();
			this.O_0O.O0_. = new List<string>();
			this.OOO0_oooo.Oo0. = new List<string>();
			this.o_O_00O_.oO_. = new HashSet<string>();
			this.o_O_00O_.oO_. = new List<Oo0OOoO0oo0>();
			this.o_O_00O_.oO_. = new HttpListener();
			this.OOO0_oooo.Oo0..AddRange(".jpg,.gif,.png,.bmp,.wmf,.js,.css,.html,.htm,.zip,.rar,.txt,.json,.svg,.ttf,.woff,.woff2,.eot,.ico,.map,.doc,.docx,.xls,.xlsx,.pdf,.csv,.md".Split(new char[]
			{
				','
			}));
		}

		/// <summary>
		/// 开启服务
		/// </summary>
		// Token: 0x0600186D RID: 6253 RVA: 0x000ACC30 File Offset: 0x000AAE30
		public void Start()
		{
			if (!this.o_O_00O_.oO_..IsListening)
			{
				object obj = this.o_O_00O_.oO_.;
				lock (obj)
				{
					this.o_O_00O_.oO_..Clear();
				}
				this.O_0O.O0_. = false;
				try
				{
					this.o_O_00O_.oO_..Prefixes.Clear();
					try
					{
						foreach (string uriPrefix in this.Prefixes)
						{
							this.o_O_00O_.oO_..Prefixes.Add(uriPrefix);
						}
					}
					finally
					{
						HashSet<string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					this.o_O_00O_.oO_..Start();
					this.o_O_00O_.oO_..BeginGetContext(new AsyncCallback(this.O_0O.O0_.), this.o_O_00O_.oO_.);
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
					this.o_O_00O_.oO_. = new HttpListener();
				}
			}
		}

		/// <summary>
		/// 关闭服务
		/// </summary>
		// Token: 0x0600186E RID: 6254 RVA: 0x000ACD48 File Offset: 0x000AAF48
		public void Close()
		{
			object obj = this.o_O_00O_.oO_.;
			lock (obj)
			{
				this.o_O_00O_.oO_..Clear();
			}
			this.o_O_00O_.oO_..Clear();
			this.UserProcessHosts.Clear();
			this.O_0O.O0_. = true;
			this.Prefixes.Clear();
			this.o_O_00O_.oO_..Close();
			OO_00oOO.HttpServer = new HttpListenter();
		}

		/// <summary>
		/// 逻辑型，用于判断HppServer是否正在运
		/// </summary>
		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x000ACDCC File Offset: 0x000AAFCC
		public bool IsRunning
		{
			get
			{
				return this.o_O_00O_.oO_..IsListening;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x000ACDD9 File Offset: 0x000AAFD9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool IsSupported
		{
			get
			{
				return HttpListener.IsSupported;
			}
		}

		/// <summary>
		/// 集合，包括所有ttp服务
		/// </summary>
		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x000ACDE0 File Offset: 0x000AAFE0
		[o_00__("A0005")]
		public HashSet<string> Prefixes
		{
			get
			{
				return this.o_O_00O_.oO_.;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x000ACDE8 File Offset: 0x000AAFE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string> UserProcessHosts
		{
			get
			{
				return this.O_0O.O0_.;
			}
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x000ACDF0 File Offset: 0x000AAFF0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetDefaultEncoding(string host, string path, string Encoding)
		{
			if (Operators.CompareString(path, "", true) == 0)
			{
				path = "*";
			}
			Oo0OOoO0oo0 oo0OOoO0oo = new Oo0OOoO0oo0();
			oo0OOoO0oo.O.__0_oo_O_. = host;
			oo0OOoO0oo.ooo_.O0O_. = path;
			oo0OOoO0oo.OOoOo0.ooO_0. = Encoding;
			this.o_O_00O_.oO_..Add(oo0OOoO0oo);
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x000ACE39 File Offset: 0x000AB039
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetDefaultEncoding(string host, string Encoding)
		{
			this.SetDefaultEncoding(host, "*", Encoding);
		}

		/// <summary>
		/// 设置WEB文件默认目录位置
		/// </summary>
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x000ACE48 File Offset: 0x000AB048
		// (set) Token: 0x06001876 RID: 6262 RVA: 0x000ACE50 File Offset: 0x000AB050
		[o_00__("A0276")]
		public string WebPath
		{
			get
			{
				return this.o_O_00O_.oO_.;
			}
			set
			{
				this.o_O_00O_.oO_. = value;
			}
		}

		/// <summary>
		/// WEB文件后缀名集合
		/// </summary>
		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x000ACE59 File Offset: 0x000AB059
		[o_00__("A0276")]
		public List<string> Extensions
		{
			get
			{
				return this.OOO0_oooo.Oo0.;
			}
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x000ACE64 File Offset: 0x000AB064
		private void <<EMPTY_NAME>>(IAsyncResult A_0)
		{
			if (!this.O_0O.O0_. && this.Prefixes.Count != 0 && this.o_O_00O_.oO_..IsListening && this.o_O_00O_.oO_..IsListening)
			{
				this.o_O_00O_.oO_..BeginGetContext(new AsyncCallback(this.O_0O.O0_.), this.o_O_00O_.oO_.);
				HttpListenerContext httpListenerContext = this.o_O_00O_.oO_..EndGetContext(A_0);
				HttpListenerRequest request = httpListenerContext.Request;
				HttpListenerResponse response = httpListenerContext.Response;
				object obj = this.o_O_00O_.oO_.;
				lock (obj)
				{
					if (Operators.CompareString(httpListenerContext.Request.RawUrl, "", true) <= 0 || Operators.CompareString(httpListenerContext.Request.RawUrl, "/favicon.ico", true) != 0)
					{
						this.o_O_00O_.oO_..Enqueue(new RequestEventArgs(httpListenerContext, this.WebPath, this.Extensions));
					}
				}
			}
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x000ACF64 File Offset: 0x000AB164
		private string <<EMPTY_NAME>>(HttpListenerRequest A_0)
		{
			return new StringBuilder().ToString();
		}

		// Token: 0x040009CF RID: 2511
		private HttpListener <<EMPTY_NAME>>;

		// Token: 0x040009D0 RID: 2512
		internal Queue<RequestEventArgs> <<EMPTY_NAME>>;

		// Token: 0x040009D1 RID: 2513
		internal Queue<RequestEventArgs> <<EMPTY_NAME>>;

		// Token: 0x040009D2 RID: 2514
		internal List<RequestEventArgs> <<EMPTY_NAME>>;

		// Token: 0x040009D3 RID: 2515
		private bool <<EMPTY_NAME>>;

		// Token: 0x040009D4 RID: 2516
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x040009D5 RID: 2517
		private string <<EMPTY_NAME>>;

		// Token: 0x040009D6 RID: 2518
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x040009D7 RID: 2519
		private HashSet<string> <<EMPTY_NAME>>;

		// Token: 0x040009D8 RID: 2520
		internal List<Oo0OOoO0oo0> <<EMPTY_NAME>>;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001DF RID: 479
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0143")]
	public class HttpListenter
	{
		// Token: 0x0600171D RID: 5917 RVA: 0x0009477C File Offset: 0x0009297C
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

		// Token: 0x0600171E RID: 5918 RVA: 0x00094808 File Offset: 0x00092A08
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

		// Token: 0x0600171F RID: 5919 RVA: 0x00094920 File Offset: 0x00092B20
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

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001720 RID: 5920 RVA: 0x000949A4 File Offset: 0x00092BA4
		public bool IsRunning
		{
			get
			{
				return this.o_O_00O_.oO_..IsListening;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x000949B1 File Offset: 0x00092BB1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool IsSupported
		{
			get
			{
				return HttpListener.IsSupported;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001722 RID: 5922 RVA: 0x000949B8 File Offset: 0x00092BB8
		[o_00__("A0005")]
		public HashSet<string> Prefixes
		{
			get
			{
				return this.o_O_00O_.oO_.;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001723 RID: 5923 RVA: 0x000949C0 File Offset: 0x00092BC0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string> UserProcessHosts
		{
			get
			{
				return this.O_0O.O0_.;
			}
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x000949C8 File Offset: 0x00092BC8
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

		// Token: 0x06001725 RID: 5925 RVA: 0x00094A11 File Offset: 0x00092C11
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetDefaultEncoding(string host, string Encoding)
		{
			this.SetDefaultEncoding(host, "*", Encoding);
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001726 RID: 5926 RVA: 0x00094A20 File Offset: 0x00092C20
		// (set) Token: 0x06001727 RID: 5927 RVA: 0x00094A28 File Offset: 0x00092C28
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

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x00094A31 File Offset: 0x00092C31
		[o_00__("A0276")]
		public List<string> Extensions
		{
			get
			{
				return this.OOO0_oooo.Oo0.;
			}
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x00094A3C File Offset: 0x00092C3C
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

		// Token: 0x0600172A RID: 5930 RVA: 0x00094B3C File Offset: 0x00092D3C
		private string <<EMPTY_NAME>>(HttpListenerRequest A_0)
		{
			return new StringBuilder().ToString();
		}

		// Token: 0x04000942 RID: 2370
		private HttpListener <<EMPTY_NAME>>;

		// Token: 0x04000943 RID: 2371
		internal Queue<RequestEventArgs> <<EMPTY_NAME>>;

		// Token: 0x04000944 RID: 2372
		internal Queue<RequestEventArgs> <<EMPTY_NAME>>;

		// Token: 0x04000945 RID: 2373
		internal List<RequestEventArgs> <<EMPTY_NAME>>;

		// Token: 0x04000946 RID: 2374
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000947 RID: 2375
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000948 RID: 2376
		private string <<EMPTY_NAME>>;

		// Token: 0x04000949 RID: 2377
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x0400094A RID: 2378
		private HashSet<string> <<EMPTY_NAME>>;

		// Token: 0x0400094B RID: 2379
		internal List<Oo0OOoO0oo0> <<EMPTY_NAME>>;
	}
}

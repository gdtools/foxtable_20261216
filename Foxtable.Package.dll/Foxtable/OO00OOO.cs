using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000BE RID: 190
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OO00OOO
	{
		// Token: 0x06000837 RID: 2103 RVA: 0x00037D4B File Offset: 0x00035F4B
		public OO00OOO(string A_0)
		{
			this.Oo.o00. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.O_000_0oo0O._. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.Oo.o00. = 30;
			this.o_oo0O.0.(A_0);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00037D82 File Offset: 0x00035F82
		public int <<EMPTY_NAME>>()
		{
			return this.Oo.o00.;
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00037D8A File Offset: 0x00035F8A
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.Oo.o00. = A_0;
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00037D93 File Offset: 0x00035F93
		internal string <<EMPTY_NAME>>()
		{
			return this.Oo.o00.;
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00037D9B File Offset: 0x00035F9B
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo.o00. = A_0;
			this.o_oo0O.0.();
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00037DAC File Offset: 0x00035FAC
		internal void <<EMPTY_NAME>>()
		{
			this.Oo.o00..Clear();
			this.O_000_0oo0O._..Clear();
			StringReader stringReader = new StringReader(this.o_.O0O_O0o0.());
			this.O_000_0oo0O._. = stringReader.ReadLine();
			Dictionary<string, string> dictionary = null;
			while (stringReader.Peek() != -1)
			{
				string text = stringReader.ReadLine();
				if (Operators.CompareString(text, "", true) > 0)
				{
					text = text.Trim();
				}
				if (Operators.CompareString(text.Trim(), "-FormData-", true) == 0)
				{
					dictionary = this.Oo.o00.;
				}
				else if (Operators.CompareString(text.Trim(), "-Cookies-", true) == 0)
				{
					dictionary = this.O_000_0oo0O._.;
				}
				else if (dictionary != null && Operators.CompareString(text, "", true) > 0)
				{
					string[] array = text.Split(new char[]
					{
						':'
					});
					if (array.Length == 2)
					{
						dictionary[array[0]] = array[1];
					}
				}
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00037E88 File Offset: 0x00036088
		internal HttpClient <<EMPTY_NAME>>()
		{
			HttpClient httpClient = new HttpClient(this.O_000_0oo0O._.);
			try
			{
				foreach (string key in this.Oo.o00..Keys)
				{
					httpClient.FormData[key] = this.Oo.o00.[key];
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (string key2 in this.O_000_0oo0O._..Keys)
				{
					httpClient.SCookies[key2] = this.O_000_0oo0O._.[key2];
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			if (this.o_.O0O_O0o0.() > 0)
			{
				httpClient.Timeout = this.o_.O0O_O0o0.();
				httpClient.ReadWriteTimeout = this.o_.O0O_O0o0.();
			}
			return httpClient;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00037F7C File Offset: 0x0003617C
		internal bool <<EMPTY_NAME>>()
		{
			this.Oo.o00. = false;
			HttpClient httpClient = this.o_.O0O_O0o0.();
			httpClient.FormData["Action"] = 9.ToString();
			string data = httpClient.GetData(true);
			if (httpClient.RCookies.ContainsKey("Error"))
			{
				throw new Exception(httpClient.RCookies["Error"]);
			}
			int num = -1;
			if (Operators.CompareString(data, "", true) > 0 && !int.TryParse(data, out num))
			{
				num = -1;
			}
			if (num >= 0 && Enum.IsDefined(typeof(DataServerTypeEnum), num))
			{
				this.Oo.o00. = (DataServerTypeEnum)num;
				this.Oo.o00. = true;
				return true;
			}
			throw new Exception("无法连接服务端数据源！");
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0003803C File Offset: 0x0003623C
		internal List<string> <<EMPTY_NAME>>()
		{
			HttpClient httpClient = this.o_.O0O_O0o0.();
			httpClient.FormData["Action"] = 10.ToString();
			string data = httpClient.GetData();
			List<string> list = new List<string>();
			if (Operators.CompareString(data, "", true) > 0)
			{
				list.AddRange(data.ToString().Split(new char[]
				{
					'|'
				}));
			}
			return list;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000380A4 File Offset: 0x000362A4
		public List<string> <<EMPTY_NAME>>()
		{
			HttpClient httpClient = this.o_.O0O_O0o0.();
			httpClient.FormData["Action"] = 11.ToString();
			string data = httpClient.GetData();
			List<string> list = new List<string>();
			if (Operators.CompareString(data, "", true) > 0)
			{
				list.AddRange(data.ToString().Split(new char[]
				{
					'|'
				}));
			}
			return list;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0003810C File Offset: 0x0003630C
		internal DataTable <<EMPTY_NAME>>(string A_0, bool A_1 = false)
		{
			string a_ = A_0;
			if (!A_1)
			{
				if (this.Oo.o00. == DataServerTypeEnum.Oracle)
				{
					a_ = "Select * From " + A_0;
				}
				else if (!A_0.StartsWith("["))
				{
					a_ = "Select * From [" + A_0 + "]";
				}
				else
				{
					a_ = "Select * From " + A_0;
				}
			}
			HttpClient httpClient = this.o_.O0O_O0o0.();
			httpClient.FormData["Action"] = 12.ToString();
			httpClient.Select = a_;
			return httpClient.GetBaseDataTable();
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00038190 File Offset: 0x00036390
		internal DataTable <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			HttpClient httpClient = this.o_.O0O_O0o0.();
			if (A_1)
			{
				httpClient.Select = A_0;
			}
			else
			{
				httpClient.FormData["DataTable"] = A_0;
			}
			httpClient.FormData["Action"] = 1.ToString();
			return httpClient.GetBaseDataTable();
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x000381E0 File Offset: 0x000363E0
		internal DataTable <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			HttpClient httpClient = this.o_.O0O_O0o0.();
			if (A_1)
			{
				httpClient.Select = A_0;
			}
			else
			{
				httpClient.FormData["DataTable"] = A_0;
			}
			httpClient.FormData["Action"] = 2.ToString();
			return httpClient.GetBaseDataTable();
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00038230 File Offset: 0x00036430
		internal Dictionary<string, string> <<EMPTY_NAME>>()
		{
			return this.Oo.o00.;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00038238 File Offset: 0x00036438
		internal Dictionary<string, string> <<EMPTY_NAME>>()
		{
			return this.O_000_0oo0O._.;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00038240 File Offset: 0x00036440
		public string <<EMPTY_NAME>>()
		{
			return this.O_000_0oo0O._.;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00038248 File Offset: 0x00036448
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O_000_0oo0O._. = A_0;
		}

		// Token: 0x040002CF RID: 719
		internal string <<EMPTY_NAME>>;

		// Token: 0x040002D0 RID: 720
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040002D1 RID: 721
		internal DataServerTypeEnum <<EMPTY_NAME>>;

		// Token: 0x040002D2 RID: 722
		private string <<EMPTY_NAME>>;

		// Token: 0x040002D3 RID: 723
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x040002D4 RID: 724
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x040002D5 RID: 725
		private int <<EMPTY_NAME>>;
	}
}

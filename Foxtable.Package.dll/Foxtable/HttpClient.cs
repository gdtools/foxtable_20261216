using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x020001E4 RID: 484
	[ComVisible(true)]
	[o_00__("A0163")]
	public class HttpClient
	{
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060017EC RID: 6124 RVA: 0x0009AC8E File Offset: 0x00098E8E
		// (set) Token: 0x060017ED RID: 6125 RVA: 0x0009AC96 File Offset: 0x00098E96
		public bool EncodeCookie { get; set; }

		// Token: 0x060017EE RID: 6126 RVA: 0x0009ACA0 File Offset: 0x00098EA0
		public HttpClient(string A_0)
		{
			this.o_.O0_OOO. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.OO0__O_._. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.o.O_0O_0_OO. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.o_.O0_OOO. = new HttpFilleCollection();
			this.O00.0_0o. = "utf-8";
			this.o.O_0O_0_OO. = "utf-8";
			this.oO0__O_.O0O. = -1;
			this.O00.0_0o. = -1;
			this.o.ooO0_O. = new Dictionary<string, string>();
			this.oO0__O_.O0O. = false;
			this.OOOOo._O. = "";
			this.o.0O_0O_. = true;
			this.o_000.oO_0oO0_. = true;
			this.EncodeCookie = true;
			this.ResponseHeaders = new NameValueCollection();
			if (!A_0.Trim().StartsWith("ws:", StringComparison.OrdinalIgnoreCase) && !A_0.Trim().StartsWith("wss:", StringComparison.OrdinalIgnoreCase))
			{
				this.oO0__O_.O0O. = (HttpWebRequest)WebRequest.Create(A_0);
				this.oO0__O_.O0O..ServicePoint.Expect100Continue = false;
			}
			this.o_.O0_OOO. = new Uri(A_0).Host;
			this.O_.OO_00O0o. = A_0;
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x0009ADAF File Offset: 0x00098FAF
		public void Reset()
		{
			this.oO0__O_.O0O. = (HttpWebRequest)WebRequest.Create(this.O_.OO_00O0o.);
			this.o.O_0O_0_OO..Clear();
			this.o_.O0_OOO. = new Uri(this.O_.OO_00O0o.).Host;
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x0009ADE8 File Offset: 0x00098FE8
		[o_00__("A0159")]
		public Dictionary<string, string> FormData
		{
			get
			{
				return this.o_.O0_OOO.;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060017F1 RID: 6129 RVA: 0x0009ADF0 File Offset: 0x00098FF0
		[o_00__("A0158")]
		public Dictionary<string, string> SCookies
		{
			get
			{
				return this.OO0__O_._.;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x0009ADF8 File Offset: 0x00098FF8
		[o_00__("A0158")]
		public Dictionary<string, string> RCookies
		{
			get
			{
				return this.o.O_0O_0_OO.;
			}
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0009AE00 File Offset: 0x00099000
		internal HttpClient <<EMPTY_NAME>>()
		{
			HttpClient httpClient = new HttpClient(this.O_.OO_00O0o.);
			try
			{
				foreach (string key in this.o_.O0_OOO..Keys)
				{
					httpClient.FormData[key] = this.o_.O0_OOO.[key];
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (string key2 in this.OO0__O_._..Keys)
				{
					httpClient.SCookies[key2] = this.OO0__O_._.[key2];
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			httpClient.Timeout = this.Timeout;
			httpClient.ReadWriteTimeout = this.Timeout;
			return httpClient;
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0009AEEC File Offset: 0x000990EC
		public HttpClient Clone()
		{
			HttpClient httpClient = new HttpClient(this.O_.OO_00O0o.);
			try
			{
				foreach (string key in this.o_.O0_OOO..Keys)
				{
					httpClient.FormData[key] = this.o_.O0_OOO.[key];
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (string key2 in this.OO0__O_._..Keys)
				{
					httpClient.SCookies[key2] = this.OO0__O_._.[key2];
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			try
			{
				foreach (string key3 in this.Files.Keys)
				{
					httpClient.Files.Add(key3, this.o_.O0_OOO.[key3]);
				}
			}
			finally
			{
				Dictionary<string, List<string>>.KeyCollection.Enumerator enumerator3;
				((IDisposable)enumerator3).Dispose();
			}
			try
			{
				foreach (string key4 in this.Headers.Keys)
				{
					httpClient.Headers.Add(key4, this.o.ooO0_O.[key4]);
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator4;
				((IDisposable)enumerator4).Dispose();
			}
			httpClient.Method = this.Method;
			httpClient.Timeout = this.Timeout;
			httpClient.SkipError = this.SkipError;
			httpClient.ReadWriteTimeout = this.ReadWriteTimeout;
			httpClient.Content = this.Content;
			httpClient.ContentType = this.ContentType;
			httpClient.UserAgent = this.UserAgent;
			httpClient.Accept = this.Accept;
			httpClient.RequestEncoding = this.RequestEncoding;
			httpClient.ResponseEncoding = this.ResponseEncoding;
			httpClient.EncodeCookie = this.EncodeCookie;
			httpClient.RunOnServer = this.RunOnServer;
			return httpClient;
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060017F5 RID: 6133 RVA: 0x0009B108 File Offset: 0x00099308
		[o_00__("A0161")]
		public HttpFilleCollection Files
		{
			get
			{
				return this.o_.O0_OOO.;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x0009B110 File Offset: 0x00099310
		// (set) Token: 0x060017F7 RID: 6135 RVA: 0x0009B118 File Offset: 0x00099318
		public string RequestEncoding
		{
			get
			{
				return this.O00.0_0o.;
			}
			set
			{
				this.O00.0_0o. = value;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x0009B121 File Offset: 0x00099321
		// (set) Token: 0x060017F9 RID: 6137 RVA: 0x0009B129 File Offset: 0x00099329
		public string ResponseEncoding
		{
			get
			{
				return this.o.O_0O_0_OO.;
			}
			set
			{
				this.o.O_0O_0_OO. = value;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x0009B132 File Offset: 0x00099332
		// (set) Token: 0x060017FB RID: 6139 RVA: 0x0009B13A File Offset: 0x0009933A
		public int Timeout
		{
			get
			{
				return this.oO0__O_.O0O.;
			}
			set
			{
				this.oO0__O_.O0O. = value;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0009B143 File Offset: 0x00099343
		// (set) Token: 0x060017FD RID: 6141 RVA: 0x0009B14B File Offset: 0x0009934B
		public string UserAgent
		{
			get
			{
				return this.o0o.OOO__O.;
			}
			set
			{
				this.o0o.OOO__O. = value;
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x0009B154 File Offset: 0x00099354
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x0009B15C File Offset: 0x0009935C
		public int ReadWriteTimeout
		{
			get
			{
				return this.O00.0_0o.;
			}
			set
			{
				this.O00.0_0o. = value;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0009B165 File Offset: 0x00099365
		// (set) Token: 0x06001801 RID: 6145 RVA: 0x0009B16D File Offset: 0x0009936D
		[o_00__("A0165")]
		public string Content
		{
			get
			{
				return this.o.ooO0_O.;
			}
			set
			{
				this.o.ooO0_O. = value;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0009B176 File Offset: 0x00099376
		// (set) Token: 0x06001803 RID: 6147 RVA: 0x0009B17E File Offset: 0x0009937E
		public string ContentType
		{
			get
			{
				return this.o0__0_.___Oo0.;
			}
			set
			{
				this.o0__0_.___Oo0. = value;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0009B187 File Offset: 0x00099387
		[o_00__("A0246")]
		public Dictionary<string, string> Headers
		{
			get
			{
				return this.o.ooO0_O.;
			}
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x0009B190 File Offset: 0x00099390
		[o_00__("0162")]
		public DataTable GetDataTable()
		{
			DataTable baseDataTable = this.GetBaseDataTable();
			DataTable result;
			if (baseDataTable != null)
			{
				DataTable dataTable = new DataTable(baseDataTable, null, null, null, null);
				dataTable.Oo0O._.();
				if (dataTable.BaseTable.ExtendedProperties.ContainsKey("HttpSelect"))
				{
					string a_ = dataTable.BaseTable.ExtendedProperties["HttpSelect"].ToString();
					DataTable dataTable2;
					string a_2 = (dataTable2 = dataTable).LoadFilter;
					DataTable dataTable3;
					string a_3 = (dataTable3 = dataTable).LoadTop;
					DataTable dataTable4 = dataTable;
					DataTable dataTable5 = dataTable;
					DataTable dataTable6;
					string a_4 = (dataTable6 = dataTable).LoadOrder;
					OooOOoOOo.O.o__.(a_, ref a_2, ref a_3, ref dataTable4.OO.O0O0o__., ref dataTable5.oo0O.0O., ref a_4);
					dataTable6.LoadOrder = a_4;
					dataTable3.LoadTop = a_3;
					dataTable2.LoadFilter = a_2;
					dataTable.O0_0oO.0o0_. = false;
				}
				result = dataTable;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0009B24C File Offset: 0x0009944C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataTable GetBaseDataTable()
		{
			DataSet dataSet = this.o0oO_o___O0.oo.();
			DataTable result;
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				DataTable dataTable = dataSet.Tables[0];
				dataSet.Tables.Remove(dataTable);
				dataSet.Dispose();
				dataTable.AcceptChanges();
				if (dataSet.Tables.Count > 0)
				{
					try
					{
						foreach (object obj in dataSet.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (Operators.CompareString(dataRow["Name"].ToString(), "UpdateColumns", true) == 0)
							{
								string[] collection = dataRow["Value"].ToString().Split(new char[]
								{
									'|'
								});
								List<string> list = new List<string>();
								list.AddRange(collection);
								dataTable.ExtendedProperties.Add("UpdateColumns", list);
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				dataSet.Tables.Clear();
				dataSet.Dispose();
				result = dataTable;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0009B37C File Offset: 0x0009957C
		internal DataSet <<EMPTY_NAME>>()
		{
			HttpWebResponse httpWebResponse = null;
			Stream stream = null;
			Stream stream2 = null;
			try
			{
				this.FormData.ContainsKey("Action");
				DataSet dataSet = new DataSet();
				if (this.o.o_0_0o0_oO. != null)
				{
					httpWebResponse = this.o.o_0_0o0_oO.;
				}
				else
				{
					this.oO.oOoO0oo0OOo.();
					httpWebResponse = (HttpWebResponse)this.oO0__O_.O0O..GetResponse();
					this.o0oO_o___O0.oo.(httpWebResponse);
				}
				if (this.RCookies.ContainsKey("Error"))
				{
					throw new Exception(this.RCookies["Error"]);
				}
				stream = httpWebResponse.GetResponseStream();
				stream2 = stream;
				if (httpWebResponse.Headers["Content-Encoding"] != null)
				{
					if (httpWebResponse.Headers["Content-Encoding"].Contains("gzip"))
					{
						stream = new GZipStream(stream, CompressionMode.Decompress, false);
					}
					else if (httpWebResponse.Headers["Content-Encoding"].Contains("deflate"))
					{
						stream = new DeflateStream(stream, CompressionMode.Decompress, false);
					}
				}
				dataSet.ReadXml(stream);
				dataSet.AcceptChanges();
				return dataSet;
			}
			catch (Exception ex)
			{
				if (ex is WebException)
				{
					WebException ex2 = (WebException)ex;
					if (ex2.Response is HttpWebResponse)
					{
						this.StatusCode = (int)((HttpWebResponse)ex2.Response).StatusCode;
						this.StatusDescription = ((HttpWebResponse)ex2.Response).StatusDescription;
						if (this.oO0__O_.O0O.)
						{
							return null;
						}
					}
				}
				if (!this.oO0__O_.O0O.)
				{
					O0_0_O__.o0OOo__._o.(ex, "");
				}
				else
				{
					this.RCookies["Error"] = ex.Message;
				}
			}
			finally
			{
				if (stream != null && stream != stream2)
				{
					stream.Dispose();
				}
				else if (stream2 != null)
				{
					stream2.Dispose();
				}
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
			}
			return null;
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x0009B570 File Offset: 0x00099770
		[o_00__("A0160")]
		public bool GetFile(string FileName)
		{
			HttpWebResponse httpWebResponse = null;
			Stream stream = null;
			Stream stream2 = null;
			FileStream fileStream = null;
			try
			{
				string parentPath = OO_00oOO.FileSys.GetParentPath(FileName);
				if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
				{
					OO_00oOO.FileSys.CreateDirectory(parentPath);
				}
				if (this.o.o_0_0o0_oO. != null)
				{
					httpWebResponse = this.o.o_0_0o0_oO.;
				}
				else
				{
					this.oO.oOoO0oo0OOo.();
					httpWebResponse = (HttpWebResponse)this.oO0__O_.O0O..GetResponse();
					this.o0oO_o___O0.oo.(httpWebResponse);
				}
				if (this.RCookies.ContainsKey("Error"))
				{
					throw new Exception(this.RCookies["Error"]);
				}
				if (this.RCookies.ContainsKey("IsNull"))
				{
					return false;
				}
				stream = httpWebResponse.GetResponseStream();
				stream2 = stream;
				if (httpWebResponse.Headers["Content-Encoding"] != null)
				{
					if (httpWebResponse.Headers["Content-Encoding"].Contains("gzip"))
					{
						stream = new GZipStream(stream, CompressionMode.Decompress, false);
					}
					else if (httpWebResponse.Headers["Content-Encoding"].Contains("deflate"))
					{
						stream = new DeflateStream(stream, CompressionMode.Decompress, false);
					}
				}
				byte[] array = new byte[513];
				int i = stream.Read(array, 0, array.Length);
				fileStream = new FileStream(FileName, FileMode.Create);
				while (i > 0)
				{
					fileStream.Write(array, 0, i);
					i = stream.Read(array, 0, array.Length);
				}
				return true;
			}
			catch (Exception ex)
			{
				if (ex is WebException)
				{
					WebException ex2 = (WebException)ex;
					if (ex2.Response is HttpWebResponse)
					{
						this.StatusCode = (int)((HttpWebResponse)ex2.Response).StatusCode;
						this.StatusDescription = ((HttpWebResponse)ex2.Response).StatusDescription;
						if (this.oO0__O_.O0O.)
						{
							return false;
						}
					}
				}
				if (!this.oO0__O_.O0O.)
				{
					O0_0_O__.o0OOo__._o.(ex, "");
				}
				else
				{
					this.RCookies["Error"] = ex.Message;
				}
			}
			finally
			{
				if (stream != null && stream != stream2)
				{
					stream.Dispose();
				}
				else if (stream2 != null)
				{
					stream2.Dispose();
				}
				if (fileStream != null)
				{
					fileStream.Dispose();
				}
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
			}
			return false;
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0009B7D8 File Offset: 0x000999D8
		public Task<bool> GetFileAsync(string FileName)
		{
			HttpClient.O0O0_0_ o0O0_0_ = default(HttpClient.O0O0_0_);
			o0O0_0_.OO.__O0OO0O. = this;
			o0O0_0_.OO.__O0OO0O. = FileName;
			o0O0_0_.OO.__O0OO0O. = -1;
			o0O0_0_.OO.__O0OO0O. = AsyncTaskMethodBuilder<bool>.Create();
			o0O0_0_.OO.__O0OO0O..Start<HttpClient.O0O0_0_>(ref o0O0_0_);
			return o0O0_0_.OO.__O0OO0O..Task;
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0009B82C File Offset: 0x00099A2C
		public Task<string> GetDataAsync()
		{
			HttpClient.O00_O___ooOo o00_O___ooOo = default(HttpClient.O00_O___ooOo);
			o00_O___ooOo.oo_.o0O_00. = this;
			o00_O___ooOo.oo_.o0O_00. = -1;
			o00_O___ooOo.oo_.o0O_00. = AsyncTaskMethodBuilder<string>.Create();
			o00_O___ooOo.oo_.o0O_00..Start<HttpClient.O00_O___ooOo>(ref o00_O___ooOo);
			return o00_O___ooOo.oo_.o0O_00..Task;
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0009B878 File Offset: 0x00099A78
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool GetMemStream(MemoryStream mem)
		{
			HttpWebResponse httpWebResponse = null;
			Stream stream = null;
			Stream stream2 = null;
			try
			{
				if (this.o.o_0_0o0_oO. != null)
				{
					httpWebResponse = this.o.o_0_0o0_oO.;
				}
				else
				{
					this.oO.oOoO0oo0OOo.();
					httpWebResponse = (HttpWebResponse)this.oO0__O_.O0O..GetResponse();
					this.o0oO_o___O0.oo.(httpWebResponse);
				}
				if (this.RCookies.ContainsKey("Error"))
				{
					throw new Exception(this.RCookies["Error"]);
				}
				stream = httpWebResponse.GetResponseStream();
				stream2 = stream;
				byte[] array = new byte[513];
				int i = stream.Read(array, 0, array.Length);
				if (i == 0)
				{
					stream.Close();
					return false;
				}
				while (i > 0)
				{
					mem.Write(array, 0, i);
					i = stream.Read(array, 0, array.Length);
				}
				return true;
			}
			catch (Exception ex)
			{
				if (ex is WebException)
				{
					WebException ex2 = (WebException)ex;
					if (ex2.Response is HttpWebResponse)
					{
						this.StatusCode = (int)((HttpWebResponse)ex2.Response).StatusCode;
						this.StatusDescription = ((HttpWebResponse)ex2.Response).StatusDescription;
						if (this.oO0__O_.O0O.)
						{
							return false;
						}
					}
				}
				if (!this.oO0__O_.O0O.)
				{
					O0_0_O__.o0OOo__._o.(ex, "");
				}
				else
				{
					this.RCookies["Error"] = ex.Message;
				}
			}
			finally
			{
				if (stream != null && stream != stream2)
				{
					stream.Dispose();
				}
				else if (stream2 != null)
				{
					stream2.Dispose();
				}
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
			}
			return false;
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x0009BA34 File Offset: 0x00099C34
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string GetMediaFile(string path, string NewName = null)
		{
			HttpWebResponse httpWebResponse = null;
			Stream stream = null;
			Stream stream2 = null;
			Stream stream3 = null;
			try
			{
				string text = path;
				if (!OO_00oOO.FileSys.DirectoryExists(path))
				{
					OO_00oOO.FileSys.CreateDirectory(path);
				}
				if (this.o.o_0_0o0_oO. != null)
				{
					httpWebResponse = this.o.o_0_0o0_oO.;
				}
				else
				{
					this.oO.oOoO0oo0OOo.();
					httpWebResponse = (HttpWebResponse)this.oO0__O_.O0O..GetResponse();
					this.o0oO_o___O0.oo.(httpWebResponse);
				}
				if (this.RCookies.ContainsKey("Error"))
				{
					throw new Exception(this.RCookies["Error"]);
				}
				string text2 = httpWebResponse.Headers["Content-disposition"];
				bool flag;
				if (NewName != null)
				{
					if (text2 != null && text2.ToLower().IndexOf("filename=") >= 0)
					{
						text = Path.Combine(text, NewName);
						flag = true;
					}
				}
				else if (text2 != null)
				{
					foreach (string text2 in text2.Split(new char[]
					{
						';'
					}))
					{
						text2 = text2.Trim();
						if (text2.StartsWith("filename="))
						{
							text2 = text2.Split(new char[]
							{
								'='
							})[1].Trim(new char[]
							{
								'"'
							});
							text = Path.Combine(text, text2);
							flag = true;
						}
					}
				}
				stream = httpWebResponse.GetResponseStream();
				stream2 = stream;
				if (httpWebResponse.Headers["Content-Encoding"] != null)
				{
					if (httpWebResponse.Headers["Content-Encoding"].Contains("gzip"))
					{
						stream = new GZipStream(stream, CompressionMode.Decompress, false);
					}
					else if (httpWebResponse.Headers["Content-Encoding"].Contains("deflate"))
					{
						stream = new DeflateStream(stream, CompressionMode.Decompress, false);
					}
				}
				byte[] array2 = new byte[513];
				int j = stream.Read(array2, 0, array2.Length);
				if (j == 0)
				{
					stream.Close();
					return "";
				}
				if (flag)
				{
					stream3 = new FileStream(text, FileMode.Create);
				}
				else
				{
					stream3 = new MemoryStream();
				}
				while (j > 0)
				{
					stream3.Write(array2, 0, j);
					j = stream.Read(array2, 0, array2.Length);
				}
				if (!flag)
				{
					text = Encoding.GetEncoding(this.o.O_0O_0_OO.).GetString(((MemoryStream)stream3).ToArray());
				}
				if (stream != httpWebResponse.GetResponseStream())
				{
					httpWebResponse.GetResponseStream().Close();
				}
				return text;
			}
			catch (Exception ex)
			{
				if (ex is WebException)
				{
					WebException ex2 = (WebException)ex;
					if (ex2.Response is HttpWebResponse)
					{
						this.StatusCode = (int)((HttpWebResponse)ex2.Response).StatusCode;
						this.StatusDescription = ((HttpWebResponse)ex2.Response).StatusDescription;
						if (this.oO0__O_.O0O.)
						{
							return "";
						}
					}
				}
				if (!this.oO0__O_.O0O.)
				{
					O0_0_O__.o0OOo__._o.(ex, "");
				}
				else
				{
					this.RCookies["Error"] = ex.Message;
				}
			}
			finally
			{
				if (stream != null && stream != stream2)
				{
					stream.Dispose();
				}
				else if (stream2 != null)
				{
					stream2.Dispose();
				}
				if (stream3 != null)
				{
					stream3.Dispose();
				}
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
			}
			return "";
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x0009BD94 File Offset: 0x00099F94
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string GetData(bool SkipErr)
		{
			HttpWebResponse httpWebResponse = null;
			Stream stream = null;
			Stream stream2 = null;
			MemoryStream memoryStream = null;
			try
			{
				Encoding encoding = Encoding.GetEncoding(this.o.O_0O_0_OO.);
				if (this.o.o_0_0o0_oO. != null)
				{
					httpWebResponse = this.o.o_0_0o0_oO.;
				}
				else
				{
					this.oO.oOoO0oo0OOo.();
					httpWebResponse = (HttpWebResponse)this.oO0__O_.O0O..GetResponse();
					this.o0oO_o___O0.oo.(httpWebResponse);
				}
				if (this.RCookies.ContainsKey("Error"))
				{
					throw new Exception(this.RCookies["Error"]);
				}
				memoryStream = new MemoryStream();
				stream = httpWebResponse.GetResponseStream();
				stream2 = stream;
				byte[] array = new byte[513];
				if (httpWebResponse.Headers["Content-Encoding"] != null)
				{
					if (httpWebResponse.Headers["Content-Encoding"].Contains("gzip"))
					{
						stream = new GZipStream(stream, CompressionMode.Decompress, false);
					}
					else if (httpWebResponse.Headers["Content-Encoding"].Contains("deflate"))
					{
						stream = new DeflateStream(stream, CompressionMode.Decompress, false);
					}
				}
				for (int i = stream.Read(array, 0, array.Length); i > 0; i = stream.Read(array, 0, array.Length))
				{
					memoryStream.Write(array, 0, i);
				}
				bool flag;
				if (memoryStream.Length >= 3L)
				{
					memoryStream.Position = 0L;
					if (memoryStream.Read(array, 0, 3) == 3 && array[0] == 239 && array[1] == 187 && array[2] == 191)
					{
						flag = true;
					}
				}
				string @string;
				if (flag)
				{
					@string = Encoding.UTF8.GetString(memoryStream.ToArray(), 3, (int)(memoryStream.Length - 3L));
				}
				else
				{
					@string = encoding.GetString(memoryStream.ToArray());
				}
				return @string;
			}
			catch (Exception ex)
			{
				if (ex is WebException)
				{
					WebException ex2 = (WebException)ex;
					if (ex2.Response is HttpWebResponse)
					{
						this.StatusCode = (int)((HttpWebResponse)ex2.Response).StatusCode;
						this.StatusDescription = ((HttpWebResponse)ex2.Response).StatusDescription;
						if (SkipErr || this.oO0__O_.O0O.)
						{
							return "";
						}
					}
				}
				if (SkipErr || this.oO0__O_.O0O.)
				{
					this.RCookies["Error"] = ex.Message;
				}
				else
				{
					O0_0_O__.o0OOo__._o.(ex, "");
				}
			}
			finally
			{
				if (stream != null && stream != stream2)
				{
					stream.Dispose();
				}
				else if (stream2 != null)
				{
					stream2.Dispose();
				}
				if (memoryStream != null)
				{
					memoryStream.Dispose();
				}
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
			}
			return "";
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0009C04C File Offset: 0x0009A24C
		[o_00__("A0294")]
		public string GetData()
		{
			return this.GetData(false);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0009C058 File Offset: 0x0009A258
		public Task<JObject> ReadOpenAiSseAsync(Action<string, string> chunkHandler = null, CancellationTokenSource SSECancellation = null)
		{
			HttpClient.oO00_0_ oO00_0_ = default(HttpClient.oO00_0_);
			oO00_0_.o0.o0O. = this;
			oO00_0_.o0.o0O. = chunkHandler;
			oO00_0_.o0.o0O. = SSECancellation;
			oO00_0_.o0.o0O. = -1;
			oO00_0_.oo_.o0O_00. = AsyncTaskMethodBuilder<JObject>.Create();
			oO00_0_.oo_.o0O_00..Start<HttpClient.oO00_0_>(ref oO00_0_);
			return oO00_0_.oo_.o0O_00..Task;
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0009C0B4 File Offset: 0x0009A2B4
		public Task<JObject> ReadOpenAiSseAsync(Action<string, string> chunkHandler = null)
		{
			HttpClient.o__0_o_0O__0 o__0_o_0O__ = default(HttpClient.o__0_o_0O__0);
			o__0_o_0O__.O00OO_o0o0.00O. = this;
			o__0_o_0O__.o0.o0O. = chunkHandler;
			o__0_o_0O__.o0.o0O. = -1;
			o__0_o_0O__.o0.o0O. = AsyncTaskMethodBuilder<JObject>.Create();
			o__0_o_0O__.o0.o0O..Start<HttpClient.o__0_o_0O__0>(ref o__0_o_0O__);
			return o__0_o_0O__.o0.o0O..Task;
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x0009C107 File Offset: 0x0009A307
		// (set) Token: 0x06001812 RID: 6162 RVA: 0x0009C10F File Offset: 0x0009A30F
		internal bool RunOnServer { get; set; }

		// Token: 0x06001813 RID: 6163 RVA: 0x0009C118 File Offset: 0x0009A318
		private void <<EMPTY_NAME>>(Action<string, string> A_0, string A_1, string A_2)
		{
			HttpClient.o_0Ooo_OOo0_ o_0Ooo_OOo0_ = new HttpClient.o_0Ooo_OOo0_();
			o_0Ooo_OOo0_.Oo_o.__. = A_0;
			o_0Ooo_OOo0_.Oo_o.__. = A_1;
			o_0Ooo_OOo0_.Oo_O_O.__. = A_2;
			if (o_0Ooo_OOo0_.Oo_o.__. != null)
			{
				if (this.RunOnServer)
				{
					o_0Ooo_OOo0_.Oo_o.__.(o_0Ooo_OOo0_.Oo_o.__., o_0Ooo_OOo0_.Oo_O_O.__.);
					return;
				}
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(o_0Ooo_OOo0_.Oo_o.__.));
			}
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x0009C180 File Offset: 0x0009A380
		private Task<JObject> <<EMPTY_NAME>>(Action<string, string> A_0)
		{
			HttpClient.o00_OO_Oo0O_o o00_OO_Oo0O_o = default(HttpClient.o00_OO_Oo0O_o);
			o00_OO_Oo0O_o.O00OO_o0o0.00O. = this;
			o00_OO_Oo0O_o.O00OO_o0o0.00O. = A_0;
			o00_OO_Oo0O_o.O00OO_o0o0.00O. = -1;
			o00_OO_Oo0O_o.O00OO_o0o0.00O. = AsyncTaskMethodBuilder<JObject>.Create();
			o00_OO_Oo0O_o.O00OO_o0o0.00O..Start<HttpClient.o00_OO_Oo0O_o>(ref o00_OO_Oo0O_o);
			return o00_OO_Oo0O_o.O00OO_o0o0.00O..Task;
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x0009C1D4 File Offset: 0x0009A3D4
		private void <<EMPTY_NAME>>(HttpWebResponse A_0)
		{
			int num;
			int num5;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IEnumerator enumerator = A_0.Cookies.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Cookie cookie = (Cookie)obj;
					IL_24:
					num2 = 3;
					this.RCookies.Add(OO_00oOO.Oo00Oo.oo00_.(cookie.Name), OO_00oOO.Oo00Oo.oo00_.(cookie.Value));
					IL_49:
					num2 = 4;
				}
				IL_53:
				num2 = 5;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_68:
				num2 = 6;
				this.LastModified = A_0.LastModified;
				IL_76:
				num2 = 7;
				this.ResponseContentType = A_0.ContentType;
				IL_84:
				num2 = 8;
				this.ResponseContentLength = A_0.ContentLength;
				IL_92:
				num2 = 9;
				this.StatusCode = (int)A_0.StatusCode;
				IL_A1:
				num2 = 10;
				this.StatusDescription = A_0.StatusDescription;
				IL_B0:
				num2 = 11;
				int num3 = A_0.Headers.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_C7:
					num2 = 12;
					this.ResponseHeaders.Add(A_0.Headers.Keys[i], A_0.Headers[i]);
					IL_F4:
					num2 = 13;
				}
				IL_103:
				goto IL_18D;
				IL_108:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_14E:
				goto IL_182;
				IL_150:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_160:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_150;
			}
			IL_182:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_18D:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x1700054D RID: 1357
		// (set) Token: 0x06001816 RID: 6166 RVA: 0x0009C394 File Offset: 0x0009A594
		internal string Select
		{
			set
			{
				this.FormData["Select"] = o__Oo__OOO0_.o__0__.o0o0O_.(value, "fox", "table");
			}
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x0009C3B8 File Offset: 0x0009A5B8
		private void <<EMPTY_NAME>>()
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this.Files.Count <= 0)
				{
					goto IL_24;
				}
				IL_17:
				num2 = 3;
				this.o._0Oo_oo_oO.();
				goto IL_3D8;
				IL_24:
				num2 = 5;
				string text = "";
				IL_2C:
				num2 = 6;
				Encoding encoding = Encoding.GetEncoding(this.O00.0_0o.);
				IL_3B:
				num2 = 7;
				if (this.Timeout <= 0)
				{
					goto IL_5F;
				}
				IL_46:
				num2 = 8;
				this.oO0__O_.O0O..Timeout = this.Timeout * 1000;
				IL_5F:
				num2 = 9;
				if (this.ReadWriteTimeout <= 0)
				{
					goto IL_85;
				}
				IL_6B:
				num2 = 10;
				this.oO0__O_.O0O..ReadWriteTimeout = this.ReadWriteTimeout * 1000;
				IL_85:
				num2 = 11;
				CookieContainer cookieContainer = new CookieContainer();
				IL_8F:
				num2 = 12;
				Dictionary<string, string>.KeyCollection.Enumerator enumerator = this.OO0__O_._..Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text2 = enumerator.Current;
					IL_AF:
					num2 = 13;
					Cookie cookie;
					if (this.EncodeCookie)
					{
						IL_BA:
						num2 = 14;
						cookie = new Cookie(OO_00oOO.Oo.__O_o_0.(text2), OO_00oOO.Oo.__O_o_0.(this.OO0__O_._.[text2]));
					}
					else
					{
						IL_DF:
						num2 = 16;
						cookie = new Cookie(OO_00oOO.Oo.__O_o_0.(text2), this.OO0__O_._.[text2]);
					}
					IL_FD:
					num2 = 17;
					cookie.Domain = this.o_.O0_OOO.;
					IL_10D:
					num2 = 18;
					cookieContainer.Add(cookie);
					IL_119:
					num2 = 19;
				}
				IL_125:
				num2 = 20;
				((IDisposable)enumerator).Dispose();
				IL_135:
				num2 = 21;
				this.oO0__O_.O0O..CookieContainer = cookieContainer;
				IL_145:
				num2 = 22;
				if (Operators.CompareString(this.Method, "", true) <= 0)
				{
					goto IL_1C8;
				}
				IL_15C:
				num2 = 23;
				this.oO0__O_.O0O..Method = this.Method;
				IL_170:
				num2 = 24;
				if (Operators.CompareString(this.ContentType, "", true) <= 0)
				{
					goto IL_19B;
				}
				IL_187:
				num2 = 25;
				this.oO0__O_.O0O..ContentType = this.ContentType;
				IL_19B:
				num2 = 26;
				if (Operators.CompareString(this.oO0__O_.O0O..Method, "post", true) != 0)
				{
					goto IL_321;
				}
				IL_1B9:
				num2 = 27;
				text = this.Content;
				goto IL_321;
				IL_1C8:
				num2 = 29;
				if (this.o_.O0_OOO..Count <= 0)
				{
					goto IL_2A2;
				}
				IL_1DC:
				num2 = 30;
				this.oO0__O_.O0O..Method = "post";
				IL_1EF:
				num2 = 31;
				this.oO0__O_.O0O..ContentType = "application/x-www-form-urlencoded; charset=" + this.O00.0_0o.;
				IL_20D:
				num2 = 32;
				Dictionary<string, string>.KeyCollection.Enumerator enumerator2 = this.o_.O0_OOO..Keys.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string text3 = enumerator2.Current;
					IL_22D:
					num2 = 33;
					text = string.Concat(new string[]
					{
						text,
						OO_00oOO.Oo.__O_o_0.(text3),
						"=",
						OO_00oOO.Oo.__O_o_0.(this.o_.O0_OOO.[text3]),
						"&"
					});
					IL_26F:
					num2 = 34;
				}
				IL_27B:
				num2 = 35;
				((IDisposable)enumerator2).Dispose();
				IL_28B:
				num2 = 36;
				text = text.Trim(new char[]
				{
					'&'
				});
				goto IL_321;
				IL_2A2:
				num2 = 38;
				if (Operators.CompareString(this.Content, "", true) <= 0)
				{
					goto IL_321;
				}
				IL_2B9:
				num2 = 39;
				this.oO0__O_.O0O..Method = "post";
				IL_2CC:
				num2 = 40;
				if (Operators.CompareString(this.ContentType, "", true) <= 0)
				{
					goto IL_2F9;
				}
				IL_2E3:
				num2 = 41;
				this.oO0__O_.O0O..ContentType = this.ContentType;
				goto IL_317;
				IL_2F9:
				num2 = 43;
				this.oO0__O_.O0O..ContentType = "text/plain; charset=" + this.O00.0_0o.;
				IL_317:
				num2 = 44;
				text = this.Content;
				IL_321:
				num2 = 45;
				this.ooo0.Ooo0o0.();
				IL_32A:
				num2 = 46;
				if (Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_3D8;
				}
				IL_33F:
				num2 = 47;
				MemoryStream memoryStream = new MemoryStream(encoding.GetBytes(text));
				IL_351:
				num2 = 48;
				byte[] array = new byte[51201];
				IL_360:
				num2 = 49;
				this.oO0__O_.O0O..ContentLength = memoryStream.Length;
				IL_375:
				num2 = 50;
				Stream requestStream = this.oO0__O_.O0O..GetRequestStream();
				IL_385:
				num2 = 51;
				int num3 = memoryStream.Read(array, 0, array.Length);
				for (;;)
				{
					IL_3BC:
					num2 = 53;
					if (num3 <= 0)
					{
						break;
					}
					IL_39A:
					num2 = 54;
					requestStream.Write(array, 0, num3);
					IL_3A9:
					num2 = 55;
					num3 = memoryStream.Read(array, 0, array.Length);
				}
				IL_3C4:
				num2 = 57;
				requestStream.Close();
				IL_3CE:
				num2 = 58;
				memoryStream.Dispose();
				IL_3D8:
				goto IL_516;
				IL_3DD:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_4D7:
				goto IL_50B;
				IL_4D9:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_4E9:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_4D9;
			}
			IL_50B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_516:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x0009C900 File Offset: 0x0009AB00
		private void <<EMPTY_NAME>>()
		{
			if (this.Headers.Count > 0)
			{
				try
				{
					foreach (string text in this.Headers.Keys)
					{
						string left = text;
						if (Operators.CompareString(left, "Accept", true) == 0)
						{
							this.oO0__O_.O0O..Accept = this.Headers[text];
						}
						else if (Operators.CompareString(left, "Expect", true) == 0)
						{
							this.oO0__O_.O0O..Expect = this.Headers[text];
						}
						else if (Operators.CompareString(left, "UserAgent", true) == 0)
						{
							this.oO0__O_.O0O..UserAgent = this.Headers[text];
						}
						else if (Operators.CompareString(left, "ContentType", true) == 0)
						{
							this.oO0__O_.O0O..ContentType = this.Headers[text];
						}
						else if (Operators.CompareString(left, "TransferEncoding", true) == 0)
						{
							this.oO0__O_.O0O..TransferEncoding = this.Headers[text];
						}
						else if (Operators.CompareString(left, "Connection", true) == 0)
						{
							this.oO0__O_.O0O..Connection = this.Headers[text];
						}
						else if (Operators.CompareString(left, "IfModifiedSince", true) == 0)
						{
							DateTime ifModifiedSince;
							if (DateTime.TryParse(this.Headers[text], out ifModifiedSince))
							{
								this.oO0__O_.O0O..IfModifiedSince = ifModifiedSince;
							}
						}
						else if (Operators.CompareString(left, "Referer", true) == 0)
						{
							this.oO0__O_.O0O..Referer = this.Headers[text];
						}
						else
						{
							this.oO0__O_.O0O..Headers.Add(text, this.Headers[text]);
						}
					}
				}
				finally
				{
					Dictionary<string, string>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			if (!string.IsNullOrEmpty(this.UserAgent))
			{
				this.oO0__O_.O0O..UserAgent = this.UserAgent;
			}
			if (!string.IsNullOrEmpty(this.Accept))
			{
				this.oO0__O_.O0O..Accept = this.Accept;
			}
			if (this.gzip)
			{
				this.oO0__O_.O0O..Headers.Add("Accept-Encoding", "gzip");
			}
			if (this.deflate)
			{
				this.oO0__O_.O0O..Headers.Add("Accept-Encoding", "deflate");
			}
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x0009CB64 File Offset: 0x0009AD64
		private void <<EMPTY_NAME>>()
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IL_09:
				num2 = 3;
				Encoding encoding = Encoding.GetEncoding(this.O00.0_0o.);
				IL_17:
				num2 = 4;
				this.oO0__O_.O0O..Headers.Add("charset", this.O00.0_0o.);
				IL_34:
				num2 = 5;
				if (this.Timeout <= 0)
				{
					goto IL_58;
				}
				IL_3F:
				num2 = 6;
				this.oO0__O_.O0O..Timeout = this.Timeout * 1000;
				IL_58:
				num2 = 7;
				if (this.ReadWriteTimeout <= 0)
				{
					goto IL_7C;
				}
				IL_63:
				num2 = 8;
				this.oO0__O_.O0O..ReadWriteTimeout = this.ReadWriteTimeout * 1000;
				IL_7C:
				num2 = 9;
				CookieContainer cookieContainer = new CookieContainer();
				IL_86:
				num2 = 10;
				if (this.OO0__O_._..Count <= 0)
				{
					goto IL_140;
				}
				IL_9A:
				num2 = 11;
				Dictionary<string, string>.KeyCollection.Enumerator enumerator = this.OO0__O_._..Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = enumerator.Current;
					IL_BA:
					num2 = 12;
					Cookie cookie;
					if (this.EncodeCookie)
					{
						IL_C5:
						num2 = 13;
						cookie = new Cookie(OO_00oOO.Oo.__O_o_0.(text), OO_00oOO.Oo.__O_o_0.(this.OO0__O_._.[text]));
					}
					else
					{
						IL_EA:
						num2 = 15;
						cookie = new Cookie(OO_00oOO.Oo.__O_o_0.(text), this.OO0__O_._.[text]);
					}
					IL_108:
					num2 = 16;
					cookie.Domain = this.o_.O0_OOO.;
					IL_118:
					num2 = 17;
					cookieContainer.Add(cookie);
					IL_124:
					num2 = 18;
				}
				IL_130:
				num2 = 19;
				((IDisposable)enumerator).Dispose();
				IL_140:
				num2 = 20;
				this.oO0__O_.O0O..CookieContainer = cookieContainer;
				IL_150:
				num2 = 21;
				this.ooo0.Ooo0o0.();
				IL_159:
				num2 = 22;
				string str = "----" + o00O_O.oo0.0o0_0.(34);
				IL_16F:
				num2 = 23;
				this.oO0__O_.O0O..ContentType = "multipart/form-data; boundary=" + str;
				IL_189:
				num2 = 24;
				this.oO0__O_.O0O..Method = "post";
				IL_19C:
				num2 = 25;
				Stream requestStream = this.oO0__O_.O0O..GetRequestStream();
				IL_1AC:
				num2 = 26;
				StringBuilder stringBuilder = new StringBuilder();
				IL_1B6:
				num2 = 27;
				Dictionary<string, string>.KeyCollection.Enumerator enumerator2 = this.o_.O0_OOO..Keys.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string text2 = enumerator2.Current;
					IL_1D6:
					num2 = 28;
					stringBuilder.AppendLine("--" + str);
					IL_1ED:
					num2 = 29;
					stringBuilder.AppendLine("Content-Disposition: form-data; name=\"" + text2 + "\"");
					IL_209:
					num2 = 30;
					stringBuilder.AppendLine();
					IL_214:
					num2 = 31;
					stringBuilder.AppendLine(this.o_.O0_OOO.[text2]);
					IL_22C:
					num2 = 32;
				}
				IL_238:
				num2 = 33;
				((IDisposable)enumerator2).Dispose();
				IL_248:
				num2 = 34;
				byte[] bytes = encoding.GetBytes(stringBuilder.ToString());
				IL_25A:
				num2 = 35;
				requestStream.Write(bytes, 0, bytes.Length);
				IL_26B:
				num2 = 36;
				Dictionary<string, List<string>>.KeyCollection.Enumerator enumerator3 = this.Files.Keys.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					string text3 = enumerator3.Current;
					IL_28E:
					num2 = 37;
					List<string>.Enumerator enumerator4 = this.Files[text3].GetEnumerator();
					while (enumerator4.MoveNext())
					{
						string path = enumerator4.Current;
						IL_2B3:
						num2 = 38;
						stringBuilder = new StringBuilder();
						IL_2BD:
						num2 = 39;
						stringBuilder.AppendLine("--" + str);
						IL_2D4:
						num2 = 40;
						stringBuilder.AppendLine(string.Concat(new string[]
						{
							"Content-Disposition: form-data; name=\"",
							text3,
							"\"; filename=\"",
							OO_00oOO.FileSys.GetName(path),
							"\""
						}));
						IL_316:
						num2 = 41;
						stringBuilder.AppendLine("Content-Type: application/octet-stream");
						IL_326:
						num2 = 42;
						stringBuilder.AppendLine();
						IL_331:
						num2 = 43;
						bytes = encoding.GetBytes(stringBuilder.ToString());
						IL_343:
						num2 = 44;
						requestStream.Write(bytes, 0, bytes.Length);
						IL_354:
						num2 = 45;
						FileStream fileStream = new FileStream(path, FileMode.Open);
						IL_361:
						num2 = 46;
						byte[] array = new byte[51201];
						IL_370:
						num2 = 47;
						int num3 = fileStream.Read(array, 0, array.Length);
						for (;;)
						{
							IL_3A7:
							num2 = 49;
							if (num3 <= 0)
							{
								break;
							}
							IL_385:
							num2 = 50;
							requestStream.Write(array, 0, num3);
							IL_394:
							num2 = 51;
							num3 = fileStream.Read(array, 0, array.Length);
						}
						IL_3AF:
						num2 = 53;
						fileStream.Close();
						IL_3B9:
						num2 = 54;
						bytes = encoding.GetBytes("\r\n");
						IL_3C9:
						num2 = 55;
						requestStream.Write(bytes, 0, bytes.Length);
						IL_3DA:
						num2 = 56;
					}
					IL_3E9:
					num2 = 57;
					((IDisposable)enumerator4).Dispose();
					IL_3F9:
					num2 = 58;
				}
				IL_408:
				num2 = 59;
				((IDisposable)enumerator3).Dispose();
				IL_418:
				num2 = 60;
				bytes = encoding.GetBytes("--" + str + "--\r\n");
				IL_434:
				num2 = 61;
				requestStream.Write(bytes, 0, bytes.Length);
				IL_445:
				num2 = 62;
				requestStream.Close();
				IL_44F:
				goto IL_59D;
				IL_454:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_55E:
				goto IL_592;
				IL_560:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_570:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_560;
			}
			IL_592:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_59D:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x0009D134 File Offset: 0x0009B334
		// (set) Token: 0x0600181B RID: 6171 RVA: 0x0009D13C File Offset: 0x0009B33C
		public DateTime LastModified { get; set; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x0009D145 File Offset: 0x0009B345
		// (set) Token: 0x0600181D RID: 6173 RVA: 0x0009D14D File Offset: 0x0009B34D
		public int StatusCode { get; set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x0009D156 File Offset: 0x0009B356
		// (set) Token: 0x0600181F RID: 6175 RVA: 0x0009D15E File Offset: 0x0009B35E
		public string StatusDescription { get; set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x0009D167 File Offset: 0x0009B367
		// (set) Token: 0x06001821 RID: 6177 RVA: 0x0009D16F File Offset: 0x0009B36F
		public string ResponseContentType { get; set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06001822 RID: 6178 RVA: 0x0009D178 File Offset: 0x0009B378
		// (set) Token: 0x06001823 RID: 6179 RVA: 0x0009D180 File Offset: 0x0009B380
		public long ResponseContentLength { get; set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001824 RID: 6180 RVA: 0x0009D189 File Offset: 0x0009B389
		// (set) Token: 0x06001825 RID: 6181 RVA: 0x0009D191 File Offset: 0x0009B391
		public NameValueCollection ResponseHeaders { get; set; }

		// Token: 0x06001826 RID: 6182 RVA: 0x0009D19C File Offset: 0x0009B39C
		[o_00__("A3278")]
		public bool GetInformation()
		{
			try
			{
				this.oO.oOoO0oo0OOo.();
				HttpWebResponse a_ = (HttpWebResponse)this.oO0__O_.O0O..GetResponse();
				this.o0oO_o___O0.oo.(a_);
				this.o.o_0_0o0_oO. = a_;
				return true;
			}
			catch (Exception ex)
			{
				if (ex is WebException)
				{
					WebException ex2 = (WebException)ex;
					if (ex2.Response is HttpWebResponse)
					{
						this.StatusCode = (int)((HttpWebResponse)ex2.Response).StatusCode;
						this.StatusDescription = ((HttpWebResponse)ex2.Response).StatusDescription;
						if (this.oO0__O_.O0O.)
						{
							return false;
						}
					}
				}
				if (!this.oO0__O_.O0O.)
				{
					O0_0_O__.o0OOo__._o.(ex, "");
				}
				else
				{
					this.RCookies["Error"] = ex.Message;
				}
			}
			return false;
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0009D27C File Offset: 0x0009B47C
		public void Close()
		{
			if (this.o.o_0_0o0_oO. != null)
			{
				this.o.o_0_0o0_oO..Close();
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001828 RID: 6184 RVA: 0x0009D291 File Offset: 0x0009B491
		// (set) Token: 0x06001829 RID: 6185 RVA: 0x0009D299 File Offset: 0x0009B499
		public string Accept
		{
			get
			{
				return this.o0O0_oo.O.;
			}
			set
			{
				this.o0O0_oo.O. = value;
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x0600182A RID: 6186 RVA: 0x0009D2A2 File Offset: 0x0009B4A2
		// (set) Token: 0x0600182B RID: 6187 RVA: 0x0009D2AA File Offset: 0x0009B4AA
		[o_00__("A0294")]
		public bool SkipError
		{
			get
			{
				return this.oO0__O_.O0O.;
			}
			set
			{
				this.oO0__O_.O0O. = value;
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x0009D2B3 File Offset: 0x0009B4B3
		// (set) Token: 0x0600182D RID: 6189 RVA: 0x0009D2BB File Offset: 0x0009B4BB
		public string Method
		{
			get
			{
				return this.OOOOo._O.;
			}
			set
			{
				this.OOOOo._O. = value;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x0009D2C4 File Offset: 0x0009B4C4
		// (set) Token: 0x0600182F RID: 6191 RVA: 0x0009D2CC File Offset: 0x0009B4CC
		public bool gzip
		{
			get
			{
				return this.o.0O_0O_.;
			}
			set
			{
				this.o.0O_0O_. = value;
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001830 RID: 6192 RVA: 0x0009D2D5 File Offset: 0x0009B4D5
		// (set) Token: 0x06001831 RID: 6193 RVA: 0x0009D2DD File Offset: 0x0009B4DD
		public bool deflate
		{
			get
			{
				return this.o_000.oO_0oO0_.;
			}
			set
			{
				this.o_000.oO_0oO0_. = true;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001832 RID: 6194 RVA: 0x0009D2E6 File Offset: 0x0009B4E6
		// (set) Token: 0x06001833 RID: 6195 RVA: 0x0009D2F3 File Offset: 0x0009B4F3
		public string Referer
		{
			get
			{
				return this.oO0__O_.O0O..Referer;
			}
			set
			{
				this.oO0__O_.O0O..Referer = value;
			}
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x0009D304 File Offset: 0x0009B504
		public Task<WsConnectResult> GetWebSocketAsync()
		{
			HttpClient.O_0O00 o_0O = default(HttpClient.O_0O00);
			o_0O.OO.__O0OO0O. = this;
			o_0O.OO.__O0OO0O. = -1;
			o_0O.Oo_o.__. = AsyncTaskMethodBuilder<WsConnectResult>.Create();
			o_0O.Oo_o.__..Start<HttpClient.O_0O00>(ref o_0O);
			return o_0O.Oo_o.__..Task;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x0009D34F File Offset: 0x0009B54F
		[CompilerGenerated]
		private string <<EMPTY_NAME>>()
		{
			return this.GetData();
		}

		// Token: 0x040009A0 RID: 2464
		private HttpWebRequest <<EMPTY_NAME>>;

		// Token: 0x040009A1 RID: 2465
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x040009A2 RID: 2466
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x040009A3 RID: 2467
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x040009A4 RID: 2468
		private HttpFilleCollection <<EMPTY_NAME>>;

		// Token: 0x040009A5 RID: 2469
		private string <<EMPTY_NAME>>;

		// Token: 0x040009A6 RID: 2470
		private string <<EMPTY_NAME>>;

		// Token: 0x040009A7 RID: 2471
		private string <<EMPTY_NAME>>;

		// Token: 0x040009A8 RID: 2472
		private int <<EMPTY_NAME>>;

		// Token: 0x040009A9 RID: 2473
		private int <<EMPTY_NAME>>;

		// Token: 0x040009AA RID: 2474
		private string <<EMPTY_NAME>>;

		// Token: 0x040009AB RID: 2475
		private string <<EMPTY_NAME>>;

		// Token: 0x040009AC RID: 2476
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x040009AD RID: 2477
		private string <<EMPTY_NAME>>;

		// Token: 0x040009AE RID: 2478
		private HttpWebResponse <<EMPTY_NAME>>;

		// Token: 0x040009AF RID: 2479
		private string <<EMPTY_NAME>>;

		// Token: 0x040009B0 RID: 2480
		private bool <<EMPTY_NAME>>;

		// Token: 0x040009B1 RID: 2481
		private string <<EMPTY_NAME>>;

		// Token: 0x040009B2 RID: 2482
		private bool <<EMPTY_NAME>>;

		// Token: 0x040009B3 RID: 2483
		private bool <<EMPTY_NAME>>;

		// Token: 0x040009B4 RID: 2484
		internal string <<EMPTY_NAME>>;

		// Token: 0x040009B5 RID: 2485
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040009B6 RID: 2486
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040009B7 RID: 2487
		private CancellationTokenSource <<EMPTY_NAME>>;

		// Token: 0x040009B8 RID: 2488
		[CompilerGenerated]
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040009B9 RID: 2489
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x040009BA RID: 2490
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009BB RID: 2491
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009BC RID: 2492
		[CompilerGenerated]
		private long <<EMPTY_NAME>>;

		// Token: 0x040009BD RID: 2493
		[CompilerGenerated]
		private NameValueCollection <<EMPTY_NAME>>;

		// Token: 0x020001E5 RID: 485
		[CompilerGenerated]
		internal sealed class OO0
		{
			// Token: 0x06001837 RID: 6199 RVA: 0x0009D35F File Offset: 0x0009B55F
			internal bool <<EMPTY_NAME>>()
			{
				return this.oO_.Oo_..GetFile(this.oO_.Oo_.);
			}

			// Token: 0x040009BE RID: 2494
			public string <<EMPTY_NAME>>;

			// Token: 0x040009BF RID: 2495
			public HttpClient <<EMPTY_NAME>>;
		}

		// Token: 0x020001E8 RID: 488
		[CompilerGenerated]
		internal sealed class o__oO00
		{
			// Token: 0x0600183D RID: 6205 RVA: 0x0009D55C File Offset: 0x0009B75C
			internal Task<JObject> <<EMPTY_NAME>>()
			{
				HttpClient.o__oO00.a a = default(HttpClient.o__oO00.a);
				a.OOo0.o0_O_o0. = this;
				a.OOo0.o0_O_o0. = -1;
				a.oO_.Oo_. = AsyncTaskMethodBuilder<JObject>.Create();
				a.oO_.Oo_..Start<HttpClient.o__oO00.a>(ref a);
				return a.oO_.Oo_..Task;
			}

			// Token: 0x040009C9 RID: 2505
			public Action<string, string> <<EMPTY_NAME>>;

			// Token: 0x040009CA RID: 2506
			public HttpClient <<EMPTY_NAME>>;
		}

		// Token: 0x020001EB RID: 491
		[CompilerGenerated]
		internal sealed class o__0Oo0o__
		{
			// Token: 0x06001843 RID: 6211 RVA: 0x0009D7A4 File Offset: 0x0009B9A4
			internal Task<JObject> <<EMPTY_NAME>>()
			{
				HttpClient.o__0Oo0o__.a a = default(HttpClient.o__0Oo0o__.a);
				a.Oo_o.__. = this;
				a.OOo0.o0_O_o0. = -1;
				a.OOo0.o0_O_o0. = AsyncTaskMethodBuilder<JObject>.Create();
				a.OOo0.o0_O_o0..Start<HttpClient.o__0Oo0o__.a>(ref a);
				return a.OOo0.o0_O_o0..Task;
			}

			// Token: 0x040009D5 RID: 2517
			public Action<string, string> <<EMPTY_NAME>>;

			// Token: 0x040009D6 RID: 2518
			public HttpClient <<EMPTY_NAME>>;
		}

		// Token: 0x020001EE RID: 494
		[CompilerGenerated]
		internal sealed class o_0Ooo_OOo0_
		{
			// Token: 0x06001849 RID: 6217 RVA: 0x0009D9DA File Offset: 0x0009BBDA
			internal void <<EMPTY_NAME>>()
			{
				this.Oo_o.__.(this.Oo_o.__., this.Oo_O_O.__.);
			}

			// Token: 0x040009E0 RID: 2528
			public Action<string, string> <<EMPTY_NAME>>;

			// Token: 0x040009E1 RID: 2529
			public string <<EMPTY_NAME>>;

			// Token: 0x040009E2 RID: 2530
			public string <<EMPTY_NAME>>;
		}
	}
}

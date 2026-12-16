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
	/// <summary>
	/// HTTP客户端类
	/// </summary>
	// Token: 0x020001F1 RID: 497
	[o_00__("A0163")]
	[ComVisible(true)]
	public class HttpClient
	{
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x000B30B6 File Offset: 0x000B12B6
		// (set) Token: 0x0600193C RID: 6460 RVA: 0x000B30BE File Offset: 0x000B12BE
		public bool EncodeCookie { get; set; }

		/// <summary>
		/// 服务端地址
		/// </summary>
		/// <param name="url"></param>
		// Token: 0x0600193D RID: 6461 RVA: 0x000B30C8 File Offset: 0x000B12C8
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

		/// <summary>
		/// 重新连接服务端
		/// </summary>
		// Token: 0x0600193E RID: 6462 RVA: 0x000B31D7 File Offset: 0x000B13D7
		public void Reset()
		{
			this.oO0__O_.O0O. = (HttpWebRequest)WebRequest.Create(this.O_.OO_00O0o.);
			this.o.O_0O_0_OO..Clear();
			this.o_.O0_OOO. = new Uri(this.O_.OO_00O0o.).Host;
		}

		/// <summary>
		/// 表单数据
		/// </summary>
		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x000B3210 File Offset: 0x000B1410
		[o_00__("A0159")]
		public Dictionary<string, string> FormData
		{
			get
			{
				return this.o_.O0_OOO.;
			}
		}

		/// <summary>
		/// 要发送到服务器的所有Cookie
		/// </summary>
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001940 RID: 6464 RVA: 0x000B3218 File Offset: 0x000B1418
		[o_00__("A0158")]
		public Dictionary<string, string> SCookies
		{
			get
			{
				return this.OO0__O_._.;
			}
		}

		/// <summary>
		/// 从服务器返回的所有Cookie
		/// </summary>
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001941 RID: 6465 RVA: 0x000B3220 File Offset: 0x000B1420
		[o_00__("A0158")]
		public Dictionary<string, string> RCookies
		{
			get
			{
				return this.o.O_0O_0_OO.;
			}
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x000B3228 File Offset: 0x000B1428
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

		// Token: 0x06001943 RID: 6467 RVA: 0x000B3314 File Offset: 0x000B1514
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

		/// <summary>
		/// 所有需要发送到服务器的文件
		/// </summary>
		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x000B3530 File Offset: 0x000B1730
		[o_00__("A0161")]
		public HttpFilleCollection Files
		{
			get
			{
				return this.o_.O0_OOO.;
			}
		}

		/// <summary>
		/// 字符型，用于设置向服务器发送数据时所使用的字符编码，默认为"utf-8"，一般无需设置
		/// </summary>
		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x000B3538 File Offset: 0x000B1738
		// (set) Token: 0x06001946 RID: 6470 RVA: 0x000B3540 File Offset: 0x000B1740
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

		/// <summary>
		/// 符型，用于设置解析收到的服务器数据时所采用的字符编码，默认为"utf-8"，一般无需设置
		/// </summary>
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x000B3549 File Offset: 0x000B1749
		// (set) Token: 0x06001948 RID: 6472 RVA: 0x000B3551 File Offset: 0x000B1751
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

		/// <summary>
		/// 整数型，用于设置获取服务器响应的超时时限，单位为秒，默认是100秒。
		/// </summary>
		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x000B355A File Offset: 0x000B175A
		// (set) Token: 0x0600194A RID: 6474 RVA: 0x000B3562 File Offset: 0x000B1762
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

		/// <summary>
		/// 获取或设置 User-agent HTTP 标头的值
		/// </summary>
		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x000B356B File Offset: 0x000B176B
		// (set) Token: 0x0600194C RID: 6476 RVA: 0x000B3573 File Offset: 0x000B1773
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

		/// <summary>
		/// 整数型，用于获取读写服务器数据的超时时限，单位为秒，默认是300秒
		/// </summary>
		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x000B357C File Offset: 0x000B177C
		// (set) Token: 0x0600194E RID: 6478 RVA: 0x000B3584 File Offset: 0x000B1784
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

		/// <summary>
		/// 字符型，用于设置要发送到服务器的数据
		/// </summary>
		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x000B358D File Offset: 0x000B178D
		// (set) Token: 0x06001950 RID: 6480 RVA: 0x000B3595 File Offset: 0x000B1795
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

		/// <summary>
		/// 字符型， 用于设置数据类型，默认为"text/plain"，一般无需设置
		/// </summary>
		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x000B359E File Offset: 0x000B179E
		// (set) Token: 0x06001952 RID: 6482 RVA: 0x000B35A6 File Offset: 0x000B17A6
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

		/// <summary>
		/// HTTP头，一般无需设置
		/// </summary>
		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x000B35AF File Offset: 0x000B17AF
		[o_00__("A0246")]
		public Dictionary<string, string> Headers
		{
			get
			{
				return this.o.ooO0_O.;
			}
		}

		/// <summary>
		/// 用于接收从服务器返回的DataTable
		/// </summary>
		// Token: 0x06001954 RID: 6484 RVA: 0x000B35B8 File Offset: 0x000B17B8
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

		// Token: 0x06001955 RID: 6485 RVA: 0x000B3674 File Offset: 0x000B1874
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

		// Token: 0x06001956 RID: 6486 RVA: 0x000B37A4 File Offset: 0x000B19A4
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

		/// <summary>
		///  用于接收从服务器返回的文件 
		/// </summary>
		/// <param name="FileName">将接收到的文件保存在本地的文件名，含路径</param>
		// Token: 0x06001957 RID: 6487 RVA: 0x000B3998 File Offset: 0x000B1B98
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

		// Token: 0x06001958 RID: 6488 RVA: 0x000B3C00 File Offset: 0x000B1E00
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

		// Token: 0x06001959 RID: 6489 RVA: 0x000B3C54 File Offset: 0x000B1E54
		public Task<string> GetDataAsync()
		{
			HttpClient.O00_O___ooOo o00_O___ooOo = default(HttpClient.O00_O___ooOo);
			o00_O___ooOo.oo_.o0O_00. = this;
			o00_O___ooOo.oo_.o0O_00. = -1;
			o00_O___ooOo.oo_.o0O_00. = AsyncTaskMethodBuilder<string>.Create();
			o00_O___ooOo.oo_.o0O_00..Start<HttpClient.O00_O___ooOo>(ref o00_O___ooOo);
			return o00_O___ooOo.oo_.o0O_00..Task;
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x000B3CA0 File Offset: 0x000B1EA0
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

		// Token: 0x0600195B RID: 6491 RVA: 0x000B3E5C File Offset: 0x000B205C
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

		// Token: 0x0600195C RID: 6492 RVA: 0x000B41BC File Offset: 0x000B23BC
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

		/// <summary>
		/// 用于接收从服务器返回的数据
		/// </summary>
		// Token: 0x0600195D RID: 6493 RVA: 0x000B4474 File Offset: 0x000B2674
		[o_00__("A0294")]
		public string GetData()
		{
			return this.GetData(false);
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x000B4480 File Offset: 0x000B2680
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

		// Token: 0x0600195F RID: 6495 RVA: 0x000B44DC File Offset: 0x000B26DC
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

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x000B452F File Offset: 0x000B272F
		// (set) Token: 0x06001961 RID: 6497 RVA: 0x000B4537 File Offset: 0x000B2737
		internal bool RunOnServer { get; set; }

		// Token: 0x06001962 RID: 6498 RVA: 0x000B4540 File Offset: 0x000B2740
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

		// Token: 0x06001963 RID: 6499 RVA: 0x000B45A8 File Offset: 0x000B27A8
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

		// Token: 0x06001964 RID: 6500 RVA: 0x000B45FC File Offset: 0x000B27FC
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

		// Token: 0x1700054E RID: 1358
		// (set) Token: 0x06001965 RID: 6501 RVA: 0x000B47BC File Offset: 0x000B29BC
		internal string Select
		{
			set
			{
				this.FormData["Select"] = o__Oo__OOO0_.o__0__.o0o0O_.(value, "fox", "table");
			}
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x000B47E0 File Offset: 0x000B29E0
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

		// Token: 0x06001967 RID: 6503 RVA: 0x000B4D28 File Offset: 0x000B2F28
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

		// Token: 0x06001968 RID: 6504 RVA: 0x000B4F8C File Offset: 0x000B318C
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

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001969 RID: 6505 RVA: 0x000B555C File Offset: 0x000B375C
		// (set) Token: 0x0600196A RID: 6506 RVA: 0x000B5564 File Offset: 0x000B3764
		public DateTime LastModified { get; set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x0600196B RID: 6507 RVA: 0x000B556D File Offset: 0x000B376D
		// (set) Token: 0x0600196C RID: 6508 RVA: 0x000B5575 File Offset: 0x000B3775
		public int StatusCode { get; set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x000B557E File Offset: 0x000B377E
		// (set) Token: 0x0600196E RID: 6510 RVA: 0x000B5586 File Offset: 0x000B3786
		public string StatusDescription { get; set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x000B558F File Offset: 0x000B378F
		// (set) Token: 0x06001970 RID: 6512 RVA: 0x000B5597 File Offset: 0x000B3797
		public string ResponseContentType { get; set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x000B55A0 File Offset: 0x000B37A0
		// (set) Token: 0x06001972 RID: 6514 RVA: 0x000B55A8 File Offset: 0x000B37A8
		public long ResponseContentLength { get; set; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x000B55B1 File Offset: 0x000B37B1
		// (set) Token: 0x06001974 RID: 6516 RVA: 0x000B55B9 File Offset: 0x000B37B9
		public NameValueCollection ResponseHeaders { get; set; }

		/// <summary>
		/// 提前获取内容信息，此方法执行之后并不会关闭和服务端的连
		/// </summary>
		// Token: 0x06001975 RID: 6517 RVA: 0x000B55C4 File Offset: 0x000B37C4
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

		/// <summary>
		/// 关闭连接
		/// </summary>
		// Token: 0x06001976 RID: 6518 RVA: 0x000B56A4 File Offset: 0x000B38A4
		public void Close()
		{
			if (this.o.o_0_0o0_oO. != null)
			{
				this.o.o_0_0o0_oO..Close();
			}
		}

		/// <summary>
		/// 获取或设置 Accept 标头的值
		/// </summary>
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001977 RID: 6519 RVA: 0x000B56B9 File Offset: 0x000B38B9
		// (set) Token: 0x06001978 RID: 6520 RVA: 0x000B56C1 File Offset: 0x000B38C1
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

		/// <summary>
		/// 是否跳过错误提示
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001979 RID: 6521 RVA: 0x000B56CA File Offset: 0x000B38CA
		// (set) Token: 0x0600197A RID: 6522 RVA: 0x000B56D2 File Offset: 0x000B38D2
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

		/// <summary>
		/// 字符串性，用于设置请求方式，通常无需设置，由HttpClient根据提交的内容自行决定
		/// </summary>
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x000B56DB File Offset: 0x000B38DB
		// (set) Token: 0x0600197C RID: 6524 RVA: 0x000B56E3 File Offset: 0x000B38E3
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

		/// <summary>
		/// 是否允许使用gzip压缩传输方式
		/// </summary>
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600197D RID: 6525 RVA: 0x000B56EC File Offset: 0x000B38EC
		// (set) Token: 0x0600197E RID: 6526 RVA: 0x000B56F4 File Offset: 0x000B38F4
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

		/// <summary>
		/// 是否允许使用deflate压缩传输方式
		/// </summary>
		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x0600197F RID: 6527 RVA: 0x000B56FD File Offset: 0x000B38FD
		// (set) Token: 0x06001980 RID: 6528 RVA: 0x000B5705 File Offset: 0x000B3905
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

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x000B570E File Offset: 0x000B390E
		// (set) Token: 0x06001982 RID: 6530 RVA: 0x000B571B File Offset: 0x000B391B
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

		// Token: 0x06001983 RID: 6531 RVA: 0x000B572C File Offset: 0x000B392C
		public Task<WsConnectResult> GetWebSocketAsync()
		{
			HttpClient.O_0O00 o_0O = default(HttpClient.O_0O00);
			o_0O.OO.__O0OO0O. = this;
			o_0O.OO.__O0OO0O. = -1;
			o_0O.Oo_o.__. = AsyncTaskMethodBuilder<WsConnectResult>.Create();
			o_0O.Oo_o.__..Start<HttpClient.O_0O00>(ref o_0O);
			return o_0O.Oo_o.__..Task;
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x000B5777 File Offset: 0x000B3977
		[CompilerGenerated]
		private string <<EMPTY_NAME>>()
		{
			return this.GetData();
		}

		// Token: 0x04000A2D RID: 2605
		private HttpWebRequest <<EMPTY_NAME>>;

		// Token: 0x04000A2E RID: 2606
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000A2F RID: 2607
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000A30 RID: 2608
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000A31 RID: 2609
		private HttpFilleCollection <<EMPTY_NAME>>;

		// Token: 0x04000A32 RID: 2610
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A33 RID: 2611
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A34 RID: 2612
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A35 RID: 2613
		private int <<EMPTY_NAME>>;

		// Token: 0x04000A36 RID: 2614
		private int <<EMPTY_NAME>>;

		// Token: 0x04000A37 RID: 2615
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A38 RID: 2616
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A39 RID: 2617
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000A3A RID: 2618
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A3B RID: 2619
		private HttpWebResponse <<EMPTY_NAME>>;

		// Token: 0x04000A3C RID: 2620
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A3D RID: 2621
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A3E RID: 2622
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A3F RID: 2623
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A40 RID: 2624
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A41 RID: 2625
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000A42 RID: 2626
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A43 RID: 2627
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A44 RID: 2628
		private CancellationTokenSource <<EMPTY_NAME>>;

		// Token: 0x04000A45 RID: 2629
		[CompilerGenerated]
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000A46 RID: 2630
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000A47 RID: 2631
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A48 RID: 2632
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A49 RID: 2633
		[CompilerGenerated]
		private long <<EMPTY_NAME>>;

		// Token: 0x04000A4A RID: 2634
		[CompilerGenerated]
		private NameValueCollection <<EMPTY_NAME>>;

		// Token: 0x020001F2 RID: 498
		[CompilerGenerated]
		internal sealed class OO0
		{
			// Token: 0x06001986 RID: 6534 RVA: 0x000B5787 File Offset: 0x000B3987
			internal bool <<EMPTY_NAME>>()
			{
				return this.oO_.Oo_..GetFile(this.oO_.Oo_.);
			}

			// Token: 0x04000A4B RID: 2635
			public string <<EMPTY_NAME>>;

			// Token: 0x04000A4C RID: 2636
			public HttpClient <<EMPTY_NAME>>;
		}

		// Token: 0x020001F5 RID: 501
		[CompilerGenerated]
		internal sealed class o__oO00
		{
			// Token: 0x0600198C RID: 6540 RVA: 0x000B5984 File Offset: 0x000B3B84
			internal Task<JObject> <<EMPTY_NAME>>()
			{
				HttpClient.o__oO00.a a = default(HttpClient.o__oO00.a);
				a.OOo0.o0_O_o0. = this;
				a.OOo0.o0_O_o0. = -1;
				a.oO_.Oo_. = AsyncTaskMethodBuilder<JObject>.Create();
				a.oO_.Oo_..Start<HttpClient.o__oO00.a>(ref a);
				return a.oO_.Oo_..Task;
			}

			// Token: 0x04000A56 RID: 2646
			public Action<string, string> <<EMPTY_NAME>>;

			// Token: 0x04000A57 RID: 2647
			public HttpClient <<EMPTY_NAME>>;
		}

		// Token: 0x020001F8 RID: 504
		[CompilerGenerated]
		internal sealed class o__0Oo0o__
		{
			// Token: 0x06001992 RID: 6546 RVA: 0x000B5BCC File Offset: 0x000B3DCC
			internal Task<JObject> <<EMPTY_NAME>>()
			{
				HttpClient.o__0Oo0o__.a a = default(HttpClient.o__0Oo0o__.a);
				a.Oo_o.__. = this;
				a.OOo0.o0_O_o0. = -1;
				a.OOo0.o0_O_o0. = AsyncTaskMethodBuilder<JObject>.Create();
				a.OOo0.o0_O_o0..Start<HttpClient.o__0Oo0o__.a>(ref a);
				return a.OOo0.o0_O_o0..Task;
			}

			// Token: 0x04000A62 RID: 2658
			public Action<string, string> <<EMPTY_NAME>>;

			// Token: 0x04000A63 RID: 2659
			public HttpClient <<EMPTY_NAME>>;
		}

		// Token: 0x020001FB RID: 507
		[CompilerGenerated]
		internal sealed class o_0Ooo_OOo0_
		{
			// Token: 0x06001998 RID: 6552 RVA: 0x000B5E02 File Offset: 0x000B4002
			internal void <<EMPTY_NAME>>()
			{
				this.Oo_o.__.(this.Oo_o.__., this.Oo_O_O.__.);
			}

			// Token: 0x04000A6D RID: 2669
			public Action<string, string> <<EMPTY_NAME>>;

			// Token: 0x04000A6E RID: 2670
			public string <<EMPTY_NAME>>;

			// Token: 0x04000A6F RID: 2671
			public string <<EMPTY_NAME>>;
		}
	}
}

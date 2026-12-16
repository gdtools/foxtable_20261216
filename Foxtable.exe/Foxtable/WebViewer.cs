using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;

namespace Foxtable
{
	// Token: 0x02000136 RID: 310
	public class WebViewer : WebView2
	{
		// Token: 0x06000F6F RID: 3951 RVA: 0x00076BA0 File Offset: 0x00074DA0
		public WebViewer()
		{
			base.NavigationCompleted += this.O0.ooo_o_O_o.;
			this.AreDevToolsEnabled = true;
			this.AreSaveAsEnabled = true;
			this.AreDefaultContextMenusEnabled = true;
			this.AreBrowserAcceleratorKeysEnabled = true;
			this.O_0._O. = new ConcurrentDictionary<CoreWebView2DownloadOperation, TaskCompletionSource<int>>();
			this.O_0._O. = new ConcurrentDictionary<CoreWebView2DownloadOperation, EventHandler<object>>();
			this.O_oOO._o0o0. = new ConcurrentDictionary<CoreWebView2DownloadOperation, EventHandler<object>>();
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x00076C02 File Offset: 0x00074E02
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x00076C0A File Offset: 0x00074E0A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AreDevToolsEnabled { get; set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x00076C13 File Offset: 0x00074E13
		// (set) Token: 0x06000F73 RID: 3955 RVA: 0x00076C1B File Offset: 0x00074E1B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AreSaveAsEnabled { get; set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x00076C24 File Offset: 0x00074E24
		// (set) Token: 0x06000F75 RID: 3957 RVA: 0x00076C2C File Offset: 0x00074E2C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AreDefaultContextMenusEnabled { get; set; }

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x00076C35 File Offset: 0x00074E35
		// (set) Token: 0x06000F77 RID: 3959 RVA: 0x00076C3D File Offset: 0x00074E3D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AreBrowserAcceleratorKeysEnabled { get; set; }

		// Token: 0x06000F78 RID: 3960 RVA: 0x00076C48 File Offset: 0x00074E48
		public string ValidUrl(string url)
		{
			string result;
			if (string.IsNullOrWhiteSpace(url))
			{
				result = "";
			}
			else
			{
				url = url.Trim();
				Uri uri = null;
				if (Uri.TryCreate(url, UriKind.Absolute, out uri))
				{
					result = url;
				}
				else
				{
					if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
					{
						url = "http://" + url;
						if (Uri.TryCreate(url, UriKind.Absolute, out uri))
						{
							return url;
						}
					}
					result = "";
				}
			}
			return result;
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00076CBD File Offset: 0x00074EBD
		public object getElementById(string id)
		{
			return new HElement(this, string.Format("document.getElementById(\"{0}\")", id));
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00076CD0 File Offset: 0x00074ED0
		public object getElementsByName(string name)
		{
			return new HElement(this, string.Format("document.getElementsByName(\"{0}\")", name), true);
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00076CE4 File Offset: 0x00074EE4
		public object getElementsByTagName(string tagName)
		{
			return new HElement(this, string.Format("document.getElementsByTagName(\"{0}\")", tagName), true);
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00076CF8 File Offset: 0x00074EF8
		public object getElementsByClassName(string className)
		{
			return new HElement(this, string.Format("document.getElementsByClassName(\"{0}\")", className), true);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00076D0C File Offset: 0x00074F0C
		public object querySelector(string cssSelector)
		{
			return new HElement(this, string.Format("document.querySelector(\"{0}\")", cssSelector));
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00076D1F File Offset: 0x00074F1F
		public object querySelectorAll(string cssSelector)
		{
			return new HElement(this, string.Format("document.querySelectorAll(\"{0}\")", cssSelector), true);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00076D34 File Offset: 0x00074F34
		public object xpathQuery(object xpath)
		{
			string text = new XCData("\nfunction xpathQuery(xpath) {\n    try {\n        if (typeof xpath !== 'string' || !xpath.trim()) {\n            return null;\n        }\n        const expr = xpath.trim();\n        const evaluator = document.evaluate(\n            expr,\n            document,\n            null,\n            XPathResult.FIRST_ORDERED_NODE_TYPE,\n            null\n        );\n        const node = evaluator.singleNodeValue;\n        return (node && node.nodeType === Node.ELEMENT_NODE) ? node : null;\n    } catch (err) {\n        console.error('[XPath Error]', err.message, '\\nExpression:', xpath);\n        return null;\n    }\n}\n").Value;
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("(" + text + ")(\"", xpath), "\")"));
			return new HElement(this, text);
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00076D80 File Offset: 0x00074F80
		public object xpathQueryAll(object xpath)
		{
			string text = new XCData("\nfunction xpathQueryAll(xpath) {\n    try {\n        if (typeof xpath !== 'string' || !xpath.trim()) {\n            return [];\n        }\n        const expr = xpath.trim();\n        const results = [];\n        const evaluator = document.evaluate(\n            expr,\n            document,\n            null,\n            XPathResult.ORDERED_NODE_ITERATOR_TYPE,\n            null\n        );\n        let node;\n        while ((node = evaluator.iterateNext())) {\n            if (node.nodeType === Node.ELEMENT_NODE) {\n                results.push(node);\n            }\n        }\n        return results;\n    } catch (err) {\n        console.error('[XPath Error]', err.message, '\\nExpression:', xpath);\n        return [];\n    }\n}\n").Value;
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("(" + text + ")(\"", xpath), "\")"));
			return new HElement(this, text, true);
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x00076DCB File Offset: 0x00074FCB
		public object activeElement
		{
			get
			{
				return new HElement(this, "document.activeElement");
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x00076DD8 File Offset: 0x00074FD8
		public object body
		{
			get
			{
				return new HElement(this, "document.body");
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x00076DE5 File Offset: 0x00074FE5
		public object head
		{
			get
			{
				return new HElement(this, "document.head");
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x00076DF2 File Offset: 0x00074FF2
		public object documentElement
		{
			get
			{
				return new HElement(this, "document.documentElement");
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x00076DFF File Offset: 0x00074FFF
		public object window
		{
			get
			{
				return new HElement(this, "window");
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x00076E0C File Offset: 0x0007500C
		public object document
		{
			get
			{
				return new HElement(this, "document");
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x00076E19 File Offset: 0x00075019
		public object navigator
		{
			get
			{
				return new HElement(this, "navigator");
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x00076E26 File Offset: 0x00075026
		public object localStorage
		{
			get
			{
				return new HStorage(this, "window.localStorage");
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x00076E33 File Offset: 0x00075033
		public object sessionStorage
		{
			get
			{
				return new HStorage(this, "window.sessionStorage");
			}
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00076E40 File Offset: 0x00075040
		public Task<ExpandoObject> GetElementInfoFromPoint(int x, int y)
		{
			WebViewer.ooO_ ooO_ = default(WebViewer.ooO_);
			ooO_.OOoo.O. = this;
			ooO_.O_O.O__. = x;
			ooO_.o_0.__. = y;
			ooO_.OOoo.O. = -1;
			ooO_.OOoo.O. = AsyncTaskMethodBuilder<ExpandoObject>.Create();
			ooO_.OOoo.O..Start<WebViewer.ooO_>(ref ooO_);
			return ooO_.OOoo.O..Task;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00076E9C File Offset: 0x0007509C
		public Task<object> GetValueByID(string id)
		{
			WebViewer.OOo___0 ooo___ = default(WebViewer.OOo___0);
			ooo___.O000O_o._0. = this;
			ooo___.O000O_o._0. = id;
			ooo___.O000O_o._0. = -1;
			ooo___.O000O_o._0. = AsyncTaskMethodBuilder<object>.Create();
			ooo___.O000O_o._0..Start<WebViewer.OOo___0>(ref ooo___);
			return ooo___.O000O_o._0..Task;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00076EEF File Offset: 0x000750EF
		public Task SetValueByID(string id, object value)
		{
			return this.SetValuesByID(new string[]
			{
				id
			}, new object[]
			{
				value
			});
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00076F0C File Offset: 0x0007510C
		public Task<ExpandoObject> GetValuesByID(IEnumerable<string> ids)
		{
			WebViewer.oo_oO_0o oo_oO_0o = default(WebViewer.oo_oO_0o);
			oo_oO_0o.o_o.00O_0o0o_. = this;
			oo_oO_0o.o_o.00O_0o0o_. = ids;
			oo_oO_0o.o_o.00O_0o0o_. = -1;
			oo_oO_0o.O000O_o._0. = AsyncTaskMethodBuilder<ExpandoObject>.Create();
			oo_oO_0o.O000O_o._0..Start<WebViewer.oo_oO_0o>(ref oo_oO_0o);
			return oo_oO_0o.O000O_o._0..Task;
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00076F60 File Offset: 0x00075160
		public Task SetValuesByID(IEnumerable<string> ids, IEnumerable<object> values)
		{
			List<string> list = ids.ToList<string>();
			List<object> list2 = values.ToList<object>();
			if (list.Count != list2.Count)
			{
				throw new ArgumentException(string.Format("ID 数量（{0}）与 Value 数量（{1}）不匹配！", list.Count, list2.Count));
			}
			Task result;
			if (list.Count == 0)
			{
				result = Task.CompletedTask;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("(function() {");
				stringBuilder.AppendLine("  function setElementValue(id, value) {");
				stringBuilder.AppendLine("    var elem = document.getElementById(id);");
				stringBuilder.AppendLine("    if (elem && 'value' in elem) {");
				stringBuilder.AppendLine("      elem.value = value ?? ''; // Value 为 Null 时设为空字符串");
				stringBuilder.AppendLine("    }");
				stringBuilder.AppendLine("  }");
				int num = list.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					string text = list[i];
					object objectValue = RuntimeHelpers.GetObjectValue(list2[i]);
					string arg = text.Replace("'", "\\'");
					string arg2 = JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(objectValue));
					stringBuilder.AppendLine(string.Format("  setElementValue('{0}', {1});", arg, arg2));
				}
				stringBuilder.AppendLine("})();");
				result = base.ExecuteScriptAsync(stringBuilder.ToString());
			}
			return result;
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0007709C File Offset: 0x0007529C
		public CoreWebView2WebResourceRequest CreateWebResourceRequest(string uri, string Method = "GET", Stream postData = null)
		{
			if (base.CoreWebView2 == null)
			{
				throw new InvalidOperationException("WebViewer未初始化!");
			}
			return base.CoreWebView2.Environment.CreateWebResourceRequest(uri, Method, postData, null);
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x000770C5 File Offset: 0x000752C5
		public void NavigateWithWebResourceRequest(CoreWebView2WebResourceRequest Request)
		{
			if (base.CoreWebView2 == null)
			{
				throw new InvalidOperationException("WebViewer未初始化!");
			}
			base.CoreWebView2.NavigateWithWebResourceRequest(Request);
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000770E8 File Offset: 0x000752E8
		public Task<int> NavigateWithWebResourceRequestAsync(CoreWebView2WebResourceRequest request, int timeoutSeconds = 30)
		{
			WebViewer.Oo_oOOO0oOOOo oo_oOOO0oOOOo = default(WebViewer.Oo_oOOO0oOOOo);
			oo_oOOO0oOOOo.OO.__OO0. = this;
			oo_oOOO0oOOOo.OO.__OO0. = request;
			oo_oOOO0oOOOo.oO__00o_ooo_.0. = timeoutSeconds;
			oo_oOOO0oOOOo.o_o.00O_0o0o_. = -1;
			oo_oOOO0oOOOo.o_o.00O_0o0o_. = AsyncTaskMethodBuilder<int>.Create();
			oo_oOOO0oOOOo.o_o.00O_0o0o_..Start<WebViewer.Oo_oOOO0oOOOo>(ref oo_oOOO0oOOOo);
			return oo_oOOO0oOOOo.o_o.00O_0o0o_..Task;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00077143 File Offset: 0x00075343
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2NavigationCompletedEventArgs A_1)
		{
			if (this.O_0._O. != null && !this.O_0._O..Task.IsCompleted)
			{
				if (A_1.IsSuccess)
				{
					this.O_0._O..TrySetResult(0);
					return;
				}
				this.O_0._O..TrySetResult(-1);
			}
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x00077184 File Offset: 0x00075384
		public Task<int> NavigationTaskAsync(int timeoutSeconds = 30)
		{
			WebViewer.OO0__00ooO oo0__00ooO = default(WebViewer.OO0__00ooO);
			oo0__00ooO.Oo_.0O0Oo. = this;
			oo0__00ooO.oo_OOO.o. = timeoutSeconds;
			oo0__00ooO.Oo_.0O0Oo. = -1;
			oo0__00ooO.OO.__OO0. = AsyncTaskMethodBuilder<int>.Create();
			oo0__00ooO.OO.__OO0..Start<WebViewer.OO0__00ooO>(ref oo0__00ooO);
			return oo0__00ooO.OO.__OO0..Task;
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x000771D7 File Offset: 0x000753D7
		// (set) Token: 0x06000F95 RID: 3989 RVA: 0x000771E9 File Offset: 0x000753E9
		public string DefaultDownloadFolderPath
		{
			get
			{
				return base.CoreWebView2.Profile.DefaultDownloadFolderPath;
			}
			set
			{
				base.CoreWebView2.Profile.DefaultDownloadFolderPath = value;
			}
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x000771FC File Offset: 0x000753FC
		public void OpenDefaultDownloadDialog()
		{
			base.CoreWebView2.OpenDefaultDownloadDialog();
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00077209 File Offset: 0x00075409
		public void CloseDefaultDownloadDialog()
		{
			base.CoreWebView2.CloseDefaultDownloadDialog();
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x00077216 File Offset: 0x00075416
		public object IsDefaultDownloadDialogOpen
		{
			get
			{
				return base.CoreWebView2.IsDefaultDownloadDialogOpen;
			}
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x00077228 File Offset: 0x00075428
		public void DownLoadFile(string url, string fileName)
		{
			if (Path.IsPathRooted(fileName))
			{
				this.DefaultDownloadFolderPath = OO_00oOO.FileSys.GetParentPath(fileName);
			}
			fileName = OO_00oOO.FileSys.GetName(fileName);
			string text = new XCData("\n(function(downloadUrl, fileName) {\n    var a = document.createElement('a');\n    a.style.display = 'none';\n    a.href = downloadUrl;\n    a.download = fileName;\n    document.body.appendChild(a);\n    a.click();\n    document.body.removeChild(a);\n})").Value;
			text = string.Concat(new string[]
			{
				text,
				"(\"",
				url,
				"\",\"",
				fileName.Replace("\\", "\\\\"),
				"\")"
			});
			base.ExecuteScriptAsync(text);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x000772B4 File Offset: 0x000754B4
		public Task<CoreWebView2DownloadOperation> DownloadTaskAsync(int timeoutSeconds = 30)
		{
			WebViewer.OO0_00oo_Oo oo0_00oo_Oo = default(WebViewer.OO0_00oo_Oo);
			oo0_00oo_Oo.Oo00O0o0o_.o0. = this;
			oo0_00oo_Oo.oo_OOO.o. = timeoutSeconds;
			oo0_00oo_Oo.Oo_.0O0Oo. = -1;
			oo0_00oo_Oo.Oo_.0O0Oo. = AsyncTaskMethodBuilder<CoreWebView2DownloadOperation>.Create();
			oo0_00oo_Oo.Oo_.0O0Oo..Start<WebViewer.OO0_00oo_Oo>(ref oo0_00oo_Oo);
			return oo0_00oo_Oo.Oo_.0O0Oo..Task;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00077308 File Offset: 0x00075508
		internal void <<EMPTY_NAME>>()
		{
			base.Stop();
			foreach (CoreWebView2DownloadOperation coreWebView2DownloadOperation in this.O_0._O..Keys.ToArray<CoreWebView2DownloadOperation>())
			{
				EventHandler<object> value = null;
				if (this.O_0._O..TryGetValue(coreWebView2DownloadOperation, out value))
				{
					coreWebView2DownloadOperation.StateChanged -= value;
				}
			}
			foreach (CoreWebView2DownloadOperation coreWebView2DownloadOperation2 in this.O_oOO._o0o0..Keys.ToArray<CoreWebView2DownloadOperation>())
			{
				EventHandler<object> value2 = null;
				if (this.O_oOO._o0o0..TryGetValue(coreWebView2DownloadOperation2, out value2))
				{
					coreWebView2DownloadOperation2.BytesReceivedChanged -= value2;
				}
			}
			foreach (CoreWebView2DownloadOperation coreWebView2DownloadOperation3 in this.O_0._O..Keys.ToArray<CoreWebView2DownloadOperation>())
			{
				if (coreWebView2DownloadOperation3.State == CoreWebView2DownloadState.InProgress)
				{
					coreWebView2DownloadOperation3.Cancel();
				}
			}
			this.O_0._O..Clear();
			this.O_oOO._o0o0..Clear();
			this.O_0._O..Clear();
		}

		// Token: 0x0400060A RID: 1546
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400060B RID: 1547
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400060C RID: 1548
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400060D RID: 1549
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400060E RID: 1550
		private TaskCompletionSource<int> <<EMPTY_NAME>>;

		// Token: 0x0400060F RID: 1551
		internal ConcurrentDictionary<CoreWebView2DownloadOperation, TaskCompletionSource<int>> <<EMPTY_NAME>>;

		// Token: 0x04000610 RID: 1552
		internal TaskCompletionSource<CoreWebView2DownloadOperation> <<EMPTY_NAME>>;

		// Token: 0x04000611 RID: 1553
		internal ConcurrentDictionary<CoreWebView2DownloadOperation, EventHandler<object>> <<EMPTY_NAME>>;

		// Token: 0x04000612 RID: 1554
		internal ConcurrentDictionary<CoreWebView2DownloadOperation, EventHandler<object>> <<EMPTY_NAME>>;

		// Token: 0x0200013A RID: 314
		[CompilerGenerated]
		internal sealed class o_0o
		{
			// Token: 0x06000FA3 RID: 4003 RVA: 0x000778D2 File Offset: 0x00075AD2
			internal void <<EMPTY_NAME>>(object A_0, CoreWebView2NavigationCompletedEventArgs A_1)
			{
				if (A_1.IsSuccess)
				{
					this.O_0._O..TrySetResult(0);
					return;
				}
				this.O_0._O..TrySetResult(-1);
			}

			// Token: 0x04000626 RID: 1574
			public TaskCompletionSource<int> <<EMPTY_NAME>>;
		}
	}
}

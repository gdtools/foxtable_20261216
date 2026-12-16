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
	// Token: 0x02000129 RID: 297
	public class WebViewer : WebView2
	{
		// Token: 0x06000E69 RID: 3689 RVA: 0x0006176C File Offset: 0x0005F96C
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

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x000617CE File Offset: 0x0005F9CE
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x000617D6 File Offset: 0x0005F9D6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AreDevToolsEnabled { get; set; }

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x000617DF File Offset: 0x0005F9DF
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x000617E7 File Offset: 0x0005F9E7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AreSaveAsEnabled { get; set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x000617F0 File Offset: 0x0005F9F0
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x000617F8 File Offset: 0x0005F9F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AreDefaultContextMenusEnabled { get; set; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00061801 File Offset: 0x0005FA01
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x00061809 File Offset: 0x0005FA09
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AreBrowserAcceleratorKeysEnabled { get; set; }

		// Token: 0x06000E72 RID: 3698 RVA: 0x00061814 File Offset: 0x0005FA14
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

		// Token: 0x06000E73 RID: 3699 RVA: 0x00061889 File Offset: 0x0005FA89
		public object getElementById(string id)
		{
			return new HElement(this, string.Format("document.getElementById(\"{0}\")", id));
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0006189C File Offset: 0x0005FA9C
		public object getElementsByName(string name)
		{
			return new HElement(this, string.Format("document.getElementsByName(\"{0}\")", name), true);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000618B0 File Offset: 0x0005FAB0
		public object getElementsByTagName(string tagName)
		{
			return new HElement(this, string.Format("document.getElementsByTagName(\"{0}\")", tagName), true);
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x000618C4 File Offset: 0x0005FAC4
		public object getElementsByClassName(string className)
		{
			return new HElement(this, string.Format("document.getElementsByClassName(\"{0}\")", className), true);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x000618D8 File Offset: 0x0005FAD8
		public object querySelector(string cssSelector)
		{
			return new HElement(this, string.Format("document.querySelector(\"{0}\")", cssSelector));
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x000618EB File Offset: 0x0005FAEB
		public object querySelectorAll(string cssSelector)
		{
			return new HElement(this, string.Format("document.querySelectorAll(\"{0}\")", cssSelector), true);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00061900 File Offset: 0x0005FB00
		public object xpathQuery(object xpath)
		{
			string text = new XCData("\nfunction xpathQuery(xpath) {\n    try {\n        if (typeof xpath !== 'string' || !xpath.trim()) {\n            return null;\n        }\n        const expr = xpath.trim();\n        const evaluator = document.evaluate(\n            expr,\n            document,\n            null,\n            XPathResult.FIRST_ORDERED_NODE_TYPE,\n            null\n        );\n        const node = evaluator.singleNodeValue;\n        return (node && node.nodeType === Node.ELEMENT_NODE) ? node : null;\n    } catch (err) {\n        console.error('[XPath Error]', err.message, '\\nExpression:', xpath);\n        return null;\n    }\n}\n").Value;
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("(" + text + ")(\"", xpath), "\")"));
			return new HElement(this, text);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0006194C File Offset: 0x0005FB4C
		public object xpathQueryAll(object xpath)
		{
			string text = new XCData("\nfunction xpathQueryAll(xpath) {\n    try {\n        if (typeof xpath !== 'string' || !xpath.trim()) {\n            return [];\n        }\n        const expr = xpath.trim();\n        const results = [];\n        const evaluator = document.evaluate(\n            expr,\n            document,\n            null,\n            XPathResult.ORDERED_NODE_ITERATOR_TYPE,\n            null\n        );\n        let node;\n        while ((node = evaluator.iterateNext())) {\n            if (node.nodeType === Node.ELEMENT_NODE) {\n                results.push(node);\n            }\n        }\n        return results;\n    } catch (err) {\n        console.error('[XPath Error]', err.message, '\\nExpression:', xpath);\n        return [];\n    }\n}\n").Value;
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("(" + text + ")(\"", xpath), "\")"));
			return new HElement(this, text, true);
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00061997 File Offset: 0x0005FB97
		public object activeElement
		{
			get
			{
				return new HElement(this, "document.activeElement");
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x000619A4 File Offset: 0x0005FBA4
		public object body
		{
			get
			{
				return new HElement(this, "document.body");
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000619B1 File Offset: 0x0005FBB1
		public object head
		{
			get
			{
				return new HElement(this, "document.head");
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x000619BE File Offset: 0x0005FBBE
		public object documentElement
		{
			get
			{
				return new HElement(this, "document.documentElement");
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000619CB File Offset: 0x0005FBCB
		public object window
		{
			get
			{
				return new HElement(this, "window");
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x000619D8 File Offset: 0x0005FBD8
		public object document
		{
			get
			{
				return new HElement(this, "document");
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x000619E5 File Offset: 0x0005FBE5
		public object navigator
		{
			get
			{
				return new HElement(this, "navigator");
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x000619F2 File Offset: 0x0005FBF2
		public object localStorage
		{
			get
			{
				return new HStorage(this, "window.localStorage");
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x000619FF File Offset: 0x0005FBFF
		public object sessionStorage
		{
			get
			{
				return new HStorage(this, "window.sessionStorage");
			}
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00061A0C File Offset: 0x0005FC0C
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

		// Token: 0x06000E85 RID: 3717 RVA: 0x00061A68 File Offset: 0x0005FC68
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

		// Token: 0x06000E86 RID: 3718 RVA: 0x00061ABB File Offset: 0x0005FCBB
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

		// Token: 0x06000E87 RID: 3719 RVA: 0x00061AD8 File Offset: 0x0005FCD8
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

		// Token: 0x06000E88 RID: 3720 RVA: 0x00061B2C File Offset: 0x0005FD2C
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

		// Token: 0x06000E89 RID: 3721 RVA: 0x00061C68 File Offset: 0x0005FE68
		public CoreWebView2WebResourceRequest CreateWebResourceRequest(string uri, string Method = "GET", Stream postData = null)
		{
			if (base.CoreWebView2 == null)
			{
				throw new InvalidOperationException("WebViewer未初始化!");
			}
			return base.CoreWebView2.Environment.CreateWebResourceRequest(uri, Method, postData, null);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00061C91 File Offset: 0x0005FE91
		public void NavigateWithWebResourceRequest(CoreWebView2WebResourceRequest Request)
		{
			if (base.CoreWebView2 == null)
			{
				throw new InvalidOperationException("WebViewer未初始化!");
			}
			base.CoreWebView2.NavigateWithWebResourceRequest(Request);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x00061CB4 File Offset: 0x0005FEB4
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

		// Token: 0x06000E8C RID: 3724 RVA: 0x00061D0F File Offset: 0x0005FF0F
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

		// Token: 0x06000E8D RID: 3725 RVA: 0x00061D50 File Offset: 0x0005FF50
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

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x00061DA3 File Offset: 0x0005FFA3
		// (set) Token: 0x06000E8F RID: 3727 RVA: 0x00061DB5 File Offset: 0x0005FFB5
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

		// Token: 0x06000E90 RID: 3728 RVA: 0x00061DC8 File Offset: 0x0005FFC8
		public void OpenDefaultDownloadDialog()
		{
			base.CoreWebView2.OpenDefaultDownloadDialog();
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00061DD5 File Offset: 0x0005FFD5
		public void CloseDefaultDownloadDialog()
		{
			base.CoreWebView2.CloseDefaultDownloadDialog();
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x00061DE2 File Offset: 0x0005FFE2
		public object IsDefaultDownloadDialogOpen
		{
			get
			{
				return base.CoreWebView2.IsDefaultDownloadDialogOpen;
			}
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00061DF4 File Offset: 0x0005FFF4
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

		// Token: 0x06000E94 RID: 3732 RVA: 0x00061E80 File Offset: 0x00060080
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

		// Token: 0x06000E95 RID: 3733 RVA: 0x00061ED4 File Offset: 0x000600D4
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

		// Token: 0x04000596 RID: 1430
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000597 RID: 1431
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000598 RID: 1432
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000599 RID: 1433
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400059A RID: 1434
		private TaskCompletionSource<int> <<EMPTY_NAME>>;

		// Token: 0x0400059B RID: 1435
		internal ConcurrentDictionary<CoreWebView2DownloadOperation, TaskCompletionSource<int>> <<EMPTY_NAME>>;

		// Token: 0x0400059C RID: 1436
		internal TaskCompletionSource<CoreWebView2DownloadOperation> <<EMPTY_NAME>>;

		// Token: 0x0400059D RID: 1437
		internal ConcurrentDictionary<CoreWebView2DownloadOperation, EventHandler<object>> <<EMPTY_NAME>>;

		// Token: 0x0400059E RID: 1438
		internal ConcurrentDictionary<CoreWebView2DownloadOperation, EventHandler<object>> <<EMPTY_NAME>>;

		// Token: 0x0200012D RID: 301
		[CompilerGenerated]
		internal sealed class o_0o
		{
			// Token: 0x06000E9D RID: 3741 RVA: 0x0006249E File Offset: 0x0006069E
			internal void <<EMPTY_NAME>>(object A_0, CoreWebView2NavigationCompletedEventArgs A_1)
			{
				if (A_1.IsSuccess)
				{
					this.O_0._O..TrySetResult(0);
					return;
				}
				this.O_0._O..TrySetResult(-1);
			}

			// Token: 0x040005B2 RID: 1458
			public TaskCompletionSource<int> <<EMPTY_NAME>>;
		}
	}
}

using System;
using Newtonsoft.Json;

namespace Foxtable
{
	// Token: 0x020000F3 RID: 243
	public class HStorage
	{
		// Token: 0x06000D38 RID: 3384 RVA: 0x0005EECA File Offset: 0x0005D0CA
		internal HStorage(WebViewer A_0, string A_1)
		{
			this.o0o_O0o.0oO. = A_0;
			this.o0o_O0o.0oO. = A_1;
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0005EEE0 File Offset: 0x0005D0E0
		public object length
		{
			get
			{
				string script = string.Format("{0}.length", this.o0o_O0o.0oO.);
				return this.o0o_O0o.0oO..ExecuteScriptAsync(script);
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0005EF0C File Offset: 0x0005D10C
		public object key(int n)
		{
			string script = string.Format("{0}.key({1})", this.o0o_O0o.0oO., n);
			return this.o0o_O0o.0oO..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0005EF3C File Offset: 0x0005D13C
		public object getItem(string key)
		{
			string script = string.Format("{0}.getItem({1})", this.o0o_O0o.0oO., JsonConvert.ToString(key));
			return this.o0o_O0o.0oO..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0005EF6C File Offset: 0x0005D16C
		public object setItem(string key, string value)
		{
			string script = string.Format("{0}.setItem({1},{2})", this.o0o_O0o.0oO., JsonConvert.ToString(key), JsonConvert.ToString(value));
			return this.o0o_O0o.0oO..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0005EFA4 File Offset: 0x0005D1A4
		public object removeItem(string key)
		{
			string script = string.Format("{0}.removeItem({1})", this.o0o_O0o.0oO., JsonConvert.ToString(key));
			return this.o0o_O0o.0oO..ExecuteScriptAsync(script);
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0005EFD4 File Offset: 0x0005D1D4
		public object clear()
		{
			string script = string.Format("{0}.clear()", this.o0o_O0o.0oO.);
			return this.o0o_O0o.0oO..ExecuteScriptAsync(script);
		}

		// Token: 0x04000517 RID: 1303
		internal WebViewer <<EMPTY_NAME>>;

		// Token: 0x04000518 RID: 1304
		internal string <<EMPTY_NAME>>;
	}
}

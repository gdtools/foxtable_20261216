using System;
using System.ComponentModel;
using System.Dynamic;
using System.Runtime.CompilerServices;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;

namespace Foxtable
{
	// Token: 0x020000E8 RID: 232
	public class CSSStyle : DynamicObject
	{
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x0005CE1D File Offset: 0x0005B01D
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x0005CE25 File Offset: 0x0005B025
		internal HElement Element { get; set; }

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0005CE2E File Offset: 0x0005B02E
		public CSSStyle(HElement A_0)
		{
			this.Element = A_0;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0005CE40 File Offset: 0x0005B040
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool TryGetMember(GetMemberBinder binder, ref object result)
		{
			WebViewer oo0___.0Oo0. = this.Element.Oo0___.0Oo0.;
			string text;
			if (this.Element.Oo0___.0Oo0.)
			{
				text = string.Format("var elements = {0};", this.Element.Oo0___.0Oo0.);
				text = text + "\r\n" + string.Format(" elements[0]?.style.{0};", binder.Name);
			}
			else
			{
				text = string.Format("{0}.style.{1}", this.Element.Oo0___.0Oo0., binder.Name);
			}
			result = oo0___.0Oo0..ExecuteScriptAsync(text);
			return true;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0005CEC0 File Offset: 0x0005B0C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool TrySetMember(SetMemberBinder binder, object value)
		{
			WebView2 oo0___.0Oo0. = this.Element.Oo0___.0Oo0.;
			string text;
			if (value == null)
			{
				text = "null";
			}
			else if (value is string)
			{
				text = JsonConvert.ToString(value.ToString());
			}
			else if (value is bool)
			{
				text = value.ToString().ToLower();
			}
			else
			{
				text = value.ToString();
			}
			string text2;
			if (this.Element.Oo0___.0Oo0.)
			{
				text2 = string.Format("var elements = {0};", this.Element.Oo0___.0Oo0.);
				text2 += "\r\nfor (var el of elements) {";
				text2 = text2 + "\r\n" + string.Format("el.style.{0} = {1};", binder.Name, text);
				text2 += "\r\n}";
			}
			else
			{
				text2 = string.Format("{0}.style.{1} = {2}", this.Element.Oo0___.0Oo0., binder.Name, text);
			}
			oo0___.0Oo0..ExecuteScriptAsync(text2);
			return true;
		}

		// Token: 0x040004E9 RID: 1257
		[CompilerGenerated]
		private HElement <<EMPTY_NAME>>;
	}
}

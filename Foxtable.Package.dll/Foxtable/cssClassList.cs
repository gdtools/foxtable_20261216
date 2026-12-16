using System;

namespace Foxtable
{
	// Token: 0x020000E7 RID: 231
	public class cssClassList
	{
		// Token: 0x06000CC9 RID: 3273 RVA: 0x0005CADF File Offset: 0x0005ACDF
		public cssClassList(HElement A_0)
		{
			this.oo0o0.OoO. = A_0;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0005CAF0 File Offset: 0x0005ACF0
		public void add(params string[] classNames)
		{
			string text = "";
			foreach (string arg in classNames)
			{
				text += string.Format("'{0}',", arg);
			}
			text = text.Trim(new char[]
			{
				','
			});
			string text2;
			if (this.oo0o0.OoO..Oo0___.0Oo0.)
			{
				text2 = string.Format("var elements = {0};", this.oo0o0.OoO..Oo0___.0Oo0.);
				text2 += "\r\nfor (var el of elements) {";
				text2 = text2 + "\r\n" + string.Format("el.classList.add({0});", text);
				text2 += "\r\n}";
			}
			else
			{
				text2 = string.Format("{0}.classList.add({1})", this.oo0o0.OoO..Oo0___.0Oo0., text);
			}
			this.oo0o0.OoO..Oo0___.0Oo0..ExecuteScriptAsync(text2);
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0005CBBC File Offset: 0x0005ADBC
		public void remove(params string[] classNames)
		{
			string text = "";
			foreach (string arg in classNames)
			{
				text += string.Format("'{0}',", arg);
			}
			text = text.Trim(new char[]
			{
				','
			});
			string text2;
			if (this.oo0o0.OoO..Oo0___.0Oo0.)
			{
				text2 = string.Format("var elements = {0};", this.oo0o0.OoO..Oo0___.0Oo0.);
				text2 += "\r\nfor (var el of elements) {";
				text2 = text2 + "\r\n" + string.Format("el.classList.remove({0});", text);
				text2 += "\r\n}";
			}
			else
			{
				text2 = string.Format("{0}.classList.remove({1})", this.oo0o0.OoO..Oo0___.0Oo0., text);
			}
			this.oo0o0.OoO..Oo0___.0Oo0..ExecuteScriptAsync(text2);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0005CC88 File Offset: 0x0005AE88
		public object contains(string className)
		{
			string text;
			if (this.oo0o0.OoO..Oo0___.0Oo0.)
			{
				text = string.Format("var elements = {0};", this.oo0o0.OoO..Oo0___.0Oo0.);
				text += "\r\nfor (var el of elements) {";
				text = text + "\r\n" + string.Format("return el.classList.contains('{0}');", className);
				text += "\r\n}";
			}
			else
			{
				text = string.Format("{0}.classList.contains('{1}')", this.oo0o0.OoO..Oo0___.0Oo0., className);
			}
			return this.oo0o0.OoO..Oo0___.0Oo0..ExecuteScriptAsync(text);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0005CD14 File Offset: 0x0005AF14
		public object toggle(string className)
		{
			string text;
			if (this.oo0o0.OoO..Oo0___.0Oo0.)
			{
				text = string.Format("var elements = {0};", this.oo0o0.OoO..Oo0___.0Oo0.);
				text += "\r\nfor (var el of elements) {";
				text = text + "\r\n" + string.Format("el.classList.toggle('{0}');", className);
				text += "\r\n}";
			}
			else
			{
				text = string.Format("{0}.classList.toggle('{1}')", this.oo0o0.OoO..Oo0___.0Oo0., className);
			}
			return this.oo0o0.OoO..Oo0___.0Oo0..ExecuteScriptAsync(text);
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0005CDA0 File Offset: 0x0005AFA0
		public object length
		{
			get
			{
				string text;
				if (this.oo0o0.OoO..Oo0___.0Oo0.)
				{
					text = string.Format("var elements = {0};", this.oo0o0.OoO..Oo0___.0Oo0.);
					text += "\r\nfor (var el of elements) {";
					text += "\r\nreturn el.classList.length;";
					text += "\r\n}";
				}
				else
				{
					text = string.Format("{0}.classList.length)", this.oo0o0.OoO..Oo0___.0Oo0.);
				}
				return this.oo0o0.OoO..Oo0___.0Oo0..ExecuteScriptAsync(text);
			}
		}

		// Token: 0x040004E8 RID: 1256
		internal HElement <<EMPTY_NAME>>;
	}
}

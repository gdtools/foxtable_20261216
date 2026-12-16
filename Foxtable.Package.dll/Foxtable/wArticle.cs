using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000205 RID: 517
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0079")]
	public class wArticle : wElement, O__O__OoO_
	{
		// Token: 0x06001884 RID: 6276 RVA: 0x000A03B4 File Offset: 0x0009E5B4
		internal wArticle(string A_0, string A_1, Dictionary<string, wElement> A_2) : base(A_0, A_1)
		{
			this.oOO_._0o0_o_. = A_2;
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x000A03C8 File Offset: 0x0009E5C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BeginSection()
		{
			string text = o00O_O.oo0.0o0_0.(6);
			while (this.oOO_._0o0_o_..ContainsKey(text))
			{
				text = o00O_O.oo0.0o0_0.(6);
			}
			wRawHtml value = new wRawHtml(base.ID, text, "<section>");
			this.oOO_._0o0_o_..Add(text, value);
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x000A0414 File Offset: 0x0009E614
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void EndSection()
		{
			string text = o00O_O.oo0.0o0_0.(6);
			while (this.oOO_._0o0_o_..ContainsKey(text))
			{
				text = o00O_O.oo0.0o0_0.(6);
			}
			wRawHtml value = new wRawHtml(base.ID, text, "</section>");
			this.oOO_._0o0_o_..Add(text, value);
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x000A0460 File Offset: 0x0009E660
		public void AddTitle(string level, string Title, string Attribute = "")
		{
			if (Operators.CompareString(Attribute, "", true) > 0)
			{
				Attribute = " " + Attribute;
			}
			string text = base.ID + "_Title_" + Conversions.ToString(this.Ooo_o._O0.);
			this.Ooo_o._O0.++;
			wRawHtml value = new wRawHtml(base.ID, text, string.Concat(new string[]
			{
				"<",
				level,
				Attribute,
				">",
				Title,
				"</",
				level,
				">"
			}));
			this.oOO_._0o0_o_..Add(text, value);
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x000A0508 File Offset: 0x0009E708
		public void AddContent(string Content, string Attribute = "")
		{
			if (Operators.CompareString(Attribute, "", true) > 0)
			{
				Attribute = " " + Attribute;
			}
			string text = base.ID + "_Content_" + Conversions.ToString(this.oOO_._0o0_o_.);
			this.oOO_._0o0_o_.++;
			wRawHtml value = new wRawHtml(base.ID, text, string.Concat(new string[]
			{
				"<p",
				Attribute,
				">",
				Content,
				"</p>"
			}));
			this.oOO_._0o0_o_..Add(text, value);
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x000A05A0 File Offset: 0x0009E7A0
		public void AddImage(string Image, string Attribute = "")
		{
			if (Operators.CompareString(Attribute, "", true) > 0)
			{
				Attribute = " " + Attribute;
			}
			if (this.UseGallery)
			{
				string text = base.ID + "_gallery";
				if (this.oOO_._0o0_o_. == null)
				{
					this.oOO_._0o0_o_. = new wGallery("", text, false, true);
				}
				this.oOO_._0o0_o_..AddImage(new string[]
				{
					Image
				});
				Attribute = string.Concat(new string[]
				{
					Attribute,
					" class='article_image' data-gid='",
					text,
					"' data-image='",
					Image,
					"'"
				});
			}
			string text2 = o00O_O.oo0.0o0_0.(6);
			while (this.oOO_._0o0_o_..ContainsKey(text2))
			{
				text2 = o00O_O.oo0.0o0_0.(6);
			}
			wRawHtml value = new wRawHtml(base.ID, text2, string.Concat(new string[]
			{
				"<img  src='",
				Image,
				"'",
				Attribute,
				">"
			}));
			this.oOO_._0o0_o_..Add(text2, value);
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600188A RID: 6282 RVA: 0x000A06A6 File Offset: 0x0009E8A6
		// (set) Token: 0x0600188B RID: 6283 RVA: 0x000A06AE File Offset: 0x0009E8AE
		[o_00__("A0088")]
		public bool UseGallery
		{
			get
			{
				return this.oOO_._0o0_o_.;
			}
			set
			{
				this.oOO_._0o0_o_. = value;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600188C RID: 6284 RVA: 0x000A06B7 File Offset: 0x0009E8B7
		private string baseClass
		{
			get
			{
				return "weui_article";
			}
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x000A06C0 File Offset: 0x0009E8C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text;
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = "<article class='" + this.baseClass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					"<article class='",
					this.baseClass,
					" ",
					base.Class,
					"'"
				});
			}
			text = string.Concat(new string[]
			{
				text,
				" id='",
				base.ID,
				"' name='",
				base.ID,
				"'"
			});
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			text += ">";
			A_0.AppendLine(text);
			try
			{
				foreach (wElement wElement in A_1.OoOOO_.o..Values)
				{
					if (Operators.CompareString(wElement.PID, base.ID, true) == 0)
					{
						((O__O__OoO_)wElement).O.O_oO__00_OO.(A_0, A_1);
					}
				}
			}
			finally
			{
				Dictionary<string, wElement>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</article>");
			if (this.oOO_._0o0_o_. != null)
			{
				A_1.OO.OO_oO0oO0_O..Add(base.ID + "_gallery", this.oOO_._0o0_o_.);
			}
		}

		// Token: 0x04000A4A RID: 2634
		private Dictionary<string, wElement> <<EMPTY_NAME>>;

		// Token: 0x04000A4B RID: 2635
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A4C RID: 2636
		private wGallery <<EMPTY_NAME>>;

		// Token: 0x04000A4D RID: 2637
		private int <<EMPTY_NAME>>;

		// Token: 0x04000A4E RID: 2638
		private int <<EMPTY_NAME>>;
	}
}

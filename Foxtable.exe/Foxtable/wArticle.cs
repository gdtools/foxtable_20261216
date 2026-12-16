using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000212 RID: 530
	[o_00__("A0079")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wArticle : wElement, O__O__OoO_
	{
		// Token: 0x060019D3 RID: 6611 RVA: 0x000B87DC File Offset: 0x000B69DC
		internal wArticle(string A_0, string A_1, Dictionary<string, wElement> A_2) : base(A_0, A_1)
		{
			this.oOO_._0o0_o_. = A_2;
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x000B87F0 File Offset: 0x000B69F0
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

		// Token: 0x060019D5 RID: 6613 RVA: 0x000B883C File Offset: 0x000B6A3C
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

		/// <summary>
		/// 增加标题
		/// </summary>
		/// <param name="level">标题层级，有6个可选值，分别为：h1、h2、h3、h4、h5、h6。</param>
		/// <param name="Title">标题内容</param>
		/// <param name="Attribute">可选值，标题属性</param>
		// Token: 0x060019D6 RID: 6614 RVA: 0x000B8888 File Offset: 0x000B6A88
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

		/// <summary>
		/// 增加文本段落
		/// </summary>
		/// <param name="Content">段落内容</param>
		/// <param name="Attribute">可选参数，段落属性</param>
		// Token: 0x060019D7 RID: 6615 RVA: 0x000B8930 File Offset: 0x000B6B30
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

		/// <summary>
		/// 增加图片
		/// </summary>
		/// <param name="Image">图片文件</param>
		/// <param name="Attribute">可选参数，图片属性</param>
		// Token: 0x060019D8 RID: 6616 RVA: 0x000B89C8 File Offset: 0x000B6BC8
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

		/// <summary>
		/// 是否启用Gallery,
		/// </summary>
		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060019D9 RID: 6617 RVA: 0x000B8ACE File Offset: 0x000B6CCE
		// (set) Token: 0x060019DA RID: 6618 RVA: 0x000B8AD6 File Offset: 0x000B6CD6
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

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x000B8ADF File Offset: 0x000B6CDF
		private string baseClass
		{
			get
			{
				return "weui_article";
			}
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x000B8AE8 File Offset: 0x000B6CE8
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

		// Token: 0x04000AD7 RID: 2775
		private Dictionary<string, wElement> <<EMPTY_NAME>>;

		// Token: 0x04000AD8 RID: 2776
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AD9 RID: 2777
		private wGallery <<EMPTY_NAME>>;

		// Token: 0x04000ADA RID: 2778
		private int <<EMPTY_NAME>>;

		// Token: 0x04000ADB RID: 2779
		private int <<EMPTY_NAME>>;
	}
}
